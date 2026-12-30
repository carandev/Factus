# Factus.SDK

SDK de .NET para la API de [Factus](https://developers.factus.com.co): facturación electrónica en Colombia ante la DIAN.

> **Proyecto independiente y no oficial.** No está afiliado a Factus ni respaldado por ellos. Está en versión beta:
> pruébalo en el sandbox antes de emitir documentos reales.
>
> **Probado contra el sandbox de Factus:** notas crédito y débito, documentos soporte y sus ajustes, y las consultas y
> descargas. **Sin probar todavía contra Factus:** la emisión de una factura hasta su validación, la nómina electrónica y los
> cambios de rangos, empresa y logo. Esa parte sigue la documentación oficial y solo tiene pruebas automáticas.

- **Todos los documentos:** facturas, notas crédito y débito, documentos soporte, nómina electrónica y eventos RADIAN.
- **Una o varias empresas** en la misma aplicación, cada una con sus credenciales.
- **Sin manejar tokens:** el SDK los pide, los reutiliza y los renueva.
- **Errores claros:** una excepción con los mensajes de Factus por campo.
- **.NET 8 y .NET 10.**

## Instalación

```bash
dotnet add package Factus.SDK --prerelease
```

Necesitas las credenciales de la API de Factus: client ID, client secret, usuario y contraseña.

## Primera factura

Registra el SDK en `Program.cs`:

```csharp
using Factus.SDK.Helpers;
using Factus.SDK.Utils;

builder.Services.AddFactusSdk(options =>
    builder.Configuration.GetSection(FactusOptions.SectionName).Bind(options));
```

Guarda las credenciales fuera del código, por ejemplo con `dotnet user-secrets` o variables de entorno:

```bash
dotnet user-secrets set "Factus:ClientId" "..."
dotnet user-secrets set "Factus:ClientSecret" "..."
dotnet user-secrets set "Factus:Username" "..."
dotnet user-secrets set "Factus:Password" "..."
```

Inyecta `IFactusClient` y crea la factura:

```csharp
using Factus.SDK.Contracts;
using Factus.SDK.Models.Invoices;

public class Facturacion(IFactusClient factus)
{
    public async Task<string> FacturarAsync()
    {
        var factura = new CreateInvoiceRequest
        {
            ReferenceCode = "VENTA-1001", // único por documento
            SendEmail = false,
            PaymentDetails =
            [
                new() { PaymentForm = "1", PaymentMethodCode = "10", Amount = "11900.00" } // contado, efectivo
            ],
            Customer = new()
            {
                IdentificationDocumentCode = "13", // cédula de ciudadanía
                Identification = "123456789",
                LegalOrganizationCode = "2",       // persona natural
                Names = "Ana Pérez",
                Email = "ana@example.com",
                CountryCode = "CO",
                MunicipalityCode = "68679"
            },
            Items =
            [
                new()
                {
                    CodeReference = "PROD-1",
                    Name = "Producto de prueba",
                    Quantity = "1.00",
                    Price = "10000.00",            // sin impuestos
                    StandardCode = "999",
                    Taxes = [new() { Code = "01", Rate = "19.00" }] // IVA
                }
            ]
        };

        var respuesta = await factus.Invoices.CreateInvoiceAsync(factura);
        return respuesta!.Data.Number;
    }
}
```

Y descarga el PDF:

```csharp
var pdf = await factus.Invoices.DownloadPdfAsync(numero);
await File.WriteAllBytesAsync($"{numero}.pdf", Convert.FromBase64String(pdf!.Data!.PdfBase64Encoded));
```

## Sandbox y producción

El SDK usa el sandbox mientras no indiques otra cosa. Para emitir documentos con validez ante la DIAN:

```csharp
options.BaseUrl = FactusOptions.ProductionUrl;
```

## Varias empresas

Si tu sistema factura para varias empresas, registra el SDK sin cuenta y crea un cliente por empresa. Las
credenciales pueden venir de tu base de datos:

```csharp
builder.Services.AddFactusSdk();
```

```csharp
public class FacturacionPorEmpresa(IFactusClientFactory fabrica)
{
    public Task<FactusInvoiceResponse?> FacturarAsync(Empresa empresa, CreateInvoiceRequest factura)
    {
        var factus = fabrica.Create(new FactusOptions
        {
            BaseUrl = FactusOptions.ProductionUrl,
            ClientId = empresa.ClientId,
            ClientSecret = empresa.ClientSecret,
            Username = empresa.Usuario,
            Password = empresa.Clave
        });

        return factus.Invoices.CreateInvoiceAsync(factura);
    }
}
```

Puedes llamar a `Create` en cada operación: el token se reutiliza por cuenta y nunca se comparte entre empresas.

## Errores

```csharp
using Factus.SDK.Exceptions;

try
{
    await factus.Invoices.CreateInvoiceAsync(factura);
}
catch (FactusAuthenticationException)
{
    // Las credenciales de la empresa no son válidas.
}
catch (FactusApiException ex)
{
    // Factus rechazó la solicitud.
    Console.WriteLine($"{ex.StatusCode}: {ex.ApiMessage}");

    foreach (var (campo, mensajes) in ex.Errors)
        Console.WriteLine($"{campo}: {string.Join(", ", mensajes)}");
}
catch (HttpRequestException)
{
    // No hubo respuesta: fallo de red.
}
```

También puedes revisar una factura o una nómina antes de enviarla:

```csharp
var resultado = factura.Validate();
foreach (var error in resultado.Errors)
    Console.WriteLine($"{error.Path}: {error.Message}");
```

### Reintentos

El SDK repite hasta dos veces las **consultas** que fallan por un problema pasajero (red, 429, 502, 503 o 504).
Nunca repite una creación: si se corta la conexión, el documento pudo quedar emitido. En ese caso, búscalo por
su código de referencia antes de volver a enviarlo:

```csharp
var existentes = await factus.Invoices.GetInvoicesAsync(new FactusInvoiceListFilter { ReferenceCode = "VENTA-1001" });
```

## Qué incluye

| Propiedad de `IFactusClient` | Para qué sirve |
| --- | --- |
| `Invoices` | Facturas: crear, importar, consultar, eliminar, PDF, XML, correo y eventos RADIAN |
| `CreditNotes`, `DebitNotes` | Notas crédito y débito |
| `SupportDocuments`, `SupportDocumentAdjustmentNotes` | Documentos soporte y sus notas de ajuste |
| `Payrolls`, `PayrollAdjustmentNotes` | Nómina electrónica y sus ajustes |
| `DocumentReception` | Facturas recibidas de proveedores y sus eventos |
| `Documents` | XML de un documento por CUFE, CUDE, CUDS o CUNE |
| `NumberingRanges` | Rangos de numeración de facturación y nómina |
| `Company`, `Subscription` | Datos de la empresa y de la suscripción |
| `Acquirers` | Nombre y correo de un adquiriente en la DIAN |

Con `AddFactusSdk(options => …)` también puedes inyectar cada cliente por separado, por ejemplo `IFactusInvoiceClient`.

`FactusReferenceTables` trae las listas de países, monedas, municipios y unidades de medida, sin llamar a la API.

## Configurar el HttpClient

```csharp
builder.Services.AddHttpClient(ServiceCollectionExtensions.HttpClientName)
    .ConfigureHttpClient(http => http.Timeout = TimeSpan.FromSeconds(60));
```

## Cliente de pruebas

El repositorio incluye una aplicación Blazor con un formulario para cada documento. Sirve para probar el sandbox sin
escribir código. Está disponible en [factus-sdk.carandev.me/pruebas](https://factus-sdk.carandev.me/pruebas) o en tu equipo:

```bash
dotnet run --project Factus.Client
```

Abre http://localhost:5180 y entra con tus credenciales de prueba.

## Publicar una versión

1. Agrega la sección de la versión en `CHANGELOG.md`.
2. Sube la etiqueta: `git tag v0.1.0-beta && git push origin v0.1.0-beta`.

GitHub Actions ejecuta las pruebas y publica en NuGet con Trusted Publishing, sin claves guardadas.

## Licencia

[MIT](https://github.com/carandev/Factus/blob/main/LICENSE)

using Factus.SDK.Contracts;
using Factus.SDK.Exceptions;
using Factus.SDK.Helpers;
using Factus.SDK.Models.CreditNotes;
using Factus.SDK.Models.DebitNotes;
using Factus.SDK.Models.DocumentReception;
using Factus.SDK.Models.Invoices;
using Factus.SDK.Models.Payrolls;
using Factus.SDK.Models.SupportDocumentAdjustmentNotes;
using Factus.SDK.Models.SupportDocuments;
using Factus.SDK.Utils;

namespace Factus.Client.Guia;

/// <summary>
/// Código que muestra la guía de la página de inicio. Se compila con el cliente para que no quede
/// desactualizado, pero nunca se ejecuta: la página lee cada región de este mismo archivo.
/// </summary>
internal static class Ejemplos
{
    private sealed record Empresa(string ClientId, string ClientSecret, string Usuario, string Clave);

    private static void Configurar(WebApplicationBuilder builder)
    {
        #region configurar
        // Program.cs
        builder.Services.AddFactusSdk(options =>
            builder.Configuration.GetSection("Factus").Bind(options));
        #endregion
    }

    private static async Task FacturaAsync(IFactusClient factus)
    {
        #region factura
        var factura = new CreateInvoiceRequest
        {
            ReferenceCode = "VENTA-1001", // único por documento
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
        Console.WriteLine($"{respuesta!.Data.Number} · CUFE {respuesta.Data.Cufe}");
        #endregion
    }

    private static async Task NotaCreditoAsync(IFactusClient factus, CreateInvoiceRequest factura)
    {
        #region nota-credito
        var nota = new CreateCreditNoteRequest
        {
            ReferenceCode = "NC-1001",
            BillNumber = "SETP990000001",  // factura que corrige
            CorrectionConceptCode = "2",   // anulación
            PaymentDetails = factura.PaymentDetails,
            Customer = factura.Customer,
            Items = factura.Items          // solo lo que se devuelve o anula
        };

        var respuesta = await factus.CreditNotes.CreateCreditNoteAsync(nota);
        #endregion
    }

    private static async Task NotaDebitoAsync(IFactusClient factus, CreateInvoiceRequest factura)
    {
        #region nota-debito
        var nota = new CreateDebitNoteRequest
        {
            ReferenceCode = "ND-1001",
            BillNumber = "SETP990000001",
            CorrectionConceptCode = "1",   // intereses
            PaymentDetails = [new() { PaymentForm = "1", PaymentMethodCode = "10", Amount = "5000.00" }],
            Customer = factura.Customer,
            Items =
            [
                new()
                {
                    CodeReference = "INT-1",
                    Name = "Intereses por mora",
                    Quantity = "1.00",
                    Price = "5000.00",
                    StandardCode = "999",
                    Taxes = [new() { Code = "01", Rate = "0.00" }]
                }
            ]
        };

        var respuesta = await factus.DebitNotes.CreateDebitNoteAsync(nota);
        #endregion
    }

    private static async Task DocumentoSoporteAsync(IFactusClient factus)
    {
        #region documento-soporte
        var documento = new CreateSupportDocumentRequest
        {
            ReferenceCode = "DS-1001",
            PaymentDetails = [new() { PaymentForm = "1", PaymentMethodCode = "10", Amount = "80000.00" }],
            Provider = new()                       // a quién le compraste
            {
                IdentificationDocumentCode = "31", // NIT
                Identification = "123456789",
                Dv = "6",
                LegalOrganizationCode = "2",
                Names = "Luis Gómez",
                Address = "Calle 1 # 1-1",
                CountryCode = "CO",
                MunicipalityCode = "68679"
            },
            Items =
            [
                new()
                {
                    CodeReference = "SERV-1",
                    Name = "Servicio de jardinería",
                    Quantity = "1.00",
                    Price = "80000.00",
                    StandardCode = "999",
                    Taxes = [new() { Code = "01", Rate = "0.00" }],
                    Period = new() { StartDate = "2026-12-01", GenerationMode = "1" }
                }
            ]
        };

        var respuesta = await factus.SupportDocuments.CreateSupportDocumentAsync(documento);
        #endregion
    }

    private static async Task NotaAjusteAsync(IFactusClient factus, CreateSupportDocumentRequest documento)
    {
        #region nota-ajuste
        var ajuste = new CreateAdjustmentNoteRequest
        {
            ReferenceCode = "NA-1001",
            SupportDocumentNumber = "SEDS984000001",
            CorrectionConceptCode = "2",   // anulación
            PaymentDetails = documento.PaymentDetails,
            Provider = documento.Provider,
            Items = documento.Items
        };

        var respuesta = await factus.SupportDocumentAdjustmentNotes.CreateAdjustmentNoteAsync(ajuste);
        #endregion
    }

    private static async Task NominaAsync(IFactusClient factus)
    {
        #region nomina
        var nomina = new CreatePayrollRequest
        {
            ReferenceCode = "NOM-2026-12-001",
            SettlementPeriod = new()
            {
                Year = "2026",
                Month = "12",
                PayrollPeriodCode = "5"            // mensual
            },
            Payment = new()
            {
                PaymentMethodCode = "42",          // consignación bancaria
                BankName = "Bancolombia",
                AccountType = "2",                 // ahorros
                AccountNumber = "123456789",
                PaymentDates = ["2026-12-30"]
            },
            Worker = new()
            {
                IdentificationDocumentCode = "13",
                IdentificationNumber = "123456789",
                FirstName = "Ana",
                FirstSurname = "Pérez",
                SecondSurname = "Ruiz",
                Address = "Calle 1 # 1-1",
                CountryCode = "CO",
                MunicipalityCode = "68679",
                HasIntegralSalary = false,
                HasHighRisk = false,
                WorkerTypeCode = "01",
                WorkerSubtype = "00",
                ContractType = "2",                // término indefinido
                EmployeeCode = "001",
                Salary = "2800000.00",
                EntryDate = "2023-03-15",
                DaysWorked = 30
            },
            Accruals = new() { Salary = new() { Amount = "2800000.00" } },
            Deductions = new()
            {
                Health = new() { Percentage = "4", Amount = "112000.00" },
                Pension = new() { Percentage = "4", Amount = "112000.00" }
            }
        };

        var respuesta = await factus.Payrolls.CreatePayrollAsync(nomina);
        #endregion
    }

    private static async Task DescargarAsync(IFactusClient factus, string numero)
    {
        #region descargar
        var pdf = await factus.Invoices.DownloadPdfAsync(numero);
        await File.WriteAllBytesAsync($"{numero}.pdf", Convert.FromBase64String(pdf!.Data!.PdfBase64Encoded));

        // Busca por tu propio código de referencia.
        var facturas = await factus.Invoices.GetInvoicesAsync(new() { ReferenceCode = "VENTA-1001" });
        #endregion
    }

    private static async Task RecibidasAsync(IFactusClient factus, string cufe)
    {
        #region recibidas
        await factus.DocumentReception.UploadReceivedBillAsync(new() { TrackId = cufe });

        var recibidas = await factus.DocumentReception.GetReceivedBillsAsync(new() { Cufe = cufe });

        await factus.DocumentReception.EmitReceptionEventAsync(
            recibidas!.Data.Data[0].Id,
            "030", // acuse de recibo
            new FactusReceptionEventRequest
            {
                IdentificationDocumentCode = "13",
                Identification = "123456789",
                FirstName = "Ana",
                LastName = "Pérez",
                JobTitle = "Auxiliar contable",
                OrganizationDepartment = "Contabilidad"
            });
        #endregion
    }

    private static async Task ErroresAsync(IFactusClient factus, CreateInvoiceRequest factura)
    {
        #region errores
        try
        {
            await factus.Invoices.CreateInvoiceAsync(factura);
        }
        catch (FactusAuthenticationException)
        {
            // Las credenciales no son válidas.
        }
        catch (FactusApiException ex)
        {
            Console.WriteLine(ex.ApiMessage);

            foreach (var (campo, mensajes) in ex.Errors)
                Console.WriteLine($"{campo}: {string.Join(", ", mensajes)}");
        }
        #endregion
    }

    private static Task VariasEmpresasAsync(IFactusClientFactory fabrica, Empresa empresa, CreateInvoiceRequest factura)
    {
        #region varias-empresas
        // En Program.cs: builder.Services.AddFactusSdk();
        var factus = fabrica.Create(new FactusOptions
        {
            ClientId = empresa.ClientId,
            ClientSecret = empresa.ClientSecret,
            Username = empresa.Usuario,
            Password = empresa.Clave
        });

        return factus.Invoices.CreateInvoiceAsync(factura);
        #endregion
    }

    private static void Produccion(FactusOptions options)
    {
        #region produccion
        options.BaseUrl = FactusOptions.ProductionUrl;
        #endregion
    }
}

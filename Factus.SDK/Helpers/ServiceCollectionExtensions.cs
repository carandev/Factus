using Factus.SDK.Clients;
using Factus.SDK.Contracts;
using Factus.SDK.Utils;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Factus.SDK.Helpers;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Nombre del HttpClient del SDK, para configurarlo con <c>services.AddHttpClient(HttpClientName)</c>:
    /// tiempo de espera, proxy o handlers propios. El SDK ya reintenta las consultas. No agregue reintentos a los POST: repetir
    /// la creación de un documento puede duplicarlo.
    /// </summary>
    public const string HttpClientName = "Factus";

    /// <summary>
    /// Agrega el SDK sin una cuenta fija. Los clientes se crean con <see cref="IFactusClientFactory"/>,
    /// uno por cada empresa que factura.
    /// </summary>
    public static IServiceCollection AddFactusSdk(this IServiceCollection services)
    {
        // Las dos sobrecargas se pueden combinar: el HttpClient se configura una sola vez.
        if (services.All(service => service.ServiceType != typeof(IFactusClientFactory)))
        {
            services.AddHttpClient(HttpClientName)
                .RedactLoggedHeaders(["Authorization"])
                .AddHttpMessageHandler(() => new FactusRetryHandler());
            services.AddSingleton<IFactusClientFactory, FactusClientFactory>();
        }

        return services;
    }

    /// <summary>
    /// Agrega el SDK con una cuenta predeterminada: se puede inyectar <see cref="IFactusClient"/> o cada
    /// cliente por separado. <see cref="IFactusClientFactory"/> sigue disponible para otras cuentas.
    /// </summary>
    public static IServiceCollection AddFactusSdk(
        this IServiceCollection services,
        Action<FactusOptions> configure)
    {
        services.AddFactusSdk();
        services.Configure(configure);

        services.TryAddSingleton(sp => sp.GetRequiredService<IFactusClientFactory>()
            .Create(sp.GetRequiredService<IOptions<FactusOptions>>().Value));

        services.AddFromAccount(client => client.Invoices);
        services.AddFromAccount(client => client.CreditNotes);
        services.AddFromAccount(client => client.DebitNotes);
        services.AddFromAccount(client => client.SupportDocuments);
        services.AddFromAccount(client => client.SupportDocumentAdjustmentNotes);
        services.AddFromAccount(client => client.Payrolls);
        services.AddFromAccount(client => client.PayrollAdjustmentNotes);
        services.AddFromAccount(client => client.DocumentReception);
        services.AddFromAccount(client => client.Documents);
        services.AddFromAccount(client => client.NumberingRanges);
        services.AddFromAccount(client => client.Company);
        services.AddFromAccount(client => client.Acquirers);
        services.AddFromAccount(client => client.Subscription);
        services.AddFromAccount(client => client.Auth);
        services.AddFromAccount(client => client.Tokens);

        return services;
    }

    private static void AddFromAccount<T>(this IServiceCollection services, Func<IFactusClient, T> client) where T : class =>
        services.TryAddTransient(sp => client(sp.GetRequiredService<IFactusClient>()));
}

using Factus.SDK.Clients;
using Factus.SDK.Contracts;
using Factus.SDK.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace Factus.SDK.Tests;

public class ServiceCollectionExtensionsPayrollTests
{
    [Fact]
    public void AddFactusSdk_RegistersIFactusPayrollClient_AsTypedHttpClient()
    {
        var services = new ServiceCollection();

        services.AddFactusSdk(options =>
        {
            options.BaseUrl = "https://example.test";
            options.ClientId = "id";
            options.ClientSecret = "secret";
            options.Username = "user";
            options.Password = "pass";
        });

        using var provider = services.BuildServiceProvider();
        var client = provider.GetRequiredService<IFactusPayrollClient>();

        Assert.IsType<FactusPayrollClient>(client);
    }
}

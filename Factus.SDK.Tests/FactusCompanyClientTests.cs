using Factus.SDK.Exceptions;
using System.Net;
using Factus.SDK.Clients;
using Factus.SDK.Models.Companies;
using Factus.SDK.Tests.TestHelpers;

namespace Factus.SDK.Tests;

public class FactusCompanyClientTests
{
    private static FactusCompanyClient BuildClient(FakeHttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.test") };
        return new FactusCompanyClient(httpClient);
    }

    [Fact]
    public async Task GetCompanyAsync_GetsFromCompaniesRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"data\":{\"legal_organization\":{\"code\":\"2\"},\"names\":\"Alan\",\"surnames\":\"Turing\",\"email\":\"a@b.com\"}}");
        var client = BuildClient(handler);

        var company = await client.GetCompanyAsync();

        Assert.Equal(HttpMethod.Get, handler.Requests[0].Method);
        Assert.Equal("/v2/companies", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Equal("Alan", company!.Data!.Names);
        Assert.Equal("Turing", company.Data.Surnames);
    }

    [Fact]
    public async Task UpdateCompanyAsync_PutsToCompaniesRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"data\":{\"legal_organization\":{\"code\":\"2\"},\"names\":\"Alan\",\"surnames\":\"Turing\",\"email\":\"a@b.com\"}}");
        var client = BuildClient(handler);
        var request = new UpdateCompanyRequest
        {
            LegalOrganizationCode = "2",
            Names = "Alan",
            Surnames = "Turing",
            Email = "a@b.com"
        };

        var result = await client.UpdateCompanyAsync(request);

        Assert.Equal(HttpMethod.Put, handler.Requests[0].Method);
        Assert.Equal("/v2/companies", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Contains("\"names\":\"Alan\"", handler.RequestBodies[0]);
        Assert.Equal("Alan", result!.Data!.Names);
    }

    [Fact]
    public async Task UpdateCompanyAsync_DisposesHttpResponseMessage()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.OK, "{\"legal_organization_code\":\"2\"}");
        var client = BuildClient(handler);

        await client.UpdateCompanyAsync(new UpdateCompanyRequest());

        Assert.Single(handler.Responses);
        Assert.True(handler.Responses[0].WasDisposed);
    }

    [Fact]
    public async Task UpdateLogoAsync_PostsMultipartWithImageField()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.OK, "{\"url_logo\":\"https://cdn/logo.png\"}");
        var client = BuildClient(handler);
        using var imageStream = new MemoryStream([1, 2, 3]);

        var result = await client.UpdateLogoAsync(imageStream, "logo.png");

        Assert.Equal(HttpMethod.Post, handler.Requests[0].Method);
        Assert.Equal("/v2/companies/logo", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.NotNull(handler.RequestFormFields[0]);
        Assert.True(handler.RequestFormFields[0]!.ContainsKey("image"));
        Assert.Equal("https://cdn/logo.png", result!.UrlLogo);
    }

    [Fact]
    public async Task UpdateLogoAsync_NonJsonErrorBody_ThrowsWithBodyInsteadOfJsonException()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.InternalServerError, "<html>oops</html>");
        var client = BuildClient(handler);
        using var imageStream = new MemoryStream([1, 2, 3]);

        var ex = await Assert.ThrowsAsync<FactusApiException>(
            () => client.UpdateLogoAsync(imageStream, "logo.png"));

        Assert.Contains("oops", ex.Message);
    }
}

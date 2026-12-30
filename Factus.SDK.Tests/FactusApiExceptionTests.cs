using System.Net;
using Factus.SDK.Clients;
using Factus.SDK.Exceptions;
using Factus.SDK.Models.Invoices;
using Factus.SDK.Tests.TestHelpers;

namespace Factus.SDK.Tests;

public class FactusApiExceptionTests
{
    private static FactusInvoiceClient Client(HttpStatusCode status, string body) =>
        new(new HttpClient(FakeHttpMessageHandler.Returning(status, body)) { BaseAddress = new Uri("https://example.test") });

    [Fact]
    public async Task ErrorWithResponseShape_Throws_InsteadOfReturningIt()
    {
        const string body = """{"status":"Validation error","message":"Error de validación","data":{"errors":{"items.0.name":["Es obligatorio","Es muy corto"],"FAK24":"NIT inválido"}}}""";

        var error = await Assert.ThrowsAsync<FactusApiException>(
            () => Client(HttpStatusCode.UnprocessableEntity, body).CreateInvoiceAsync(new CreateInvoiceRequest()));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, error.StatusCode);
        Assert.Equal("Error de validación", error.ApiMessage);
        Assert.Equal(["Es obligatorio", "Es muy corto"], error.Errors["items.0.name"]);
        Assert.Equal(["NIT inválido"], error.Errors["FAK24"]);
        Assert.Equal(body, error.ResponseBody);
        Assert.Contains("items.0.name: Es obligatorio", error.Message);
    }

    [Fact]
    public async Task FailedQuery_KeepsFactusMessage()
    {
        var error = await Assert.ThrowsAsync<FactusApiException>(
            () => Client(HttpStatusCode.NotFound, """{"message":"Factura no encontrada"}""").GetInvoiceAsync("SETP1"));

        Assert.Equal(HttpStatusCode.NotFound, error.StatusCode);
        Assert.Equal("Factura no encontrada", error.ApiMessage);
        Assert.Empty(error.Errors);
    }

    [Theory]
    [InlineData("""{"errors":{"a":["x"]}}""", "a", "x")]
    [InlineData("""{"data":{"errors":[{"NIE001":"x"},"y"]}}""", "NIE001", "x")]
    [InlineData("""{"errors":["suelto"]}""", "", "suelto")]
    public void Errors_ReadsEveryKnownShape(string body, string key, string expected) =>
        Assert.Equal([expected], new FactusApiException(HttpStatusCode.BadRequest, body).Errors[key]);

    [Theory]
    [InlineData("")]
    [InlineData("<html>oops</html>")]
    [InlineData("[]")]
    [InlineData("""{"message":null,"errors":null,"data":[]}""")]
    public void UnexpectedBody_DoesNotFail(string body)
    {
        var error = new FactusApiException(HttpStatusCode.BadGateway, body);

        Assert.Null(error.ApiMessage);
        Assert.Empty(error.Errors);
        Assert.Contains("502", error.Message);
    }
}

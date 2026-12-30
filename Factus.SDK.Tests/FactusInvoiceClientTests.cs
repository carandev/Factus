using Factus.SDK.Exceptions;
using System.Net;
using Factus.SDK.Clients;
using Factus.SDK.Models.Invoices;
using Factus.SDK.Models.Invoices.Enums;
using Factus.SDK.Tests.TestHelpers;
using Factus.SDK.Validation;

namespace Factus.SDK.Tests;

public class FactusInvoiceClientTests
{
    private static FactusInvoiceClient BuildClient(FakeHttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.test") };
        return new FactusInvoiceClient(httpClient);
    }

    [Fact]
    public async Task DownloadPdfAsync_NonJsonErrorBody_ThrowsWithBodyInsteadOfJsonException()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.InternalServerError, "<html>Internal Server Error</html>");
        var client = BuildClient(handler);

        var ex = await Assert.ThrowsAsync<FactusApiException>(() => client.DownloadPdfAsync("FE-1"));

        Assert.Contains("Internal Server Error", ex.Message);
    }

    [Fact]
    public async Task DownloadXmlAsync_NonJsonErrorBody_ThrowsWithBodyInsteadOfJsonException()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.BadGateway, "Bad Gateway");
        var client = BuildClient(handler);

        var ex = await Assert.ThrowsAsync<FactusApiException>(() => client.DownloadXmlAsync("FE-1"));

        Assert.Contains("Bad Gateway", ex.Message);
    }

    [Fact]
    public async Task DownloadAttachedDocumentXmlAsync_NonJsonErrorBody_ThrowsWithBodyInsteadOfJsonException()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.ServiceUnavailable, "Service Unavailable");
        var client = BuildClient(handler);

        var ex = await Assert.ThrowsAsync<FactusApiException>(() => client.DownloadAttachedDocumentXmlAsync("FE-1"));

        Assert.Contains("Service Unavailable", ex.Message);
    }

    [Fact]
    public async Task DeleteInvoiceAsync_NonJsonErrorBody_ThrowsWithBodyInsteadOfJsonException()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.InternalServerError, "<html>oops</html>");
        var client = BuildClient(handler);

        var ex = await Assert.ThrowsAsync<FactusApiException>(() => client.DeleteInvoiceAsync("REF-1"));

        Assert.Contains("oops", ex.Message);
    }

    [Fact]
    public async Task DeleteInvoiceAsync_NoContent_ReturnsNullWithoutThrowing()
    {
        var client = BuildClient(FakeHttpMessageHandler.Returning(HttpStatusCode.NoContent, ""));

        Assert.Null(await client.DeleteInvoiceAsync("REF-1"));
    }

    [Fact]
    public async Task DownloadPdfAsync_DisposesHttpResponseMessage()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"file_name\":\"f\",\"pdf_base_64_encoded\":\"AA==\"}}");
        var client = BuildClient(handler);

        await client.DownloadPdfAsync("FE-1");

        Assert.Single(handler.Responses);
        Assert.True(handler.Responses[0].WasDisposed);
    }

    [Theory]
    [InlineData("{\"status\":\"Created\",\"data\":{\"number\":{\"inesperado\":1}}}")]
    [InlineData("null")]
    [InlineData("")]
    public async Task CreateInvoiceAsync_SuccessWithUnreadableBody_ThrowsWithBodyInsteadOfReturningNull(string body)
    {
        var client = BuildClient(FakeHttpMessageHandler.Returning(HttpStatusCode.Created, body));

        var ex = await Assert.ThrowsAsync<System.Text.Json.JsonException>(
            () => client.CreateInvoiceAsync(new CreateInvoiceRequest()));

        Assert.Contains("verifique antes de reintentar", ex.Message);
        Assert.Contains(body, ex.Message);
    }

    [Fact]
    public async Task CreateInvoiceAsync_DisposesHttpResponseMessage()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{}}");
        var client = BuildClient(handler);

        await client.CreateInvoiceAsync(new CreateInvoiceRequest());

        Assert.Single(handler.Responses);
        Assert.True(handler.Responses[0].WasDisposed);
    }

    [Fact]
    public async Task CreateInvoiceAsync_HealthWithoutContractCode_OmitsContractNumberKey()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{}}");
        var client = BuildClient(handler);
        var request = new CreateInvoiceRequest
        {
            Health = new FactusHealth
            {
                ContractNumber = null,
                WithoutContractCode = "true"
            }
        };

        await client.CreateInvoiceAsync(request);

        Assert.Single(handler.RequestBodies);
        Assert.DoesNotContain("contract_number", handler.RequestBodies[0]);
        Assert.Contains("without_contract_code", handler.RequestBodies[0]);
    }

    [Fact]
    public async Task CreateInvoiceAsync_HealthWithContractNumber_SerializesContractNumberKey()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{}}");
        var client = BuildClient(handler);
        var request = new CreateInvoiceRequest
        {
            Health = new FactusHealth
            {
                ContractNumber = "123"
            }
        };

        await client.CreateInvoiceAsync(request);

        Assert.Single(handler.RequestBodies);
        Assert.Contains("\"contract_number\":\"123\"", handler.RequestBodies[0]);
    }

    [Fact]
    public async Task CreateInvoiceAsync_TransportProperties_SerializesFreightAsNumbersAndOthersAsText()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{}}");
        var client = BuildClient(handler);
        var request = new CreateInvoiceRequest
        {
            Items =
            [
                new CreateInvoiceItem
                {
                    AdditionalProperties =
                    [
                        new CreateInvoiceItemAdditionalProperty { Code = "01", Value = "0013456" },
                        new CreateInvoiceItemAdditionalProperty { Code = "02", Value = "REM0001" },
                        new CreateInvoiceItemAdditionalProperty
                        {
                            Code = "03", Value = "250000.00", Quantity = "10", UnitMeasureCode = "KGM"
                        }
                    ]
                }
            ]
        };

        await client.CreateInvoiceAsync(request);

        Assert.Contains(
            "\"additional_properties\":[{\"code\":\"01\",\"value\":\"0013456\"},"
            + "{\"code\":\"02\",\"value\":\"REM0001\"},"
            + "{\"code\":\"03\",\"value\":250000,\"quantity\":10,\"unit_measure_code\":\"KGM\"}]",
            handler.RequestBodies[0]);
    }

    [Theory]
    [InlineData("PAC", "\"collection_concept_code\":\"PAC\"", true)]
    [InlineData(null, "collection_concept_code", false)]
    public async Task CreateInvoiceAsync_CollectionConceptCode_IsSentOnlyWhenSet(string? code, string fragment, bool expected)
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{}}");
        var client = BuildClient(handler);

        await client.CreateInvoiceAsync(new CreateInvoiceRequest
        {
            Items = [new CreateInvoiceItem { CollectionConceptCode = code }]
        });

        Assert.Equal(expected, handler.RequestBodies[0]!.Contains(fragment));
    }

    [Fact]
    public async Task CreateInvoiceAsync_ResponseWithSectorBlocks_PopulatesTypedProperties()
    {
        const string body = """
        {
            "status": "OK",
            "message": "ok",
            "data": {
                "billing_period": {
                    "start_date": "01-10-2026",
                    "start_time": "00:00:00",
                    "end_date": "31-10-2026",
                    "end_time": "23:59:59"
                },
                "health": {
                    "provider_code": "12345",
                    "payment_method": { "code": "01", "name": "Contado" },
                    "coverage": { "code": "01", "name": "Contributivo" },
                    "contract_number": "C-1",
                    "policy_number": "P-1"
                },
                "beneficiary": {
                    "identification_document_code": { "code": "CC", "name": "Cedula" },
                    "identification_number": "123",
                    "names": "John",
                    "surnames": "Doe"
                },
                "items": [
                    {
                        "mandate": {
                            "identification_document": { "code": "13", "name": "Cédula ciudadanía" },
                            "document": "456",
                            "dv": null
                        },
                        "scheme_id": { "code": "1", "name": "Ingresos recibidos para terceros" },
                        "collection_concept": "PAC",
                        "additional_properties": [
                            {
                                "code": "03",
                                "name": "Valor del flete",
                                "value": "100",
                                "quantity": 10,
                                "unit_measure": { "code": "KGM", "name": "kilogramo" }
                            }
                        ],
                        "code_reference": "ITEM-1",
                        "name": "Item",
                        "quantity": "1",
                        "unit_measure": { "code": "94", "name": "Unidad" },
                        "standard_code": { "code": "1", "name": "GTIN" },
                        "discount_rate": "0",
                        "discount": "0",
                        "gross_value": "100",
                        "price": "100",
                        "total": "100"
                    }
                ]
            }
        }
        """;
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.OK, body);
        var client = BuildClient(handler);

        var response = await client.CreateInvoiceAsync(new CreateInvoiceRequest());

        Assert.NotNull(response);
        Assert.NotNull(response.Data.Health);
        Assert.Equal("12345", response.Data.Health!.ProviderCode);
        Assert.Equal("C-1", response.Data.Health.ContractNumber);
        Assert.NotNull(response.Data.Beneficiary);
        Assert.Equal("123", response.Data.Beneficiary!.IdentificationNumber);

        var item = Assert.Single(response.Data.Items);
        Assert.NotNull(item.Mandate);
        Assert.Equal("456", item.Mandate!.Document);
        Assert.NotNull(item.CollectionConcept);
        Assert.Equal("PAC", item.CollectionConcept!.Code);
        Assert.Equal("1", item.SchemeId?.Code);
        Assert.Equal("01-10-2026", response.Data.BillingPeriod?.StartDate);
        var additionalProperty = Assert.Single(item.AdditionalProperties);
        Assert.Equal("03", additionalProperty.Code);
        Assert.Equal("KGM", additionalProperty.UnitMeasure?.Code);
        Assert.Equal("10", additionalProperty.Quantity);
    }

    [Fact]
    public async Task CreateInvoiceAsync_ResponseWithoutSectorBlocks_TypedPropertiesAreNullOrEmptyWithoutThrowing()
    {
        const string body = """
        {
            "status": "OK",
            "message": "ok",
            "data": {
                "items": [
                    {
                        "code_reference": "ITEM-1",
                        "name": "Item",
                        "quantity": "1",
                        "unit_measure": { "code": "94", "name": "Unidad" },
                        "standard_code": { "code": "1", "name": "GTIN" },
                        "discount_rate": "0",
                        "discount": "0",
                        "gross_value": "100",
                        "price": "100",
                        "total": "100"
                    }
                ]
            }
        }
        """;
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.OK, body);
        var client = BuildClient(handler);

        var response = await client.CreateInvoiceAsync(new CreateInvoiceRequest());

        Assert.NotNull(response);
        Assert.Null(response.Data.Health);
        Assert.Null(response.Data.Beneficiary);
        var item = Assert.Single(response.Data.Items);
        Assert.Null(item.Mandate);
        Assert.Null(item.CollectionConcept);
        Assert.Empty(item.AdditionalProperties);
    }

    [Fact]
    public async Task CreateInvoiceAsync_RequestFailsValidate_SendsRequestUnchangedWithoutCallingValidate()
    {
        var request = new CreateInvoiceRequest
        {
            OperationType = FactusOperationTypes.HealthCufe,
            Health = null
        };
        // Sanity check: this request is genuinely invalid per the opt-in validator's own rules.
        Assert.False(CreateInvoiceRequestValidator.Validate(request).IsValid);

        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{}}");
        var client = BuildClient(handler);

        await client.CreateInvoiceAsync(request);

        Assert.Equal(1, handler.CallCount);
        Assert.Single(handler.RequestBodies);
        Assert.Contains("\"operation_type\":\"SS-CUFE\"", handler.RequestBodies[0]);
        Assert.DoesNotContain("\"health\"", handler.RequestBodies[0]);
    }
}

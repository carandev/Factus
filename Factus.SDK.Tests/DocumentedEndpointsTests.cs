using Factus.SDK.Exceptions;
using System.Net;
using Factus.SDK.Clients;
using Factus.SDK.Models.CreditNotes;
using Factus.SDK.Models.Invoices;
using Factus.SDK.Tests.TestHelpers;

namespace Factus.SDK.Tests;

/// <summary>Endpoints y campos de la documentación oficial que el SDK no cubría.</summary>
public class DocumentedEndpointsTests
{
    private const string Xml = "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"file_name\":\"doc\",\"xml_base_64_encoded\":\"PHgvPg==\"}}";
    private const string Pdf = "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"file_name\":\"doc\",\"pdf_base_64_encoded\":\"JVBERg==\"}}";

    private static HttpClient Http(HttpMessageHandler handler) => new(handler) { BaseAddress = new Uri("https://example.test") };

    private static void AssertRequest(FakeHttpMessageHandler handler, HttpMethod method, string path)
    {
        var request = Assert.Single(handler.Requests);
        Assert.Equal(method, request.Method);
        Assert.Equal(path, request.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Payroll_DownloadApplicationResponse_ReturnsXml()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.OK, Xml);

        var response = await new FactusPayrollClient(Http(handler)).DownloadApplicationResponseAsync("NI 1");

        AssertRequest(handler, HttpMethod.Get, "/v2/payrolls/NI%201/download-application-response");
        Assert.Equal("PHgvPg==", response!.Data!.XmlBase64Encoded);
    }

    [Fact]
    public async Task PayrollAdjustment_DownloadPdf_ReturnsPdf()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.OK, Pdf);

        var response = await new FactusPayrollAdjustmentNoteClient(Http(handler)).DownloadPdfAsync("NA1");

        AssertRequest(handler, HttpMethod.Get, "/v2/adjustment-payrolls/NA1/download-pdf");
        Assert.Equal("JVBERg==", response!.Data!.PdfBase64Encoded);
    }

    [Fact]
    public async Task PayrollAdjustment_DownloadApplicationResponse_ReturnsXml()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.OK, Xml);

        var response = await new FactusPayrollAdjustmentNoteClient(Http(handler)).DownloadApplicationResponseAsync("NA1");

        AssertRequest(handler, HttpMethod.Get, "/v2/adjustment-payrolls/NA1/download-application-response");
        Assert.Equal("doc", response!.Data!.FileName);
    }

    [Fact]
    public async Task Document_DownloadXml_UsesTrackId()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.OK, Xml);

        var response = await new FactusDocumentClient(Http(handler)).DownloadXmlAsync("abc123");

        AssertRequest(handler, HttpMethod.Get, "/v2/documents/abc123/download-xml");
        Assert.Equal("PHgvPg==", response!.Data!.XmlBase64Encoded);
    }

    [Fact]
    public async Task Document_DownloadXml_ThrowsWhenDocumentDoesNotExist()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.NotFound, "no existe");

        var error = await Assert.ThrowsAsync<FactusApiException>(() => new FactusDocumentClient(Http(handler)).DownloadXmlAsync("abc123"));

        Assert.Equal(HttpStatusCode.NotFound, error.StatusCode);
    }

    [Fact]
    public async Task NumberingRange_Restore_PutsWithoutBody()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.OK, "{\"message\":\"Rango restaurado\"}");

        var response = await new FactusNumberingRangeClient(Http(handler)).RestoreInvoiceRangeAsync("12");

        AssertRequest(handler, HttpMethod.Put, "/v2/numbering-ranges/12/restore");
        Assert.Null(handler.RequestBodies[0]);
        Assert.Equal("Rango restaurado", response!.Message);
    }

    [Fact]
    public async Task NumberingRange_List_ReadsRequestedPage()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.OK,
            """
            {"data":{"data":[{"id":12,"document":"Factura electrónica de venta","prefix":"SETP","resolution_number":"18760000001",
            "from":1,"to":5000000,"current":358,"is_expired":false,"is_active":true,"is_external":false,"deleted_at":null}],
            "pagination":{"total":11,"per_page":10,"current_page":2,"last_page":2,"from":11,"to":11,"links":[]}}}
            """);

        var response = await new FactusNumberingRangeClient(Http(handler)).GetInvoiceRangesAsync(page: 2);

        Assert.Equal("?page=2", handler.Requests[0].RequestUri!.Query);
        Assert.Equal("12", Assert.Single(response!.Data.Data).Id);
        Assert.Equal(11, response.Data.Pagination.Total);
    }

    [Fact]
    public async Task Reception_GetReceivedBill_ReadsEvents()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.OK, "{\"status\":\"OK\",\"message\":\"ok\",\"data\":{\"id\":7,\"events\":[{\"code\":\"030\"}]}}");

        var response = await new FactusDocumentReceptionClient(Http(handler)).GetReceivedBillAsync("7");

        AssertRequest(handler, HttpMethod.Get, "/v2/receptions/bills/7");
        Assert.Equal("7", response!.Data!.Id);
        Assert.Equal("030", Assert.Single(response.Data.Events).Code);
    }

    [Fact]
    public async Task Invoice_Import_SendsCufeAndNumberWithInvoiceFields()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.Created, "{\"status\":\"Created\",\"message\":\"ok\"}");

        await new FactusInvoiceClient(Http(handler)).ImportInvoiceAsync(
            new ImportInvoiceRequest { Cufe = "abc", Number = "SETP1", ReferenceCode = "FV-1" });

        AssertRequest(handler, HttpMethod.Post, "/v2/bills/import");
        var body = handler.RequestBodies[0];
        Assert.Contains("\"cufe\":\"abc\"", body);
        Assert.Contains("\"number\":\"SETP1\"", body);
        Assert.Contains("\"reference_code\":\"FV-1\"", body);
        Assert.Contains("\"send_email\":false", body);
    }

    [Fact]
    public async Task Invoice_Create_SendsNewItemFieldsAndOmitsRateOfExcludedTaxes()
    {
        var handler = FakeHttpMessageHandler.Returning(HttpStatusCode.Created, "{}");
        var request = new CreateInvoiceRequest
        {
            CreatedTime = "10:30:00",
            Currency = new CreateCreditNoteCurrency { ExchangeRateDate = "2026-01-02" },
            Items =
            [
                new CreateInvoiceItem
                {
                    BrandNames = ["Marca"],
                    Taxes = [new CreateInvoiceItemTax { IsExcluded = true }],
                    AdditionalProperties = [new CreateInvoiceItemAdditionalProperty { Name = "MatriculaInmobiliaria", Value = "50C-1" }]
                }
            ]
        };

        await new FactusInvoiceClient(Http(handler)).CreateInvoiceAsync(request);

        var body = handler.RequestBodies[0];
        Assert.Contains("\"created_time\":\"10:30:00\"", body);
        Assert.Contains("\"exchange_rate_date\":\"2026-01-02\"", body);
        Assert.Contains("\"brand_names\":[\"Marca\"]", body);
        Assert.Contains("\"taxes\":[{\"is_excluded\":true}]", body);
        Assert.Contains("[{\"name\":\"MatriculaInmobiliaria\",\"value\":\"50C-1\"", body);
    }
}

using System.Net;
using Factus.SDK.Clients;
using Factus.SDK.Models.DocumentReception;
using Factus.SDK.Tests.TestHelpers;

namespace Factus.SDK.Tests;

public class FactusDocumentReceptionClientTests
{
    private static FactusDocumentReceptionClient BuildClient(FakeHttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.test") };
        return new FactusDocumentReceptionClient(httpClient);
    }

    [Fact]
    public async Task UploadReceivedBillAsync_PostsTrackIdToUploadRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"Solicitud exitosa\",\"data\":null}");
        var client = BuildClient(handler);

        var result = await client.UploadReceivedBillAsync(
            new FactusReceptionUploadRequest { TrackId = "abc123cufe" });

        Assert.Equal(HttpMethod.Post, handler.Requests[0].Method);
        Assert.Equal("/v2/receptions/upload", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Contains("\"track_id\":\"abc123cufe\"", handler.RequestBodies[0]);
        Assert.Equal("OK", result!.Status);
    }

    [Fact]
    public async Task GetReceivedBillsAsync_NoFilter_GetsReceptionsBillsRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"Solicitud exitosa\",\"data\":{\"data\":[]}}");
        var client = BuildClient(handler);

        var result = await client.GetReceivedBillsAsync();

        Assert.Equal(HttpMethod.Get, handler.Requests[0].Method);
        Assert.Equal("/v2/receptions/bills", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Empty(result!.Data.Data);
    }

    [Fact]
    public async Task GetReceivedBillsAsync_WithFilter_AppliesQueryParams()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"Solicitud exitosa\",\"data\":{\"data\":[{\"cufe\":\"xyz\",\"number\":\"FE-1\"}]}}");
        var client = BuildClient(handler);

        var result = await client.GetReceivedBillsAsync(
            new FactusReceivedBillsFilter { Cufe = "xyz", CompletedEvents = 0 });

        Assert.Equal(
            "page=1&filter[cufe]=xyz&filter[completed_events]=0",
            handler.Requests[0].RequestUri!.Query.TrimStart('?'));
        Assert.Equal("xyz", result!.Data.Data[0].Cufe);
        Assert.Equal("FE-1", result.Data.Data[0].Number);
    }

    [Fact]
    public async Task EmitReceptionEventAsync_PatchesEventRoute()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"Evento registrado\",\"data\":null}");
        var client = BuildClient(handler);

        var request = new FactusReceptionEventRequest
        {
            IdentificationDocumentCode = "13",
            Identification = "1234567890",
            FirstName = "Juan",
            LastName = "Pérez",
            JobTitle = "Gerente",
            OrganizationDepartment = "Compras"
        };

        var result = await client.EmitReceptionEventAsync("bill-42", "034", request);

        Assert.Equal(HttpMethod.Patch, handler.Requests[0].Method);
        Assert.Equal("/v2/receptions/bills/bill-42/radian/events/034", handler.Requests[0].RequestUri!.AbsolutePath);
        Assert.Equal("OK", result!.Status);
    }

    [Fact]
    public async Task EmitReceptionEventAsync_IncludesClaimConceptCodeWhenSet()
    {
        var handler = FakeHttpMessageHandler.Returning(
            HttpStatusCode.OK,
            "{\"status\":\"OK\",\"message\":\"Evento registrado\",\"data\":null}");
        var client = BuildClient(handler);

        var request = new FactusReceptionEventRequest
        {
            IdentificationDocumentCode = "13",
            Identification = "1234567890",
            FirstName = "Juan",
            LastName = "Pérez",
            JobTitle = "Gerente",
            OrganizationDepartment = "Compras",
            ClaimConceptCode = "01"
        };

        await client.EmitReceptionEventAsync("bill-42", "031", request);

        Assert.Contains("\"claim_concept_code\":\"01\"", handler.RequestBodies[0]);
    }
}

using System.Text.Json;
using System.Text.Json.Serialization;
using Factus.SDK.Models.Companies;
using Factus.SDK.Models.CreditNotes;
using Factus.SDK.Models.DebitNotes;
using Factus.SDK.Models.DocumentReception;
using Factus.SDK.Models.Invoices;
using Factus.SDK.Models.NumberingRanges;
using Factus.SDK.Models.SupportDocumentAdjustmentNotes;
using Factus.SDK.Models.SupportDocuments;
using Factus.SDK.Utils;

namespace Factus.SDK.Tests;

/// <summary>
/// Respuestas con la estructura que entrega el sandbox de Factus, que difiere de su documentación. Los
/// valores son inventados. Un campo que el SDK no modele hace fallar la prueba.
/// </summary>
public class RealResponsesTests
{
    private static readonly JsonSerializerOptions Strict = new(FactusJson.Default)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    private static T Read<T>(string name) => JsonSerializer.Deserialize<T>(
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Respuestas", $"{name}.json")), Strict)!;

    [Theory]
    [InlineData("facturas-listar", typeof(FactusInvoiceListResponse))]
    [InlineData("facturas-ver", typeof(FactusInvoiceResponse))]
    [InlineData("notas-credito-listar", typeof(FactusCreditNoteListResponse))]
    [InlineData("notas-credito-ver", typeof(FactusCreditNoteResponse))]
    [InlineData("notas-debito-listar", typeof(FactusDebitNoteListResponse))]
    [InlineData("notas-debito-ver", typeof(FactusDebitNoteResponse))]
    [InlineData("documentos-soporte-listar", typeof(FactusSupportDocumentListResponse))]
    [InlineData("documentos-soporte-ver", typeof(FactusSupportDocumentResponse))]
    [InlineData("notas-ajuste-soporte-listar", typeof(FactusAdjustmentNoteListResponse))]
    [InlineData("notas-ajuste-soporte-ver", typeof(FactusAdjustmentNoteResponse))]
    [InlineData("recepcion-listar", typeof(FactusReceivedBillsResponse))]
    [InlineData("recepcion-ver", typeof(FactusReceivedBillResponse))]
    [InlineData("rangos-listar", typeof(FactusNumberingRangeListResponse))]
    [InlineData("rangos-ver", typeof(FactusNumberingRangeResponse))]
    [InlineData("rangos-nomina-listar", typeof(FactusPayrollNumberingRangeListResponse))]
    [InlineData("rangos-nomina-ver", typeof(FactusPayrollNumberingRangeResponse))]
    [InlineData("empresa-ver", typeof(FactusCompanyResponse))]
    [InlineData("correo", typeof(FactusEmailContentResponse))]
    public void EveryField_IsModeled(string name, Type type)
    {
        var json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Respuestas", $"{name}.json"));

        Assert.NotNull(JsonSerializer.Deserialize(json, type, Strict));
    }

    [Fact]
    public void CreditNote_ReadsErrorListByRule_AndReferencedBill()
    {
        var note = Read<FactusCreditNoteResponse>("notas-credito-ver").Data;

        Assert.StartsWith("Regla: RUT01", note.Errors!["RUT01"]);
        Assert.Equal("texto-number", note.Bill!.Number);
        Assert.NotEmpty(note.Cude);
    }

    [Fact]
    public void DebitNote_ReadsNumericBoolean() =>
        Assert.True(Read<FactusDebitNoteResponse>("notas-debito-ver").Data.SendEmail);

    [Fact]
    public void Lists_ReadNestedItemsAndPagination()
    {
        var ranges = Read<FactusNumberingRangeListResponse>("rangos-listar").Data;

        Assert.Equal("7", Assert.Single(ranges.Data).Id);
        Assert.Equal(7, ranges.Pagination.Total);
    }

    [Fact]
    public void ReceivedBill_AcceptsEmptyListAsMissingClaim() =>
        Assert.Null(JsonSerializer.Deserialize<FactusReceivedBill>("""{"claim_concept":[]}""", Strict)!.ClaimConcept);

    [Fact]
    public void Company_ToUpdateRequest_KeepsCurrentData()
    {
        var request = Read<FactusCompanyResponse>("empresa-ver").Data!.ToUpdateRequest();

        Assert.Equal("texto-code", request.MunicipalityCode);
        Assert.Equal("texto-code", request.Responsibilities);
        Assert.Equal("texto-email", request.Email);
    }
}

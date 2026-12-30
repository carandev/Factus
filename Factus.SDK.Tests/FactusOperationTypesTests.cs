using Factus.SDK.Models.Invoices.Enums;

namespace Factus.SDK.Tests;

public class FactusOperationTypesTests
{
    [Theory]
    [InlineData(nameof(FactusOperationTypes.Standard), "10")]
    [InlineData(nameof(FactusOperationTypes.Mandates), "11")]
    [InlineData(nameof(FactusOperationTypes.Transport), "12")]
    [InlineData(nameof(FactusOperationTypes.HealthCufe), "SS-CUFE")]
    [InlineData(nameof(FactusOperationTypes.HealthCollection), "SS-Recaudo")]
    [InlineData(nameof(FactusOperationTypes.HealthReport), "SS-Reporte")]
    [InlineData(nameof(FactusOperationTypes.HealthWithoutContribution), "SS-SinAporte")]
    public void Constant_MatchesDocumentedCode(string constantName, string expectedCode)
    {
        var value = constantName switch
        {
            nameof(FactusOperationTypes.Standard) => FactusOperationTypes.Standard,
            nameof(FactusOperationTypes.Mandates) => FactusOperationTypes.Mandates,
            nameof(FactusOperationTypes.Transport) => FactusOperationTypes.Transport,
            nameof(FactusOperationTypes.HealthCufe) => FactusOperationTypes.HealthCufe,
            nameof(FactusOperationTypes.HealthCollection) => FactusOperationTypes.HealthCollection,
            nameof(FactusOperationTypes.HealthReport) => FactusOperationTypes.HealthReport,
            nameof(FactusOperationTypes.HealthWithoutContribution) => FactusOperationTypes.HealthWithoutContribution,
            _ => throw new InvalidOperationException($"Unmapped constant: {constantName}")
        };

        Assert.Equal(expectedCode, value);
    }

    [Fact]
    public void LegacyOperationTypeEnum_StillCompilesWithOriginalMembers()
    {
        Assert.Equal(10, (int)OperationType.Estandar);
        Assert.Equal(11, (int)OperationType.Mandatos);
        Assert.Equal(12, (int)OperationType.Transporte);
    }
}

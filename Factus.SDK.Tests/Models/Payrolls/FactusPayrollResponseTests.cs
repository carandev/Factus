using System.Text.Json;
using Factus.SDK.Models.Payrolls;
using Factus.SDK.Tests.TestHelpers;

namespace Factus.SDK.Tests.Models.Payrolls;

public class FactusPayrollResponseTests
{
    private const string JsonWithObjectAccrualsArrayDeductions = """
        {
          "status": "OK",
          "message": "ok",
          "data": {
            "reference_code": "NOM-1",
            "number": "NM1-1",
            "cune": "abc123cune",
            "qr": "https://example.test/qr",
            "total_accruals": "1500000.00",
            "total_deductions": "150000.00",
            "net_balance": "1350000.00",
            "is_validated": true,
            "validated_at": "2026-01-02 10:00:00",
            "created_at": "2026-01-01 09:00:00",
            "observation": "nomina de enero",
            "worker": {
              "identification_number": "123456789",
              "name": "Juan Perez",
              "identification_document": { "code": "13", "name": "Cédula de ciudadanía" },
              "municipality": { "code": "68679", "name": "San Gil" },
              "has_integral_salary": false,
              "salary": "1500000.00"
            },
            "settlement_period": {
              "settlement_start_date": "2026-01-01",
              "payroll_period": { "code": "5", "name": "Mensual" }
            },
            "payment": {
              "payment_method": { "code": "10", "name": "Efectivo" },
              "bank_name": null,
              "payment_dates": ["2026-01-15", "2026-01-30"]
            },
            "numbering_range": { "prefix": "NM1", "current": "1" },
            "company": { "nit": "900000000", "municipality": { "code": "68679", "department": { "code": "68" } } },
            "errors": [{ "NIE001": "a", "NIE002": "b" }, "suelto", { "NIE001": "c" }],
            "related_documents": [],
            "accruals": {
              "suel": { "amount": "1500000.00" }
            },
            "deductions": []
          }
        }
        """;

    [Fact]
    public void Deserialize_TypedTopLevelFields_ParseCorrectly()
    {
        var response = JsonSerializer.Deserialize<FactusPayrollResponse>(
            JsonWithObjectAccrualsArrayDeductions,
            PayrollJsonTestOptions.Default);

        Assert.NotNull(response);
        Assert.Equal("OK", response!.Status);
        Assert.Equal("ok", response.Message);
        Assert.Equal("NOM-1", response.Data.ReferenceCode);
        Assert.Equal("NM1-1", response.Data.Number);
        Assert.Equal("abc123cune", response.Data.Cune);
        Assert.Equal("https://example.test/qr", response.Data.Qr);
        Assert.Equal("1500000.00", response.Data.TotalAccruals);
        Assert.Equal("150000.00", response.Data.TotalDeductions);
        Assert.Equal("1350000.00", response.Data.NetBalance);
        Assert.True(response.Data.IsValidated);
        Assert.Equal("2026-01-02 10:00:00", response.Data.ValidatedAt);
        Assert.Equal("2026-01-01 09:00:00", response.Data.CreatedAt);
        Assert.Equal("nomina de enero", response.Data.Observation);
        Assert.NotNull(response.Data.Worker);
        Assert.Equal("123456789", response.Data.Worker!.IdentificationNumber);
        Assert.Equal("Juan Perez", response.Data.Worker.Name);
        Assert.Equal("13", response.Data.Worker.IdentificationDocument?.Code);
        Assert.Equal("San Gil", response.Data.Worker.Municipality?.Name);
        Assert.False(response.Data.Worker.HasIntegralSalary);
        Assert.Equal("5", response.Data.SettlementPeriod?.PayrollPeriod?.Code);
        Assert.Equal(["2026-01-15", "2026-01-30"], response.Data.Payment!.PaymentDates!);
        Assert.Equal("NM1", response.Data.NumberingRange?.Prefix);
        Assert.Equal("68", response.Data.Company?.Municipality?.Department.Code);
        Assert.Equal(["NIE001", "NIE002", "1", "NIE001#2"], response.Data.Errors!.Keys);
    }

    [Fact]
    public void Deserialize_AccrualsAsJsonObject_StaysAsJsonElementObject()
    {
        var response = JsonSerializer.Deserialize<FactusPayrollResponse>(
            JsonWithObjectAccrualsArrayDeductions,
            PayrollJsonTestOptions.Default);

        Assert.NotNull(response!.Data.Accruals);
        Assert.Equal(JsonValueKind.Object, response.Data.Accruals!.Value.ValueKind);
        Assert.Equal(
            "1500000.00",
            response.Data.Accruals.Value.GetProperty("suel").GetProperty("amount").GetString());
    }

    [Fact]
    public void Deserialize_DeductionsAsJsonArray_StaysAsJsonElementArray()
    {
        var response = JsonSerializer.Deserialize<FactusPayrollResponse>(
            JsonWithObjectAccrualsArrayDeductions,
            PayrollJsonTestOptions.Default);

        Assert.NotNull(response!.Data.Deductions);
        Assert.Equal(JsonValueKind.Array, response.Data.Deductions!.Value.ValueKind);
    }

    [Fact]
    public void Deserialize_AccrualsAsEmptyJsonArray_StaysAsJsonElementArray()
    {
        const string json = """
            {
              "status": "OK",
              "message": "ok",
              "data": {
                "reference_code": "NOM-2",
                "number": "NM1-2",
                "accruals": [],
                "deductions": {}
              }
            }
            """;

        var response = JsonSerializer.Deserialize<FactusPayrollResponse>(json, PayrollJsonTestOptions.Default);

        Assert.NotNull(response!.Data.Accruals);
        Assert.Equal(JsonValueKind.Array, response.Data.Accruals!.Value.ValueKind);
        Assert.NotNull(response.Data.Deductions);
        Assert.Equal(JsonValueKind.Object, response.Data.Deductions!.Value.ValueKind);
    }
}

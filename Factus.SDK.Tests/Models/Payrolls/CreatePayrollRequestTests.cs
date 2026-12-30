using System.Text.Json;
using Factus.SDK.Models.Payrolls;
using Factus.SDK.Tests.TestHelpers;

namespace Factus.SDK.Tests.Models.Payrolls;

public class CreatePayrollRequestTests
{
    private static CreatePayrollRequest BuildFullRequest() => new()
    {
        ReferenceCode = "NME1",
        Observation = "Nomina de prueba",
        NumberingRangeId = "01HXYZABC0000000000000000",
        SettlementPeriod = new CreatePayrollSettlementPeriod
        {
            Month = "1",
            Year = "2024",
            PayrollPeriodCode = "4"
        },
        Payment = new CreatePayrollPayment
        {
            PaymentMethodCode = "42",
            BankName = "Banco de prueba",
            AccountType = "AH",
            AccountNumber = "1234567890",
            PaymentDates = ["2024-01-15", "2024-01-31"]
        },
        Worker = new CreatePayrollWorker
        {
            IdentificationDocumentCode = "CC",
            IdentificationNumber = "123456789",
            FirstName = "Juan",
            FirstSurname = "Perez",
            SecondSurname = "Gomez",
            Address = "Calle 1 # 2-3",
            CountryCode = "CO",
            MunicipalityCode = "11001",
            HasIntegralSalary = false,
            HasHighRisk = false,
            WorkerSubtype = "1",
            ContractType = "1",
            EmployeeCode = "EMP-1",
            WorkerTypeCode = "1",
            Salary = "2000000",
            EntryDate = "2023-01-01",
            DaysWorked = 30
        },
        Accruals = new CreatePayrollAccruals(),
        Deductions = new CreatePayrollDeductions()
    };

    [Fact]
    public void Serialize_AllTopLevelFieldsSet_SerializesSnakeCaseKeys()
    {
        var request = BuildFullRequest();

        var json = JsonSerializer.Serialize(request, PayrollJsonTestOptions.Default);

        Assert.Contains("\"reference_code\":\"NME1\"", json);
        Assert.Contains("\"observation\":\"Nomina de prueba\"", json);
        Assert.Contains("\"numbering_range_id\":\"01HXYZABC0000000000000000\"", json);
        Assert.Contains("\"settlement_period\":{", json);
        Assert.Contains("\"payment\":{", json);
        Assert.Contains("\"worker\":{", json);
        Assert.Contains("\"accruals\":{", json);
        Assert.Contains("\"deductions\":{", json);
    }

    [Fact]
    public void Serialize_SettlementPeriod_SerializesSnakeCaseKeys()
    {
        var request = BuildFullRequest();

        var json = JsonSerializer.Serialize(request, PayrollJsonTestOptions.Default);

        Assert.Contains("\"month\":\"1\"", json);
        Assert.Contains("\"year\":\"2024\"", json);
        Assert.Contains("\"payroll_period_code\":\"4\"", json);
    }

    [Fact]
    public void Serialize_Payment_SerializesSnakeCaseKeys()
    {
        var request = BuildFullRequest();

        var json = JsonSerializer.Serialize(request, PayrollJsonTestOptions.Default);

        Assert.Contains("\"payment_method_code\":\"42\"", json);
        Assert.Contains("\"bank_name\":\"Banco de prueba\"", json);
        Assert.Contains("\"account_type\":\"AH\"", json);
        Assert.Contains("\"account_number\":\"1234567890\"", json);
        Assert.Contains("\"payment_dates\":[\"2024-01-15\",\"2024-01-31\"]", json);
    }

    [Fact]
    public void Serialize_Worker_SerializesSnakeCaseKeys()
    {
        var request = BuildFullRequest();

        var json = JsonSerializer.Serialize(request, PayrollJsonTestOptions.Default);

        Assert.Contains("\"identification_document_code\":\"CC\"", json);
        Assert.Contains("\"identification_number\":\"123456789\"", json);
        Assert.Contains("\"first_name\":\"Juan\"", json);
        Assert.Contains("\"first_surname\":\"Perez\"", json);
        Assert.Contains("\"second_surname\":\"Gomez\"", json);
        Assert.Contains("\"address\":\"Calle 1 # 2-3\"", json);
        Assert.Contains("\"country_code\":\"CO\"", json);
        Assert.Contains("\"municipality_code\":\"11001\"", json);
        Assert.Contains("\"has_integral_salary\":false", json);
        Assert.Contains("\"has_high_risk\":false", json);
        Assert.Contains("\"worker_subtype\":\"1\"", json);
        Assert.Contains("\"contract_type\":\"1\"", json);
        Assert.Contains("\"employee_code\":\"EMP-1\"", json);
        Assert.Contains("\"worker_type_code\":\"1\"", json);
        Assert.Contains("\"salary\":\"2000000\"", json);
        Assert.Contains("\"entry_date\":\"2023-01-01\"", json);
        Assert.Contains("\"days_worked\":30", json);
    }

    [Fact]
    public void Serialize_MinimalRequest_OmitsNullTopLevelKeys()
    {
        var request = new CreatePayrollRequest
        {
            ReferenceCode = "NME1"
        };

        var json = JsonSerializer.Serialize(request, PayrollJsonTestOptions.Default);

        Assert.Equal("{\"reference_code\":\"NME1\"}", json);
    }

    [Fact]
    public void Serialize_NullDeductions_OmitsDeductionsKey()
    {
        var request = BuildFullRequest();
        request.Deductions = null;

        var json = JsonSerializer.Serialize(request, PayrollJsonTestOptions.Default);

        Assert.DoesNotContain("\"deductions\"", json);
    }

    [Fact]
    public void Serialize_NumberingRangeId_SerializesAsJsonString()
    {
        // NumberingRangeId is a ULID-style string, not an integer like invoices' NumberingRangeId.
        var request = new CreatePayrollRequest
        {
            ReferenceCode = "NME1",
            NumberingRangeId = "01HXYZABC0000000000000000"
        };

        var json = JsonSerializer.Serialize(request, PayrollJsonTestOptions.Default);

        Assert.Contains("\"numbering_range_id\":\"01HXYZABC0000000000000000\"", json);
    }
}

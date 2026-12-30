using System.Text.Json;
using Factus.SDK.Models.Payrolls;
using Factus.SDK.Tests.TestHelpers;

namespace Factus.SDK.Tests.Models.Payrolls;

public class CreatePayrollDeductionsTests
{
    [Fact]
    public void Serialize_ObjectShapedAmountCategories_SerializeAsObjects()
    {
        var deductions = new CreatePayrollDeductions
        {
            VoluntaryPensionContribution = new PayrollDeductionAmount { Amount = "1" },
            WithholdingTax = new PayrollDeductionAmount { Amount = "2" },
            ConstructionSavingsAccount = new PayrollDeductionAmount { Amount = "3" },
            Cooperative = new PayrollDeductionAmount { Amount = "4" },
            Garnishment = new PayrollDeductionAmount { Amount = "5" },
            SupplementaryHealthPlan = new PayrollDeductionAmount { Amount = "6" },
            Education = new PayrollDeductionAmount { Amount = "7" },
            Reimbursement = new PayrollDeductionAmount { Amount = "8" },
            Debt = new PayrollDeductionAmount { Amount = "9" }
        };

        var json = JsonSerializer.Serialize(deductions, PayrollJsonTestOptions.Default);

        Assert.Contains("\"pevo\":{\"amount\":\"1\"}", json);
        Assert.Contains("\"rete\":{\"amount\":\"2\"}", json);
        Assert.Contains("\"afco\":{\"amount\":\"3\"}", json);
        Assert.Contains("\"coop\":{\"amount\":\"4\"}", json);
        Assert.Contains("\"emba\":{\"amount\":\"5\"}", json);
        Assert.Contains("\"plan\":{\"amount\":\"6\"}", json);
        Assert.Contains("\"educ\":{\"amount\":\"7\"}", json);
        Assert.Contains("\"rein\":{\"amount\":\"8\"}", json);
        Assert.Contains("\"deud\":{\"amount\":\"9\"}", json);
    }

    [Fact]
    public void Serialize_ArrayShapedAmountCategories_SerializeAsArrays()
    {
        var deductions = new CreatePayrollDeductions
        {
            Sanctions = [new PayrollDeductionAmount { Amount = "1" }],
            ThirdPartyDeduction = [new PayrollDeductionAmount { Amount = "2" }],
            Advance = [new PayrollDeductionAmount { Amount = "3" }],
            OtherDeductions = [new PayrollDeductionAmount { Amount = "4" }]
        };

        var json = JsonSerializer.Serialize(deductions, PayrollJsonTestOptions.Default);

        Assert.Contains("\"sanc\":[{\"amount\":\"1\"}]", json);
        Assert.Contains("\"terc\":[{\"amount\":\"2\"}]", json);
        Assert.Contains("\"anti\":[{\"amount\":\"3\"}]", json);
        Assert.Contains("\"otra\":[{\"amount\":\"4\"}]", json);
    }

    [Fact]
    public void Serialize_LibrCategory_SerializesAsDescribedAmountArray()
    {
        var deductions = new CreatePayrollDeductions
        {
            PayrollLoan = [new PayrollDeductionDescribedAmount { Amount = "1", Description = "x" }]
        };

        var json = JsonSerializer.Serialize(deductions, PayrollJsonTestOptions.Default);

        Assert.Contains("\"libr\":[{\"amount\":\"1\",\"description\":\"x\"}]", json);
    }

    [Fact]
    public void Serialize_ObjectShapedPercentageCategories_SerializeAsObjects()
    {
        var deductions = new CreatePayrollDeductions
        {
            Health = new PayrollDeductionPercentageAmount { Percentage = "4.00", Amount = "1" },
            Pension = new PayrollDeductionPercentageAmount { Percentage = "4.00", Amount = "2" },
            PensionSolidarityFund = new PayrollDeductionPercentageAmount { Percentage = "1.00", Amount = "3" }
        };

        var json = JsonSerializer.Serialize(deductions, PayrollJsonTestOptions.Default);

        Assert.Contains("\"salu\":{\"percentage\":\"4.00\",\"amount\":\"1\"}", json);
        Assert.Contains("\"pens\":{\"percentage\":\"4.00\",\"amount\":\"2\"}", json);
        Assert.Contains("\"dedu\":{\"percentage\":\"1.00\",\"amount\":\"3\"}", json);
    }

    [Fact]
    public void Serialize_SindCategory_SerializesAsPercentageAmountArray()
    {
        var deductions = new CreatePayrollDeductions
        {
            UnionDues = [new PayrollDeductionPercentageAmount { Percentage = "1.00", Amount = "1" }]
        };

        var json = JsonSerializer.Serialize(deductions, PayrollJsonTestOptions.Default);

        Assert.Contains("\"sind\":[{\"percentage\":\"1.00\",\"amount\":\"1\"}]", json);
    }

    [Fact]
    public void Serialize_AllCategoriesNull_SerializesAsEmptyObject()
    {
        var deductions = new CreatePayrollDeductions();

        var json = JsonSerializer.Serialize(deductions, PayrollJsonTestOptions.Default);

        Assert.Equal("{}", json);
    }
}

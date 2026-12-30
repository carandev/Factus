using System.Text.Json;
using Factus.SDK.Models.Payrolls;
using Factus.SDK.Tests.TestHelpers;

namespace Factus.SDK.Tests.Models.Payrolls;

public class CreatePayrollAccrualsTests
{
    [Fact]
    public void Serialize_ObjectShapedAmountCategories_SerializeAsObjects()
    {
        var accruals = new CreatePayrollAccruals
        {
            Salary = new PayrollAccrualAmount { Amount = "1" },
            ClothingAllowance = new PayrollAccrualAmount { Amount = "2" },
            SustenanceSupport = new PayrollAccrualAmount { Amount = "3" },
            Telework = new PayrollAccrualAmount { Amount = "4" },
            RetroactivePay = new PayrollAccrualAmount { Amount = "5" },
            Severance = new PayrollAccrualAmount { Amount = "6" },
            Reimbursement = new PayrollAccrualAmount { Amount = "7" }
        };

        var json = JsonSerializer.Serialize(accruals, PayrollJsonTestOptions.Default);

        Assert.Contains("\"suel\":{\"amount\":\"1\"}", json);
        Assert.Contains("\"dota\":{\"amount\":\"2\"}", json);
        Assert.Contains("\"apoy\":{\"amount\":\"3\"}", json);
        Assert.Contains("\"tele\":{\"amount\":\"4\"}", json);
        Assert.Contains("\"reti\":{\"amount\":\"5\"}", json);
        Assert.Contains("\"inde\":{\"amount\":\"6\"}", json);
        Assert.Contains("\"rein\":{\"amount\":\"7\"}", json);
    }

    [Fact]
    public void Serialize_ArrayShapedAmountCategories_SerializeAsArrays()
    {
        var accruals = new CreatePayrollAccruals
        {
            Bonuses = [new PayrollAccrualAmount { Amount = "1" }],
            SalaryBonus = [new PayrollAccrualAmount { Amount = "2" }],
            TransportationAllowance = [new PayrollAccrualAmount { Amount = "3" }],
            Compensation = [new PayrollAccrualAmount { Amount = "4" }],
            Allowances = [new PayrollAccrualAmount { Amount = "5" }],
            Commissions = [new PayrollAccrualAmount { Amount = "6" }],
            ThirdPartyPayment = [new PayrollAccrualAmount { Amount = "7" }],
            Advance = [new PayrollAccrualAmount { Amount = "8" }]
        };

        var json = JsonSerializer.Serialize(accruals, PayrollJsonTestOptions.Default);

        Assert.Contains("\"boni\":[{\"amount\":\"1\"}]", json);
        Assert.Contains("\"bono\":[{\"amount\":\"2\"}]", json);
        Assert.Contains("\"tra\":[{\"amount\":\"3\"}]", json);
        Assert.Contains("\"comp\":[{\"amount\":\"4\"}]", json);
        Assert.Contains("\"auxi\":[{\"amount\":\"5\"}]", json);
        Assert.Contains("\"comi\":[{\"amount\":\"6\"}]", json);
        Assert.Contains("\"terc\":[{\"amount\":\"7\"}]", json);
        Assert.Contains("\"anti\":[{\"amount\":\"8\"}]", json);
    }

    [Fact]
    public void Serialize_OtroCategory_SerializesAsDescribedAmountArray()
    {
        var accruals = new CreatePayrollAccruals
        {
            OtherConcepts = [new PayrollAccrualDescribedAmount { Amount = "1", Description = "x" }]
        };

        var json = JsonSerializer.Serialize(accruals, PayrollJsonTestOptions.Default);

        Assert.Contains("\"otro\":[{\"amount\":\"1\",\"description\":\"x\"}]", json);
    }

    [Fact]
    public void Serialize_CesaCategory_SerializesAsPercentageAmountArray()
    {
        var accruals = new CreatePayrollAccruals
        {
            SeveranceFund = [new PayrollAccrualPercentageAmount { Amount = "1", Percentage = "12.00" }]
        };

        var json = JsonSerializer.Serialize(accruals, PayrollJsonTestOptions.Default);

        Assert.Contains("\"cesa\":[{\"amount\":\"1\",\"percentage\":\"12.00\"}]", json);
    }

    [Fact]
    public void Serialize_PrimCategory_SerializesAsQuantifiedAmountObject()
    {
        var accruals = new CreatePayrollAccruals
        {
            ServiceBonus = new PayrollAccrualQuantifiedAmount { Quantity = 30, Amount = "1" }
        };

        var json = JsonSerializer.Serialize(accruals, PayrollJsonTestOptions.Default);

        Assert.Contains("\"prim\":{\"quantity\":30,\"amount\":\"1\"}", json);
    }

    [Fact]
    public void Serialize_QuantifiedArrayCategories_SerializeAsQuantifiedAmountArrays()
    {
        var accruals = new CreatePayrollAccruals
        {
            Leave = [new PayrollAccrualQuantifiedAmount { Quantity = 1, Amount = "1" }],
            Vacation = [new PayrollAccrualQuantifiedAmount { Quantity = 2, Amount = "2" }],
            Incapacity = [new PayrollAccrualQuantifiedAmount { Quantity = 3, Amount = "3" }],
            LegalStrike = [new PayrollAccrualQuantifiedAmount { Quantity = 4 }]
        };

        var json = JsonSerializer.Serialize(accruals, PayrollJsonTestOptions.Default);

        Assert.Contains("\"lice\":[{\"quantity\":1,\"amount\":\"1\"}]", json);
        Assert.Contains("\"vaca\":[{\"quantity\":2,\"amount\":\"2\"}]", json);
        Assert.Contains("\"inca\":[{\"quantity\":3,\"amount\":\"3\"}]", json);
        Assert.Contains("\"huel\":[{\"quantity\":4}]", json);
    }

    [Fact]
    public void Serialize_HoraCategory_SerializesAsOvertimeArray()
    {
        var accruals = new CreatePayrollAccruals
        {
            Overtime = [new PayrollOvertime { Quantity = 1, Amount = "1" }]
        };

        var json = JsonSerializer.Serialize(accruals, PayrollJsonTestOptions.Default);

        Assert.Contains("\"hora\":[{\"quantity\":1,\"amount\":\"1\"}]", json);
    }

    [Fact]
    public void Serialize_AllCategoriesNull_SerializesAsEmptyObject()
    {
        var accruals = new CreatePayrollAccruals();

        var json = JsonSerializer.Serialize(accruals, PayrollJsonTestOptions.Default);

        Assert.Equal("{}", json);
    }
}

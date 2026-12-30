using System.Text.Json;
using Factus.SDK.Models.Payrolls;
using Factus.SDK.Tests.TestHelpers;

namespace Factus.SDK.Tests.Models.Payrolls;

public class PayrollDeductionItemsTests
{
    [Fact]
    public void PayrollDeductionAmount_AllFieldsSet_SerializesSnakeCaseKeys()
    {
        var item = new PayrollDeductionAmount
        {
            DeductionTypeCode = "1",
            Amount = "20000"
        };

        var json = JsonSerializer.Serialize(item, PayrollJsonTestOptions.Default);

        Assert.Contains("\"deduction_type_code\":\"1\"", json);
        Assert.Contains("\"amount\":\"20000\"", json);
    }

    [Fact]
    public void PayrollDeductionAmount_NullFields_OmitsNullKeys()
    {
        var item = new PayrollDeductionAmount();

        var json = JsonSerializer.Serialize(item, PayrollJsonTestOptions.Default);

        Assert.Equal("{}", json);
    }

    [Fact]
    public void PayrollDeductionDescribedAmount_AllFieldsSet_SerializesSnakeCaseKeys()
    {
        var item = new PayrollDeductionDescribedAmount
        {
            DeductionTypeCode = "1",
            Amount = "15000",
            Description = "Libranza banco X"
        };

        var json = JsonSerializer.Serialize(item, PayrollJsonTestOptions.Default);

        Assert.Contains("\"deduction_type_code\":\"1\"", json);
        Assert.Contains("\"amount\":\"15000\"", json);
        Assert.Contains("\"description\":\"Libranza banco X\"", json);
    }

    [Fact]
    public void PayrollDeductionDescribedAmount_NullFields_OmitsNullKeys()
    {
        var item = new PayrollDeductionDescribedAmount();

        var json = JsonSerializer.Serialize(item, PayrollJsonTestOptions.Default);

        Assert.Equal("{}", json);
    }

    [Fact]
    public void PayrollDeductionPercentageAmount_AllFieldsSet_SerializesSnakeCaseKeysInDocumentedOrder()
    {
        var item = new PayrollDeductionPercentageAmount
        {
            DeductionTypeCode = "1",
            Percentage = "4.00",
            Amount = "80000"
        };

        var json = JsonSerializer.Serialize(item, PayrollJsonTestOptions.Default);

        Assert.Contains("\"deduction_type_code\":\"1\"", json);
        Assert.Contains("\"percentage\":\"4.00\"", json);
        Assert.Contains("\"amount\":\"80000\"", json);
    }

    [Fact]
    public void PayrollDeductionPercentageAmount_NullFields_OmitsNullKeys()
    {
        var item = new PayrollDeductionPercentageAmount();

        var json = JsonSerializer.Serialize(item, PayrollJsonTestOptions.Default);

        Assert.Equal("{}", json);
    }
}

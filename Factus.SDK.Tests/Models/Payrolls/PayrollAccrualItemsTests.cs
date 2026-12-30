using System.Text.Json;
using Factus.SDK.Models.Payrolls;
using Factus.SDK.Tests.TestHelpers;

namespace Factus.SDK.Tests.Models.Payrolls;

public class PayrollAccrualItemsTests
{
    [Fact]
    public void PayrollAccrualAmount_AllFieldsSet_SerializesSnakeCaseKeys()
    {
        var item = new PayrollAccrualAmount
        {
            AccrualTypeCode = "1",
            Amount = "1000000"
        };

        var json = JsonSerializer.Serialize(item, PayrollJsonTestOptions.Default);

        Assert.Contains("\"accrual_type_code\":\"1\"", json);
        Assert.Contains("\"amount\":\"1000000\"", json);
    }

    [Fact]
    public void PayrollAccrualAmount_NullFields_OmitsNullKeys()
    {
        var item = new PayrollAccrualAmount();

        var json = JsonSerializer.Serialize(item, PayrollJsonTestOptions.Default);

        Assert.Equal("{}", json);
    }

    [Fact]
    public void PayrollAccrualDescribedAmount_AllFieldsSet_SerializesSnakeCaseKeys()
    {
        var item = new PayrollAccrualDescribedAmount
        {
            AccrualTypeCode = "1",
            Amount = "50000",
            Description = "Otro concepto"
        };

        var json = JsonSerializer.Serialize(item, PayrollJsonTestOptions.Default);

        Assert.Contains("\"accrual_type_code\":\"1\"", json);
        Assert.Contains("\"amount\":\"50000\"", json);
        Assert.Contains("\"description\":\"Otro concepto\"", json);
    }

    [Fact]
    public void PayrollAccrualDescribedAmount_NullFields_OmitsNullKeys()
    {
        var item = new PayrollAccrualDescribedAmount();

        var json = JsonSerializer.Serialize(item, PayrollJsonTestOptions.Default);

        Assert.Equal("{}", json);
    }

    [Fact]
    public void PayrollAccrualPercentageAmount_AllFieldsSet_SerializesSnakeCaseKeys()
    {
        var item = new PayrollAccrualPercentageAmount
        {
            AccrualTypeCode = "2",
            Amount = "12000",
            Percentage = "12.00"
        };

        var json = JsonSerializer.Serialize(item, PayrollJsonTestOptions.Default);

        Assert.Contains("\"accrual_type_code\":\"2\"", json);
        Assert.Contains("\"amount\":\"12000\"", json);
        Assert.Contains("\"percentage\":\"12.00\"", json);
    }

    [Fact]
    public void PayrollAccrualPercentageAmount_NullFields_OmitsNullKeys()
    {
        var item = new PayrollAccrualPercentageAmount();

        var json = JsonSerializer.Serialize(item, PayrollJsonTestOptions.Default);

        Assert.Equal("{}", json);
    }

    [Fact]
    public void PayrollAccrualQuantifiedAmount_AllFieldsSet_SerializesSnakeCaseKeysAndIntegerQuantity()
    {
        var item = new PayrollAccrualQuantifiedAmount
        {
            AccrualTypeCode = "1",
            Quantity = 15,
            Amount = "300000",
            StartDate = "2024-01-01",
            EndDate = "2024-01-15"
        };

        var json = JsonSerializer.Serialize(item, PayrollJsonTestOptions.Default);

        Assert.Contains("\"accrual_type_code\":\"1\"", json);
        Assert.Contains("\"quantity\":15", json);
        Assert.Contains("\"amount\":\"300000\"", json);
        Assert.Contains("\"start_date\":\"2024-01-01\"", json);
        Assert.Contains("\"end_date\":\"2024-01-15\"", json);
    }

    [Fact]
    public void PayrollAccrualQuantifiedAmount_NullFields_OmitsNullKeys()
    {
        var item = new PayrollAccrualQuantifiedAmount();

        var json = JsonSerializer.Serialize(item, PayrollJsonTestOptions.Default);

        Assert.Equal("{}", json);
    }

    [Fact]
    public void PayrollAccrualQuantifiedAmount_NoAmount_OmitsAmountKey()
    {
        // Covers the "huel" (legal strike) category, which never sends an amount per design.
        var item = new PayrollAccrualQuantifiedAmount
        {
            AccrualTypeCode = "1",
            Quantity = 2,
            StartDate = "2024-01-01",
            EndDate = "2024-01-02"
        };

        var json = JsonSerializer.Serialize(item, PayrollJsonTestOptions.Default);

        Assert.DoesNotContain("\"amount\"", json);
    }

    [Fact]
    public void PayrollOvertime_AllFieldsSet_SerializesSnakeCaseKeysAndIntegerQuantity()
    {
        var item = new PayrollOvertime
        {
            AccrualTypeCode = "1",
            Quantity = 3,
            Percentage = "25.00",
            Amount = "45000",
            StartDate = "2024-01-01 08:00:00",
            EndDate = "2024-01-01 11:00:00"
        };

        var json = JsonSerializer.Serialize(item, PayrollJsonTestOptions.Default);

        Assert.Contains("\"accrual_type_code\":\"1\"", json);
        Assert.Contains("\"quantity\":3", json);
        Assert.Contains("\"percentage\":\"25.00\"", json);
        Assert.Contains("\"amount\":\"45000\"", json);
        Assert.Contains("\"start_date\":\"2024-01-01 08:00:00\"", json);
        Assert.Contains("\"end_date\":\"2024-01-01 11:00:00\"", json);
    }

    [Fact]
    public void PayrollOvertime_NullFields_OmitsNullKeys()
    {
        var item = new PayrollOvertime();

        var json = JsonSerializer.Serialize(item, PayrollJsonTestOptions.Default);

        Assert.Equal("{}", json);
    }
}

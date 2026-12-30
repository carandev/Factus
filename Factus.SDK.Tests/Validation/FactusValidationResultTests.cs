using Factus.SDK.Validation;

namespace Factus.SDK.Tests.Validation;

public class FactusValidationResultTests
{
    [Fact]
    public void IsValid_NoErrors_ReturnsTrue()
    {
        var result = new FactusValidationResult([]);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void IsValid_WithErrors_ReturnsFalse()
    {
        var error = new FactusValidationError("health.required", "health", "Health is required");
        var result = new FactusValidationResult([error]);

        Assert.False(result.IsValid);
        var single = Assert.Single(result.Errors);
        Assert.Equal("health.required", single.Code);
        Assert.Equal("health", single.Path);
        Assert.Equal("Health is required", single.Message);
    }
}

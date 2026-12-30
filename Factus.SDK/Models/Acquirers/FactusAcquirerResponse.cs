namespace Factus.SDK.Models.Acquirers;

public sealed class FactusAcquirerResponse
{
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public FactusAcquirerData Data { get; set; } = new();
}

public sealed class FactusAcquirerData
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

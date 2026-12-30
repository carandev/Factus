using System.Text.Json;
using Factus.SDK.Utils;

namespace Factus.SDK.Tests.TestHelpers;

/// <summary>Las mismas opciones JSON que usa el SDK.</summary>
internal static class PayrollJsonTestOptions
{
    public static readonly JsonSerializerOptions Default = FactusJson.Default;
}

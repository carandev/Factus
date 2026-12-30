using Factus.SDK.Contracts;
using Factus.SDK.Helpers;
using Factus.SDK.Models.Invoices;
using Factus.SDK.Utils;

namespace Factus.SDK.Clients;

public sealed class FactusDocumentClient : IFactusDocumentClient
{
    private readonly HttpClient _httpClient;

    public FactusDocumentClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<FactusInvoiceXmlResponse?> DownloadXmlAsync(
        string trackId,
        CancellationToken cancellationToken = default)
    {
        var url = $"{FactusRoutes.Documents}/{Uri.EscapeDataString(trackId)}/download-xml";
        using var response = await _httpClient.GetAsync(url, cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusInvoiceXmlResponse>(response, content);
    }
}

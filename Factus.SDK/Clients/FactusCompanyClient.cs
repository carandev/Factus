using Factus.SDK.Contracts;
using Factus.SDK.Helpers;
using Factus.SDK.Models.Companies;
using Factus.SDK.Utils;

namespace Factus.SDK.Clients;

public sealed class FactusCompanyClient : IFactusCompanyClient
{
    private readonly HttpClient _httpClient;

    public FactusCompanyClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public Task<FactusCompanyResponse?> GetCompanyAsync(CancellationToken cancellationToken = default)
    {
        return _httpClient.GetFromFactusJsonAsync<FactusCompanyResponse>(FactusRoutes.Companies, cancellationToken);
    }

    public async Task<FactusCompanyResponse?> UpdateCompanyAsync(
        UpdateCompanyRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PutAsFactusJsonAsync(
            FactusRoutes.Companies,
            request,
            cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusCompanyResponse>(response, content);
    }

    public async Task<FactusUpdateLogoResponse?> UpdateLogoAsync(
        Stream imageContent,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        using var form = new MultipartFormDataContent();
        using var streamContent = new StreamContent(imageContent);
        form.Add(streamContent, "image", fileName);

        using var response = await _httpClient.PostAsync(
            $"{FactusRoutes.Companies}/logo",
            form,
            cancellationToken);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        return FactusResponseParser.ParseOrThrow<FactusUpdateLogoResponse>(response, content);
    }
}

using System.Net.Http.Headers;
using Factus.SDK.Contracts;

namespace Factus.SDK.Helpers;

public sealed class FactusAuthHeaderHandler : DelegatingHandler
{
    private readonly IFactusTokenProvider _tokenProvider;

    public FactusAuthHeaderHandler(IFactusTokenProvider tokenProvider)
    {
        _tokenProvider = tokenProvider;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var token = await _tokenProvider.GetAccessTokenAsync(cancellationToken);

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return await base.SendAsync(request, cancellationToken);
    }
}
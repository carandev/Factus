using System.Net;

namespace Factus.SDK.Tests.TestHelpers;

internal sealed class DisposeTrackingResponseMessage : HttpResponseMessage
{
    public bool WasDisposed { get; private set; }

    public DisposeTrackingResponseMessage(HttpStatusCode statusCode) : base(statusCode) { }

    protected override void Dispose(bool disposing)
    {
        WasDisposed = true;
        base.Dispose(disposing);
    }
}

internal sealed class FakeHttpMessageHandler : HttpMessageHandler
{
    private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;

    public List<HttpRequestMessage> Requests { get; } = [];
    public int CallCount { get; private set; }
    public List<DisposeTrackingResponseMessage> Responses { get; } = [];

    // Captured eagerly, before the caller's `using` blocks dispose the request/content — reading
    // `Requests[i].Content` afterwards is unreliable since HttpRequestMessage.Dispose() disposes its Content too.
    public List<Dictionary<string, string>?> RequestFormFields { get; } = [];

    // Captured eagerly for the same reason as RequestFormFields: JsonContent serializes lazily and
    // the content is disposed by the caller's `using` block before assertions could read it otherwise.
    public List<string?> RequestBodies { get; } = [];

    public FakeHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
    {
        _responder = responder;
    }

    public static FakeHttpMessageHandler Returning(HttpStatusCode statusCode, string content) =>
        new(_ => new DisposeTrackingResponseMessage(statusCode)
        {
            Content = new StringContent(content)
        });

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        CallCount++;
        Requests.Add(request);

        RequestBodies.Add(request.Content is null
            ? null
            : await request.Content.ReadAsStringAsync(cancellationToken));

        if (request.Content is MultipartFormDataContent form)
        {
            var fields = new Dictionary<string, string>();
            foreach (var part in form)
            {
                var name = part.Headers.ContentDisposition?.Name?.Trim('"');
                if (name is not null)
                    fields[name] = await part.ReadAsStringAsync(cancellationToken);
            }
            RequestFormFields.Add(fields);
        }
        else
        {
            RequestFormFields.Add(null);
        }

        var response = _responder(request);
        if (response is DisposeTrackingResponseMessage tracked)
            Responses.Add(tracked);
        return response;
    }
}

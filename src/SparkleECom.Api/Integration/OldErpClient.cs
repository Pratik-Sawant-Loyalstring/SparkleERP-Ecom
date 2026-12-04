using System.Text;
using System.Text.RegularExpressions;

namespace SparkleECom.Api.Integration;

public class OldErpClient
{
    private static readonly Regex SafePath = new(@"^api/[A-Za-z0-9][A-Za-z0-9_./-]*$", RegexOptions.Compiled);
    private readonly HttpClient _http;

    public OldErpClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<ErpCallResult> SendAsync(HttpMethod method, string relativePath, string jsonBody, string authorization, CancellationToken cancellationToken)
    {
        var path = (relativePath ?? "").Trim().TrimStart('/');
        if (path.Contains("..", StringComparison.Ordinal) || !SafePath.IsMatch(path))
            throw new InvalidOperationException("ERP path must stay under api/ on the old service.");

        var request = new HttpRequestMessage(method, path);
        if (!string.IsNullOrWhiteSpace(authorization))
            request.Headers.TryAddWithoutValidation("Authorization", authorization);
        if (jsonBody != null && method != HttpMethod.Get && method != HttpMethod.Head)
            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

        HttpResponseMessage response;
        try
        {
            response = await _http.SendAsync(request, cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            throw new InvalidOperationException("The old ERP API did not respond. Check OldErp:BaseUrl.", ex);
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        return new ErpCallResult((int)response.StatusCode, body);
    }
}

public record ErpCallResult(int StatusCode, string Body);

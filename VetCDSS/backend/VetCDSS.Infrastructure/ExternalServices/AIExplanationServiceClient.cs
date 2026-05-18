using System.Net.Http.Json;

namespace VetCDSS.Infrastructure.ExternalServices;

public class AIExplanationServiceClient : IAIExplanationService
{
    private readonly HttpClient _http;

    public AIExplanationServiceClient(HttpClient http) => _http = http;

    public async Task<string> GenerateExplanationAsync(RiskAssessmentDto assessment, CancellationToken ct = default)
    {
        var response = await _http.PostAsJsonAsync("/api/explain", assessment, ct);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<ExplanationResponse>(cancellationToken: ct);
        return result?.Explanation ?? "No explanation available.";
    }
}

internal record ExplanationResponse(string Explanation);

using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Truecraft.Models;

namespace Truecraft.Services;

public class GeminiService(HttpClient httpClient)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public async Task<string?> SendAsync(string model, string apiKey, List<GeminiContent> chatHistory)
    {
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";
        var requestBody = new { contents = chatHistory };

        var response = await httpClient.PostAsJsonAsync(url, requestBody, JsonOptions);
        var json = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"Ошибка API ({response.StatusCode}): {json}");

        using var doc = JsonDocument.Parse(json);
        return doc.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();
    }
}

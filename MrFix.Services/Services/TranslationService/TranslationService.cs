namespace MrFix.Services.Services.TranslationService;

using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

public class TranslationService : ITranslationService
{
    private readonly string _key;
    private readonly string _region;
    private readonly string _endpoint;
    private readonly HttpClient _client;

    public TranslationService(IConfiguration config)
    {
        _key = config["Translator:Key"];
        _region = config["Translator:Region"];
        _endpoint = config["Translator:Endpoint"];
        _client = new HttpClient();
    }

    public async Task<string> TranslateAsync(string text, string targetLanguage)
    {
        var route = $"/translate?api-version=3.0&to={targetLanguage}";
        var body = new object[] { new { Text = text } };
        var requestBody = JsonSerializer.Serialize(body);

        using var request = new HttpRequestMessage
        {
            Method = HttpMethod.Post,
            RequestUri = new Uri(_endpoint + route),
            Content = new StringContent(requestBody, Encoding.UTF8, "application/json")
        };

        request.Headers.Add("Ocp-Apim-Subscription-Key", _key);
        request.Headers.Add("Ocp-Apim-Subscription-Region", _region);

        var response = await _client.SendAsync(request);
        var jsonResponse = await response.Content.ReadAsStringAsync();

        using var doc = JsonDocument.Parse(jsonResponse);
        return doc.RootElement[0]
            .GetProperty("translations")[0]
            .GetProperty("text")
            .GetString();
    }
}

using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

public class GeminiService
{
    private readonly string _apiKey;
    private readonly HttpClient _httpClient;

    public GeminiService(IConfiguration config)
    {
        _apiKey = config["Gemini:ApiKey"];
        _httpClient = new HttpClient();
    }

    public async Task<string> AskGeminiAsync(string prompt)
    {
        string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={_apiKey}";

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            }
        };

        var json = JsonConvert.SerializeObject(requestBody);
        var response = await _httpClient.PostAsync(url,
            new StringContent(json, Encoding.UTF8, "application/json"));

        var responseString = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            return $"<div class='alert alert-danger'>❌ Error: {response.StatusCode}<br>{responseString}</div>";

        dynamic result = JsonConvert.DeserializeObject(responseString);
        string rawText = result.candidates[0].content.parts[0].text;

        string formattedText = FormatAsBulletList(rawText);
        return $@"
<div class='card border-0 mb-2 align-self-start text-dark' style='
    background: rgba(255, 255, 255, 0.85);
    backdrop-filter: blur(6px);
    border-radius: 12px;
    padding: 16px;
    box-shadow: 0 4px 12px rgba(0,0,0,0.2);
    font-size: 0.95rem;
    line-height: 1.6;
    font-weight: 500;'>
    <div class='d-flex align-items-start'>
        <i class='bi bi-robot fs-4 me-2 text-warning'></i>
        <div class='flex-grow-1'>
            {formattedText}
        </div>
    </div>
</div>";
    }

    // ✅ Helper method to format Gemini response into Bootstrap list
    private string FormatAsBulletList(string rawText)
    {
        var lines = rawText.Split(new[] { '\n', '*', '-' }, System.StringSplitOptions.RemoveEmptyEntries);
        var formatted = "<ul class='list-group list-group-flush'>";
        foreach (var line in lines)
        {
            var clean = line.Trim();
            if (!string.IsNullOrWhiteSpace(clean))
            {
                // Highlight headings like "Engine:", "Transmission:", etc.
                if (clean.Contains(":"))
                {
                    var parts = clean.Split(new[] { ':' }, 2);
                    formatted += $"<li class='list-group-item bg-transparent text-dark border-0 px-0 py-1'><strong>{parts[0].Trim()}:</strong> {parts[1].Trim()}</li>";
                }
                else
                {
                    formatted += $"<li class='list-group-item bg-transparent text-dark border-0 px-0 py-1'>{clean}</li>";
                }
            }
        }
        formatted += "</ul>";
        return formatted;
    }
}
using System.Net.Http.Json;
using System.Text.Json;

namespace BankaOtomasyonu.BLL;

public class OllamaServisi : IYapayZekaServisi
{
    private static readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("http://localhost:11434"),
        Timeout = TimeSpan.FromMinutes(3)
    };

    private readonly string _model;

    public OllamaServisi(string model = "gemma4:e4b")
    {
        _model = model;
    }

    public async Task<string> SorAsync(string sistemTalimati, string soru)
    {
        var istek = new
        {
            model = _model,
            stream = false,
            think = false,
            keep_alive = "30m",
            messages = new[]
            {
                new { role = "system", content = sistemTalimati },
                new { role = "user", content = soru }
            }
        };

        try
        {
            using var cevap = await _http.PostAsJsonAsync("/api/chat", istek);
            cevap.EnsureSuccessStatusCode();

            using var json = await JsonDocument.ParseAsync(await cevap.Content.ReadAsStreamAsync());
            return json.RootElement.GetProperty("message").GetProperty("content").GetString()?.Trim() ?? "";
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException("Yapay zeka servisine bağlanılamadı. Ollama uygulamasının açık olduğundan emin olun.", ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new InvalidOperationException("Yapay zeka çok uzun süre cevap vermedi. Lütfen tekrar deneyin.", ex);
        }
    }
}
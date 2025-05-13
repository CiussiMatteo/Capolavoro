using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace MauiApp1;

public static class GeminiService
{
    private static readonly string ApiKey = "AIzaSyCKBABXveTz85if6fbn6vUo0z3G5GF0tZk";
    private static readonly string Endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash-exp:generateContent?key={ApiKey}";

    private static string? immagineSerializzataPersistente;

    public static async Task<string> AnalizzaImmagine(string ImmagineSerializzata)
    {
        immagineSerializzataPersistente = ImmagineSerializzata;

        using var client = new HttpClient();
        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new object[]
                    {
                        new { text = "Descrivi questa opera d'arte, indicando lo stile principale (es. impressionista, cubista, rinascimentale), i soggetti raffigurati e i colori dominanti. Se possibile, suggerisci il titolo o l'artista." },
                        new
                        {
                            inline_data = new
                            {
                                mime_type = "image/jpeg",
                                data = ImmagineSerializzata
                            }
                        }
                    }
                }
            }
        };

        var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
        var response = await client.PostAsync(Endpoint, content);

        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadAsStringAsync();
            throw new Exception($"Errore API: {response.StatusCode}\n{err}");
        }

        var responseJson = await response.Content.ReadAsStringAsync();
        return EstraiTestoDaRisposta(responseJson);
    }

    public static async Task<string> AnalizzaTesto(string prompt)
    {
        if (string.IsNullOrEmpty(immagineSerializzataPersistente))
            throw new InvalidOperationException("L'immagine non è stata ancora caricata. Analizza prima l'immagine.");

        using var client = new HttpClient();
        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new object[]
                    {
                        new { text = prompt },
                        new
                        {
                            inline_data = new
                            {
                                mime_type = "image/jpeg",
                                data = immagineSerializzataPersistente
                            }
                        }
                    }
                }
            }
        };

        var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
        var response = await client.PostAsync(Endpoint, content);

        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadAsStringAsync();
            throw new Exception($"Errore API Gemini (testo): {response.StatusCode}\n{err}");
        }

        var responseJson = await response.Content.ReadAsStringAsync();
        return EstraiTestoDaRisposta(responseJson);
    }

    private static string EstraiTestoDaRisposta(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        return root.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString();
    }
}

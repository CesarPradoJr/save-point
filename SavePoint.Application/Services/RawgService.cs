using Microsoft.Extensions.Configuration;
using SavePoint.Application.DTOs;
using System.Text;
using System.Text.Json;

namespace SavePoint.Application.Services;

public class IgdbService : IIgdbService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;

    private string? _token;
    private DateTime _tokenExpires;

    public IgdbService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _config = config;
    }

    private async Task<string> GetTokenAsync()
    {
        if (!string.IsNullOrEmpty(_token) && _tokenExpires > DateTime.UtcNow)
            return _token!;

        var clientId = _config["Twitch:ClientId"];
        var clientSecret = _config["Twitch:ClientSecret"];

        var url = $"https://id.twitch.tv/oauth2/token" +
                  $"?client_id={clientId}" +
                  $"&client_secret={clientSecret}" +
                  $"&grant_type=client_credentials";

        var response = await _httpClient.PostAsync(url, null);
        var json = await response.Content.ReadAsStringAsync();

        var doc = JsonDocument.Parse(json);

        _token = doc.RootElement.GetProperty("access_token").GetString();
        var expiresIn = doc.RootElement.GetProperty("expires_in").GetInt32();

        _tokenExpires = DateTime.UtcNow.AddSeconds(expiresIn - 60);

        return _token!;
    }

    public async Task<List<IgdbGameDto>> SearchGamesAsync(string query)
    {
        var token = await GetTokenAsync();
        var clientId = _config["Twitch:ClientId"];

        var request = new HttpRequestMessage(HttpMethod.Post, "https://api.igdb.com/v4/games");

        request.Headers.Add("Client-ID", clientId);
        request.Headers.Add("Authorization", $"Bearer {token}");

        var body = $"fields id,name,cover.url,first_release_date; search \"{query}\"; limit 10;";
        request.Content = new StringContent(body, Encoding.UTF8, "text/plain");

        var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
            return new List<IgdbGameDto>();

        var json = await response.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(json);

        var games = new List<IgdbGameDto>();

        foreach (var item in doc.RootElement.EnumerateArray())
        {
            string? coverUrl = null;

            if (item.TryGetProperty("cover", out var cover) &&
                cover.TryGetProperty("url", out var url))
            {
                var rawUrl = url.GetString();

                if (!string.IsNullOrEmpty(rawUrl))
                {
                    coverUrl = "https:" + rawUrl.Replace("t_thumb", "t_cover_big");
                }
            }

            DateTime? releaseDate = null;

            if (item.TryGetProperty("first_release_date", out var date))
            {
                var unix = date.GetInt64();
                releaseDate = DateTimeOffset.FromUnixTimeSeconds(unix).DateTime;
            }

            games.Add(new IgdbGameDto
            {
                ExternalId = item.GetProperty("id").GetInt32(),
                Name = item.GetProperty("name").GetString() ?? "",
                CoverUrl = coverUrl,
                ReleaseDate = releaseDate
            });
        }

        return games;
    }

    public async Task<IgdbGameDto?> GetByIdAsync(int externalId)
    {
        var token = await GetTokenAsync();
        var clientId = _config["Twitch:ClientId"];

        var request = new HttpRequestMessage(HttpMethod.Post, "https://api.igdb.com/v4/games");

        request.Headers.Add("Client-ID", clientId);
        request.Headers.Add("Authorization", $"Bearer {token}");

        var body = $"fields id,name,cover.url,first_release_date; where id = {externalId};";
        request.Content = new StringContent(body, Encoding.UTF8, "text/plain");

        var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
            throw new Exception("Erro ao buscar jogo na IGDB");

        var json = await response.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(json);

        var item = doc.RootElement.EnumerateArray().FirstOrDefault();

        if (item.ValueKind == JsonValueKind.Undefined)
            return null;

        string? coverUrl = null;

        if (item.TryGetProperty("cover", out var cover) &&
            cover.TryGetProperty("url", out var url))
        {
            coverUrl = "https:" + url.GetString();
        }

        DateTime? releaseDate = null;

        if (item.TryGetProperty("first_release_date", out var date))
        {
            var unix = date.GetInt64();
            releaseDate = DateTimeOffset.FromUnixTimeSeconds(unix).DateTime;
        }

        return new IgdbGameDto
        {
            ExternalId = item.GetProperty("id").GetInt32(),
            Name = item.GetProperty("name").GetString() ?? "",
            CoverUrl = coverUrl,
            ReleaseDate = releaseDate
        };
    }
}
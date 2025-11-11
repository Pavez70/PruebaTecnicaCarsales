using System.Text.Json;
using Microsoft.Extensions.Logging;
using PruebaTecnicaCarsales.Application.Contracts.Persistence;
using PruebaTecnicaCarsales.Domain.Models;

namespace PruebaTecnicaCarsales.Infrastructure.Services;

public class RickAndMortyService : IRickAndMortyService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<RickAndMortyService> _logger;
    private const string BaseUrl = "https://rickandmortyapi.com/api";

    public RickAndMortyService(HttpClient httpClient, ILogger<RickAndMortyService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

  
    public async Task<EpisodeResponse> GetEpisodesAsync(int page = 1, string? name = null, string? episodeCode = null)
    {
        try
        {
            var queryParams = new List<string>();

            if (page > 1) queryParams.Add($"page={page}");
            if (!string.IsNullOrEmpty(name)) queryParams.Add($"name={Uri.EscapeDataString(name)}");
            if (!string.IsNullOrEmpty(episodeCode)) queryParams.Add($"episode={Uri.EscapeDataString(episodeCode)}");

            var queryString = queryParams.Any() ? "?" + string.Join("&", queryParams) : "";

            _logger.LogInformation("Calling Rick & Morty API: {Query}", queryString);

            var response = await _httpClient.GetAsync($"{BaseUrl}/episode{queryString}");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<EpisodeResponse>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return apiResponse ?? new EpisodeResponse();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error calling Rick & Morty API with filters");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error calling Rick & Morty API");
            throw;
        }
    }

    public async Task<Episode> GetEpisodeByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("Calling Rick & Morty API for episode id {Id}", id);

            var response = await _httpClient.GetAsync($"{BaseUrl}/episode/{id}");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var episode = JsonSerializer.Deserialize<Episode>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return episode ?? new Episode();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error calling Rick & Morty API for episode id {Id}", id);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error calling Rick & Morty API");
            throw;
        }
    }
}
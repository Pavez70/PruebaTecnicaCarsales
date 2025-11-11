using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PruebaTecnicaCarsales.Application.Contracts.Persistence;
using PruebaTecnicaCarsales.Domain.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnicaCarsales.Application.Features.Episodes.Queries.GetEpisodes
{
    public class GetEpisodesHandler : IRequestHandler<GetEpisodesQuery, GetEpisodesResponse>
    {
        private readonly IRickAndMortyService _rickAndMortyService;
        private readonly ILogger<GetEpisodesHandler> _logger;

        public GetEpisodesHandler(IRickAndMortyService rickAndMortyService, ILogger<GetEpisodesHandler> logger)
        {
            _rickAndMortyService = rickAndMortyService;
            _logger = logger;
        }

        public async Task<GetEpisodesResponse> Handle(GetEpisodesQuery request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Getting episodes - Page: {Page}, Name: {Name}, EpisodeCode: {EpisodeCode}",
                request.Page, request.Name ?? "null", request.EpisodeCode ?? "null");

            if (request.Page <= 0)
                throw new ArgumentException("Page number must be greater than 0");

         
            var apiResponse = await _rickAndMortyService.GetEpisodesAsync(
                request.Page,
                request.Name,
                request.EpisodeCode);

            return MapToResponse(apiResponse, request.Page, request.Name, request.EpisodeCode);
        }

        private GetEpisodesResponse MapToResponse(EpisodeResponse apiResponse, int currentPage, string? nameFilter, string? episodeFilter)
        {
            return new GetEpisodesResponse
            {
                Episodes = apiResponse.Results.Select(episode => new EpisodeDto
                {
                    Id = episode.Id,
                    Name = episode.Name,
                    AirDate = episode.AirDate,
                    EpisodeCode = episode.EpisodeCode,
                    CharacterCount = episode.Characters?.Count ?? 0,
                    Url = episode.Url,
                    Created = episode.Created
                }).ToList(),
                Pagination = new PaginationInfo
                {
                    CurrentPage = currentPage,
                    TotalPages = apiResponse.Info?.Pages ?? 0,
                    TotalCount = apiResponse.Info?.Count ?? 0,
                    HasNext = !string.IsNullOrEmpty(apiResponse.Info?.Next),
                    HasPrevious = !string.IsNullOrEmpty(apiResponse.Info?.Prev)
                },
             
                AppliedFilters = new FilterInfo
                {
                    Name = nameFilter,
                    EpisodeCode = episodeFilter,
                    HasFilters = !string.IsNullOrEmpty(nameFilter) || !string.IsNullOrEmpty(episodeFilter)
                }
            };
        }
    }
}

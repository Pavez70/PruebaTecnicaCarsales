using MediatR;
using Microsoft.Extensions.Logging;
using PruebaTecnicaCarsales.Application.Contracts.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnicaCarsales.Application.Features.Episodes.Queries.GetEpisodeById
{
    public class GetEpisodeByIdHandler : IRequestHandler<GetEpisodeByIdQuery, GetEpisodeByIdResponse>
    {
        private readonly IRickAndMortyService _rickAndMortyService;
        private readonly ILogger<GetEpisodeByIdHandler> _logger;

        public GetEpisodeByIdHandler(IRickAndMortyService rickAndMortyService, ILogger<GetEpisodeByIdHandler> logger)
        {
            _rickAndMortyService = rickAndMortyService;
            _logger = logger;
        }

        public async Task<GetEpisodeByIdResponse> Handle(GetEpisodeByIdQuery request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Getting episode by id: {Id}", request.Id);

            var episode = await _rickAndMortyService.GetEpisodeByIdAsync(request.Id);

            return new GetEpisodeByIdResponse
            {
                Episode = new EpisodeDto
                {
                    Id = episode.Id,
                    Name = episode.Name,
                    AirDate = episode.AirDate,
                    EpisodeCode = episode.EpisodeCode,
                    CharacterCount = episode.Characters?.Count ?? 0,
                    Url = episode.Url,
                    Created = episode.Created
                }
            };
        }
    }
}

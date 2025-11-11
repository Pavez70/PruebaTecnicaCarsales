using PruebaTecnicaCarsales.Application.Features.Episodes.Queries.GetEpisodes;
using PruebaTecnicaCarsales.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnicaCarsales.Application.Contracts.Persistence
{
    public interface IRickAndMortyService
    {
       
        Task<EpisodeResponse> GetEpisodesAsync(int page = 1, string? name = null, string? episodeCode = null);
        Task<Episode> GetEpisodeByIdAsync(int id);
    }

}

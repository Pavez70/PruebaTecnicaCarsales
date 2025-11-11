using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnicaCarsales.Application.Features.Episodes.Queries.GetEpisodes
{
    public class GetEpisodesQuery : IRequest<GetEpisodesResponse>
    {
        public int Page { get; set; }
        public string? Name { get; set; }
        public string? EpisodeCode { get; set; }

        public GetEpisodesQuery(int page = 1, string? name = null, string? episodeCode = null)
        {
            Page = page;
            Name = name;
            EpisodeCode = episodeCode;
        }
    }
}

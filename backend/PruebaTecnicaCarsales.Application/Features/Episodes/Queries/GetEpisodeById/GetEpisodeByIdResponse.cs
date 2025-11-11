using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnicaCarsales.Application.Features.Episodes.Queries.GetEpisodeById
{
    public class GetEpisodeByIdResponse
    {
        public EpisodeDto Episode { get; set; } = new();
    }

    public class EpisodeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string AirDate { get; set; } = string.Empty;
        public string EpisodeCode { get; set; } = string.Empty;
        public int CharacterCount { get; set; }
        public string Url { get; set; } = string.Empty;
        public string Created { get; set; } = string.Empty;  
    }

}

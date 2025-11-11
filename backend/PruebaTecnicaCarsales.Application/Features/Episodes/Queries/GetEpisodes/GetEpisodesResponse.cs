using PruebaTecnicaCarsales.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnicaCarsales.Application.Features.Episodes.Queries.GetEpisodes
{
    public class GetEpisodesResponse
    {
        public List<EpisodeDto> Episodes { get; set; } = new();
        public PaginationInfo Pagination { get; set; } = new();
        public FilterInfo AppliedFilters { get; set; } = new();  
    }

    public class PaginationInfo
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
        public bool HasNext { get; set; }
        public bool HasPrevious { get; set; }
    }
    public class FilterInfo
    {
        public string? Name { get; set; }
        public string? EpisodeCode { get; set; }
        public bool HasFilters { get; set; }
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

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnicaCarsales.Domain.Models
{
    public class FilterInfo
    {
        public string? Name { get; set; }
        public string? EpisodeCode { get; set; }
        public bool HasFilters { get; set; }
    }
}

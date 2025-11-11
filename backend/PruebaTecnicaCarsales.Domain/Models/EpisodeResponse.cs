using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace PruebaTecnicaCarsales.Domain.Models
{
    public class EpisodeResponse
    {
        [JsonPropertyName("info")]
        public Info Info { get; set; } = new();

        [JsonPropertyName("results")]
        public List<Episode> Results { get; set; } = new();
    }
}

using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnicaCarsales.Application.Features.Episodes.Queries.GetEpisodeById
{
    public class GetEpisodeByIdQuery : IRequest<GetEpisodeByIdResponse>
    {
        public int Id { get; set; }

        public GetEpisodeByIdQuery(int id)
        {
            Id = id;
        }
    }
}

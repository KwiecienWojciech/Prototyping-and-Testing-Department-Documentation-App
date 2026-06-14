using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.Warehouse.Boxes.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Warehouse.Boxes.Queries.GetBoxDetailsById
{
    public class GetBoxDetailsByIdQuery : IRequest<BoxDetailsDto>
    {
        public int Id { get; set; }
        public GetBoxDetailsByIdQuery(int id)
        {
            Id = id;
        }
    }
}

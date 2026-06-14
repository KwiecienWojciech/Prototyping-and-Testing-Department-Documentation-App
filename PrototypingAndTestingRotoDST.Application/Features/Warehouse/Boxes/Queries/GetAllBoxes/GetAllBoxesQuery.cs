using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.Warehouse.Boxes.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Warehouse.Boxes.Queries.GetAllBoxes
{
    public class GetAllBoxesQuery : IRequest<List<BoxDto>>
    {
    }
}

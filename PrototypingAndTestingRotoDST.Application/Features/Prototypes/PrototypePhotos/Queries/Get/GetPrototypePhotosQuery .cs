using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypePhotos.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypePhotos.Queries.Get
{
    public class GetPrototypePhotosQuery : IRequest<IReadOnlyList<PrototypePhotoDto>>
    {
        public int PrototypeOrderId { get; set; }
    }
}

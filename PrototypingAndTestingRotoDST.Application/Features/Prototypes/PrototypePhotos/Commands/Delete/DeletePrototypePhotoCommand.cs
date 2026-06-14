using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypePhotos.Commands.Delete
{
    public class DeletePrototypePhotoCommand : IRequest<Unit>
    {
        public int PhotoId { get; set; }
    }
}

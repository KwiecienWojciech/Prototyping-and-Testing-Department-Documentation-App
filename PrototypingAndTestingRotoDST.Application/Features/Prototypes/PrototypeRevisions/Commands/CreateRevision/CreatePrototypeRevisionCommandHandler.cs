using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Services;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeRevisions.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeRevisions.Commands.CreateRevision
{
    public class CreatePrototypeRevisionCommandHandler : IRequestHandler<CreatePrototypeRevisionCommand, PrototypeRevisionDto>
    {
        private readonly IPrototypeRevisionService _prototypeRevisionService;
        public CreatePrototypeRevisionCommandHandler(IPrototypeRevisionService prototypeRevisionService)
        {
            _prototypeRevisionService = prototypeRevisionService;
        }

        public async Task<PrototypeRevisionDto> Handle(CreatePrototypeRevisionCommand request, CancellationToken cancellationToken)
        {
            return await _prototypeRevisionService.CreateRevisionAsync(request, cancellationToken);
        }
    }

}

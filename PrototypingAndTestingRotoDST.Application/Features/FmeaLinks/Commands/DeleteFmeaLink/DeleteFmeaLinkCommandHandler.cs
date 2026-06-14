using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.FmeaDocuments.Commands.DeleteFmeaAttachment;

namespace PrototypingAndTestingRotoDST.Application.Features.FmeaLinks.Commands.DeleteFmeaLink
{
    public class DeleteFmeaLinkCommandHandler : IRequestHandler<DeleteFmeaLinkCommand, Unit>
    {
        private readonly IFmeaLinkService _linkService;

        public DeleteFmeaLinkCommandHandler(IFmeaLinkService linkService)
        {
            _linkService = linkService;
        }

        public async Task<Unit> Handle(DeleteFmeaLinkCommand request, CancellationToken cancellationToken)
        {
            await _linkService.RemoveAsync(request.FmeaLinkId, cancellationToken);
            return Unit.Value;
        }
    }
}

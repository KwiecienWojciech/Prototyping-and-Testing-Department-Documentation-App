using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Http;
using PrototypingAndTestingRotoDST.Application.Features.FmeaLinks.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.FmeaLinks.Commands.CreateFmeaLink
{
    public class CreateFmeaLinkCommand : IRequest<FmeaLinkDto>
    {
        public int FmeaId { get; set; }
        public string Url { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}

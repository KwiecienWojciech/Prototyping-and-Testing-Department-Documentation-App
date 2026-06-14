using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Commands.CreateFmea;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Application.Observations.Commands;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA;

namespace PrototypingAndTestingRotoDST.Infrastructure.Services
{
    public class FmeaService : IFmeaService
    {
        private readonly IApplicationDbContext _context;

        public FmeaService(IApplicationDbContext context)
        {
            _context = context;
        }
        public void RemoveFmea(Fmea fmea)
        {
            _context.fmeas.Remove(fmea);
        }
        public Fmea CreateFmea(CreateFmeaCommand request)
        {
            return new Fmea
            {
                Name = request.Name,
                Description = request.Description,
                TestOrderId = request.TestOrderId
            };
        }
        public void UpdateFmea(Fmea fmea, UpdateFmeaDto dto)
        {
            fmea.Name = dto.Name;
            fmea.Description = dto.Description;
        }
    }
}

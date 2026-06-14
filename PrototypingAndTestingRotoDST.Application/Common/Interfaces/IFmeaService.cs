using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Commands.CreateFmea;
using PrototypingAndTestingRotoDST.Application.Features.FMEA.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA;

namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces
{
    public interface IFmeaService
    {
        void RemoveFmea(Fmea fmea);
        Fmea CreateFmea(CreateFmeaCommand request);

        void UpdateFmea(Fmea fmea, UpdateFmeaDto dto);
    }
}

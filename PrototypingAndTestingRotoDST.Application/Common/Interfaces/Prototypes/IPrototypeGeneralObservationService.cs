using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Commands.Create;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes
{
    public interface IPrototypeGeneralObservationService
    {
        PrototypeGeneralObservation Create(CreateGeneralObservationCommand request, string? creatorEmail);
        void UpdateGeneralObservation(PrototypeGeneralObservation generalObservation, UpdateGeneralObservationDto dto);
    }
}

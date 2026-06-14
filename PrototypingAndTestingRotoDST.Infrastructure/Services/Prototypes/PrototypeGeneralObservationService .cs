using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Common.Utils;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Commands.Create;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Infrastructure.Services.Prototypes
{
    public class PrototypeGeneralObservationService : IPrototypeGeneralObservationService
    {
        public PrototypeGeneralObservation Create(CreateGeneralObservationCommand request, string? creatorEmail)
        {
            // Derive display name from email using your helper
            var displayName = HumanizeName.FromEmail(creatorEmail);

            return new PrototypeGeneralObservation
            {
                Name = request.Name,
                Observation = request.Observation,
                CreatedAt = DateTime.UtcNow,
                PrototypeOrderId = request.PrototypeOrderId,
                CreatorEmail = string.IsNullOrWhiteSpace(creatorEmail) ? "unknown@local" : creatorEmail!,
                CreatorName = string.IsNullOrWhiteSpace(displayName) ? "Unknown User" : displayName
            };
        }

        public void UpdateGeneralObservation(PrototypeGeneralObservation generalObservation, UpdateGeneralObservationDto dto)
        {
            // Keep creator fields unchanged
            generalObservation.Name = dto.Name;
            generalObservation.Observation = dto.Observation;
        }
    }
}

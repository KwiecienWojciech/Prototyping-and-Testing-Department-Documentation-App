using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Application.Observations.Commands;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Infrastructure.Services
{
    public class ObservationService : IObservationService
    {
        private readonly IApplicationDbContext _context;

        public ObservationService(IApplicationDbContext context)
        {
            _context = context;
        }

        public void RemoveObservation(Observation observation)
        {
            _context.Observations.Remove(observation);
        }
        public Observation CreateObservation(CreateObservationCommand request)
        {
            return new Observation
            {
                Name = request.Name,
                Description = request.Description,
                CreatedAt = DateTime.UtcNow,
                TestOrderId = request.TestOrderId
            };
        }
        public void UpdateObservation(Observation observation, UpdateObservationDto dto)
        {
            observation.Name = dto.Name;
            observation.Description = dto.Description;
        }
    }
}

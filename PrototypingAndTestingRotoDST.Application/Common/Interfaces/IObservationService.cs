using PrototypingAndTestingRotoDST.Application.Features.Observations.Dtos;
using PrototypingAndTestingRotoDST.Application.Observations.Commands;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces
{
    public interface IObservationService
    {
        Observation CreateObservation(CreateObservationCommand request);
        void RemoveObservation(Observation observation);
        void UpdateObservation(Observation observation, UpdateObservationDto dto);
    }
}

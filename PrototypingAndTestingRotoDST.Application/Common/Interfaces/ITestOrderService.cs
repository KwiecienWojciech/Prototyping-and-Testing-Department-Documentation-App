using PrototypingAndTestingRotoDST.Application.Features.TestOrders.Dtos;
using PrototypingAndTestingRotoDST.Application.TestOrders.DTOs;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces
{
    public interface ITestOrderService
    {
        TestOrder CreateTestOrder(CreateTestOrderDto dto, string? userEmail);
        Task UpdateTestOrderAsync(TestOrder entity, UpdateTestOrderDto dto, bool isAdmin);
        void RemoveTestOrder(TestOrder entity);
        bool CanEditTestOrder(TestOrder entity, string loggedUserEmail, bool isAdmin);

    }
}

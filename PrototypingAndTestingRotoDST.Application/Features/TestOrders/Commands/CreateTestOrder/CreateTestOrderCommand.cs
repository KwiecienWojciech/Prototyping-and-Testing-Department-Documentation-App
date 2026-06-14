using MediatR;
using PrototypingAndTestingRotoDST.Application.TestOrders.DTOs;

namespace PrototypingAndTestingRotoDST.Application.TestOrders.Commands.CreateTestOrder
{
    public class CreateTestOrderCommand : IRequest<int>
    {
        public CreateTestOrderDto Dto { get; set; }

        public CreateTestOrderCommand(CreateTestOrderDto dto)
        {
            Dto = dto;
        }
    }
}

using MediatR;

namespace PrototypingAndTestingRotoDST.Application.TestOrders.Commands.DeleteTestOrder
{
    public class DeleteTestOrderCommand : IRequest<Unit>
    {
        public int Id { get; set; }

        public DeleteTestOrderCommand(int id)
        {
            Id = id;
        }
    }
}

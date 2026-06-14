using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Commands.DeletePrototypeOrder
{
    public class DeletePrototypeOrderCommand : IRequest<Unit>
    {
        public int Id { get; set; }

        public DeletePrototypeOrderCommand(int id)
        {
            Id = id;
        }
    }
}

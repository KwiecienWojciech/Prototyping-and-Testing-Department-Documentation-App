using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Dtos;
using PrototypingAndTestingRotoDST.Application.TestOrders.DTOs;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Commands.UpdatePrototypeOrder
{
    public class UpdatePrototypeOrderCommand : IRequest<Unit>
    {
        public UpdatePrototypeOrderDto Dto { get; }
        public bool IsAdmin { get; }
        public string LoggedUserEmail { get; }

        public UpdatePrototypeOrderCommand(UpdatePrototypeOrderDto dto, string loggedUserEmail, bool isAdmin)
        {
            Dto = dto;
            LoggedUserEmail = loggedUserEmail;
            IsAdmin = isAdmin;
        }

    }
}

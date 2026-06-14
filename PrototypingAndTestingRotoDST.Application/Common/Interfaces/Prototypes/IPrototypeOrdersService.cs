using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Dtos;
using PrototypingAndTestingRotoDST.Application.TestOrders.DTOs;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes
{
    public interface IPrototypeOrdersService
    {
        PrototypeOrder CreateTestOrder(AddPrototypeOrderDto dto, string? userEmail);
        Task UpdatePrototypeOrderAsync(PrototypeOrder entity, UpdatePrototypeOrderDto dto, bool isAdmin);
        bool CanEditTestOrder(PrototypeOrder entity, string loggedUserEmail, bool isAdmin);
        void RemovePrototypeOrder(PrototypeOrder entity);
    }
}

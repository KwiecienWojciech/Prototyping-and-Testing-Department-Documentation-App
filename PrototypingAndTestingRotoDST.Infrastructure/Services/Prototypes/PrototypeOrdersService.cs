using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces.Prototypes;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeOrders.Dtos;
using PrototypingAndTestingRotoDST.Application.TestOrders.DTOs;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes.Enums;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using PrototypingAndTestingRotoDST.Domain.Enums;
using PrototypingAndTestingRotoDST.Infrastructure.Identity;

namespace PrototypingAndTestingRotoDST.Infrastructure.Services.Prototypes
{
    public class PrototypeOrdersService : IPrototypeOrdersService
    {
        private readonly IApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PrototypeOrdersService(
                IApplicationDbContext context,
                UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public PrototypeOrder CreateTestOrder(AddPrototypeOrderDto dto, string? userEmail)
        {
            string? creatorName = null;

            if (!string.IsNullOrEmpty(userEmail) && userEmail.Contains("@rotofrank.com"))
            {
                var parts = userEmail.Split('@')[0].Split('.');
                if (parts.Length == 2)
                {
                    creatorName = char.ToUpper(parts[0][0]) + parts[0][1..].ToLower() + " " +
                                  char.ToUpper(parts[1][0]) + parts[1][1..].ToLower();
                }
            }

            var parsed = Enum.TryParse<PrototypeType>(dto.PrototypeType, out var parsedType);

            return new PrototypeOrder
            {
                Name = dto.Name,
                ProductId = dto.ProductId,
                PrototypeDescription = dto.PrototypeDescription,
                PrototypePurpose = dto.PrototypePurpose,
                PrototypeType = parsed ? parsedType : PrototypeType.Concept,
                CreatorName = creatorName,
                CreatorEmail = userEmail
            };
        }
        public async Task UpdatePrototypeOrderAsync(PrototypeOrder entity, UpdatePrototypeOrderDto dto, bool isAdmin)
        {
            entity.Name = dto.Name;
            entity.ProductId = dto.ProductId;
            entity.PrototypePurpose = dto.PrototypePurpose;
            entity.PrototypeDescription = dto.PrototypeDescription;
            entity.OrderedBy = dto.OrderedBy;

            if (Enum.TryParse(dto.PrototypeType, out PrototypeType parsedType))
            {
                entity.PrototypeType = parsedType;
            }

            entity.AdditionalInfo = dto.AdditionalInfo;

            await Task.CompletedTask;
        }
        public void RemovePrototypeOrder(PrototypeOrder entity)
        {
            _context.PrototypeOrders.Remove(entity);
        }


        private static string FormatFullName(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                return email;

            var localPart = email.Split('@')[0];
            var parts = localPart.Split('.');
            if (parts.Length != 2)
                return email;

            var firstName = char.ToUpper(parts[0][0]) + parts[0].Substring(1).ToLower();
            var lastName = char.ToUpper(parts[1][0]) + parts[1].Substring(1).ToLower();
            return $"{firstName} {lastName}";
        }

        public bool CanEditTestOrder(PrototypeOrder entity, string loggedUserEmail, bool isAdmin)
        {
            return entity.CreatorEmail == loggedUserEmail || isAdmin;
        }

     
    }
}

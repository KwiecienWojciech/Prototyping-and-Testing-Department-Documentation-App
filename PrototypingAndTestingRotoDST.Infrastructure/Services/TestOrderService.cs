using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.TestOrders.DTOs;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;
using PrototypingAndTestingRotoDST.Domain.Enums;
using PrototypingAndTestingRotoDST.Infrastructure.Identity;

namespace PrototypingAndTestingRotoDST.Infrastructure.Services
{
    public class TestOrderService : ITestOrderService
    {
        private readonly IApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TestOrderService(
                IApplicationDbContext context,
                UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public TestOrder CreateTestOrder(CreateTestOrderDto dto, string? userEmail)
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

            return new TestOrder
            {
                Name = dto.Name,
                ProjectId = dto.ProjectId,
                Description = dto.Description,
                EstimatedEndDate = dto.EstimatedEndDate,
                CreatorName = creatorName,
                CreatorEmail = userEmail,
                Priority = Priority.Low,
                TestOrderStatus = TestOrderStatus.Waiting
            };
        }

        public async Task UpdateTestOrderAsync(TestOrder entity, UpdateTestOrderDto dto, bool isAdmin)
        {
            entity.Name = dto.Name;
            entity.Description = dto.Description;
            entity.EstimatedEndDate = dto.EstimatedEndDate;
            entity.ProjectId = dto.ProjectId;

            // Creator from Identity (unchanged)
            if (!string.IsNullOrEmpty(dto.SelectedCreatorId))
            {
                var creator = await _userManager.FindByIdAsync(dto.SelectedCreatorId);
                if (creator != null)
                {
                    entity.CreatorEmail = creator.Email;
                    entity.CreatorName = FormatFullName(creator.Email);
                }
            }
            else
            {
                entity.CreatorName = dto.CreatorName;
                entity.CreatorEmail = dto.CreatorEmail;
            }

            // Priority (safe parse)
            if (!string.IsNullOrWhiteSpace(dto.Priority) &&
                Enum.TryParse<Priority>(dto.Priority, true, out var parsedPriority))
            {
                entity.Priority = parsedPriority;
            }
            else
            {
                entity.Priority = null;
            }

            // ✅ Status for everyone (no isAdmin check), case-insensitive parse
            if (!string.IsNullOrWhiteSpace(dto.TestOrderStatus) &&
                Enum.TryParse<TestOrderStatus>(dto.TestOrderStatus, true, out var parsedStatus))
            {
                entity.TestOrderStatus = parsedStatus;
            }
        }



        public void RemoveTestOrder(TestOrder entity)
        {
            _context.TestOrders.Remove(entity);
        }

        public bool CanEditTestOrder(TestOrder entity, string loggedUserEmail, bool isAdmin)
        {
            return entity.CreatorEmail == loggedUserEmail || isAdmin;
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



    }
}

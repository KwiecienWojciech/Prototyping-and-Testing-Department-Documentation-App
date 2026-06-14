using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;
using PrototypingAndTestingRotoDST.Application.Features.FmeaLinks.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders.FMEA;

namespace PrototypingAndTestingRotoDST.Infrastructure.Services
{
    public class FmeaLinkService : IFmeaLinkService
    {
        private readonly IApplicationDbContext _context;

        public FmeaLinkService(IApplicationDbContext context)
        {
            _context = context;
        }
        public TestOrderFmeaLink Add(int fmeaId, string url, string description)
        {
            return new TestOrderFmeaLink
            {
                FmeaId = fmeaId,
                Url = url,
                Description = description
            };

        }

        public async Task RemoveAsync(int fmeaLinkId, CancellationToken cancellationToken = default)
        {
            var link = await _context.testOrderFmeaLinks
                .FirstOrDefaultAsync(a => a.Id == fmeaLinkId, cancellationToken);

            if (link == null)
                throw new Exception("Fmea link not found");

            _context.testOrderFmeaLinks.Remove(link);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces
{
    public interface IResponsiblePeopleService
    {
        Task EnsureResponsiblePeopleExistAsync(IEnumerable<string> userIds, CancellationToken cancellationToken = default);
        Task UpdateResponsiblePeopleForTestOrderAsync(int testOrderId, List<string> userIds, CancellationToken cancellationToken = default);
    }
}

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

public interface IOwnerService
{
    Task EnsureOwnersExistAsync(IEnumerable<string> userIds, CancellationToken cancellationToken = default);
    Task UpdateOwnersForTestOrderAsync(int testOrderId, List<string> userIds, CancellationToken cancellationToken = default);
    Task AssignOwnerToTestOrderAsync(int testOrderId, string userEmail, CancellationToken cancellationToken = default);
}

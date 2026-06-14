using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces
{
    public interface ITextTranslationService
    {
        Task<IReadOnlyList<string>> TranslateAsync(
            IEnumerable<string> texts,
            string to,
            string? from = null,
            CancellationToken ct = default);
    }
}

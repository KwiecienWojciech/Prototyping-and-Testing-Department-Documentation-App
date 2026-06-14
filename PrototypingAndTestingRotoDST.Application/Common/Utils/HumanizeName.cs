using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Common.Utils
{
    public static class HumanizeName
    {
        // Converts "jan.kowalski@rotofrank.com" -> "Jan Kowalski"
        public static string FromEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email)) return "Unknown User";

            var atIdx = email.IndexOf('@');
            var local = atIdx > 0 ? email[..atIdx] : email;

            // Split on common separators
            var parts = local.Split(new[] { '.', '_', '-' }, StringSplitOptions.RemoveEmptyEntries);

            // Heuristics: take first two items if available
            string first = parts.Length > 0 ? parts[0] : "Unknown";
            string last = parts.Length > 1 ? parts[1] : string.Empty;

            // Lowercase then TitleCase
            TextInfo ti = CultureInfo.InvariantCulture.TextInfo;
            string fix(string s) => ti.ToTitleCase(s.ToLowerInvariant());

            var firstName = fix(first);
            var lastName = string.IsNullOrEmpty(last) ? string.Empty : fix(last);

            return string.IsNullOrEmpty(lastName) ? firstName : $"{firstName} {lastName}";
        }
    }

}

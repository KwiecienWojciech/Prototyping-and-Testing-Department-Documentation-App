using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Common.Interfaces
{
    public interface IQrCodeService
    {
        Task<byte[]> GenerateLabeledQrCodeAsync(int id, string name, string qrUrl);                 // istniejąca (ID + Name)
        Task<byte[]> GenerateLabeledQrCodeWithProductIdAsync(string productId, string name, string qrUrl); // NOWA (ProductId + Name)
    }
}

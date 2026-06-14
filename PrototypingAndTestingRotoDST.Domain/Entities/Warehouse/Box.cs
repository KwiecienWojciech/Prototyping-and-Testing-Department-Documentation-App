using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Domain.Entities.Warehouse
{
    public class Box
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<BoxItem> BoxItems { get; set; } = new List<BoxItem>();
    }
}

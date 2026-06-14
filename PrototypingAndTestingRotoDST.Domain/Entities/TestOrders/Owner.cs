using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Domain.Entities.TestOrders
{
    public class Owner
    {
        public int Id { get; set; }
        public string FullName { get; set; }   
        public string Email { get; set; }
        public string UserId { get; set; }     
        public ICollection<TestOrderOwner> TestOrderOwners { get; set; } = new List<TestOrderOwner>();
    }

}

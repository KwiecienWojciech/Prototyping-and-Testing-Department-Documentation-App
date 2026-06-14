using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.Warehouse.Items.Dtos
{
    public class CreateItemDto
    {
        [Required]
        public string Name { get; set; }
        public int Quantity { get; set; }
    }
}

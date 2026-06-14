using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrototypingAndTestingRotoDST.Application.Features.Warehouse.Items.Dtos;

namespace PrototypingAndTestingRotoDST.Application.Features.Warehouse
{
    public class BoxItemDto
    {
        public int ItemId { get; set; }
        public ItemDto Item { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrototypingAndTestingRotoDST.Domain.Entities.Warehouse;

namespace PrototypingAndTestingRotoDST.Application.Features.Warehouse.Boxes.Dtos
{
    public class BoxDetailsDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<BoxItemDto> BoxItems { get; set; } = new();
    }
}

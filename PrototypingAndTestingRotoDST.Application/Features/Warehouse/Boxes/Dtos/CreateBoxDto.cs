using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.Warehouse.Boxes.Dtos
{
    public class CreateBoxDto
    {
        [Required]
        public string Name { get; set; }

    }
}

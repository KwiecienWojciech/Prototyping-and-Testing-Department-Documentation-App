using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypingAndTestingRotoDST.Application.Features.FMEA.Dtos
{
    public class CreateFmeaDto
    {
        public int TestOrderId { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }
    }
}

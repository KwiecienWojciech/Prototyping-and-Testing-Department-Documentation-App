using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;

namespace PrototypingAndTestingRotoDST.Application.Mappings
{
    public class AttachmentProfile : Profile
    {
        public AttachmentProfile() 
        {

            CreateMap<Attachment, AttachmentDto>();

        }
    }
}

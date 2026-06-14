using AutoMapper;
using PrototypingAndTestingRotoDST.Application.Projects.Queries.GetAllProjects;
using PrototypingAndTestingRotoDST.Domain.Entities.TestOrders;

namespace PrototypingAndTestingRotoDST.Application.Projects.Mappings
{
    public class ProjectProfile : Profile
    {
        public ProjectProfile()
        {
            CreateMap<Project, ProjectDto>();
        }
    }
}

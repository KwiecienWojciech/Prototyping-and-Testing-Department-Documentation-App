using MediatR;
using PrototypingAndTestingRotoDST.Application.Projects.Queries.GetAllProjects;
using System.Collections.Generic;

namespace PrototypingAndTestingRotoDST.Application.Features.Projects.Queries.GetAllProjects
{
    public class GetAllProjectsQuery : IRequest<List<ProjectDto>>
    {
    }
}

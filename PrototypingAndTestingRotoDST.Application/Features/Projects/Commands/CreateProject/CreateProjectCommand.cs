using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Projects.Commands.CreateProject
{
    public class CreateProjectCommand : IRequest<int>
    {
        public string Name { get; set; } = string.Empty;
        public string CostCenter { get; set; } = string.Empty;
    }
}

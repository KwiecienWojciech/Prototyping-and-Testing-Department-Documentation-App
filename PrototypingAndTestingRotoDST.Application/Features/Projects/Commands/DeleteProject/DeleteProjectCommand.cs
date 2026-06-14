using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Projects.Commands.DeleteProject
{
    public class DeleteProjectCommand : IRequest<Unit>
    {
        public int Id { get; set; }
    }
}

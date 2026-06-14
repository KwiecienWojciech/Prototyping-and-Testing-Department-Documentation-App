using MediatR;

namespace PrototypingAndTestingRotoDST.Application.Projects.Queries.CheckIfProjectNameExists
{
    public class CheckIfProjectNameExistsQuery : IRequest<bool>
    {
        public string Name { get; set; } = string.Empty;
    }
}

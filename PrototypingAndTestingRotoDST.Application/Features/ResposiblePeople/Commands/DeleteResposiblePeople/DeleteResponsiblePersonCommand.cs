using MediatR;

namespace PrototypingAndTestingRotoDST.Application.ResponsiblePeople.Commands.DeleteResponsiblePerson
{
    public class DeleteResponsiblePersonCommand : IRequest<Unit>
    {
        public int Id { get; set; }
    }
}

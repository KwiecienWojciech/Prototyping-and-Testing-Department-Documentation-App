using MediatR;
using System.Collections.Generic;

namespace PrototypingAndTestingRotoDST.Application.ResponsiblePeople.Queries.GetAllResponsiblePeople
{
    public class GetAllResponsiblePeopleQuery : IRequest<List<ResponsiblePersonDto>>
    {
    }
}

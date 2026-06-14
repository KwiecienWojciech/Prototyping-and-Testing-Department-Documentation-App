using MediatR;
using PrototypingAndTestingRotoDST.Application.TestOrders.DTOs;

public class UpdateTestOrderCommand : IRequest<Unit>
{
    public UpdateTestOrderDto Dto { get;}
    public bool IsAdmin { get;}
    public string LoggedUserEmail { get;}


    public UpdateTestOrderCommand(UpdateTestOrderDto dto, string loggedUserEmail, bool isAdmin)
    {
        Dto = dto;
        LoggedUserEmail = loggedUserEmail;
        IsAdmin = isAdmin;
    }
}

using MediatR;
using PrototypingAndTestingRotoDST.Application.Features.TestOrders.Dtos;

public record GetTestOrderByIdQuery(int Id) : IRequest<TestOrderDetailsDto>;

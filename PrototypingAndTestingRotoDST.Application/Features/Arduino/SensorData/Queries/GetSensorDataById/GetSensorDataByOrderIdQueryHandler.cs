using AutoMapper;
using MediatR;
using PrototypingAndTestingRotoDST.Application.SensorData.DTOs;

public class GetSensorDataByOrderIdQueryHandler
    : IRequestHandler<GetSensorDataByOrderIdQuery, List<SensorDataDto>>
{
    private readonly ICosmosDbService _cosmosDbService;
    private readonly IMapper _mapper;

    public GetSensorDataByOrderIdQueryHandler(ICosmosDbService cosmosDbService, IMapper mapper)
    {
        _cosmosDbService = cosmosDbService;
        _mapper = mapper;
    }

    public async Task<List<SensorDataDto>> Handle(GetSensorDataByOrderIdQuery request, CancellationToken cancellationToken)
    {

        var result = await _cosmosDbService.GetSensorDataByOrderIdAsync(int.Parse(request.OrderId));

        return _mapper.Map<List<SensorDataDto>>(result);
    }
}

using MediatR;
using PrototypingAndTestingRotoDST.Application.SensorData.DTOs;
using System.Collections.Generic;

public class GetSensorDataByOrderIdQuery : IRequest<List<SensorDataDto>>
{
    public string OrderId { get; set; }

    public GetSensorDataByOrderIdQuery(string orderId)
    {
        OrderId = orderId;
    }
}

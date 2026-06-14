using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrototypingAndTestingRotoDST.Application.SensorData.DTOs;
using System.Threading.Tasks;

public class SensorDataController : Controller
{
    private readonly IMediator _mediator;

    public SensorDataController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetByOrderId(string orderId)
    {
        if (string.IsNullOrWhiteSpace(orderId))
            return BadRequest("OrderId is required.");

        var query = new GetSensorDataByOrderIdQuery(orderId);
        var result = await _mediator.Send(query);

        return PartialView("Partials/_EditTestOrderArduinoPartial", result);
    }
}

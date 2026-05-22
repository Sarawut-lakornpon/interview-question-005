using Microsoft.AspNetCore.Mvc;
using Example.Api.Services;

namespace Example.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QueueController : ControllerBase
{
    private readonly IQueueService _queueService;

    public QueueController(IQueueService queueService)
    {
        _queueService = queueService;
    }

    [HttpPost("ticket")]
    public async Task<IActionResult> GetTicket()
    {
        var result = await _queueService.GetNextTicketAsync();
        return Ok(new { TicketNumber = result.TicketNumber, IssuedAt = result.IssuedAt });
    }

    [HttpGet("current")]
    public async Task<IActionResult> GetCurrentQueue()
    {
        var result = await _queueService.GetCurrentQueueAsync();
        return Ok(new { TicketNumber = result.TicketNumber, IssuedAt = result.IssuedAt });
    }

    [HttpPost("clear")]
    public async Task<IActionResult> ClearQueue()
    {
        var ticket = await _queueService.ClearQueueAsync();
        return Ok(new { TicketNumber = ticket });
    }
}

namespace PL.Controllers;

using BLL.DTO;
using BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using PL.Models;

[ApiController]
[Route("api/[controller]")]
public class MessagesController : ControllerBase 
{
    private readonly IMessageService _messageService;

    public MessagesController(IMessageService messageService)
    {
        _messageService = messageService;
    }

    // POST: api/messages
    // The "Action" is implied by the HTTP Verb (POST = Create)
    [HttpPost]
    public IActionResult SendMessage([FromBody] SendMessageRequest request)
    {
        var messageDto = new MessageDTO
        {
            SenderId = request.SenderId,
            ReceiverId = request.ReceiverId,
            Text = request.Text
        };

        _messageService.SendMessage(messageDto);
        return StatusCode(StatusCodes.Status201Created, new { message = "Message sent." });
    }

    // GET: api/messages?user1=1&user2=5
    // We treat this as "Getting the collection of messages", filtered by users
    [HttpGet]
    public IActionResult GetDialog([FromQuery] int user1, [FromQuery] int user2)
    {
        var history = _messageService.GetDialog(user1, user2);
        return Ok(history);
    }
}
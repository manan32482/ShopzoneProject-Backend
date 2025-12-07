// Controllers/MessageController.cs
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessageController : ControllerBase
    {
        private readonly IMessageService _messageService;

        public MessageController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] Message message)
        {
            await _messageService.SendMessage(message);
            return Ok();
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<List<Message>>> GetMessages(string userId)
        {
            var messages = await _messageService.GetMessages(userId);
            return Ok(messages);
        }

        [HttpPost("mark-read/{messageId}")]
        public async Task<IActionResult> MarkMessageAsRead(string messageId)
        {
            await _messageService.MarkMessageAsRead(messageId);
            return Ok();
        }
    }
}
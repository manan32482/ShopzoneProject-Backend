//using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using WebApplication1.Models;

// Services/IMessageService.cs
using WebApplication1.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebApplication1.Services
{
    public interface IMessageService
    {
        Task SendMessage(Message message);
        Task<List<Message>> GetMessages(string userId);
        Task MarkMessageAsRead(string messageId);
    }
}

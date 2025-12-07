// Services/MessageService.cs
using MongoDB.Driver;
using WebApplication1.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using MongoDB.Bson;

namespace WebApplication1.Services
{
    public class MessageService : IMessageService
    {
        private readonly IMongoCollection<Message> _messages;

        public MessageService(IUserDataBaseSettings usersDataBaseSettings, IMongoClient mongoClient)
        {
            var database = mongoClient.GetDatabase(usersDataBaseSettings.DataBaseName);
            _messages = database.GetCollection<Message>("Messages");
        }

        public async Task SendMessage(Message message)
        {
            await _messages.InsertOneAsync(message);
        }

        public async Task<List<Message>> GetMessages(string userId)
        {
            return await _messages.Find(m => m.ReceiverId == userId).ToListAsync();
        }

        public async Task MarkMessageAsRead(string messageId)
        {
            var filter = Builders<Message>.Filter.Eq(m => m.Id, ObjectId.Parse(messageId));
            var update = Builders<Message>.Update.Set(m => m.IsRead, true);
            await _messages.UpdateOneAsync(filter, update);
        }
    }
}
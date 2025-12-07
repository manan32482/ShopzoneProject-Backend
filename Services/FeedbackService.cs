using MongoDB.Driver;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class FeedbackService : IFeedbackService
    {
        private readonly IMongoCollection<Feedback> _feedback;

        // Constructor mein feedback collection ko initialize kar rahe hain
        public FeedbackService(IMongoClient client)
        {
            var database = client.GetDatabase("YourDatabaseName");
            _feedback = database.GetCollection<Feedback>("FeedbackCollection");
        }

        public async Task<List<Feedback>> GetAllFeedbacksAsync()
        {
            // Feedback collection se saare feedback records ko retrieve karen
            return await _feedback.Find( _=> true).ToListAsync();
        }

        // Feedback ko create karne ka method
        public async Task CreateFeedbackAsync(Feedback feedback)
        {
            // Yahan email ko bhi set karein agar zarurat hai
            if (string.IsNullOrEmpty(feedback.Email))
            {
                throw new ArgumentException("Email is required.");
            }

            await _feedback.InsertOneAsync(feedback);  // Feedback insert karta hai
        }

        // Baqi methods yahan hon gay (jaise get, delete, etc.)
    }
}
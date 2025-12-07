using System.Threading.Tasks;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public interface IFeedbackService

    {
        Task<List<Feedback>> GetAllFeedbacksAsync();
        Task CreateFeedbackAsync(Feedback feedback);
    }
}

using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FeedbackController : ControllerBase
    {
        private readonly IFeedbackService _feedbackService;

        // Constructor mein FeedbackService inject kar rahe hain
        public FeedbackController(IFeedbackService feedbackService)
        {
            _feedbackService = feedbackService;
        }

        [HttpGet("feedback")]
        public async Task<IActionResult> GetAllFeedbacks()
        {
            var feedbacks = await _feedbackService.GetAllFeedbacksAsync();
            return Ok(feedbacks);
        }

        // Feedback submit karne ka method
        [HttpPost("submit")]
        public async Task<IActionResult> SubmitFeedback([FromBody] Feedback feedback)
        {
            // Model validation
            if (feedback == null || string.IsNullOrEmpty(feedback.Email) || string.IsNullOrEmpty(feedback.Type) || string.IsNullOrEmpty(feedback.Message))
            {
                return BadRequest(new { message = "Email, type, and message are required." });
            }

            // Feedback save karta hai
            await _feedbackService.CreateFeedbackAsync(feedback);
            return Ok(new { message = "Feedback successfully submitted" });  // Success message
        }
    }
}

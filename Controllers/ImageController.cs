using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class ImageController : ControllerBase
    {
        private readonly IUserServices _userServices;
        public ImageController(IUserServices userServices)
        {
            _userServices = userServices;
        }
        public ActionResult<List<ImageModel>> GetAllImage()
        {
            return _userServices.GetAllImage();
        }
        //[HttpGet("images")]
        //public async Task<IActionResult> GetAllImages()
        //{
        //    var images = await _userServices.GetAllImages();
        //    return Ok(images);
        //}

    }
}

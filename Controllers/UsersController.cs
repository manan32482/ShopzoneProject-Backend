
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic; // Add this for List<T>
using System.Threading.Tasks;
using WebApplication1.Models;
using WebApplication1.Services;
using WebApplication1.Extension; // TokenExtension کے لیے
using Microsoft.Extensions.Configuration; // IConfiguration کے لیے

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserServices _userServices;
        private readonly IConfiguration _configuration; // IConfiguration کا اضافہ

        public UsersController(IUserServices userServices, IConfiguration configuration)
        {
            _userServices = userServices;
            _configuration = configuration; // _configuration کی تعریف
        }

        [HttpGet]
        public ActionResult<List<UserModel>> GetAllUsers()
        {
            return _userServices.GetAllUsers();
        }

        [HttpPost("Signin")]
        public ActionResult SignIn(SignInModel signInModel)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = _userServices.GetUserByEmail(signInModel.Email);
            if (user == null)
            {
                return NotFound("Email not registered.");
            }

            var isPasswordValid = _userServices.ValidatePassword(signInModel.Password, user.Password);
            if (!isPasswordValid)
            {
                return Unauthorized("Incorrect Password.");
            }

            user.AccessToken = TokenExtension.GenerateToken(signInModel, user.UserId, _configuration); // درست استعمال
            user.RefreshToken = TokenExtension.GenerateRefreshToken(); // درست استعمال
            return Ok(user);
        }

        [HttpPost("signup")]
        public async Task<IActionResult> SignUp([FromBody] SignUpModel signUpModel)
        {
            var response = "";
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                response = await _userServices.CreateUserAsync(signUpModel);
            }
            return Ok(response);
        }
        [HttpGet("profile")]
        public IActionResult GetUserProfile(string email)
        {
            var user = _userServices.GetUserByEmail(email);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            return Ok(user);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteUser([FromBody] DeleteUserRequest request)
        {

            if (request == null || string.IsNullOrEmpty(request.Email))
            {
                return BadRequest("Email is required.");
            }


            var user = _userServices.GetUserByEmail(request.Email);

            if (user == null)
            {
                return NotFound("User not found.");
            }


            var isDeleted = await _userServices.DeleteUserAsync(request.Email);
            if (!isDeleted)
            {
                return StatusCode(500, "Error deleting user.");
            }

            return Ok("User deleted successfully.");
        }

    }
}







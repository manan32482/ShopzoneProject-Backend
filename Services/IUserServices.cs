using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;
namespace WebApplication1.Services
{
    public interface IUserServices
    {
        List<UserModel> GetAllUsers();
        UserModel GetUserByEmail(string email);
        //  UserModel GetUserFromEmail(string email);
        bool ValidatePassword(string inputPassword, string storedHashedPassword);
        Task<string> CreateUserAsync(SignUpModel signUpModel);
        Task<UserModel> UpdateUserAsync(string email, UserModel userModel);
        Task<bool> DeleteUserAsync(string email); // Add this method

    }
}


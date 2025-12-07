



using MongoDB.Driver;
using WebApplication1.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using BCrypt.Net;
using System;

namespace WebApplication1.Services
{
    public class UserServices : IUserServices
    {
        private readonly IMongoCollection<UserModel> _users;

        public UserServices(IUserDataBaseSettings usersDataBaseSettings, IMongoClient mongoClient)
        {
            var database = mongoClient.GetDatabase(usersDataBaseSettings.DataBaseName);
            _users = database.GetCollection<UserModel>("users");
        }

        public List<UserModel> GetAllUsers()
        {
            return _users.Find(user => true).ToList();
        }

        public UserModel GetUserByEmail(string email)
        {
            return _users.Find(user => user.Email == email).FirstOrDefault();
        }

        public bool ValidatePassword(string inputPassword, string storedHashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(inputPassword, storedHashedPassword);
        }

        public async Task<string> CreateUserAsync(SignUpModel signUpModel)
        {
            try
            {
                var existingUser = await _users.Find(user => user.Email.ToLower() == signUpModel.Email.ToLower()).FirstOrDefaultAsync();

                if (existingUser != null)
                {
                    return "Email already exists";
                }

                var encryptedPassword = BCrypt.Net.BCrypt.HashPassword(signUpModel.Password);

                var user = new UserModel
                {
                    UserId = "",
                    UserName = signUpModel.Name,
                    Email = signUpModel.Email,
                    Password = encryptedPassword,
                    Image = signUpModel.Image,
                    PhoneNumber = signUpModel.phonenumber,
                    Role = "",
                    Status = "Ok",
                };

                await _users.InsertOneAsync(user);
                return "User created successfully";
            }
            catch (Exception exception)
            {
                throw exception;
            }
        }

        public async Task<UserModel> UpdateUserAsync(string email, UserModel userModel)
        {
            var updateResult = await _users.ReplaceOneAsync(u => u.Email == email, userModel);
            if (updateResult.IsAcknowledged && updateResult.ModifiedCount > 0)
            {
                return userModel;
            }
            return null;
        }

        public async Task<bool> DeleteUserAsync(string email)
        {
            var deleteResult = await _users.DeleteOneAsync(user => user.Email == email);
            return deleteResult.IsAcknowledged && deleteResult.DeletedCount > 0;
        }

    }
}










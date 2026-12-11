using HelpDeskAPI.Models;
using Microsoft.AspNetCore.Identity;
using HelpDeskAPI.Interfaces;

namespace HelpDeskAPI.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;

       
        public UserService(
   IUserRepository userRepository,
    IPasswordHasher<User> passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<User?> GetUserById(int id)
        {
            return await _userRepository.GetUserById(id);

        }

        public async Task<List<User>> GetAllUsers()
        {
            return await _userRepository.GetAllUsers();
        }

        public async Task<User> CreateUser(User user, string password)
        {
            return await CreateUserWithRole(user, password, "Employee");
        }

        public async Task<User> CreateTechnician(User user, string password)
        {
            return await CreateUserWithRole(user, password, "Technician");
        }

        private async Task<User> CreateUserWithRole(
            User user,
            string password,
            string role)
        {
            var existingUser = await _userRepository.GetUserByEmail(user.Email);

            if (existingUser != null)
            {
                throw new InvalidOperationException("Email already registered.");
            }

            user.Role = role;

            user.PasswordHash = _passwordHasher.HashPassword(user, password);

            await _userRepository.AddUser(user);

            return user;
        }

        public async Task<User?> UpdateUser(int id, User updatedUser)
        {
            var user = await _userRepository.GetUserById(id);

            if (user == null)
            {
                return null;
            }

            // Check whether another user already uses this email
            var existingUser = await _userRepository.GetUserByEmail(updatedUser.Email);

            if (existingUser != null && existingUser.Id != id)
            {
                throw new InvalidOperationException("Email is already in use.");
            }

            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;

            await _userRepository.UpdateUser(user);

            return user;
        }

        public async Task<bool> DeleteUser(int id)
        {
            var user = await _userRepository.GetUserById(id);

            if(user == null)
            {
                return false;
            }

            await _userRepository.DeleteUser(user);

            return true;
        }

        public async Task<User?> Login(string email, string password)
        {
            var user = await _userRepository.GetUserByEmail(email);
            if (user == null)
            {
                return null;
            }
            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }
            return user;
        }
    }
}
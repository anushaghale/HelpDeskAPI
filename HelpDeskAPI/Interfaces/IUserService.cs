using HelpDeskAPI.Models;

namespace HelpDeskAPI.Interfaces;

public interface IUserService
{
    Task<List<User>> GetAllUsers();

    Task<User?> GetUserById(int id);

    Task<User> CreateUser(User user, string password);

    Task<User?> UpdateUser(int id, User updatedUser);

    Task<bool> DeleteUser(int id);

    Task<User?> Login(string email, string password);

    Task<User> CreateTechnician(User user, string password);
}
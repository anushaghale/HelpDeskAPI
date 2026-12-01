using HelpDeskAPI.Models;

namespace HelpDeskAPI.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>> GetAllUsers();

        Task<User?> GetUserById(int id);

        Task<User?> GetUserByEmail(string email);

        Task AddUser(User user);

        Task UpdateUser(User user);

        Task DeleteUser(User user);
    }
}

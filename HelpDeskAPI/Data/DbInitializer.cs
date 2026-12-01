using HelpDeskAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskAPI.Data;

public class DbInitializer
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;

    public DbInitializer(
        ApplicationDbContext context,
        IPasswordHasher<User> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task SeedAdminAsync(string email, string password)
    {
        var existingAdmin = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);

        if (existingAdmin != null)
        {
            return;
        }

        var admin = new User
        {
            Name = "System Admin",
            Email = email,
            Role = "Admin"
        };

        admin.PasswordHash = _passwordHasher.HashPassword(admin, password);

        await _context.Users.AddAsync(admin);

        await _context.SaveChangesAsync();
    }

}
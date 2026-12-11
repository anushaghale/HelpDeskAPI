using Microsoft.AspNetCore.Mvc;
using HelpDeskAPI.Services;
using HelpDeskAPI.DTOs;
using HelpDeskAPI.Models;
using Microsoft.AspNetCore.Authorization;
using HelpDeskAPI.Interfaces;

namespace HelpDeskAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        private readonly TokenService _tokenService;

        public UserController(IUserService userService, TokenService tokenService)
        {
            _userService = userService;
            _tokenService = tokenService;
        }

        [Authorize]
        [HttpGet("profile")]
        public IActionResult GetProfile()
        {
            return Ok("You are authenticated!");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin")]
        public IActionResult AdminDashboard()
        {
            return Ok(new
            {
                message = "Welcome to the Admin Dashboard!"
            });
        }


        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userService.GetAllUsers();

            var result = users.Select(user => new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            });


            return Ok(result);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userService.GetUserById(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            });
        }

        [HttpPost]

        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
        {
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email
            };
            try
            {
                var createdUser = await _userService.CreateUser(user, dto.Password);
                return CreatedAtAction(nameof(GetUserById), new { id = createdUser.Id },
                     new
                     {
                         createdUser.Id,
                         createdUser.Name,
                         createdUser.Email,
                         createdUser.Role
                     });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpPost("Login")]

        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _userService.Login(dto.Email, dto.Password);
            if (user == null)
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            var token = _tokenService.GenerateToken(user);

            return Ok(new
            {
                message = "Login successful.",
                token = token,
                user = new UserResponseDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = user.Role
                }
            });

        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto dto)
        {
            try
            {
                var user = new User
                {
                    Name = dto.Name,
                    Email = dto.Email
                };

                var updatedUser = await _userService.UpdateUser(id, user);

                if (updatedUser == null)
                {
                    return NotFound();
                }

                return Ok(new UserResponseDto
                {
                    Id = updatedUser.Id,
                    Name = updatedUser.Name,
                    Email = updatedUser.Email,
                    Role = updatedUser.Role
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            bool result = await _userService.DeleteUser(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }


        [HttpPost("technicians")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateTechnician(
        [FromBody] CreateTechnicianDto dto)
        {
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email
            };

            try
            {
                var createdUser = await _userService.CreateTechnician(
                    user,
                    dto.Password
                );

                return CreatedAtAction(
                    nameof(GetUserById),
                    new { id = createdUser.Id },
                    new UserResponseDto
                    {
                        Id = createdUser.Id,
                        Name = createdUser.Name,
                        Email = createdUser.Email,
                        Role = createdUser.Role
                    }
                );
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpGet("technicians")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetTechnicians()
        {
            var users = await _userService.GetAllUsers();

            var technicians = users
                .Where(user => user.Role == "Technician")
                .Select(user => new UserResponseDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = user.Role
                });

            return Ok(technicians);
        }
    }
}

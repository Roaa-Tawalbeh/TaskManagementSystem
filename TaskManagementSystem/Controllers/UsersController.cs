using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Context;
using TaskManagementSystem.DTOs;
using TaskManagementSystem.Models;
namespace TaskManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        public UsersController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult Register([FromBody] CreateUserDto dto)
        {
            User user = new User()
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = dto.Password
            };
            _context.Users.Add(user);
            _context.SaveChanges();
            return Ok("User registered successfully");
        }
    }
}

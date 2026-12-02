using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Context;
using TaskManagementSystem.DTOs;
using TaskManagementSystem.Models;

namespace TaskManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult AddCategory([FromBody] CreateCategoryDto dto)
        {
            Category category = new Category()
            {
                Name = dto.Name,
                ColorHex = dto.ColorHex
            };
            _context.Categories.Add(category);
            _context.SaveChanges();
            return Ok("Category added successfully");
        }
    }
}
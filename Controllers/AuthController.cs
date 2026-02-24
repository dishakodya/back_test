using back_test.Models;
using back_test.Services;
using BCrypt.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace back_test.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IAuthService _authService;

        public AuthController(
            AppDbContext context,
            IAuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                return Unauthorized("Invalid email or password");

            bool isValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.Password);

            if (!isValid)
                return Unauthorized("Invalid email or password");

            var token = _authService.GenerateJwtToken(user);

            return Ok(new { token });
        }

        //[Authorize(Roles = "MANAGER")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var users = await _context.Users
                    .Include(u => u.Role)
                    .Select(u => new
                    {
                        u.Id,
                        u.Name,
                        u.Email,
                        u.Password,
                        u.CreatedAt,
                        Role = u.Role.Name
                    })
                    .ToListAsync();

                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error getting users", error = ex.Message });
            }
        }
        //[HttpPost]
        //public async Task<IActionResult> Register(User user)
        //{
        //    if (!ModelState.IsValid)
        //        return BadRequest(ModelState);

        //    user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);

        //    _context.Users.Add(user);
        //    await _context.SaveChangesAsync();

        //    return Created("", new { user.Id, user.Name, user.Email });
        //}

    }
}
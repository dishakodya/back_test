using back_test.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace back_test.Controllers
{
    [ApiController]
    [Route("tickets")]
    public class TicketsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TicketsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [Authorize(Roles = "USER,MANAGER")]
        public async Task<IActionResult> CreateTicket(CreateTicketDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(dto.Priority))
                return BadRequest("Priority is required.");

            var priority = dto.Priority.Trim().ToUpper();

            if (priority != "LOW" && priority != "MEDIUM" && priority != "HIGH")
                return BadRequest("Priority must be LOW, MEDIUM or HIGH.");

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            var userId = int.Parse(userIdClaim.Value);

            var ticket = new Ticket
            {
                Title = dto.Title,
                Description = dto.Description,
                Priority = priority,
                Status = "OPEN",
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return NotFound("User not found.");

            return StatusCode(201, new TicketResponseDTO
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                Status = ticket.Status,
                Priority = ticket.Priority,
                CreatedAt = ticket.CreatedAt,
                CreatedBy = new UserResponseDTO
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    CreatedAt = user.CreatedAt,
                    Role = new RoleDto
                    {
                        Id = user.Role.Id,
                        Name = user.Role.Name
                    }
                },
                AssignedTo = null
            });
        }

        [HttpGet]
        [Authorize(Roles = "MANAGER,SUPPORT,USER")]
        public async Task<IActionResult> GetTickets()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            var roleClaim = User.FindFirst(ClaimTypes.Role);

            if (userIdClaim == null || roleClaim == null)
                return Unauthorized();

            var userId = int.Parse(userIdClaim.Value);
            var role = roleClaim.Value;

            var query = _context.Tickets
                .Include(t => t.CreatedByNavigation).ThenInclude(u => u.Role)
                .Include(t => t.AssignedToNavigation).ThenInclude(u => u.Role)
                .AsQueryable();



            var tickets = await query.ToListAsync();

            var result = tickets.Select(t => new TicketResponseDTO
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                Priority = t.Priority,
                CreatedAt = t.CreatedAt,

                CreatedBy = new UserResponseDTO
                {
                    Id = t.CreatedByNavigation.Id,
                    Name = t.CreatedByNavigation.Name,
                    Email = t.CreatedByNavigation.Email,
                    CreatedAt = t.CreatedByNavigation.CreatedAt,
                    Role = new RoleDto
                    {
                        Id = t.CreatedByNavigation.Role.Id,
                        Name = t.CreatedByNavigation.Role.Name
                    }
                },


            });

            return Ok(result);
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "MANAGER")]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            var ticket = await _context.Tickets
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null)
                return NotFound();

            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        [HttpPatch("{id}/assign")]
        public async Task<IActionResult> AssignTicket(int id, [FromBody] AssignTicketDTO dto)
        {
            var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);
            if (ticket == null)
                return NotFound();

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.UserId);
            if (user == null)
                return BadRequest("User not found");

            ticket.AssignedTo = user.Id;
            await _context.SaveChangesAsync();

            var result = new
            {
                ticket.Id,
                ticket.Title,
                ticket.Description,
                ticket.Status,
                ticket.Priority,
                ticket.CreatedBy,
                AssignedTo = user.Id,
                ticket.CreatedAt
            };

            return Ok(result);
        }
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateTicketStatus(int id, [FromBody] UpdateTicketStatusDTO dto)
        {
            var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id);
            if (ticket == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(dto.Status))
                return BadRequest("Status is required");

            ticket.Status = dto.Status;
            await _context.SaveChangesAsync();

            var result = new
            {
                ticket.Id,
                ticket.Title,
                ticket.Description,
                ticket.Status,
                ticket.Priority,
                ticket.CreatedBy,
                ticket.AssignedTo,
                ticket.CreatedAt
            };

            return Ok(result);
        }




    }
}
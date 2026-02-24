using back_test.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace back_test.Controllers
{
    [ApiController]
    [Route("tickets/{ticketId}/comments")]
    [Authorize(Roles = "MANAGER,SUPPORT")]
    public class TicketCommentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TicketCommentsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> AddComment(int ticketId, [FromBody] AddCommentDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var ticket = await _context.Tickets
                .FirstOrDefaultAsync(t => t.Id == ticketId);

            if (ticket == null)
                return NotFound();

            var userId = int.Parse(User.Claims.First(c => c.Type == "id").Value);

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return Unauthorized();

            var comment = new TicketComment
            {
                TicketId = ticketId,
                UserId = userId,
                Comment = dto.Comment,
                CreatedAt = DateTime.UtcNow
            };

            _context.TicketComments.Add(comment);
            await _context.SaveChangesAsync();

            var result = new TicketCommentResponseDTO
            {
                Id = comment.Id,
                Comment = comment.Comment,
                CreatedAt = comment.CreatedAt,
                User = new UserResponseDTO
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
                }
            };

            return CreatedAtAction(nameof(GetComments), new { ticketId = ticketId }, result);
        }

        [HttpGet]
        public async Task<IActionResult> GetComments(int ticketId)
        {
            var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == ticketId);

            if (ticket == null)
                return NotFound();

            var comments = await _context.TicketComments
                .Where(c => c.TicketId == ticketId)
                .Include(c => c.User)
                .ThenInclude(u => u.Role)
                .Select(c => new TicketCommentResponseDTO
                {
                    Id = c.Id,
                    Comment = c.Comment,
                    CreatedAt = c.CreatedAt,
                    User = new UserResponseDTO
                    {
                        Id = c.User.Id,
                        Name = c.User.Name,
                        Email = c.User.Email,
                        CreatedAt = c.User.CreatedAt,
                        Role = new RoleDto
                        {
                            Id = c.User.Role.Id,
                            Name = c.User.Role.Name
                        }
                    }
                })
                .ToListAsync();

            return Ok(comments);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var comment = await _context.TicketComments
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment == null)
                return NotFound();

            var currentUserId = int.Parse(User.Claims.First(c => c.Type == "id").Value);
            var currentUserRole = User.Claims.First(c => c.Type == "role").Value;

            if (comment.UserId != currentUserId && currentUserRole != "MANAGER")
                return Forbid();

            _context.TicketComments.Remove(comment);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        [HttpPatch("comments/{id}")]
        [Authorize(Roles = "MANAGER,SUPPORT")]
        public async Task<IActionResult> EditComment(int id, [FromBody] EditCommentDTO dto)
        {
            var comment = await _context.TicketComments.FirstOrDefaultAsync(c => c.Id == id);
            if (comment == null)
                return NotFound();

            var currentUserId = int.Parse(User.Claims.First(c => c.Type == "id").Value);
            var currentUserRole = User.Claims.First(c => c.Type == "role").Value;

            if (comment.UserId != currentUserId && currentUserRole != "MANAGER")
                return Forbid();

            if (string.IsNullOrWhiteSpace(dto.Comment))
                return BadRequest("Comment cannot be empty");

            comment.Comment = dto.Comment;
            await _context.SaveChangesAsync();

            var result = new
            {
                comment.Id,
                comment.Comment,
                comment.UserId,
                comment.CreatedAt
            };

            return Ok(result);
        }


    }
}
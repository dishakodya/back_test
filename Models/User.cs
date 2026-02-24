using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace back_test.Models;

public partial class User
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public int RoleId { get; set; }

    public DateTime? CreatedAt { get; set; }

    [JsonIgnore]
    public virtual Role Role { get; set; } = null!;
    [JsonIgnore]
    public virtual ICollection<Ticket> TicketAssignedToNavigations { get; set; } = new List<Ticket>();

    [JsonIgnore]
    public virtual ICollection<TicketComment> TicketComments { get; set; } = new List<TicketComment>();

    [JsonIgnore]
    public virtual ICollection<Ticket> TicketCreatedByNavigations { get; set; } = new List<Ticket>();

    [JsonIgnore]
    public virtual ICollection<TicketStatusLog> TicketStatusLogs { get; set; } = new List<TicketStatusLog>();
}
public class LoginDTO
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}
public class UserResponseDTO
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public RoleDto Role { get; set; }   
    public DateTime? CreatedAt { get; set; }
}

public class RoleDto
{
    public int Id { get; set; }
    public string Name { get; set; }
}
public class CreateUserDTO
{

    public string Name { get; set; }

    public string Email { get; set; }


    public string Password { get; set; }

    public string Role { get; set; } = null!;
}
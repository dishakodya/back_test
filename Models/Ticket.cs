using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace back_test.Models;

public partial class Ticket
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string? Status { get; set; }

    public string? Priority { get; set; }

    public int CreatedBy { get; set; }

    public int? AssignedTo { get; set; }

    public DateTime? CreatedAt { get; set; }

    [JsonIgnore]
    public virtual User? AssignedToNavigation { get; set; }

    [JsonIgnore]
    public virtual User CreatedByNavigation { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<TicketComment> TicketComments { get; set; } = new List<TicketComment>();
}
public class CreateTicketDTO
{
    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Priority { get; set; } = null!;
}
public class TicketResponseDTO
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string Priority { get; set; } = null!;

    public UserResponseDTO CreatedBy { get; set; } = null!;

    public UserResponseDTO? AssignedTo { get; set; }

    public DateTime? CreatedAt { get; set; }
}
public class AssignTicketDTO
{
    public int UserId { get; set; }
}
public class UpdateTicketStatusDTO
{
    public string Status { get; set; } = null!;
}
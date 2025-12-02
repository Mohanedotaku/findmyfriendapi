using System.ComponentModel.DataAnnotations;

namespace findmyfriendapi.Models.DTOs;

public class CreateLocationRequestDto
{
    [Required]
    [MaxLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Message { get; set; }

    // UserId will come from JWT token, not from request body
}

using System.ComponentModel.DataAnnotations;

namespace findmyfriendapi.Models.DTOs;

public class CreateLocationResponseDto
{
    [Required]
    [MaxLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    public decimal Latitude { get; set; }

    [Required]
    public decimal Longitude { get; set; }

    // UserId will come from JWT token, not from request body
}

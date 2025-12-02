using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace findmyfriendapi.Models;

[Table("location_requests")]
public class LocationRequest
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("user_id")]
    public int UserId { get; set; }

    [Required]
    [MaxLength(20)]
    [Column("phone_number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Column("message")]
    public string? Message { get; set; }

    [Column("timestamp")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [Column("is_responded")]
    public bool IsResponded { get; set; } = false;

    // Navigation property
    [ForeignKey("UserId")]
    public User User { get; set; } = null!;
}

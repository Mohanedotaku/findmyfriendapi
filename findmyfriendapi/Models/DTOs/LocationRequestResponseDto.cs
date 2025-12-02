namespace findmyfriendapi.Models.DTOs;

public class LocationRequestResponseDto
{
    public int Id { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Message { get; set; }
    public DateTime Timestamp { get; set; }
    public bool IsResponded { get; set; }
    public int UserId { get; set; }
}

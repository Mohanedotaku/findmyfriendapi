namespace findmyfriendapi.Models.DTOs;

public class LocationRequestDto
{
    public int Id { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Message { get; set; }
    public DateTime Timestamp { get; set; }
    public bool IsResponded { get; set; }
}

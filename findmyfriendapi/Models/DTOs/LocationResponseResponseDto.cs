namespace findmyfriendapi.Models.DTOs;

public class LocationResponseResponseDto
{
    public int Id { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public DateTime Timestamp { get; set; }
    public int UserId { get; set; }
}

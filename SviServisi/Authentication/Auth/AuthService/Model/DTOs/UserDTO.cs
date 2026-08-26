namespace AuthService.Model.DTO;

public class UserDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public int Points { get; set; }
}
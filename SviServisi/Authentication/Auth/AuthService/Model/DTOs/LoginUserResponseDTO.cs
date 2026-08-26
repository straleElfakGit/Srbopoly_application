namespace AuthService.Model.DTO;

public class LoginUserResponseDTO
{
    public required string Token { get; set; }
    public required int UserId { get; set; }
    public required string Username { get; set; }
    public int Points { get; set; }
}
namespace ECommerce.API.Models.Auth;

public class AuthResponseDto
{
    public string Token { get; set; }
    public string UserId { get; set; }
    public string Email { get; set; }
    public string Funcao { get; set; }
}

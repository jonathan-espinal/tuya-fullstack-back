namespace CreditApp.Auth.Dtos;


[Serializable]
public class LoginRequestDto
{
    public string? Email {  get; set; }
    public string? Password { get; set; }
}

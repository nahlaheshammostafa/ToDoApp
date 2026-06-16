using TodoApp.Application.ApplicationUsers.Dtos;

namespace TodoApp.Application.ApplicationUsers.Contracts;

public interface IAuthAppService
{
    Task<bool> Register(RegisterDto User);
    Task<bool> Login(LoginDto User);
    public string GenerateJwtToken(LoginDto user);
}

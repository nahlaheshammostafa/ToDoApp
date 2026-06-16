
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TodoApp.Application.ApplicationUsers.Contracts;
using TodoApp.Application.ApplicationUsers.Dtos;

namespace TodoApp.Application.ApplicationUsers.Services;

public class AuthAppService : IAuthAppService
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IConfiguration _config;
    public AuthAppService(UserManager<IdentityUser> userManager, IConfiguration config)
    {
        _userManager = userManager;
        _config = config;
    }

    public string GenerateJwtToken(LoginDto user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.UserName)
        };
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config.GetSection("Jwt:key").Value));

        var signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha512Signature);
        var securityToken = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(60),
            signingCredentials: signingCredentials,
            issuer: _config.GetSection("Jwt:issuer").Value,
            audience: _config.GetSection("Jwt:audience").Value
        );

        string token = new JwtSecurityTokenHandler().WriteToken(securityToken);
        return token;
    }

    public async Task<bool> Login(LoginDto User)
    {
        var user = await _userManager.FindByNameAsync(User.UserName);
        if (user == null)
            return false;
        return await _userManager.CheckPasswordAsync(user, User.Password);
    }

    public async Task<bool> Register(RegisterDto User)
    {
        var identityUser = new IdentityUser
        {
            UserName = User.UserName,
            Email = User.Email
        };
        var result = await _userManager.CreateAsync(identityUser, User.Password);
        return result.Succeeded;
    }
}

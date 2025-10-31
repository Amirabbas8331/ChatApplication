using BlazorSignalRApp.Model;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
namespace BlazorSignalRApp.JwtGenerator;

public class TokenProvider(IConfiguration configuration)
{
    public string Create(User user)
    {
        var secretkey = configuration["Jwt:Secret"]!;
        var securitykey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretkey));
        var credential=new SigningCredentials(securitykey,SecurityAlgorithms.HmacSha256);

        var TokenDiscriptor = new SecurityTokenDescriptor()
        {
        Subject= new ClaimsIdentity
            (
            [
                 new Claim(JwtRegisteredClaimNames.Sub,user.Id.ToString()),
                 new Claim(JwtRegisteredClaimNames.Email,user.Email),
                 new Claim(JwtRegisteredClaimNames.EmailVerified,user.EmailConfirmed.ToString())
            ]
            ),
        Expires= DateTime.UtcNow.AddMinutes(60),
        SigningCredentials=credential,
        Issuer = configuration["Jwt:Issuer"],
        Audience = configuration["Jwt:Audience"]
        };
        var TokenHandler=new JsonWebTokenHandler();
        string token=TokenHandler.CreateToken(TokenDiscriptor);
        return token;
    }
}

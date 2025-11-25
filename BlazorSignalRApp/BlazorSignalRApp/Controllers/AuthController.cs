using BlazorSignalRApp.Dbcontext;
using BlazorSignalRApp.JwtGenerator;
using BlazorSignalRApp.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public partial class AuthController : ControllerBase
{
    private readonly TokenProvider _tokenProvider;
    private readonly UserIdentityDbcontext _dbcontext;
    private readonly PasswordHasher<User> _hasher;


    public AuthController(UserIdentityDbcontext dbcontext, TokenProvider tokenProvider, PasswordHasher<User> hasher)
    {
       
        _dbcontext = dbcontext;
        _tokenProvider = tokenProvider;
        _hasher=hasher;
    }
    [HttpPost("GetMessages")]
    public async Task<IActionResult> Login([FromBody] LoginModel request)
    {

        var user = await _dbcontext.Users.FirstOrDefaultAsync(x => x.Email == request.Email);
        if (user is null || !user.EmailConfirmed) throw new Exception("user not found");
        var verified = _hasher.VerifyHashedPassword(user, user.PasswordHash!, request.Password);
        if (verified == 0) throw new Exception("Password is incorrect");
        var token = _tokenProvider.Create(user);
        if (token is  null)
        {
            return Unauthorized();
        }
        return Ok(new { Token = token,user.UserName });
     
    }
    public async Task<IEnumerable<User>> GetMessages()
    {
      return await _dbcontext.Users.ToListAsync();
    }
}


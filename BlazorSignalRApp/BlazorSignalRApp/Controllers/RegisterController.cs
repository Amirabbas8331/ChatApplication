using BlazorSignalRApp.Dbcontext;
using BlazorSignalRApp.JwtGenerator;
using BlazorSignalRApp.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlazorSignalRApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RegisterController : ControllerBase
{
    private readonly UserIdentityDbcontext _dbcontext;
    private readonly PasswordHasher<User> _hasher;


    public RegisterController(UserIdentityDbcontext dbcontext, PasswordHasher<User> hasher)
    {

        _dbcontext = dbcontext;
        _hasher = hasher;
    }
    [HttpPost("SignIn")]
    public async Task<IActionResult> SignIn([FromBody]UserDto userDto)
    {
        var FindUser = await _dbcontext.Users.FirstOrDefaultAsync(x => x.Email == userDto.Email);
        if (!Model.User.Validate(FindUser!, userDto))
        {
            return BadRequest("User already Exists");
        }
        var users = Model.User.Create(userDto.Email!, userDto.UserName!, userDto.PhoneNumber!, userDto.Password!);
        var Hashedpass = _hasher.HashPassword(users, users.PasswordHash!);
        if (Hashedpass is null) throw new Exception("Password is null");
        users.PasswordHash = Hashedpass;
        await SaveAsync(users);
        return Ok(new { id = users.Id, Username = users.UserName });
    }

    private async Task SaveAsync(User users)
    {
        await _dbcontext.Users.AddAsync(users);
        await _dbcontext.SaveChangesAsync();
    }
}


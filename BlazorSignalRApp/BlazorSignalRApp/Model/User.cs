using BlazorSignalRApp.Dbcontext;
using Microsoft.AspNetCore.Identity;

namespace BlazorSignalRApp.Model;

public  class User:IdentityUser
{
    public string? Initials { get; set; }
    public static User Create(string Email,string UserName,string PhoneNumber,string Password)
    {
        return new User()
        {
            Id = Guid.NewGuid().ToString(),
            UserName = UserName,
            Email = Email,
            PhoneNumber = PhoneNumber,
            PasswordHash=Password,
            EmailConfirmed = true
        };
    }
    public static bool Validate(User user, UserDto userDto)
    {
        return user switch
        {
            not null when user.UserName == userDto.UserName=>false,
            not null when user.PhoneNumber == userDto.PhoneNumber => false,

            not null when user.Email == userDto.Email => false,

            not null when user.PhoneNumber == userDto.PhoneNumber => false,

            _ => true
        };
    }


}

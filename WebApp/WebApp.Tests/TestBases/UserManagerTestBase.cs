using Microsoft.AspNetCore.Identity;
using NSubstitute;

namespace WebApp.Tests.TestBases;

public abstract class UserManagerTestBase
{
    protected static UserManager<TUser> GetUserManager<TUser>()
        where TUser : class
    {
        var store = Substitute.For<IUserStore<TUser>>();
        var passwordHasher = Substitute.For<IPasswordHasher<TUser>>();
        IList<IUserValidator<TUser>> userValidators = new List<IUserValidator<TUser>>
        {
            new UserValidator<TUser>()
        };
        IList<IPasswordValidator<TUser>> passwordValidators = new List<IPasswordValidator<TUser>>
        {
            new PasswordValidator<TUser>()
        };
        userValidators.Add(new UserValidator<TUser>());
        passwordValidators.Add(new PasswordValidator<TUser>());
        var userManager = Substitute.For<UserManager<TUser>>(store, null, passwordHasher, userValidators, passwordValidators, null, null, null, null);
        return userManager;
    }
}
using System;
using ApiEcommerce.Models;
using ApiEcommerce.Models.Dtos;

namespace ApiEcommerce.Repository;

public class UserRepository : IUserRepository
{
    //Creamos una instancia del contexto
    private readonly AplicationDbContext _db;
    //Constructor
    public UserRepository(AplicationDbContext db)
    {
        _db = db;
    }
    public User? GetUser(int IdUser)
    {
        return _db.Users.FirstOrDefault(u => u.IdUser == IdUser);
    }

    public ICollection<User> GetUsers()
    {
        return _db.Users.OrderBy(u=> u.UserName).ToList();
    }

    public bool IsUniqueUser(string username)
    {
        return !_db.Users.Any(u => u.UserName.ToLower().Trim()== username.ToLower().Trim());
    }

    public Task<UserLoginResponseDto> Login(UserLoginDto userLoginDto)
    {
        throw new NotImplementedException();
    }

    public Task<User> Register(CreateUserDto createUserDto)
    {
        throw new NotImplementedException();
    }
}

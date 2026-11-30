using System;
using ApiEcommerce.Models;
using ApiEcommerce.Models.Dtos;

namespace ApiEcommerce.Repository;

public interface IUserRepository
{
     ICollection<User> GetUsers();
     User? GetUser (int IdUser);
     bool IsUniqueUser(string username);
     Task<UserLoginResponseDto> Login(UserLoginDto userLoginDto);
     Task<User> Register(CreateUserDto createUserDto);
    bool IsUniqueUser(object username);
}

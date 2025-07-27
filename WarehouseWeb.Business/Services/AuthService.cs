using WarehouseWeb.Business.Common;
using WarehouseWeb.Business.Common.Exceptions;
using WarehouseWeb.Business.Other;
using WarehouseWeb.Business.Other.Interfaces;
using WarehouseWeb.Business.Services.Interfaces;
using WarehouseWeb.Data.Entities;
using WarehouseWeb.Data.Repositories.Interfaces;

namespace WarehouseWeb.Business.Services;

public class AuthService : IAuthService
{   
    private readonly IUserRepository _userRepository;
    private readonly IJwtProvider _jwtProvider;

    public AuthService(IUserRepository userRepository, IJwtProvider jwtProvider)
    {
        _userRepository = userRepository;
        _jwtProvider = jwtProvider;
    }

    public async Task<string> Login(string username, string password)
    {
        var userEntity = await _userRepository.GetByUsername(username);
        if (userEntity == null) throw new InvalidUsernameOrPasswordException("Invalid username or password");

        var isPasswordCorrect = PasswordHasher.Verify(userEntity.HashedPassword, password);

        if (!isPasswordCorrect) throw new InvalidUsernameOrPasswordException("Invalid username or password");
        
        var token = _jwtProvider.GenerateToken(userEntity);
        return token;
    }

    public async Task Register(string username, string password, string email)
    {
        var checkUserEntity = await _userRepository.GetByUsername(username);
        if (checkUserEntity is not null)
        {
            throw new Exception("Username already exists");
        }
        
        var hashedPassword = PasswordHasher.Generate(password);
        
        var userEntity = UserEntity.Create(Guid.NewGuid(), username, email, hashedPassword);
        await _userRepository.Add(userEntity);
    }
}
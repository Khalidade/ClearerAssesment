using ClearerAssesment.DTOs;
using ClearerAssesment.Entities;
using ClearerAssesment.Interface;
using ClearerAssesment.Security;
using BCrypt.Net;

namespace ClearerAssesment.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly JwtGenerator _jwt;

        public AuthService(IUserRepository userRepo, JwtGenerator jwt)
        {
            _userRepo = userRepo;
            _jwt = jwt;
        }
        public async Task RegisterAsync (RegisterRequest request)
        {
            var existing = await _userRepo.GetByUsernameOrEmailAsync (request.Username) ?? await _userRepo.GetByEmailAsync (request.Email);
            if(existing != null) throw new InvalidOperationException("Username or email already exists.");
            var hashed = BCrypt.Net.BCrypt.HashPassword(request.Password, workFactor: 12);
            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = hashed,
                DateCreated = DateTime.UtcNow
            };
            await _userRepo.AddAsync(user);
            await _userRepo.SaveChangesAsync();
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var user = await _userRepo.GetByUsernameOrEmailAsync(request.UsernameOrEmail);
            if (user == null) throw new UnauthorizedAccessException("Invalid credentials.");

            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid credentials.");

            var (token, expires) = _jwt.GenerateToken(user.Id.ToString(), user.Username);
            return new LoginResponse { Token = token, Username = user.Username, ExpiresAt = expires };
        }
        public Task<bool> ValidateTokenAsync(string token)
        {
            // Basic validation using JwtGenerator's parameters
            var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var validationParameters = _jwt.GetValidationParameters();

            try
            {
                handler.ValidateToken(token, validationParameters, out _);
                return Task.FromResult(true);
            }
            catch
            {
                return Task.FromResult(false);
            }
        }
    }
}

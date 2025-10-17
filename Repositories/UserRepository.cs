using ClearerAssesment.Data;
using ClearerAssesment.Entities;
using ClearerAssesment.Interface;
using Microsoft.EntityFrameworkCore;

namespace ClearerAssesment.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AuthDbContext _authDbContext;
        public UserRepository(AuthDbContext authDbContext)
        {
            _authDbContext = authDbContext;
        }
        public async Task AddAsync(User user)
        {
            await _authDbContext.Users.AddAsync(user);
        }

        public async Task<User> GetByEmailAsync(string email)
           => await _authDbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        public async Task<User> GetByIdAsync(long id)
            => await _authDbContext.Users.FindAsync(id);
        public async Task<User> GetByUsernameAsync(string username)
            => await _authDbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username.ToLower() == username.ToLower());
        public async Task<User> GetByUsernameOrEmailAsync(string usernameOrEmail)
        {
            var lower = usernameOrEmail.ToLower();
            return await _authDbContext.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username.ToLower() == lower || u.Email.ToLower() == lower);

        }
        public async Task<IEnumerable<User>> GetAllAsync()
            => await _authDbContext.Users.AsNoTracking().ToListAsync();
        public async Task SaveChangesAsync() => await _authDbContext.SaveChangesAsync();
    }
}

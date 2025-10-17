using ClearerAssesment.Entities;

namespace ClearerAssesment.Interface
{
    public interface IUserRepository
    {
        Task<User> GetByIdAsync(long id);
        Task<User> GetByUsernameAsync(string username);
        Task<User> GetByEmailAsync(string email);
        Task<User> GetByUsernameOrEmailAsync(string usernameOrEmail);
        Task AddAsync(User user);
        Task<IEnumerable<User>> GetAllAsync();
        Task SaveChangesAsync();
    }
}

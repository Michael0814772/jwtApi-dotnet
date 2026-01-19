public interface IUserRepository
{
    // Task<User?> GetByIdAsync(Guid id);
    // Task<User?> GetByUsernameAsync(string username);
    Task<Users?> GetByEmailAsync(string email);
    Task AddAsync(Users user);
    // Task UpdateAsync(User user);
    // Task DeleteAsync(Guid id);
    Task<bool> ExistsByEmailAsync(string email);
}
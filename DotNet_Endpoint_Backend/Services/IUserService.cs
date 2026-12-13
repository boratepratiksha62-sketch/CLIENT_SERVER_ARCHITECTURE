using DemoApp.Models;

namespace DemoApp.Services;

public interface IUserService
{
    Task InitDbAsync();
    Task<List<User>> GetAllAsync();
    Task<User> CreateAsync(UserInput input);
    Task<User> UpdateAsync(int userid, UserInput input);
    Task<User> DeleteAsync(int userid);
}

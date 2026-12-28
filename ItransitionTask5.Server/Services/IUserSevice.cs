using ItransitionTask5.Server.Classes;

namespace ItransitionTask5.Server.Services
{
    public interface IUserService
    {
        Task AddUser(User user);
        Task ChangeStatus(string? confirmToken);
        Task ChangeStatus(string[] emails, UserStatus status);
        Task<User?> GetUserAsync(string email);
        Task<List<User>?> GetUsersAsync();
        Task RemoveUser(string[] emails);
        Task<(bool isExist, User? user)> TryLoginAsync(string email, string password);
    }
}
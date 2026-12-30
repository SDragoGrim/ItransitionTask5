using ItransitionTask5.Server.Classes;
using ItransitionTask5.Server.Classes.Responses;

namespace ItransitionTask5.Server.Services
{
    public interface IUserService
    {
        Task AddUser(User user);
        Task<bool> ConfirmEmail(string confirmToken);
        Task ChangeStatus(string[] emails, UserStatus status);
        Task<User?> GetUserAsync(string email);
        Task<List<UserResponse>?> GetUsersAsync();
        Task RemoveUser(string[] emails);
        Task<(bool isExist, User? user)> TryLoginAsync(string email, string password);
    }
}
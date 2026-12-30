using ItransitionTask5.Server.Classes;
using ItransitionTask5.Server.Classes.Responses;
using ItransitionTask5.Server.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace ItransitionTask5.Server.Services
{
    public class UserService : IUserService
    {
        private readonly UserDbContext _dbContext;
        private readonly IMemoryCache _cache;

        public UserService(UserDbContext dbContext, IMemoryCache cache)
        {
            _dbContext = dbContext;
            _cache = cache;
        }

        public async Task<(bool isExist, User? user)> TryLoginAsync(string email, string password)
        {
            email = email.Trim().ToLower();
            
            var user = await GetUserAsync(email);
            if (user == null || user.Password != password)
            {
                return (false, null);
            }

            if (user.Status != UserStatus.Blocked)
            {
                user.LastLoginAt = DateTime.UtcNow;
                await _dbContext.SaveChangesAsync();
            }

            return (true, user);
        }

        public async Task<User?> GetUserAsync(string email)
        {
            var user = await _dbContext.Users.SingleOrDefaultAsync(u => u.Email == email);
            return user;
        }

        public async Task<List<UserResponse>?> GetUsersAsync()
        {
            var users = await _dbContext.Users
                .OrderBy(u => u.LastLoginAt == null)
                .ThenByDescending(u => u.LastLoginAt)
                .ToListAsync();

            var shortUserList = new List<UserResponse>();
            foreach (var user in users)
            {
                var shortUser = new UserResponse(       
                    name: user.Name,
                    surname: user.Surname,
                    middleName: user.MiddleName,
                    email: user.Email,
                    lastLoginAt: user.LastLoginAt,
                    status: user.Status
                );
                shortUserList.Add(shortUser);
            }
            return shortUserList;
        }

        public async Task AddUser(User user)
        {
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();
        }

        public async Task ChangeStatus(string[] emails, UserStatus status)
        {
            var users = _dbContext.Users.Where(u => emails.Contains(u.Email) && u.Status != status);

            if (status == UserStatus.Active)
            {
                await users.ExecuteUpdateAsync(s => s
                    .SetProperty(u => u.Status, u => u.ConfirmedAt == null ? UserStatus.Unverified : UserStatus.Active)
                );
            }
            else
            {
                await users.ExecuteUpdateAsync(s => s
                    .SetProperty(u => u.Status, status)
                );
            }

            foreach (var email in emails)
            {
                _cache.Remove(CacheKeys.GetSessionCacheKey(email));
            }
        }

        public async Task<bool> ConfirmEmail(string confirmToken)
        {
            var count = await _dbContext.Users
               .Where(u => u.ConfirmToken == confirmToken && u.Status == UserStatus.Unverified)
               .ExecuteUpdateAsync(s => s
                   .SetProperty(u => u.ConfirmedAt, u => u.ConfirmedAt ?? DateTime.UtcNow)
                   .SetProperty(u => u.Status, u => UserStatus.Active)
               );

            return count > 0;
        }

        public async Task RemoveUser(string[] emails)
        {
            await _dbContext.Users
               .Where(u => emails.Contains(u.Email))
               .ExecuteDeleteAsync();

            foreach (var email in emails)
            {
                _cache.Remove(CacheKeys.GetSessionCacheKey(email));
            }
        }
    }
}

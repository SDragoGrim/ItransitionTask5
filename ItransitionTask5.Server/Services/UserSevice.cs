using ItransitionTask5.Server.Classes;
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

        public async Task<List<User>?> GetUsersAsync()
        {
            var user = await _dbContext.Users.ToListAsync();
            return user;
        }

        public async Task AddUser(User user)
        {

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            var options = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromHours(1));

        }

        public async Task ChangeStatus(string? confirmToken)
        {
            await _dbContext.Users
               .Where(u => u.ConfirmToken == confirmToken && u.Status == UserStatus.Unverified)
               .ExecuteUpdateAsync(s => s
                   .SetProperty(u => u.ConfirmedAt, u => u.ConfirmedAt ?? DateTime.UtcNow)
                   .SetProperty(u => u.Status, UserStatus.Active)
               );

        }

        public async Task ChangeStatus(string[] emails, UserStatus status)
        {
            await _dbContext.Users
               .Where(u => emails.Contains(u.Email) && u.Status != status)
               .ExecuteUpdateAsync(s => s
                   .SetProperty(u => u.Status, status)
               );

            foreach (var email in emails)
            {
                _cache.Remove(CacheKeys.GetSessionCacheKey(email));
            }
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

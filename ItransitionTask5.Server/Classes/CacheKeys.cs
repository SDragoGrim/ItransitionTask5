namespace ItransitionTask5.Server.Classes
{
    public class CacheKeys
    {
        public static string GetSessionCacheKey(string email) => $"session_{email}";
        private static string GetUserKey(string email) => email;

    }
}

namespace TECHNOSYNCERP.Services
{
    using Microsoft.Extensions.Caching.Memory;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Data.SqlClient;

    public class AuthService : IAuthService
    {
        private readonly IMemoryCache _cache;
        private readonly IConfiguration _configuration; // 🔥 FIX

        public AuthService(IMemoryCache cache, IConfiguration configuration)
        {
            _cache = cache;
            _configuration = configuration; // 🔥 FIX
        }

        public async Task<AuthModel> GetAuthForUserAsync(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return null;
       
            return await _cache.GetOrCreateAsync($"AUTH_{userId}", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
                return await LoadAuthFromDbAsync(userId);
            });
        }

        public void ClearCache(string userId)
        {
            if (!string.IsNullOrEmpty(userId))
            {
                _cache.Remove($"AUTH_{userId}");
            }
        }

        private async Task<AuthModel> LoadAuthFromDbAsync(string userId)
        {
            return await GetAuthAsync(userId);
        }

        private async Task<AuthModel> GetAuthAsync(string userId)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection"); // ✅ NOW WORKS

            using (var con = new SqlConnection(connStr))
            {
                await con.OpenAsync();
                return new AuthModel
                {
                    MenuAuth = await GetUserAuthAsync(userId, con),
                    BtnAuth = await GetBtnAuthAsync(userId, con)
                };
            }
        }

        private async Task<List<Dictionary<string, string>>> GetUserAuthAsync(string userId, SqlConnection con)
        {
            var result = new List<Dictionary<string, string>>();

            string query = @"SELECT T2.MenuName, T2.MenuID, T2.ParentID, T2.Controller, 
                                    T2.Action, T2.Icon, T2.MenuOrderID,
                                    T1.Username, T1.Role, COALESCE(T0.Auth, 'N') AS Auth
                             FROM Menu T2
                             LEFT JOIN MenuAuth T0 ON T0.MenuId = T2.MenuId AND T0.UserID = @UserID
                             LEFT JOIN Users T1 ON T0.UserID = T1.UserID
                             WHERE T2.IsActive='Y'";

            using (var cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                using (var rdr = await cmd.ExecuteReaderAsync())
                {
                    while (await rdr.ReadAsync())
                    {
                        var dict = new Dictionary<string, string>();
                        for (int i = 0; i < rdr.FieldCount; i++)
                            dict[rdr.GetName(i)] = rdr[i]?.ToString();
                        result.Add(dict);
                    }
                }
            }
            return result;
        }

        private async Task<List<Dictionary<string, string>>> GetBtnAuthAsync(string userId, SqlConnection con)
        {
            var result = new List<Dictionary<string, string>>();

            string query = @"SELECT * FROM BtnAuth WHERE UserID = @UserID";

            using (var cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                using (var rdr = await cmd.ExecuteReaderAsync())
                {
                    while (await rdr.ReadAsync())
                    {
                        var dict = new Dictionary<string, string>();
                        for (int i = 0; i < rdr.FieldCount; i++)
                            dict[rdr.GetName(i)] = rdr[i]?.ToString();
                        result.Add(dict);
                    }
                }
            }
            return result;
        }
    }
}

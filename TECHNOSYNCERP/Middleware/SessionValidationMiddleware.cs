using Microsoft.AspNetCore.Authentication;
using Microsoft.Data.SqlClient;
using System.Security.Claims;

namespace TECHNOSYNCERP.Middleware
{
    public class CookieValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;

        public CookieValidationMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Only check if user is authenticated
                if (context.User?.Identity?.IsAuthenticated == true)
                {
                    var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    var cookieSessionId = context.User.FindFirst("SessionId")?.Value;

                    using var con = new SqlConnection(_configuration.GetConnectionString("ErpConnection"));
                    string query = @"SELECT SessionId FROM Users WHERE UserID = @UserId AND LoginStatus='A'";

                    using var cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    await con.OpenAsync();
                    var dbSessionIdObj = await cmd.ExecuteScalarAsync();
                    var dbSessionId = dbSessionIdObj?.ToString();

                    // 🔥 STRICT CHECK
                    if (string.IsNullOrEmpty(dbSessionId) || dbSessionId != cookieSessionId)
                    {
                        await context.SignOutAsync("AppAuth");
                        var basePath = context.Request.PathBase.Value;
                        context.Response.Redirect($"{basePath}/Home/Logout");
                        return;
                    }
                }

                await _next(context);
            }
            catch (Exception ex)
            {
                throw;
               // await context.SignOutAsync("AppAuth");
               // context.Response.Redirect("/Home/Index?sessionExpired=true");
            }
        }
    }
}

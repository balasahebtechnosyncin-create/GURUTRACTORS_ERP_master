using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Security.Claims;
using System.Text.Json;
using TECHNOSYNCERP.Models;

namespace TECHNOSYNCERP.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IConfiguration _configuration;

        public HomeController(ILogger<HomeController> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!string.IsNullOrEmpty(userId))
            {
                await UpdateLoginStatus(userId, "N", null);
            }
            // 🔥 Remove authentication cookie
            await HttpContext.SignOutAsync("AppAuth");
            // 🔥 Delete authentication cookie manually
            Response.Cookies.Delete("AppAuthCookie");
            // 🔥 Delete all other cookies
            foreach (var cookie in Request.Cookies.Keys)
            {
                Response.Cookies.Delete(cookie);
            }
            return View();
        }

        public async Task<IActionResult> Home()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return View();
            }

            return RedirectToAction("Index", "Home");
        }
        public async Task<IActionResult> Logout()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!string.IsNullOrEmpty(userId))
            {
                await UpdateLoginStatus(userId, "N", null);
            }

            await HttpContext.SignOutAsync("AppAuth");

            return RedirectToAction("Index", "Home");
        }
        [HttpPost]
        public async Task<IActionResult> IndexAsync(LoginModel model, [FromServices] IAuthService authService)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var user = await ValidateUserAsync(model.User, model.Password);

                if (user != null)
                {
                    if (user.Role == "T" && await IsUserTrialValid(user.UserID))
                    {
                        ViewBag.Error = "Your trial period has expired.";
                        return View(model);
                    }

                    if (await IsUserAlreadyLoggedIn(user.UserID))
                    {
                        ViewBag.Error = "User is already logged in from another device.";
                        return View(model);
                    }

                    var sessionId = Guid.NewGuid().ToString();
                    await UpdateLoginStatus(user.UserID, "A", sessionId);

                    if (!string.IsNullOrEmpty(user.UserID))
                    {
                        authService.ClearCache(user.UserID);
                    }

                    if (user.Role == "A" || user.Role == "T" || user.Role == "U")
                    {
                        await SetCookieAsync(user, sessionId);
                        return RedirectToAction("CreateComp", "Home");
                    }
                    else
                    {
                        var connStr = _configuration.GetConnectionString("ErpConnection");
                        await using (SqlConnection con = new SqlConnection(connStr))
                        {
                            await con.OpenAsync();
                            string query = @"
                                    SELECT 
                                        ISNULL(LoginBranchId, 0) AS LoginBranchId,
                                        ISNULL(LoginCounterId, 0) AS LoginCounterId,
                                        ISNULL(CheckStatus, 'O') AS CheckStatus,
                                        ISNULL(CheckInId, 0) AS CheckInId
                                    FROM USERS_CHECKIN_SESSIONS
                                    WHERE  UserId = @UserId";
                            await using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.Parameters.AddWithValue("@UserId", user.UserID ?? (object)DBNull.Value);
                                await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        user.BranchId = reader["LoginBranchId"].ToString();
                                        user.CounterId = reader["LoginCounterId"].ToString();
                                        user.CheckStatus = reader["CheckStatus"].ToString();
                                        user.CheckInId = reader["CheckInId"].ToString();
                                    }
                                    else
                                    {
                                        user.CheckStatus = "O";
                                        user.CheckInId = "0";
                                    }
                                }
                            }
                        }
                        await SetCookieAsync(user, sessionId);
                        if (user.CheckStatus == "O")
                        {
                            return RedirectToAction("Denomination", "Denomination");
                        }
                        else
                        {
                            return RedirectToAction("Home", "Home");
                        }
                    }
                }
                else
                {
                    ViewBag.Error = "Wrong Username or Password.";
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(model);
            }
        }
        private async Task<UserModel> ValidateUserAsync(string username, string password)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");

            await using (var con = new SqlConnection(connStr))
            {
                string query = @"SELECT (Select TOP 1 ComName FROM CompanyMaster) as CompName,(Select ZipCode From Master_Branch T11 Where T11.BranchId = LoginBranchId) as BranchPin,(Select TOP 1 UpiId FROM CompanyMaster) as UpiId, (Select TOP 1 Logo FROM CompanyMaster) as CompanyLogo,* 
                                 FROM Users 
                                 WHERE UserName = @UserName 
                                   AND Password = @Password 
                                   AND IsActive = '1' 
                                   AND LicenseStatus = 'A'";

                await using (var cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserName", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    await con.OpenAsync();
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new UserModel
                            {
                                UserID = reader["UserID"].ToString(),
                                UserName = reader["UserName"].ToString(),
                                Role = reader["Role"].ToString(),
                                Mobile = reader["Mobile"].ToString(),
                                Email = reader["Email"].ToString(),
                                CompName = reader["CompName"].ToString(),
                                ProfileImage = reader["ProfileImage"] != DBNull.Value ? Convert.ToBase64String((byte[])reader["ProfileImage"]) : "",
                                CompanyLogo = reader["CompanyLogo"] != DBNull.Value ? Convert.ToBase64String((byte[])reader["CompanyLogo"]) : "",
                                UpiId = reader["UpiId"].ToString(),
                                BranchId = reader["LoginBranchId"].ToString(),
                                CounterId = reader["LoginCounterId"].ToString(),
                                CheckStatus = reader["CheckStatus"].ToString(),
                                CheckInId = reader["CheckInId"].ToString(),
                                Plan = reader["PlanType"].ToString(),
                                BranchPin = reader["BranchPin"].ToString(),
                                CreatedBy = reader["CreatedBy"].ToString(),
                                ParentUserID = reader["ParentUserID"].ToString(),
                            };
                        }
                    }
                }
            }
            return null;
        }
        private async Task SetCookieAsync(UserModel user, string sessionId)
        {
            // 🔹 Load auth/permission data
            var authData = await GetAuth(user.UserID);
            var authJson = JsonSerializer.Serialize(authData);

            // 🔹 Create claims (stored inside encrypted cookie)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserID),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Role),

                new Claim("Mobile", user.Mobile ?? ""),
                new Claim("Email", user.Email ?? ""),
                new Claim("CompName", user.CompName ?? ""),
                new Claim("UpiId", user.UpiId ?? ""),
                new Claim("SessionId", sessionId),
                new Claim("BranchId", user.BranchId ?? "0"),
                new Claim("CounterId", user.CounterId ?? "0"),
                new Claim("CheckStatus", user.CheckStatus ?? "O"),
                new Claim("CheckInId", user.CheckInId ?? "0"),
            };

            var identity = new ClaimsIdentity(claims, "AppAuth");
            var principal = new ClaimsPrincipal(identity);

            // 🔥 Sign-in with FIXED 1-DAY expiry
            await HttpContext.SignInAsync(
                "AppAuth",
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTime.UtcNow.AddDays(1) // 1 day from login
                });
        }
        private async Task<bool> IsUserAlreadyLoggedIn(string userId)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            using (var con = new SqlConnection(connStr))
            {
                string query = @"SELECT LoginStatus, LastLogin 
                                 FROM Users 
                                 WHERE UserID = @UserId";
                using (var cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    await con.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            var status = reader["LoginStatus"].ToString();
                            string time = reader["LastLogin"].ToString();
                            if (!string.IsNullOrEmpty(time))
                            {
                                var lastLogin = Convert.ToDateTime(reader["LastLogin"]);

                                if (status == "A" && (DateTime.Now - lastLogin).TotalMinutes < 1)
                                {
                                    return true;
                                }
                                else
                                {
                                    return false;
                                }
                            }
                            else
                            {
                                return false;
                            }

                        }
                    }
                }
            }
            return false;
        }
        private async Task<bool> IsUserTrialValid(string userId)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");

            using (var con = new SqlConnection(connStr))
            {
                string query = @"
       SELECT 
           LoginStatus,
           LastLogin,
           LicenseValidTo
       FROM Users
       WHERE UserID = @UserId";

                using (var cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    await con.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (!await reader.ReadAsync())
                            return false;

                        string loginStatus = reader["LoginStatus"]?.ToString();
                        DateTime? lastLogin = reader["LastLogin"] == DBNull.Value
                                                ? null
                                                : Convert.ToDateTime(reader["LastLogin"]);
                        DateTime? licenseValidTo = reader["LicenseValidTo"] == DBNull.Value
                                                ? null
                                                : Convert.ToDateTime(reader["LicenseValidTo"]);

                        // 🔹 Trial user validation
                        if (!licenseValidTo.HasValue || licenseValidTo.Value < DateTime.Now.Date)
                        {
                            // Trial expired
                            return true;
                        }
                        // 🔹 Active session check (same as your logic)
                        if (loginStatus == "A" && lastLogin.HasValue)
                        {
                            if ((DateTime.Now - lastLogin.Value).TotalMinutes < 1)
                                return false;
                        }
                    }
                }
            }
            return false;
        }
        private async Task UpdateLoginStatus(string userId, string status, string? sessionId)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            using (var con = new SqlConnection(connStr))
            {
                string query = @"UPDATE Users 
                                 SET LastLogin = GETDATE(),
                                     LoginStatus = @Status,
                                     SessionId = @SessionId
                                 WHERE UserID = @UserId";
                using (var cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@SessionId", (object?)sessionId ?? DBNull.Value);

                    await con.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }
        private async Task<AuthModel> GetAuth(string userId)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            using (var con = new SqlConnection(connStr))
            {
                await con.OpenAsync();
                return new AuthModel
                {
                    MenuAuth = await GetUserAuth(userId, con),
                    BtnAuth = await GetBtnAuth(userId, con)
                };
            }
        }
        private async Task<List<Dictionary<string, string>>> GetUserAuth(string userId, SqlConnection con)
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
        private async Task<List<Dictionary<string, string>>> GetBtnAuth(string userId, SqlConnection con)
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
        [HttpGet]
        [Microsoft.AspNetCore.Authorization.AllowAnonymous]
        public async Task<IActionResult> GetProfileImage()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userId))
            {
                var connStr = _configuration.GetConnectionString("ErpConnection");
                await using var con = new Microsoft.Data.SqlClient.SqlConnection(connStr);
                await con.OpenAsync();
                await using var cmd = new Microsoft.Data.SqlClient.SqlCommand("SELECT ProfileImage FROM Users WHERE UserID = @userId", con);
                cmd.Parameters.AddWithValue("@userId", userId);

                var img = await cmd.ExecuteScalarAsync();
                if (img != null && img != DBNull.Value && img is byte[] imgBytes && imgBytes.Length > 0)
                {
                    return File(imgBytes, "image/jpeg");
                }
            }
            return Redirect("~/bootstrap-icons/person.svg");
        }
    }
}


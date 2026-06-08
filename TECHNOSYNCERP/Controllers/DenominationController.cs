using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.Design;
using Microsoft.Data.SqlClient;
using System.Security.Claims;
using TECHNOSYNCERP.Models;

namespace TECHNOSYNCERP.Controllers
{
    public class DenominationController : Controller
    {
        private readonly IConfiguration _configuration;

        public DenominationController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task<IActionResult> Denomination() {
            return View();
         }

        [HttpGet]
        public async Task<IActionResult> GetCheckStatus()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                    return Json(new { success = false, message = "Session expired. Please login again." });

                int userIdInt = Convert.ToInt32(userId);

                string connectionString = _configuration.GetConnectionString("ErpConnection");

                await using SqlConnection con = new SqlConnection(connectionString);
                await con.OpenAsync();

                // Get CheckStatus from Users table
                string status;
                using (SqlCommand cmdStatus = new SqlCommand("SELECT CheckStatus FROM [USERS_CHECKIN_SESSIONS] WHERE UserID = @UserID  ", con))
                {
                    cmdStatus.Parameters.AddWithValue("@UserID", userIdInt);
                    var result = await cmdStatus.ExecuteScalarAsync();
                    status = result?.ToString() ?? "O"; // Default "O"
                }

                int? branchId = null;
                int? counterId = null;

                // 🔹 Always fetch the last selected branch & counter
                using (SqlCommand cmdLast = new SqlCommand(@"
            SELECT TOP 1 BranchId, CounterId
            FROM Denomination_Head
            WHERE UserID = @UserID 
            ORDER BY DenoHId DESC", con))
                {
                    cmdLast.Parameters.AddWithValue("@UserID", userIdInt);
                    using (SqlDataReader reader = await cmdLast.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            branchId = reader["BranchId"] != DBNull.Value ? Convert.ToInt32(reader["BranchId"]) : null;
                            counterId = reader["CounterId"] != DBNull.Value ? Convert.ToInt32(reader["CounterId"]) : null;
                        }
                    }
                }

                // Fallback to session
                if (branchId == null && !string.IsNullOrEmpty(User.FindFirstValue("BranchId")))
                    branchId = Convert.ToInt32(User.FindFirstValue("BranchId"));

                if (counterId == null && !string.IsNullOrEmpty(User.FindFirstValue("CounterId")))
                    counterId = Convert.ToInt32(User.FindFirstValue("CounterId"));

                return Json(new
                {
                    success = true,
                    checkStatus = status,   // note lowercase to match your JS
                    branchId = branchId,
                    counterId = counterId
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        [HttpGet]
        public async Task<IActionResult> CheckoutReport(int id)
        {
            string connectionString = _configuration.GetConnectionString("ErpConnection");

            using SqlConnection con = new SqlConnection(connectionString);
            await con.OpenAsync();

            DenominationHead model = new DenominationHead();

            SqlCommand cmd = new SqlCommand(@"
        SELECT *
        FROM Denomination_Head
        WHERE DenoHId = @Id", con);

            cmd.Parameters.AddWithValue("@Id", id);

            using SqlDataReader reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                model.DenoHId = id;
                model.UserName = reader["UserName"]?.ToString();
                model.BranchName = reader["BranchName"]?.ToString();
                model.CounterName = reader["CounterName"]?.ToString();
                model.TOTALAMT = reader["TOTALAMT"] != DBNull.Value ? Convert.ToDecimal(reader["TOTALAMT"]) : 0;
                model.LoginType = reader["LoginType"]?.ToString();
            }

            return View(model);
        }
        #region Save Denomination 

        [HttpPost]
        public async Task<IActionResult> SaveDenomination([FromBody] DenominationHead model)
        {
            if (model == null)
                return Json(new { success = false, message = "No data received" });

            string connectionString = _configuration.GetConnectionString("ErpConnection");

            using SqlConnection con = new SqlConnection(connectionString);
            await con.OpenAsync();

            using SqlTransaction tran = con.BeginTransaction();

            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var userName = User.FindFirstValue(ClaimTypes.Name);

                if (string.IsNullOrEmpty(userId))
                    return Json(new { success = false, message = "Session expired. Please login again." });

                // Optional: store session values

                new Claim("BranchId", model.BranchId?.ToString() ?? "0");
                new Claim("CounterId", model.CounterId?.ToString() ?? "0");// 👈 Adde

                // ✅ Get CheckInId from session
                string? checkInIdSession = "0";
                // Balance handling based on LoginType
                if (model.LoginType == "IN")
                {
                    model.ClosingBalance = 0;
                }
                else if (model.LoginType == "OUT")
                {
                    checkInIdSession = User.FindFirstValue("CheckInId");
                    model.OpeningBalance = 0;
                }

                // =========================
                // 1️⃣ INSERT HEAD
                // =========================
                SqlCommand cmdHead = new SqlCommand(@"
                INSERT INTO Denomination_Head
                (UserID, UserName, CounterId, CounterName, BranchId, BranchName, LoginType,
                 OpeningBalance, ClosingBalance, TOTALAMT, OpeningRemark, ClosingRemark, CheckInId,
                 CreatedByUId, CreatedByUName, CreatedDate, UpdatedByUId, UpdatedByUName,UpdatedDate)
                VALUES
                (@UserID, @UserName, @CounterId, @CounterName, @BranchId, @BranchName, @LoginType,
                 @OpeningBalance, @ClosingBalance, @TOTALAMT, @OpeningRemark, @ClosingRemark,@CheckInId,
                 @CreatedByUId, @CreatedByUName, GETDATE(), @UpdatedByUId, @UpdatedByUName, GETDATE());
                SELECT SCOPE_IDENTITY();", con, tran);

                cmdHead.Parameters.AddWithValue("@UserID", Convert.ToInt32(userId));
                cmdHead.Parameters.AddWithValue("@UserName", userName);
                cmdHead.Parameters.AddWithValue("@CounterId", model.CounterId ?? (object)DBNull.Value);
                cmdHead.Parameters.AddWithValue("@CounterName", model.CounterName ?? "");
                cmdHead.Parameters.AddWithValue("@BranchId", model.BranchId ?? (object)DBNull.Value);
                cmdHead.Parameters.AddWithValue("@BranchName", model.BranchName ?? "");
                cmdHead.Parameters.AddWithValue("@LoginType", model.LoginType == "IN" ? "I" : "O");
                cmdHead.Parameters.AddWithValue("@OpeningBalance", model.OpeningBalance ?? (object)DBNull.Value);
                cmdHead.Parameters.AddWithValue("@ClosingBalance", model.ClosingBalance ?? (object)DBNull.Value);
                cmdHead.Parameters.AddWithValue("@TOTALAMT", model.TOTALAMT ?? (object)DBNull.Value);
                cmdHead.Parameters.AddWithValue("@OpeningRemark", model.OpeningRemark ?? "");
                cmdHead.Parameters.AddWithValue("@ClosingRemark", model.ClosingRemark ?? "");
                cmdHead.Parameters.AddWithValue("@CreatedByUId", userId);
                cmdHead.Parameters.AddWithValue("@CreatedByUName", userName);
                cmdHead.Parameters.AddWithValue("@UpdatedByUId", userId);
                cmdHead.Parameters.AddWithValue("@UpdatedByUName", userName);
                cmdHead.Parameters.AddWithValue("@CheckInId", checkInIdSession ?? (object)DBNull.Value);

                int headId = Convert.ToInt32(await cmdHead.ExecuteScalarAsync());
             

                if (model.Rows != null && model.Rows.Any())
                {
                    foreach (var row in model.Rows)
                    {
                        SqlCommand cmdRow = new SqlCommand(@"
                    INSERT INTO Denomination_Row
                    (DenoHId, DenoId, Currency, Denomination, DenoCount, TOTAL,
                     CreatedByUId, CreatedByUName, CreatedDate, UpdatedByUId, UpdatedByUName, UpdatedDate)
                    VALUES
                    (@DenoHId, @DenoId, @Currency, @Denomination, @DenoCount, @TOTAL,
                     @CreatedByUId, @CreatedByUName, GETDATE(), @UpdatedByUId, @UpdatedByUName,GETDATE());",
                     con, tran);

                        cmdRow.Parameters.AddWithValue("@DenoHId",  headId);
                        cmdRow.Parameters.AddWithValue("@DenoId", row.DenoId ?? (object)DBNull.Value);
                        cmdRow.Parameters.AddWithValue("@Currency", row.Currency ?? "");
                        cmdRow.Parameters.AddWithValue("@Denomination", row.Denomination ?? (object)DBNull.Value);
                        cmdRow.Parameters.AddWithValue("@DenoCount", row.DenoCount ?? (object)DBNull.Value);
                        cmdRow.Parameters.AddWithValue("@TOTAL", row.TOTAL ?? (object)DBNull.Value);
                        cmdRow.Parameters.AddWithValue("@CreatedByUId", userId);
                        cmdRow.Parameters.AddWithValue("@CreatedByUName", userName);
                        cmdRow.Parameters.AddWithValue("@UpdatedByUId", userId);
                        cmdRow.Parameters.AddWithValue("@UpdatedByUName", userName);

                        await cmdRow.ExecuteNonQueryAsync();
                    }
                }
                if (model.LoginType == "IN")
                {
                    new Claim("CheckInId", model.CheckInId.ToString());
                }
                else
                {
                    SqlCommand cmdu = new SqlCommand(@"
                    UPDATE Denomination_Head 
                    SET CheckInId = @headId
                    WHERE DenoHId = @Id", con, tran);

                    cmdu.Parameters.AddWithValue("@headId", User.FindFirstValue("CheckInId"));
                    cmdu.Parameters.AddWithValue("@Id", headId);
                    await cmdu.ExecuteNonQueryAsync();
                }
                string checkStatus = model.LoginType == "IN" ? "I" : "O";
                int isexist = 0;

                // FIXED:
                // 1. "Whare" -> "Where"
                // 2. Use parameterized query
                // 3. Close reader before next command

                string Q = @"SELECT COUNT(1)
             FROM [USERS_CHECKIN_SESSIONS]
             WHERE  UserId = @UserId";

                await using (SqlCommand cmd = new SqlCommand(Q, con, tran))
                {
                    cmd.Parameters.AddWithValue("@UserId", Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier).Value));

                    isexist = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                }

                if (isexist > 0)
                {
                    string dbBranchId = checkStatus == "I" ? (model.BranchId?.ToString() ?? "0") : "0";
                    string dbCounterId = checkStatus == "I" ? (model.CounterId?.ToString() ?? "0") : "0";

                    SqlCommand cmdUpdateUser = new SqlCommand(@"
                        UPDATE [USERS_CHECKIN_SESSIONS]
                        SET CheckStatus = @CheckStatus,
                            CheckInId = @headId,
                            LoginBranchId = @LoginBranchId,
                            LoginCounterId = @LoginCounterId,
                            UpdatedDate = GETDATE()
                        WHERE UserId = @UserID ", con, tran);

                    cmdUpdateUser.Parameters.AddWithValue("@CheckStatus", checkStatus);
                    cmdUpdateUser.Parameters.AddWithValue("@UserID", Convert.ToInt32(userId));
                    cmdUpdateUser.Parameters.AddWithValue("@headId", User.FindFirstValue("CheckInId") ?? (object)DBNull.Value);
                    cmdUpdateUser.Parameters.AddWithValue("@LoginBranchId", dbBranchId);
                    cmdUpdateUser.Parameters.AddWithValue("@LoginCounterId", dbCounterId);

                    await cmdUpdateUser.ExecuteNonQueryAsync();
                }
                else
                {
                    string dbBranchId = checkStatus == "I" ? (model.BranchId?.ToString() ?? "0") : "0";
                    string dbCounterId = checkStatus == "I" ? (model.CounterId?.ToString() ?? "0") : "0";

                    SqlCommand cmdInsertUser = new SqlCommand(@"
                        INSERT INTO [USERS_CHECKIN_SESSIONS]
                        (
                            UserId,
                            CheckStatus,
                            CheckInId,
                            LoginBranchId,
                            LoginCounterId,
                            CreatedDate
                        )
                        VALUES
                        (
                            @UserID,
                            @CheckStatus,
                            @headId,
                            @LoginBranchId,
                            @LoginCounterId,
                            GETDATE()
                        )", con, tran);

                    cmdInsertUser.Parameters.AddWithValue("@UserID", Convert.ToInt32(userId)); 
                    cmdInsertUser.Parameters.AddWithValue("@CheckStatus", checkStatus);
                    cmdInsertUser.Parameters.AddWithValue("@headId", User.FindFirstValue("CheckInId") ?? (object)DBNull.Value);
                    cmdInsertUser.Parameters.AddWithValue("@LoginBranchId", dbBranchId);
                    cmdInsertUser.Parameters.AddWithValue("@LoginCounterId", dbCounterId);

                    await cmdInsertUser.ExecuteNonQueryAsync();
                }

                await tran.CommitAsync();
                // ✅ UPDATE CLAIMS

                var claims = User.Claims.ToList();

                // Remove old claims
                claims.RemoveAll(x => x.Type == "BranchId");
                claims.RemoveAll(x => x.Type == "CounterId");
                claims.RemoveAll(x => x.Type == "CheckStatus");
                claims.RemoveAll(x => x.Type == "CheckInId");

                string claimBranchId = checkStatus == "I" ? (model.BranchId?.ToString() ?? "0") : "0";
                string claimCounterId = checkStatus == "I" ? (model.CounterId?.ToString() ?? "0") : "0";

                // Add new claims
                claims.Add(new Claim("BranchId", claimBranchId));
                claims.Add(new Claim("CounterId", claimCounterId));
                claims.Add(new Claim("CheckStatus", checkStatus));
                claims.Add(new Claim("CheckInId", headId.ToString()));

                // Create new identity
                var identity = new ClaimsIdentity(claims, "AppAuth");
                var principal = new ClaimsPrincipal(identity);
                // Re-login user with updated claims
                await HttpContext.SignInAsync(
                    "AppAuth",
                    principal,
                    new AuthenticationProperties
                    {
                        IsPersistent = true,
                        ExpiresUtc = DateTime.UtcNow.AddDays(1)
                    });
                string url = "";
                if (checkStatus == "I")
                {
                    url = "/Home/Home";
                }
                else
                {
                    //url = "/Home/Logout";
                    url = "/Denomination/CheckoutReport?id=" + headId;
                }
                return Ok(new
                {
                    success = true,
                    message = checkStatus == "IN" ? "Save successfully" : "Save successfully",
                    url = url
                });
            }
            catch (Exception ex)
            {
                tran.Rollback();
                return Json(new { success = false, message = ex.Message });
            }
        }

        #endregion

       
       
    }
}

using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Globalization;
using System.Numerics;
using TECHNOSYNCERP.Models;

namespace TECHNOSYNCERP.Controllers
{
    public class MessagingController : Controller
    {
        private readonly IConfiguration _configuration;
        public MessagingController(ILogger<MessagingController> logger, IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task<IActionResult> Wallet()
        {
            return View();
        }
        public async Task<IActionResult> Transactions()
        {
            return View(new List<TransactionViewModel>());
        }
        public async Task<IActionResult> PlansAndPricing()
        {
            return View();
        }
        public async Task<IActionResult> AuditAndLogs()
        {
            return View();
        }
        public async Task<IActionResult> GET_COMID()
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var resultList = new List<Dictionary<string, string>>();
            string query = @"Select TOP 1 UniqueId FROM CompanyMaster ";

            try
            {
                await using (var con = new SqlConnection(connStr))
                {
                    await con.OpenAsync();
                    await using (var cmd = new SqlCommand(query, con))
                    {
                        await using (var rdr = await cmd.ExecuteReaderAsync())
                        {
                            while (await rdr.ReadAsync())
                            {
                                var dict = new Dictionary<string, string>();
                                for (int i = 0; i < rdr.FieldCount; i++)
                                {
                                    dict[rdr.GetName(i)] = await rdr.IsDBNullAsync(i) ? "" : rdr[i].ToString();
                                }
                                resultList.Add(dict);
                            }
                        }
                    }
                }
                return Json(resultList);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        public async Task<IActionResult> GET_WALLATEDET()
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var resultList = new List<Dictionary<string, string>>();
            string query = @"Select 
                             Sum(TotalCredits) as TotalCredits,
                             Sum(AvailableCredits) as AvailableCredits,
                             Sum(NotifyLimit) as NotifyLimit
                             FROM [Wallets]";

            try
            {
                await using (var con = new SqlConnection(connStr))
                {
                    await con.OpenAsync();
                    await using (var cmd = new SqlCommand(query, con))
                    {
                        await using (var rdr = await cmd.ExecuteReaderAsync())
                        {
                            while (await rdr.ReadAsync())
                            {
                                var dict = new Dictionary<string, string>();
                                for (int i = 0; i < rdr.FieldCount; i++)
                                {
                                    dict[rdr.GetName(i)] = await rdr.IsDBNullAsync(i) ? "" : rdr[i].ToString();
                                }
                                resultList.Add(dict);
                            }
                        }
                    }
                }
                return Json(resultList);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        public async Task<IActionResult> SYNC_CREDIT(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");

            try
            {
                var apiUrl = _configuration.GetValue<string>("AppSettings:SendMessageApiUrl");
                using var client = new HttpClient();
                string url = $"{apiUrl}api/SyncCredit/SyncCredit?id={Uri.EscapeDataString(id)}";
                var response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                    return StatusCode((int)response.StatusCode, "Error calling SyncCredit API");
                // ? FIX 2: Deserialize JSON properly
                var json = await response.Content.ReadAsStringAsync();
                var creditWallets = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(json);
                if (creditWallets == null || creditWallets.Count == 0)
                    return Json("No data received");
                var wallets = new List<Dictionary<string, string>>();
                await using var con = new SqlConnection(connStr);
                await con.OpenAsync();
                // Load existing wallets
                string q2 = @"SELECT * FROM Wallets";
                await using (var cmd = new SqlCommand(q2, con))
                await using (var rdr = await cmd.ExecuteReaderAsync())
                {
                    while (await rdr.ReadAsync())
                    {
                        var d = new Dictionary<string, string>();
                        for (int i = 0; i < rdr.FieldCount; i++)
                            d[rdr.GetName(i)] = rdr.IsDBNull(i) ? "" : rdr[i].ToString();

                        wallets.Add(d);
                    }
                }

                foreach (var credit in creditWallets)
                {
                    int planId = Convert.ToInt32(credit.GetValueOrDefault("PlanId", "0"));
                    int newCredits = Convert.ToInt32(credit.GetValueOrDefault("TotalCredits", "0"));

                    string planName = credit.GetValueOrDefault("PlanName", "");
                    string notifyLimit = credit.GetValueOrDefault("NotifyLimit", "");

                    var wallet = wallets.FirstOrDefault(w =>
                        Convert.ToInt32(w.GetValueOrDefault("PlanID", "0")) == planId);

                    if (wallet != null)
                    {
                        int available = Convert.ToInt32(wallet.GetValueOrDefault("AvailableCredits", "0"));
                        int actualCredits = available + newCredits;

                        string updateQuery = @"
                            UPDATE Wallets SET
                                TotalCredits = @TotalCredits,
                                AvailableCredits = @AvailableCredits,
                                PlanName = @PlanName,
                                NotifyLimit = @NotifyLimit,
                                SubscriptionStatus = 'ACTIVE',
                                IsActive = 'Y'
                            WHERE PlanID = @PlanID";
                        await using var cmd = new SqlCommand(updateQuery, con);
                        cmd.Parameters.AddWithValue("@TotalCredits", actualCredits);
                        cmd.Parameters.AddWithValue("@AvailableCredits", actualCredits);
                        cmd.Parameters.AddWithValue("@PlanName", planName);
                        cmd.Parameters.AddWithValue("@NotifyLimit", notifyLimit);
                        cmd.Parameters.AddWithValue("@PlanID", planId);
                        await cmd.ExecuteNonQueryAsync();
                        string url2 =$"{apiUrl}api/SyncCredit/UpdateStaus?PlanId={planId}&RefNo={Uri.EscapeDataString(id)}";
                        var response1 = await client.GetAsync(url2);
                        if (!response1.IsSuccessStatusCode)
                            return StatusCode((int)response1.StatusCode, "Error calling UpdateStatus API");
                        var result = await response1.Content.ReadAsStringAsync();
                        if (!result.Contains("OK", StringComparison.OrdinalIgnoreCase))
                        {

                        }
                    }
                    else
                    {
                        string insertQuery = @"
                    INSERT INTO Wallets
                    (PlanID, PlanName, StartDate, SubscriptionStatus, TotalCredits,
                     AvailableCredits, NotifyLimit, IsActive, CreatedOn)
                    VALUES
                    (@PlanID, @PlanName, GETDATE(), 'ACTIVE',
                     @Credits, @Credits, @NotifyLimit, 'Y', GETDATE())";

                        await using var cmd = new SqlCommand(insertQuery, con);
                        cmd.Parameters.AddWithValue("@PlanID", planId);
                        cmd.Parameters.AddWithValue("@PlanName", planName);
                        cmd.Parameters.AddWithValue("@Credits", newCredits);
                        cmd.Parameters.AddWithValue("@NotifyLimit", notifyLimit);

                        await cmd.ExecuteNonQueryAsync();
                        string url2 = $"{apiUrl}api/SyncCredit/UpdateStaus?PlanId={planId}&RefNo={Uri.EscapeDataString(id)}";
                        var response1 = await client.GetAsync(url2);
                        if (!response1.IsSuccessStatusCode)
                            return StatusCode((int)response1.StatusCode, "Error calling UpdateStatus API");
                        var result = await response1.Content.ReadAsStringAsync();
                        if (!result.Contains("OK", StringComparison.OrdinalIgnoreCase))
                        {
                            // Handle if needed
                        }
                    }
                }

                return Json(creditWallets);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
     
        public class Messages
        {
            public int WalletID { get; set; }
            public int PlanID { get; set; }
            public int Credits { get; set; }
            public int Balance { get; set; }
            public string OBJType { get; set; }
            public string DocEntry { get; set; }
            public string UserID { get; set; }
        }

        [BindProperty]
        public DateTime FromDate { get; set; }
        [BindProperty]
        public DateTime ToDate { get; set; }
        public bool IsSearched { get; set; } = false;

        [HttpPost]
       
        public async Task<IActionResult> Transactions(DateTime FromDate, DateTime ToDate)
        {
            var transactions = new List<TransactionViewModel>();
            string connStr = _configuration.GetConnectionString("ErpConnection");

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand("Report_Message_transaction", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FromDate", FromDate);
                    cmd.Parameters.AddWithValue("@ToDate", ToDate);

                    conn.Open();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            transactions.Add(new TransactionViewModel
                            {
                                PlanName = reader["PlanName"].ToString(),
                                MenuName = reader["MenuName"].ToString(),
                                Debits = Convert.ToInt32(reader["Debits"]),
                                Balance = Convert.ToDecimal(reader["Balance"]),
                                Username = reader["Username"].ToString(),
                                CreateDate = Convert.ToDateTime(reader["CreateDate"])
                            });
                        }
                    }
                }
            }

            ViewBag.FromDate = FromDate;
            ViewBag.ToDate = ToDate;

            return View(transactions);
        }
       
    }
}




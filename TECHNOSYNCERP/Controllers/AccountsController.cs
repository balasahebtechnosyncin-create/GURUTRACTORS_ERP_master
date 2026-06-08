using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Claims;
using System.Text.Json;
using TECHNOSYNCERP.Models;
using TECHNOSYNCERP.Services;

namespace TECHNOSYNCERP.Controllers
{
    public class AccountsController : Controller
    {
        private readonly IConfiguration _configuration;
        public AccountsController(ILogger<AccountsController> logger, IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task<IActionResult> GETLAYCOFIG(string objtype)
        {

            try
            {
                string connectionString = _configuration.GetConnectionString("ErpConnection");
                string query = @" SELECT * FROM Layout_Configuration WHERE ObjType = @ObjType";

                var dataList = new List<Dictionary<string, object>>();

                await using (SqlConnection con = new SqlConnection(connectionString))
                {
                    await using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ObjType", objtype);
                        cmd.CommandTimeout = 300;

                        await con.OpenAsync();
                        await using (SqlDataReader rdr = await cmd.ExecuteReaderAsync())
                        {
                            while (await rdr.ReadAsync())
                            {
                                var row = new Dictionary<string, object>();
                                for (int i = 0; i < rdr.FieldCount; i++)
                                {
                                    string columnName = rdr.GetName(i);
                                    object? value = await rdr.IsDBNullAsync(i) ? "" : rdr.GetValue(i);

                                    // Convert DATE values to string format without time
                                    if (value is DateTime dateValue && dateValue.TimeOfDay == TimeSpan.Zero)
                                    {
                                        row[columnName] = dateValue.ToString("dd/MM/yyyy");
                                    }
                                    else
                                    {
                                        row[columnName] = value!;
                                    }
                                }
                                dataList.Add(row);
                            }
                        }
                    }
                }

                return Json(dataList);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        public async Task<IActionResult> GETBTNAUTH(string objType)
        {
            try
            {
                string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized("User not logged in");

                string query = @"
            SELECT  *
            FROM BtnAuth T0
            INNER JOIN Btn T1 ON T1.BtnID = T0.BtnID
            WHERE T0.ObjType = @ObjType AND T0.UserID = @UserID";

                var dataList = new List<Dictionary<string, object>>();

                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("ErpConnection")))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ObjType", objType);
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    await con.OpenAsync();
                    using (var rdr = await cmd.ExecuteReaderAsync())
                    {
                        while (await rdr.ReadAsync())
                        {
                            var row = new Dictionary<string, object>();
                            for (int i = 0; i < rdr.FieldCount; i++)
                            {
                                row[rdr.GetName(i)] = rdr.IsDBNull(i) ? "" : rdr.GetValue(i);
                            }
                            dataList.Add(row);
                        }
                    }
                }

                return Json(dataList);
            }
            catch
            {
                return StatusCode(500, "Internal Server Error");
            }
        }
        public async Task<IActionResult> Payment()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;

                var response = await GETBTNAUTH("PAY");

                if (response is JsonResult jsonResult && jsonResult.Value is List<Dictionary<string, object>> dataList)
                {
                    if (dataList.Count > 0)
                    {
                        ViewBag.BtnAuth = dataList;
                    }
                }

                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
        public async Task<IActionResult> Receipt()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("REC");
                if (responce is JsonResult jsonResult && jsonResult.Value is List<Dictionary<string, object>> dataList)
                {
                    if (dataList.Count > 0)
                    {
                        ViewBag.BtnAuth = dataList;
                    }
                }
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
        public async Task<IActionResult> InternalReconciliation()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("ARCO");
                if (responce is JsonResult jsonResult && jsonResult.Value is List<Dictionary<string, object>> dataList)
                {
                    if (dataList.Count > 0)
                    {
                        ViewBag.BtnAuth = dataList;
                    }
                }
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
        public async Task<IActionResult> StatementReconciliation()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("ASRCO");
                if (responce is JsonResult jsonResult && jsonResult.Value is List<Dictionary<string, object>> dataList)
                {
                    if (dataList.Count > 0)
                    {
                        ViewBag.BtnAuth = dataList;
                    }
                }
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
        public async Task<IActionResult> BankReconciliation()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("ABRCO");
                if (responce is JsonResult jsonResult && jsonResult.Value is List<Dictionary<string, object>> dataList)
                {
                    if (dataList.Count > 0)
                    {
                        ViewBag.BtnAuth = dataList;
                    }
                }
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
        public async Task<IActionResult> WalletPayment()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                ViewBag.DLCData = null;
                var response = await GETBTNAUTH("WPAY");

                if (response is JsonResult jsonResult && jsonResult.Value is List<Dictionary<string, object>> dataList)
                {
                    if (dataList.Count > 0)
                    {
                        ViewBag.BtnAuth = dataList;
                    }
                }
                //// Get DLC (Layout Configuration) data
                var dlcResponse = await GETLAYCOFIG("PAY");
                if (dlcResponse is JsonResult dlcJson && dlcJson.Value is List<Dictionary<string, object>> dlcList)
                {
                    if (dlcList.Count > 0)
                    {
                        ViewBag.DLCData = dlcList;
                    }
                }
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
        public async Task<IActionResult> WalletReceipt()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                ViewBag.DLCData = null;
                var responce = await GETBTNAUTH("WREC");
                if (responce is JsonResult jsonResult && jsonResult.Value is List<Dictionary<string, object>> dataList)
                {
                    if (dataList.Count > 0)
                    {
                        ViewBag.BtnAuth = dataList;
                    }
                }
                // Get DLC (Layout Configuration) data
                var dlcResponse = await GETLAYCOFIG("REC");
                if (dlcResponse is JsonResult dlcJson && dlcJson.Value is List<Dictionary<string, object>> dlcList)
                {
                    if (dlcList.Count > 0)
                    {
                        ViewBag.DLCData = dlcList;
                    }
                }
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
        public async Task<IActionResult> WalletJournalEntry()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                ViewBag.DLCData = null;
                var responce = await GETBTNAUTH("WREC");
                if (responce is JsonResult jsonResult && jsonResult.Value is List<Dictionary<string, object>> dataList)
                {
                    if (dataList.Count > 0)
                    {
                        ViewBag.BtnAuth = dataList;
                    }
                }
                // Get DLC (Layout Configuration) data
                var dlcResponse = await GETLAYCOFIG("REC");
                if (dlcResponse is JsonResult dlcJson && dlcJson.Value is List<Dictionary<string, object>> dlcList)
                {
                    if (dlcList.Count > 0)
                    {
                        ViewBag.DLCData = dlcList;
                    }
                }
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
        public async Task<IActionResult> ManualJe()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                ViewBag.DLCData = null;
                var responce = await GETBTNAUTH("WREC");
                if (responce is JsonResult jsonResult && jsonResult.Value is List<Dictionary<string, object>> dataList)
                {
                    if (dataList.Count > 0)
                    {
                        ViewBag.BtnAuth = dataList;
                    }
                }
                // Get DLC (Layout Configuration) data
                var dlcResponse = await GETLAYCOFIG("REC");
                if (dlcResponse is JsonResult dlcJson && dlcJson.Value is List<Dictionary<string, object>> dlcList)
                {
                    if (dlcList.Count > 0)
                    {
                        ViewBag.DLCData = dlcList;
                    }
                }
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
        public async Task<IActionResult> ChequeDeposit()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("ACD");
                if (responce is JsonResult jsonResult && jsonResult.Value is List<Dictionary<string, object>> dataList)
                {
                    if (dataList.Count > 0)
                    {
                        ViewBag.BtnAuth = dataList;
                    }
                }
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
        public async Task<IActionResult> LedgerOpeningBalance()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("LOB");
                if (responce is JsonResult jsonResult && jsonResult.Value is List<Dictionary<string, object>> dataList)
                {
                    if (dataList.Count > 0)
                    {
                        ViewBag.BtnAuth = dataList;
                    }
                }
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
        public async Task<IActionResult> JournalEntry()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("JE");
                if (responce is JsonResult jsonResult && jsonResult.Value is List<Dictionary<string, object>> dataList)
                {
                    if (dataList.Count > 0)
                    {
                        ViewBag.BtnAuth = dataList;
                    }
                }
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
        public async Task<IActionResult> Contra()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("ACON");
                if (responce is JsonResult jsonResult && jsonResult.Value is List<Dictionary<string, object>> dataList)
                {
                    if (dataList.Count > 0)
                    {
                        ViewBag.BtnAuth = dataList;
                    }
                }
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
        public async Task<IActionResult> GETPAYMENTDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("GET_NextDocNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@DocumentName", "Accounts_Payment_Head");

                    await con.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETCONTRADOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("GET_NextDocNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@DocumentName", "Accounts_Contra_Head");

                    await con.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETLOBDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("GET_NextDocNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@DocumentName", "Account_LedgerOpeningBalance_Head");

                    await con.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETCHEQUEDEPOSITDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("GET_NextDocNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@DocumentName", "Accounts_ChequeDeposit_Head");

                    await con.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETSTATEMENTRECONDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("GET_NextDocNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@DocumentName", "Accounts_StatementReconciliation_Head");

                    await con.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETLOBLEDGERS(string FYearId)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();
            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("GET_OBLegder", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue( "@FYearId" ,FYearId);
                    await con.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }
                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETBANKRECONDATA(string id,string type)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();
            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("GET_BankReconciliationData", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@LEDGERID", id);
                    cmd.Parameters.AddWithValue("@TYPE", type);
                    await con.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }
                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETSTATEMENTRECONDATA(string id,string type)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();
            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("GET_StatementReconciliationData", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@LEDGERID", id);
                    cmd.Parameters.AddWithValue("@TYPE", type);
                    await con.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }
                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETCONTRALEDGER()
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();
            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("Select ID,GroupName from LedgerGroup where Postable='A'  AND IsActive='A' AND (CashAcc ='Y' OR BankAcc ='Y' )", con))
                {
                    cmd.CommandType = CommandType.Text;
                    await con.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }
                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETDEFALLOBLEDG()
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();
            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("Select DefLedgerName,DefLedgerId FROM DefaultConfiguration where [Name]= 'LEDGEROPNINGBALANCE'", con))
                {
                    cmd.CommandType = CommandType.Text;
                    await con.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }
                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETCHEQUEDEPOSITEROW()
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();
            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("Exec GET_CheqeDeposit_List", con))
                {
                    cmd.CommandType = CommandType.Text;
                    await con.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }
                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETRECEIPTDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("GET_NextDocNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@DocumentName", "Accounts_Receipt_Head");

                    await con.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETRECONDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("GET_NextDocNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@DocumentName", "Accounts_Reconciliation_Head");

                    await con.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETBANKRECONDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("GET_NextDocNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@DocumentName", "Accounts_BankReconciliation_Head");

                    await con.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETLASTRECO(string id,string type)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("GET_RECOPREVIOUSBALANCE", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@LEDGERID", id);
                    cmd.Parameters.AddWithValue("@OBJTYPE", type);
                    await con.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETRECONDATA(string id,string type)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("Accounts_Reconciliation_Data", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@LedgerID", id);
                    cmd.Parameters.AddWithValue("@Type", type);
                    await con.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETJEDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("GET_NextDocNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@DocumentName", "Accounts_JournalEntry_Head");

                    await con.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETMJEDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("GET_NextDocNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@DocumentName", "Accounts_ManualJournalEntry_Head");

                    await con.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETLEDGERS(string type,string term, string active)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();
            try
            {
                string Query = $"Exec GET_GLACCOUNT '{active}','{type}','{term}'";
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(Query, con))
                {
                    cmd.CommandType = CommandType.Text;
                    await con.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                // Optionally log using ILogger
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETBANKLEDGERS(string type,string term, string active)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();
            try
            {
                string Query = $"Exec GET_BankLedgers '{active}','{type}','{term}'";
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(Query, con))
                {
                    cmd.CommandType = CommandType.Text;
                    await con.OpenAsync();
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                // Optionally log using ILogger
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETCASHLEDGER(string type)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                string query = @"SELECT * FROM LedgerGroup 
                WHERE CashAcc = 'Y' AND Postable = 'A' AND IsActive = 'A' AND (Auth IS NULL OR  Auth <> 'Y')";

                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(query, con))
                {
                    await con.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                // Log exception if using ILogger
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETBANKLEDGER(string type)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                string query = @"SELECT * 
                         FROM LedgerGroup 
                         WHERE BankAcc = 'Y' AND Postable = 'A' AND IsActive = 'A'";

                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(query, con))
                {
                    await con.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                // Log exception if using ILogger
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETBANKS(string type)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                string query = @"SELECT * FROM BankMaster WHERE IsActive = 'A'";

                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(query, con))
                {
                    await con.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                // Log exception if using ILogger
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETBANKSLEDGERS(string type)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                string query = @"Select ID,GroupName FROm LedgerGroup where BankAcc ='Y' AND Postable ='A'";

                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(query, con))
                {
                    await con.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                // Log exception if using ILogger
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETLEDGERPAYMENTDETAILS(string Id, string type, string flag)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("Accounts_Payment_LedgerDet", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@LedgerID", Id);
                    cmd.Parameters.AddWithValue("@ObjType", type);
                    cmd.Parameters.AddWithValue("@Flag", flag);

                    await con.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                // Log exception using ILogger if available
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETLEDGERPAYMENTDETAILSWALLET(string Id, string type, string flag)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("Accounts_Payment_LedgerDet_Wallet", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@LedgerID", Id);
                    cmd.Parameters.AddWithValue("@ObjType", type);
                    cmd.Parameters.AddWithValue("@Flag", flag);

                    await con.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                // Log exception using ILogger if available
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> FINDMODE(string doctype, string docid, string refno, string fromdate, string todate, string docEntry)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var header = new List<Dictionary<string, string>>();
            var row = new List<Dictionary<string, string>>();
            var freight = new List<Dictionary<string, string>>();

            var newobj = new
            {
                header = header,
                row = row,
                freight = freight
            };

            try
            {
                await using var con = new SqlConnection(connStr);
                await con.OpenAsync();

                // Header
                string queryHeader = @$"EXEC [FindDocHeader] '{doctype}','{docEntry}','{docid}','{refno}','{fromdate}','{todate}','',''";
                await using (var cmd = new SqlCommand(queryHeader, con))
                await using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var obj = new Dictionary<string, string>();
                        for (int i = 0; i < reader.FieldCount; i++)
                            obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                        header.Add(obj);
                    }
                }

                if (!string.IsNullOrEmpty(docEntry))
                {
                    // Row
                    string queryRow = @$"EXEC [FindDocRow] '{doctype}','{docEntry}'";
                    await using (var cmd = new SqlCommand(queryRow, con))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var obj = new Dictionary<string, string>();
                            for (int i = 0; i < reader.FieldCount; i++)
                                obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                            row.Add(obj);
                        }
                    }

                    // Freight
                    string queryFreight = @$"EXEC [FindDocFreight] '{doctype}','{docEntry}'";
                    await using (var cmd = new SqlCommand(queryFreight, con))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var obj = new Dictionary<string, string>();
                            for (int i = 0; i < reader.FieldCount; i++)
                                obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                            freight.Add(obj);
                        }
                    }
                }

                return Json(newobj);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETWPAYMENTDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("GET_NextDocNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@DocumentName", "Accounts_Wallet_Payment_Head");

                    await con.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETWRECEIPTDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("GET_NextDocNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@DocumentName", "Accounts_Wallet_Receipt_Head");

                    await con.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETWJEDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("GET_NextDocNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@DocumentName", "Accounts_Wallet_JournalEntry_Head");

                    await con.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETCASHLEDGERSPECIAL(string type)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                string query = @"SELECT * 
                         FROM LedgerGroup 
                         WHERE CashAcc = 'Y' AND Postable = 'A' AND IsActive = 'A' AND Auth = 'Y'";

                using (var con = new SqlConnection(connStr))
                using (var cmd = new SqlCommand(query, con))
                {
                    await con.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString() ?? "";
                                }
                                list.Add(obj);
                            }
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                // Log exception if using ILogger
                return StatusCode(500, new { error = ex.Message });
            }
        }
        [HttpPost]
        #region ACCOUNT PAYMENT
          public async Task<IActionResult> CREATEPAYMENT([FromBody] ACCOUNTSPAYMENT data, string flag, string doctype)
          {
            if (flag == "P")
            {
                return await PARK(data, doctype); // keep this sync if PARK is sync
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            SqlConnection con = null;
            try
            {
                con = new SqlConnection(connectionString);
                await con.OpenAsync();
                transaction = con.BeginTransaction();
                bool isNewAuditDoc = string.IsNullOrEmpty(data.header.DocEntry);
                TransactionNotification tnl = new TransactionNotification();
                // Process Header
                var header = data.header;
                header.AppliedAmount = 0;
                header.BalanceDue = header.PayOnAccAmt;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                header.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);


                await using (var cmd = new SqlCommand(@$"Select DefLedgerId FROm DefaultConfiguration where [Name]='CHEQUEACCOUNT'", con, transaction))
                await using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        header.ChequeLedgerId = reader["DefLedgerId"].ToString();
                    }
                }
                Genrate_Query generator = new Genrate_Query();
                string query;

                if (string.IsNullOrEmpty(header.DocEntry))
                {
                    // New record
                    header.CreatedDate = DateTime.Now;
                    header.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    header.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                    header.DocEntry = null;
                    using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Accounts_Payment_Head'", con, transaction))
                    {
                        await using var reader = await cmd.ExecuteReaderAsync();
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }
                    if (header.ChequeAmt == 0)
                    {
                        header.ChequeLedgerId = "";
                    }
                    else if (header.CashAmt == 0)
                    {
                        header.CashLedgerId = "";
                    }
                    else if (header.BankAmt == 0)
                    {
                        header.BankLedgerId = "";
                    }
                    query = generator.GenerateInsertQuery(header, " [Accounts_Payment_Head]", "DocEntry");
                }
                else
                {
                    query = generator.GenerateUpdateQuery(header, "[Accounts_Payment_Head]", "DocEntry", header.DocEntry, "");
                }

                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                    }
                }

                // Process Lines
                if (data.lines != null && data.lines.Length > 0 )
                {
                    using (SqlCommand cmd = new SqlCommand($"DELETE FROM [Accounts_Payment_Row] WHERE DocEntry = @DocEntry", con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@DocEntry", header.DocEntry);
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    foreach (var line in data.lines)
                    {
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;

                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;

                        string lineQuery = generator.GenerateInsertQuery(line, "[Accounts_Payment_Row]", "ID");

                        using (SqlCommand cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }

                        if (line.BaseObjType == "SR" || line.BaseObjType == "SCN")
                        {
                            string headTable = "Sale_SaleCreditNote_Head";
                            string rowTable = "Sale_SaleCreditNote_Row";

                            string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.TotalPayment) == 0)
                            {
                                updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;
                                UPDATE {rowTable} SET [Status] = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }
                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {headTable} 
                                            WHERE DocEntry = @DocEntry";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }
                            decimal newAppliedAmount = oldAppliedAmount + line.TotalPayment;
                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@NewBalanceDue", line.BalanceDue - line.TotalPayment);
                                cmd.Parameters.AddWithValue("@AppliedAmount", newAppliedAmount);
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                        else if (line.BaseObjType == "PI")
                        {
                            string headTable = "Purchase_PurchaseInvoiceHead";
                            string rowTable = "Purchase_PurchaseInvoiceRow";

                            string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.TotalPayment) == 0)
                            {
                                updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;
                                UPDATE {rowTable} SET [Status] = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }
                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {headTable} 
                                            WHERE DocEntry = @DocEntry";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }
                            decimal newAppliedAmount = oldAppliedAmount + line.TotalPayment;
                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@NewBalanceDue", line.BalanceDue - line.TotalPayment);
                                cmd.Parameters.AddWithValue("@AppliedAmount", newAppliedAmount);
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                        else if (line.BaseObjType == "PDN")
                        {
                            string headTable = "Purchase_PurchaseDebitNote_Head";
                            string rowTable = "Purchase_PurchaseDebitNote_Row";

                            string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.TotalPayment) == 0)
                            {
                                updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;
                                UPDATE {rowTable} SET [Status] = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }
                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {headTable} 
                                            WHERE DocEntry = @DocEntry";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }
                            decimal newAppliedAmount = oldAppliedAmount + Math.Abs(line.TotalPayment);

                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {
                             
                                cmd.Parameters.AddWithValue("@NewBalanceDue", Math.Abs(line.BalanceDue - line.TotalPayment));
                                cmd.Parameters.AddWithValue("@AppliedAmount", Math.Abs(newAppliedAmount));
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                        else if (line.BaseObjType == "STI")
                        {
                            string headTable = "Sale_SalesTaxInvoice_Head";
                            string rowTable = "Sale_SalesTaxInvoice_Row";

                            string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.TotalPayment) == 0)
                            {
                                updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;
                                UPDATE {rowTable} SET [Status] = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }
                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {headTable} 
                                            WHERE DocEntry = @DocEntry";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }
                            decimal newAppliedAmount = oldAppliedAmount + Math.Abs(line.TotalPayment);
                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@NewBalanceDue", Math.Abs(line.BalanceDue - line.TotalPayment));
                                cmd.Parameters.AddWithValue("@AppliedAmount", Math.Abs(newAppliedAmount));
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                        else if (line.BaseObjType == "LOB")
                        {
                            string headTable = "Account_LedgerOpeningBalance_Head";
                            string rowTable = "Account_LedgerOpeningBalance_Row";

                            string updateQuery = $@"
                                UPDATE {rowTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = (
                                    SELECT TOP 1 DocEntry 
                                    FROM {rowTable}
                                    WHERE DocEntry = @BaseDocEntry
                                    ORDER BY DocEntry
                                ) AND LedgerID ='{header.LedgerID}';";
                            updateQuery += $@"UPDATE {headTable} SET [DELFLAG] = 'C' WHERE DocEntry = @BaseDocEntry;";
                            //if ((line.BalanceDue - line.TotalPayment) == 0)
                            //{
                            //    updateQuery += $@"
                            //    UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;
                            //    UPDATE {rowTable} SET [Status] = 'C' WHERE DocEntry = @BaseDocEntry;";
                            //}

                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {rowTable} 
                                            WHERE DocEntry = @DocEntry  AND [LedgerID] ='{data.header.LedgerID}'";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }

                            decimal newAppliedAmount = oldAppliedAmount + (line.TotalPayment)*-1;
                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@NewBalanceDue", (line.BalanceDue - line.TotalPayment)*-1);
                                cmd.Parameters.AddWithValue("@AppliedAmount", newAppliedAmount);
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                        else if (line.BaseObjType == "MJE")
                        {
                            string headTable = "[Accounts_ManualJournalEntry_Head]";
                            string rowTable = "[Accounts_ManualJournalEntry_Row]";

                            string updateQuery = $@"
                                UPDATE {rowTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = (
                                    SELECT TOP 1 DocEntry 
                                    FROM {rowTable}
                                    WHERE DocEntry = @BaseDocEntry
                                    ORDER BY DocEntry
                                ) AND LedgerID ='{header.LedgerID}';";

                            updateQuery += $@"UPDATE {headTable} SET [DELFLAG] = 'C' WHERE DocEntry = @BaseDocEntry;";

                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {rowTable} 
                                            WHERE DocEntry = @DocEntry  AND [LedgerID] ='{data.header.LedgerID}'";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }
                            decimal newAppliedAmount = oldAppliedAmount + (line.TotalPayment) * -1;

                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@NewBalanceDue", (line.BalanceDue - line.TotalPayment) * -1);
                                cmd.Parameters.AddWithValue("@AppliedAmount", newAppliedAmount);
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                        else if (line.BaseObjType == "REC")
                        {
                            string headTable = "Accounts_Receipt_Head";
                            string rowTable = "Accounts_Receipt_Row";

                            string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.TotalPayment) == 0)
                            {
                                updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }
                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {headTable} 
                                            WHERE DocEntry = @DocEntry";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }
                            decimal newAppliedAmount = oldAppliedAmount + line.TotalPayment;
                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@NewBalanceDue", line.BalanceDue - line.TotalPayment);
                                cmd.Parameters.AddWithValue("@AppliedAmount", newAppliedAmount);
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();

                            }

                        }
                        else if (line.BaseObjType == "PAY")
                        {
                            string headTable = "Accounts_Payment_Head";
                            string rowTable = "Accounts_Payment_Row";

                            string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.TotalPayment) == 0)
                            {
                                updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }
                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {headTable} 
                                            WHERE DocEntry = @DocEntry";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }
                            decimal newAppliedAmount = oldAppliedAmount + Math.Abs(line.TotalPayment);
                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {

                                cmd.Parameters.AddWithValue("@NewBalanceDue", Math.Abs(line.BalanceDue - line.TotalPayment));
                                cmd.Parameters.AddWithValue("@AppliedAmount", Math.Abs(newAppliedAmount));  
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();

                            }

                        }
                        var res = await tnl.CallNotification("PAY", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                    }
                }
                string Query = @$"DELETE FROM Accounts_JournalEntry_Row
                                    WHERE DocEntry IN
                                    (
                                        SELECT DocEntry
                                        FROM Accounts_JournalEntry_Head
                                        WHERE BaseObjType = 'PAY'
                                          AND BaseDocEntry = '{header.DocEntry}'
                                    );
                            	DELETE FROM  Accounts_JournalEntry_Head  WHERE BaseObjType = 'PAY'  AND BaseDocEntry = '{header.DocEntry}'";

                using (SqlCommand cmd = new SqlCommand(Query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                }
                // Execute Journal Entry stored procedure
                string message = "";
                bool success = false;
                // Execute Journal Entry stored procedure
                using (SqlCommand cmd = new SqlCommand("Create_PaymentJournalEntry", con, transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@InvoiceDocEntry", header.DocEntry);
                    cmd.Parameters.AddWithValue("@Objtype", "PAY");
                    cmd.CommandTimeout = 300;

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            success = reader["success"].ToString().ToLower() == "true";
                            message = reader["message"].ToString();
                        }
                    } // ? reader CLOSED here
                }
                if (success)
                {
                    var je = await tnl.CallNotification("JE", "A", message, "", con, transaction);
                    if (!je.Success)
                    {
                        transaction?.Rollback();
                        return StatusCode(500, $"Error From Tn: {je.Message}");
                    }
                }
                else
                {
                    transaction.Rollback();
                    return StatusCode(500, message);
                }
                var resp = await tnl.CallNotification("PAY","A",header.DocEntry,"",con,transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }

                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "PAYMENT", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                transaction.Commit();
                return Json(new { Success = true, DocEntry = header.DocEntry, Message = "Document saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                transaction?.Rollback();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                transaction?.Dispose();
                if (con != null)
                {
                    await con.CloseAsync();
                    con.Dispose();
                }
            }
        }
        public async Task<IActionResult> DELETEPAYMENT([FromBody] ACCOUNTSPAYMENT data)
        {
            if (string.IsNullOrEmpty(data.header.DocEntry))
            {
                return Json(new { success = false, message = "Please Select Valid Document." });
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;

            try
            {
                
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    await con.OpenAsync();
                    transaction = con.BeginTransaction();
                    TransactionNotification tnl = new TransactionNotification();
                    var resp = await tnl.CallNotification("PAY", "D", data.header.DocEntry, "", con, transaction);
                    if (!resp.Success)
                    {
                        transaction?.Rollback();
                        return StatusCode(500, $"Error From Tn: {resp.Message}");
                    }

                    string DeleteJe = @"
                            DELETE from Accounts_JournalEntry_Row where DocEntry =(Select TOP 1 DocEntry FROM Accounts_JournalEntry_Head where BaseObjType='PAY' AND BaseDocEntry =@id);
                            DELETE from Accounts_JournalEntry_Head where BaseObjType='PAY' AND BaseDocEntry = @id;
                        ";

                    using (SqlCommand cmd = new SqlCommand(DeleteJe, con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@id", data.header.DocEntry);
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }
                    // Delete header and row records
                    string deleteQuery = @"
                            DELETE FROM [Accounts_Payment_Row] WHERE DocEntry = @id;
                            DELETE FROM [Accounts_Payment_Head] WHERE DocEntry = @id;
                        ";
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        cmd.Parameters.AddWithValue("@id", data.header.DocEntry);
                        await cmd.ExecuteNonQueryAsync();
                    }

                    // Update referenced STI documents if any
                    if (data.lines != null)
                    {
                        foreach (var line in data.lines)
                        {
                            string headTable = "";
                            string rowTable = "";
                            if (line.BaseObjType == "SR" || line.BaseObjType == "SCN")
                            {
                                headTable = "Sale_SaleCreditNote_Head";
                                rowTable = "Sale_SaleCreditNote_Row";
                            }
                            else if (line.BaseObjType == "PI")
                            {
                                headTable = "Purchase_PurchaseInvoiceHead";
                                rowTable = "Purchase_PurchaseInvoiceRow";
                            }
                            else if (line.BaseObjType == "PDN")
                            {
                                headTable = "Purchase_PurchaseDebitNote_Head";
                                rowTable = "Purchase_PurchaseDebitNote_Row";
                            }
                            else if (line.BaseObjType == "STI")
                            {
                                headTable = "Sale_SalesTaxInvoice_Head";
                                rowTable = "Sale_SalesTaxInvoice_Row";
                            }
                            else if (line.BaseObjType == "LOB")
                            {
                                headTable = "Account_LedgerOpeningBalance_Head";
                                rowTable = "Account_LedgerOpeningBalance_Row";
                            }
                            else if (line.BaseObjType == "MJE")
                            {
                                headTable = "Accounts_ManualJournalEntry_Head";
                                rowTable = "Accounts_ManualJournalEntry_Row";

                            }
                            else if (line.BaseObjType == "PAY")
                            {
                                headTable = "Accounts_Payment_Head";
                                rowTable = "Accounts_Payment_Row";
                            }
                            else if (line.BaseObjType == "REC")
                            {
                                headTable = "Accounts_Receipt_Head";
                                rowTable = "Accounts_Receipt_Row";
                            }
                            if (headTable != "" && rowTable != "")
                            {
                                decimal oldBalanceDue = 0;
                                decimal oldAppliedAmount = 0;
                                string query = @$"";
                                if (line.BaseObjType != "MJE" && line.BaseObjType != "LOB")
                                {
                                    query = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {headTable} 
                                            WHERE DocEntry = @DocEntry";
                                } else if(line.BaseObjType == "MJE" ||  line.BaseObjType == "LOB")
                                {
                                    query = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {rowTable} 
                                            WHERE DocEntry = @DocEntry AND [LedgerID] ='{data.header.LedgerID}'";
                                }

                                    using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                                    {
                                        cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                        using (var reader = await cmd.ExecuteReaderAsync())
                                        {
                                            if (await reader.ReadAsync())
                                            {
                                                oldBalanceDue = reader.GetDecimal(0);
                                                oldAppliedAmount = reader.GetDecimal(1);
                                            }
                                        }
                                    }
                                // New values after reversing payment

                                decimal newBalanceDue = oldBalanceDue + line.TotalPayment;
                                decimal newAppliedAmount = oldAppliedAmount - line.TotalPayment;

                                if (line.BaseObjType == "MJE" || line.BaseObjType == "LOB")
                                {
                                    newBalanceDue = oldBalanceDue + (line.TotalPayment * -1);
                                    newAppliedAmount = oldAppliedAmount - (line.TotalPayment * -1);
                                }
                                if (line.BaseObjType == "PDN" || line.BaseObjType == "STI" || line.BaseObjType == "PAY")
                                {
                                    newBalanceDue = oldBalanceDue + Math.Abs(line.TotalPayment);
                                    newAppliedAmount = oldAppliedAmount - Math.Abs(line.TotalPayment);
                                }
                                string updateQuery = $@"";
                                if (line.BaseObjType != "MJE" && line.BaseObjType != "LOB")
                                {

                                    updateQuery = $@" UPDATE {headTable}
                                                SET BalanceDue = @NewBalanceDue,
                                                    AppliedAmount = @NewAppliedAmount
                                                WHERE DocEntry = @BaseDocEntry;
                                            ";
                                }
                                else if  (line.BaseObjType == "MJE" || line.BaseObjType == "LOB")
                                {

                                    updateQuery = $@" UPDATE {rowTable}
                                                SET BalanceDue = @NewBalanceDue,
                                                    AppliedAmount = @NewAppliedAmount
                                                WHERE DocEntry = @BaseDocEntry AND [LedgerID] ='{data.header.LedgerID}' ;
                                            ";
                                }
                                // If balanceDue > 0 ? Invoice Open
                                if (Math.Abs(newBalanceDue) > 0 && line.BaseObjType != "MJE" && line.BaseObjType != "LOB" && line.BaseObjType != "PAY" && line.BaseObjType != "REC")
                                {
                                    updateQuery += $@"
                                                    UPDATE {headTable} SET DocStatus = 'O' WHERE DocEntry = @BaseDocEntry;
                                                    UPDATE {rowTable} SET [Status] = 'O' WHERE DocEntry = @BaseDocEntry;
                                                ";
                                }
                                else if (Math.Abs(newBalanceDue) > 0 && line.BaseObjType == "LOB" || line.BaseObjType == "MJE")
                                {
                                    updateQuery += $@" UPDATE {headTable} SET DELFLAG = 'O' WHERE DocEntry = @BaseDocEntry; ";
                                }
                                else if (Math.Abs(newBalanceDue) > 0 &&  line.BaseObjType == "PAY" || line.BaseObjType == "REC")
                                {
                                    updateQuery += $@" UPDATE {headTable} SET DocStatus = 'O' WHERE DocEntry = @BaseDocEntry; ";
                                }
                                
                                using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                                {
                                    if (line.BaseObjType != "MJE" && line.BaseObjType  != "LOB" && line.BaseObjType  != "REC")
                                    {
                                       cmd.Parameters.AddWithValue("@NewBalanceDue", Math.Abs(newBalanceDue));
                                    }
                                    else
                                    {
                                       cmd.Parameters.AddWithValue("@NewBalanceDue", newBalanceDue);
                                    }
                                    cmd.Parameters.AddWithValue("@NewAppliedAmount", newAppliedAmount);
                                    cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                    await cmd.ExecuteNonQueryAsync();
                                }

                            }
                        }
                    }
                                    await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "PAYMENT", data.header.DocEntry, "Deleted", User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier), User.FindFirstValue(System.Security.Claims.ClaimTypes.Name));
                transaction.Commit();
                    return Json(new { success = true, message = "Document Deleted Successfully!" });
                }
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                // Optionally log exception here
                return StatusCode(500, new { success = false, message = "An error occurred while processing your request." });
            }
            finally
            {
                transaction?.Dispose();
            }
        }
        #endregion
        #region ACCOUNT RECEIPT
        public async Task<IActionResult> CREATERECEIPT([FromBody] ACCOUNTSRECEIPT data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype); // Keep sync if PARK is sync
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            SqlConnection con = null;
            TransactionNotification tnl = new TransactionNotification();
            try
            {
                con = new SqlConnection(connectionString);
                await con.OpenAsync();
                transaction = con.BeginTransaction();
                bool isNewAuditDoc = string.IsNullOrEmpty(data.header.DocEntry);

                // Process Header
                var header = data.header;
                
                header.AppliedAmount = 0;
                header.BalanceDue =  header.PayOnAccAmt;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                header.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                await using (var cmd = new SqlCommand(@$"Select DefLedgerId FROm DefaultConfiguration where [Name]='CHEQUEACCOUNT'", con, transaction))
                await using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        header.ChequeLedgerId = reader["DefLedgerId"].ToString();
                    }
                }
                Genrate_Query generator = new Genrate_Query();
                string query;

                if (string.IsNullOrEmpty(header.DocEntry))
                {
                    // New record
                    header.CreatedDate = DateTime.Now;
                    header.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    header.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                    header.DocEntry = null;
                    using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Accounts_Receipt_Head'", con, transaction))
                    {
                        await using var reader = await cmd.ExecuteReaderAsync();
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }
                    if (header.ChequeAmt==0)
                    {
                        header.ChequeLedgerId = "";
                    }
                    else if(header.CashAmt==0)
                    {
                        header.CashLedgerId= "";
                    }
                    else if (header.BankAmt==0)
                    {
                        header.BankLedgerId = "";
                    }
                   query = generator.GenerateInsertQuery(header, "[Accounts_Receipt_Head]", "DocEntry");
                }
                else
                {
                    query = generator.GenerateUpdateQuery(header, "[Accounts_Receipt_Head]", "DocEntry", header.DocEntry, "");
                }

                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                    }
                }

                // Process Lines
                if (data.lines != null && data.lines.Length > 0 )
                {
                    using (SqlCommand cmd = new SqlCommand($"DELETE FROM [Accounts_Receipt_Row] WHERE DocEntry = @DocEntry", con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@DocEntry", header.DocEntry);
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    foreach (var line in data.lines)
                    {
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;

                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;

                        string lineQuery = generator.GenerateInsertQuery(line, "[Accounts_Receipt_Row]", "ID");

                        using (SqlCommand cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }
                        if (line.BaseObjType == "STI")
                        {
                            string headTable = "Sale_SalesTaxInvoice_Head";
                            string rowTable = "Sale_SalesTaxInvoice_Row";

                            string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.TotalPayment) == 0)
                            {
                                updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;
                                UPDATE {rowTable} SET [Status] = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }
                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {headTable} 
                                            WHERE DocEntry = @DocEntry";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }
                            decimal newAppliedAmount = oldAppliedAmount + line.TotalPayment;
                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {
                              
                                cmd.Parameters.AddWithValue("@NewBalanceDue", line.BalanceDue - line.TotalPayment);
                                cmd.Parameters.AddWithValue("@AppliedAmount", newAppliedAmount);
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                        if (line.BaseObjType == "PDN")
                        {
                            string headTable = "Purchase_PurchaseDebitNote_Head";
                            string rowTable = "Purchase_PurchaseDebitNote_Row";

                            string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.TotalPayment) == 0)
                            {
                                updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;
                                UPDATE {rowTable} SET [Status] = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }
                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {headTable} 
                                            WHERE DocEntry = @DocEntry";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }
                            decimal newAppliedAmount = oldAppliedAmount + line.TotalPayment;
                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {

                                cmd.Parameters.AddWithValue("@NewBalanceDue", line.BalanceDue - line.TotalPayment);
                                cmd.Parameters.AddWithValue("@AppliedAmount", newAppliedAmount);
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();
                                
                            }

                        }
                        if (line.BaseObjType == "PI")
                        {
                            string headTable = "Purchase_PurchaseInvoiceHead";
                            string rowTable = "Purchase_PurchaseInvoiceRow";

                            string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.TotalPayment) == 0)
                            {
                                updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;
                                UPDATE {rowTable} SET [Status] = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }

                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {headTable} 
                                            WHERE DocEntry = @DocEntry";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }
                            decimal newAppliedAmount = oldAppliedAmount + Math.Abs(line.TotalPayment);
                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@NewBalanceDue", Math.Abs(line.BalanceDue - line.TotalPayment));
                                cmd.Parameters.AddWithValue("@AppliedAmount", Math.Abs(newAppliedAmount));
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();

                            }

                        }
                        if (line.BaseObjType == "SCN")
                        {
                            string headTable = "Sale_SaleCreditNote_Head";
                            string rowTable = "Sale_SaleCreditNote_Row";

                            string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.TotalPayment) == 0)
                            {
                                updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;
                                UPDATE {rowTable} SET [Status] = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }
                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {headTable} 
                                            WHERE DocEntry = @DocEntry";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }
                            decimal newAppliedAmount = oldAppliedAmount + Math.Abs(line.TotalPayment);
                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {

                                cmd.Parameters.AddWithValue("@NewBalanceDue", Math.Abs(line.BalanceDue - line.TotalPayment));
                                cmd.Parameters.AddWithValue("@AppliedAmount", Math.Abs(newAppliedAmount));
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();

                            }

                        }
                        else if (line.BaseObjType == "LOB")
                        {
                            string headTable = "Account_LedgerOpeningBalance_Head";
                            string rowTable = "Account_LedgerOpeningBalance_Row";

                            string updateQuery = $@"
                                UPDATE {rowTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = (
                                    SELECT TOP 1 DocEntry 
                                    FROM {rowTable}
                                    WHERE DocEntry = @BaseDocEntry
                                    ORDER BY DocEntry
                                ) AND LedgerID ='{header.LedgerID}';";
                            updateQuery += $@"UPDATE {headTable} SET [DELFLAG] = 'C' WHERE DocEntry = @BaseDocEntry;";
                            //if ((line.BalanceDue - line.TotalPayment) == 0)
                            //{
                            //    updateQuery += $@"
                            //    UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;
                            //    UPDATE {rowTable} SET [Status] = 'C' WHERE DocEntry = @BaseDocEntry;";
                            //}
                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {rowTable} 
                                            WHERE DocEntry = @DocEntry  AND [LedgerID] ='{data.header.LedgerID}'";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }

                            decimal newAppliedAmount = oldAppliedAmount + line.TotalPayment;
                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@NewBalanceDue", line.BalanceDue - line.TotalPayment);
                                cmd.Parameters.AddWithValue("@AppliedAmount", newAppliedAmount);
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                        else if (line.BaseObjType == "MJE")
                        {
                            string headTable = "[Accounts_ManualJournalEntry_Head]";
                            string rowTable = "[Accounts_ManualJournalEntry_Row]";

                            string updateQuery = $@"
                                UPDATE {rowTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = (
                                    SELECT TOP 1 DocEntry 
                                    FROM {rowTable}
                                    WHERE DocEntry = @BaseDocEntry
                                    ORDER BY DocEntry
                                ) AND LedgerID ='{header.LedgerID}';";

                            updateQuery += $@"UPDATE {headTable} SET [DELFLAG] = 'C' WHERE DocEntry = @BaseDocEntry;";

                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {rowTable} 
                                            WHERE DocEntry = @DocEntry  AND [LedgerID] ='{data.header.LedgerID}'";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }
                            decimal newAppliedAmount = oldAppliedAmount + line.TotalPayment;

                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@NewBalanceDue", line.BalanceDue - line.TotalPayment);
                                cmd.Parameters.AddWithValue("@AppliedAmount", newAppliedAmount);
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                        else if(line.BaseObjType == "REC")
                        {
                            string headTable = "Accounts_Receipt_Head";
                            string rowTable = "Accounts_Receipt_Row";

                            string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.TotalPayment) == 0)
                            {
                                updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }
                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {headTable} 
                                            WHERE DocEntry = @DocEntry";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }
                            decimal newAppliedAmount = oldAppliedAmount + Math.Abs(line.TotalPayment);
                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@NewBalanceDue", Math.Abs(line.BalanceDue - line.TotalPayment));
                                cmd.Parameters.AddWithValue("@AppliedAmount", Math.Abs(newAppliedAmount));
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();

                            }

                        }
                        else if(line.BaseObjType == "PAY")
                        {
                            string headTable = "Accounts_Payment_Head";
                            string rowTable = "Accounts_Payment_Row";

                            string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.TotalPayment) == 0)
                            {
                                updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }
                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {headTable} 
                                            WHERE DocEntry = @DocEntry";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }
                            decimal newAppliedAmount = oldAppliedAmount + line.TotalPayment;
                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {

                                cmd.Parameters.AddWithValue("@NewBalanceDue", line.BalanceDue - line.TotalPayment);
                                cmd.Parameters.AddWithValue("@AppliedAmount", newAppliedAmount);
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();

                            }

                        }
                        var res = await tnl.CallNotification("REC", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                    }
                }
                string Query = @$"DELETE FROM Accounts_JournalEntry_Row
                                WHERE DocEntry IN
                                (
                                    SELECT DocEntry
                                    FROM Accounts_JournalEntry_Head
                                    WHERE BaseObjType = 'REC'
                                        AND BaseDocEntry = '{header.DocEntry}'
                                );
	                            DELETE FROM  Accounts_JournalEntry_Head  WHERE BaseObjType = 'REC'  AND BaseDocEntry = '{header.DocEntry}'";

                using (SqlCommand cmd = new SqlCommand(Query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                }
                // Execute Journal Entry stored procedure
                string message = "";
                bool success = false;
                // Execute Journal Entry stored procedure
                using (SqlCommand cmd = new SqlCommand("Create_PaymentJournalEntry", con, transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@InvoiceDocEntry", header.DocEntry);
                    cmd.Parameters.AddWithValue("@Objtype", "REC");
                    cmd.CommandTimeout = 300;

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            success = reader["success"].ToString().ToLower() == "true";
                            message = reader["message"].ToString();
                        }
                    } // ? reader CLOSED here
                }
                if (success)
                {
                    var je = await tnl.CallNotification("JE", "A", message, "", con, transaction);
                    if (!je.Success)
                    {
                        transaction?.Rollback();
                        return StatusCode(500, $"Error From Tn: {je.Message}");
                    }
                }
                else
                {
                    transaction.Rollback();
                    return StatusCode(500, message);
                }

                var resp = await tnl.CallNotification("REC", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "RECEIPT", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                transaction.Commit();
                return Json(new { Success = true, DocEntry = header.DocEntry, Message = "Document saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                transaction?.Rollback();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                transaction?.Dispose();
                if (con != null)
                {
                    await con.CloseAsync();
                    con.Dispose();
                }
            }
        }
        public async Task<IActionResult> DELETERECEIPT([FromBody] ACCOUNTSRECEIPT data)
        {
            if (string.IsNullOrEmpty(data.header.DocEntry))
            {
                return Json(new { success = false, message = "Please Select Valid Document." });
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    await con.OpenAsync();
                    transaction = con.BeginTransaction();
                    TransactionNotification tnl = new TransactionNotification();
                    var resp = await tnl.CallNotification("REC", "D", data.header.DocEntry, "", con, transaction);
                    if (!resp.Success)
                    {
                        transaction?.Rollback();
                        return StatusCode(500, $"Error From Tn: {resp.Message}");
                    }
                    string DeleteJe = @"
                            DELETE from Accounts_JournalEntry_Row where DocEntry =(Select TOP 1 DocEntry FROM Accounts_JournalEntry_Head where BaseObjType='REC' AND BaseDocEntry =@id);
                            DELETE from Accounts_JournalEntry_Head where BaseObjType='REC' AND BaseDocEntry = @id;
                        ";

                    using (SqlCommand cmd = new SqlCommand(DeleteJe, con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@id", data.header.DocEntry);
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }
                    // Delete header and row records
                    string deleteQuery = @"
                            DELETE FROM [Accounts_Receipt_Row] WHERE DocEntry = @id;
                            DELETE FROM [Accounts_Receipt_Head] WHERE DocEntry = @id;
                        ";
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        cmd.Parameters.AddWithValue("@id", data.header.DocEntry);
                        await cmd.ExecuteNonQueryAsync();
                    }

                    // Update referenced STI documents if any
                    if (data.lines != null)
                    {
                        foreach (var line in data.lines)
                        {
                            string headTable = "";
                            string rowTable = "";
                            if (line.BaseObjType == "STI")
                            {
                                headTable = "Sale_SalesTaxInvoice_Head";
                                rowTable = "Sale_SalesTaxInvoice_Row";
                            }
                            else if (line.BaseObjType == "PDN")
                            {
                                headTable = "Purchase_PurchaseDebitNote_Head";
                                rowTable = "Purchase_PurchaseDebitNote_Row";
                            }
                            else if (line.BaseObjType == "PI")
                            {
                                headTable = "Purchase_PurchaseInvoiceHead";
                                rowTable = "Purchase_PurchaseInvoiceRow";
                            }
                            else if (line.BaseObjType == "SCN")
                            {
                                headTable = "Sale_SaleCreditNote_Head";
                                rowTable = "Sale_SaleCreditNote_Row";
                            }
                            else if (line.BaseObjType == "LOB")
                            {
                                headTable = "Account_LedgerOpeningBalance_Head";
                                rowTable = "Account_LedgerOpeningBalance_Row";
                            }
                            else if (line.BaseObjType == "MJE")
                            {
                                headTable = "Accounts_ManualJournalEntry_Head";
                                rowTable = "Accounts_ManualJournalEntry_Row";
                            }
                            else if (line.BaseObjType == "PAY")
                            {
                                headTable = "Accounts_Payment_Head";
                                rowTable = "Accounts_Payment_Row";
                            }
                            else if (line.BaseObjType == "REC")
                            {
                                headTable = "Accounts_Receipt_Head";
                                rowTable = "Accounts_Receipt_Row";
                            }
                            if (headTable != "" && rowTable != "")
                            {
                                decimal oldBalanceDue = 0;
                                decimal oldAppliedAmount = 0;
                                string query = @$"";
                                if (line.BaseObjType != "MJE" && line.BaseObjType != "LOB")
                                {
                                    query = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {headTable} 
                                            WHERE DocEntry = @DocEntry";
                                }
                                else if (line.BaseObjType == "MJE" || line.BaseObjType == "LOB")
                                {
                                    query = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {rowTable} 
                                            WHERE DocEntry = @DocEntry AND [LedgerID] ='{data.header.LedgerID}'";
                                }

                                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                    using (var reader = await cmd.ExecuteReaderAsync())
                                    {
                                        if (await reader.ReadAsync())
                                        {
                                            oldBalanceDue = reader.GetDecimal(0);
                                            oldAppliedAmount = reader.GetDecimal(1);
                                        }
                                    }
                                }
                                // New values after reversing payment
                                decimal newBalanceDue = oldBalanceDue + line.TotalPayment;
                                decimal newAppliedAmount = oldAppliedAmount - line.TotalPayment;
                            
                                if (line.BaseObjType == "SCN" || line.BaseObjType == "PI" || line.BaseObjType == "REC")
                                {
                                    newBalanceDue = oldBalanceDue + Math.Abs(line.TotalPayment);
                                    newAppliedAmount = oldAppliedAmount - Math.Abs(line.TotalPayment);
                                }
                                string updateQuery = $@"";
                                if (line.BaseObjType != "MJE" && line.BaseObjType != "LOB")
                                {

                                    updateQuery = $@" UPDATE {headTable}
                                                SET BalanceDue = @NewBalanceDue,
                                                    AppliedAmount = @NewAppliedAmount
                                                WHERE DocEntry = @BaseDocEntry;
                                            ";
                                }
                                else if (line.BaseObjType == "MJE" || line.BaseObjType == "LOB")
                                {
                                    updateQuery = $@" UPDATE {rowTable}
                                                SET BalanceDue = @NewBalanceDue,
                                                    AppliedAmount = @NewAppliedAmount
                                                WHERE DocEntry = @BaseDocEntry AND [LedgerID] ='{data.header.LedgerID}' ;
                                            ";
                                }
                                // If balanceDue > 0 ? Invoice Open
                                if (Math.Abs(newBalanceDue) > 0 && line.BaseObjType != "MJE" && line.BaseObjType != "LOB" && line.BaseObjType != "PAY" && line.BaseObjType != "REC")
                                {
                                    updateQuery += $@"
                                                        UPDATE {headTable} SET DocStatus = 'O' WHERE DocEntry = @BaseDocEntry;
                                                        UPDATE {rowTable} SET [Status] = 'O' WHERE DocEntry = @BaseDocEntry;
                                                    ";
                                }
                                else if (Math.Abs(newBalanceDue) > 0 && line.BaseObjType == "LOB" || line.BaseObjType == "MJE")
                                {
                                    updateQuery += $@" UPDATE {headTable} SET DELFLAG = 'O' WHERE DocEntry = @BaseDocEntry; ";
                                }
                                else if (Math.Abs(newBalanceDue) > 0 && line.BaseObjType == "PAY" || line.BaseObjType == "REC")
                                {
                                    updateQuery += $@" UPDATE {headTable} SET DocStatus = 'O' WHERE DocEntry = @BaseDocEntry; ";
                                }
                                using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@NewBalanceDue", newBalanceDue);
                                    cmd.Parameters.AddWithValue("@NewAppliedAmount", newAppliedAmount);
                                    cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                    await cmd.ExecuteNonQueryAsync();
                                }

                            }
                        }
                    }
                                    await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "RECEIPT", data.header.DocEntry, "Deleted", User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier), User.FindFirstValue(System.Security.Claims.ClaimTypes.Name));
                transaction.Commit();
                    return Json(new { success = true, message = "Document Deleted Successfully!" });
                }
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                // Optionally log exception here
                return StatusCode(500, new { success = false, message = "An error occurred while processing your request." });
            }
            finally
            {
                transaction?.Dispose();
            }
        }
        #endregion
        #region LEDGER OPENING BALANCE
        public async Task<IActionResult> CREATEOPNINGBALANCE([FromBody] LEDGEROPNING data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype); // Keep sync if PARK is sync
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            SqlConnection con = null;
            TransactionNotification tnl = new TransactionNotification();
            try
            {
                con = new SqlConnection(connectionString);
                await con.OpenAsync();
                transaction = con.BeginTransaction();

                // Process Header
                var header = data.header;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                header.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                Genrate_Query generator = new Genrate_Query();
                string query;

                if (string.IsNullOrEmpty(header.DocEntry))
                {
                    // New record
                    header.CreatedDate = DateTime.Now;
                    header.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    header.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                    header.DocEntry = null;
                    using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Account_LedgerOpeningBalance_Head'", con, transaction))
                    {
                        await using var reader = await cmd.ExecuteReaderAsync();
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }
                    query = generator.GenerateInsertQuery(header, "[Account_LedgerOpeningBalance_Head]", "DocEntry");
                }
                else
                {
                    query = generator.GenerateUpdateQuery(header, "[Account_LedgerOpeningBalance_Head]", "DocEntry", header.DocEntry, "");
                }

                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                    }
                }

                // Process Lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    using (SqlCommand cmd = new SqlCommand($" DELETE FROM [Account_LedgerOpeningBalance_Row] WHERE DocEntry = @DocEntry", con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@DocEntry", header.DocEntry);
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    foreach (var line in data.lines)
                    {
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;

                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;
                        line.AppliedAmount = 0;
                        if (line.Credit>0)
                        {
                            line.BalanceDue = (line.Credit * -1);  
                        }
                        if (line.Debit > 0)
                        {
                            line.BalanceDue = line.Debit;
                        }
                        string lineQuery = generator.GenerateInsertQuery(line, "[Account_LedgerOpeningBalance_Row]", "ID");

                        using (SqlCommand cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }
                        var res = await tnl.CallNotification("LOB", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                    }
                }

                // Execute Journal Entry stored procedure
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT DocEntry 
                      FROM Accounts_JournalEntry_Head 
                      WHERE BaseObjType = 'LOB' 
                        AND BaseDocEntry = @BaseDocEntry", con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    cmd.Parameters.AddWithValue("@BaseDocEntry", header.DocEntry);

                    using (var rdr = await cmd.ExecuteReaderAsync())
                    {
                        if (await rdr.ReadAsync())
                        {
                            var baseDocEntry = rdr["DocEntry"].ToString();
                            rdr.Close(); // ensure reader is closed before new command executes

                            using (SqlCommand cmd1 = new SqlCommand(
                                @"DELETE FROM Accounts_JournalEntry_Row WHERE DocEntry = @DocEntry;
                                  DELETE FROM Accounts_JournalEntry_Head WHERE DocEntry = @DocEntry;", con, transaction))
                            {
                                cmd1.CommandTimeout = 300;
                                cmd1.Parameters.AddWithValue("@DocEntry", baseDocEntry);
                                await cmd1.ExecuteNonQueryAsync();
                            }
                        }
                        else
                        {
                            
                        }
                    }
                }

                using (SqlCommand cmd = new SqlCommand("Create_AccountsJournalEntry", con, transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@InvoiceDocEntry", header.DocEntry);
                    cmd.Parameters.AddWithValue("@Objtype", "LOB");
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                }
                var resp = await tnl.CallNotification("LOB", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                transaction.Commit();
                return Json(new { Success = true, DocEntry = header.DocEntry, Message = "Document saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                transaction?.Rollback();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                transaction?.Dispose();
                if (con != null)
                {
                    await con.CloseAsync();
                    con.Dispose();
                }
            }
        }
        public async Task<IActionResult> DELETELEDGEROPNING(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return Json(new { success = false, message = "Please Select Valid Document." });
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    await con.OpenAsync();
                    transaction = con.BeginTransaction();
                    TransactionNotification tnl = new TransactionNotification();
                    var resp = await tnl.CallNotification("LOB", "D", id, "", con, transaction);
                    if (!resp.Success)
                    {
                        transaction?.Rollback();
                        return StatusCode(500, $"Error From Tn: {resp.Message}");
                    }
                    using (SqlCommand cmd = new SqlCommand(
                  @"SELECT DocEntry 
                      FROM Accounts_JournalEntry_Head 
                      WHERE BaseObjType = 'LOB' 
                        AND BaseDocEntry = @BaseDocEntry", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        cmd.Parameters.AddWithValue("@BaseDocEntry", id);

                        using (var rdr = await cmd.ExecuteReaderAsync())
                        {
                            if (await rdr.ReadAsync())
                            {
                                var baseDocEntry = rdr["DocEntry"].ToString();
                                rdr.Close(); // ensure reader is closed before new command executes

                                using (SqlCommand cmd1 = new SqlCommand(
                                    @"DELETE FROM Accounts_JournalEntry_Row WHERE DocEntry = @DocEntry;
                                  DELETE FROM Accounts_JournalEntry_Head WHERE DocEntry = @DocEntry;", con, transaction))
                                {
                                    cmd1.CommandTimeout = 300;
                                    cmd1.Parameters.AddWithValue("@DocEntry", baseDocEntry);
                                    await cmd1.ExecuteNonQueryAsync();
                                }
                            }
                            else
                            {

                            }
                        }
                    }
                    // Delete header and row records
                    string deleteQuery = @"
                            DELETE FROM [Account_LedgerOpeningBalance_Row] WHERE DocEntry = @id;
                            DELETE FROM [Account_LedgerOpeningBalance_Head] WHERE DocEntry = @id;
                        ";

                    using (SqlCommand cmd = new SqlCommand(deleteQuery, con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        cmd.Parameters.AddWithValue("@id", id);
                        await cmd.ExecuteNonQueryAsync();
                    }
                    
                    transaction.Commit();
                    return Json(new { success = true, message = "Document Deleted Successfully!" });
                }
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                // Optionally log exception here
                return StatusCode(500, new { success = false, message = "An error occurred while processing your request." });
            }
            finally
            {
                transaction?.Dispose();
            }
        }
        #endregion
        #region JOURNAL ENTRY
        public async Task<IActionResult> CREATEJE([FromBody] JOURNALENTRY data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype); // keep sync if PARK is sync
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            SqlConnection con = null;
            TransactionNotification tnl = new TransactionNotification();
            try
            {
                con = new SqlConnection(connectionString);
                await con.OpenAsync();
                transaction = con.BeginTransaction();
                bool isNewAuditDoc = string.IsNullOrEmpty(data.header.DocEntry);

                // Process Header
                var header = data.header;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                header.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                Genrate_Query generator = new Genrate_Query();
                string query;

                if (string.IsNullOrEmpty(header.DocEntry))
                {
                    // New record
                    header.CreatedDate = DateTime.Now;
                    header.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    header.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                    header.DocEntry = null;
                    using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Accounts_JournalEntry_Head'", con, transaction))
                    {
                        await using var reader = await cmd.ExecuteReaderAsync();
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }
                    query = generator.GenerateInsertQuery(header, "[Accounts_JournalEntry_Head]", "DocEntry");
                }
                else
                {
                    query = generator.GenerateUpdateQuery(header, "[Accounts_JournalEntry_Head]", "DocEntry", header.DocEntry, "");
                }

                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                    }
                }

                // Process Lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    using (SqlCommand cmd = new SqlCommand($"DELETE FROM [Accounts_JournalEntry_Row] WHERE DocEntry = @DocEntry", con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@DocEntry", header.DocEntry);
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    foreach (var line in data.lines)
                    {
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;

                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;

                        string lineQuery = generator.GenerateInsertQuery(line, "[Accounts_JournalEntry_Row]", "ID");

                        using (SqlCommand cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }
                        var res = await tnl.CallNotification("JE", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                    }
                }
                var resp = await tnl.CallNotification("JE", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "JE", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                transaction.Commit();
                return Json(new { Success = true, DocEntry = header.DocEntry, Message = "Document saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                transaction?.Rollback();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                transaction?.Dispose();
                if (con != null)
                {
                    await con.CloseAsync();
                    con.Dispose();
                }
            }
        }
        public async Task<IActionResult> DELETEJE(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return Json(new { success = false, message = "ID cannot be empty" });
            }
            string connectionString = _configuration.GetConnectionString("ErpConnection");

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    await con.OpenAsync();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        TransactionNotification tnl = new TransactionNotification();
                        var resp = await tnl.CallNotification("JE", "D", id, "", con, transaction);
                        if (!resp.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn: {resp.Message}");
                        }
                        try
                        {
                            string query = @"
                        DELETE FROM [Accounts_JournalEntry_Row] WHERE DocEntry = @id;
                        DELETE FROM [Accounts_JournalEntry_Head] WHERE DocEntry = @id;
                    ";

                            using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                            {
                                cmd.CommandTimeout = 300;
                                cmd.Parameters.AddWithValue("@id", id);

                                await cmd.ExecuteNonQueryAsync();
                            }
                           
                            // Commit if everything succeeds
                                            await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "JE", id, "Deleted", User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier), User.FindFirstValue(System.Security.Claims.ClaimTypes.Name));
                transaction.Commit();

                            return Json(new { success = true, message = "Document Deleted Successfully!" });
                        }
                        catch (Exception)
                        {
                            // Rollback if error occurs
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while deleting the document." });
            }
        }
        #endregion
        #region MANUAL JOURNAL ENTRY
        public async Task<IActionResult> CREATEMJE([FromBody] MJOURNALENTRY data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype); // keep sync if PARK is sync
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            SqlConnection con = null;
            TransactionNotification tnl = new TransactionNotification();
            try
            {
                con = new SqlConnection(connectionString);
                await con.OpenAsync();
                transaction = con.BeginTransaction();
                bool isNewAuditDoc = string.IsNullOrEmpty(data.header.DocEntry);

                // Process Header
                var header = data.header;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                header.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);

              

            

                Genrate_Query generator = new Genrate_Query();
                string query;

                if (string.IsNullOrEmpty(header.DocEntry))
                {
                    // New record
                    header.CreatedDate = DateTime.Now;
                    header.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    header.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                    header.DocEntry = null;
                    using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Accounts_ManualJournalEntry_Head'", con, transaction))
                    {
                        await using var reader = await cmd.ExecuteReaderAsync();
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }
                    query = generator.GenerateInsertQuery(header, "[Accounts_ManualJournalEntry_Head]", "DocEntry");
                }
                else
                {
                    query = generator.GenerateUpdateQuery(header, "[Accounts_ManualJournalEntry_Head]", "DocEntry", header.DocEntry, "");
                }

                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                    }
                }

                // Process Lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    using (SqlCommand cmd = new SqlCommand($"DELETE FROM [Accounts_ManualJournalEntry_Row] WHERE DocEntry = @DocEntry", con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@DocEntry", header.DocEntry);
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    foreach (var line in data.lines)
                    {
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;

                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;
                        line.AppliedAmount = 0;
                        if (line.Credit > 0)
                        {
                            line.BalanceDue = (line.Credit * -1);
                        }
                        if (line.Debit > 0)
                        {
                            line.BalanceDue = line.Debit;
                        }
                        string lineQuery = generator.GenerateInsertQuery(line, "[Accounts_ManualJournalEntry_Row]", "ID");

                        using (SqlCommand cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }
                        var res = await tnl.CallNotification("MJE", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                    }
                }
                string Query = @$"DELETE Accounts_JournalEntry_Row Where DocEntry = (SELECT TOP 1 DocEntry From Accounts_JournalEntry_Head Where BaseObjType ='MJE' AND BaseDocEntry ='{header.DocEntry}')
                                DELETE From Accounts_JournalEntry_Head Where DocEntry = (SELECT TOP 1 DocEntry From Accounts_JournalEntry_Head Where BaseObjType ='MJE' AND BaseDocEntry ='{header.DocEntry}')";
                using (SqlCommand cmd = new SqlCommand(Query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                }
                using (SqlCommand cmd = new SqlCommand($@"EXEC Transfer_ManualToJournalEntry '{header.DocEntry}','{header.FYearId}'", con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                }
                var resp = await tnl.CallNotification("MJE", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "MJE", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                transaction.Commit();
                return Json(new { Success = true, DocEntry = header.DocEntry, Message = "Document saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                transaction?.Rollback();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                transaction?.Dispose();
                if (con != null)
                {
                    await con.CloseAsync();
                    con.Dispose();
                }
            }
        }
     
        public async Task<IActionResult> DELETEMJE(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return Json(new { success = false, message = "ID cannot be empty" });
            }
            string connectionString = _configuration.GetConnectionString("ErpConnection");

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    await con.OpenAsync();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            TransactionNotification tnl = new TransactionNotification();
                            var resp = await tnl.CallNotification("MJE", "D", id, "", con, transaction);
                            if (!resp.Success)
                            {
                                transaction?.Rollback();
                                return StatusCode(500, $"Error From Tn: {resp.Message}");
                            }

                            string query = @"
                                DELETE Accounts_JournalEntry_Row Where DocEntry = (SELECT TOP 1 DocEntry From Accounts_JournalEntry_Head Where BaseObjType ='MJE' AND BaseDocEntry =@id)
                                DELETE From Accounts_JournalEntry_Head Where DocEntry = (SELECT TOP 1 DocEntry From Accounts_JournalEntry_Head Where BaseObjType ='MJE' AND BaseDocEntry =@id)
                                DELETE FROM [Accounts_ManualJournalEntry_Row] WHERE DocEntry = @id;
                                DELETE FROM [Accounts_ManualJournalEntry_Head] WHERE DocEntry = @id;
                            ";

                            using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                            {
                                cmd.CommandTimeout = 300;
                                cmd.Parameters.AddWithValue("@id", id);

                                await cmd.ExecuteNonQueryAsync();
                            }
                          
                            // Commit if everything succeeds
                                            await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "MJE", id, "Deleted", User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier), User.FindFirstValue(System.Security.Claims.ClaimTypes.Name));
                transaction.Commit();

                            return Json(new { success = true, message = "Document Deleted Successfully!" });
                        }
                        catch (Exception ex)
                        {
                            // Rollback if error occurs
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while deleting the document." });
            }
        }
        #endregion
        #region CREATECONTRA
        public async Task<IActionResult> CREATECONTRA([FromBody] CONTRA data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype); // keep sync if PARK is sync
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            SqlConnection con = null;

            try
            {
                con = new SqlConnection(connectionString);
                await con.OpenAsync();
                transaction = con.BeginTransaction();
                bool isNewAuditDoc = string.IsNullOrEmpty(data.header.DocEntry);
                TransactionNotification tnl = new TransactionNotification();
                // Process Header
                var header = data.header;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                header.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                Genrate_Query generator = new Genrate_Query();
                string query;

                if (string.IsNullOrEmpty(header.DocEntry))
                {
                    // New record
                    header.CreatedDate = DateTime.Now;
                    header.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    header.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                    header.DocEntry = null;
                    using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Accounts_Contra_Head'", con, transaction))
                    {
                        await using var reader = await cmd.ExecuteReaderAsync();
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }
                    query = generator.GenerateInsertQuery(header, "[Accounts_Contra_Head]", "DocEntry");
                }
                else
                {
                    query = generator.GenerateUpdateQuery(header, "[Accounts_Contra_Head]", "DocEntry", header.DocEntry, "");
                }

                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                    }
                }

                // Process Lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    using (SqlCommand cmd = new SqlCommand($"DELETE FROM [Accounts_Contra_Row] WHERE DocEntry = @DocEntry", con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@DocEntry", header.DocEntry);
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    foreach (var line in data.lines)
                    {
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;

                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;

                        string lineQuery = generator.GenerateInsertQuery(line, "[Accounts_Contra_Row]", "ID");

                        using (SqlCommand cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }
                        var res = await tnl.CallNotification("ACON", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                    }
                }
                // Execute Journal Entry stored procedure
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT DocEntry 
                      FROM Accounts_JournalEntry_Head 
                      WHERE BaseObjType = 'ACON' 
                        AND BaseDocEntry = @BaseDocEntry", con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    cmd.Parameters.AddWithValue("@BaseDocEntry", header.DocEntry);

                    using (var rdr = await cmd.ExecuteReaderAsync())
                    {
                        if (await rdr.ReadAsync())
                        {
                            var baseDocEntry = rdr["DocEntry"].ToString();
                            rdr.Close(); // ensure reader is closed before new command executes

                            using (SqlCommand cmd1 = new SqlCommand(
                                @"DELETE FROM Accounts_JournalEntry_Row WHERE DocEntry = @DocEntry;
                                  DELETE FROM Accounts_JournalEntry_Head WHERE DocEntry = @DocEntry;", con, transaction))
                            {
                                cmd1.CommandTimeout = 300;
                                cmd1.Parameters.AddWithValue("@DocEntry", baseDocEntry);
                                await cmd1.ExecuteNonQueryAsync();
                            }
                        }
                        else
                        {

                        }
                    }
                }
                using (SqlCommand cmd = new SqlCommand("Create_AccountsJournalEntry", con, transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@InvoiceDocEntry", header.DocEntry);
                    cmd.Parameters.AddWithValue("@Objtype", "ACON");
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                }
                var resp = await tnl.CallNotification("ACON", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "CONTRA", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                transaction.Commit();
                return Json(new { Success = true, DocEntry = header.DocEntry, Message = "Document saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                transaction?.Rollback();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                transaction?.Dispose();
                if (con != null)
                {
                    await con.CloseAsync();
                    con.Dispose();
                }
            }
        }
        public async Task<IActionResult> DELETECONTRA(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return Json(new { success = false, message = "ID cannot be empty" });
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    await con.OpenAsync();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        TransactionNotification tnl = new TransactionNotification();
                        var resp = await tnl.CallNotification("ACON", "D", id, "", con, transaction);
                        if (!resp.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn: {resp.Message}");
                        }
                        try
                        {
                            string getBaseDocQuery = @"
                        SELECT DocEntry 
                        FROM Accounts_JournalEntry_Head 
                        WHERE BaseObjType = 'ACON' 
                        AND BaseDocEntry = @BaseDocEntry";

                            string baseDocEntry = null;

                            using (SqlCommand cmd = new SqlCommand(getBaseDocQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@BaseDocEntry", id);
                                cmd.CommandTimeout = 300;

                                using (var rdr = await cmd.ExecuteReaderAsync())
                                {
                                    if (await rdr.ReadAsync())
                                    {
                                        baseDocEntry = rdr["DocEntry"].ToString();
                                    }
                                }
                            }

                            // Delete Journal Entry if exists
                            if (!string.IsNullOrEmpty(baseDocEntry))
                            {
                                string deleteJournalQuery = @"
                            DELETE FROM Accounts_JournalEntry_Row WHERE DocEntry = @DocEntry;
                            DELETE FROM Accounts_JournalEntry_Head WHERE DocEntry = @DocEntry;";

                                using (SqlCommand cmd1 = new SqlCommand(deleteJournalQuery, con, transaction))
                                {
                                    cmd1.Parameters.AddWithValue("@DocEntry", baseDocEntry);
                                    cmd1.CommandTimeout = 300;
                                    await cmd1.ExecuteNonQueryAsync();
                                }
                            }

                            // Delete Contra Entry
                            string deleteDepositQuery = @"
                        DELETE FROM Accounts_Contra_Row WHERE DocEntry = @id;
                        DELETE FROM Accounts_Contra_Head WHERE DocEntry = @id;";

                            using (SqlCommand cmd = new SqlCommand(deleteDepositQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@id", id);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();
                            }
                            
                            // Commit transaction
                                            await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "CONTRA", id, "Deleted", User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier), User.FindFirstValue(System.Security.Claims.ClaimTypes.Name));
                transaction.Commit();

                            return Json(new { success = true, message = "Document Deleted Successfully!" });
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while processing your request." });
            }
        }
        #endregion
        #region CHEQUE DEPOSIT
        public async Task<IActionResult> CEREATECHEQUEDEPOSIT([FromBody] CHEQUEDEPOSIT data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype); // keep sync if PARK is sync
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            SqlConnection con = null;
            TransactionNotification tnl = new TransactionNotification();
            try
            {
                con = new SqlConnection(connectionString);
                await con.OpenAsync();
                transaction = con.BeginTransaction();

                // Process Header
                var header = data.header;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                header.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                Genrate_Query generator = new Genrate_Query();
                string query;

                if (string.IsNullOrEmpty(header.DocEntry))
                {
                    // New record
                    header.CreatedDate = DateTime.Now;
                    header.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    header.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                    header.DocEntry = null;
                    using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Accounts_ChequeDeposit_Head'", con, transaction))
                    {
                        await using var reader = await cmd.ExecuteReaderAsync();
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }
                    query = generator.GenerateInsertQuery(header, "[Accounts_ChequeDeposit_Head]", "DocEntry");
                }
                else
                {
                    query = generator.GenerateUpdateQuery(header, "[Accounts_ChequeDeposit_Head]", "DocEntry", header.DocEntry, "");
                }

                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                    }
                }

                // Process Lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    using (SqlCommand cmd = new SqlCommand($"DELETE FROM [Accounts_ChequeDeposit_Row] WHERE DocEntry = @DocEntry", con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@DocEntry", header.DocEntry);
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    foreach (var line in data.lines)
                    {
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;

                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;

                        string lineQuery = generator.GenerateInsertQuery(line, "[Accounts_ChequeDeposit_Row]", "ID");

                        using (SqlCommand cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }
                        var res = await tnl.CallNotification("ACD", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                    }
                }
                // Execute Journal Entry stored procedure
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT DocEntry 
                      FROM Accounts_JournalEntry_Head 
                      WHERE BaseObjType = 'ACD' 
                        AND BaseDocEntry = @BaseDocEntry", con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    cmd.Parameters.AddWithValue("@BaseDocEntry", header.DocEntry);

                    using (var rdr = await cmd.ExecuteReaderAsync())
                    {
                        if (await rdr.ReadAsync())
                        {
                            var baseDocEntry = rdr["DocEntry"].ToString();
                            rdr.Close(); // ensure reader is closed before new command executes

                            using (SqlCommand cmd1 = new SqlCommand(
                                @"DELETE FROM Accounts_JournalEntry_Row WHERE DocEntry = @DocEntry;
                                  DELETE FROM Accounts_JournalEntry_Head WHERE DocEntry = @DocEntry;", con, transaction))
                            {
                                cmd1.CommandTimeout = 300;
                                cmd1.Parameters.AddWithValue("@DocEntry", baseDocEntry);
                                await cmd1.ExecuteNonQueryAsync();
                            }
                        }
                        else
                        {

                        }
                    }
                }
               using (SqlCommand cmd = new SqlCommand("Create_AccountsJournalEntry", con, transaction))
               {
                   cmd.CommandType = CommandType.StoredProcedure;
                   cmd.Parameters.AddWithValue("@InvoiceDocEntry", header.DocEntry);
                   cmd.Parameters.AddWithValue("@Objtype", "ACD");
                   cmd.CommandTimeout = 300;
                   await cmd.ExecuteNonQueryAsync();
               }
                var resp = await tnl.CallNotification("ACD", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                transaction.Commit();
                return Json(new { Success = true, DocEntry = header.DocEntry, Message = "Document saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                transaction?.Rollback();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                transaction?.Dispose();
                if (con != null)
                {
                    await con.CloseAsync();
                    con.Dispose();
                }
            }
        }
        public async Task<IActionResult> DELETEQUEDEPOSIT(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return Json(new { success = false, message = "ID cannot be empty" });
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    await con.OpenAsync();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            // 1?? Get linked Journal Entry
                            string getBaseDocQuery = @"
                        SELECT DocEntry 
                        FROM Accounts_JournalEntry_Head 
                        WHERE BaseObjType = 'ACD' 
                        AND BaseDocEntry = @BaseDocEntry";

                            string baseDocEntry = null;

                            using (SqlCommand cmd = new SqlCommand(getBaseDocQuery, con, transaction))
                            {
                                cmd.CommandTimeout = 300;
                                cmd.Parameters.AddWithValue("@BaseDocEntry", id);

                                using (var rdr = await cmd.ExecuteReaderAsync())
                                {
                                    if (await rdr.ReadAsync())
                                    {
                                        baseDocEntry = rdr["DocEntry"].ToString();
                                    }
                                }
                            }

                            // 2?? Delete Journal Entry if exists
                            if (!string.IsNullOrEmpty(baseDocEntry))
                            {
                                string deleteJournalQuery = @"
                            DELETE FROM Accounts_JournalEntry_Row WHERE DocEntry = @DocEntry;
                            DELETE FROM Accounts_JournalEntry_Head WHERE DocEntry = @DocEntry;";

                                using (SqlCommand cmd1 = new SqlCommand(deleteJournalQuery, con, transaction))
                                {
                                    cmd1.CommandTimeout = 300;
                                    cmd1.Parameters.AddWithValue("@DocEntry", baseDocEntry);
                                    await cmd1.ExecuteNonQueryAsync();
                                }
                            }

                            // 3?? Delete Cheque Deposit
                            string deleteDepositQuery = @"
                            DELETE FROM Accounts_ChequeDeposit_Row WHERE DocEntry = @id;
                            DELETE FROM Accounts_ChequeDeposit_Head WHERE DocEntry = @id;";

                            using (SqlCommand cmd = new SqlCommand(deleteDepositQuery, con, transaction))
                            {
                                cmd.CommandTimeout = 300;
                                cmd.Parameters.AddWithValue("@id", id);
                                await cmd.ExecuteNonQueryAsync();
                            }

                            TransactionNotification tnl = new TransactionNotification();
                            var resp = await tnl.CallNotification("ACD", "D",id, "", con, transaction);
                            if (!resp.Success)
                            {
                                transaction?.Rollback();
                                return StatusCode(500, $"Error From Tn: {resp.Message}");
                            }
                            // ? Commit if everything succeeds
                            transaction.Commit();

                            return Json(new { success = true, message = "Document Deleted Successfully!" });
                        }
                        catch
                        {
                            // ? Rollback if anything fails
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while processing your request." });
            }
        }

        #endregion
        #region ACCOUNT WALLET PAYMENT
        public async Task<IActionResult> CREATEWALLETPAYMENT([FromBody] WACCOUNTSPAYMENT data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype); // keep this sync if PARK is sync
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            SqlConnection con = null;
            TransactionNotification tnl = new TransactionNotification();
            try
            {
                con = new SqlConnection(connectionString);
                await con.OpenAsync();
                transaction = con.BeginTransaction();
                bool isNewAuditDoc = string.IsNullOrEmpty(data.header.DocEntry);

                // Process Header
                var header = data.header;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                header.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                header.AppliedAmount = 0;
                header.BalanceDue = header.PayOnAccAmt;
                await using (var cmd = new SqlCommand(@$"Select DefLedgerId FROm DefaultConfiguration where [Name]='CHEQUEACCOUNT'", con, transaction))
                await using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        header.ChequeLedgerId = reader["DefLedgerId"].ToString();
                    }
                }
                Genrate_Query generator = new Genrate_Query();
                string query;

                if (string.IsNullOrEmpty(header.DocEntry))
                {
                    // New record
                    header.CreatedDate = DateTime.Now;
                    header.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    header.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                    header.DocEntry = null;
                    using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Accounts_Wallet_Payment_Head'", con, transaction))
                    {
                        await using var reader = await cmd.ExecuteReaderAsync();
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }
                    if (header.ChequeAmt == 0)
                    {
                        header.ChequeLedgerId = "";
                    }
                    else if (header.CashAmt == 0)
                    {
                        header.CashLedgerId = "";
                    }
                    else if (header.BankAmt == 0)
                    {
                        header.BankLedgerId = "";
                    }
                    query = generator.GenerateInsertQuery(header, " [Accounts_Wallet_Payment_Head]", "DocEntry");
                }
                else
                {
                    query = generator.GenerateUpdateQuery(header, "[Accounts_Wallet_Payment_Head]", "DocEntry", header.DocEntry, "");
                }

                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                    }
                }

                // Process Lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    using (SqlCommand cmd = new SqlCommand($"DELETE FROM [Accounts_Wallet_Payment_Row] WHERE DocEntry = @DocEntry", con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@DocEntry", header.DocEntry);
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    foreach (var line in data.lines)
                    {
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;

                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;

                        string lineQuery = generator.GenerateInsertQuery(line, "[Accounts_Wallet_Payment_Row]", "ID");

                        using (SqlCommand cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }
                        var res = await tnl.CallNotification("WPAY", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }

                        if (line.BaseObjType == "SR")
                        {
                            string headTable = "Sale_SaleReturn_Head";
                            string rowTable = "Sale_SaleReturn_Row";

                            string updateQuery = $@"
                                    UPDATE {headTable}
                                    SET BalanceDue = @NewBalanceDue,
                                        AppliedAmount = @AppliedAmount
                                    WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.TotalPayment) == 0)
                            {
                                updateQuery += $@"
                                    UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;
                                    UPDATE {rowTable} SET [Status] = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }

                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@NewBalanceDue", line.BalanceDue - line.TotalPayment);
                                cmd.Parameters.AddWithValue("@AppliedAmount", line.TotalPayment);
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                        else if (line.BaseObjType == "SD")
                        {
                            string headTable = "Sale_SaleDelivery_Head";
                            string rowTable = "Sale_SaleDelivery_Row";

                            string updateQuery = $@"
                                    UPDATE {headTable}
                                    SET BalanceDue = @NewBalanceDue,
                                        AppliedAmount = @AppliedAmount
                                    WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.TotalPayment) == 0)
                            {
                                updateQuery += $@"
                                    UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;
                                    UPDATE {rowTable} SET [Status] = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }

                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@NewBalanceDue", (line.BalanceDue - line.TotalPayment)*-1);
                                cmd.Parameters.AddWithValue("@AppliedAmount", (line.TotalPayment) * -1);
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                        else if (line.BaseObjType == "WREC")
                        {
                            string headTable = "Accounts_Wallet_Receipt_Head";
                            string rowTable = "Accounts_Wallet_Receipt_Row";

                            string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.TotalPayment) == 0)
                            {
                                updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }

                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@NewBalanceDue", line.BalanceDue - line.TotalPayment);
                                cmd.Parameters.AddWithValue("@AppliedAmount", line.TotalPayment);
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();

                            }

                        }
                        else if (line.BaseObjType == "WPAY")
                        {
                            string headTable = "Accounts_Wallet_Payment_Head";
                            string rowTable = "Accounts_Wallet_Payment_Row";

                            string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.TotalPayment) == 0)
                            {
                                updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }

                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {

                                cmd.Parameters.AddWithValue("@NewBalanceDue", (line.BalanceDue - line.TotalPayment) * -1);
                                cmd.Parameters.AddWithValue("@AppliedAmount", (line.TotalPayment) * -1);
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();

                            }

                        }
                    }
                }
                string Query = @$"DELETE FROM Accounts_Wallet_JournalEntry_Row
                                WHERE DocEntry IN
                                (
                                    SELECT DocEntry
                                    FROM Accounts_Wallet_JournalEntry_Head
                                    WHERE BaseObjType = 'WPAY'
                                      AND BaseDocEntry = '{header.DocEntry}'
                                );
                                DELETE FROM  Accounts_Wallet_JournalEntry_Head  WHERE BaseObjType = 'WREC'  AND BaseDocEntry = '{header.DocEntry}'";

                using (SqlCommand cmd = new SqlCommand(Query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                }
                string message = "";
                bool success = false;
                // Execute Journal Entry stored procedure
                using (SqlCommand cmd = new SqlCommand("Create_Wallet_PaymentJournalEntry", con, transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@InvoiceDocEntry", header.DocEntry);
                    cmd.Parameters.AddWithValue("@Objtype", "WPAY");
                    cmd.CommandTimeout = 300;

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            success = reader["success"].ToString().ToLower() == "true";
                            message = reader["message"].ToString();
                        }
                    } // ? reader CLOSED here
                }
                if (success)
                {
                    var je = await tnl.CallNotification("WJE", "A", message, "", con, transaction);
                    if (!je.Success)
                    {
                        transaction?.Rollback();
                        return StatusCode(500, $"Error From Tn: {je.Message}");
                    }
                }
                else
                {
                    transaction.Rollback();
                    return StatusCode(500, message);
                }
                // Execute Journal Entry stored procedure
                using (SqlCommand cmd = new SqlCommand("Create_Wallet_PaymentJournalEntry", con, transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@InvoiceDocEntry", header.DocEntry);
                    cmd.Parameters.AddWithValue("@Objtype", "WPAY");
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                }


                var resp = await tnl.CallNotification("WPAY", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "WALLETPAYMENT", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                transaction.Commit();
                return Json(new { Success = true, DocEntry = header.DocEntry, Message = "Document saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                transaction?.Rollback();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                transaction?.Dispose();
                if (con != null)
                {
                    await con.CloseAsync();
                    con.Dispose();
                }
            }
        }
        public async Task<IActionResult> DELETEWALLETPAYMENT([FromBody] ACCOUNTSPAYMENT data)
        {
            if (string.IsNullOrEmpty(data.header.DocEntry))
            {
                return Json(new { success = false, message = "Please Select Valid Document." });
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    await con.OpenAsync();
                    transaction = con.BeginTransaction();
                    TransactionNotification tnl = new TransactionNotification();
                    var resp = await tnl.CallNotification("WPAY", "D",data.header.DocEntry, "", con, transaction);
                    if (!resp.Success)
                    {
                        transaction?.Rollback();
                        return StatusCode(500, $"Error From Tn: {resp.Message}");
                    }
                    string DeleteJe = @"
    DELETE R
    FROM Accounts_Wallet_JournalEntry_Row R
    INNER JOIN Accounts_Wallet_JournalEntry_Head H
        ON R.DocEntry = H.DocEntry
    WHERE H.BaseObjType = 'WPAY'
      AND H.BaseDocEntry = @id;

    DELETE FROM Accounts_Wallet_JournalEntry_Head
    WHERE BaseObjType = 'WPAY'
      AND BaseDocEntry = @id;
";

                    using (SqlCommand cmd = new SqlCommand(DeleteJe, con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@id", data.header.DocEntry);
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    // Delete header and row records
                    string deleteQuery = @"
                            DELETE FROM [Accounts_Wallet_Payment_Row] WHERE DocEntry = @id;
                            DELETE FROM [Accounts_Wallet_Payment_Head] WHERE DocEntry = @id;
                        ";
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        cmd.Parameters.AddWithValue("@id", data.header.DocEntry);
                        await cmd.ExecuteNonQueryAsync();
                    }

                    // Update referenced STI documents if any
                    if (data.lines != null)
                    {
                        foreach (var line in data.lines)
                        {
                            string headTable = "";
                            string rowTable = "";
                            if (line.BaseObjType == "SR")
                            {
                                headTable = "Sale_SaleReturn_Head";
                                rowTable = "Sale_SaleReturn_Row";
                            }
                            else if (line.BaseObjType == "SD")
                            {
                                headTable = "Sale_SaleDelivery_Head";
                                rowTable = "Sale_SaleDelivery_Row";
                            }
                            else if (line.BaseObjType == "WPAY")
                            {
                                headTable = "Accounts_Wallet_Payment_Head";
                                rowTable = "Accounts_Wallet_Payment_Row";
                            }
                            else if (line.BaseObjType == "WREC")
                            {
                                headTable = "Accounts_Wallet_Receipt_Head";
                                rowTable = "Accounts_Wallet_Receipt_Row";
                            }
                            if (headTable != "" && rowTable != "")
                            {
                                decimal oldBalanceDue = 0;
                                decimal oldAppliedAmount = 0;
                                string query = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {headTable} 
                                            WHERE DocEntry = @DocEntry";

                                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                    using (var reader = await cmd.ExecuteReaderAsync())
                                    {
                                        if (await reader.ReadAsync())
                                        {
                                            oldBalanceDue = reader.GetDecimal(0);
                                            oldAppliedAmount = reader.GetDecimal(1);
                                        }
                                    }
                                }
                                // New values after reversing payment
                                decimal newBalanceDue = oldBalanceDue + line.TotalPayment;
                                decimal newAppliedAmount = oldAppliedAmount - line.TotalPayment;
                                if (line.BaseObjType =="SD" || line.BaseObjType == "WPAY")
                                {
                                    newBalanceDue = oldBalanceDue + (line.TotalPayment*-1);
                                    newAppliedAmount = oldAppliedAmount - (line.TotalPayment * -1);
                                }
                                string updateQuery = $@"
                                                UPDATE {headTable}
                                                SET BalanceDue = @NewBalanceDue,
                                                    AppliedAmount = @NewAppliedAmount
                                                WHERE DocEntry = @BaseDocEntry;
                                            ";
                                // If balanceDue > 0 ? Invoice Open
                                if (newBalanceDue > 0 && line.BaseObjType != "WPAY" && line.BaseObjType != "WREC" )
                                {
                                    updateQuery += $@"
                                                    UPDATE {headTable} SET DocStatus = 'O' WHERE DocEntry = @BaseDocEntry;
                                                    UPDATE {rowTable} SET [Status] = 'O' WHERE DocEntry = @BaseDocEntry;
                                                ";
                                }
                                using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@NewBalanceDue", newBalanceDue);
                                    cmd.Parameters.AddWithValue("@NewAppliedAmount", newAppliedAmount);
                                    cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                    await cmd.ExecuteNonQueryAsync();
                                }
                            }
                        }
                    }
                  
                                    await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "WALLETPAYMENT", data.header.DocEntry, "Deleted", User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier), User.FindFirstValue(System.Security.Claims.ClaimTypes.Name));
                transaction.Commit();
                    return Json(new { success = true, message = "Document Deleted Successfully!" });
                }
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                return StatusCode(500, new { success = false, message = "An error occurred while processing your request." });
            }
            finally
            {
                transaction?.Dispose();
            }
        }
        #endregion
        #region ACCOUNT WALLET RECEIPT
        public async Task<IActionResult> WCREATERECEIPT([FromBody] ACCOUNTSWALLETRECEIPT data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype); // Keep sync if PARK is sync
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            SqlConnection con = null;
            TransactionNotification tnl = new TransactionNotification();
            try
            {
                con = new SqlConnection(connectionString);
                await con.OpenAsync();
                transaction = con.BeginTransaction();

                // Process Header
                var header = data.header;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                header.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                header.AppliedAmount = 0;
                header.BalanceDue = (header.PayOnAccAmt * -1);
                await using (var cmd = new SqlCommand(@$"Select DefLedgerId FROm DefaultConfiguration where [Name]='CHEQUEACCOUNT'", con, transaction))
                await using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        header.ChequeLedgerId = reader["DefLedgerId"].ToString();
                    }
                }
                Genrate_Query generator = new Genrate_Query();
                string query;

                if (string.IsNullOrEmpty(header.DocEntry))
                {
                    // New record
                    header.CreatedDate = DateTime.Now;
                    header.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    header.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                    header.DocEntry = null;
                    using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Accounts_Wallet_Receipt_Head'", con, transaction))
                    {
                        await using var reader = await cmd.ExecuteReaderAsync();
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }
                    if (header.ChequeAmt == 0)
                    {
                        header.ChequeLedgerId = "";
                    }
                    else if (header.CashAmt == 0)
                    {
                        header.CashLedgerId = "";
                    }
                    else if (header.BankAmt == 0)
                    {
                        header.BankLedgerId = "";
                    }
                    query = generator.GenerateInsertQuery(header, "[Accounts_Wallet_Receipt_Head]", "DocEntry");
                }
                else
                {
                    query = generator.GenerateUpdateQuery(header, "[Accounts_Wallet_Receipt_Head]", "DocEntry", header.DocEntry, "");
                }

                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                    }
                }


                // Process Lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    using (SqlCommand cmd = new SqlCommand($"DELETE FROM [Accounts_Wallet_Receipt_Row] WHERE DocEntry = @DocEntry", con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@DocEntry", header.DocEntry);
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    foreach (var line in data.lines)
                    {
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;

                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;

                        string lineQuery = generator.GenerateInsertQuery(line, "[Accounts_Wallet_Receipt_Row]", "ID");

                        using (SqlCommand cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }
                        if (line.BaseObjType == "SR")
                        {
                            string headTable = "Sale_SaleReturn_Head";
                            string rowTable = "Sale_SaleReturn_Row";

                            string updateQuery = $@"
                                    UPDATE {headTable}
                                    SET BalanceDue = @NewBalanceDue,
                                        AppliedAmount = @AppliedAmount
                                    WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.TotalPayment) == 0)
                            {
                                updateQuery += $@"
                                    UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;
                                    UPDATE {rowTable} SET [Status] = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }

                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@NewBalanceDue", (line.BalanceDue - line.TotalPayment)*-1) ;
                                cmd.Parameters.AddWithValue("@AppliedAmount", line.TotalPayment);
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                        else if (line.BaseObjType == "SD")
                        {
                            string headTable = "Sale_SaleDelivery_Head";
                            string rowTable = "Sale_SaleDelivery_Row";

                            string updateQuery = $@"
                                    UPDATE {headTable}
                                    SET BalanceDue = @NewBalanceDue,
                                        AppliedAmount = @AppliedAmount
                                    WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.TotalPayment) == 0)
                            {
                                updateQuery += $@"
                                    UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;
                                    UPDATE {rowTable} SET [Status] = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }

                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@NewBalanceDue", line.BalanceDue - line.TotalPayment);
                                cmd.Parameters.AddWithValue("@AppliedAmount", line.TotalPayment);
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                        else if (line.BaseObjType == "WREC")
                        {
                            string headTable = "Accounts_Wallet_Receipt_Head";
                            string rowTable = "Accounts_Wallet_Receipt_Row";

                            string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.TotalPayment) == 0)
                            {
                                updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }

                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@NewBalanceDue", line.BalanceDue - line.TotalPayment);
                                cmd.Parameters.AddWithValue("@AppliedAmount", line.TotalPayment);
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();

                            }

                        }
                        else if (line.BaseObjType == "WPAY")
                        {
                            string headTable = "Accounts_Wallet_Payment_Head";
                            string rowTable = "Accounts_Wallet_Payment_Row";

                            string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.TotalPayment) == 0)
                            {
                                updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }

                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {

                                cmd.Parameters.AddWithValue("@NewBalanceDue", line.BalanceDue - line.TotalPayment);
                                cmd.Parameters.AddWithValue("@AppliedAmount", line.TotalPayment);
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();

                            }

                        }
                        var res = await tnl.CallNotification("WREC", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                    }
                }
                string Query = @$"DELETE FROM Accounts_Wallet_JournalEntry_Row
                                WHERE DocEntry IN
                                (
                                    SELECT DocEntry
                                    FROM Accounts_Wallet_JournalEntry_Head
                                    WHERE BaseObjType = 'WREC'
                                      AND BaseDocEntry = '{header.DocEntry}'
                                );
                                DELETE FROM  Accounts_Wallet_JournalEntry_Head  WHERE BaseObjType = 'WREC'  AND BaseDocEntry = '{header.DocEntry}'";

                using (SqlCommand cmd = new SqlCommand(Query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                }
                // Execute Journal Entry stored procedure
                string message = "";
                bool success = false;
                using (SqlCommand cmd = new SqlCommand("Create_Wallet_PaymentJournalEntry", con, transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@InvoiceDocEntry", header.DocEntry);
                    cmd.Parameters.AddWithValue("@Objtype", "WREC");
                    cmd.CommandTimeout = 300;

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            success = reader["success"].ToString().ToLower() == "true";
                            message = reader["message"].ToString();
                        }
                    } // ? reader CLOSED here
                }
                if (success)
                {
                    var je = await tnl.CallNotification("WJE", "A", message, "", con, transaction);
                    if (!je.Success)
                    {
                        transaction?.Rollback();
                        return StatusCode(500, $"Error From Tn: {je.Message}");
                    }
                }
                else
                {
                    transaction.Rollback();
                    return StatusCode(500, message);
                }

                var resp = await tnl.CallNotification("WREC", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                transaction.Commit();
                return Json(new { Success = true, DocEntry = header.DocEntry, Message = "Document saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                transaction?.Rollback();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                transaction?.Dispose();
                if (con != null)
                {
                    await con.CloseAsync();
                    con.Dispose();
                }
            }
        }
        public async Task<IActionResult> WDELETERECEIPT([FromBody] ACCOUNTSWALLETRECEIPT data)
        {
            if (string.IsNullOrEmpty(data.header.DocEntry))
            {
                return Json(new { success = false, message = "Please Select Valid Document." });
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    await con.OpenAsync();
                    transaction = con.BeginTransaction();
                    TransactionNotification tnl = new TransactionNotification();
                    var resp = await tnl.CallNotification("WREC", "D", data.header.DocEntry, "", con, transaction);
                    if (!resp.Success)
                    {
                        transaction?.Rollback();
                        return StatusCode(500, $"Error From Tn: {resp.Message}");
                    }
                    string DeleteJe = @"
                            DELETE from Accounts_Wallet_JournalEntry_Row where DocEntry =(Select TOP 1 DocEntry FROM Accounts_Wallet_JournalEntry_Head where BaseObjType='WREC' AND BaseDocEntry =@id);
                            DELETE from Accounts_Wallet_JournalEntry_Head where BaseObjType='WREC' AND BaseDocEntry = @id;
                        ";

                    using (SqlCommand cmd = new SqlCommand(DeleteJe, con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@id", data.header.DocEntry);
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }
                    // Delete header and row records
                    string deleteQuery = @"
                            DELETE FROM [Accounts_Wallet_Receipt_Row] WHERE DocEntry = @id;
                            DELETE FROM [Accounts_Wallet_Receipt_Head] WHERE DocEntry = @id;
                        ";
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        cmd.Parameters.AddWithValue("@id", data.header.DocEntry);
                        await cmd.ExecuteNonQueryAsync();
                    }

                    // Update referenced STI documents if any
                    if (data.lines != null)
                    {
                        foreach (var line in data.lines)
                        {
                            string headTable = "";
                            string rowTable = "";
                            if (line.BaseObjType == "SR")
                            {
                                headTable = "Sale_SaleReturn_Head";
                                rowTable = "Sale_SaleReturn_Row";
                            }
                            else if (line.BaseObjType == "SD")
                            {
                                headTable = "Sale_SaleDelivery_Head";
                                rowTable = "Sale_SaleDelivery_Row";
                            }
                            else if (line.BaseObjType == "WPAY")
                            {
                                headTable = "Accounts_Wallet_Payment_Head";
                                rowTable = "Accounts_Wallet_Payment_Row";
                            }
                            else if (line.BaseObjType == "WREC")
                            {
                                headTable = "Accounts_Wallet_Receipt_Head";
                                rowTable = "Accounts_Wallet_Receipt_Row";
                            }
                            if (headTable != "" && rowTable != "")
                            {
                                decimal oldBalanceDue = 0;
                                decimal oldAppliedAmount = 0;
                                string query = @$"
                                                SELECT BalanceDue, AppliedAmount 
                                                FROM {headTable} 
                                                WHERE DocEntry = @DocEntry";

                                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                    using (var reader = await cmd.ExecuteReaderAsync())
                                    {
                                        if (await reader.ReadAsync())
                                        {
                                            oldBalanceDue = reader.GetDecimal(0);
                                            oldAppliedAmount = reader.GetDecimal(1);
                                        }
                                    }
                                }
                                // New values after reversing payment
                                decimal newAppliedAmount = oldAppliedAmount - line.TotalPayment;
                                decimal newBalanceDue = oldBalanceDue + (line.TotalPayment*-1);
                                if (line.BaseObjType =="SR")
                                {
                                   newBalanceDue = oldBalanceDue + (line.TotalPayment*-1);
                                }
                                else
                                {
                                   newBalanceDue = oldBalanceDue + line.TotalPayment;
                                }
                                    string updateQuery = $@"
                                                    UPDATE {headTable}
                                                    SET BalanceDue = @NewBalanceDue,
                                                        AppliedAmount = @NewAppliedAmount
                                                    WHERE DocEntry = @BaseDocEntry;
                                                ";
                                // If balanceDue > 0 ? Invoice Open
                                if (newBalanceDue > 0 && line.BaseObjType != "WPAY"&& line.BaseObjType != "WREC")
                                {
                                    updateQuery += $@"
                                                        UPDATE {headTable} SET DocStatus = 'O' WHERE DocEntry = @BaseDocEntry;
                                                        UPDATE {rowTable} SET [Status] = 'O' WHERE DocEntry = @BaseDocEntry;
                                                    ";
                                }
                                using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@NewBalanceDue", newBalanceDue);
                                    cmd.Parameters.AddWithValue("@NewAppliedAmount", newAppliedAmount);
                                    cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                    await cmd.ExecuteNonQueryAsync();
                                }

                            }
                        }
                    }
                  
                    transaction.Commit();
                    return Json(new { success = true, message = "Document Deleted Successfully!" });
                }
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                // Optionally log exception here
                return StatusCode(500, new { success = false, message = "An error occurred while processing your request." });
            }
            finally
            {
                transaction?.Dispose();
            }
        }
        #endregion
        #region WALLTE JOURNAL ENTRY
        public async Task<IActionResult> WCREATEJE([FromBody] JOURNALENTRY data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype); // keep sync if PARK is sync
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            SqlConnection con = null;
            TransactionNotification tnl = new TransactionNotification();
            try
            {
                con = new SqlConnection(connectionString);
                await con.OpenAsync();
                transaction = con.BeginTransaction();

                // Process Header
                var header = data.header;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                header.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                Genrate_Query generator = new Genrate_Query();
                string query;

                if (string.IsNullOrEmpty(header.DocEntry))
                {
                    // New record
                    header.CreatedDate = DateTime.Now;
                    header.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    header.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                    header.DocEntry = null;
                    using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Accounts_Wallet_JournalEntry_Head'", con, transaction))
                    {
                        await using var reader = await cmd.ExecuteReaderAsync();
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }
                    query = generator.GenerateInsertQuery(header, "[Accounts_Wallet_JournalEntry_Head]", "DocEntry");
                }
                else
                {
                    query = generator.GenerateUpdateQuery(header, "[Accounts_Wallet_JournalEntry_Head]", "DocEntry", header.DocEntry, "");
                }

                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                    }
                }

                // Process Lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    using (SqlCommand cmd = new SqlCommand($"DELETE FROM [Accounts_Wallet_JournalEntry_Row] WHERE DocEntry = @DocEntry", con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@DocEntry", header.DocEntry);
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    foreach (var line in data.lines)
                    {
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;

                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;

                        string lineQuery = generator.GenerateInsertQuery(line, "[Accounts_Wallet_JournalEntry_Row]", "ID");

                        using (SqlCommand cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }
                        var res = await tnl.CallNotification("WJE", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                    }
                }
               
                transaction.Commit();
                return Json(new { Success = true, DocEntry = header.DocEntry, Message = "Document saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                transaction?.Rollback();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                transaction?.Dispose();
                if (con != null)
                {
                    await con.CloseAsync();
                    con.Dispose();
                }
            }
        }
        public async Task<IActionResult> WDELETEJE(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return Json(new { success = false, message = "ID cannot be empty" });
            }
            string connectionString = _configuration.GetConnectionString("ErpConnection");

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    await con.OpenAsync();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        TransactionNotification tnl = new TransactionNotification();
                        var resp = await tnl.CallNotification("WJE", "D", id, "", con, transaction);
                        if (!resp.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn: {resp.Message}");
                        }
                        try
                        {
                            string query = @"
                        DELETE FROM [Accounts_Wallet_JournalEntry_Row] WHERE DocEntry = @id;
                        DELETE FROM [Accounts_Wallet_JournalEntry_Head] WHERE DocEntry = @id;
                    ";

                            using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                            {
                                cmd.CommandTimeout = 300;
                                cmd.Parameters.AddWithValue("@id", id);

                                await cmd.ExecuteNonQueryAsync();
                            }
                          
                            // Commit if everything succeeds
                            transaction.Commit();

                            return Json(new { success = true, message = "Document Deleted Successfully!" });
                        }
                        catch (Exception)
                        {
                            // Rollback if error occurs
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception)
            {
                return StatusCode(500, new { success = false, message = "An error occurred while deleting the document." });
            }
        }
        #endregion
        #region ACCOUNT RECONCILITION
        public async Task<IActionResult> CREATERECONCILITION([FromBody] ACCOUNTSRECONCILITION data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype); // keep this sync if PARK is sync
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
                SqlTransaction transaction = null;
            SqlConnection con = null;
            try
            {
                con = new SqlConnection(connectionString);
                await con.OpenAsync();
                transaction = con.BeginTransaction();
                bool isNewAuditDoc = string.IsNullOrEmpty(data.header.DocEntry);
                TransactionNotification tnl = new TransactionNotification();
                // Process Header
                var header = data.header;
         
                header.UpdatedDate = DateTime.Now;
                header.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                header.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
               
                Genrate_Query generator = new Genrate_Query();
                string query;

                if (string.IsNullOrEmpty(header.DocEntry))
                {
                    // New record
                    header.CreatedDate = DateTime.Now;
                    header.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    header.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                    header.DocEntry = null;
                    using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Accounts_Reconciliation_Head'", con, transaction))
                    {
                        await using var reader = await cmd.ExecuteReaderAsync();
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }
                    query = generator.GenerateInsertQuery(header, " [Accounts_Reconciliation_Head]", "DocEntry");
                }
                else
                {
                    query = generator.GenerateUpdateQuery(header, "[Accounts_Reconciliation_Head]", "DocEntry", header.DocEntry, "");
                }

                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                    }
                }

                // Process Lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    using (SqlCommand cmd = new SqlCommand($"DELETE FROM [Accounts_Reconciliation_Row] WHERE DocEntry = @DocEntry", con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@DocEntry", header.DocEntry);
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    foreach (var line in data.lines)
                    {
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;

                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;

                        string lineQuery = generator.GenerateInsertQuery(line, "[Accounts_Reconciliation_Row]", "ID");

                        using (SqlCommand cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }

                        if (line.BaseObjType == "STI")
                        {
                            string headTable = "Sale_SalesTaxInvoice_Head";
                            string rowTable = "Sale_SalesTaxInvoice_Row";

                            string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.AmtToReco) == 0)
                            {
                                updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;
                                UPDATE {rowTable} SET [Status] = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }
                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {headTable} 
                                            WHERE DocEntry = @DocEntry";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }
                            decimal newAppliedAmount = oldAppliedAmount + line.AmtToReco;
                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {

                                cmd.Parameters.AddWithValue("@NewBalanceDue", line.BalanceDue - line.AmtToReco);
                                cmd.Parameters.AddWithValue("@AppliedAmount", newAppliedAmount);
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                        if (line.BaseObjType == "PDN")
                        {
                            string headTable = "Purchase_PurchaseDebitNote_Head";
                            string rowTable = "Purchase_PurchaseDebitNote_Row";

                            string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.AmtToReco) == 0)
                            {
                                updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;
                                UPDATE {rowTable} SET [Status] = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }
                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {headTable} 
                                            WHERE DocEntry = @DocEntry";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }
                            decimal newAppliedAmount = oldAppliedAmount + line.AmtToReco;
                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {

                                cmd.Parameters.AddWithValue("@NewBalanceDue", line.BalanceDue - line.AmtToReco);
                                cmd.Parameters.AddWithValue("@AppliedAmount", newAppliedAmount);
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();

                            }

                        }
                        if (line.BaseObjType == "PI")
                        {
                            string headTable = "Purchase_PurchaseInvoiceHead";
                            string rowTable = "Purchase_PurchaseInvoiceRow";

                            string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.AmtToReco) == 0)
                            {
                                updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;
                                UPDATE {rowTable} SET [Status] = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }

                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {headTable} 
                                            WHERE DocEntry = @DocEntry";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }
                            decimal newAppliedAmount = oldAppliedAmount + Math.Abs(line.AmtToReco);
                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@NewBalanceDue", Math.Abs(line.BalanceDue - line.AmtToReco));
                                cmd.Parameters.AddWithValue("@AppliedAmount", Math.Abs(newAppliedAmount));
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();

                            }

                        }
                        if (line.BaseObjType == "SCN")
                        {
                            string headTable = "Sale_SaleCreditNote_Head";
                            string rowTable = "Sale_SaleCreditNote_Row";

                            string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.AmtToReco) == 0)
                            {
                                updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;
                                UPDATE {rowTable} SET [Status] = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }
                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {headTable} 
                                            WHERE DocEntry = @DocEntry";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }
                            decimal newAppliedAmount = oldAppliedAmount + Math.Abs(line.AmtToReco);
                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {

                                cmd.Parameters.AddWithValue("@NewBalanceDue", Math.Abs(line.BalanceDue - line.AmtToReco));
                                cmd.Parameters.AddWithValue("@AppliedAmount", Math.Abs(newAppliedAmount));
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();

                            }

                        }
                        else if (line.BaseObjType == "LOB")
                        {
                            string headTable = "Account_LedgerOpeningBalance_Head";
                            string rowTable = "Account_LedgerOpeningBalance_Row";

                            string updateQuery = $@"
                                UPDATE {rowTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = (
                                    SELECT TOP 1 DocEntry 
                                    FROM {rowTable}
                                    WHERE DocEntry = @BaseDocEntry
                                    ORDER BY DocEntry
                                ) AND LedgerID ='{header.LedgerID}';";
                            updateQuery += $@"UPDATE {headTable} SET [DELFLAG] = 'C' WHERE DocEntry = @BaseDocEntry;";
                            //if ((line.BalanceDue - line.TotalPayment) == 0)
                            //{
                            //    updateQuery += $@"
                            //    UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;
                            //    UPDATE {rowTable} SET [Status] = 'C' WHERE DocEntry = @BaseDocEntry;";
                            //}
                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {rowTable} 
                                            WHERE DocEntry = @DocEntry  AND [LedgerID] ='{data.header.LedgerID}'";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }

                            decimal newAppliedAmount = oldAppliedAmount + line.AmtToReco;
                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@NewBalanceDue", line.BalanceDue - line.AmtToReco);
                                cmd.Parameters.AddWithValue("@AppliedAmount", newAppliedAmount);
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                        else if (line.BaseObjType == "MJE")
                        {
                            string headTable = "[Accounts_ManualJournalEntry_Head]";
                            string rowTable = "[Accounts_ManualJournalEntry_Row]";

                            string updateQuery = $@"
                                UPDATE {rowTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = (
                                    SELECT TOP 1 DocEntry 
                                    FROM {rowTable}
                                    WHERE DocEntry = @BaseDocEntry
                                    ORDER BY DocEntry
                                ) AND LedgerID ='{header.LedgerID}';";

                            updateQuery += $@"UPDATE {headTable} SET [DELFLAG] = 'C' WHERE DocEntry = @BaseDocEntry;";

                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {rowTable} 
                                            WHERE DocEntry = @DocEntry  AND [LedgerID] ='{data.header.LedgerID}'";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }
                            decimal newAppliedAmount = oldAppliedAmount + line.AmtToReco;

                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@NewBalanceDue", line.BalanceDue - line.AmtToReco);
                                cmd.Parameters.AddWithValue("@AppliedAmount", newAppliedAmount);
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                        else if (line.BaseObjType == "REC")
                        {
                            string headTable = "Accounts_Receipt_Head";
                            string rowTable = "Accounts_Receipt_Row";

                            string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.AmtToReco) == 0)
                            {
                                updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }
                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {headTable} 
                                            WHERE DocEntry = @DocEntry";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }
                            decimal newAppliedAmount = oldAppliedAmount + Math.Abs(line.AmtToReco);
                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@NewBalanceDue", Math.Abs(line.BalanceDue - line.AmtToReco));
                                cmd.Parameters.AddWithValue("@AppliedAmount", Math.Abs(newAppliedAmount));
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();

                            }

                        }
                        else if (line.BaseObjType == "PAY")
                        {
                            string headTable = "Accounts_Payment_Head";
                            string rowTable = "Accounts_Payment_Row";

                            string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                            if ((line.BalanceDue - line.AmtToReco) == 0)
                            {
                                updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;";
                            }
                            decimal oldBalanceDue = 0;
                            decimal oldAppliedAmount = 0;
                            string query1 = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {headTable} 
                                            WHERE DocEntry = @DocEntry";

                            using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                using (var reader = await cmd.ExecuteReaderAsync())
                                {
                                    if (await reader.ReadAsync())
                                    {
                                        oldBalanceDue = reader.GetDecimal(0);
                                        oldAppliedAmount = reader.GetDecimal(1);
                                    }
                                }
                            }
                            decimal newAppliedAmount = oldAppliedAmount + line.AmtToReco;
                            using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                            {

                                cmd.Parameters.AddWithValue("@NewBalanceDue", line.BalanceDue - line.AmtToReco);
                                cmd.Parameters.AddWithValue("@AppliedAmount", newAppliedAmount);
                                cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                cmd.CommandTimeout = 300;
                                await cmd.ExecuteNonQueryAsync();

                            }

                        }
                        var res = await tnl.CallNotification("PAY", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                    }
                }
                var resp = await tnl.CallNotification("ARCO", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "RECONCILITION", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                transaction.Commit();
                return Json(new { Success = true, DocEntry = header.DocEntry, Message = "Document saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                transaction?.Rollback();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                transaction?.Dispose();
                if (con != null)
                {
                    await con.CloseAsync();
                    con.Dispose();
                }
            }
        }
        public async Task<IActionResult> DELETERECONCILITION([FromBody] ACCOUNTSRECONCILITION data)
        {
            if (string.IsNullOrEmpty(data.header.DocEntry))
            {
                return Json(new { success = false, message = "Please Select Valid Document." });
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    await con.OpenAsync();
                    transaction = con.BeginTransaction();

                    TransactionNotification tnl = new TransactionNotification();
                    var resp = await tnl.CallNotification("ARCO", "D", data.header.DocEntry, "", con, transaction);
                    if (!resp.Success)
                    {
                        transaction?.Rollback();
                        return StatusCode(500, $"Error From Tn: {resp.Message}");
                    }
                    // Delete header and row records
                    string deleteQuery = @"
                            DELETE FROM [Accounts_Reconciliation_Row] WHERE DocEntry = @id;
                            DELETE FROM [Accounts_Reconciliation_Head] WHERE DocEntry = @id;
                        ";
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        cmd.Parameters.AddWithValue("@id", data.header.DocEntry);
                        await cmd.ExecuteNonQueryAsync();
                    }

                    // Update referenced STI documents if any
                    if (data.lines != null)
                    {
                        foreach (var line in data.lines)
                        {
                            string headTable = "";
                            string rowTable = "";
                            if (line.BaseObjType == "STI")
                            {
                                headTable = "Sale_SalesTaxInvoice_Head";
                                rowTable = "Sale_SalesTaxInvoice_Row";
                            }
                            else if (line.BaseObjType == "PDN")
                            {
                                headTable = "Purchase_PurchaseDebitNote_Head";
                                rowTable = "Purchase_PurchaseDebitNote_Row";
                            }
                            else if (line.BaseObjType == "PI")
                            {
                                headTable = "Purchase_PurchaseInvoiceHead";
                                rowTable = "Purchase_PurchaseInvoiceRow";
                            }
                            else if (line.BaseObjType == "SCN")
                            {
                                headTable = "Sale_SaleCreditNote_Head";
                                rowTable = "Sale_SaleCreditNote_Row";
                            }
                            else if (line.BaseObjType == "LOB")
                            {
                                headTable = "Account_LedgerOpeningBalance_Head";
                                rowTable = "Account_LedgerOpeningBalance_Row";
                            }
                            else if (line.BaseObjType == "MJE")
                            {
                                headTable = "Accounts_ManualJournalEntry_Head";
                                rowTable = "Accounts_ManualJournalEntry_Row";
                            }
                            else if (line.BaseObjType == "PAY")
                            {
                                headTable = "Accounts_Payment_Head";
                                rowTable = "Accounts_Payment_Row";
                            }
                            else if (line.BaseObjType == "REC")
                            {
                                headTable = "Accounts_Receipt_Head";
                                rowTable = "Accounts_Receipt_Row";
                            }
                            if (headTable != "" && rowTable != "")
                            {
                                decimal oldBalanceDue = 0;
                                decimal oldAppliedAmount = 0;
                                string query = @$"";
                                if (line.BaseObjType != "MJE" && line.BaseObjType != "LOB")
                                {
                                    query = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {headTable} 
                                            WHERE DocEntry = @DocEntry";
                                }
                                else if (line.BaseObjType == "MJE" || line.BaseObjType == "LOB")
                                {
                                    query = @$"
                                            SELECT BalanceDue, AppliedAmount 
                                            FROM {rowTable} 
                                            WHERE DocEntry = @DocEntry AND [LedgerID] ='{data.header.LedgerID}'";
                                }

                                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@DocEntry", line.BaseDocEntry);

                                    using (var reader = await cmd.ExecuteReaderAsync())
                                    {
                                        if (await reader.ReadAsync())
                                        {
                                            oldBalanceDue = reader.GetDecimal(0);
                                            oldAppliedAmount = reader.GetDecimal(1);
                                        }
                                    }
                                }
                                // New values after reversing payment
                                decimal newBalanceDue = oldBalanceDue + line.AmtToReco;
                                decimal newAppliedAmount = oldAppliedAmount - line.AmtToReco;

                                if (line.BaseObjType == "SCN" || line.BaseObjType == "PI" || line.BaseObjType == "REC")
                                {
                                    newBalanceDue = oldBalanceDue + Math.Abs(line.AmtToReco);
                                    newAppliedAmount = oldAppliedAmount - Math.Abs(line.AmtToReco);
                                }
                                string updateQuery = $@"";
                                if (line.BaseObjType != "MJE" && line.BaseObjType != "LOB")
                                {

                                    updateQuery = $@" UPDATE {headTable}
                                                SET BalanceDue = @NewBalanceDue,
                                                    AppliedAmount = @NewAppliedAmount
                                                WHERE DocEntry = @BaseDocEntry;
                                            ";
                                }
                                else if (line.BaseObjType == "MJE" || line.BaseObjType == "LOB")
                                {
                                    updateQuery = $@" UPDATE {rowTable}
                                                SET BalanceDue = @NewBalanceDue,
                                                    AppliedAmount = @NewAppliedAmount
                                                WHERE DocEntry = @BaseDocEntry AND [LedgerID] ='{data.header.LedgerID}' ;
                                            ";
                                }
                                // If balanceDue > 0 ? Invoice Open
                                if (Math.Abs(newBalanceDue) > 0 && line.BaseObjType != "MJE" && line.BaseObjType != "LOB" && line.BaseObjType != "PAY" && line.BaseObjType != "REC")
                                {
                                    updateQuery += $@"
                                                        UPDATE {headTable} SET DocStatus = 'O' WHERE DocEntry = @BaseDocEntry;
                                                        UPDATE {rowTable} SET [Status] = 'O' WHERE DocEntry = @BaseDocEntry;
                                                    ";
                                }
                                else if (Math.Abs(newBalanceDue) > 0 && line.BaseObjType == "LOB" || line.BaseObjType == "MJE")
                                {
                                    updateQuery += $@" UPDATE {headTable} SET DELFLAG = 'O' WHERE DocEntry = @BaseDocEntry; ";
                                }
                                else if (Math.Abs(newBalanceDue) > 0 && line.BaseObjType == "PAY" || line.BaseObjType == "REC")
                                {
                                    updateQuery += $@" UPDATE {headTable} SET DocStatus = 'O' WHERE DocEntry = @BaseDocEntry; ";
                                }
                                using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@NewBalanceDue", newBalanceDue);
                                    cmd.Parameters.AddWithValue("@NewAppliedAmount", newAppliedAmount);
                                    cmd.Parameters.AddWithValue("@BaseDocEntry", line.BaseDocEntry);
                                    await cmd.ExecuteNonQueryAsync();
                                }

                            }
                        }
                    }
                                    await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "RECONCILITION", data.header.DocEntry, "Deleted", User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier), User.FindFirstValue(System.Security.Claims.ClaimTypes.Name));
                transaction.Commit();
                    return Json(new { success = true, message = "Document Deleted Successfully!" });
                }
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                // Optionally log exception here
                return StatusCode(500, new { success = false, message = "An error occurred while processing your request." });
            }
            finally
            {
                transaction?.Dispose();
            }
        }
        #endregion
        #region ACCOUNT BANK RECONCILITION
        public async Task<IActionResult> CREATEBANKRECONCILITION([FromBody] ACCOUNTSBANKRECONCILITION data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype); // keep this sync if PARK is sync
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            SqlConnection con = null;
            try
            {
                con = new SqlConnection(connectionString);
                await con.OpenAsync();
                transaction = con.BeginTransaction();
                bool isNewAuditDoc = string.IsNullOrEmpty(data.header.DocEntry);
                TransactionNotification tnl = new TransactionNotification();
                // Process Header
                var header = data.header;

                header.UpdatedDate = DateTime.Now;
                header.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                header.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                Genrate_Query generator = new Genrate_Query();
                string query;

                if (string.IsNullOrEmpty(header.DocEntry))
                {
                    // New record
                    header.CreatedDate = DateTime.Now;
                    header.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    header.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                    header.DocEntry = null;
                    using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Accounts_BankReconciliation_Head'", con, transaction))
                    {
                        await using var reader = await cmd.ExecuteReaderAsync();
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }
                    query = generator.GenerateInsertQuery(header, " [Accounts_BankReconciliation_Head]", "DocEntry");
                }
                else
                {
                    query = generator.GenerateUpdateQuery(header, "[Accounts_BankReconciliation_Head]", "DocEntry", header.DocEntry, "");
                }

                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                    }
                }

                // Process Lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    using (SqlCommand cmd = new SqlCommand($"DELETE FROM [Accounts_BankReconciliation_Row] WHERE DocEntry = @DocEntry", con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@DocEntry", header.DocEntry);
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    foreach (var line in data.lines)
                    {
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;

                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;

                        string lineQuery = generator.GenerateInsertQuery(line, "[Accounts_BankReconciliation_Row]", "ID");

                        using (SqlCommand cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }
                    }
                }
                var resp = await tnl.CallNotification("ABRCO", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "BANKRECONCILITION", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                transaction.Commit();
                return Json(new { Success = true, DocEntry = header.DocEntry, Message = "Document saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                transaction?.Rollback();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                transaction?.Dispose();
                if (con != null)
                {
                    await con.CloseAsync();
                    con.Dispose();
                }
            }
        }
        public async Task<IActionResult> DELETEBANKRECONCILITION([FromBody] ACCOUNTSBANKRECONCILITION data)
        {
            if (string.IsNullOrEmpty(data.header.DocEntry))
            {
                return Json(new { success = false, message = "Please Select Valid Document." });
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    await con.OpenAsync();
                    transaction = con.BeginTransaction();
                    TransactionNotification tnl = new TransactionNotification();
                    var resp = await tnl.CallNotification("ABRCO", "D", data.header.DocEntry, "", con, transaction);
                    if (!resp.Success)
                    {
                        transaction?.Rollback();
                        return StatusCode(500, $"Error From Tn: {resp.Message}");
                    }
                    // Delete header and row records
                    string deleteQuery = @"
                            DELETE FROM [Accounts_BankReconciliation_Row] WHERE DocEntry = @id;
                            DELETE FROM [Accounts_BankReconciliation_Head] WHERE DocEntry = @id;
                        ";
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        cmd.Parameters.AddWithValue("@id", data.header.DocEntry);
                        await cmd.ExecuteNonQueryAsync();
                    }
                                    await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "BANKRECONCILITION", data.header.DocEntry, "Deleted", User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier), User.FindFirstValue(System.Security.Claims.ClaimTypes.Name));
                transaction.Commit();
                    return Json(new { success = true, message = "Document Deleted Successfully!" });
                }
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                // Optionally log exception here
                return StatusCode(500, new { success = false, message = "An error occurred while processing your request." });
            }
            finally
            {
                transaction?.Dispose();
            }
        }
        #endregion
        #region ACCOUNT SATEMENT RECONCILITION
        public async Task<IActionResult> CREATESATEMENTRECONCILITION([FromBody] ACCOUNTSSATEMENTRECONCILITION data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype); // keep this sync if PARK is sync
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            SqlConnection con = null;
            try
            {
                con = new SqlConnection(connectionString);
                await con.OpenAsync();
                transaction = con.BeginTransaction();
                bool isNewAuditDoc = string.IsNullOrEmpty(data.header.DocEntry);
                TransactionNotification tnl = new TransactionNotification();
                // Process Header
                var header = data.header;

                header.UpdatedDate = DateTime.Now;
                header.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                header.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                Genrate_Query generator = new Genrate_Query();
                string query;

                if (string.IsNullOrEmpty(header.DocEntry))
                {
                    // New record
                    header.CreatedDate = DateTime.Now;
                    header.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    header.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                    header.DocEntry = null;
                    using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Accounts_StatementReconciliation_Head'", con, transaction))
                    {
                        await using var reader = await cmd.ExecuteReaderAsync();
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }
                    query = generator.GenerateInsertQuery(header, " [Accounts_StatementReconciliation_Head]", "DocEntry");
                }
                else
                {
                    query = generator.GenerateUpdateQuery(header, "[Accounts_StatementReconciliation_Head]", "DocEntry", header.DocEntry, "");
                }

                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                    }
                }

                // Process Lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    using (SqlCommand cmd = new SqlCommand($"DELETE FROM [Accounts_StatementReconciliation_Row] WHERE DocEntry = @DocEntry", con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@DocEntry", header.DocEntry);
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    foreach (var line in data.lines)
                    {
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;

                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;

                        string lineQuery = generator.GenerateInsertQuery(line, "[Accounts_StatementReconciliation_Row]", "ID");

                        using (SqlCommand cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }
                    }
                }
                var resp = await tnl.CallNotification("ASRCO", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "SATEMENTRECONCILITION", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                transaction.Commit();
                return Json(new { Success = true, DocEntry = header.DocEntry, Message = "Document saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                transaction?.Rollback();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                transaction?.Dispose();
                if (con != null)
                {
                    await con.CloseAsync();
                    con.Dispose();
                }
            }
        }
        public async Task<IActionResult> DELETESATEMENTRECONCILITION([FromBody] ACCOUNTSSATEMENTRECONCILITION data)
        {
            if (string.IsNullOrEmpty(data.header.DocEntry))
            {
                return Json(new { success = false, message = "Please Select Valid Document." });
            }
           
            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            TransactionNotification tnl = new TransactionNotification();
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    await con.OpenAsync();
                    var resp = await tnl.CallNotification("ASRCO", "D", data.header.DocEntry, "", con, transaction);
                    if (!resp.Success)
                    {
                        transaction?.Rollback();
                        return StatusCode(500, $"Error From Tn: {resp.Message}");
                    }
                    transaction = con.BeginTransaction();
                   
                    // Delete header and row records
                    string deleteQuery = @"
                            DELETE FROM [Accounts_StatementReconciliation_Row] WHERE DocEntry = @id;
                            DELETE FROM [Accounts_StatementReconciliation_Head] WHERE DocEntry = @id;
                        ";
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        cmd.Parameters.AddWithValue("@id", data.header.DocEntry);
                        await cmd.ExecuteNonQueryAsync();
                    }
                                    await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "SATEMENTRECONCILITION", data.header.DocEntry, "Deleted", User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier), User.FindFirstValue(System.Security.Claims.ClaimTypes.Name));
                transaction.Commit();
                    return Json(new { success = true, message = "Document Deleted Successfully!" });
                }
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                // Optionally log exception here
                return StatusCode(500, new { success = false, message = "An error occurred while processing your request." });
            }
            finally
            {
                transaction?.Dispose();
            }
        }
        #endregion
        #region PARK DOC
        public async Task<IActionResult> PARK([FromBody] dynamic data, string OBJType)
        {
            string connectionString = _configuration.GetConnectionString("ErpConnection");

            try
            {
                ParkDoc generator = new ParkDoc();
                var parkData = new Park
                {
                    OBJType = OBJType,
                    DocEntry = null,
                    CreatedDate = DateTime.Now,
                    CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                    CretedByUName = User.FindFirstValue(ClaimTypes.Name),
                    Payload = JsonSerializer.Serialize(data),
                    RefNo = data.header.RefNo,
                    DocumentDate = DateTime.Now
                };

                // Wrap synchronous operation in Task.Run for async behavior
                var result = await Task.Run(() => generator.ParKDocument(parkData, connectionString));

                return Json(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        #endregion
    }
}



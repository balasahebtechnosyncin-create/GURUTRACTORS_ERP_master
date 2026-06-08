using Microsoft.AspNetCore.Mvc;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Security.Claims;
using System.Text.Json;
using TECHNOSYNCERP.Models;
using TECHNOSYNCERP.Services;

namespace TECHNOSYNCERP.Controllers
{
    public class InventoryController : Controller
    {
        private readonly IConfiguration _configuration;
        public InventoryController(ILogger<InventoryController> logger, IConfiguration configuration)
        {
            _configuration = configuration;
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
        public async Task<IActionResult> OpeningBalance()
        {
            if (User.FindFirstValue(ClaimTypes.NameIdentifier) != "")
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("IOB");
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
        public async Task<IActionResult> GoodsReceipt()
        {

            if (User.FindFirstValue(ClaimTypes.NameIdentifier) != "")
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("GR");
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
        public async Task<IActionResult> GoodsIssue()
        {
            if (User.FindFirstValue(ClaimTypes.NameIdentifier) != "")
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("GI");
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
        public async Task<IActionResult> MaterialIn()
        {
            if (User.FindFirstValue(ClaimTypes.NameIdentifier) != "")
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("MI");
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
        public async Task<IActionResult> MaterialOut()
        {
            if (User.FindFirstValue(ClaimTypes.NameIdentifier) != "")
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("MO");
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
        public async Task<IActionResult> PriceList()
        {
            if (User.FindFirstValue(ClaimTypes.NameIdentifier) != "")
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("IPL");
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
        public async Task<IActionResult> InventoryTransfer()
        {
            if (User.FindFirstValue(ClaimTypes.NameIdentifier) != "")
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("IIT");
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
        public async Task<IActionResult> InventoryRequest()
        {
            if (User.FindFirstValue(ClaimTypes.NameIdentifier) != "")
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("IREQ");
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
        public async Task<IActionResult> InventoryCounting()
        {
            if (User.FindFirstValue(ClaimTypes.NameIdentifier) != "")
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("IIC");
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
        public async Task<IActionResult> InventoryPosting()
        {
            if (User.FindFirstValue(ClaimTypes.NameIdentifier) != "")
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("IIP");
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
        public async Task<IActionResult> InventoryAssignment()
        {
            if (User.FindFirstValue(ClaimTypes.NameIdentifier) != "")
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("IIA");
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
        public async Task<IActionResult> QrcodePrint()
        {
            if (User.FindFirstValue(ClaimTypes.NameIdentifier) != "")
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("IQP");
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
        public async Task<IActionResult> InventoryRequestIn()
        {
            if (User.FindFirstValue(ClaimTypes.NameIdentifier) != "")
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("IRI");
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
        public async Task<IActionResult> InventoryRequestOut()
        {
            if (User.FindFirstValue(ClaimTypes.NameIdentifier) != "")
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("IRO");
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
        public async Task<IActionResult> GETWHSDROPDOWN()
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var resultList = new List<Dictionary<string, string>>();
            string query = @"Select ID,WhsCode,WhsName ,(Select ISNULL(SUM(Quantity),0) from [Inventory_Stock]  where  WhsID=T0.ID)as StockInWhs FROM WhsMaster T0 Where T0.Locked ='N'";

            try
            {
                await using (var con = new SqlConnection(connStr))
                {
                    await con.OpenAsync();

                    await using (var cmd = new SqlCommand(query, con))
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

                return Json(resultList);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        public async Task<IActionResult> GETEMPLOYEEDROPDOWN()
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var resultList = new List<Dictionary<string, string>>();
            string query = @"SELECT * FROM [Master_EmployeeMaster] T0 WHERE IsActive ='A'";

            try
            {
                await using (var con = new SqlConnection(connStr))
                {
                    await con.OpenAsync();

                    await using (var cmd = new SqlCommand(query, con))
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

                return Json(resultList);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        public async Task<IActionResult> GETINVREQDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = @$"EXEC GET_NextDocNumber '{id}', 'Inventory_Request_Head'";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETINVREQINDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = @$"EXEC GET_NextDocNumber '{id}', 'Inventory_RequestIn_Head'";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETINVREQOUTDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = @$"EXEC GET_NextDocNumber '{id}', 'Inventory_RequestOut_Head'";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETINVTRANSFERDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = @$"EXEC GET_NextDocNumber '{id}', 'Inventory_Transfer_Head'";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETINVCOUNTINGDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = @$"EXEC GET_NextDocNumber '{id}', 'Inventory_Counting_Head'";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETINVPOSTINGDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = @$"EXEC GET_NextDocNumber '{id}', 'Inventory_Posting_Head'";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETOPENFYEAR()
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = @"EXEC GET_FYYEAR";
                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETWHSUNLOKED(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = $"exec [Document_WhsDetails] '{id}'";
                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETWHSSTOCK(string id, string FromWhs)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = $"exec [GET_WhsSTOCK] '{id}' ,'{FromWhs}'";
                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        #region ITEM SEARCH SALE 
        public async Task<IActionResult> GETACTIVEITEMS()
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = "EXEC ItemMasterList 'A'"; // keep your query as is

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SequentialAccess); // helps with large data
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETACTIVEITEMSBYID(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = $"EXEC ItemMasterList 'A','{id}'"; // keep query as is

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETACTIVEITEMSSALE(int draw, int start, int length)
        {
           
            var searchValue = Request.Query["search[value]"].FirstOrDefault()?.ToLower();
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = "EXEC [ItemMasterList_Sale_Search] 'A','',''";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }

                    // 🔍 APPLY SEARCH IN C#
                    if (string.IsNullOrEmpty(searchValue) ||
                        obj["ItemName"]?.ToLower().Contains(searchValue) == true ||
                        obj["ItemCode"]?.ToLower().Contains(searchValue) == true)
                    {
                        list.Add(obj);
                    }
                }

                var totalRecords = list.Count;

                // ✅ APPLY PAGING HERE
                var pagedData = list.Skip(start).Take(length).ToList();

                return Json(new
                {
                    draw = draw,
                    recordsTotal = totalRecords,
                    recordsFiltered = totalRecords,
                    data = pagedData
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> SearchItemsSale(string term)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            await using var con = new SqlConnection(connStr);

            var cmd = new SqlCommand("[ItemMasterList_Sale_Search]", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@IsActive", "A");
            cmd.Parameters.AddWithValue("@ItemID", "");
            cmd.Parameters.AddWithValue("@Search", term ?? "");

            await con.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var obj = new Dictionary<string, string>();

                for (int i = 0; i < reader.FieldCount; i++)
                {
                    obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                }

                list.Add(obj);
            }

            return Json(list);
        }
        public async Task<IActionResult> GETACTIVEITEMSBYIDSALE(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();
            try
            {
                await using var con = new SqlConnection(connStr);
                string query = $"EXEC ItemMasterList_Sale_Search 'A','{id}',''"; // keep query as is
                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        #endregion
        #region INVENTORY PURCHASE ITEM SEARCH
        public async Task<IActionResult> GETACTIVEITEMSPURCHASE1(int draw, int start, int length)
        {

            var searchValue = Request.Query["search[value]"].FirstOrDefault()?.ToLower();
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = "EXEC [ItemMasterList_Purchase] 'A','',''";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }

                    // 🔍 APPLY SEARCH IN C#
                    if (string.IsNullOrEmpty(searchValue) ||
                        obj["ItemName"]?.ToLower().Contains(searchValue) == true ||
                        obj["ItemCode"]?.ToLower().Contains(searchValue) == true)
                    {
                        list.Add(obj);
                    }
                }

                var totalRecords = list.Count;

                // ✅ APPLY PAGING HERE
                var pagedData = list.Skip(start).Take(length).ToList();

                return Json(new
                {
                    draw = draw,
                    recordsTotal = totalRecords,
                    recordsFiltered = totalRecords,
                    data = pagedData
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETACTIVEITEMSPURCHASE(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = $"EXEC ItemMasterList_Purchase 'A','','{id}'"; // keep your query as is

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SequentialAccess); // helps with large data
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETACTIVEITEMSBYIDPURCHASE(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = $"EXEC ItemMasterList_Purchase 'A','{id}',''"; // keep query as is

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        #endregion
        #region INVERTOTY ITEM SEARCH
        public async Task<IActionResult> GETACTIVEITEMSINVENTORY1(int draw, int start, int length)
        {

            var searchValue = Request.Query["search[value]"].FirstOrDefault()?.ToLower();
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = "EXEC [ItemMasterList_Inventory] 'A','',''";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }

                    // 🔍 APPLY SEARCH IN C#
                    if (string.IsNullOrEmpty(searchValue) ||
                        obj["ItemName"]?.ToLower().Contains(searchValue) == true ||
                        obj["ItemCode"]?.ToLower().Contains(searchValue) == true)
                    {
                        list.Add(obj);
                    }
                }

                var totalRecords = list.Count;

                // ✅ APPLY PAGING HERE
                var pagedData = list.Skip(start).Take(length).ToList();

                return Json(new
                {
                    draw = draw,
                    recordsTotal = totalRecords,
                    recordsFiltered = totalRecords,
                    data = pagedData
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETACTIVEITEMSINVENTORY(string term)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = $"EXEC ItemMasterList_Inventory 'A','','{term}'"; // keep your query as is

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SequentialAccess); // helps with large data
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETOBITEMINVENTORYLIST1(int draw, int start, int length)
        {

            var searchValue = Request.Query["search[value]"].FirstOrDefault()?.ToLower();
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = "EXEC [ItemMasterList_Inventory_OB] 'A','',''";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }

                    // 🔍 APPLY SEARCH IN C#
                    if (string.IsNullOrEmpty(searchValue) ||
                        obj["ItemName"]?.ToLower().Contains(searchValue) == true ||
                        obj["ItemCode"]?.ToLower().Contains(searchValue) == true)
                    {
                        list.Add(obj);
                    }
                }

                var totalRecords = list.Count;

                // ✅ APPLY PAGING HERE
                var pagedData = list.Skip(start).Take(length).ToList();

                return Json(new
                {
                    draw = draw,
                    recordsTotal = totalRecords,
                    recordsFiltered = totalRecords,
                    data = pagedData
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETOBITEMINVENTORYLIST(string term)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = $"EXEC  ItemMasterList_Inventory_OB 'A','','{term}' "; // keep your query as is

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SequentialAccess); // helps with large data
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETACTIVEITEMSBYIDINVENTORY(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = $"EXEC ItemMasterList_Inventory 'A','{id}'"; // keep query as is

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        #endregion
        #region ITEM MASTER SEARCH
        public async Task<IActionResult> GETITEMLIST(string id)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("ErpConnection");
                string query = $"EXEC ItemMasterList 'A','','{id}'";
                var dataList = new List<Dictionary<string, object>>();

                await using (var con = new SqlConnection(connectionString))
                {
                    await con.OpenAsync();
                    await using (var cmd = new SqlCommand(query, con))
                    {
                        cmd.CommandTimeout = 300;
                        await using (var rdr = await cmd.ExecuteReaderAsync())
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
        public async Task<IActionResult> GETITEMBYID(string id)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("ErpConnection");
                string query = @$"EXEC ItemMasterList 'A','{id}',''";
                var dataList = new List<Dictionary<string, object>>();

                await using (var con = new SqlConnection(connectionString))
                {
                    await con.OpenAsync();

                    await using (var cmd = new SqlCommand(query, con))
                    {
                        cmd.CommandTimeout = 300;

                        await using (var rdr = await cmd.ExecuteReaderAsync())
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
        #endregion
        #region INVENTORY PRICE LIST ITEM 
        public async Task<IActionResult> GETPRICEALLISTITEMS()
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = $"EXEC [Inventory_GetPriceList] 'A','',''";
                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETPRICELISTITEMS1(int draw, int start, int length)
        {

            var searchValue = Request.Query["search[value]"].FirstOrDefault()?.ToLower();
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = "EXEC [Inventory_GetPriceList] 'A','',''";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }

                    // 🔍 APPLY SEARCH IN C#
                    if (string.IsNullOrEmpty(searchValue) ||
                        obj["ItemName"]?.ToLower().Contains(searchValue) == true ||
                        obj["ItemCode"]?.ToLower().Contains(searchValue) == true)
                    {
                        list.Add(obj);
                    }
                }

                var totalRecords = list.Count;

                // ✅ APPLY PAGING HERE
                var pagedData = list.Skip(start).Take(length).ToList();

                return Json(new
                {
                    draw = draw,
                    recordsTotal = totalRecords,
                    recordsFiltered = totalRecords,
                    data = pagedData
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETPRICELISTITEMS(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = $"exec [Inventory_GetPriceList] 'A','','{id}'";
                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();
                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETPRICELISTITEMSBYID(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = $"exec [Inventory_GetPriceList] 'A','{id}',''";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        #endregion
        public async Task<IActionResult> GETALLUOMBYITEM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = $"EXEC GET_UOMPrice '{id}'"; // keep query as is

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETGRPOITEM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = $@"SELECT 
                                T2.ItemCode,
                                T2.ItemName,
                                T2.Quantity,
                                T1.DocEntry,
                                T1.DocNum
                            FROM Purchase_GRPO_Head AS T1
                            INNER JOIN Purchase_GRPO_Row AS T2 
                                ON T1.DocEntry = T2.DocEntry
                            WHERE T1.DocNum ='{id}'"; // keep query as is

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETALLUOMBYITEMPURCHASE(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = $"EXEC GET_UOMPrice_Purchase '{id}'"; // keep query as is

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETUOMBYITEM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = @$"EXEC GET_Inventory_Uom '{id}'";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETGOODSRECEIPTDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = @$"EXEC GET_NextDocNumber '{id}', 'Inventory_GoodsReceipt_Head'";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETGOODSISSUEDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = @$"EXEC GET_NextDocNumber '{id}', 'Inventory_GoodsIssue_Head'";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETMATERIALINDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = @$"EXEC GET_NextDocNumber '{id}', 'Inventory_MaterialIn_Head'";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETMATERIALOUTDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = @$"EXEC GET_NextDocNumber '{id}', 'Inventory_MaterialOut_Head'";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> VALIDATEITMS(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = @$"EXEC GET_NextDocNumber '{id}', 'Inventory_GoodsIssue_Head'";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETADDBYLEDGER(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = $"exec GET_LedgerAddress '{id}' ,'S'";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        public async Task<IActionResult> GETUOMDETEAILS(string id, string uomid)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = $"Select * FROM ItemPriceSetup where UomID ='{uomid}' and ItemID='{id}'";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETOPENINGBALDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = $"EXEC GET_NextDocNumber '{id}', 'Inventory_OpeningBalanceHead'";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETSTIKERPRINTLOG(string type,string fromdate, string todate)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();
            try
            {
                await using var con = new SqlConnection(connStr);
                string query = $@"EXEC [GET_STIKER_PRINTING_LOG]  '{type}', '{fromdate}',  '{todate}';";
                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();
                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }
                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        #region GET INVENTORY REQUEST IN ITEM
        public async Task<IActionResult> GETACTIVEITEMSINVENTORYIN(string fwhs, string twhs)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = @$"EXEC ItemMasterList_InventoryRequestIn 'A','','{fwhs}','{twhs}'"; // keep your query as is

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SequentialAccess); // helps with large data
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETACTIVEITEMSINVENTORYINBYID(string fwhs, string twhs, string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = @$"EXEC ItemMasterList_InventoryRequestIn 'A','{id}','{fwhs}','{twhs}'"; // keep your query as is

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SequentialAccess); // helps with large data
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        #endregion

        #region GET INVENTORY REQUEST OUT ITEM
        public async Task<IActionResult> GETACTIVEITEMSINVENTORYOUT(string fwhs, string twhs)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = @$"EXEC ItemMasterList_InventoryRequestOut 'A','','{fwhs}','{twhs}'"; // keep your query as is

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SequentialAccess); // helps with large data
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETACTIVEITEMSINVENTORYOUTBYID(string fwhs, string twhs, string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = @$"EXEC ItemMasterList_InventoryRequestOut 'A','{id}','{fwhs}','{twhs}'"; // keep your query as is

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SequentialAccess); // helps with large data
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        #endregion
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
        public async Task<IActionResult> COPYFROM(string doctype, string docid, string refno, string fromdate, string todate, string docEntry, string ledgercode, string status)
        {
            status ??= ""; // default to empty string if null
            var connStr = _configuration.GetConnectionString("ErpConnection");

            var header = new List<Dictionary<string, string>>();
            var row = new List<Dictionary<string, string>>();
            var freight = new List<Dictionary<string, string>>();

            var newobj = new
            {
                header,
                row,
                freight
            };

            try
            {
                await using var con = new SqlConnection(connStr);
                await con.OpenAsync();

                // Header
                string queryHeader = @$"EXEC [Document_CopyToHeader] 
                                '{doctype}','{docEntry}','{docid}','{refno}','{fromdate}','{todate}',
                                '{User.FindFirstValue(ClaimTypes.NameIdentifier)}','','{ledgercode}','{status}'";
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
                    string queryRow = @$"EXEC [Document_CopyToRow] '{doctype}','{docEntry}','O'";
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
        public async Task<IActionResult> COPYFROMMATERIALOUT(string doctype, string itemid)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                await con.OpenAsync();

                string query = @$"EXEC [dbo].[Document_CopyFromMatOut] '{doctype}','{itemid}'";

                await using var cmd = new SqlCommand(query, con);
                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> RESUMEPARK(string doctype, string docid, string refno, string fromdate, string todate, string docEntry, string Userid)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();
            try
            {
                await using var con = new SqlConnection(connStr);
                await con.OpenAsync();

                string query = @$"EXEC [FindDocHeader] '{doctype}','{docEntry}','{docid}','{refno}','{fromdate}','{todate}','{Userid}','P'";

                await using var cmd = new SqlCommand(query, con);
                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> DELETEPARKDOC(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");

            try
            {
                await using var con = new SqlConnection(connStr);
                await con.OpenAsync();

                string query = "DELETE FROM [Document_Park] WHERE DocEntry = @DocEntry";

                await using var cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@DocEntry", id);

                int affectedRows = await cmd.ExecuteNonQueryAsync();

                return Json(new { deletedRows = affectedRows });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        [HttpPost]
        #region OPENING BALANCE
        public async Task<IActionResult> CREATEOPNINGBALANCE([FromBody] OPENINGBALANCE data, string flag, string doctype)
        {
            string connectionString = _configuration.GetConnectionString("ErpConnection");

            if (flag == "P")
            {
                return await PARK(data, doctype);
            }

            SqlTransaction transaction = null;
            TransactionNotification tnl = new TransactionNotification();
            await using var con = new SqlConnection(connectionString);
            await con.OpenAsync();

            try
            {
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

                    await using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Inventory_OpeningBalanceHead'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }

                    query = generator.GenerateInsertQuery(header, "[Inventory_OpeningBalanceHead]", "DocEntry");
                }
                else
                {
                    // Update record
                    query = generator.GenerateUpdateQuery(header, "[Inventory_OpeningBalanceHead]", "DocEntry", header.DocEntry, "");
                }

                await using (var cmd = new SqlCommand(query, con, transaction))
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
                    using (var cmd = new SqlCommand($@"
                             DELETE FROM Inventory_Stock where ObjType ='IOB' AND DocEntry ='{header.DocEntry}'
                             Delete from [Inventory_OpeningBalanceRow] where DocEntry = '{header.DocEntry}'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    int linenum = 1;
                    foreach (var line in data.lines)
                    {
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = data.header.DocEntry;
                        line.LineNum = linenum;

                        string lineQuery;
                        if (string.IsNullOrEmpty(line.ID))
                        {
                            line.CreatedDate = DateTime.Now;
                            line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                            line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                            line.ID = null;
                            lineQuery = generator.GenerateInsertQuery(line, "[Inventory_OpeningBalanceRow]", "ID");
                        }
                        else
                        {
                            lineQuery = generator.GenerateUpdateQuery(line, "[Inventory_OpeningBalanceRow]", "ID", line.ID, "");
                        }

                        await using (var cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }
                        var res = await tnl.CallNotification("IOB", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }

                        linenum++;
                    }
                    using (var delete = new SqlCommand($"Delete FROM Inventory_Stock Where  DocEntry ='{data.header.DocEntry}' AND [ObjType] ='IOB'", con, transaction)) {
                        await delete.ExecuteNonQueryAsync();
                    }

                    await using (var cmd = new SqlCommand($"EXEC [Insert_InvtoryStock] '{data.header.DocEntry}','IOB'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await using var rdr = await cmd.ExecuteReaderAsync();
                        while (await rdr.ReadAsync())
                        {
                            string success = rdr["Success"].ToString();
                            string message = rdr["Message"].ToString();

                            if (!string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
                            {
                                await transaction.RollbackAsync();
                                return StatusCode(500, $"An error occurred: {message}");
                            }
                        }
                    }
                }
                var resp = await tnl.CallNotification("IOB", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }

                // Log Audit Action
                string action = string.IsNullOrEmpty(data.header.DocEntry) ? "Created" : "Updated";
                await AuditLogHelper.LogActionAsync(con, transaction, "Inventory Opening Balance", header.DocEntry, action, header.UpdatedByUId, header.UpdatedByUName);

                await transaction.CommitAsync();
                return Json(new { Success = true, DocEntry = data.header.DocEntry, Message = "Document saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                if (transaction != null) await transaction.DisposeAsync();
                await con.CloseAsync();
            }
        }
        #endregion
        #region Goods Receipt
        public async Task<IActionResult> CREATERECEIPT([FromBody] GOODSRECEIPT data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype);
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            TransactionNotification tnl = new TransactionNotification();

            await using var con = new SqlConnection(connectionString);
            await con.OpenAsync();

            try
            {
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

                    await using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Inventory_GoodsReceipt_Head'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }

                    query = generator.GenerateInsertQuery(header, "[Inventory_GoodsReceipt_Head]", "DocEntry");
                }
                else
                {
                    // Update record
                    query = generator.GenerateUpdateQuery(header, "[Inventory_GoodsReceipt_Head]", "DocEntry", header.DocEntry, "");
                }

                await using (var cmd = new SqlCommand(query, con, transaction))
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
                    await using(var cmd = new SqlCommand($@"
                             DELETE FROM Inventory_Stock where ObjType ='GR' AND DocEntry ='{header.DocEntry}'
                             Delete from [Inventory_GoodsReceipt_Row] where DocEntry = '{header.DocEntry}'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }
                    int linenum = 1;
                    foreach (var line in data.lines)
                    {
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = data.header.DocEntry;
                        line.LineNum = linenum;

                        string lineQuery;
                        if (string.IsNullOrEmpty(line.ID))
                        {
                            line.CreatedDate = DateTime.Now;
                            line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                            line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                            line.ID = null;
                            lineQuery = generator.GenerateInsertQuery(line, "[Inventory_GoodsReceipt_Row]", "ID");
                        }
                        else
                        {
                            lineQuery = generator.GenerateUpdateQuery(line, "[Inventory_GoodsReceipt_Row]", "ID", line.ID, "");
                        }

                        await using (var cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }
                        var res = await tnl.CallNotification("GR", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                        linenum++;
                    }

                    await using (var cmd = new SqlCommand($@"DELETE FROM Inventory_Stock where ObjType ='GR' AND DocEntry ='{header.DocEntry}' ", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }
                    await using (var cmd = new SqlCommand($"EXEC [Insert_InvtoryStock] '{data.header.DocEntry}','GR'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await using var rdr = await cmd.ExecuteReaderAsync();
                        while (await rdr.ReadAsync())
                        {
                            string success = rdr["Success"].ToString();
                            string message = rdr["Message"].ToString();

                            if (!string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
                            {
                                await transaction.RollbackAsync();
                                return StatusCode(500, $"An error occurred: {message}");
                            }
                        }
                    }
                    var resp = await tnl.CallNotification("GR", "A", header.DocEntry, "", con, transaction);
                    if (!resp.Success)
                    {
                        transaction?.Rollback();
                        return StatusCode(500, $"Error From Tn: {resp.Message}");
                    }
                }

                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "RECEIPT", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                await transaction.CommitAsync();
                return Json(new { Success = true, DocEntry = data.header.DocEntry, Message = "Goods Receipt saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                if (transaction != null) await transaction.DisposeAsync();
                await con.CloseAsync();
            }
        }
        #endregion
        #region Goods Issue
        public async Task<IActionResult> CREATEISSUE([FromBody] GOODSISSUE data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype);
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            TransactionNotification tnl = new TransactionNotification();
            await using var con = new SqlConnection(connectionString);
            await con.OpenAsync();

            try
            {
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

                    await using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Inventory_GoodsIssue_Head'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }

                    query = generator.GenerateInsertQuery(header, "[Inventory_GoodsIssue_Head]", "DocEntry");
                }
                else
                {
                    // Update record
                    query = generator.GenerateUpdateQuery(header, "[Inventory_GoodsIssue_Head]", "DocEntry", header.DocEntry, "");
                }

                await using (var cmd = new SqlCommand(query, con, transaction))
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
                    await using (var cmd = new SqlCommand($@"
                             DELETE FROM Inventory_Stock where ObjType ='GR' AND DocEntry ='{header.DocEntry}'
                             Delete from [Inventory_GoodsReceipt_Row] where DocEntry = '{header.DocEntry}'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }
                    int linenum = 1;
                    foreach (var line in data.lines)
                    {
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = data.header.DocEntry;
                        line.LineNum = linenum;

                        string lineQuery;
                        if (string.IsNullOrEmpty(line.ID))
                        {
                            line.CreatedDate = DateTime.Now;
                            line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                            line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                            line.ID = null;
                            lineQuery = generator.GenerateInsertQuery(line, "[Inventory_GoodsIssue_Row]", "ID");
                        }
                        else
                        {
                            lineQuery = generator.GenerateUpdateQuery(line, "[Inventory_GoodsIssue_Row]", "ID", line.ID, "");
                        }

                        await using (var cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }
                        var res = await tnl.CallNotification("GI", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                        linenum++;
                    }
                    await using (var cmd = new SqlCommand($@"DELETE FROM Inventory_Stock where ObjType ='GI' AND DocEntry ='{header.DocEntry}' ", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }
                    await using (var cmd = new SqlCommand($"EXEC [Insert_InvtoryStock] '{data.header.DocEntry}','GI'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await using var rdr = await cmd.ExecuteReaderAsync();
                        while (await rdr.ReadAsync())
                        {
                            string success = rdr["Success"].ToString();
                            string message = rdr["Message"].ToString();
                   
                            if (!string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
                            {
                                await transaction.RollbackAsync();
                                return StatusCode(500, $"An error occurred: {message}");
                            }
                        }
                    }
                }
                var resp = await tnl.CallNotification("GI", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "ISSUE", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                await transaction.CommitAsync();
                return Json(new { Success = true, DocEntry = data.header.DocEntry, Message = "Goods Issue saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                if (transaction != null) await transaction.DisposeAsync();
                await con.CloseAsync();
            }
        }
        #endregion
        #region MATERIAL IN
        public async Task<IActionResult> CREATEMATERIALIN([FromBody] MATERIALIN data, string flag, string doctype)
        {
            if (flag == "P")
                return await PARK(data, doctype);

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;

            await using var con = new SqlConnection(connectionString);
            await con.OpenAsync();

            try
            {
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

                    await using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Inventory_MaterialIn_Head'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                            header.Docnum = reader["Message"].ToString();
                    }

                    query = generator.GenerateInsertQuery(header, "[Inventory_MaterialIn_Head]", "DocEntry");
                }
                else
                {
                    query = generator.GenerateUpdateQuery(header, "[Inventory_MaterialIn_Head]", "DocEntry", header.DocEntry, "");
                }

                await using (var cmd = new SqlCommand(query, con, transaction))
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
                    int linenum = 1;
                    foreach (var line in data.lines)
                    {
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = data.header.DocEntry;
                        line.LineNum = linenum;

                        string lineQuery;
                        if (string.IsNullOrEmpty(line.ID))
                        {
                            line.CreatedDate = DateTime.Now;
                            line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                            line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                            line.ID = null;
                            lineQuery = generator.GenerateInsertQuery(line, "[Inventory_MaterialIn_Row]", "ID");
                        }
                        else
                        {
                            lineQuery = generator.GenerateUpdateQuery(line, "[Inventory_MaterialIn_Row]", "ID", line.ID, "");
                        }

                        await using (var cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                        }
                        linenum++;
                    }

                    await using (var cmd = new SqlCommand($"EXEC [Insert_InvtoryStock] '{data.header.DocEntry}','IMI'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await using var rdr = await cmd.ExecuteReaderAsync();
                        while (await rdr.ReadAsync())
                        {
                            string success = rdr["Success"].ToString();
                            string message = rdr["Message"].ToString();

                            if (!string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
                            {
                                await transaction.RollbackAsync();
                                return StatusCode(500, $"An error occurred: {message}");
                            }
                        }
                    }
                }

                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "MATERIALIN", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                await transaction.CommitAsync();
                return Json(new { Success = true, DocEntry = data.header.DocEntry, Message = "Document saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                if (transaction != null) await transaction.DisposeAsync();
                await con.CloseAsync();
            }
        }
        public async Task<IActionResult> DELETEMATERIALIN(string id)
        {
            string connectionString = _configuration.GetConnectionString("ErpConnection");

            string query = $@"
        DELETE FROM [Inventory_Stock] WHERE DocEntry = '{id}' AND ObjType='IMI';
        DELETE FROM [Inventory_MaterialIn_Row] WHERE DocEntry = '{id}';
        DELETE FROM [Inventory_MaterialIn_Head] WHERE DocEntry = '{id}';";

            await using var con = new SqlConnection(connectionString);
            await con.OpenAsync();

            try
            {
                await using var cmd = new SqlCommand(query, con);
                cmd.CommandTimeout = 300;
                await cmd.ExecuteNonQueryAsync();

                return Json(new { success = true, message = "Document deleted successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message.ToString());
            }
            finally
            {
                await con.CloseAsync();
            }
        }
        #endregion
        #region MATERIAL OUT
        public async Task<IActionResult> CREATEMATERIALOUT([FromBody] MATERIALOUT data, string flag, string doctype)
        {
            if (flag == "P")
                return  await PARK(data, doctype);

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;

            await using var con = new SqlConnection(connectionString);
            await con.OpenAsync();

            try
            {
                transaction = con.BeginTransaction();

                var header = data.header;
                header.UpdatedDate = DateTime.Now;
                header.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                header.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                Genrate_Query generator = new Genrate_Query();
                string query;

                if (string.IsNullOrEmpty(header.DocEntry))
                {
                    header.CreatedDate = DateTime.Now;
                    header.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    header.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                    header.DocEntry = null;

                    await using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Inventory_MaterialOut_Head'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                            header.Docnum = reader["Message"].ToString();
                    }

                    query = generator.GenerateInsertQuery(header, "[Inventory_MaterialOut_Head]", "DocEntry");
                }
                else
                {
                    query = generator.GenerateUpdateQuery(header, "[Inventory_MaterialOut_Head]", "DocEntry", header.DocEntry, "");
                }

                await using (var cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                    }
                }

                // Process lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    int linenum = 1;
                    foreach (var line in data.lines)
                    {
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = data.header.DocEntry;
                        line.LineNum = linenum;

                        string lineQuery;
                        if (string.IsNullOrEmpty(line.ID))
                        {
                            line.CreatedDate = DateTime.Now;
                            line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                            line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                            line.ID = null;
                            lineQuery = generator.GenerateInsertQuery(line, "[Inventory_MaterialOut_Row]", "ID");
                        }
                        else
                        {
                            lineQuery = generator.GenerateUpdateQuery(line, "[Inventory_MaterialOut_Row]", "ID", line.ID, "");
                        }

                        await using (var cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                        }
                        linenum++;
                    }

                    await using (var cmd = new SqlCommand($"EXEC [Insert_InvtoryStock] '{data.header.DocEntry}','IMO'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await using var rdr = await cmd.ExecuteReaderAsync();
                        while (await rdr.ReadAsync())
                        {
                            string success = rdr["Success"].ToString();
                            string message = rdr["Message"].ToString();

                            if (!string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
                            {
                                await transaction.RollbackAsync();
                                return StatusCode(500, $"An error occurred: {message}");
                            }
                        }
                    }
                }

                string updateQtyQuery = @$"EXEC UpdateOpenQuantity 'Sale_SaleOrder_Row','Sale_SaleOrder_Head','Inventory_MaterialOut_Head','Inventory_MaterialOut_Row','{data.header.DocEntry}'";
                await using (var cmd = new SqlCommand(updateQtyQuery, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                }

                                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "MATERIALIN", data.header.DocEntry, "Deleted", User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier), User.FindFirstValue(System.Security.Claims.ClaimTypes.Name));
                await transaction.CommitAsync();
                return Json(new { Success = true, DocEntry = data.header.DocEntry, Message = "Document saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                if (transaction != null) await transaction.DisposeAsync();
                await con.CloseAsync();
            }
        }
        public async Task<IActionResult> DELETEMATERIALOUT(string id)
        {
            string connectionString = _configuration.GetConnectionString("ErpConnection");

            await using var con = new SqlConnection(connectionString);
            await con.OpenAsync();

            try
            {
                int validation = 0;
                int docNum = 0;
                string message = "This Document Has Reference ";

                string checkQuery = $@"exec [Document_CheckBaseDocEntry] 'Sale_SaleOrder_Row','Sale_SaleOrder_Head','{id}','IMO'";
                await using (var cmd = new SqlCommand(checkQuery, con))
                await using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        validation = Convert.ToInt16(reader["RESULT"]);
                        docNum = Convert.ToInt16(reader["Docnum"]);
                        if (validation > 0)
                        {
                            message += " In Sales Order, Document No " + docNum + "!";
                            return Json(new { success = false, message });
                        }
                    }
                }

                string deleteQuery = $@"
            DELETE FROM [Inventory_Stock] WHERE DocEntry = '{id}' AND ObjType='IMO';
            DELETE FROM [Inventory_MaterialOut_Row] WHERE DocEntry = '{id}';
            DELETE FROM [Inventory_MaterialOut_Head] WHERE DocEntry = '{id}';";

                await using (var cmd = new SqlCommand(deleteQuery, con))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                }

                return Json(new { success = true, message = "Document deleted successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message.ToString());
            }
            finally
            {
                await con.CloseAsync();
            }
        }
        #endregion
        #region PRICE LIST
        public async Task<IActionResult> BULKPRICELISTUPDATE([FromBody] PRISELIST data, string flag, string doctype)
        {
            if (flag == "P")
                return await PARK(data, doctype);

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            TransactionNotification tnl = new TransactionNotification();
            await using var con = new SqlConnection(connectionString);
            await con.OpenAsync();

            try
            {
                transaction = con.BeginTransaction();
                Genrate_Query generator = new Genrate_Query();

                if (data.lines != null && data.lines.Length > 0)
                {
                    foreach (var line in data.lines)
                    {
                        // Common audit fields
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                        string lineQuery;
                        if (string.IsNullOrEmpty(line.PriceSetID))
                        {
                            // New record
                            line.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");
                            line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                            line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                            line.PriceSetID = null;
                            lineQuery = generator.GenerateInsertQuery(line, "[ItemPriceSetup]", "PriceSetID");
                        }
                        else
                        {
                            lineQuery = generator.GenerateUpdateQuery(line, "[ItemPriceSetup]", "PriceSetID", line.PriceSetID, "");
                        }

                        await using var cmd = new SqlCommand(lineQuery, con, transaction);
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                        if (string.IsNullOrEmpty(line.PriceSetID))
                        {
                            cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                            line.PriceSetID = (await cmd.ExecuteScalarAsync()).ToString();
                        }

                        var res = await tnl.CallNotification("IPL", "A","", line.PriceSetID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                    }
                }


                await transaction.CommitAsync();
                return Json(new { Success = true, DocEntry = "", Message = "Document saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                if (transaction != null) await transaction.DisposeAsync();
                await con.CloseAsync();
            }
        }
        #endregion
        #region Inventroy Transfer
        public async Task<IActionResult> CREATEINVENTORYTRANSFER([FromBody] INVENTORYTRANSFER data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype);
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            TransactionNotification tnl = new TransactionNotification();
            await using var con = new SqlConnection(connectionString);
            await con.OpenAsync();

            try
            {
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

                    await using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Inventory_Transfer_Head'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }

                    query = generator.GenerateInsertQuery(header, "[Inventory_Transfer_Head]", "DocEntry");
                }
                else
                {
                    // Update record
                    query = generator.GenerateUpdateQuery(header, "[Inventory_Transfer_Head]", "DocEntry", header.DocEntry, "");
                }

                await using (var cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                    }
                }
                //Delete
                using (SqlCommand cmd = new SqlCommand($"DELETE FROM [Inventory_Transfer_Row] WHERE DocEntry = '{header.DocEntry}'", con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                }
                // Process Lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    int linenum = 1;
                    foreach (var line in data.lines)
                    {
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = data.header.DocEntry;
                        line.LineNum = linenum;
                        line.ToWhsCode = data.header.ToWhsCode;
                        line.ToWhsID = data.header.ToWhsId;
                        line.FromWhsID = data.header.FromWhsId;
                        line.FromWhsCode = data.header.FromWhsCode;
                        string lineQuery;
                        if (string.IsNullOrEmpty(line.ID))
                        {
                            line.CreatedDate = DateTime.Now;
                            line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                            line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                            line.ID = null;
                            lineQuery = generator.GenerateInsertQuery(line, "[Inventory_Transfer_Row]", "ID");
                        }
                        else
                        {
                            lineQuery = generator.GenerateUpdateQuery(line, "[Inventory_Transfer_Row]", "ID", line.ID, "");
                        }

                        await using (var cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }
                        var res = await tnl.CallNotification("IIT", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                        linenum++;
                    }

                    await using (var cmd = new SqlCommand($"EXEC [Insert_InvtoryStock_WhsWise] '{data.header.DocEntry}','IIT'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await using var rdr = await cmd.ExecuteReaderAsync();
                        while (await rdr.ReadAsync())
                        {
                            string success = rdr["Success"].ToString();
                            string message = rdr["Message"].ToString();

                            if (!string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
                            {
                                await transaction.RollbackAsync();
                                return StatusCode(500, $"An error occurred: {message}");
                            }
                        }
                    }
                }
                var resp = await tnl.CallNotification("IIT", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "INVENTORYTRANSFER", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                await transaction.CommitAsync();
                return Json(new { Success = true, DocEntry = data.header.DocEntry, Message = "Inventory Transfer saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                if (transaction != null) await transaction.DisposeAsync();
                await con.CloseAsync();
            }
        }
        #endregion
        #region Inventroy Request
        public async Task<IActionResult> CREATEINVENTOROREQUEST([FromBody] INVENTORYREQUEST data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype);
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            TransactionNotification tnl = new TransactionNotification();
            await using var con = new SqlConnection(connectionString);
            await con.OpenAsync();
            try
            {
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

                    await using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Inventory_Request_Head'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }

                    query = generator.GenerateInsertQuery(header, "[Inventory_Request_Head]", "DocEntry");
                }
                else
                {
                    // Update record
                    query = generator.GenerateUpdateQuery(header, "[Inventory_Request_Head]", "DocEntry", header.DocEntry, "");
                }

                await using (var cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                    }
                }
                //Delete
                using (SqlCommand cmd = new SqlCommand($"DELETE FROM [Inventory_Request_Row] WHERE DocEntry = '{header.DocEntry}'", con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                }
                // Process Lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    int linenum = 1;
                    foreach (var line in data.lines)
                    {

                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = data.header.DocEntry;
                        line.LineNum = linenum;
                        line.ToWhsCode = data.header.ToWhsCode;
                        line.ToWhsID = data.header.ToWhsId;
                        line.FromWhsID = data.header.FromWhsId;
                        line.FromWhsCode = data.header.FromWhsCode;
                        line.TargetEntry = "0";
                        line.TargetObj = "";
                        line.TargetLine = 0;
                        string lineQuery;
                        if (string.IsNullOrEmpty(line.ID))
                        {
                            line.CreatedDate = DateTime.Now;
                            line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                            line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                            line.ID = null;
                            lineQuery = generator.GenerateInsertQuery(line, "[Inventory_Request_Row]", "ID");
                        }
                        else
                        {
                            lineQuery = generator.GenerateUpdateQuery(line, "[Inventory_Request_Row]", "ID", line.ID, "");
                        }

                        await using (var cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if(string.IsNullOrEmpty(line.ID))
{
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }
                        var res = await tnl.CallNotification("IREQ", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                        linenum++;
                    }

                    await using (var cmd = new SqlCommand($"EXEC [Insert_InvtoryStock] '{data.header.DocEntry}','IREQ'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await using var rdr = await cmd.ExecuteReaderAsync();
                        while (await rdr.ReadAsync())
                        {
                            string success = rdr["Success"].ToString();
                            string message = rdr["Message"].ToString();

                            if (!string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
                            {
                                await transaction.RollbackAsync();
                                return StatusCode(500, $"An error occurred: {message}");
                            }
                        }
                    }
                }
                var resp = await tnl.CallNotification("IREQ", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "INVENTOROREQUEST", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                await transaction.CommitAsync();
                return Json(new { Success = true, DocEntry = data.header.DocEntry, Message = "Inventory Request saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                if (transaction != null) await transaction.DisposeAsync();
                await con.CloseAsync();
            }
        }
        #endregion
        #region Inventroy Request IN
        public async Task<IActionResult> CREATEINVENTOROREQUESTIN([FromBody] INVENTORYREQUESTIN data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype);
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            TransactionNotification tnl = new TransactionNotification();
            await using var con = new SqlConnection(connectionString);
            await con.OpenAsync();

            try
            {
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

                    await using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Inventory_RequestIn_Head'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }

                    query = generator.GenerateInsertQuery(header, "[Inventory_RequestIn_Head]", "DocEntry");
                }
                else
                {
                    // Update record
                    query = generator.GenerateUpdateQuery(header, "[Inventory_RequestIn_Head]", "DocEntry", header.DocEntry, "");
                }

                await using (var cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                    }
                }
                //Delete
                using (SqlCommand cmd = new SqlCommand($"DELETE FROM [Inventory_RequestIn_Row] WHERE DocEntry = '{header.DocEntry}'", con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                }
                // Process Lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    int linenum = 1;
                    foreach (var line in data.lines)
                    {
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = data.header.DocEntry;
                        line.LineNum = linenum;
                        line.ToWhsCode = data.header.ToWhsCode;
                        line.ToWhsID = data.header.ToWhsId;
                        line.FromWhsID = data.header.FromWhsId;
                        line.FromWhsCode = data.header.FromWhsCode;
                        string lineQuery;
                        if (string.IsNullOrEmpty(line.ID))
                        {
                            line.CreatedDate = DateTime.Now;
                            line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                            line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                            line.ID = null;
                            lineQuery = generator.GenerateInsertQuery(line, "[Inventory_RequestIn_Row]", "ID");
                        }
                        else
                        {
                            lineQuery = generator.GenerateUpdateQuery(line, "[Inventory_RequestIn_Row]", "ID", line.ID, "");
                        }

                        await using (var cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }
                        List<(int Id, decimal OpenQty,int DocEntry)> rows = new List<(int, decimal, int)>();
                        string query45 = @$"SELECT ID, OpenQty ,DocEntry
                                                FROM Inventory_RequestOut_Row 
                                                WHERE ItemID = @ItemID AND [Status] = 'O' AND ToWhsId ='{line.FromWhsID}'";

                        using (SqlCommand cmd = new SqlCommand(query45, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ItemID", line.ItemID);

                            await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                            {
                                while (await reader.ReadAsync())
                                {
                                    rows.Add((
                                        reader.GetInt32(reader.GetOrdinal("ID")),
                                        reader.GetDecimal(reader.GetOrdinal("OpenQty")),
                                        reader.GetInt32(reader.GetOrdinal("DocEntry"))
                                    ));
                                }
                            }
                        }

                        // Step 2: After reader is closed, you are free to update rows safely
                        decimal remainingQty = line.Qty;
                        foreach (var row in rows)
                        {
                            if (remainingQty <= 0)
                                break;

                            decimal openQty = row.OpenQty;

                            if (openQty <= 0)
                                continue;

                            if (remainingQty >= openQty)
                            {
                                string closeQuery = @$"UPDATE Inventory_RequestOut_Row 
                                      SET OpenQty = 0,  [Status] = 'C' ,TargetLine ='{line.LineNum}',TargetObj='IRI',TargetEntry='{header.DocEntry}'
                                      WHERE ID = @ID AND ToWhsId ='{line.FromWhsID}'";

                                using (SqlCommand cmd = new SqlCommand(closeQuery, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@ID", row.Id);
                                    await cmd.ExecuteNonQueryAsync();
                                }
                                remainingQty -= openQty;
                            }
                            else
                            {
                                string updateQuery = @$"UPDATE Inventory_RequestOut_Row 
                                       SET OpenQty = @Qty ,TargetLine ='{line.LineNum}',TargetObj='IRI',TargetEntry='{header.DocEntry}'
                                       WHERE ID = @ID  AND ToWhsId ='{line.FromWhsID}'";

                                using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@ID", row.Id);
                                    cmd.Parameters.AddWithValue("@Qty", openQty - remainingQty);
                                    await cmd.ExecuteNonQueryAsync();
                                }
                                remainingQty = 0;
                                break;
                            }
                            string updateQuery1 = @$"UPDATE Inventory_RequestOut_Head
                                    SET DocStatus = 'C'
                                        WHERE DocEntry = @DocEntry
                                        AND NOT EXISTS (
                                            SELECT 1 
                                            FROM Inventory_RequestOut_Row 
                                            WHERE DocEntry = @DocEntry 
                                            AND OpenQty > 0
                                        );";

                            using (SqlCommand cmd = new SqlCommand(updateQuery1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", row.DocEntry);
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                        var res = await tnl.CallNotification("IRI", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                        linenum++;
                    }

                    await using (var cmd = new SqlCommand($"EXEC [Insert_InvtoryStock_WhsWise] '{data.header.DocEntry}','IRI'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await using var rdr = await cmd.ExecuteReaderAsync();
                        while (await rdr.ReadAsync())
                        {
                            string success = rdr["Success"].ToString();
                            string message = rdr["Message"].ToString();

                            if (!string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
                            {
                                await transaction.RollbackAsync();
                                return StatusCode(500, $"An error occurred: {message}");
                            }
                        }
                    }
                }
                var resp = await tnl.CallNotification("IRI", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "INVENTOROREQUESTIN", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                await transaction.CommitAsync();
                return Json(new { Success = true, DocEntry = data.header.DocEntry, Message = "Inventory Request In saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                if (transaction != null) await transaction.DisposeAsync();
                await con.CloseAsync();
            }
        }
        //validation for Quantity
        public async Task<IActionResult> VALIDATEINQUANTITY(string totalQty, string ItemID)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = $"EXEC VALIDATE_INVREQOPENQTY '{ItemID}','{totalQty}','Inventory_RequestOut_Row'";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        #endregion
        #region Inventroy Request Out
        public async Task<IActionResult> CREATEINVENTOROREQUESTOUT([FromBody] INVENTORYREQUESTOUT data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype);
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            TransactionNotification tnl = new TransactionNotification();
            await using var con = new SqlConnection(connectionString);
            await con.OpenAsync();

            try
            {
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

                    await using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Inventory_RequestOut_Head'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }

                    query = generator.GenerateInsertQuery(header, "[Inventory_RequestOut_Head]", "DocEntry");
                }
                else
                {
                    // Update record
                    query = generator.GenerateUpdateQuery(header, "[Inventory_RequestOut_Head]", "DocEntry", header.DocEntry, "");
                }

                await using (var cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                    }
                }
                //Delete
                using (SqlCommand cmd = new SqlCommand($"DELETE FROM [Inventory_RequestOut_Row] WHERE DocEntry = '{header.DocEntry}'", con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                }
                // Process Lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    int linenum = 1;
                    foreach (var line in data.lines)
                    {
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = data.header.DocEntry;
                        line.LineNum = linenum;
                        line.ToWhsCode = data.header.ToWhsCode;
                        line.ToWhsID = data.header.ToWhsId;
                        line.FromWhsID = data.header.FromWhsId;
                        line.FromWhsCode = data.header.FromWhsCode;
                        line.TargetEntry = "0";
                        line.TargetObj = "";
                        line.TargetLine = 0;
                        string lineQuery;
                        if (string.IsNullOrEmpty(line.ID))
                        {
                            line.CreatedDate = DateTime.Now;
                            line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                            line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                            line.ID = null;
                            lineQuery = generator.GenerateInsertQuery(line, "[Inventory_RequestOut_Row]", "ID");
                        }
                        else
                        {
                            lineQuery = generator.GenerateUpdateQuery(line, "[Inventory_RequestOut_Row]", "ID", line.ID, "");
                        }

                        await using (var cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }
                        List<(int Id, decimal OpenQty, int DocEntry)> rows = new List<(int, decimal, int)>();
                        string query45 = @$"SELECT ID, OpenQty ,DocEntry
                                                FROM Inventory_Request_Row 
                                                WHERE ItemID = @ItemID AND [Status] = 'O' AND FromWhsID ='{line.FromWhsID}'";

                        using (SqlCommand cmd = new SqlCommand(query45, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ItemID", line.ItemID);

                            await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                            {
                                while (await reader.ReadAsync())
                                {
                                    rows.Add((
                                        reader.GetInt32(reader.GetOrdinal("ID")),
                                        reader.GetDecimal(reader.GetOrdinal("OpenQty")),
                                        reader.GetInt32(reader.GetOrdinal("DocEntry"))
                                    ));
                                }
                            }
                        }

                        // Step 2: After reader is closed, you are free to update rows safely
                        decimal remainingQty = line.Qty;
                        foreach (var row in rows)
                        {
                            if (remainingQty <= 0)
                                break;

                            decimal openQty = row.OpenQty;

                            if (openQty <= 0)
                                continue;

                            if (remainingQty >= openQty)
                            {
                                string closeQuery = @$"UPDATE Inventory_Request_Row 
                                      SET OpenQty = 0,  [Status] = 'C' ,TargetLine ='{line.LineNum}',TargetObj='IRO',TargetEntry='{header.DocEntry}'
                                      WHERE ID = @ID AND FromWhsID ='{line.FromWhsID}'";

                                using (SqlCommand cmd = new SqlCommand(closeQuery, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@ID", row.Id);
                                    await cmd.ExecuteNonQueryAsync();
                                }

                                remainingQty -= openQty;
                            }
                            else
                            {
                                string updateQuery = @$"UPDATE Inventory_Request_Row 
                                       SET OpenQty = @Qty   ,TargetLine ='{line.LineNum}',TargetObj='IRO',TargetEntry='{header.DocEntry}'
                                       WHERE ID = @ID  AND FromWhsID ='{line.FromWhsID}'";

                                using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@ID", row.Id);
                                    cmd.Parameters.AddWithValue("@Qty", openQty - remainingQty);
                                    await cmd.ExecuteNonQueryAsync();
                                }
                                remainingQty = 0;
                                break;
                            }
                            string updateQuery1 = @$"UPDATE Inventory_Request_Head
                                    SET DocStatus = 'C'
                                        WHERE DocEntry = @DocEntry
                                        AND NOT EXISTS (
                                            SELECT 1 
                                            FROM Inventory_Request_Row 
                                            WHERE DocEntry = @DocEntry 
                                            AND OpenQty > 0
                                        );";

                            using (SqlCommand cmd = new SqlCommand(updateQuery1, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@DocEntry", row.DocEntry);
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                        var res = await tnl.CallNotification("IRO", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                        linenum++;
                    }

                    await using (var cmd = new SqlCommand($"EXEC [Insert_InvtoryStock_WhsWise] '{data.header.DocEntry}','IRO'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await using var rdr = await cmd.ExecuteReaderAsync();
                        while (await rdr.ReadAsync())
                        {
                            string success = rdr["Success"].ToString();
                            string message = rdr["Message"].ToString();

                            if (!string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
                            {
                                await transaction.RollbackAsync();
                                return StatusCode(500, $"An error occurred: {message}");
                            }
                        }
                    }
                }
                var resp = await tnl.CallNotification("IRO", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "INVENTOROREQUESTOUT", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                await transaction.CommitAsync();
                return Json(new { Success = true, DocEntry = data.header.DocEntry, Message = "Inventory Request Out saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                if (transaction != null) await transaction.DisposeAsync();
                await con.CloseAsync();
            }
        }
        //validation for Quantity
        public async Task<IActionResult> VALIDATEQUANTITY(string totalQty, string ItemID)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = $"EXEC VALIDATE_INVREQOPENQTY '{ItemID}','{totalQty}','Inventory_Request_Row'";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> VALIDATEQUANTITYIN(string totalQty, string ItemID)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = $"EXEC VALIDATE_INVREQOPENQTY '{ItemID}','{totalQty}','Inventory_RequestOut_Row'";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i)?.ToString();
                    }
                    list.Add(obj);
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        #endregion
        #region Inventroy Counting
         public async Task<IActionResult> CREATEINVENTORYCOUNTING([FromBody] INVENTORYCOUNTING data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype);
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            TransactionNotification tnl = new TransactionNotification();
            await using var con = new SqlConnection(connectionString);
            await con.OpenAsync();

            try
            {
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

                    await using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Inventory_Counting_Head'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }

                    query = generator.GenerateInsertQuery(header, "[Inventory_Counting_Head]", "DocEntry");
                }
                else
                {
                    // Update record
                    query = generator.GenerateUpdateQuery(header, "[Inventory_Counting_Head]", "DocEntry", header.DocEntry, "");
                }

                await using (var cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                    }
                }
                //Delete
                using (SqlCommand cmd = new SqlCommand($"DELETE FROM [Inventory_Counting_Row] WHERE DocEntry = '{header.DocEntry}'", con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                }
                // Process Lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    int linenum = 1;
                    foreach (var line in data.lines)
                    {
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = data.header.DocEntry;
                        line.LineNum = linenum;
                        line.WhsCode = data.header.WhsCode;
                        line.WhsID = data.header.WhsId;
                        string lineQuery;
                        if (string.IsNullOrEmpty(line.ID))
                        {
                            line.CreatedDate = DateTime.Now;
                            line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                            line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                            line.ID = null;
                            lineQuery = generator.GenerateInsertQuery(line, "[Inventory_Counting_Row]", "ID");
                        }
                        else
                        {
                            lineQuery = generator.GenerateUpdateQuery(line, "[Inventory_Counting_Row]", "ID", line.ID, "");
                        }

                        await using (var cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }
                        var res = await tnl.CallNotification("IIC", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                        linenum++;
                    }
                    await using (var cmd = new SqlCommand($"EXEC [Insert_InvtoryStock] '{data.header.DocEntry}','IIC'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await using var rdr = await cmd.ExecuteReaderAsync();
                        while (await rdr.ReadAsync())
                        {
                            string success = rdr["Success"].ToString();
                            string message = rdr["Message"].ToString();

                            if (!string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
                            {
                                await transaction.RollbackAsync();
                                return StatusCode(500, $"An error occurred: {message}");
                            }
                        }
                    }
                }
                var resp = await tnl.CallNotification("IIC", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "INVENTORYCOUNTING", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                await transaction.CommitAsync();
                return Json(new { Success = true, DocEntry = data.header.DocEntry, Message = "Inventory Counting saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                if (transaction != null) await transaction.DisposeAsync();
                await con.CloseAsync();
            }
        }
        #endregion
        #region Inventroy Posting
        public async Task<IActionResult> CREATEINVENTORYPOSTING([FromBody] INVENTORYPOSTING data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype);
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            TransactionNotification tnl = new TransactionNotification();
            await using var con = new SqlConnection(connectionString);
            await con.OpenAsync();

            try
            {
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

                    await using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Inventory_Posting_Head'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }

                    query = generator.GenerateInsertQuery(header, "[Inventory_Posting_Head]", "DocEntry");
                }
                else
                {
                    // Update record
                    query = generator.GenerateUpdateQuery(header, "[Inventory_Posting_Head]", "DocEntry", header.DocEntry, "");
                }

                await using (var cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                    }
                }
                //Delete
                using (SqlCommand cmd = new SqlCommand($"DELETE FROM [Inventory_Posting_Row] WHERE DocEntry = '{header.DocEntry}'", con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                }
                // Process Lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    int linenum = 1;
                    foreach (var line in data.lines)
                    {
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = data.header.DocEntry;
                        line.LineNum = linenum;
                        line.WhsCode = data.header.WhsCode;
                        line.WhsID = data.header.WhsId;
                        string lineQuery;
                        if (string.IsNullOrEmpty(line.ID))
                        {
                            line.CreatedDate = DateTime.Now;
                            line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                            line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                            line.ID = null;
                            lineQuery = generator.GenerateInsertQuery(line, "[Inventory_Posting_Row]", "ID");
                        }
                        else
                        {
                            lineQuery = generator.GenerateUpdateQuery(line, "[Inventory_Posting_Row]", "ID", line.ID, "");
                        }

                        await using (var cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }
                        var res = await tnl.CallNotification("IIP", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                        linenum++;
                    }
                    // Update Open Quantity for Delivery
                    string queryUpdateQty = @$"EXEC UpdateOpenQuantity 'Inventory_Counting_Row','Inventory_Counting_Head','Inventory_Posting_Head','Inventory_Posting_Row','{header.DocEntry}'";
                    await using (var cmdUpdate = new SqlCommand(queryUpdateQty, con, transaction))
                    {
                        cmdUpdate.CommandTimeout = 300;
                        await cmdUpdate.ExecuteNonQueryAsync();
                    }
                    await using (var cmd = new SqlCommand($"EXEC [Insert_InvtoryStock] '{data.header.DocEntry}','IIP'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await using var rdr = await cmd.ExecuteReaderAsync();
                        while (await rdr.ReadAsync())
                        {
                            string success = rdr["Success"].ToString();
                            string message = rdr["Message"].ToString();

                            if (!string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
                            {
                                await transaction.RollbackAsync();
                                return StatusCode(500, $"An error occurred: {message}");
                            }
                        }
                    }
                }
                var resp = await tnl.CallNotification("IIP", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "INVENTORYPOSTING", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                await transaction.CommitAsync();
                return Json(new { Success = true, DocEntry = data.header.DocEntry, Message = "Inventory Posting saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                if (transaction != null) await transaction.DisposeAsync();
                await con.CloseAsync();
            }
        }
        #endregion
        #region BARCODE PRINTING
        public async Task<IActionResult> ADDBARCODEPRINTLOG([FromBody] STIKERPRINTINGLOGROW[] data)
        {
            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            TransactionNotification tnl = new TransactionNotification();
            await using var con = new SqlConnection(connectionString);
            await con.OpenAsync();
            try
            {
                transaction = con.BeginTransaction();
                Genrate_Query generator = new Genrate_Query();
                string query;

                for (int i = 0; i < data.Length; i++)
                {
                    var item = data[i];
                    item.CreateDate = DateTime.Now;
                    item.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    item.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                    if (string.IsNullOrEmpty(item.ID))
                    {
                        item.ID = null;
                        query = generator.GenerateInsertQuery(item, "[QRCodePrintLog]", "ID");
                        await using (var cmd = new SqlCommand(query, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(item.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                item.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }

                        }
                        var resp = await tnl.CallNotification("IQP", "A","", item.ID, con, transaction);
                        if (!resp.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn: {resp.Message}");
                        }
                    }
                }
                await transaction.CommitAsync();
                return Json(new { Success = true,Message = "Log saved successfully." });
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return Conflict("A record with the same value already exists.");
            }
            catch (Exception ex)
            {
                if (transaction != null) await transaction.RollbackAsync();
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
            finally
            {
                if (transaction != null) await transaction.DisposeAsync();
                await con.CloseAsync();
            }
        }
        #endregion
        #region PARK DOC
        public async Task<IActionResult> PARK([FromBody] dynamic data, string OBJType)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("ErpConnection");
                ParkDoc generator = new ParkDoc();

                var parkdata = new Park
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

                // Assuming ParKDocument can be made async, otherwise keep as sync
                var result = await Task.Run(() => generator.ParKDocument(parkdata, connectionString));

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




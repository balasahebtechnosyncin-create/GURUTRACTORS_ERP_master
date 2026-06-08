using Microsoft.AspNetCore.Mvc;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using System.Security.Claims;
using System.Text.Json;
using TECHNOSYNCERP.Models;
using TECHNOSYNCERP.Services;

namespace TECHNOSYNCERP.Controllers
{
    public class ProductionController : Controller
    {
        private readonly IConfiguration _configuration;
        public ProductionController(ILogger<ProductionController> logger, IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task<IActionResult> GETBTNAUTH(string objtype)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("ErpConnection");
                string userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
                string query = @$"
            SELECT *
            FROM BtnAuth T0
            INNER JOIN Btn T1 ON T1.BtnID = T0.BtnID
            WHERE T0.ObjType = @ObjType AND T0.UserID = @UserID";

                var dataList = new List<Dictionary<string, object>>();

                await using (SqlConnection con = new SqlConnection(connectionString))
                {
                    await using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ObjType", objtype);
                        cmd.Parameters.AddWithValue("@UserID", userId);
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
        public async Task<IActionResult> Bom()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("BOM");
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
        public async Task<IActionResult> ProductionOrder()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("PO");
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
        public async Task<IActionResult> MillProduction()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("PMP");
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
        public async Task<IActionResult> FinishedGoods()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("PFG");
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
        public async Task<IActionResult> ProductionVoucher()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("PRODV");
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
        public async Task<IActionResult> GETBOMITEMLIST()
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("ErpConnection");
                string query = "EXEC [ItemMasterList_BOM] ''";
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
        public async Task<IActionResult> GETBOMITEMLISTROWITEMS()
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("ErpConnection");
                string query = "EXEC [ItemMasterList_BOM_ROW] ''";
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
        public async Task<IActionResult> BOMFINDMODE()
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            List<Dictionary<string, string>> List = new List<Dictionary<string, string>>();

            try
            {
                using (var con = new SqlConnection(connStr))
                {
                    string query = @"Select * FROM [Master_BillOfMaterialHead] order by BOMID desc";
                    using (var cmd = new SqlCommand(query, con))
                    {
                        await con.OpenAsync();
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    var obj = new Dictionary<string, string>();
                                    for (int i = 0; i < reader.FieldCount; i++)
                                    {
                                        obj[reader.GetName(i)] = reader.GetValue(i).ToString();
                                    }
                                    List.Add(obj);
                                }
                            }
                        }
                    }
                }
                return Json(List);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        } 
        public async Task<IActionResult> GETBOMROW(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            List<Dictionary<string, string>> headlist = new List<Dictionary<string, string>>();
            List<Dictionary<string, string>> rowlist = new List<Dictionary<string, string>>();

            var data = new {
                head = headlist,
                row= rowlist
            };

            try
            {
                using (var con = new SqlConnection(connStr))
                {
                    await con.OpenAsync();
                    
                    using (var cmd = new SqlCommand($"Select * FROM [Master_BillOfMaterialHead] where BOMID='{id}'", con))
                    {
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    var obj = new Dictionary<string, string>();
                                    for (int i = 0; i < reader.FieldCount; i++)
                                    {
                                        obj[reader.GetName(i)] = reader.GetValue(i).ToString();
                                    }
                                    headlist.Add(obj);
                                }
                            }
                        }
                    }
                    string query = @$"Select * FROM [Master_BillOfMaterialRow] where BOMID='{id}' ";
                    using (var cmd = new SqlCommand(query, con))
                    {
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    var obj = new Dictionary<string, string>();
                                    for (int i = 0; i < reader.FieldCount; i++)
                                    {
                                        obj[reader.GetName(i)] = reader.GetValue(i).ToString();
                                    }
                                    rowlist.Add(obj);
                                }
                            }
                        }
                    }
                }
                return Json(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> COPYFROMJOBIN(string doctype, string itemid)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                await con.OpenAsync();

                string query = @$"EXEC [dbo].[Document_CopyFromJobIn] '{doctype}','{itemid}'";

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
        public async Task<IActionResult> GETITEMBYID(string id)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("ErpConnection");
                string query = @$"EXEC ItemMasterList '', '{id}'";
                var dataList = new List<Dictionary<string, object>>();

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    await con.OpenAsync();

                  // // 1. Check if item exists in BOM
                  // using (SqlCommand checkCmd = new SqlCommand("SELECT 1 FROM [Master_BillOfMaterialHead] WHERE [ItemID] = @ItemID", con))
                  // {
                  //     checkCmd.Parameters.AddWithValue("@ItemID", id);
                  //     using (SqlDataReader rdr = checkawait cmd.ExecuteReaderAsync())
                  //     {
                  //         if (rdr.HasRows)
                  //         {
                  //             return Json(new { success = false, message = "This Item Already In Bill Of Material." });
                  //         }
                  //     }
                  // }

                    // 2. If not in BOM, execute stored procedure
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.CommandTimeout = 300;
                        using (SqlDataReader rdr = await cmd.ExecuteReaderAsync())
                        {
                            while (rdr.Read())
                            {
                                var row = new Dictionary<string, object>();
                                for (int i = 0; i < rdr.FieldCount; i++)
                                {
                                    string columnName = rdr.GetName(i);
                                    object value = rdr.IsDBNull(i) ? "" : rdr.GetValue(i);

                                    if (value is DateTime dateValue && dateValue.TimeOfDay == TimeSpan.Zero)
                                    {
                                        row[columnName] = dateValue.ToString("dd/MM/yyyy");
                                    }
                                    else
                                    {
                                        row[columnName] = value;
                                    }
                                }
                                dataList.Add(row);
                            }
                        }
                    }
                }

                return Json(new { success = true, message = dataList });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
     
        public async Task<IActionResult> GETITEMFROMBOM(string id)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("ErpConnection");
                string query = @$"  Select * FROM  Master_BillOfMaterialHead where BOMID ='{id}'";
                var dataList = new List<Dictionary<string, object>>();

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    await con.OpenAsync();

                    // 2. If not in BOM, execute stored procedure
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.CommandTimeout = 300;
                        using (SqlDataReader rdr = await cmd.ExecuteReaderAsync())
                        {
                            while (rdr.Read())
                            {
                                var row = new Dictionary<string, object>();
                                for (int i = 0; i < rdr.FieldCount; i++)
                                {
                                    string columnName = rdr.GetName(i);
                                    object value = rdr.IsDBNull(i) ? "" : rdr.GetValue(i);

                                    if (value is DateTime dateValue && dateValue.TimeOfDay == TimeSpan.Zero)
                                    {
                                        row[columnName] = dateValue.ToString("dd/MM/yyyy");
                                    }
                                    else
                                    {
                                        row[columnName] = value;
                                    }
                                }
                                dataList.Add(row);
                            }
                        }
                    }
                }

                return Json(new { success = true, message = dataList });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        public async Task<IActionResult> GETPRODUCTIONITENMHEADER(string ItemGroup)
        {
            try
            {
                string ConnectionString = _configuration.GetConnectionString("ErpConnection");
                string Query = @$"EXEC [ItemMasterList_ProductionHeader] 'A','','{ItemGroup}'";
                List<Dictionary<string, object>> dataList = new List<Dictionary<string, object>>();
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(Query, con))
                    {
                        await con.OpenAsync();
                        cmd.CommandText = Query;
                        cmd.CommandTimeout = 300;
                        SqlDataReader rdr = await cmd.ExecuteReaderAsync();
                        {
                            while (rdr.Read())
                            {
                                Dictionary<string, object> row = new Dictionary<string, object>();
                                for (int i = 0; i < rdr.FieldCount; i++)
                                {
                                    string columnName = rdr.GetName(i);
                                    object? value = rdr.IsDBNull(i) ? "" : rdr.GetValue(columnName);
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
                        con.Close();
                    }
                }
                return Json(dataList);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message.ToString());
            }
        }
        public async Task<IActionResult> GETPRODUCTIONITENMHEADERBYID(string id,string ItemGroup)
        {
            try
            {
                string ConnectionString = _configuration.GetConnectionString("ErpConnection");
                string Query = @$"EXEC [ItemMasterList_ProductionHeader] 'A','{id}','{ItemGroup}'";
                List<Dictionary<string, object>> dataList = new List<Dictionary<string, object>>();
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(Query, con))
                    {
                        await con.OpenAsync();
                        cmd.CommandText = Query;
                        cmd.CommandTimeout = 300;
                        SqlDataReader rdr = await cmd.ExecuteReaderAsync();
                        {
                            while (rdr.Read())
                            {
                                Dictionary<string, object> row = new Dictionary<string, object>();
                                for (int i = 0; i < rdr.FieldCount; i++)
                                {
                                    string columnName = rdr.GetName(i);
                                    object? value = rdr.IsDBNull(i) ? "" : rdr.GetValue(columnName);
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
                        con.Close();
                    }
                }
                return Json(dataList);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message.ToString());
            }
        }
        public async Task<IActionResult> GETPRODUCTIONITENMROW(string hid ,string ItemGroup)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            List<Dictionary<string, string>> List = new List<Dictionary<string, string>>();
            try
            {
                using (var con = new SqlConnection(connStr))
                {
                    string query = $"EXEC [ItemMasterList_ProductionRow] 'A','{hid}','','{ItemGroup}'";
                    using (var cmd = new SqlCommand(query, con))
                    {
                        await con.OpenAsync();
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    var obj = new Dictionary<string, string>();
                                    for (int i = 0; i < reader.FieldCount; i++)
                                    {
                                        obj[reader.GetName(i)] = reader.GetValue(i).ToString();
                                    }
                                    List.Add(obj);
                                }
                            }
                        }
                    }
                }
                return Json(List);
            }
            catch (Exception ex)
            {
                // Log exception here if using ILogger
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETPRODUCTIONITENMROWBYID(string id, string hid,string ItemGroup)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            List<Dictionary<string, string>> List = new List<Dictionary<string, string>>();
            try
            {
                using (var con = new SqlConnection(connStr))
                {
                    string query = $"EXEC [ItemMasterList_ProductionRow] 'A','{hid}','{id}','{ItemGroup}'";
                    using (var cmd = new SqlCommand(query, con))
                    {
                        await con.OpenAsync();
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    var obj = new Dictionary<string, string>();
                                    for (int i = 0; i < reader.FieldCount; i++)
                                    {
                                        obj[reader.GetName(i)] = reader.GetValue(i).ToString();
                                    }
                                    List.Add(obj);
                                }
                            }
                        }
                    }
                }
                return Json(List);
            }
            catch (Exception ex)
            {
                // Log exception here if using ILogger
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETMILLPRODORDERDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            List<Dictionary<string, string>> List = new List<Dictionary<string, string>>();

            try
            {
                using (var con = new SqlConnection(connStr))
                {
                    string query = @$"EXEC GET_NextDocNumber '{id}','Prodution_MillProductionHead'";
                    using (var cmd = new SqlCommand(query, con))
                    {
                        await con.OpenAsync();
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    var obj = new Dictionary<string, string>();
                                    for (int i = 0; i < reader.FieldCount; i++)
                                    {
                                        obj[reader.GetName(i)] = reader.GetValue(i).ToString();
                                    }
                                    List.Add(obj);
                                }
                            }
                        }
                    }
                }
                return Json(List);
            }
            catch (Exception ex)
            {
                // Log exception here if using ILogger
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETPRODORDERDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            List<Dictionary<string, string>> List = new List<Dictionary<string, string>>();

            try
            {
                using (var con = new SqlConnection(connStr))
                {
                    string query = @$"EXEC GET_NextDocNumber '{id}','Prodution_ProdutionOrderHead'";
                    using (var cmd = new SqlCommand(query, con))
                    {
                        await con.OpenAsync();
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    var obj = new Dictionary<string, string>();
                                    for (int i = 0; i < reader.FieldCount; i++)
                                    {
                                        obj[reader.GetName(i)] = reader.GetValue(i).ToString();
                                    }
                                    List.Add(obj);
                                }
                            }
                        }
                    }
                }
                return Json(List);
            }
            catch (Exception ex)
            {
                // Log exception here if using ILogger
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETPRODVOUTUREOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            List<Dictionary<string, string>> List = new List<Dictionary<string, string>>();

            try
            {
                using (var con = new SqlConnection(connStr))
                {
                    string query = @$"EXEC GET_NextDocNumber '{id}','Prodution_ProdutionVoucherHead'";
                    using (var cmd = new SqlCommand(query, con))
                    {
                        await con.OpenAsync();
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    var obj = new Dictionary<string, string>();
                                    for (int i = 0; i < reader.FieldCount; i++)
                                    {
                                        obj[reader.GetName(i)] = reader.GetValue(i).ToString();
                                    }
                                    List.Add(obj);
                                }
                            }
                        }
                    }
                }
                return Json(List);
            }
            catch (Exception ex)
            {
                // Log exception here if using ILogger
                return StatusCode(500, new { error = ex.Message });
            }
        } 
        public async Task<IActionResult> GETFINISHEDGOODSDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            List<Dictionary<string, string>> List = new List<Dictionary<string, string>>();

            try
            {
                using (var con = new SqlConnection(connStr))
                {
                    string query = @$"EXEC GET_NextDocNumber '{id}','Prodution_FinishedGoodsHead'";
                    using (var cmd = new SqlCommand(query, con))
                    {
                        await con.OpenAsync();
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    var obj = new Dictionary<string, string>();
                                    for (int i = 0; i < reader.FieldCount; i++)
                                    {
                                        obj[reader.GetName(i)] = reader.GetValue(i).ToString();
                                    }
                                    List.Add(obj);
                                }
                            }
                        }
                    }
                }
                return Json(List);
            }
            catch (Exception ex)
            {
                // Log exception here if using ILogger
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETITEMPRODUCTIONORDER()
        {
            try
            {
                string ConnectionString = _configuration.GetConnectionString("ErpConnection");
                string Query = @$"SELECT * FROM Master_BillOfMaterialHead T0";
                List<Dictionary<string, object>> dataList = new List<Dictionary<string, object>>();
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(Query, con))
                    {
                        await con.OpenAsync();
                        cmd.CommandText = Query;
                        cmd.CommandTimeout = 300;
                        SqlDataReader rdr = await cmd.ExecuteReaderAsync();
                        {
                            while (rdr.Read())
                            {
                                Dictionary<string, object> row = new Dictionary<string, object>();
                                for (int i = 0; i < rdr.FieldCount; i++)
                                {
                                    string columnName = rdr.GetName(i);
                                    object? value = rdr.IsDBNull(i) ? "" : rdr.GetValue(columnName);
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
                        con.Close();
                    }
                }
                return Json(dataList);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message.ToString());
            }
        }
        public async Task<IActionResult> GETBPPARTNER(string type)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            List<Dictionary<string, string>> List = new List<Dictionary<string, string>>();

            try
            {
                using (var con = new SqlConnection(connStr))
                {
                    string query = @$"EXEC GET_BusinessPartner '{type}'";
                    using (var cmd = new SqlCommand(query, con))
                    {
                        await con.OpenAsync();
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    var obj = new Dictionary<string, string>();
                                    for (int i = 0; i < reader.FieldCount; i++)
                                    {
                                        obj[reader.GetName(i)] = reader.GetValue(i).ToString();
                                    }
                                    List.Add(obj);
                                }
                            }
                        }
                    }
                }
                return Json(List);
            }
            catch (Exception ex)
            {
                // Log exception here if using ILogger
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> FINDMODE(string doctype, string docid, string refno, string fromdate, string todate, string docEntry)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            List<Dictionary<string, string>> header = new List<Dictionary<string, string>>();
            List<Dictionary<string, string>> row = new List<Dictionary<string, string>>();
            var newobj = new
            {
                header = header,
                row = row,
            };
            try
            {
                using (var con = new SqlConnection(connStr))
                {
                    string query = @$"EXEC [FindDocHeader] '{doctype}','{docEntry}','{docid}','{refno}','{fromdate}','{todate}','',''";
                    using (var cmd = new SqlCommand(query, con))
                    {
                        await con.OpenAsync();
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    var obj = new Dictionary<string, string>();
                                    for (int i = 0; i < reader.FieldCount; i++)
                                    {
                                        obj[reader.GetName(i)] = reader.GetValue(i).ToString();
                                    }
                                    header.Add(obj);
                                }
                            }
                        }
                    }
                    if (docEntry != "" || docEntry != null)
                    {
                        string query1 = @$"EXEC [FindDocRow] '{doctype}','{docEntry}'";
                        using (var cmd = new SqlCommand(query1, con))
                        {
                            using (var reader = await cmd.ExecuteReaderAsync())
                            {
                                if (reader.HasRows)
                                {
                                    while (reader.Read())
                                    {
                                        var obj = new Dictionary<string, string>();
                                        for (int i = 0; i < reader.FieldCount; i++)
                                        {
                                            obj[reader.GetName(i)] = reader.GetValue(i).ToString();
                                        }
                                        row.Add(obj);
                                    }
                                }
                            }
                        }
                    }
                }
                return Json(newobj);
            }
            catch (Exception ex)
            {
                // Log exception here if using ILogger
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> ValidateBomItem(string HeaderItem, string RowItem)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("ErpConnection");

                string query = @"
                    SELECT COUNT(*)
FROM Master_BillOfMaterialHead T0
INNER JOIN Master_BillOfMaterialRow T1 
    ON T0.BOMID = T1.BOMID   AND T1.ItemID = @RowItem
WHERE T0.ItemID = @HeaderItem";

                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@HeaderItem", HeaderItem);
                    cmd.Parameters.AddWithValue("@RowItem", RowItem);

                    await con.OpenAsync();
                    int result = Convert.ToInt16( await cmd.ExecuteScalarAsync());

                    if (result >0)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "This Item BOM is already created."
                        });
                    }
                    else
                    {
                        return Json(new
                        {
                            success = true,
                            message = "BOM does not exist. You can proceed."
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
        public async Task<IActionResult> COPYFROM(string doctype, string docid, string refno, string fromdate, string todate, string docEntry, string ledgercode, string status)
        {
            if (status == null)
                status = "";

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

                // Document_CopyToHeader
                string query = @$"EXEC [Document_CopyToHeader] '{doctype}','{docEntry}','{docid}','{refno}','{fromdate}','{todate}','','','{ledgercode}','{status}'";
                await using (var cmd = new SqlCommand(query, con))
                await using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var obj = new Dictionary<string, string>();
                        for (int i = 0; i < reader.FieldCount; i++)
                            obj[reader.GetName(i)] = reader.GetValue(i).ToString();
                        header.Add(obj);
                    }
                }

                // Document_CopyToRow
                if (!string.IsNullOrWhiteSpace(docEntry))
                {
                    string query1 = @$"EXEC [Document_CopyToRow] '{doctype}','{docEntry}','O'";
                    await using (var cmd = new SqlCommand(query1, con))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var obj = new Dictionary<string, string>();
                            for (int i = 0; i < reader.FieldCount; i++)
                                obj[reader.GetName(i)] = reader.GetValue(i).ToString();
                            row.Add(obj);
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
        public async Task<IActionResult> GETPROCESS()
        {
            string connectionString = _configuration.GetConnectionString("ErpConnection");

            var list = new List<Process1>();

            try
            {
                string query = "SELECT * FROM [Master_Process]";

                await using (SqlConnection con = new SqlConnection(connectionString))
                {
                    await con.OpenAsync();
                    await using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        var reader = await cmd.ExecuteReaderAsync();
                        while (await reader.ReadAsync())
                        {
                            string status = reader["IsActive"]?.ToString();

                            list.Add(new Process1
                            {
                                ProID = Convert.ToInt32(reader["ProID"]),
                                ProName = reader["ProName"].ToString(),
                                // SAFE CONVERSION
                                IsActive = status == "1" || status == "A" || status == "true"
                            });
                        }
                    }
                }

                return Json(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        [HttpPost]

        #region CREATE BOM
        public async Task<IActionResult> CREATEBOM([FromBody] BOM data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype);
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            SqlConnection con = null;
            try
            {
                con = new SqlConnection(connectionString);
                await con.OpenAsync();
                transaction = con.BeginTransaction();
                bool isNewAuditDoc = string.IsNullOrEmpty(data.header.BOMID);

                // Process Header
                var header = data.header;
                // Common audit fields
                header.UpdatedDate = DateTime.Now;
                header.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                header.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                Genrate_Query generator = new Genrate_Query();
                string query;

                if (string.IsNullOrEmpty(header.BOMID))
                {
                    // New record
                    header.CreatedDate = DateTime.Now;
                    header.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    header.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                    header.BOMID = null;
                    query = generator.GenerateInsertQuery(header, "[Master_BillOfMaterialHead]", "BOMID");
                }
                else
                {
                    // Update record
                    query = generator.GenerateUpdateQuery(header, "[Master_BillOfMaterialHead]", "BOMID", header.BOMID, "");
                }

                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    // Get the ID if it was an insert
                    if (string.IsNullOrEmpty(header.BOMID))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.BOMID = (await cmd.ExecuteScalarAsync())?.ToString();
                    }
                }

                // Process Lines only if they exist
                if (data.lines != null && data.lines.Length > 0)
                {
                    for (int i = 0; i < data.lines.Length; i++)
                    {
                        var line = data.lines[i];
                        // Common audit fields
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                        line.BOMID = data.header.BOMID;

                        string lineQuery;

                        if (string.IsNullOrEmpty(line.ID))
                        {
                            // New record
                            line.CreatedDate = DateTime.Now;
                            line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                            line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                            line.ID = null;
                            lineQuery = generator.GenerateInsertQuery(line, "[Master_BillOfMaterialRow]", "ID");
                        }
                        else
                        {
                            lineQuery = generator.GenerateUpdateQuery(line, "[Master_BillOfMaterialRow]", "ID", line.ID, "");
                        }

                        using (SqlCommand cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                        }
                    }
                }

                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "BOM", header.BOMID, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                transaction.Commit();
                return Json(new { Success = true, DocEntry = data.header.BOMID, Message = "Document Saved Succesfully...!" });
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
                con?.Close();
                con?.Dispose();
            }
        }
        public async Task<IActionResult> DELETEBOM(string id)
        {
            string ConnectionString = _configuration.GetConnectionString("ErpConnection");
            try
            {


                string Query = "Delete from [Master_BillOfMaterialRow] where BOMID='" + id + "' Delete from [Master_BillOfMaterialHead] where BOMID='" + id + "' ";
                List<Dictionary<string, object>> dataList = new List<Dictionary<string, object>>();
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(Query, con))
                    {
                        await con.OpenAsync();
                        cmd.CommandText = Query;
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                        SqlDataReader rdr = await cmd.ExecuteReaderAsync();
                        con.Close();
                    }
                }
                return Json(new { success = true, message = " BOM  Deleted Successfully..!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message.ToString());
            }
        }
        public async Task<IActionResult> DELETEBOMITEM(string id)
        {
            string ConnectionString = _configuration.GetConnectionString("ErpConnection");
            try
            {

                string Query = "Delete from [Master_BillOfMaterialRow] where ID='" + id + "' ";
                List<Dictionary<string, object>> dataList = new List<Dictionary<string, object>>();
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(Query, con))
                    {
                        await con.OpenAsync();
                        cmd.CommandText = Query;
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                        SqlDataReader rdr = await cmd.ExecuteReaderAsync();
                        con.Close();
                    }
                }
                return Json(new { success = true, message = " Item  Deleted Successfully..!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message.ToString());
            }
        }
        #endregion
        #region PROCESS

        #endregion
        #region CREATE PRODUCTION ORDER 
        public async Task<IActionResult> CREATEPRODUCTIONORDER([FromBody] PRODUCTIONORDER data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype);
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

                // Process Header
                var header = data.header;
                // Common audit fields
                header.UpdatedDate = DateTime.Now;
                header.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                header.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                header.OpenQty = header.Quantity;
                Genrate_Query generator = new Genrate_Query();
                string query;

                if (string.IsNullOrEmpty(header.DocEntry))
                {
                    // New record
                    header.CreatedDate = DateTime.Now;
                    header.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    header.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                    header.DocEntry = null;

                    using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Prodution_ProdutionOrderHead'", con, transaction))
                    {
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    header.Docnum = reader["Message"].ToString();
                                }
                            }
                        }
                    }
                    query = generator.GenerateInsertQuery(header, "[Prodution_ProdutionOrderHead]", "DocEntry");
                }
                else
                {
                    // Update record
                    query = generator.GenerateUpdateQuery(header, "[Prodution_ProdutionOrderHead]", "DocEntry", header.DocEntry, "");
                }

                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    // Get the ID if it was an insert
                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync())?.ToString();
                    }
                }
                int Linenum = 1;
                // Process Lines only if they exist
                if (data.lines != null && data.lines.Length > 0)
                {
                    for (int i = 0; i < data.lines.Length; i++)
                    {
                        var line = data.lines[i];
                        // Common audit fields
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = data.header.DocEntry;
                        line.LineNum = Linenum;
                        
                        string lineQuery;

                        if (string.IsNullOrEmpty(line.ID))
                        {
                            // New record
                            line.CreatedDate = DateTime.Now;
                            line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                            line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                            line.ID = null;
                            lineQuery = generator.GenerateInsertQuery(line, "[Prodution_ProdutionOrderRow]", "ID");
                        }
                        else
                        {
                            lineQuery = generator.GenerateUpdateQuery(line, "[Prodution_ProdutionOrderRow]", "ID", line.ID, "");
                        }

                        using (SqlCommand cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                        }
                        Linenum++;
                    }
                }
                if(data.header.Status=="R"){
                    using (SqlCommand cmd = new SqlCommand($"EXEC [Insert_InvtoryStock] '{data.header.DocEntry}','PROD'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        using (var rdr = await cmd.ExecuteReaderAsync())
                        {
                            if (rdr.HasRows)
                            {
                                while (rdr.Read())
                                {
                                    // Assuming column names are "Success" and "Message"
                                    string success = rdr["Success"].ToString();
                                    string message = rdr["Message"].ToString();

                                    if (!string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
                                    {
                                        transaction?.Rollback();
                                        return StatusCode(500, $"An error occurred: {message}");
                                    }
                                }
                            }
                        }
                    }
                    using (SqlCommand cmd = new SqlCommand($"Update  Prodution_ProdutionOrderHead  Set DocStatus='C' ,Status ='C'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }
                }

                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "PRODUCTIONORDER", data.header.DocEntry, actionAudit, User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier), User.FindFirstValue(System.Security.Claims.ClaimTypes.Name));
                transaction.Commit();
                return Json(new { Success = true, DocEntry = data.header.DocEntry, Message = "Document Saved Succesfully...!" });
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
                con?.Close();
                con?.Dispose();
            }
        }
        public async Task<IActionResult> DELETEPRODUCTIONORDER(string id)
        {
            string ConnectionString = _configuration.GetConnectionString("ErpConnection");
            try
            {

              
                List<Dictionary<string, object>> dataList = new List<Dictionary<string, object>>();
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    await con.OpenAsync();

                    string Q1 = @$"SELECT * from Prodution_ProdutionVoucherHead WHERE BaseEntry ='{id}' ";
                    using (var cmd = new SqlCommand(Q1, con))
                    {
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (reader.HasRows)
                            {
                               return StatusCode(500,"Document Can Not Be Delete ,It Has Refrance By Production Voucher.");
                            }
                        }
                    }


                    string Query = "Delete From Attachments where ObjType ='PROD' and DocId='" + id + "' Delete from [Prodution_ProdutionOrderRow] where DocEntry='" + id + "' Delete from [Prodution_ProdutionOrderHead] where DocEntry='" + id + "' ";
                    using (SqlCommand cmd = new SqlCommand(Query, con))
                    {
                        cmd.CommandText = Query;
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                        SqlDataReader rdr = await cmd.ExecuteReaderAsync();
                        con.Close();
                    }
                }
                return Json(new { success = true, message = " Production Order  Deleted Successfully..!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message.ToString());
            }
        }
        public async Task<IActionResult> DELETEPRODUCTIONORDERITEM(string id)
        {
            string ConnectionString = _configuration.GetConnectionString("ErpConnection");
            try
            {

                string Query = "Delete from [Prodution_ProdutionOrderRow] where ID='" + id + "' ";
                List<Dictionary<string, object>> dataList = new List<Dictionary<string, object>>();
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(Query, con))
                    {
                        await con.OpenAsync();
                        cmd.CommandText = Query;
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                        SqlDataReader rdr = await cmd.ExecuteReaderAsync();
                        con.Close();
                    }
                }
                return Json(new { success = true, message = " Item  Deleted Successfully..!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message.ToString());
            }
        }
        #endregion
        #region CREATE MILL PRODUCTION ORDER
        public async Task<IActionResult> CREATEMILLPRODUCTION([FromBody] MILLPRODUCTION data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype);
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

                // Process Header
                var header = data.header;
                // Common audit fields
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

                    using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Prodution_MillProductionHead'", con, transaction))
                    {
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    header.Docnum = reader["Message"].ToString();
                                }
                            }
                        }
                    }
                    query = generator.GenerateInsertQuery(header, "[Prodution_MillProductionHead]", "DocEntry");
                }
                else
                {
                    // Update record
                    query = generator.GenerateUpdateQuery(header, "[Prodution_MillProductionHead]", "DocEntry", header.DocEntry, "");
                }

                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    // Get the ID if it was an insert
                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync())?.ToString();
                    }
                }
                int Linenum = 1;
                // Process Lines only if they exist
                if (data.lines != null && data.lines.Length > 0)
                {
                    for (int i = 0; i < data.lines.Length; i++)
                    {
                        var line = data.lines[i];
                        // Common audit fields
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = data.header.DocEntry;
                        line.LineNum = Linenum;
                        string lineQuery;

                        if (string.IsNullOrEmpty(line.ID))
                        {
                            // New record
                            line.CreatedDate = DateTime.Now;
                            line.CretedByUId =User.FindFirstValue(ClaimTypes.NameIdentifier);
                            line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                            line.ID = null;
                            lineQuery = generator.GenerateInsertQuery(line, "[Prodution_MillProductionRow]", "ID");
                        }
                        else
                        {
                            lineQuery = generator.GenerateUpdateQuery(line, "[Prodution_MillProductionRow]", "ID", line.ID, "");
                        }

                        using (SqlCommand cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                        }
                    }
                    Linenum++;
                }
                using (SqlCommand cmd = new SqlCommand($"EXEC [Insert_InvtoryStock] '{data.header.DocEntry}','PROD'", con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    using (var rdr = await cmd.ExecuteReaderAsync())
                    {
                        if (rdr.HasRows)
                        {
                            while (rdr.Read())
                            {
                                // Assuming column names are "Success" and "Message"
                                string success = rdr["Success"].ToString();
                                string message = rdr["Message"].ToString();

                                if (!string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
                                {
                                    transaction?.Rollback();
                                    return StatusCode(500, $"An error occurred: {message}");
                                }
                            }
                        }
                    }
                }
                                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "PRODUCTIONORDER", data.header.DocEntry, "Deleted", User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier), User.FindFirstValue(System.Security.Claims.ClaimTypes.Name));
                
                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "MILLPRODUCTION", data.header.DocEntry, actionAudit, User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier), User.FindFirstValue(System.Security.Claims.ClaimTypes.Name));
                transaction.Commit();
                return Json(new { Success = true, DocEntry = data.header.DocEntry, Message = "Document Saved Succesfully...!" });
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
                con?.Close();
                con?.Dispose();
            }
        }
        public async Task<IActionResult> DELETEMILLPRODUCTION(string id)
        {
            string ConnectionString = _configuration.GetConnectionString("ErpConnection");
            try
            {

              
                List<Dictionary<string, object>> dataList = new List<Dictionary<string, object>>();
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    await con.OpenAsync();

                  

                    string Query = "Delete From Attachments where ObjType ='PMP' and DocId='" + id + "' Delete from [Prodution_MillProductionRow] where DocEntry='" + id + "' Delete from [Prodution_MillProductionHead] where DocEntry='" + id + "' ";
                    using (SqlCommand cmd = new SqlCommand(Query, con))
                    {
                        cmd.CommandText = Query;
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                        SqlDataReader rdr = await cmd.ExecuteReaderAsync();
                        con.Close();
                    }
                }
                return Json(new { success = true, message = " Production Order  Deleted Successfully..!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message.ToString());
            }
        }
        public async Task<IActionResult> DELETEMILLPRODUCTIONITEM(string id)
        {
            string ConnectionString = _configuration.GetConnectionString("ErpConnection");
            try
            {

                string Query = "Delete from [Prodution_MillProductionRow] where ID='" + id + "' ";
                List<Dictionary<string, object>> dataList = new List<Dictionary<string, object>>();
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(Query, con))
                    {
                        await con.OpenAsync();
                        cmd.CommandText = Query;
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                        SqlDataReader rdr = await cmd.ExecuteReaderAsync();
                        con.Close();
                    }
                }
                return Json(new { success = true, message = " Item  Deleted Successfully..!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message.ToString());
            }
        }
        #endregion
        #region CREATE FINISHED GOODS
        public async Task<IActionResult> CERATEFINISHEDGOODS([FromBody] FINISHEDGOOGDSPRODUCTION data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype);
            }
            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            SqlConnection con = null;
            try
            {
                con = new SqlConnection(connectionString);
                await con.OpenAsync();
                transaction = con.BeginTransaction();

                // Process Header
                var header = data.header;
                // Common audit fields
                header.UpdatedDate = DateTime.Now;
                header.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                header.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                Genrate_Query generator = new Genrate_Query();
                string query;

                if (string.IsNullOrEmpty(header.DocEntry))
                {
                    // New record
                    header.CreatedDate = DateTime.Now;
                    header.CretedByUId =User.FindFirstValue(ClaimTypes.NameIdentifier);
                    header.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                    header.DocEntry = null;

                    using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Prodution_FinishedGoodsHead'", con, transaction))
                    {
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    header.Docnum = reader["Message"].ToString();
                                }
                            }
                        }
                    }
                    query = generator.GenerateInsertQuery(header, "[Prodution_FinishedGoodsHead]", "DocEntry");
                }
                else
                {
                    // Update record
                    query = generator.GenerateUpdateQuery(header, "[Prodution_FinishedGoodsHead]", "DocEntry", header.DocEntry, "");
                }

                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    // Get the ID if it was an insert
                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync())?.ToString();
                    }
                }
                int Linenum = 1;
                // Process Lines only if they exist
                if (data.lines != null && data.lines.Length > 0)
                {
                    for (int i = 0; i < data.lines.Length; i++)
                    {
                        var line = data.lines[i];
                        // Common audit fields
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = data.header.DocEntry;
                        line.LineNum = Linenum;
                        string lineQuery;

                        if (string.IsNullOrEmpty(line.ID))
                        {
                            // New record
                            line.CreatedDate = DateTime.Now;
                            line.CretedByUId =User.FindFirstValue(ClaimTypes.NameIdentifier);
                            line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                            line.ID = null;
                            lineQuery = generator.GenerateInsertQuery(line, "[Prodution_FinishedGoodsRow]", "ID");
                        }
                        else
                        {
                            lineQuery = generator.GenerateUpdateQuery(line, "[Prodution_FinishedGoodsRow]", "ID", line.ID, "");
                        }

                        using (SqlCommand cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                        }
                    }
                    Linenum++;
                }
                using (SqlCommand cmd = new SqlCommand($"EXEC [Insert_InvtoryStock] '{data.header.DocEntry}','PFG'", con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    using (var rdr = await cmd.ExecuteReaderAsync())
                    {
                        if (rdr.HasRows)
                        {
                            while (rdr.Read())
                            {
                                // Assuming column names are "Success" and "Message"
                                string success = rdr["Success"].ToString();
                                string message = rdr["Message"].ToString();

                                if (!string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
                                {
                                    transaction?.Rollback();
                                    return StatusCode(500, $"An error occurred: {message}");
                                }
                            }
                        }
                    }
                }
                                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "MILLPRODUCTION", data.header.DocEntry, "Deleted", User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier), User.FindFirstValue(System.Security.Claims.ClaimTypes.Name));
                transaction.Commit();
                return Json(new { Success = true, DocEntry = data.header.DocEntry, Message = "Document Saved Succesfully...!" });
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
                con?.Close();
                con?.Dispose();
            }
        }
        public async Task<IActionResult> DELETEFINISHEDGOODS(string id)
        {
            string ConnectionString = _configuration.GetConnectionString("ErpConnection");
            try
            {


                List<Dictionary<string, object>> dataList = new List<Dictionary<string, object>>();
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    await con.OpenAsync();



                    string Query = "Delete From Attachments where ObjType ='PFG' and DocId='" + id + "' Delete from [Prodution_FinishedGoodsRow] where DocEntry='" + id + "' Delete from [Prodution_FinishedGoodsHead] where DocEntry='" + id + "' ";
                    using (SqlCommand cmd = new SqlCommand(Query, con))
                    {
                        cmd.CommandText = Query;
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                        SqlDataReader rdr = await cmd.ExecuteReaderAsync();
                        con.Close();
                    }
                }
                return Json(new { success = true, message = " Document Deleted Successfully..!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message.ToString());
            }
        }
        public async Task<IActionResult> DELETEFINISHEDGOODSITEM(string id)
        {
            string ConnectionString = _configuration.GetConnectionString("ErpConnection");
            try
            {

                string Query = "Delete from [Prodution_FinishedGoodsRow] where ID='" + id + "' ";
                List<Dictionary<string, object>> dataList = new List<Dictionary<string, object>>();
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(Query, con))
                    {
                        await con.OpenAsync();
                        cmd.CommandText = Query;
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                        SqlDataReader rdr = await cmd.ExecuteReaderAsync();
                        con.Close();
                    }
                }
                return Json(new { success = true, message = " Item  Deleted Successfully..!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message.ToString());
            }
        }
        #endregion
        #region CREATE PRODUCTION VOUCHER 
        public async Task<IActionResult> CERATEPRODUCTIONVOUCHER([FromBody] PRODUCTIONVOUCHER data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype);
            }
            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            SqlConnection con = null;
            try
            {
                con = new SqlConnection(connectionString);
                await con.OpenAsync();
                transaction = con.BeginTransaction();

                // Process Header
                var header = data.header;
                // Common audit fields
                header.UpdatedDate = DateTime.Now;
                header.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                header.UpdatedByUId =User.FindFirstValue(ClaimTypes.NameIdentifier);
                header.OpenQty = header.Quantity;
                Genrate_Query generator = new Genrate_Query();
                string query;

                if (string.IsNullOrEmpty(header.DocEntry))
                {
                    // New record
                    header.CreatedDate = DateTime.Now;
                    header.CretedByUId =User.FindFirstValue(ClaimTypes.NameIdentifier);
                    header.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                    header.DocEntry = null;
                    using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Prodution_ProdutionVoucherHead'", con, transaction))
                    {
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    header.Docnum = reader["Message"].ToString();
                                }
                            }
                        }
                    }
                    query = generator.GenerateInsertQuery(header, "[Prodution_ProdutionVoucherHead]", "DocEntry");
                }
                else
                {
                    // Update record
                    query = generator.GenerateUpdateQuery(header, "[Prodution_ProdutionVoucherHead]", "DocEntry", header.DocEntry, "");
                }

                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    // Get the ID if it was an insert
                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync())?.ToString();
                    }
                }
                int Linenum = 1;
                // Process Lines only if they exist
                if (data.lines != null && data.lines.Length > 0)
                {
                    for (int i = 0; i < data.lines.Length; i++)
                    {
                        var line = data.lines[i];
                        // Common audit fields
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId =User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = data.header.DocEntry;
                        line.LineNum = Linenum;
                        line.AcctCode = "10";
                        line.OpenQuantity = line.Quantity;
                        string lineQuery;

                        if (string.IsNullOrEmpty(line.ID))
                        {
                            // New record
                            line.CreatedDate = DateTime.Now;
                            line.CretedByUId =User.FindFirstValue(ClaimTypes.NameIdentifier);
                            line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                            line.ID = null;
                            lineQuery = generator.GenerateInsertQuery(line, "[Prodution_ProdutionVoucherRow]", "ID");
                        }
                        else
                        {
                            lineQuery = generator.GenerateUpdateQuery(line, "[Prodution_ProdutionVoucherRow]", "ID", line.ID, "");
                        }

                        using (SqlCommand cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                        }
                    Linenum++;
                    }
                }

               //if (data.header.Status == "O")
               //{
                using (SqlCommand cmd = new SqlCommand($"EXEC [Insert_InvtoryStock] '{data.header.DocEntry}','PRODV'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        using (var rdr = await cmd.ExecuteReaderAsync())
                        {
                            if (rdr.HasRows)
                            {
                                while (rdr.Read())
                                {
                                    // Assuming column names are "Success" and "Message"
                                    string success = rdr["Success"].ToString();
                                    string message = rdr["Message"].ToString();

                                    if (!string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
                                    {
                                        transaction?.Rollback();
                                        return StatusCode(500, $"An error occurred: {message}");
                                    }
                                }
                            }
                        }
                    //  }
                    var openqty = 0;
                    using (var cmd1 = new SqlCommand(@$"Select OpenQty FROM Prodution_ProdutionOrderHead Where DocEntry ='{header.BaseEntry}'", con, transaction))
                    {
                        using (var reader1 = await cmd1.ExecuteReaderAsync())
                        {
                            if (reader1.HasRows)
                            {
                                while (reader1.Read())
                                {
                                    openqty = Convert.ToInt16(reader1["OpenQty"]);
                                }
                            }
                        }
                    }
                    var baseopenqty = openqty - Convert.ToInt16(header.Quantity);
                    using (SqlCommand cmd1 = new SqlCommand($"Update  [Prodution_ProdutionOrderHead] Set [OpenQty] ='{Math.Abs(baseopenqty)}'  Where DocEntry ='{header.BaseEntry}' ", con, transaction))
                    {
                        cmd1.CommandTimeout = 300;
                        await cmd1.ExecuteNonQueryAsync();
                    }
                    if (Math.Abs(baseopenqty) <=0)
                    {
                        using (SqlCommand cmd1 = new SqlCommand($"Update  Prodution_ProdutionOrderHead  Set DocStatus='C' ,Status ='C' where DocEntry='{header.BaseEntry}'", con, transaction))
                        {
                            cmd1.CommandTimeout = 300;
                            await cmd1.ExecuteNonQueryAsync();
                        }
                    }
                    using (SqlCommand cmd1 = new SqlCommand($"Update  Prodution_ProdutionVoucherHead  Set Status ='C' where DocEntry='{header.DocEntry}'", con, transaction))
                    {
                        cmd1.CommandTimeout = 300;
                        await cmd1.ExecuteNonQueryAsync();
                    }
                }
                // Update Open Quantity
                string[] updateQueries =
                {
                    @$"EXEC UpdateOpenQuantity 'Jobwork_JobworkIn_Row','Jobwork_JobworkIn_Head','Prodution_ProdutionVoucherHead','Prodution_ProdutionVoucherRow','{header.DocEntry}'",
                };
                foreach (var uq in updateQueries)
                {
                    await using var cmd = new SqlCommand(uq, con, transaction);
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                }
                transaction.Commit();
                return Json(new { Success = true, DocEntry = data.header.DocEntry, Message = "Document Saved Succesfully...!" });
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
                con?.Close();
                con?.Dispose();
            }
        }
        public async Task<IActionResult> DELETEPRODUCTIONVOUCHER(string id, string baseentry)
        {
            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            await using (SqlConnection con = new SqlConnection(connectionString))
            {
                await con.OpenAsync();
                transaction = con.BeginTransaction();
                // Transaction Notification
                TransactionNotification tnl = new TransactionNotification();
                var resp = await tnl.CallNotification("PRODV", "D", id, "", con, (SqlTransaction)transaction);
                if (!resp.Success)
                {
                    await transaction.RollbackAsync();
                    return StatusCode(500, $"Error From TN: {resp.Message}");
                }
                try
                    {
                        // 1. UPDATE Query
                        string updateQuery = @$"UPDATE [Prodution_ProdutionOrderHead]
                                       SET [OpenQty] = Quantity,
                                           [DocStatus] = 'O',
                                           [Status] = 'P'
                                       WHERE DocEntry = '{baseentry}'";

                        await using (SqlCommand cmd1 = new SqlCommand(updateQuery, con, transaction))
                        {
                            cmd1.CommandTimeout = 300;

                            await cmd1.ExecuteNonQueryAsync();
                        }

                    int validation = 0;
                    int DocNum = 0;
                    string message = "This Document Has Reference ";

                    string[] tables = new[]
                    {
                        "Sale_SaleDelivery_Row,Sale_SaleDelivery_Head,PRODV,Sales Delivery" 
                    };

                    foreach (var t in tables)
                    {
                        var parts = t.Split(',');

                        string query1 = @"EXEC Document_CheckBaseDocEntry 
                             @RowTable,@HeadTable,@DocEntry,@ObjType";

                        await using var cmd1 = new SqlCommand(query1, con, (SqlTransaction)transaction);

                        cmd1.Parameters.AddWithValue("@RowTable", parts[0]);
                        cmd1.Parameters.AddWithValue("@HeadTable", parts[1]);
                        cmd1.Parameters.AddWithValue("@DocEntry", id);
                        cmd1.Parameters.AddWithValue("@ObjType", parts[2]);

                        await using var reader = await cmd1.ExecuteReaderAsync();

                        if (await reader.ReadAsync())
                        {
                            validation = Convert.ToInt16(reader["RESULT"]);
                            DocNum = Convert.ToInt32(reader["Docnum"]);

                            if (validation > 0)
                            {
                                message += $" In {parts[3]}, Document No {DocNum} !";

                                await reader.CloseAsync();
                                await transaction.RollbackAsync();

                                return Json(new { success = false, message });
                            }
                        }

                        await reader.CloseAsync();
                    }

                    // 2. Execute Stored Procedure
                    await using (SqlCommand cmd2 = new SqlCommand("Delete_Production_Voucher", con, transaction))
                        {
                            cmd2.CommandType = CommandType.StoredProcedure;
                            cmd2.Parameters.AddWithValue("@DocEntry", id);
                            cmd2.CommandTimeout = 300;

                            await cmd2.ExecuteNonQueryAsync();
                        }

                        // ? Commit if everything succeeds
                        await transaction.CommitAsync();

                        return Json(new { success = true, message = "Production Voucher Deleted Successfully..!" });
                    }
                    catch (Exception ex)
                    {
                        // ? Rollback if anything fails
                        await transaction.RollbackAsync();

                        return StatusCode(500, ex.Message);
                    }
            }
        }
        public async Task<IActionResult> DELETEPRODUCTIONVOUCHERITEM(string id)
        {
            string ConnectionString = _configuration.GetConnectionString("ErpConnection");
            try
            {

                string Query = "Delete from [Prodution_ProdutionVoucherRow] where ID='" + id + "' ";
                List<Dictionary<string, object>> dataList = new List<Dictionary<string, object>>();
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(Query, con))
                    {
                        await con.OpenAsync();
                        cmd.CommandText = Query;
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                        SqlDataReader rdr = await cmd.ExecuteReaderAsync();
                        con.Close();
                    }
                }
                return Json(new { success = true, message = " Item  Deleted Successfully..!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message.ToString());
            }
        }
        #endregion
        #region CREATE PROCESS MASTER
        public async Task<IActionResult> CREATEPROCESS([FromBody] Process1 Data)
        {
            string connectionString = _configuration.GetConnectionString("ErpConnection");

            try
            {
                Data.CreatedDate = DateTime.Now;
                Data.UpdatedDate = DateTime.Now;
                Data.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                Data.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                Data.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                Data.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                string query = @"
        INSERT INTO [Master_Process]
        (ProName, IsActive, CretedByUId, CretedByUName, CreatedDate, UpdatedByUId, UpdatedByUName, UpdatedDate)
        VALUES
        (@ProName, @IsActive, @CretedByUId, @CretedByUName, @CreatedDate, @UpdatedByUId, @UpdatedByUName, @UpdatedDate);
        SELECT SCOPE_IDENTITY();
        ";

                string lastId = "";

                await using (SqlConnection con = new SqlConnection(connectionString))
                {
                    await con.OpenAsync();
                    await using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ProName", Data.ProName);
                        cmd.Parameters.AddWithValue("@IsActive", Data.IsActive);
                        cmd.Parameters.AddWithValue("@CretedByUId", Data.CretedByUId);
                        cmd.Parameters.AddWithValue("@CretedByUName", Data.CretedByUName);
                        cmd.Parameters.AddWithValue("@CreatedDate", Data.CreatedDate);
                        cmd.Parameters.AddWithValue("@UpdatedByUId", Data.UpdatedByUId);
                        cmd.Parameters.AddWithValue("@UpdatedByUName", Data.UpdatedByUName);
                        cmd.Parameters.AddWithValue("@UpdatedDate", Data.UpdatedDate);

                        object result = await cmd.ExecuteScalarAsync();
                        lastId = result?.ToString();
                    }
                }

                return Json(new { Success = true, LastId = lastId, Message = "Process Added Successfully!" });
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    return Conflict("Duplicate record exists.");

                return StatusCode(500, ex.Message);
            }
        }
        public async Task<IActionResult> UPDATEPROCESS([FromBody] Process1 Data)
        {
            string connectionString = _configuration.GetConnectionString("ErpConnection");

            try
            {
                Data.UpdatedDate = DateTime.Now;
                Data.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                Data.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                string query = @"
        UPDATE [Master_Process]
        SET 
            ProName = @ProName,
            IsActive = @IsActive,
            UpdatedByUId = @UpdatedByUId,
            UpdatedByUName = @UpdatedByUName,
            UpdatedDate = @UpdatedDate
        WHERE ProID = @ProID
        ";

                await using (SqlConnection con = new SqlConnection(connectionString))
                {
                    await con.OpenAsync();
                    await using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ProID", Data.ProID);
                        cmd.Parameters.AddWithValue("@ProName", Data.ProName);
                        cmd.Parameters.AddWithValue("@IsActive", Data.IsActive);
                        cmd.Parameters.AddWithValue("@UpdatedByUId", Data.UpdatedByUId);
                        cmd.Parameters.AddWithValue("@UpdatedByUName", Data.UpdatedByUName);
                        cmd.Parameters.AddWithValue("@UpdatedDate", Data.UpdatedDate);

                        await cmd.ExecuteNonQueryAsync();
                    }
                }

                return Json(new { Success = true, LastId = Data.ProID, Message = "Process Updated Successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        public async Task<IActionResult> DELETEPROCESS([FromBody] Process1 Data)
        {
            string connectionString = _configuration.GetConnectionString("ErpConnection");

            try
            {
                string query = "DELETE FROM [Master_Process] WHERE ProID = @ProID";

                await using (SqlConnection con = new SqlConnection(connectionString))
                {
                    await con.OpenAsync();
                    await using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ProID", Data.ProID);
                        await cmd.ExecuteNonQueryAsync();
                    }
                }

                return Json(new { Success = true, Message = "Process Deleted Successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        #endregion
        #region PARK DOC
        public async Task<IActionResult> PARK([FromBody] dynamic data, string OBJType)
        {
            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            SqlConnection con = null;
            try
            {
                ParkDoc Gnrator = new ParkDoc();
                var parkdata = new Park() { };
                parkdata.OBJType = OBJType;
                parkdata.DocEntry = null;
                parkdata.CreatedDate = DateTime.Now;
                parkdata.CretedByUId =User.FindFirstValue(ClaimTypes.NameIdentifier);
                parkdata.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                parkdata.Payload = JsonSerializer.Serialize(data).ToString();
                parkdata.RefNo = data.header.ItemCode;
                parkdata.DocumentDate = DateTime.Now;
                return Json(Gnrator.ParKDocument(parkdata, connectionString));
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }
        #endregion
    }
}










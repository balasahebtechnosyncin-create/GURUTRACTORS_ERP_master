using Microsoft.AspNetCore.Mvc;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Security.Claims;
using System.Text.Json;
using TECHNOSYNCERP.Models;
using TECHNOSYNCERP.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TECHNOSYNCERP.Controllers
{
    public class SalesController : Controller
    {
        private readonly IConfiguration _configuration;
        public SalesController(ILogger<SalesController> logger, IConfiguration configuration)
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
        public async Task<IActionResult> SalesQuotation()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("SQ");
                if (responce is JsonResult jsonResult && jsonResult.Value is List<Dictionary<string, object>> dataList)
                {
                    if (dataList.Count > 0)
                    {
                        ViewBag.BtnAuth = dataList;
                    }
                }
                ViewBag.DLCData = null;
                // Get DLC (Layout Configuration) data
                var dlcResponse = await GETLAYCOFIG("SQ");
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
        public async Task<IActionResult> SalesOrder()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("SO");
                if (responce is JsonResult jsonResult && jsonResult.Value is List<Dictionary<string, object>> dataList)
                {
                    if (dataList.Count > 0)
                    {
                        ViewBag.BtnAuth = dataList;
                    }
                }
                ViewBag.DLCData = null;
                // Get DLC (Layout Configuration) data
                var dlcResponse = await GETLAYCOFIG("SO");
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
        public async Task<IActionResult> SalesInvoice()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("SI");
                if (responce is JsonResult jsonResult && jsonResult.Value is List<Dictionary<string, object>> dataList)
                {
                    if (dataList.Count > 0)
                    {
                        ViewBag.BtnAuth = dataList;
                    }
                }
                ViewBag.DLCData = null;
                // Get DLC (Layout Configuration) data
                var dlcResponse = await GETLAYCOFIG("SI");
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
        public async Task<IActionResult> SalesTaxInvoice()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("STI");
                if (responce is JsonResult jsonResult && jsonResult.Value is List<Dictionary<string, object>> dataList)
                {
                    if (dataList.Count > 0)
                    {
                        ViewBag.BtnAuth = dataList;
                    }
                }
                ViewBag.DLCData = null;
                // Get DLC (Layout Configuration) data
                var dlcResponse = await GETLAYCOFIG("STI");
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
        public async Task<IActionResult> DeliveryNote()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("SD");
                if (responce is JsonResult jsonResult && jsonResult.Value is List<Dictionary<string, object>> dataList)
                {
                    if (dataList.Count > 0)
                    {
                        ViewBag.BtnAuth = dataList;
                    }
                }
                ViewBag.DLCData = null;
                // Get DLC (Layout Configuration) data
                var dlcResponse = await GETLAYCOFIG("SD");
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
        public async Task<IActionResult> SalesReturn()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("SR");
                if (responce is JsonResult jsonResult && jsonResult.Value is List<Dictionary<string, object>> dataList)
                {
                    if (dataList.Count > 0)
                    {
                        ViewBag.BtnAuth = dataList;
                    }
                }
                ViewBag.DLCData = null;
                // Get DLC (Layout Configuration) data
                var dlcResponse = await GETLAYCOFIG("SR");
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
        public async Task<IActionResult> CreditNote()
        {
            if (!string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("SCN");
                if (responce is JsonResult jsonResult && jsonResult.Value is List<Dictionary<string, object>> dataList)
                {
                    if (dataList.Count > 0)
                    {
                        ViewBag.BtnAuth = dataList;
                    }
                }
                ViewBag.DLCData = null;
                // Get DLC (Layout Configuration) data
                var dlcResponse = await GETLAYCOFIG("SCN");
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
        private async Task<List<Dictionary<string, string>>> GetNextDocNumberAsync(string id, string docType)
        {
            var list = new List<Dictionary<string, string>>();
            var connStr = _configuration.GetConnectionString("ErpConnection");

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = "EXEC GET_NextDocNumber @Id, @DocType";

                await using var cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@DocType", docType);

                await con.OpenAsync();
                await using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var obj = new Dictionary<string, string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        obj[reader.GetName(i)] = reader.GetValue(i).ToString();
                    }
                    list.Add(obj);
                }
            }
            catch
            {
                throw; // Let the controller handle the error
            }

            return list;
        }
        public async Task<IActionResult> GETSALEQUOTATIONDOCNUM(string id)
        {
            try
            {
                var result = await GetNextDocNumberAsync(id, "Sale_SaleQuotation_Head");
                return Json(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETSALERETURNDOCNUM(string id)
        {
            try
            {
                var result = await GetNextDocNumberAsync(id, "Sale_SaleReturn_Head");
                return Json(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETSALEORDERDOCNUM(string id)
        {
            try
            {
                var result = await GetNextDocNumberAsync(id, "Sale_SaleOrder_Head");
                return Json(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETSALEDELIVERYDOCNUM(string id)
        {
            try
            {
                var result = await GetNextDocNumberAsync(id, "Sale_SaleDelivery_Head");
                return Json(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETSALEINVOICEDOCNUM(string id)
        {
            try
            {
                var result = await GetNextDocNumberAsync(id, "Sale_SaleInvoice_Head");
                return Json(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETSALETAXINVOICEDOCNUM(string id)
        {
            try
            {
                var result = await GetNextDocNumberAsync(id, "Sale_SalesTaxInvoice_Head");
                return Json(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETSALECREADITENOTEDOCNUM(string id)
        {
            try
            {
                var result = await GetNextDocNumberAsync(id, "Sale_SaleCreditNote_Head");
                return Json(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        public async Task<IActionResult> GETDELIVERYITEM(string Id)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("ErpConnection");
                string query = @$"Exec GET_Dilevey_Items  @Itemid";
                var dataList = new List<Dictionary<string, object>>();
                await using (SqlConnection con = new SqlConnection(connectionString))
                {
                    await using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Itemid", Id);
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
        public async Task<IActionResult> CHECKOVERDUE(string Id)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("ErpConnection");
                string query = @$"Exec GET_CustomerOverDue  @LedgerID";
                var dataList = new List<Dictionary<string, object>>();
                await using (SqlConnection con = new SqlConnection(connectionString))
                {
                    await using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@LedgerID", Id);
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
        public async Task<IActionResult> FINDMODE(string doctype, string docid, string refno, string fromdate, string todate, string docEntry)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var header = new List<Dictionary<string, string>>();
            var row = new List<Dictionary<string, string>>();
            var freight = new List<Dictionary<string, string>>();
            var payment = new List<Dictionary<string, string>>();

            var newobj = new
            {
                header,
                row,
                payment,
                freight
            };

            try
            {
                await using var con = new SqlConnection(connStr);
                await con.OpenAsync();

                // FindDocHeader
                string query = @$"EXEC [FindDocHeader] '{doctype}','{docEntry}','{docid}','{refno}','{fromdate}','{todate}','',''";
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

                // Payments based on doc type
                if (!string.IsNullOrWhiteSpace(docEntry))
                {
                    if (doctype == "STI")
                    {
                        string query1 = @$" SELECT * FROM [Accounts_Receipt_Head] T2 INNER JOIN [Accounts_Receipt_Row] T1 
                                    ON T1.DocEntry = T2.DocEntry AND T1.BaseDocEntry = '{docEntry}' AND T1.BaseObjType = '{doctype}';";
                        await using (var cmd = new SqlCommand(query1, con))
                        await using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                    obj[reader.GetName(i)] = reader.GetValue(i).ToString();
                                payment.Add(obj);
                            }
                        }
                    }
                    else if (doctype == "SR")
                    {
                        string query1 = @$" SELECT * FROM [Accounts_Wallet_Payment_Head] T2 INNER JOIN [Accounts_Wallet_Payment_Row] T1 
                                    ON T1.DocEntry = T2.DocEntry AND T1.BaseDocEntry = '{docEntry}' AND T1.BaseObjType = '{doctype}';";
                        await using (var cmd = new SqlCommand(query1, con))
                        await using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                    obj[reader.GetName(i)] = reader.GetValue(i).ToString();
                                payment.Add(obj);
                            }
                        }
                    }
                    else if (doctype == "SD")
                    {
                        string query1 = @$" SELECT * FROM [Accounts_Wallet_Receipt_Head] T2 INNER JOIN [Accounts_Wallet_Receipt_Row] T1 
                                    ON T1.DocEntry = T2.DocEntry AND T1.BaseDocEntry = '{docEntry}' AND T1.BaseObjType = '{doctype}';";
                        await using (var cmd = new SqlCommand(query1, con))
                        await using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                    obj[reader.GetName(i)] = reader.GetValue(i).ToString();
                                payment.Add(obj);
                            }
                        }
                    }
                    else if (doctype == "SCN")
                    {
                        string query1 = @$" SELECT * FROM [Accounts_Payment_Head] T2 INNER JOIN [Accounts_Payment_Row] T1 
                        ON T1.DocEntry = T2.DocEntry AND T1.BaseDocEntry = '{docEntry}' AND T1.BaseObjType = '{doctype}';";
                        await using (var cmd = new SqlCommand(query1, con))
                        await using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var obj = new Dictionary<string, string>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                    obj[reader.GetName(i)] = reader.GetValue(i).ToString();
                                payment.Add(obj);
                            }
                        }
                    }
                }

                // Rows
                if (!string.IsNullOrWhiteSpace(docEntry))
                {
                    string query1 = @$"EXEC [FindDocRow] '{doctype}','{docEntry}'";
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

                // Freight
                if (!string.IsNullOrWhiteSpace(docEntry))
                {
                    string query1 = @$"EXEC [FindDocFreight] '{doctype}','{docEntry}'";
                    await using (var cmd = new SqlCommand(query1, con))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var obj = new Dictionary<string, string>();
                            for (int i = 0; i < reader.FieldCount; i++)
                                obj[reader.GetName(i)] = reader.GetValue(i).ToString();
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

                // FindDocFreight
                if (!string.IsNullOrWhiteSpace(docEntry))
                {
                    string query1 = @$"EXEC [FindDocFreight] '{doctype}','{docEntry}'";
                    await using (var cmd = new SqlCommand(query1, con))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var obj = new Dictionary<string, string>();
                            for (int i = 0; i < reader.FieldCount; i++)
                                obj[reader.GetName(i)] = reader.GetValue(i).ToString();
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
        public async Task<IActionResult> GETEWAYBILLJSON(string docentry)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");

            var billLists = new List<Dictionary<string, object>>();

            try
            {
                await using (var con = new SqlConnection(connStr))
                {
                    await con.OpenAsync();

                    // ---------------------------------------------------------
                    // 1?? CALL FIRST STORED PROCEDURE (Header)
                    // ---------------------------------------------------------
                    var headerQuery = @$"EXEC [GET_EwayBillHeaderDetails] '{docentry}'";

                    Dictionary<string, object> header = null;

                    await using (var cmd = new SqlCommand(headerQuery, con))
                    await using (var rdr = await cmd.ExecuteReaderAsync())
                    {
                        if (await rdr.ReadAsync())
                        {
                            header = new Dictionary<string, object>();

                            for (int i = 0; i < rdr.FieldCount; i++)
                            {
                                header[rdr.GetName(i)] = await rdr.IsDBNullAsync(i)
                                    ? ""
                                    : rdr[i];
                            }
                        }
                    }

                    if (header == null)
                        return Json(new { message = "No header found" });

                    // ---------------------------------------------------------
                    // 2?? CALL SECOND STORED PROCEDURE (Row Items)
                    // ---------------------------------------------------------
                    var rowQuery = @$"EXEC [GET_EwayBillRowDetails] '{docentry}'";

                    var itemList = new List<Dictionary<string, object>>();

                    await using (var cmd = new SqlCommand(rowQuery, con))
                    await using (var rdr = await cmd.ExecuteReaderAsync())
                    {
                        while (await rdr.ReadAsync())
                        {
                            var row = new Dictionary<string, object>();

                            for (int i = 0; i < rdr.FieldCount; i++)
                            {
                                row[rdr.GetName(i)] = await rdr.IsDBNullAsync(i)
                                    ? ""
                                    : rdr[i];
                            }

                            itemList.Add(row);
                        }
                    }

                    // ---------------------------------------------------------
                    // 3?? COMBINE HEADER + ITEMS INTO REQUIRED FORMAT
                    // ---------------------------------------------------------

                    header["itemList"] = itemList;

                    // Create final structure:
                    var final = new
                    {
                        version = "1.0.0621",
                        billLists = new List<object> { header }
                    };

                    return Json(final);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPost]
        public async Task<string> GETBILLTOSTATECODE(string id)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("ErpConnection");

                await using var con = new SqlConnection(connectionString);
                string query = @"
                    SELECT T3.GstCode
                    FROM LedgerGroup T1
                    INNER JOIN LedgerAddress T2 ON T2.LedgerID = T1.ID
                    INNER JOIN StateMaster T3 ON T2.Stat_Id = T3.Stat_Id
                    WHERE T2.AdresType = 'B' AND T1.ID= @Id";

                await using var cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);

                await con.OpenAsync();

                await using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    // Use the column alias or name directly (no table prefix needed)
                    return reader["GstCode"]?.ToString() ?? string.Empty;
                }

                // If no record is found, return null or empty string
                return string.Empty;
            }
            catch
            {
                throw; // Let the controller handle the error
            }
        }
        public async Task<string> GSTCOMPSTATECODE()
        {
            try
            {
                var connectionString = _configuration.GetConnectionString("ErpConnection");

                await using var con = new SqlConnection(connectionString);
                const string query = @"
                       SELECT TOP 1 T1.GstCode
                       FROM CompanyMaster T0
                       INNER JOIN StateMaster T1 ON T0.Stat_Id = T1.Stat_Id";

                await using var cmd = new SqlCommand(query, con);
                await con.OpenAsync();
                var result = await cmd.ExecuteScalarAsync();

                return result?.ToString() ?? string.Empty;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        #region SALES QUOTATION

        public async Task<IActionResult> CREATESALESQUOT([FromBody] SALESQUOT data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype);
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
         


                var compstateid = ""; 
                string query1 = "Select Stat_Id FROM CompanyMaster";
                using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                    cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                    compstateid = (await cmd.ExecuteScalarAsync()).ToString();
                }

                var bpstateid = "";
                string query2 = "Select Stat_Id FROM CompanyMaster";
                using (SqlCommand cmd = new SqlCommand(query1, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                    cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                    compstateid = (await cmd.ExecuteScalarAsync()).ToString();
                }

                var header = data.header;
                bool isNewAuditDoc = string.IsNullOrEmpty(header.DocEntry);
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

                    using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Sale_SaleQuotation_Head'", con, transaction))
                    {
                        await using var reader = await cmd.ExecuteReaderAsync();
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }

                    query = generator.GenerateInsertQuery(header, " [Sale_SaleQuotation_Head]", "DocEntry");
                }
                else
                {
                    query = generator.GenerateUpdateQuery(header, "[Sale_SaleQuotation_Head]", "DocEntry", header.DocEntry, "");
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


                string billtostatecode = await GETBILLTOSTATECODE(header.LedgerID);
                string companystatecode = await GSTCOMPSTATECODE();
                // Process Lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    using (SqlCommand cmd = new SqlCommand($"Delete from [Sale_SaleQuotation_Row] where DocEntry = '{header.DocEntry}'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    int lineNumber = 1;
                    foreach (var line in data.lines)
                    {
                        if (!string.IsNullOrWhiteSpace(line.TaxCode))
                        {
                            if (billtostatecode == companystatecode)
                            {
                                // For state code 27: only GST@ is valid
                                if (!line.TaxCode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{line.TaxCode}' for Item Code {line.ItemCode} (Line No: {lineNumber}). Only GST is allowed. ");
                                }
                            }
                            else
                            {
                                // For all other state codes: GST@ not allowed, IGST@ or UTGST@ is fine
                                if (line.TaxCode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{line.TaxCode}' for Item Code {line.ItemCode} (Line No: {lineNumber}). Only IGST or UTGST Allowed.");
                                }
                            }
                        }
                        else
                        {
                            if (transaction != null) await transaction.RollbackAsync();
                            return StatusCode(500,
                                $"Missing Tax Code for Item Code {line.ItemCode} (Line No: {lineNumber}).");
                        }



                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;
                        line.LineNum = lineNumber;
                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;

                        string lineQuery = generator.GenerateInsertQuery(line, "[Sale_SaleQuotation_Row]", "ID");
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
                        var res = await tnl.CallNotification("SQ", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                        lineNumber++;
                    }
                }

                // Process Freight
                if (data.freight != null && data.freight.Length > 0 && data.header.FreightTotal > 0)
                {
                    using (SqlCommand cmd = new SqlCommand($"Delete from [Sale_SaleQuotation_Freight] where DocEntry = '{header.DocEntry}'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }


                    foreach (var line in data.freight)
                    {
                        string taxcode = "";
                        using (var cmd = new SqlCommand(@$"select TaxCode from TaxCode_Mst where TaxCodeId = '{line.TaxCodeId}'", con, transaction))
                        {
                            await using var reader = await cmd.ExecuteReaderAsync();
                            while (await reader.ReadAsync())
                            {
                                taxcode = reader["TaxCode"].ToString();
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(taxcode))
                        {
                            if (billtostatecode == companystatecode)
                            {
                                // For state code 27: only GST@ is valid
                                if (!taxcode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{taxcode}' for  {line.Name}  Only GST is allowed. ");
                                }
                            }
                            else
                            {
                                // For all other state codes: GST@ not allowed, IGST@ or UTGST@ is fine
                                if (taxcode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{taxcode}' for  {line.Name}  Only IGST or UTGST Allowed.");
                                }
                            }
                        }
                        else
                        {
                            if (transaction != null) await transaction.RollbackAsync();
                            return StatusCode(500,
                                $"Missing Tax Code for  {line.Name} .");
                        }
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;
                        line.Name = null;
                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;

                        string lineQuery = generator.GenerateInsertQuery(line, "[Sale_SaleQuotation_Freight]", "ID");
                        using (SqlCommand cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                        }
                    }
                }
                var resp = await tnl.CallNotification("SQ", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await AuditLogHelper.LogActionAsync(con, transaction, "Sales Quotation", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                await transaction.CommitAsync();
                return Json(new { Success = true, DocEntry = header.DocEntry, Message = "Document saved successfully." });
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
                transaction?.Dispose();
                if (con != null) await con.DisposeAsync();
            }
        }
        public async Task<IActionResult> DELETESALECHQUOT(string id)
        {
            if (string.IsNullOrEmpty(id))
                return Json(new { success = false, message = "ID cannot be empty" });

            string connectionString = _configuration.GetConnectionString("ErpConnection");

            await using var con = new SqlConnection(connectionString);
            await con.OpenAsync();

            await using var transaction = await con.BeginTransactionAsync();
            TransactionNotification tnl = new TransactionNotification();
            var resp = await tnl.CallNotification("SQ", "D", id, "", con, (SqlTransaction)transaction);
            if (!resp.Success)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, $"Error From TN: {resp.Message}");
            }
            try
            {
                int validation = 0;
                int DocNum = 0;
                string message = "This Document Has Reference ";

                string[] tables =
                {
            "Sale_SaleOrder_Row,Sale_SaleOrder_Head,SQ,Sales Order",
            "Sale_SaleDelivery_Row,Sale_SaleDelivery_Head,SQ,Sales Delivery Note",
            "Sale_SaleInvoice_Row,Sale_SaleInvoice_Head,SQ,Sales Invoice"
        };

                foreach (var t in tables)
                {
                    var parts = t.Split(',');

                    string query = @"EXEC Document_CheckBaseDocEntry
                             @RowTable,@HeadTable,@DocEntry,@ObjType";

                    await using var cmd = new SqlCommand(query, con, (SqlTransaction)transaction);

                    cmd.Parameters.Add("@RowTable", SqlDbType.NVarChar).Value = parts[0];
                    cmd.Parameters.Add("@HeadTable", SqlDbType.NVarChar).Value = parts[1];
                    cmd.Parameters.Add("@DocEntry", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@ObjType", SqlDbType.NVarChar).Value = parts[2];

                    await using var reader = await cmd.ExecuteReaderAsync();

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

                string deleteQuery = @"
        DELETE FROM Sale_SaleQuotation_Freight WHERE DocEntry = @id;
        DELETE FROM Sale_SaleQuotation_Row WHERE DocEntry = @id;
        DELETE FROM Sale_SaleQuotation_Head WHERE DocEntry = @id;";

                await using (var cmd = new SqlCommand(deleteQuery, con, (SqlTransaction)transaction))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    cmd.CommandTimeout = 300;

                    await cmd.ExecuteNonQueryAsync();
                }

               

                                await AuditLogHelper.LogActionAsync(con, transaction, "Sales Quotation", id, "Deleted", User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier), User.FindFirstValue(System.Security.Claims.ClaimTypes.Name));
                await transaction.CommitAsync();

                return Json(new { success = true, message = "Document Deleted Successfully!" });
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();

                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while processing your request."
                });
            }
        }
        #endregion
        #region SALES ORDER
        public async Task<IActionResult> CREATESALESORDER([FromBody] SALESORDER data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype);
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

                var header = data.header;
                bool isNewAuditDoc = string.IsNullOrEmpty(header.DocEntry);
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

                    using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Sale_SaleOrder_Head'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }

                    query = generator.GenerateInsertQuery(header, " [Sale_SaleOrder_Head]", "DocEntry");
                }
                else
                {
                    query = generator.GenerateUpdateQuery(header, "[Sale_SaleOrder_Head]", "DocEntry", header.DocEntry, "");
                }

                using (var cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                    }
                }
                string billtostatecode = await GETBILLTOSTATECODE(header.LedgerID);
                string companystatecode = await GSTCOMPSTATECODE();
                // Process Lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    using (var cmd = new SqlCommand($"Delete from [Sale_SaleOrder_Row] where DocEntry = '{header.DocEntry}'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }
                  
                    int lineNumber = 1;
                    foreach (var line in data.lines)
                    {

                        if (!string.IsNullOrWhiteSpace(line.TaxCode))
                        {
                            if (billtostatecode == companystatecode)
                            {
                                // For state code 27: only GST@ is valid
                                if (!line.TaxCode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{line.TaxCode}' for Item Code {line.ItemCode} (Line No: {lineNumber}). Only GST is allowed. ");
                                }
                            }
                            else
                            {
                                // For all other state codes: GST@ not allowed, IGST@ or UTGST@ is fine
                                if (line.TaxCode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{line.TaxCode}' for Item Code {line.ItemCode} (Line No: {lineNumber}). Only IGST or UTGST Allowed.");
                                }
                            }
                        }
                        else
                        {
                            if (transaction != null) await transaction.RollbackAsync();
                            return StatusCode(500,
                                $"Missing Tax Code for Item Code {line.ItemCode} (Line No: {lineNumber}).");
                        }
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;
                        line.LineNum =lineNumber;

                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;

                        string lineQuery = generator.GenerateInsertQuery(line, "[Sale_SaleOrder_Row]", "ID");
                        using (var cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }
                        var res = await tnl.CallNotification("SO", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }

                        lineNumber++;
                    }
                }

                // Process Freight
                if (data.freight != null && data.freight.Length > 0 && data.header.FreightTotal > 0)
                {
                    using (var cmd = new SqlCommand($"Delete from [Sale_SaleOrder_Freight] where DocEntry = '{header.DocEntry}'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    foreach (var line in data.freight)
                    {
                        string taxcode = "";
                        using (var cmd = new SqlCommand(@$"select TaxCode from TaxCode_Mst where TaxCodeId = '{line.TaxCodeId}'", con, transaction))
                        {
                            await using var reader = await cmd.ExecuteReaderAsync();
                            while (await reader.ReadAsync())
                            {
                                taxcode = reader["TaxCode"].ToString();
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(taxcode))
                        {
                            if (billtostatecode == companystatecode)
                            {
                                // For state code 27: only GST@ is valid
                                if (!taxcode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{taxcode}' for  {line.Name}  Only GST is allowed. ");
                                }
                            }
                            else
                            {
                                // For all other state codes: GST@ not allowed, IGST@ or UTGST@ is fine
                                if (taxcode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{taxcode}' for  {line.Name}  Only IGST or UTGST Allowed.");
                                }
                            }
                        }
                        else
                        {
                            if (transaction != null) await transaction.RollbackAsync();
                            return StatusCode(500,
                                $"Missing Tax Code for  {line.Name} .");
                        }
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;
                        line.Name = null;

                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;

                        string lineQuery = generator.GenerateInsertQuery(line, "[Sale_SaleOrder_Freight]", "ID");
                        using (var cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                        }
                    }
                }

                string Query = @$"EXEC UpdateOpenQuantity 'Sale_SaleQuotation_Row','Sale_SaleQuotation_Head','Sale_SaleOrder_Head','Sale_SaleOrder_Row','{header.DocEntry}'";
                using (var cmd = new SqlCommand(Query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                }
                var resp = await tnl.CallNotification("SO", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }

                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await AuditLogHelper.LogActionAsync(con, transaction, "Sales Order", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                await transaction.CommitAsync();
                return Json(new { Success = true, DocEntry = header.DocEntry, Message = "Document saved successfully." });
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
                transaction?.Dispose();
                if (con != null) await con.DisposeAsync();
            }
        }

        public async Task<IActionResult> DELETESALECHORDER(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return Json(new { success = false, message = "ID cannot be empty" });
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");

            await using var con = new SqlConnection(connectionString);
            await con.OpenAsync();

            await using var transaction = await con.BeginTransactionAsync();
            // Transaction Notification
            TransactionNotification tnl = new TransactionNotification();

            var resp = await tnl.CallNotification("SO", "D", id, "", con, (SqlTransaction)transaction);

            if (!resp.Success)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, $"Error From TN: {resp.Message}");
            }
            try
            {
                int validation = 0;
                int DocNum = 0;
                string message = "This Document Has Reference ";

                string[] tables = new[]
                {
                    "Sale_SaleDelivery_Row,Sale_SaleDelivery_Head,SO,Sales Delivery Note",
                    "Sale_SaleInvoice_Row,Sale_SaleInvoice_Head,SO,Sales Invoice"
                };

                foreach (var t in tables)
                {
                    var parts = t.Split(',');

                    string query = @"EXEC Document_CheckBaseDocEntry 
                             @RowTable,@HeadTable,@DocEntry,@ObjType";

                    await using var cmd = new SqlCommand(query, con, (SqlTransaction)transaction);

                    cmd.Parameters.AddWithValue("@RowTable", parts[0]);
                    cmd.Parameters.AddWithValue("@HeadTable", parts[1]);
                    cmd.Parameters.AddWithValue("@DocEntry", id);
                    cmd.Parameters.AddWithValue("@ObjType", parts[2]);

                    await using var reader = await cmd.ExecuteReaderAsync();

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

                // Delete Sales Order
                await using (var cmd = new SqlCommand("Delete_SalesOrder", con, (SqlTransaction)transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DocEntry", id);
                    cmd.CommandTimeout = 300;

                    await cmd.ExecuteNonQueryAsync();
                }

                

                                await AuditLogHelper.LogActionAsync(con, transaction, "Sales Order", id, "Deleted", User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier), User.FindFirstValue(System.Security.Claims.ClaimTypes.Name));
                await transaction.CommitAsync();

                return Json(new { success = true, message = "Document Deleted Successfully!" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        #endregion
        #region SALES DELIVERY
        public async Task<IActionResult> CREATESALESDELIVERY([FromBody] SALESDELIVERY data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype);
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

                var header = data.header;
                bool isNewAuditDoc = string.IsNullOrEmpty(header.DocEntry);
                var receipt = data.payment;
                header.AppliedAmount = 0;
                header.BalanceDue = header.NETTotal;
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

                    using var cmdGet = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Sale_SaleDelivery_Head'", con, transaction);
                    await using var reader = await cmdGet.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        header.Docnum = reader["Message"].ToString();
                    }

                    query = generator.GenerateInsertQuery(header, " [Sale_SaleDelivery_Head]", "DocEntry");
                }
                else
                {
                    query = generator.GenerateUpdateQuery(header, "[Sale_SaleDelivery_Head]", "DocEntry", header.DocEntry, "");
                }

                using (var cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();

                    if (string.IsNullOrEmpty(header.DocEntry))
                    {
                        cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                        header.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                    }
                }
                string billtostatecode = await GETBILLTOSTATECODE(header.LedgerID);
                string companystatecode = await GSTCOMPSTATECODE();
                // Process Lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    using (var cmd = new SqlCommand($@"
                             DELETE FROM Inventory_Stock where ObjType ='SD' AND DocEntry ='{header.DocEntry}'
                             Delete from [Sale_SaleDelivery_Row] where DocEntry = '{header.DocEntry}'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }


                    int lineNumber = 1;
                    foreach (var line in data.lines)
                    {
                        if (!string.IsNullOrWhiteSpace(line.TaxCode))
                        {
                            if (billtostatecode == companystatecode)
                            {
                                // For state code 27: only GST@ is valid
                                if (!line.TaxCode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{line.TaxCode}' for Item Code {line.ItemCode} (Line No: {lineNumber}). Only GST is allowed. ");
                                }
                            }
                            else
                            {
                                // For all other state codes: GST@ not allowed, IGST@ or UTGST@ is fine
                                if (line.TaxCode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{line.TaxCode}' for Item Code {line.ItemCode} (Line No: {lineNumber}). Only IGST or UTGST Allowed.");
                                }
                            }
                        }
                        else
                        {
                            if (transaction != null) await transaction.RollbackAsync();
                            return StatusCode(500,
                                $"Missing Tax Code for Item Code {line.ItemCode} (Line No: {lineNumber}).");
                        }
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;
                        line.LineNum = lineNumber;
                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;

                        string lineQuery = generator.GenerateInsertQuery(line, "[Sale_SaleDelivery_Row]", "ID");
                        using (var cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmd.ExecuteScalarAsync()).ToString();
                            }
                        }
                        var res = await tnl.CallNotification("SD", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                        lineNumber++;
                    }
                }

                // Process Freight
                if (data.freight != null && data.freight.Length > 0 && data.header.FreightTotal > 0)
                {
                    using (var cmd = new SqlCommand($@"
                           
                            Delete from [Sale_SaleDelivery_Freight] where DocEntry = '{header.DocEntry}'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    foreach (var line in data.freight)
                    {
                        string taxcode = "";
                        using (var cmd = new SqlCommand(@$"select TaxCode from TaxCode_Mst where TaxCodeId = '{line.TaxCodeId}'", con, transaction))
                        {
                            await using var reader = await cmd.ExecuteReaderAsync();
                            while (await reader.ReadAsync())
                            {
                                taxcode = reader["TaxCode"].ToString();
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(taxcode))
                        {
                            if (billtostatecode == companystatecode)
                            {
                                // For state code 27: only GST@ is valid
                                if (!taxcode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{taxcode}' for  {line.Name}  Only GST is allowed. ");
                                }
                            }
                            else
                            {
                                // For all other state codes: GST@ not allowed, IGST@ or UTGST@ is fine
                                if (taxcode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{taxcode}' for  {line.Name}  Only IGST or UTGST Allowed.");
                                }
                            }
                        }
                        else
                        {
                            if (transaction != null) await transaction.RollbackAsync();
                            return StatusCode(500,
                                $"Missing Tax Code for  {line.Name} .");
                        }
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;
                        line.Name = null;
                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;

                        string lineQuery = generator.GenerateInsertQuery(line, "[Sale_SaleDelivery_Freight]", "ID");
                        using (var cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                        }
                    }
                }

                string query1 = @$"EXEC UpdateOpenQuantity 'Sale_SaleQuotation_Row','Sale_SaleQuotation_Head','Sale_SaleDelivery_Head','Sale_SaleDelivery_Row','{header.DocEntry}'";
                using (var cmd = new SqlCommand(query1, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                }

                string query2 = @$"EXEC UpdateOpenQuantity 'Sale_SaleOrder_Row','Sale_SaleOrder_Head','Sale_SaleDelivery_Head','Sale_SaleDelivery_Row','{header.DocEntry}'";
                using (var cmd = new SqlCommand(query2, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                }

                string query3 = @$"EXEC UpdateOpenQuantity 'Prodution_ProdutionVoucherRow','Prodution_ProdutionVoucherHead','Sale_SaleDelivery_Head','Sale_SaleDelivery_Row','{header.DocEntry}'";
                using (var cmd = new SqlCommand(query3, con, transaction))
                {
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                }
                // Delivery Stock
                await using (var cmdStock = new SqlCommand($"EXEC [Insert_InvtoryStock] '{header.DocEntry}','SD'", con, transaction))
                await using (var rdr = await cmdStock.ExecuteReaderAsync())
                {
                    while (await rdr.ReadAsync())
                    {
                        string success = rdr["success"].ToString();
                        string message = rdr["message"].ToString();
                        if (!string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
                        {
                            await transaction.RollbackAsync();
                            return StatusCode(500, $"An error occurred: {message}");
                        }
                    }
                }
                // Journal Entry
                using (SqlCommand cmd = new SqlCommand(
                   @"SELECT DocEntry 
                      FROM Accounts_Wallet_JournalEntry_Head 
                      WHERE BaseObjType = 'SD' 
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
                                @"DELETE FROM Accounts_Wallet_JournalEntry_Row WHERE DocEntry = @DocEntry;
                                  DELETE FROM Accounts_Wallet_JournalEntry_Head WHERE DocEntry = @DocEntry;", con, transaction))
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
                await using (var cmdJournal = new SqlCommand($"EXEC [Create_DeliveryNJournalEntry] '{header.DocEntry}','SD'", con, transaction))
                await using (var rdr = await cmdJournal.ExecuteReaderAsync())
                {
                    while (await rdr.ReadAsync())
                    {
                        string success = rdr["success"].ToString();
                        string message = rdr["message"].ToString();
                        if (!string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
                        {
                            await transaction.RollbackAsync();
                            return StatusCode(500, $"An error occurred: {message}");
                        }
                    }
                }
                // Process Payment if applicable
                if (receipt.ChequeAmt + receipt.CashAmt + receipt.BankAmt > 0)
                {
                    string DocNum = "";
                    await using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Accounts_Wallet_Receipt_Head'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            DocNum = reader["Message"].ToString();
                        }
                    }
                    await using (var cmd = new SqlCommand(@$"Select DefLedgerId FROm DefaultConfiguration where [Name]='CHEQUEACCOUNT'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            receipt.ChequeLedgerId = reader["DefLedgerId"].ToString();
                        }
                    }

                    if (string.IsNullOrEmpty(receipt.DocEntry))
                    {
                        if (receipt.ChequeAmt == 0)
                        {
                            receipt.ChequeLedgerId = "";
                        }
                        else if (receipt.CashAmt == 0)
                        {
                            receipt.CashLedgerId = "";
                        }
                        else if (receipt.BankAmt == 0)
                        {
                            receipt.BankLedgerId = "";
                        }
                        receipt.DocStatus = "O";
                        receipt.Docnum = DocNum;
                        receipt.FYearId = header.FYearId;
                        receipt.DocumentDate = header.DocumentDate.ToString();
                        receipt.PostingDate = header.PostingDate.ToString();
                        receipt.DueDate = header.DueDate.ToString();
                        receipt.NETTotal = receipt.ChequeAmt + receipt.CashAmt + receipt.BankAmt;
                        receipt.OpenBalance = 0;
                        receipt.PayOnAccAmt = 0;
                        receipt.PayOnAccCheck = "N";
                        receipt.LedgerID = header.LedgerID;
                        receipt.LedgerCode = header.LedgerCode;
                        receipt.LedgerName = header.LedgerName;
                        receipt.LedgerType = "B";
                        receipt.RefNo = header.RefNo;
                        receipt.Remarks = header.Remarks;
                        receipt.LedgerBalance = 0;

                        receipt.CreatedDate = DateTime.Now;
                        receipt.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        receipt.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        receipt.UpdatedDate = DateTime.Now;
                        receipt.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        receipt.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        receipt.DocEntry = null;

                        query = generator.GenerateInsertQuery(receipt, " [Accounts_Wallet_Receipt_Head]", "DocEntry");
                    }
                    else
                    {
                        query = generator.GenerateUpdateQuery(receipt, "[Accounts_Wallet_Receipt_Head]", "DocEntry", receipt.DocEntry, "");
                    }

                    await using (var cmd = new SqlCommand(query, con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();

                        if (string.IsNullOrEmpty(receipt.DocEntry))
                        {
                            cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                            receipt.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                        }
                    }

                    // Payment row
                    ACCOUNTSRECEIPTROW payrow = new ACCOUNTSRECEIPTROW
                    {
                        DocEntry = receipt.DocEntry,
                        DocName = "Sales Dilivery Note",
                        DocNum = header.Docnum,
                        DocumentDate = header.DocumentDate.ToString(),
                        DueDate = header.DueDate.ToString(),
                        TotalPayment = receipt.CashAmt + receipt.BankAmt + receipt.ChequeAmt,
                        BalanceDue = header.NETTotal - (receipt.CashAmt + receipt.BankAmt + receipt.ChequeAmt),
                        LedgerID = header.LedgerID,
                        LedgerName = header.LedgerName,
                        BaseDocEntry = header.DocEntry,
                        BaseObjType = "SD",
                        CreatedDate = DateTime.Now,
                        CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                        CretedByUName = User.FindFirstValue(ClaimTypes.Name),
                        UpdatedDate = DateTime.Now,
                        UpdatedByUName = User.FindFirstValue(ClaimTypes.Name),
                        UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                    };

                    await using (var cmd = new SqlCommand($"Delete from [Accounts_Wallet_Receipt_Row] where DocEntry = '{receipt.DocEntry}'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    string lineQuery = generator.GenerateInsertQuery(payrow, "[Accounts_Wallet_Receipt_Row]", "ID");
                    await using (var cmdInsert = new SqlCommand(lineQuery, con, transaction))
                    {
                        cmdInsert.CommandTimeout = 300;
                        await cmdInsert.ExecuteNonQueryAsync();
                    }

                    string updateStatusQuery = @$"
                        Update Sale_SaleDelivery_Head Set DocStatus ='C'   , AppliedAmount ='{receipt.CashAmt + receipt.BankAmt + receipt.ChequeAmt}' Where DocEntry ='{header.DocEntry}';
                        Update Sale_SaleDelivery_Row Set [Status] ='C' Where DocEntry ='{header.DocEntry}';
                    ";
                    await using (var cmdUpdate = new SqlCommand(updateStatusQuery, con, transaction))
                    {
                        cmdUpdate.CommandTimeout = 300;
                        await cmdUpdate.ExecuteNonQueryAsync();
                    }
                    using (SqlCommand cmd = new SqlCommand(@"SELECT DocEntry FROM Accounts_Wallet_JournalEntry_Head 
                                          WHERE BaseObjType = 'WREC'    AND BaseDocEntry = @BaseDocEntry", con, transaction))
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
                                    @"DELETE FROM Accounts_Wallet_JournalEntry_Row WHERE DocEntry = @DocEntry;
                                      DELETE FROM Accounts_Wallet_JournalEntry_Head WHERE DocEntry = @DocEntry;", con, transaction))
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
                    await using (var cmdPaymentJE = new SqlCommand($"exec [Create_Wallet_PaymentJournalEntry] '{receipt.DocEntry}','WREC'", con, transaction))
                    {
                        cmdPaymentJE.CommandTimeout = 300;
                        await cmdPaymentJE.ExecuteNonQueryAsync();
                    }
                }
                var resp = await tnl.CallNotification("SD", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await AuditLogHelper.LogActionAsync(con, transaction, "Sales Delivery", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                await transaction.CommitAsync();
                return Json(new { Success = true, DocEntry = header.DocEntry, Message = "Document saved successfully." });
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
                transaction?.Dispose();
                if (con != null) await con.DisposeAsync();
            }
        }

        public async Task<IActionResult> DELETESALECHDELIVERY(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return Json(new { success = false, message = "ID cannot be empty" });
            }

            string connectionString = _configuration.GetConnectionString("ErpConnection");

            await using var con = new SqlConnection(connectionString);
            await con.OpenAsync();

            await using var transaction = await con.BeginTransactionAsync();

            try
            {
                // Transaction Notification
                TransactionNotification tnl = new TransactionNotification();

                var resp = await tnl.CallNotification("SD", "D", id, "", con, (SqlTransaction)transaction);

                if (!resp.Success)
                {
                    await transaction.RollbackAsync();
                    return StatusCode(500, $"Error From TN: {resp.Message}");
                }
                int validation = 0;
                int DocNum = 0;
                string message = "This Document Has Reference ";

                var checks = new[]
                {
                    new { RowTable = "Sale_SaleInvoice_Row", HeadTable = "Sale_SaleInvoice_Head", Type = "SD", Desc = "Sales Invoice" },
                    new { RowTable = "Sale_SaleReturn_Row", HeadTable = "Sale_SaleReturn_Head", Type = "SD", Desc = "Sales Return" }
                };

                foreach (var check in checks)
                {
                    string query = @"EXEC Document_CheckBaseDocEntry 
                             @RowTable,@HeadTable,@DocEntry,@ObjType";

                    await using var cmd = new SqlCommand(query, con, (SqlTransaction)transaction);

                    cmd.Parameters.AddWithValue("@RowTable", check.RowTable);
                    cmd.Parameters.AddWithValue("@HeadTable", check.HeadTable);
                    cmd.Parameters.AddWithValue("@DocEntry", id);
                    cmd.Parameters.AddWithValue("@ObjType", check.Type);

                    await using var reader = await cmd.ExecuteReaderAsync();

                    if (await reader.ReadAsync())
                    {
                        validation = Convert.ToInt16(reader["RESULT"]);
                        DocNum = Convert.ToInt32(reader["Docnum"]);

                        if (validation > 0)
                        {
                            message += $" In {check.Desc}, Document No {DocNum} !";

                            await reader.CloseAsync();
                            await transaction.RollbackAsync();

                            return Json(new { success = false, message });
                        }
                    }

                    await reader.CloseAsync();
                }

                // Delete Delivery Note
                await using (var cmd = new SqlCommand("Delete_DeleveryNote", con, (SqlTransaction)transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DocEntry", id);
                    cmd.CommandTimeout = 300;

                    await cmd.ExecuteNonQueryAsync();
                }

               

                                await AuditLogHelper.LogActionAsync(con, transaction, "Sales Delivery", id, "Deleted", User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier), User.FindFirstValue(System.Security.Claims.ClaimTypes.Name));
                await transaction.CommitAsync();

                return Json(new { success = true, message = "Document Deleted Successfully!" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
        #endregion
        #region SALES TAX INVOICE
        public async Task<IActionResult> CREATESALESTAXINVOICE([FromBody] SALESTAXINVOICE data, string flag, string doctype)
        {
            if (flag == "P")
            {
                return await PARK(data, doctype);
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
                var DelDocEntry ="";
                var header = data.header;
                bool isNewAuditDoc = string.IsNullOrEmpty(header.DocEntry);
                var receipt = data.payment;
                header.AppliedAmount = receipt.BankAmt + receipt.CashAmt+receipt.ChequeAmt;
                header.BalanceDue = header.NETTotal;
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

                    await using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Sale_SalesTaxInvoice_Head'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }

                    query = generator.GenerateInsertQuery(header, " [Sale_SalesTaxInvoice_Head]", "DocEntry");
                }
                else
                {
                    query = generator.GenerateUpdateQuery(header, "[Sale_SalesTaxInvoice_Head]", "DocEntry", header.DocEntry, "");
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
                string billtostatecode = await GETBILLTOSTATECODE(header.LedgerID);
                string companystatecode = await GSTCOMPSTATECODE();
                // Process Lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    await using (var cmd = new SqlCommand($@"
                            DELETE FROM Inventory_Stock where ObjType ='STI' AND DocEntry ='{header.DocEntry}'
                            DELETE FROM [Sale_SalesTaxInvoice_Row] where DocEntry = '{header.DocEntry}'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    int linenum = 1;
                  
                    foreach (var line in data.lines)
                    {
                        if (!string.IsNullOrWhiteSpace(line.TaxCode))
                        {
                            if (billtostatecode == companystatecode)
                            {
                                // For state code 27: only GST@ is valid
                                if (!line.TaxCode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{line.TaxCode}' for Item Code {line.ItemCode} (Line No: {linenum}). Only GST is allowed. ");
                                }
                            }
                            else
                            {
                                // For all other state codes: GST@ not allowed, IGST@ or UTGST@ is fine
                                if (line.TaxCode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{line.TaxCode}' for Item Code {line.ItemCode} (Line No: {linenum}). Only IGST or UTGST Allowed.");
                                }
                            }
                        }
                        else
                        {
                            if (transaction != null) await transaction.RollbackAsync();
                            return StatusCode(500,
                                $"Missing Tax Code for Item Code {line.ItemCode} (Line No: {linenum}).");
                        }
                        line.LineNum = linenum;
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;
                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;

                        string lineQuery = generator.GenerateInsertQuery(line, "[Sale_SalesTaxInvoice_Row]", "ID");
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
                        if (line.DelFlag == "D")
                        {
                            List<(int Id, decimal OpenQty)> rows = new List<(int, decimal)>();
                            string query45 = @"SELECT ID, OpenQuantity 
                                                FROM Sale_SaleDelivery_Row 
                                                WHERE ItemID = @ItemID AND [Status] = 'O'";

                            using (SqlCommand cmd = new SqlCommand(query45, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@ItemID", line.ItemID);

                                await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                                {
                                    while (await reader.ReadAsync())
                                    {
                                        rows.Add((
                                            reader.GetInt32(reader.GetOrdinal("ID")),
                                            reader.GetDecimal(reader.GetOrdinal("OpenQuantity"))
                                        ));
                                    }
                                }
                            }

                            // Step 2: After reader is closed, you are free to update rows safely
                            decimal remainingQty = line.Quantity;
                            foreach (var row in rows)
                            {
                                if (remainingQty <= 0)
                                    break;

                                decimal openQty = row.OpenQty;

                                if (openQty <= 0)
                                    continue;

                                if (remainingQty >= openQty)
                                {
                                    string closeQuery = @$"UPDATE Sale_SaleDelivery_Row 
                                      SET OpenQuantity = 0,  [Status] = 'C' , [CopiedFlag] = 'Y' ,[TargetLine] ='{line.LineNum}',[TargetEntry] ='{header.DocEntry}',[TargetObjType] ='STI'
                                      WHERE ID = @ID";

                                    using (SqlCommand cmd = new SqlCommand(closeQuery, con, transaction))
                                    {
                                        cmd.Parameters.AddWithValue("@ID", row.Id);
                                        await cmd.ExecuteNonQueryAsync();
                                    }

                                    remainingQty -= openQty;
                                }
                                else
                                {
                                    string updateQuery = @$"UPDATE Sale_SaleDelivery_Row 
                                       SET OpenQuantity = @Qty , [CopiedFlag] = 'Y' ,[TargetLine] ='{line.LineNum}',[TargetEntry] ='{header.DocEntry}',[TargetObjType] ='STI'
                                       WHERE ID = @ID";

                                    using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                                    {
                                        cmd.Parameters.AddWithValue("@ID", row.Id);
                                        cmd.Parameters.AddWithValue("@Qty", openQty - remainingQty);
                                        await cmd.ExecuteNonQueryAsync();
                                    }
                                    remainingQty = 0;
                                    break;
                                }
                            }

                        }
                        if (line.BaseObjType=="SD")
                        {
                            DelDocEntry = line.BaseDocEntry;
                        }
                        var res = await tnl.CallNotification("STI", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                        linenum++;
                    }
                }

                // Process Freight
                if (data.freight != null && data.freight.Length > 0 && data.header.FreightTotal > 0)
                {
                    await using (var cmd = new SqlCommand($"Delete from [Sale_SalesTaxInvoice_Freight] where DocEntry = '{header.DocEntry}'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    foreach (var line in data.freight)
                    {
                        string taxcode = "";
                        using (var cmd = new SqlCommand(@$"select TaxCode from TaxCode_Mst where TaxCodeId = '{line.TaxCodeId}'", con, transaction))
                        {
                            await using var reader = await cmd.ExecuteReaderAsync();
                            while (await reader.ReadAsync())
                            {
                                taxcode = reader["TaxCode"].ToString();
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(taxcode))
                        {
                            if (billtostatecode == companystatecode)
                            {
                                // For state code 27: only GST@ is valid
                                if (!taxcode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{taxcode}' for  {line.Name}  Only GST is allowed. ");
                                }
                            }
                            else
                            {
                                // For all other state codes: GST@ not allowed, IGST@ or UTGST@ is fine
                                if (taxcode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{taxcode}' for  {line.Name}  Only IGST or UTGST Allowed.");
                                }
                            }
                        }
                        else
                        {
                            if (transaction != null) await transaction.RollbackAsync();
                            return StatusCode(500,
                                $"Missing Tax Code for  {line.Name} .");
                        }
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;
                        line.Name = null;
                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;

                        string lineQuery = generator.GenerateInsertQuery(line, "[Sale_SalesTaxInvoice_Freight]", "ID");
                        await using (var cmd = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmd.CommandTimeout = 300;
                            await cmd.ExecuteNonQueryAsync();
                        }
                    }
                }

                // Update Open Quantity
                string[] updateQueries =
                {
                    @$"EXEC UpdateOpenQuantity 'Sale_SaleQuotation_Row','Sale_SaleQuotation_Head','Sale_SalesTaxInvoice_Head','Sale_SalesTaxInvoice_Row','{header.DocEntry}'",
                    @$"EXEC UpdateOpenQuantity 'Sale_SaleOrder_Row','Sale_SaleOrder_Head','Sale_SalesTaxInvoice_Head','Sale_SalesTaxInvoice_Row','{header.DocEntry}'",
                    @$"EXEC UpdateOpenQuantity 'Sale_SaleDelivery_Row','Sale_SaleDelivery_Head','Sale_SalesTaxInvoice_Head','Sale_SalesTaxInvoice_Row','{header.DocEntry}'",
                    @$"EXEC Delete_Wallate_JE '{DelDocEntry}','SD'"
                };

                foreach (var uq in updateQueries)
                {
                    await using var cmd = new SqlCommand(uq, con, transaction);
                    cmd.CommandTimeout = 300;
                    await cmd.ExecuteNonQueryAsync();
                }

                // Inventory Stock
                await using (var cmdStock = new SqlCommand($"EXEC [Insert_InvtoryStock] '{header.DocEntry}','STI'", con, transaction))
                await using (var rdr = await cmdStock.ExecuteReaderAsync())
                {
                    while (await rdr.ReadAsync())
                    {
                        string success = rdr["success"].ToString();
                        string message = rdr["message"].ToString();
                        if (!string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
                        {
                            await transaction.RollbackAsync();
                            return StatusCode(500, $"An error occurred: {message}");
                        }
                    }
                }

                // Journal Entry
                using (SqlCommand cmd = new SqlCommand(
                   @"SELECT DocEntry 
                      FROM Accounts_JournalEntry_Head 
                      WHERE BaseObjType = 'STI' 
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
                await using (var cmdJournal = new SqlCommand($"EXEC [Create_SalesJournalEntry] '{header.DocEntry}','STI'", con, transaction))
                await using (var rdr = await cmdJournal.ExecuteReaderAsync())
                {
                    while (await rdr.ReadAsync())
                    {
                        string success = rdr["success"].ToString();
                        string message = rdr["message"].ToString();
                        if (!string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
                        {
                            await transaction.RollbackAsync();
                            return StatusCode(500, $"An error occurred: {message}");
                        }
                    }
                }

                // Process Payment if applicable
                if (receipt.ChequeAmt + receipt.CashAmt + receipt.BankAmt>0)
                {
                    string DocNum = "";
                    await using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Accounts_Receipt_Head'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            DocNum = reader["Message"].ToString();
                        }
                    }
                    await using (var cmd = new SqlCommand(@$"Select DefLedgerId FROm DefaultConfiguration where [Name]='CHEQUEACCOUNT'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            receipt.ChequeLedgerId = reader["DefLedgerId"].ToString();
                        }
                    }
                  
                    if (string.IsNullOrEmpty(receipt.DocEntry))
                    {
                        if (receipt.ChequeAmt == 0)
                        {
                            receipt.ChequeLedgerId = "";
                        }
                        else if (receipt.CashAmt == 0)
                        {
                            receipt.CashLedgerId = "";
                        }
                        else if (receipt.BankAmt == 0)
                        {
                            receipt.BankLedgerId = "";
                        }
                        receipt.DocStatus = "O";
                        receipt.Docnum = DocNum;
                        receipt.FYearId = header.FYearId;
                        receipt.DocumentDate = header.DocumentDate.ToString();
                        receipt.PostingDate = header.PostingDate.ToString();
                        receipt.DueDate = header.DueDate.ToString();
                        receipt.NETTotal = receipt.ChequeAmt+ receipt.CashAmt+ receipt.BankAmt;
                        receipt.OpenBalance = 0;
                        receipt.PayOnAccAmt = 0;
                        receipt.PayOnAccCheck = "N";
                        receipt.LedgerID = header.LedgerID;
                        receipt.LedgerCode = header.LedgerCode;
                        receipt.LedgerName = header.LedgerName;
                        receipt.LedgerType = "B";
                        receipt.RefNo = header.RefNo;
                        receipt.Remarks = header.Remarks;
                        receipt.LedgerBalance = 0;

                        receipt.CreatedDate = DateTime.Now;
                        receipt.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        receipt.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        receipt.UpdatedDate = DateTime.Now;
                        receipt.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        receipt.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        receipt.DocEntry = null;

                        query = generator.GenerateInsertQuery(receipt, " [Accounts_Receipt_Head]", "DocEntry");
                    }
                    else
                    {
                        query = generator.GenerateUpdateQuery(receipt, "[Accounts_Receipt_Head]", "DocEntry", receipt.DocEntry, "");
                    }

                    await using (var cmd = new SqlCommand(query, con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();

                        if (string.IsNullOrEmpty(receipt.DocEntry))
                        {
                            cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                            receipt.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                        }
                    }

                    // Payment row
                    ACCOUNTSRECEIPTROW payrow = new ACCOUNTSRECEIPTROW
                    {
                        DocEntry = receipt.DocEntry,
                        DocName = "Sales Tax Invoice",
                        DocNum = header.Docnum,
                        DocumentDate = header.DocumentDate.ToString(),
                        DueDate = header.DueDate.ToString(),
                        TotalPayment = receipt.CashAmt + receipt.BankAmt + receipt.ChequeAmt,
                        BalanceDue = header.NETTotal -(receipt.CashAmt +receipt.BankAmt+receipt.ChequeAmt),
                        LedgerID = header.LedgerID,
                        LedgerName = header.LedgerName,
                        BaseDocEntry = header.DocEntry,
                        BaseObjType = "STI",
                        CreatedDate = DateTime.Now,
                        CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                        CretedByUName = User.FindFirstValue(ClaimTypes.Name),
                        UpdatedDate = DateTime.Now,
                        UpdatedByUName = User.FindFirstValue(ClaimTypes.Name),
                        UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                    };

                    await using (var cmd = new SqlCommand($"Delete from [Accounts_Receipt_Row] where DocEntry = '{receipt.DocEntry}'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    string lineQuery = generator.GenerateInsertQuery(payrow, "[Accounts_Receipt_Row]", "ID");
                    await using (var cmdInsert = new SqlCommand(lineQuery, con, transaction))
                    {
                        cmdInsert.CommandTimeout = 300;
                        await cmdInsert.ExecuteNonQueryAsync();
                    }

                    string headTable = "Sale_SalesTaxInvoice_Head";
                    string rowTable = "Sale_SalesTaxInvoice_Row";

                    string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                    if ((header.BalanceDue - (receipt.ChequeAmt + receipt.CashAmt + receipt.BankAmt) == 0))
                    {
                        updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;
                                UPDATE {rowTable} SET [Status] = 'C' WHERE DocEntry = @BaseDocEntry;";
                    }

                    using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@NewBalanceDue", header.BalanceDue -(receipt.ChequeAmt + receipt.CashAmt + receipt.BankAmt));
                        cmd.Parameters.AddWithValue("@AppliedAmount",(receipt.ChequeAmt + receipt.CashAmt + receipt.BankAmt));
                        cmd.Parameters.AddWithValue("@BaseDocEntry", header.DocEntry);
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    // Delete existing Journal Entry for Receipt if any
                    using (SqlCommand cmd = new SqlCommand( @"SELECT DocEntry FROM Accounts_JournalEntry_Head 
                                          WHERE BaseObjType = 'REC'    AND BaseDocEntry = @BaseDocEntry", con, transaction))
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
                    await using (var cmdPaymentJE = new SqlCommand($"exec [Create_PaymentJournalEntry] '{receipt.DocEntry}','REC'", con, transaction))
                    {
                        cmdPaymentJE.CommandTimeout = 300;
                        await cmdPaymentJE.ExecuteNonQueryAsync();
                    }
                }
                var resp = await tnl.CallNotification("STI", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await AuditLogHelper.LogActionAsync(con, transaction, "Sales Invoice", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                await transaction.CommitAsync();
                return Json(new { Success = true, DocEntry = header.DocEntry, Message = "Document saved successfully." });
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
                transaction?.Dispose();
                if (con != null) await con.DisposeAsync();
            }
        }
        public async Task<IActionResult> DELETESALETAXINVOICE([FromBody] SALESTAXINVOICE data)
        {
            if (string.IsNullOrEmpty(data.header.DocEntry))
                return Json(new { success = false, message = "Please Select Valid Document." });

            string connectionString = _configuration.GetConnectionString("ErpConnection");

            await using var con = new SqlConnection(connectionString);
            await con.OpenAsync();
            await using var transaction = con.BeginTransaction();

            try
            {
                TransactionNotification tnl = new TransactionNotification();
                var resp = await tnl.CallNotification("STI", "D", data.header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                                await AuditLogHelper.LogActionAsync(con, transaction, "Sales Invoice", data.header.DocEntry, "Deleted", User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier), User.FindFirstValue(System.Security.Claims.ClaimTypes.Name));
                await transaction.CommitAsync();
                for (int i = 0; i < data.lines.Length; i++)
                {
                    var line = data.lines[i];
                    if (line.DelFlag == "D")
                    {
                        List<(int Id, decimal OpenQty, decimal Quantity)> rows = new List<(int, decimal, decimal)>();
                        string query45 = @"SELECT ID, Quantity, OpenQuantity 
                                           FROM Sale_SaleDelivery_Row 
                                           WHERE CopiedFlag = 'Y' AND ItemID = @ItemID 
                                           ORDER BY ID DESC";

                        using (SqlCommand cmd = new SqlCommand(query45, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ItemID", line.ItemID);

                            await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                            {
                                while (await reader.ReadAsync())
                                {
                                    rows.Add((
                                        reader.GetInt32(reader.GetOrdinal("ID")),
                                        reader.GetDecimal(reader.GetOrdinal("OpenQuantity")),
                                        reader.GetDecimal(reader.GetOrdinal("Quantity"))
                                    ));
                                }
                            }
                        }

                        decimal remainingQty = line.Quantity;

                        foreach (var row in rows)
                        {
                            if (remainingQty <= 0)
                                break;

                            decimal openQty = row.OpenQty;
                            decimal qty = row.Quantity;   // ORIGINAL QTY

                            // Max amount we can restore = qty - openQty
                            decimal restorePossible = qty - openQty;

                            if (restorePossible <= 0)
                                continue;

                            if (remainingQty >= restorePossible)
                            {
                                // FULL RESTORE THE ROW
                                string query = @$"
                                    UPDATE Sale_SaleDelivery_Row 
                                    SET OpenQuantity = @Qty,
                                        Status = 'O',
                                        CopiedFlag = 'N',
                                        TargetLine = '',
                                        TargetEntry = '',
                                        TargetObjType = ''
                                    WHERE ID = @ID";

                                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@ID", row.Id);
                                    cmd.Parameters.AddWithValue("@Qty", qty);  // FULL RESTORE
                                    await cmd.ExecuteNonQueryAsync();
                                }

                                remainingQty -= restorePossible;
                            }
                            else
                            {
                                // PARTIAL RESTORE
                                string query = @$"
                                    UPDATE Sale_SaleDelivery_Row 
                                    SET OpenQuantity = @Qty,
                                        CopiedFlag = 'Y',
                                        TargetLine = '',
                                        TargetEntry = '',
                                        TargetObjType = ''
                                    WHERE ID = @ID";

                                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@ID", row.Id);
                                    cmd.Parameters.AddWithValue("@Qty", openQty + remainingQty);
                                    await cmd.ExecuteNonQueryAsync();
                                }

                                remainingQty = 0;
                                break;
                            }
                        }
                    }

                }
                await using (var cmd = new SqlCommand("Delete_SalesTaxInvoice", con, transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DocEntry", data.header.DocEntry);
                    await cmd.ExecuteNonQueryAsync();
                }
                
                return Json(new { success = true, message = "Document Deleted Successfully!" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { success = false, message = "An error occurred while processing your request.", error = ex.Message });
            }
        }
        #endregion
        #region SALES RETURN
        public async Task<IActionResult> CREATESALESRETURN([FromBody] SALESRETURN data, string flag, string doctype)
        {
            if (flag == "P")
                return await PARK(data, doctype);

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            SqlConnection con = null;
            TransactionNotification tnl = new TransactionNotification();
            try
            {
                con = new SqlConnection(connectionString);
                await con.OpenAsync();
                transaction = con.BeginTransaction();

                var header = data.header;
                bool isNewAuditDoc = string.IsNullOrEmpty(header.DocEntry);
                var receipt = data.payment;


                // Common audit fields
                header.AppliedAmount = 0;
                header.BalanceDue = header.NETTotal;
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

                    await using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Sale_SaleReturn_Head'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }

                    query = generator.GenerateInsertQuery(header, " [Sale_SaleReturn_Head]", "DocEntry");
                }
                else
                {
                    query = generator.GenerateUpdateQuery(header, "[Sale_SaleReturn_Head]", "DocEntry", header.DocEntry, "");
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
                string billtostatecode = await GETBILLTOSTATECODE(header.LedgerID);
                string companystatecode = await GSTCOMPSTATECODE();
                // Process Lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    await using (var cmd = new SqlCommand($@"
                        DELETE FROM Inventory_Stock where ObjType ='SR' AND DocEntry ='{header.DocEntry}'
                        DELETE FROM [Sale_SaleReturn_Row] WHERE DocEntry = '{header.DocEntry}'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    int linenum = 1;
                    foreach (var line in data.lines)
                    {
                        if (!string.IsNullOrWhiteSpace(line.TaxCode))
                        {
                            if (billtostatecode == companystatecode)
                            {
                                // For state code 27: only GST@ is valid
                                if (!line.TaxCode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{line.TaxCode}' for Item Code {line.ItemCode} (Line No: {linenum}). Only GST is allowed. ");
                                }
                            }
                            else
                            {
                                // For all other state codes: GST@ not allowed, IGST@ or UTGST@ is fine
                                if (line.TaxCode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{line.TaxCode}' for Item Code {line.ItemCode} (Line No: {linenum}). Only IGST or UTGST Allowed.");
                                }
                            }
                        }
                        else
                        {
                            if (transaction != null) await transaction.RollbackAsync();
                            return StatusCode(500,
                                $"Missing Tax Code for Item Code {line.ItemCode} (Line No: {linenum}).");
                        }
                        line.LineNum = linenum;
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;
                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;

                        string lineQuery = generator.GenerateInsertQuery(line, "[Sale_SaleReturn_Row]", "ID");
                        await using (var cmdLine = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmdLine.CommandTimeout = 300;
                            await cmdLine.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))
                            {
                                cmdLine.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmdLine.ExecuteScalarAsync()).ToString();
                            }
                        }
                        var res = await tnl.CallNotification("SR", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                        linenum++;
                    }
                }

                // Process Freight
                if (data.freight != null && data.freight.Length > 0 && data.header.FreightTotal > 0)
                {
                    await using (var cmd = new SqlCommand($"DELETE FROM [Sale_SaleReturn_Freight] WHERE DocEntry = '{header.DocEntry}'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    foreach (var line in data.freight)
                    {
                        string taxcode = "";
                        using (var cmd = new SqlCommand(@$"select TaxCode from TaxCode_Mst where TaxCodeId = '{line.TaxCodeId}'", con, transaction))
                        {
                            await using var reader = await cmd.ExecuteReaderAsync();
                            while (await reader.ReadAsync())
                            {
                                taxcode = reader["TaxCode"].ToString();
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(taxcode))
                        {
                            if (billtostatecode == companystatecode)
                            {
                                // For state code 27: only GST@ is valid
                                if (!taxcode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{taxcode}' for  {line.Name}  Only GST is allowed. ");
                                }
                            }
                            else
                            {
                                // For all other state codes: GST@ not allowed, IGST@ or UTGST@ is fine
                                if (taxcode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{taxcode}' for  {line.Name}  Only IGST or UTGST Allowed.");
                                }
                            }
                        }
                        else
                        {
                            if (transaction != null) await transaction.RollbackAsync();
                            return StatusCode(500,
                                $"Missing Tax Code for  {line.Name} .");
                        }
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;
                        line.Name = null;
                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;

                        string lineQuery = generator.GenerateInsertQuery(line, "[Sale_SaleReturn_Freight]", "ID");
                        await using (var cmdLine = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmdLine.CommandTimeout = 300;
                            await cmdLine.ExecuteNonQueryAsync();
                        }
                    }
                }

                // Update Open Quantity for Delivery
                string queryUpdateQty = @$"EXEC UpdateOpenQuantity 'Sale_SaleDelivery_Row','Sale_SaleDelivery_Head','Sale_SaleReturn_Head','Sale_SaleReturn_Row','{header.DocEntry}'";
                await using (var cmdUpdate = new SqlCommand(queryUpdateQty, con, transaction))
                {
                    cmdUpdate.CommandTimeout = 300;
                    await cmdUpdate.ExecuteNonQueryAsync();
                }

                // Inventory Stock
                await using (var cmdStock = new SqlCommand($"EXEC [Insert_InvtoryStock] '{header.DocEntry}','SR'", con, transaction))
                await using (var rdr = await cmdStock.ExecuteReaderAsync())
                {
                    while (await rdr.ReadAsync())
                    {
                        string success = rdr["success"].ToString();
                        string message = rdr["message"].ToString();

                        if (!string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
                        {
                            await transaction.RollbackAsync();
                            return StatusCode(500, $"An error occurred: {message}");
                        }
                    }
                }
                // Journal Entry
                using (SqlCommand cmd = new SqlCommand(
                   @"SELECT DocEntry 
                      FROM Accounts_Wallet_JournalEntry_Head 
                      WHERE BaseObjType = 'SR' 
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
                                @"DELETE FROM Accounts_Wallet_JournalEntry_Row WHERE DocEntry = @DocEntry;
                                  DELETE FROM Accounts_Wallet_JournalEntry_Head WHERE DocEntry = @DocEntry;", con, transaction))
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
                await using (var cmdJournal = new SqlCommand($"EXEC [Create_DeliveryNJournalEntry] '{header.DocEntry}','SR'", con, transaction))
                await using (var rdr = await cmdJournal.ExecuteReaderAsync())
                {
                    while (await rdr.ReadAsync())
                    {
                        string success = rdr["success"].ToString();
                        string message = rdr["message"].ToString();
                        if (!string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
                        {
                            await transaction.RollbackAsync();
                            return StatusCode(500, $"An error occurred: {message}");
                        }
                    }
                }
                // Process Payment if applicable
                if (receipt.ChequeAmt + receipt.CashAmt + receipt.BankAmt > 0)
                {
                    string DocNum = "";
                    await using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Accounts_Wallet_Payment_Head'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            DocNum = reader["Message"].ToString();
                        }
                    }
                    await using (var cmd = new SqlCommand(@$"Select DefLedgerId FROm DefaultConfiguration where [Name]='CHEQUEACCOUNT'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            receipt.ChequeLedgerId = reader["DefLedgerId"].ToString();
                        }
                    }

                    if (string.IsNullOrEmpty(receipt.DocEntry))
                    {
                        if (receipt.ChequeAmt == 0)
                        {
                            receipt.ChequeLedgerId = "";
                        }
                        else if (receipt.CashAmt == 0)
                        {
                            receipt.CashLedgerId = "";
                        }
                        else if (receipt.BankAmt == 0)
                        {
                            receipt.BankLedgerId = "";
                        }
                        receipt.DocStatus = "O";
                        receipt.Docnum = DocNum;
                        receipt.FYearId = header.FYearId;
                        receipt.DocumentDate = header.DocumentDate.ToString();
                        receipt.PostingDate = header.PostingDate.ToString();
                        receipt.DueDate = header.DueDate.ToString();
                        receipt.NETTotal = receipt.ChequeAmt + receipt.CashAmt + receipt.BankAmt;
                        receipt.OpenBalance = 0;
                        receipt.PayOnAccAmt = 0;
                        receipt.PayOnAccCheck = "N";
                        receipt.LedgerID = header.LedgerID;
                        receipt.LedgerCode = header.LedgerCode;
                        receipt.LedgerName = header.LedgerName;
                        receipt.LedgerType = "B";
                        receipt.RefNo = header.RefNo;
                        receipt.Remarks = header.Remarks;
                        receipt.LedgerBalance = 0;

                        receipt.CreatedDate = DateTime.Now;
                        receipt.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        receipt.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        receipt.UpdatedDate = DateTime.Now;
                        receipt.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        receipt.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        receipt.DocEntry = null;

                        query = generator.GenerateInsertQuery(receipt, " [Accounts_Wallet_Payment_Head]", "DocEntry");
                    }
                    else
                    {
                        query = generator.GenerateUpdateQuery(receipt, "[Accounts_Wallet_Payment_Head]", "DocEntry", receipt.DocEntry, "");
                    }

                    await using (var cmd = new SqlCommand(query, con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();

                        if (string.IsNullOrEmpty(receipt.DocEntry))
                        {
                            cmd.CommandText = "SELECT SCOPE_IDENTITY()";
                            receipt.DocEntry = (await cmd.ExecuteScalarAsync()).ToString();
                        }
                    }

                    // Payment row
                    WACCOUNTSPAYMENTROW payrow = new WACCOUNTSPAYMENTROW
                    {
                        DocEntry = receipt.DocEntry,
                        DocName = "Sales Return",
                        DocNum = header.Docnum,
                        DocumentDate = header.DocumentDate.ToString(),
                        DueDate = header.DueDate.ToString(),
                        TotalPayment = receipt.CashAmt + receipt.BankAmt + receipt.ChequeAmt,
                        BalanceDue = header.NETTotal - (receipt.CashAmt + receipt.BankAmt + receipt.ChequeAmt),
                        
                        LedgerID = header.LedgerID,
                        LedgerName = header.LedgerName,
                        BaseDocEntry = header.DocEntry,
                        BaseObjType = "SR",
                        CreatedDate = DateTime.Now,
                        CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                        CretedByUName = User.FindFirstValue(ClaimTypes.Name),
                        UpdatedDate = DateTime.Now,
                        UpdatedByUName = User.FindFirstValue(ClaimTypes.Name),
                        UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                    };

                    await using (var cmd = new SqlCommand($"Delete from [Accounts_Wallet_Payment_Row] where DocEntry = '{receipt.DocEntry}'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    string lineQuery = generator.GenerateInsertQuery(payrow, "[Accounts_Wallet_Payment_Row]", "ID");
                    await using (var cmdInsert = new SqlCommand(lineQuery, con, transaction))
                    {
                        cmdInsert.CommandTimeout = 300;
                        await cmdInsert.ExecuteNonQueryAsync();
                    }

                    string updateStatusQuery = @$"
                        Update Sale_SaleReturn_Head Set DocStatus ='C', AppliedAmount ='{receipt.CashAmt + receipt.BankAmt + receipt.ChequeAmt}'  Where DocEntry ='{header.DocEntry}';
                        Update Sale_SaleReturn_Row Set [Status] ='C' Where DocEntry ='{header.DocEntry}';
                    ";
                    await using (var cmdUpdate = new SqlCommand(updateStatusQuery, con, transaction))
                    {
                        cmdUpdate.CommandTimeout = 300;
                        await cmdUpdate.ExecuteNonQueryAsync();
                    }
                    using (SqlCommand cmd = new SqlCommand(@"SELECT DocEntry FROM Accounts_Wallet_JournalEntry_Head 
                                          WHERE BaseObjType = 'WPAY'    AND BaseDocEntry = @BaseDocEntry", con, transaction))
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
                                    @"DELETE FROM Accounts_Wallet_JournalEntry_Row WHERE DocEntry = @DocEntry;
                                      DELETE FROM Accounts_Wallet_JournalEntry_Head WHERE DocEntry = @DocEntry;", con, transaction))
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
                    await using (var cmdPaymentJE = new SqlCommand($"exec [Create_Wallet_PaymentJournalEntry] '{receipt.DocEntry}','WPAY'", con, transaction))
                    {
                        cmdPaymentJE.CommandTimeout = 300;
                        await cmdPaymentJE.ExecuteNonQueryAsync();
                    }
                }
                var resp = await tnl.CallNotification("SR", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await AuditLogHelper.LogActionAsync(con, transaction, "Sales Return", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
                await transaction.CommitAsync();
                return Json(new { Success = true, DocEntry = header.DocEntry, Message = "Document saved successfully." });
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
                transaction?.Dispose();
                if (con != null) await con.DisposeAsync();
            }
        }
        public async Task<IActionResult> DELETESALESRETURN(string id)
        {
            if (string.IsNullOrEmpty(id))
                return Json(new { success = false, message = "ID cannot be empty" });

            string connectionString = _configuration.GetConnectionString("ErpConnection");

            await using var con = new SqlConnection(connectionString);
            await con.OpenAsync();

            await using var transaction = await con.BeginTransactionAsync();
          
            try
            {
                // Transaction Notification
                TransactionNotification tnl = new TransactionNotification();
                var resp = await tnl.CallNotification("SR", "D", id, "", con, (SqlTransaction)transaction);
                if (!resp.Success)
                {
                    await transaction.RollbackAsync();
                    return StatusCode(500, $"Error From TN: {resp.Message}");
                }
                // Delete Sales Return
                await using (var cmd = new SqlCommand("Delete_SalesReturn", con, (SqlTransaction)transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DocEntry", id);
                    cmd.CommandTimeout = 300;

                    await cmd.ExecuteNonQueryAsync();
                }

               
                                await AuditLogHelper.LogActionAsync(con, transaction, "Sales Return", id, "Deleted", User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier), User.FindFirstValue(System.Security.Claims.ClaimTypes.Name));
                await transaction.CommitAsync();
                return Json(new { success = true, message = "Document Deleted Successfully!" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
        #endregion
        #region SALES CREDIT NOTE
        public async Task<IActionResult> CREATESALESCREDITNOTE([FromBody] SALESCREDITNOTE data, string flag, string doctype)
        {
            if (flag == "P")
                return await PARK(data, doctype);

            string connectionString = _configuration.GetConnectionString("ErpConnection");
            SqlTransaction transaction = null;
            SqlConnection con = null;
            TransactionNotification tnl = new TransactionNotification();
            try
            {
                var DelDocEntry = "";
                con = new SqlConnection(connectionString);
                await con.OpenAsync();
                transaction = con.BeginTransaction();

                var header = data.header;
                bool isNewAuditDoc = string.IsNullOrEmpty(header.DocEntry);
                var payment = data.payment;
                header.AppliedAmount = payment.BankAmt + payment.CashAmt + payment.ChequeAmt;
                header.BalanceDue = header.NETTotal;
                // Common audit fields
                header.UpdatedDate = DateTime.Now;
                header.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                header.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                Genrate_Query generator = new Genrate_Query();
                string query;

                // Header Insert or Update
                if (string.IsNullOrEmpty(header.DocEntry))
                {
                    header.CreatedDate = DateTime.Now;
                    header.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    header.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                    header.DocEntry = null;

                    await using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Sale_SaleCreditNote_Head'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            header.Docnum = reader["Message"].ToString();
                        }
                    }

                    query = generator.GenerateInsertQuery(header, " [Sale_SaleCreditNote_Head]", "DocEntry");
                }
                else
                {
                    query = generator.GenerateUpdateQuery(header, "[Sale_SaleCreditNote_Head]", "DocEntry", header.DocEntry, "");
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
                string billtostatecode = await GETBILLTOSTATECODE(header.LedgerID);
                string companystatecode = await GSTCOMPSTATECODE();
                // Process Lines
                if (data.lines != null && data.lines.Length > 0)
                {
                    await using (var cmd = new SqlCommand($@"
                    DELETE FROM Inventory_Stock where ObjType ='SCN' AND DocEntry ='{header.DocEntry}'
                    DELETE FROM [Sale_SaleCreditNote_Row] WHERE DocEntry = '{header.DocEntry}'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    int linenum = 1;
                    foreach (var line in data.lines)
                    {
                        if (!string.IsNullOrWhiteSpace(line.TaxCode))
                        {
                            if (billtostatecode == companystatecode)
                            {
                                // For state code 27: only GST@ is valid
                                if (!line.TaxCode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{line.TaxCode}' for Item Code {line.ItemCode} (Line No: {linenum}). Only GST is allowed. ");
                                }
                            }
                            else
                            {
                                // For all other state codes: GST@ not allowed, IGST@ or UTGST@ is fine
                                if (line.TaxCode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{line.TaxCode}' for Item Code {line.ItemCode} (Line No: {linenum}). Only IGST or UTGST Allowed.");
                                }
                            }
                        }
                        else
                        {
                            if (transaction != null) await transaction.RollbackAsync();
                            return StatusCode(500,
                                $"Missing Tax Code for Item Code {line.ItemCode} (Line No: {linenum}).");
                        }
                        line.LineNum = linenum;
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;
                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;

                        string lineQuery = generator.GenerateInsertQuery(line, "[Sale_SaleCreditNote_Row]", "ID");
                        await using (var cmdLine = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmdLine.CommandTimeout = 300;
                            await cmdLine.ExecuteNonQueryAsync();
                            if (string.IsNullOrEmpty(line.ID))

                            {
                                cmdLine.CommandText = "SELECT SCOPE_IDENTITY()";
                                line.ID = (await cmdLine.ExecuteScalarAsync()).ToString();
                            }

                        }
                        if (line.BaseObjType=="SR")
                        {
                            DelDocEntry = line.BaseDocEntry;
                        }
                        var res = await tnl.CallNotification("SCN", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                        linenum++;
                    }
                }

                // Process Freight
                if (data.freight != null && data.freight.Length > 0 && data.header.FreightTotal > 0)
                {
                    await using (var cmd = new SqlCommand($"DELETE FROM [Sale_SaleCreditNote_Freight] WHERE DocEntry = '{header.DocEntry}'", con, transaction))
                    {
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }

                    foreach (var line in data.freight)
                    {
                        string taxcode = "";
                        using (var cmd = new SqlCommand(@$"select TaxCode from TaxCode_Mst where TaxCodeId = '{line.TaxCodeId}'", con, transaction))
                        {
                            await using var reader = await cmd.ExecuteReaderAsync();
                            while (await reader.ReadAsync())
                            {
                                taxcode = reader["TaxCode"].ToString();
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(taxcode))
                        {
                            if (billtostatecode == companystatecode)
                            {
                                // For state code 27: only GST@ is valid
                                if (!taxcode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{taxcode}' for  {line.Name}  Only GST is allowed. ");
                                }
                            }
                            else
                            {
                                // For all other state codes: GST@ not allowed, IGST@ or UTGST@ is fine
                                if (taxcode.StartsWith("GST@", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (transaction != null) await transaction.RollbackAsync();
                                    return StatusCode(500,
                                        $"Invalid Tax Code '{taxcode}' for  {line.Name}  Only IGST or UTGST Allowed.");
                                }
                            }
                        }
                        else
                        {
                            if (transaction != null) await transaction.RollbackAsync();
                            return StatusCode(500,
                                $"Missing Tax Code for  {line.Name} .");
                        }
                        line.UpdatedDate = DateTime.Now;
                        line.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.DocEntry = header.DocEntry;
                        line.Name = null;
                        line.CreatedDate = DateTime.Now;
                        line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        line.ID = null;

                        string lineQuery = generator.GenerateInsertQuery(line, "[Sale_SaleCreditNote_Freight]", "ID");
                        await using (var cmdLine = new SqlCommand(lineQuery, con, transaction))
                        {
                            cmdLine.CommandTimeout = 300;
                            await cmdLine.ExecuteNonQueryAsync();

                        }
                    }
                }

                // Update Open Quantity
                string queryUpdateQty = @$"EXEC UpdateOpenQuantity 'Sale_SaleReturn_Row','Sale_SaleReturn_Head','Sale_SaleCreditNote_Head','Sale_SaleCreditNote_Row','{header.DocEntry}' ";
                queryUpdateQty +=@$" EXEC UpdateOpenQuantity 'Sale_SalesTaxInvoice_Row','Sale_SalesTaxInvoice_Head','Sale_SaleCreditNote_Head','Sale_SaleCreditNote_Row','{header.DocEntry}'";
                await using (var cmdUpdate = new SqlCommand(queryUpdateQty, con, transaction))
                {
                    cmdUpdate.CommandTimeout = 300;
                    await cmdUpdate.ExecuteNonQueryAsync();
                }
                string query2 =  @$"EXEC Delete_Wallate_JE '{DelDocEntry}','SR'";
                await using (var cmdUpdate = new SqlCommand(query2, con, transaction))
                {
                    cmdUpdate.CommandTimeout = 300;
                    await cmdUpdate.ExecuteNonQueryAsync();
                }

                // Inventory Stock
                string deleteStock = @$"DELETE FROM Inventory_Stock WHERE DocEntry ='{header.DocEntry}' AND ObjType ='SCN'";
                await using (var cmdDelStock = new SqlCommand(deleteStock, con, transaction))
                {
                    cmdDelStock.CommandTimeout = 300;
                    await cmdDelStock.ExecuteNonQueryAsync();
                }

                await using (var cmdStock = new SqlCommand($"EXEC [Insert_InvtoryStock] '{header.DocEntry}','SCN'", con, transaction))
                await using (var rdrStock = await cmdStock.ExecuteReaderAsync())
                {
                    while (await rdrStock.ReadAsync())
                    {
                        if (!string.Equals(rdrStock["success"].ToString(), "true", StringComparison.OrdinalIgnoreCase))
                        {
                            await transaction.RollbackAsync();
                            return StatusCode(500, $"An error occurred: {rdrStock["message"]}");
                        }
                    }
                }

                // Create Sales Journal Entry
                using (SqlCommand cmd = new SqlCommand(
                @"SELECT DocEntry 
                      FROM Accounts_JournalEntry_Head 
                      WHERE BaseObjType = 'SCN' 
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
                await using (var cmdJournal = new SqlCommand($"EXEC [Create_SalesJournalEntry] '{header.DocEntry}','SCN'", con, transaction))
                await using (var rdrJournal = await cmdJournal.ExecuteReaderAsync())
                {
                    while (await rdrJournal.ReadAsync())
                    {
                        if (!string.Equals(rdrJournal["success"].ToString(), "true", StringComparison.OrdinalIgnoreCase))
                        {
                            await transaction.RollbackAsync();
                            return StatusCode(500, $"An error occurred: {rdrJournal["message"]}");
                        }
                    }
                }

                // Payment Transaction
                if (payment.ChequeAmt + payment.CashAmt + payment.BankAmt > 0)
                {
                    string DocNum = "";
                    string queryNext = @$"EXEC GET_NextDocNumber '{header.FYearId}','Accounts_Payment_Head'";
                    await using (var cmd = new SqlCommand(queryNext, con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                            DocNum = reader["Message"].ToString();
                    }
                    await using (var cmd = new SqlCommand(@$"Select DefLedgerId FROm DefaultConfiguration where [Name]='CHEQUEACCOUNT'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            payment.ChequeLedgerId = reader["DefLedgerId"].ToString();
                        }
                    }
                    if (string.IsNullOrEmpty(payment.DocEntry))
                    {
                        if (payment.ChequeAmt == 0)
                        {
                            payment.ChequeLedgerId = "";
                        }
                        else if (payment.CashAmt == 0)
                        {
                            payment.CashLedgerId = "";
                        }
                        else if (payment.BankAmt == 0)
                        {
                            payment.BankLedgerId = "";
                        }
                        payment.DocStatus = "O";
                        payment.Docnum = DocNum;
                        payment.FYearId = header.FYearId;
                        payment.DocumentDate = header.DocumentDate.ToString();
                        payment.PostingDate = header.PostingDate.ToString();
                        payment.DueDate = header.DueDate.ToString();
                        payment.NETTotal = payment.ChequeAmt + payment.CashAmt + payment.BankAmt;
                        payment.OpenBalance = 0;
                        payment.PayOnAccAmt = 0;
                        payment.PayOnAccCheck = "N";
                        payment.LedgerID = header.LedgerID;
                        payment.LedgerCode = header.LedgerCode;
                        payment.LedgerName = header.LedgerName;
                        payment.LedgerType = "B";
                        payment.RefNo = header.RefNo;
                        payment.Remarks = header.Remarks;
                        payment.LedgerBalance = 0;
                        payment.CreatedDate = DateTime.Now;
                        payment.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        payment.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                        payment.UpdatedDate = DateTime.Now;
                        payment.UpdatedByUName = User.FindFirstValue(ClaimTypes.Name);
                        payment.UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                        payment.DocEntry = null;
                        query = generator.GenerateInsertQuery(payment, " [Accounts_Payment_Head]", "DocEntry");
                    }
                    else
                    {
                        query = generator.GenerateUpdateQuery(payment, "[Accounts_Payment_Head]", "DocEntry", payment.DocEntry, "");
                    }

                    await using (var cmdPay = new SqlCommand(query, con, transaction))
                    {
                        cmdPay.CommandTimeout = 300;
                        await cmdPay.ExecuteNonQueryAsync();
                        if (string.IsNullOrEmpty(payment.DocEntry))
                        {
                            cmdPay.CommandText = "SELECT SCOPE_IDENTITY()";
                            payment.DocEntry = (await cmdPay.ExecuteScalarAsync()).ToString();
                        }
                    }

                    ACCOUNTSRECEIPTROW payrow = new ACCOUNTSRECEIPTROW
                    {
                        DocEntry = payment.DocEntry,
                        DocName = "Credit Note",
                        DocNum = header.Docnum,
                        DocumentDate = header.DocumentDate.ToString(),
                        DueDate = header.DueDate.ToString(),
                        TotalPayment = payment.CashAmt + payment.BankAmt + payment.ChequeAmt,
                        BalanceDue = header.NETTotal - payment.CashAmt + payment.BankAmt + payment.ChequeAmt,
                        LedgerID = header.LedgerID,
                        LedgerName = header.LedgerName,
                        Remarks = "",
                        BaseDocEntry = header.DocEntry,
                        BaseObjType = "SCN",
                        CreatedDate = DateTime.Now,
                        CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                        CretedByUName = User.FindFirstValue(ClaimTypes.Name),
                        UpdatedDate = DateTime.Now,
                        UpdatedByUName = User.FindFirstValue(ClaimTypes.Name),
                        UpdatedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                        ID = null
                    };

                    await using (var cmdDeletePayRow = new SqlCommand($"DELETE FROM [Accounts_Payment_Row] WHERE DocEntry = '{payment.DocEntry}'", con, transaction))
                    {
                        cmdDeletePayRow.CommandTimeout = 300;
                        await cmdDeletePayRow.ExecuteNonQueryAsync();
                    }

                    string lineQuery1 = generator.GenerateInsertQuery(payrow, "[Accounts_Payment_Row]", "ID");
                    await using (var cmdPayRow = new SqlCommand(lineQuery1, con, transaction))
                    {
                        cmdPayRow.CommandTimeout = 300;
                        await cmdPayRow.ExecuteNonQueryAsync();
                    }

                    string headTable = "Sale_SaleCreditNote_Head";
                    string rowTable = "Sale_SaleCreditNote_Row";

                    string updateQuery = $@"
                                UPDATE {headTable}
                                SET BalanceDue = @NewBalanceDue,
                                    AppliedAmount = @AppliedAmount
                                WHERE DocEntry = @BaseDocEntry;";

                    if ((header.BalanceDue - (payment.ChequeAmt + payment.CashAmt + payment.BankAmt)) == 0)
                    {
                        updateQuery += $@"
                                UPDATE {headTable} SET DocStatus = 'C' WHERE DocEntry = @BaseDocEntry;
                                UPDATE {rowTable} SET [Status] = 'C' WHERE DocEntry = @BaseDocEntry;";
                    }
                    using (SqlCommand cmd = new SqlCommand(updateQuery, con, transaction))
                    {
                        cmd.Parameters.AddWithValue("@NewBalanceDue", header.BalanceDue - (payment.ChequeAmt + payment.CashAmt + payment.BankAmt));
                        cmd.Parameters.AddWithValue("@AppliedAmount", (payment.ChequeAmt + payment.CashAmt + payment.BankAmt));
                        cmd.Parameters.AddWithValue("@BaseDocEntry", header.DocEntry);
                        cmd.CommandTimeout = 300;
                        await cmd.ExecuteNonQueryAsync();
                    }
                    using (SqlCommand cmd = new SqlCommand(@"SELECT DocEntry FROM Accounts_JournalEntry_Head 
                       WHERE BaseObjType = 'PAY'    AND BaseDocEntry = @BaseDocEntry", con, transaction))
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
                    await using (var cmdJournalEntry = new SqlCommand($"EXEC [Create_PaymentJournalEntry] '{payment.DocEntry}','PAY'", con, transaction))
                    {
                        cmdJournalEntry.CommandTimeout = 300;
                        await cmdJournalEntry.ExecuteNonQueryAsync();
                    }
                }
                var resp = await tnl.CallNotification("SCR", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await AuditLogHelper.LogActionAsync(con, transaction, "Sales Credit Note", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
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
                transaction?.Dispose();
                if (con != null) await con.DisposeAsync();
            }
        }
        public async Task<IActionResult> DELETESALESCREDITNOTE(string id)
        {
            if (string.IsNullOrEmpty(id))
                return Json(new { success = false, message = "ID cannot be empty" });

            string connectionString = _configuration.GetConnectionString("ErpConnection");

            await using var con = new SqlConnection(connectionString);
            await con.OpenAsync();

            await using var transaction = await con.BeginTransactionAsync();

            try
            {
                // Transaction Notification
                TransactionNotification tnl = new TransactionNotification();

                var resp = await tnl.CallNotification("SCN", "D", id, "", con, (SqlTransaction)transaction);

                if (!resp.Success)
                {
                    await transaction.RollbackAsync();
                    return StatusCode(500, $"Error From TN: {resp.Message}");
                }
                // Delete Credit Note
                await using (var cmd = new SqlCommand("Delete_SaleCreditNote", con, (SqlTransaction)transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DocEntry", id);
                    cmd.CommandTimeout = 300;

                    await cmd.ExecuteNonQueryAsync();
                }

                

                                await AuditLogHelper.LogActionAsync(con, transaction, "Sales Credit Note", id, "Deleted", User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier), User.FindFirstValue(System.Security.Claims.ClaimTypes.Name));
                await transaction.CommitAsync();

                return Json(new { success = true, message = "Document Deleted Successfully!" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
        #endregion
        #region PARK DOC
        public async Task<IActionResult> PARK([FromBody] dynamic data, string OBJType)
        {
            string connectionString = _configuration.GetConnectionString("ErpConnection");

            try
            {
                var parkdata = new Park
                {
                    OBJType = OBJType,
                    DocEntry = null,
                    CreatedDate = DateTime.Now,
                    CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                    CretedByUName = User.FindFirstValue(ClaimTypes.Name),
                    Payload = JsonSerializer.Serialize(data),
                    RefNo = data.header?.RefNo ?? string.Empty,
                    DocumentDate = DateTime.Now
                };

                ParkDoc generator = new ParkDoc();

                // Assuming ParKDocument can be awaited if async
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







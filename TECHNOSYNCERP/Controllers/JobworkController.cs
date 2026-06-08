using Microsoft.AspNetCore.Mvc;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Security.Claims;
using System.Text.Json;
using System.Transactions;
using TECHNOSYNCERP.Models;
using TECHNOSYNCERP.Services;

namespace TECHNOSYNCERP.Controllers
{
    public class JobworkController : Controller
    {
        private readonly IConfiguration _configuration;
        public JobworkController(ILogger<ProductionController> logger, IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task<IActionResult> GETBTNAUTH(string objtype)
        {
            try
            {
                string ConnectionString = _configuration.GetConnectionString("ErpConnection");
                string Query = @$"Select * from BtnAuth T0
inner join Btn T1 on T1 .BtnID =T0.BtnID
Where  T0.ObjType ='{objtype}' and T0.UserID='{User.FindFirstValue(ClaimTypes.NameIdentifier)}'";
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
        public async Task<IActionResult> JobworkIn()
        {
            if (User.FindFirstValue(ClaimTypes.NameIdentifier) != "")
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("JOBI");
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
        public async Task<IActionResult> JobworkOut()
        {
            if (User.FindFirstValue(ClaimTypes.NameIdentifier) != "")
            {
                ViewBag.BtnAuth = null;
                var responce = await GETBTNAUTH("JOBO");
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
        #region DOC NUM
        public async Task<IActionResult> GETJOBINDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = @$"EXEC GET_NextDocNumber '{id}', 'Jobwork_JobworkIn_Head'";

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
        public async Task<IActionResult> GETJOBOUTDOCNUM(string id)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            var list = new List<Dictionary<string, string>>();

            try
            {
                await using var con = new SqlConnection(connStr);
                string query = @$"EXEC GET_NextDocNumber '{id}', 'Jobwork_JobworkOut_Head'";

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
        [HttpPost]
        #region JOBWORK IN
        public async Task<IActionResult> CREATEJOBWORKIN([FromBody] JOBWORKIN data, string flag, string doctype)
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

                    await using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Jobwork_JobworkIn_Head'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                            header.Docnum = reader["Message"].ToString();
                    }

                    query = generator.GenerateInsertQuery(header, "[Jobwork_JobworkIn_Head]", "DocEntry");
                }
                else
                {
                    query = generator.GenerateUpdateQuery(header, "[Jobwork_JobworkIn_Head]", "DocEntry", header.DocEntry, "");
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
                            DELETE FROM Inventory_Stock where ObjType ='JOBI' AND DocEntry ='{header.DocEntry}'
                            DELETE FROM [Jobwork_JobworkIn_Row] where DocEntry = '{header.DocEntry}'", con, transaction))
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
                            line.OpenQuantity = line.Quantity; 
                        if (string.IsNullOrEmpty(line.ID))
                        {
                            line.CreatedDate = DateTime.Now;
                            line.CretedByUId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                            line.CretedByUName = User.FindFirstValue(ClaimTypes.Name);
                            line.ID = null;
                            lineQuery = generator.GenerateInsertQuery(line, "[Jobwork_JobworkIn_Row]", "ID");
                        }
                        else
                        {
                            lineQuery = generator.GenerateUpdateQuery(line, "[Jobwork_JobworkIn_Row]", "ID", line.ID, "");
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
                        var res = await tnl.CallNotification("JOBI", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                        linenum++;
                    }
                  

                    await using (var cmd = new SqlCommand($"EXEC [Insert_InvtoryStock] '{data.header.DocEntry}','JOBI'", con, transaction))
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
                var resp = await tnl.CallNotification("JOBI", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "JOBWORKIN", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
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
        public async Task<IActionResult> DELETEJOBWORKIN(string id)
        {
            string connectionString = _configuration.GetConnectionString("ErpConnection");




            string query = @"
                            DELETE FROM [Inventory_Stock] WHERE DocEntry = @DocEntry AND ObjType='JOBI';
                            DELETE FROM [Jobwork_JobworkIn_Row] WHERE DocEntry = @DocEntry;
                            DELETE FROM [Jobwork_JobworkIn_Head] WHERE DocEntry = @DocEntry;";

            await using var con = new SqlConnection(connectionString);
            await con.OpenAsync();

            // ? Start Transaction
            await using var transaction = await con.BeginTransactionAsync();

            try
            {


                // ? Call Transaction Notification inside same transaction
                TransactionNotification tnl = new TransactionNotification();
                var resp = await tnl.CallNotification("JOBI", "D", id, "", con, (SqlTransaction)transaction);

                if (!resp.Success)
                {
                    await transaction.RollbackAsync();
                    return StatusCode(500, $"Error From TN: {resp.Message}");
                }

                int validation = 0;
                int DocNum = 0;
                string message = "This Document Has Reference ";

                string[] tables = new[]
                {
                    "Prodution_ProdutionVoucherRow,Prodution_ProdutionVoucherHead,JOBI,Production Voucher"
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

                await using var cmd = new SqlCommand(query, con, (SqlTransaction)transaction);
                cmd.CommandTimeout = 300;
                cmd.Parameters.AddWithValue("@DocEntry", id);
                await cmd.ExecuteNonQueryAsync();
                                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "JOBWORKIN", id, "Deleted", User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier), User.FindFirstValue(System.Security.Claims.ClaimTypes.Name));
                await transaction.CommitAsync();
                return Json(new { success = true, message = "Document deleted successfully!" });
            }
            catch (Exception ex)
            {
                // ? Rollback on error
                await transaction.RollbackAsync();
                return StatusCode(500, ex.Message);
            }
            finally
            {
                await con.CloseAsync();
            }
        }
        #endregion
        #region JOBWORK OUT
        public async Task<IActionResult> CREATEJOBWORKOUT([FromBody] JOBWORKOUT data, string flag, string doctype)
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

                    await using (var cmd = new SqlCommand(@$"EXEC GET_NextDocNumber '{header.FYearId}','Jobwork_JobworkOut_Head'", con, transaction))
                    await using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                            header.Docnum = reader["Message"].ToString();
                    }

                    query = generator.GenerateInsertQuery(header, "[Jobwork_JobworkOut_Head]", "DocEntry");
                }
                else
                {
                    query = generator.GenerateUpdateQuery(header, "[Jobwork_JobworkOut_Head]", "DocEntry", header.DocEntry, "");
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
                            lineQuery = generator.GenerateInsertQuery(line, "[Jobwork_JobworkOut_Row]", "ID");
                        }
                        else
                        {
                            lineQuery = generator.GenerateUpdateQuery(line, "[Jobwork_JobworkOut_Row]", "ID", line.ID, "");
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
                        var res = await tnl.CallNotification("JOBO", "A", header.DocEntry, line.ID, con, transaction);
                        if (!res.Success)
                        {
                            transaction?.Rollback();
                            return StatusCode(500, $"Error From Tn For Line :{res.Message}");
                        }
                        linenum++;
                    }
                    // Update Open Quantity for Delivery
                    string queryUpdateQty = @$"EXEC UpdateOpenQuantity 'Jobwork_JobworkIn_Row','Jobwork_JobworkIn_Head','Jobwork_JobworkOut_Head','Jobwork_JobworkOut_Row','{header.DocEntry}'";
                    await using (var cmdUpdate = new SqlCommand(queryUpdateQty, con, transaction))
                    {
                        cmdUpdate.CommandTimeout = 300;
                        await cmdUpdate.ExecuteNonQueryAsync();
                    }
                    await using (var cmd = new SqlCommand($"EXEC [Insert_InvtoryStock] '{data.header.DocEntry}','JOBO'", con, transaction))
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
                var resp = await tnl.CallNotification("JOBO", "A", header.DocEntry, "", con, transaction);
                if (!resp.Success)
                {
                    transaction?.Rollback();
                    return StatusCode(500, $"Error From Tn: {resp.Message}");
                }
                                // Log Audit Action
                string actionAudit = isNewAuditDoc ? "Created" : "Updated";
                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "JOBWORKOUT", header.DocEntry, actionAudit, header.UpdatedByUId, header.UpdatedByUName);
                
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
        public async Task<IActionResult> DELETEJOBWORKOUT(string id)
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
                var resp = await tnl.CallNotification("JOBO", "D", id, "", con, (SqlTransaction)transaction);
                if (!resp.Success)
                {
                    await transaction.RollbackAsync();
                    return StatusCode(500, $"Error From TN: {resp.Message}");
                }
                // Delete Sales Return
                await using (var cmd = new SqlCommand("Delete_JobworkOut", con, (SqlTransaction)transaction))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DocEntry", id);
                    cmd.CommandTimeout = 300;

                    await cmd.ExecuteNonQueryAsync();
                }


                                await TECHNOSYNCERP.Models.AuditLogHelper.LogActionAsync(con, transaction, "JOBWORKOUT", id, "Deleted", User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier), User.FindFirstValue(System.Security.Claims.ClaimTypes.Name));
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







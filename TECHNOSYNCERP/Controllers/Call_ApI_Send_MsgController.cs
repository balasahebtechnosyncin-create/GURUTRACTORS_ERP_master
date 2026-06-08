using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using System.Security.Claims;
using static TECHNOSYNCERP.Controllers.MessagingController;

namespace TECHNOSYNCERP.Controllers
{
    public class Call_ApI_Send_MsgController : Controller
    {
        private readonly IConfiguration _configuration;
        public Call_ApI_Send_MsgController( IConfiguration configuration) {
            _configuration = configuration;
        }
        public async Task<IActionResult> Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] SendMessageRequest request)
        {
            var connStr = _configuration.GetConnectionString("ErpConnection");
            try
            {
                var activeplan = new Dictionary<string, string>();
                string Query = @"Select TOP 1 * FROM Wallets Where IsActive ='Y' AND AvailableCredits <> 0 ORDER BY WalletID DESC";
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.OpenAsync();
                    using (SqlCommand cmd = new SqlCommand(Query, con))
                    {
                        var rdr = await cmd.ExecuteReaderAsync();
                        while (rdr.Read())
                        {
                            for (int i = 0; i < rdr.FieldCount; i++)
                            {
                                activeplan[rdr.GetName(i)] = rdr.GetValue(i).ToString();
                            }

                        }
                    }
                }
                if (activeplan.Count ==0 || activeplan==null)
                {
                    return BadRequest("No Any Active Plan For Messaging.");
                }
                var clientId = await GetClientID();
                var apiUrl = _configuration.GetValue<string>("AppSettings:SendMessageApiUrl");
                var url = $"{apiUrl}api/SendWtMessage/SendMessage";
                byte[] fileBytes = Convert.FromBase64String(request.Base64);

                switch (request.objtype)
                {
                    case "SQ":
                     request.templeteid = _configuration.GetValue<string>("AppSettings:WP_SaleQuotation_Temp");
                        break;
                    case "SO":
                     request.templeteid = _configuration.GetValue<string>("AppSettings:WP_SaleOrder_Temp");
                        break;
                    case "SD":
                        request.templeteid = _configuration.GetValue<string>("AppSettings:WP_DiliveryNote_Temp");
                        break;
                    case "STI":
                     request.templeteid = _configuration.GetValue<string>("AppSettings:WP_SaleInvoice_Temp");
                        break;
                    case "SCN":
                        request.templeteid = _configuration.GetValue<string>("AppSettings:WP_CreditNote_Temp");
                        break;
                    case "SR":
                        request.templeteid = _configuration.GetValue<string>("AppSettings:WP_SaleReturn_Temp");
                        break;
                    case "PAY":
                        request.templeteid = _configuration.GetValue<string>("AppSettings:WP_Payment_Temp");
                        break;
                    case "REC":
                        request.templeteid = _configuration.GetValue<string>("AppSettings:WP_Receipt_Temp");
                        break;
                    default:
                        break;
                }
                using var httpClient = new HttpClient();
                using var form = new MultipartFormDataContent();
                var fileContent = new ByteArrayContent(fileBytes);
                fileContent.Headers.ContentType =
                new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
                string fileName = $"upload_{DateTime.Now:yyyyMMddHHmmss}.pdf";
                form.Add(fileContent, "File", fileName);
                form.Add(new StringContent(clientId), "Metadata.clientId");
                form.Add(new StringContent(request.documenttype), "Metadata.documenttype");
                form.Add(new StringContent(fileName), "Metadata.fileName");
                form.Add(new StringContent("pdf"), "Metadata.ext");
                form.Add(new StringContent(request.mobileno), "Metadata.mobileno");
                form.Add(new StringContent(request.templeteid), "Metadata.templeteid");
                form.Add(new StringContent(request.parameter), "Metadata.parameter");
                form.Add(new StringContent(request.amount), "Metadata.amount");
                form.Add(new StringContent(request.name), "Metadata.name");
                var response = await httpClient.PostAsync(url, form);
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return StatusCode((int)response.StatusCode, error);
                }
                else
                {

                   
                    
                       Messages msg = new Messages
                        {
                            WalletID =Convert.ToInt32(activeplan["WalletID"]), // Set appropriate values
                            PlanID =  Convert.ToInt32(activeplan["PlanID"]),
                            Credits = 1,
                            Balance = Convert.ToInt32(activeplan["AvailableCredits"])-1,
                            OBJType = request.objtype,
                            DocEntry = request.docentry,
                            UserID = User.FindFirstValue(ClaimTypes.NameIdentifier),
                       };
                      var debitResult = await Debit_Balance(msg);
                    
                    return Ok(new
                    {
                        success = true,
                        message = "Message send successfully..!"
                    });
                }
              
            }
            catch (FormatException)
            {
                return BadRequest("Invalid Base64 string.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        public class SendMessageRequest
        {
            public string Base64 { get; set; }
            public string documenttype { get; set; }
            public string mobileno { get; set; }
            public string templeteid { get; set; }
            public string name { get; set; }
            public string amount { get; set; }
            public string parameter { get; set; }
            public string docentry { get; set; }
            public string objtype { get; set; }
        }
        public async Task<string> GetClientID()
        {
            const string query = @"SELECT TOP(1) UniqueId FROM CompanyMaster";

            try
            {
                using SqlConnection conn =
                    new SqlConnection(_configuration.GetConnectionString("ErpConnection"));

                using SqlCommand cmd = new SqlCommand(query, conn);

                await conn.OpenAsync();
                var result = await cmd.ExecuteScalarAsync();
                return result.ToString();
            }
            catch (Exception)
            {
                throw; // preserve stack trace
            }
        }
        public async Task<IActionResult> Debit_Balance(Messages Msg)
        {
            try
            {
                var connStr = _configuration.GetConnectionString("ErpConnection");
                var Query = @$"INSERT INTO [WalletTransactions]
                        (
                            [WalletID],
                            [PlanID],
                            [Credits],
                            [Balance],
                            [OBJType],
                            [DocEntry],
                            [UserID]
                        )
                        VALUES
                        (
                           '{Msg.WalletID}',
                           '{Msg.PlanID}',
                           '{Msg.Credits}',
                           '{Msg.Balance}',
                           '{Msg.OBJType}',
                           '{Msg.DocEntry}',
                           '{Msg.UserID}'
                        );";
                await using (var con = new SqlConnection(connStr))
                {
                    await con.OpenAsync();
                    await using (var cmd = new SqlCommand(Query, con))
                    {
                        cmd.ExecuteNonQueryAsync().Wait();
                    }

                    string Query2 = @"
                        UPDATE T11
                        SET AvailableCredits = (
                                SELECT TOP 1 T12.AvailableCredits
                                FROM Wallets T12
                                WHERE T12.PlanID = T11.PlanID
                                ORDER BY T12.PlanID DESC
                            ) - 1
                        FROM Wallets T11; ";
                    await using (var cmd = new SqlCommand(Query2, con))
                    {
                        cmd.ExecuteNonQueryAsync().Wait();
                    }
                }
                return Ok(new { success = true });
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}





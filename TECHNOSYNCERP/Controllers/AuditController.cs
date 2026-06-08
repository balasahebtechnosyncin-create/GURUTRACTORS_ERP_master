using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;

namespace TECHNOSYNCERP.Controllers
{
    public class AuditController : Controller
    {
        private readonly IConfiguration _configuration;

        public AuditController(IConfiguration configuration)
        {
            _configuration = configuration;
            SetupDatabase();
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> SetupDatabase()
        {
            string connectionString = _configuration.GetConnectionString("ErpConnection");
            try
            {
                await using var con = new SqlConnection(connectionString);
                await con.OpenAsync();

                string query = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='AuditLogs' and xtype='U')
                    BEGIN
                        CREATE TABLE AuditLogs (
                            LogID INT IDENTITY(1,1) PRIMARY KEY,
                            DocumentType VARCHAR(100) NOT NULL,
                            DocEntry VARCHAR(100) NOT NULL,
                            Action VARCHAR(50) NOT NULL,
                            UserID VARCHAR(100),
                            UserName VARCHAR(255),
                            ActionDate DATETIME DEFAULT GETDATE(),
                            Details NVARCHAR(MAX)
                        )
                    END";

                await using var cmd = new SqlCommand(query, con);
                await cmd.ExecuteNonQueryAsync();

                return Content("AuditLogs table created or already exists.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred creating table: {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAuditLogs(string fromDate, string toDate, string documentType)
        {
            string connectionString = _configuration.GetConnectionString("ErpConnection");
            var logs = new List<Dictionary<string, object>>();

            // Default to today if dates are empty
            DateTime from = string.IsNullOrEmpty(fromDate) ? DateTime.Today : DateTime.Parse(fromDate);
            DateTime to = string.IsNullOrEmpty(toDate) ? DateTime.Today.AddDays(1).AddSeconds(-1) : DateTime.Parse(toDate).AddDays(1).AddSeconds(-1);

            try
            {
                await using var con = new SqlConnection(connectionString);
                await con.OpenAsync();

                string query = @"
                    SELECT LogID, DocumentType, DocEntry, Action, UserID, UserName, ActionDate, Details 
                    FROM AuditLogs 
                    WHERE ActionDate >= @FromDate AND ActionDate <= @ToDate ";

                if (!string.IsNullOrEmpty(documentType))
                {
                    query += " AND DocumentType = @DocumentType ";
                }

                query += " ORDER BY ActionDate DESC";

                await using var cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@FromDate", from);
                cmd.Parameters.AddWithValue("@ToDate", to);

                if (!string.IsNullOrEmpty(documentType))
                {
                    cmd.Parameters.AddWithValue("@DocumentType", documentType);
                }

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var row = new Dictionary<string, object>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        var columnName = reader.GetName(i);
                        var value = await reader.IsDBNullAsync(i) ? "" : reader.GetValue(i);
                        
                        // Format date for better JSON serialization
                        if (value is DateTime dt)
                        {
                            value = dt.ToString("yyyy-MM-dd HH:mm:ss");
                        }
                        
                        row[columnName] = value;
                    }
                    logs.Add(row);
                }

                return Json(new { data = logs });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }
    }
}

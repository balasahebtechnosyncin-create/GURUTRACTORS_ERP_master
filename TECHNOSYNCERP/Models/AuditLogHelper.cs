
using Microsoft.Data.SqlClient;

namespace TECHNOSYNCERP.Models
{
    public static class AuditLogHelper
    {
        public static async Task LogActionAsync(SqlConnection con, System.Data.Common.DbTransaction transaction, string documentType, string docEntry, string action, string userId, string userName, string details = null)
        {
            try
            {
                string query = @"
                    INSERT INTO AuditLogs (DocumentType, DocEntry, Action, UserID, UserName, ActionDate, Details)
                    VALUES (@DocType, @DocEntry, @Action, @UserID, @UserName, @ActionDate, @Details)";

                using (var cmd = new SqlCommand(query, con, (SqlTransaction)transaction))
                {
                    cmd.Parameters.AddWithValue("@DocType", documentType ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@DocEntry", docEntry ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Action", action ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@UserID", userId ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@UserName", userName ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@ActionDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@Details", details ?? (object)DBNull.Value);

                    await cmd.ExecuteNonQueryAsync();
                }
            }
            catch (Exception)
            {
                // Silently swallow audit log failures so it doesn't break the main transaction
                // In a production system, you might want to log this to a text file
            }
        }
    }
}

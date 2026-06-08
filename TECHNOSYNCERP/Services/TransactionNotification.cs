
using Microsoft.Data.SqlClient;

namespace TECHNOSYNCERP.Services
{
    public class TransactionNotification
    {
        public async Task<(bool Success, string Message)> CallNotification(
            string objtype,
            string methode,
            string docentry,
            string rowid,
            SqlConnection con,
            SqlTransaction transaction)
        {
            string message = string.Empty;

            try
            {
                string query = @"EXEC [DB_TransactionNotification] 
                         @objtype, @methode, @docentry, @rowid";

                using (SqlCommand cmd = new SqlCommand(query, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@objtype", objtype);
                    cmd.Parameters.AddWithValue("@methode", methode);
                    cmd.Parameters.AddWithValue("@docentry", docentry);
                    cmd.Parameters.AddWithValue("@rowid", rowid);

                    using (var rdr = await cmd.ExecuteReaderAsync())
                    {
                        if (await rdr.ReadAsync())
                        {
                            int flag = Convert.ToInt16(rdr["flag"]);
                            message = rdr["message"]?.ToString() ?? "";
                            return (flag == 0, message);
                        }
                        else
                        {
                            message = "Ok";
                            return (true, message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return (false, message);
            }
        }
    }
}

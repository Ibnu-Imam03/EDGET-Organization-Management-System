
using System;
using System.Data;
using System.Data.SqlClient;

namespace EDGET.DataAccess
{
    public class clsFinanceTransactionData
    {
        public static DataTable GetAllFinanceTransactions()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = "SELECT * FROM FinanceTransaction";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

        public static bool GetFinanceTransactionByID(int TransactionID,ref int CategoryID,ref DateTime TransactionDate,ref bool TransactionType,
            ref int? UnitSale,ref decimal? UnitAmount,ref decimal TotalAmount,ref string StatusDescription,ref string ReferenceNumber,ref int RecordedByExecutiveID)
        {
            bool IsFound = false;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = "SELECT * FROM FinanceTransaction WHERE TransactionID = @TransactionID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TransactionID", TransactionID);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            CategoryID = (int)reader["CategoryID"];
                            TransactionDate = (DateTime)reader["TransactionDate"];
                            TransactionType = (bool)reader["TransactionType"];
                            UnitSale = reader["UnitSale"] == DBNull.Value ? null : (int?)reader["UnitSale"];
                            UnitAmount = reader["UnitAmount"] == DBNull.Value ? null : (decimal?)reader["UnitAmount"];
                            TotalAmount = (decimal)reader["TotalAmount"];
                            StatusDescription = reader["StatusDescription"] == DBNull.Value ? null : (string)reader["StatusDescription"];
                            ReferenceNumber = reader["ReferenceNumber"] == DBNull.Value ? null : (string)reader["ReferenceNumber"];
                            RecordedByExecutiveID = (int)reader["RecordedByExecutiveID"];

                            IsFound = true;
                        }
                    }
                }
            }

            return IsFound;
        }
        public static int AddNewFinanceTransaction(
            int CategoryID, DateTime TransactionDate, bool TransactionType,
            int? UnitSale, decimal? UnitAmount, decimal TotalAmount,
            string StatusDescription, string ReferenceNumber,
            int RecordedByExecutiveID)
        {
            int TransactionID = -1;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = @"INSERT INTO FinanceTransaction
                    (CategoryID, TransactionDate, TransactionType,
                     UnitSale, UnitAmount, TotalAmount, StatusDescription,
                     ReferenceNumber, RecordedByExecutiveID)
                    VALUES
                    (@CategoryID, @TransactionDate, @TransactionType,
                     @UnitSale, @UnitAmount, @TotalAmount, @StatusDescription,
                     @ReferenceNumber, @RecordedByExecutiveID);
                    SELECT SCOPE_IDENTITY();";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CategoryID", CategoryID);
                    command.Parameters.AddWithValue("@TransactionDate", TransactionDate);
                    command.Parameters.AddWithValue("@TransactionType", TransactionType);
                    command.Parameters.AddWithValue("@UnitSale", (object)UnitSale ?? DBNull.Value);
                    command.Parameters.AddWithValue("@UnitAmount", (object)UnitAmount ?? DBNull.Value);
                    command.Parameters.AddWithValue("@TotalAmount", TotalAmount);
                    command.Parameters.AddWithValue("@StatusDescription", (object)StatusDescription ?? DBNull.Value);
                    command.Parameters.AddWithValue("@ReferenceNumber", (object)ReferenceNumber ?? DBNull.Value);
                    command.Parameters.AddWithValue("@RecordedByExecutiveID", RecordedByExecutiveID);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                        TransactionID = Convert.ToInt32(result);
                }
            }

            return TransactionID;
        }

        public static bool UpdateFinanceTransaction(
            int TransactionID, int CategoryID, DateTime TransactionDate,
            bool TransactionType, int? UnitSale, decimal? UnitAmount,
            decimal TotalAmount, string StatusDescription,
            string ReferenceNumber, int RecordedByExecutiveID)
        {
            int RowsAffected = 0;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = @"UPDATE FinanceTransaction SET
                    CategoryID = @CategoryID,
                    TransactionDate = @TransactionDate,
                    TransactionType = @TransactionType,
                    UnitSale = @UnitSale,
                    UnitAmount = @UnitAmount,
                    TotalAmount = @TotalAmount,
                    StatusDescription = @StatusDescription,
                    ReferenceNumber = @ReferenceNumber,
                    RecordedByExecutiveID = @RecordedByExecutiveID
                    WHERE TransactionID = @TransactionID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TransactionID", TransactionID);
                    command.Parameters.AddWithValue("@CategoryID", CategoryID);
                    command.Parameters.AddWithValue("@TransactionDate", TransactionDate);
                    command.Parameters.AddWithValue("@TransactionType", TransactionType);
                    command.Parameters.AddWithValue("@UnitSale", (object)UnitSale ?? DBNull.Value);
                    command.Parameters.AddWithValue("@UnitAmount", (object)UnitAmount ?? DBNull.Value);
                    command.Parameters.AddWithValue("@TotalAmount", TotalAmount);
                    command.Parameters.AddWithValue("@StatusDescription", (object)StatusDescription ?? DBNull.Value);
                    command.Parameters.AddWithValue("@ReferenceNumber", (object)ReferenceNumber ?? DBNull.Value);
                    command.Parameters.AddWithValue("@RecordedByExecutiveID", RecordedByExecutiveID);

                    connection.Open();

                    RowsAffected = command.ExecuteNonQuery();
                }
            }

            return RowsAffected > 0;
        }

        public static bool DeleteFinanceTransaction(int TransactionID)
        {
            int RowsAffected = 0;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = "DELETE FROM FinanceTransaction WHERE TransactionID = @TransactionID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TransactionID", TransactionID);

                    connection.Open();

                    RowsAffected = command.ExecuteNonQuery();
                }
            }

            return RowsAffected > 0;
        }
    }
}


using System;
using System.Data;
using System.Data.SqlClient;

namespace EDGET.DataAccess
{
    public class clsFinanceCategoryData
    {
        public static DataTable GetAllFinanceCategories()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = "SELECT * FROM FinanceCategory";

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

        public static bool GetFinanceCategoryByID(int CategoryID,ref string CategoryName,ref bool TransactionType,
            ref string Description,ref bool Status)
        {
            bool IsFound = false;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = "SELECT * FROM FinanceCategory WHERE CategoryID = @CategoryID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CategoryID", CategoryID);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            CategoryName = (string)reader["CategoryName"];
                            TransactionType = (bool)reader["TransactionType"];
                            Description = (string)reader["Description"];
                            Status = (bool)reader["Status"];

                            IsFound = true;
                        }
                    }
                }
            }

            return IsFound;
        }

        public static int AddNewFinanceCategory(
            string CategoryName, bool TransactionType,
            string Description, bool Status)
        {
            int CategoryID = -1;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = @"INSERT INTO FinanceCategory
                    (CategoryName, TransactionType, Description, Status)
                    VALUES
                    (@CategoryName, @TransactionType, @Description, @Status);
                    SELECT SCOPE_IDENTITY();";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CategoryName", CategoryName);
                    command.Parameters.AddWithValue("@TransactionType", TransactionType);
                    command.Parameters.AddWithValue("@Description", Description);
                    command.Parameters.AddWithValue("@Status", Status);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                        CategoryID = Convert.ToInt32(result);
                }
            }

            return CategoryID;
        }

        public static bool UpdateFinanceCategory(
            int CategoryID, string CategoryName,
            bool TransactionType, string Description, bool Status)
        {
            int RowsAffected = 0;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = @"UPDATE FinanceCategory SET
                    CategoryName = @CategoryName,
                    TransactionType = @TransactionType,
                    Description = @Description,
                    Status = @Status
                    WHERE CategoryID = @CategoryID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CategoryID", CategoryID);
                    command.Parameters.AddWithValue("@CategoryName", CategoryName);
                    command.Parameters.AddWithValue("@TransactionType", TransactionType);
                    command.Parameters.AddWithValue("@Description", Description);
                    command.Parameters.AddWithValue("@Status", Status);

                    connection.Open();

                    RowsAffected = command.ExecuteNonQuery();
                }
            }

            return RowsAffected > 0;
        }

        public static bool DeleteFinanceCategory(int CategoryID)
        {
            int RowsAffected = 0;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = "DELETE FROM FinanceCategory WHERE CategoryID = @CategoryID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CategoryID", CategoryID);

                    connection.Open();

                    RowsAffected = command.ExecuteNonQuery();
                }
            }

            return RowsAffected > 0;
        }
    }
}

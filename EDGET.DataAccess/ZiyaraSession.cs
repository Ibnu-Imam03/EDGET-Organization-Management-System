
using System;
using System.Data;
using System.Data.SqlClient;

namespace EDGET.DataAccess
{
    public class ZiyaraSession
    {
        public static int AddNewZiyaraSession(int LedByExecutiveID,DateTime VisitDate,string Destination,string Purpose,bool Status)
        {
            int ZiyaraID = -1;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = @"INSERT INTO ZiyaraSession  (LedByExecutiveID, VisitDate, Destination, Purpose, Status)
                                OUTPUT INSERTED.ZiyaraID
                                VALUES
                                (@LedByExecutiveID, @VisitDate, @Destination, @Purpose, @Status)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@LedByExecutiveID", LedByExecutiveID);
                    command.Parameters.AddWithValue("@VisitDate", VisitDate);
                    command.Parameters.AddWithValue("@Destination", Destination);
                    command.Parameters.AddWithValue("@Purpose", Purpose);
                    command.Parameters.AddWithValue("@Status", Status);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null)  ZiyaraID = Convert.ToInt32(result);
                }
            }

            return ZiyaraID;
        }

        public static bool UpdateZiyaraSession(int ZiyaraID,int LedByExecutiveID,DateTime VisitDate,string Destination,string Purpose,bool Status)
        {
            int RowsAffected = 0;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = @"UPDATE ZiyaraSession
                                SET LedByExecutiveID = @LedByExecutiveID,
                                    VisitDate = @VisitDate,
                                    Destination = @Destination,
                                    Purpose = @Purpose,
                                    Status = @Status
                                WHERE ZiyaraID = @ZiyaraID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ZiyaraID", ZiyaraID);
                    command.Parameters.AddWithValue("@LedByExecutiveID", LedByExecutiveID);
                    command.Parameters.AddWithValue("@VisitDate", VisitDate);
                    command.Parameters.AddWithValue("@Destination", Destination);
                    command.Parameters.AddWithValue("@Purpose", Purpose);
                    command.Parameters.AddWithValue("@Status", Status);

                    connection.Open();

                    RowsAffected = command.ExecuteNonQuery();
                }
            }

            return RowsAffected > 0;
        }

        public static bool DeleteZiyaraSession(int ZiyaraID)
        {
            int RowsAffected = 0;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = "DELETE FROM ZiyaraSession WHERE ZiyaraID = @ZiyaraID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ZiyaraID", ZiyaraID);

                    connection.Open();

                    RowsAffected = command.ExecuteNonQuery();
                }
            }

            return RowsAffected > 0;
        }

        public static DataTable GetAllZiyaraSessions()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = "SELECT * FROM ZiyaraSession";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

        public static DataTable GetZiyaraSessionByID(int ZiyaraID)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = "SELECT * FROM ZiyaraSession WHERE ZiyaraID = @ZiyaraID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ZiyaraID", ZiyaraID);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
     
        }



    }
}

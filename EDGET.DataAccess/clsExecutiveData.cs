
using System;
using System.Data;
using System.Data.SqlClient;

namespace EDGET.DataAccess
{
    public class clsExecutiveData
    {
        // Add New Executive
        public static int AddNewExecutive(int MemberID,int SectorID,string Position,DateTime StartDate,DateTime? EndDate)
        {
            int ExecutiveID = -1;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = @"INSERT INTO Executive
                    (MemberID, SectorID, Position, StartDate, EndDate)
                    OUTPUT INSERTED.ExecutiveID
                    VALUES
                    (@MemberID, @SectorID, @Position, @StartDate, @EndDate)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@MemberID", MemberID);
                    command.Parameters.AddWithValue("@SectorID", SectorID);
                    command.Parameters.Add("@Position", SqlDbType.VarChar, 100).Value = Position;
                    command.Parameters.AddWithValue("@StartDate", StartDate);
                    command.Parameters.Add("@EndDate", SqlDbType.DateTime).Value =(object)EndDate ?? DBNull.Value;

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                        ExecutiveID = Convert.ToInt32(result);
                }
            }

            return ExecutiveID;
        }

        // Update Executive
        public static bool UpdateExecutive(int ExecutiveID,int MemberID,int SectorID,string Position,DateTime StartDate,DateTime? EndDate)
        {
            int RowsAffected = 0;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = @"
                    UPDATE Executive
                    SET MemberID = @MemberID,
                        SectorID = @SectorID,
                        Position = @Position,
                        StartDate = @StartDate,
                        EndDate = @EndDate
                    WHERE ExecutiveID = @ExecutiveID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ExecutiveID", ExecutiveID);
                    command.Parameters.AddWithValue("@MemberID", MemberID);
                    command.Parameters.AddWithValue("@SectorID", SectorID);
                    command.Parameters.Add("@Position", SqlDbType.VarChar, 100).Value = Position;
                    command.Parameters.AddWithValue("@StartDate", StartDate);
                    command.Parameters.Add("@EndDate", SqlDbType.DateTime).Value =(object)EndDate ?? DBNull.Value;

                    connection.Open();

                    RowsAffected = command.ExecuteNonQuery();
                }
            }

            return RowsAffected > 0;
        }

        // Delete Executive
        public static bool DeleteExecutive(int ExecutiveID)
        {
            int RowsAffected = 0;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = "DELETE FROM Executive WHERE ExecutiveID = @ExecutiveID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ExecutiveID", ExecutiveID);

                    connection.Open();

                    RowsAffected = command.ExecuteNonQuery();
                }
            }

            return RowsAffected > 0;
        }

        // Get All Executives
        public static DataTable GetAllExecutives()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = "SELECT * FROM Executive";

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

        // Get Executive By ID
        public static bool GetExecutiveByID(int ExecutiveID,ref int MemberID,ref int SectorID,ref string Position,ref DateTime StartDate,ref DateTime? EndDate)
        {
            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = @"SELECT MemberID, SectorID, Position, StartDate, EndDate
                         FROM Executive
                         WHERE ExecutiveID = @ExecutiveID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ExecutiveID", ExecutiveID);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            MemberID = Convert.ToInt32(reader["MemberID"]);
                            SectorID = Convert.ToInt32(reader["SectorID"]);
                            Position = reader["Position"].ToString();
                            StartDate = Convert.ToDateTime(reader["StartDate"]);

                            EndDate = reader["EndDate"] == DBNull.Value? (DateTime?)null: Convert.ToDateTime(reader["EndDate"]);

                            return true;
                        }
                    }
                }
            }

            return false;
        }
    }
}

using System;
using System.Data;
using System.Data.SqlClient;

namespace EDGET.DataAccess
{
    public class clsSectorData
    {
        // Add New Sector
        public static int AddNewSector(string SectorName, string Description)
        {
            int SectorID = -1;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = @"INSERT INTO Sector (SectorName, Description)
                                 OUTPUT INSERTED.SectorID
                                 VALUES (@SectorName, @Description)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@SectorName", SqlDbType.NVarChar, 100).Value = SectorName;
                    command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value =(object)Description ?? DBNull.Value;

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                        SectorID = Convert.ToInt32(result);
                }
            }

            return SectorID;
        }

        // Update Sector
        public static bool UpdateSector(int SectorID, string SectorName, string Description)
        {
            int RowsAffected = 0;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = @"UPDATE Sector
                                 SET SectorName = @SectorName,
                                     Description = @Description
                                 WHERE SectorID = @SectorID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SectorID", SectorID);
                    command.Parameters.Add("@SectorName", SqlDbType.NVarChar, 100).Value = SectorName;
                    command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value =
                        (object)Description ?? DBNull.Value;

                    connection.Open();

                    RowsAffected = command.ExecuteNonQuery();
                }
            }

            return RowsAffected > 0;
        }

        // Delete Sector
        public static bool DeleteSector(int SectorID)
        {
            int RowsAffected = 0;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = "DELETE FROM Sector WHERE SectorID = @SectorID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SectorID", SectorID);

                    connection.Open();

                    RowsAffected = command.ExecuteNonQuery();
                }
            }

            return RowsAffected > 0;
        }

        // Get All Sectors
        public static DataTable GetAllSectors()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = "SELECT * FROM Sector";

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

        // Get Sector By ID (Using ref Parameters)
        public static bool GetSectorByID(int SectorID,ref string SectorName,ref string Description)
        {
            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = @"SELECT SectorName, Description
                                 FROM Sector
                                 WHERE SectorID = @SectorID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SectorID", SectorID);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            SectorName = reader["SectorName"].ToString();

                            Description = reader["Description"] == DBNull.Value
                                ? null
                                : reader["Description"].ToString();

                            return true;
                        }
                    }
                }
            }

            return false;
        }
    }
}
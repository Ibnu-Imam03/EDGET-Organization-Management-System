using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace EDGET.DataAccess
{
    public class ZiyaraRecord
    {
        // Add New Ziyara Record
        public static int AddNewZiyaraRecord(int ZiyaraSessionID,int ChildID,string VisitSummary,bool HomeTeachingProvided,bool FollowUpRequired,string Remarks)
        {
            int ZiyaraRecordID = -1;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = @"
                    INSERT INTO ZiyaraRecord
                    (ZiyaraSessionID, ChildID, VisitSummary,
                     HomeTeachingProvided, FollowUpRequired, Remarks)
                    OUTPUT INSERTED.ZiyaraRecordID
                    VALUES
                    (@ZiyaraSessionID, @ChildID, @VisitSummary,
                     @HomeTeachingProvided, @FollowUpRequired, @Remarks)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ZiyaraSessionID", ZiyaraSessionID);
                    command.Parameters.AddWithValue("@ChildID", ChildID);

                    command.Parameters.Add("@VisitSummary", SqlDbType.NVarChar, 500).Value =
                        (object)VisitSummary ?? DBNull.Value;

                    command.Parameters.AddWithValue("@HomeTeachingProvided", HomeTeachingProvided);
                    command.Parameters.AddWithValue("@FollowUpRequired", FollowUpRequired);

                    command.Parameters.Add("@Remarks", SqlDbType.NVarChar, 500).Value =
                        (object)Remarks ?? DBNull.Value;

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                        ZiyaraRecordID = Convert.ToInt32(result);
                }
            }

            return ZiyaraRecordID;
        }

        // Update Ziyara Record
        public static bool UpdateZiyaraRecord(int ZiyaraRecordID,int ZiyaraSessionID,int ChildID,string VisitSummary,bool HomeTeachingProvided,bool FollowUpRequired,
            string Remarks)
        {
            int RowsAffected = 0;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = @"
                    UPDATE ZiyaraRecord
                    SET ZiyaraSessionID = @ZiyaraSessionID,
                        ChildID = @ChildID,
                        VisitSummary = @VisitSummary,
                        HomeTeachingProvided = @HomeTeachingProvided,
                        FollowUpRequired = @FollowUpRequired,
                        Remarks = @Remarks
                    WHERE ZiyaraRecordID = @ZiyaraRecordID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ZiyaraRecordID", ZiyaraRecordID);
                    command.Parameters.AddWithValue("@ZiyaraSessionID", ZiyaraSessionID);
                    command.Parameters.AddWithValue("@ChildID", ChildID);

                    command.Parameters.Add("@VisitSummary", SqlDbType.NVarChar, 500).Value =
                        (object)VisitSummary ?? DBNull.Value;

                    command.Parameters.AddWithValue("@HomeTeachingProvided", HomeTeachingProvided);
                    command.Parameters.AddWithValue("@FollowUpRequired", FollowUpRequired);

                    command.Parameters.Add("@Remarks", SqlDbType.NVarChar, 500).Value =
                        (object)Remarks ?? DBNull.Value;

                    connection.Open();

                    RowsAffected = command.ExecuteNonQuery();
                }
            }

            return RowsAffected > 0;
        }

        // Delete Ziyara Record
        public static bool DeleteZiyaraRecord(int ZiyaraRecordID)
        {
            int RowsAffected = 0;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = "DELETE FROM ZiyaraRecord WHERE ZiyaraRecordID = @ZiyaraRecordID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ZiyaraRecordID", ZiyaraRecordID);

                    connection.Open();

                    RowsAffected = command.ExecuteNonQuery();
                }
            }

            return RowsAffected > 0;
        }

        // Get All Ziyara Records
        public static DataTable GetAllZiyaraRecords()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = "SELECT * FROM ZiyaraRecord";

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

        // Get Ziyara Record By ID
        public static DataTable GetZiyaraRecordByID(int ZiyaraRecordID)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = "SELECT * FROM ZiyaraRecord WHERE ZiyaraRecordID = @ZiyaraRecordID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ZiyaraRecordID", ZiyaraRecordID);

                    connection.Open();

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
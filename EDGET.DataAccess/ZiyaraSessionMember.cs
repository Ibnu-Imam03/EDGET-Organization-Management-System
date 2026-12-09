using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace EDGET.DataAccess
{
    public class ZiyaraSessionMember
    {
        // Add New Ziyara Session Member
        public static int AddNewZiyaraSessionMember(int ZiyaraSessionID,int MemberID,bool AttendanceStatus)
        {
            int ZiyaraSessionMemberID = -1;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = @"INSERT INTO ZiyaraSessionMember
                    (ZiyaraSessionID, MemberID, AttendanceStatus)
                    OUTPUT INSERTED.ZiyaraSessionMemberID
                    VALUES
                    (@ZiyaraSessionID, @MemberID, @AttendanceStatus)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ZiyaraSessionID", ZiyaraSessionID);
                    command.Parameters.AddWithValue("@MemberID", MemberID);
                    command.Parameters.AddWithValue("@AttendanceStatus", AttendanceStatus);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                        ZiyaraSessionMemberID = Convert.ToInt32(result);
                }
            }

            return ZiyaraSessionMemberID;
        }

        // Update Ziyara Session Member
        public static bool UpdateZiyaraSessionMember(int ZiyaraSessionMemberID,int ZiyaraSessionID,int MemberID,bool AttendanceStatus)
        {
            int RowsAffected = 0;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = @"UPDATE ZiyaraSessionMember
                    SET ZiyaraSessionID = @ZiyaraSessionID,
                        MemberID = @MemberID,
                        AttendanceStatus = @AttendanceStatus
                    WHERE ZiyaraSessionMemberID = @ZiyaraSessionMemberID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ZiyaraSessionMemberID", ZiyaraSessionMemberID);
                    command.Parameters.AddWithValue("@ZiyaraSessionID", ZiyaraSessionID);
                    command.Parameters.AddWithValue("@MemberID", MemberID);
                    command.Parameters.AddWithValue("@AttendanceStatus", AttendanceStatus);

                    connection.Open();

                    RowsAffected = command.ExecuteNonQuery();
                }
            }

            return RowsAffected > 0;
        }

        // Delete Ziyara Session Member
        public static bool DeleteZiyaraSessionMember(int ZiyaraSessionMemberID)
        {
            int RowsAffected = 0;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = @"
                    DELETE FROM ZiyaraSessionMember
                    WHERE ZiyaraSessionMemberID = @ZiyaraSessionMemberID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ZiyaraSessionMemberID", ZiyaraSessionMemberID);

                    connection.Open();

                    RowsAffected = command.ExecuteNonQuery();
                }
            }

            return RowsAffected > 0;
        }

        // Get All Ziyara Session Members
        public static DataTable GetAllZiyaraSessionMembers()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = "SELECT * FROM ZiyaraSessionMember";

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

        // Get Ziyara Session Member By ID
        public static DataTable GetZiyaraSessionMemberByID(int ZiyaraSessionMemberID)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = @"
                    SELECT * FROM ZiyaraSessionMember
                    WHERE ZiyaraSessionMemberID = @ZiyaraSessionMemberID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ZiyaraSessionMemberID", ZiyaraSessionMemberID);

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
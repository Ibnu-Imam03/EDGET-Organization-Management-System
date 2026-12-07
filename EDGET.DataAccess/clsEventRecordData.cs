
using System;
using System.Data;
using System.Data.SqlClient;

namespace EDGET.DataAccess
{
    public class clsEventRecordData
    {
        // Get Event Record By ID
        public static bool GetEventRecordByID(int EventRecordID,ref int LedByExecutiveID,ref string EventName,ref string EventType,
            ref DateTime EventDate,ref string Location,ref string Description,ref bool Status)
        {
            bool IsFound = false;

            try
            {
                using (SqlConnection Connection = DbConnectionFactory.GetConnection())
                {
                    string Query = @"
                        SELECT *
                        FROM EventRecord
                        WHERE EventRecordID = @EventRecordID";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.Add("@EventRecordID", SqlDbType.Int).Value = EventRecordID;

                        Connection.Open();

                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                LedByExecutiveID = (int)Reader["LedByExecutiveID"];
                                EventName = (string)Reader["EventName"];
                                EventType = (string)Reader["EventType"];
                                EventDate = (DateTime)Reader["EventDate"];

                                Location = Reader["Location"] == DBNull.Value? null : (string)Reader["Location"];

                                Description = Reader["Description"] == DBNull.Value? null : (string)Reader["Description"];

                                Status = (bool)Reader["Status"];

                                IsFound = true;
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                IsFound = false;
            }

            return IsFound;
        }


        // Get All Event Records
        public static DataTable GetAllEventRecords()
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection Connection = DbConnectionFactory.GetConnection())
                {
                    string Query = "SELECT * FROM EventRecord";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Connection.Open();

                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            dt.Load(Reader);
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Return empty DataTable
            }

            return dt;
        }


        // Add New Event Record
        public static int AddNewEventRecord(int LedByExecutiveID,string EventName,string EventType,DateTime EventDate,string Location,
            string Description,bool Status)
        {
            int EventRecordID = -1;

            try
            {
                using (SqlConnection Connection = DbConnectionFactory.GetConnection())
                {
                    string Query = @"
                        INSERT INTO EventRecord
                        (
                            LedByExecutiveID,
                            EventName,
                            EventType,
                            EventDate,
                            Location,
                            Description,
                            Status
                        )
                        VALUES
                        (
                            @LedByExecutiveID,
                            @EventName,
                            @EventType,
                            @EventDate,
                            @Location,
                            @Description,
                            @Status
                        );

                        SELECT SCOPE_IDENTITY();";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.Add("@LedByExecutiveID", SqlDbType.Int)
                            .Value = LedByExecutiveID;

                        Command.Parameters.Add("@EventName", SqlDbType.NVarChar, 100)
                            .Value = EventName;

                        Command.Parameters.Add("@EventType", SqlDbType.NVarChar, 50)
                            .Value = EventType;

                        Command.Parameters.Add("@EventDate", SqlDbType.DateTime)
                            .Value = EventDate;

                        Command.Parameters.Add("@Location", SqlDbType.NVarChar, 150)
                            .Value = (object)Location ?? DBNull.Value;

                        Command.Parameters.Add("@Description", SqlDbType.NVarChar, 500)
                            .Value = (object)Description ?? DBNull.Value;

                        Command.Parameters.Add("@Status", SqlDbType.Bit)
                            .Value = Status;

                        Connection.Open();

                        object Result = Command.ExecuteScalar();

                        if (Result != null && Result != DBNull.Value)
                        {
                            EventRecordID = Convert.ToInt32(Result);
                        }
                    }
                }
            }
            catch (Exception)
            {
                EventRecordID = -1;
            }

            return EventRecordID;
        }


        // Update Event Record
        public static bool UpdateEventRecord(int EventRecordID,int LedByExecutiveID,string EventName,string EventType,
            DateTime EventDate,string Location,string Description,bool Status)
        {
            int RowsAffected = 0;

            try
            {
                using (SqlConnection Connection = DbConnectionFactory.GetConnection())
                {
                    string Query = @"
                        UPDATE EventRecord
                        SET
                            LedByExecutiveID = @LedByExecutiveID,
                            EventName = @EventName,
                            EventType = @EventType,
                            EventDate = @EventDate,
                            Location = @Location,
                            Description = @Description,
                            Status = @Status
                        WHERE EventRecordID = @EventRecordID";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.Add("@EventRecordID", SqlDbType.Int)
                            .Value = EventRecordID;

                        Command.Parameters.Add("@LedByExecutiveID", SqlDbType.Int)
                            .Value = LedByExecutiveID;

                        Command.Parameters.Add("@EventName", SqlDbType.NVarChar, 100)
                            .Value = EventName;

                        Command.Parameters.Add("@EventType", SqlDbType.NVarChar, 50)
                            .Value = EventType;

                        Command.Parameters.Add("@EventDate", SqlDbType.DateTime)
                            .Value = EventDate;

                        Command.Parameters.Add("@Location", SqlDbType.NVarChar, 150)
                            .Value = (object)Location ?? DBNull.Value;

                        Command.Parameters.Add("@Description", SqlDbType.NVarChar, 500)
                            .Value = (object)Description ?? DBNull.Value;

                        Command.Parameters.Add("@Status", SqlDbType.Bit)
                            .Value = Status;

                        Connection.Open();

                        RowsAffected = Command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception)
            {
                RowsAffected = 0;
            }

            return RowsAffected > 0;
        }


        // Delete Event Record
        public static bool DeleteEventRecord(int EventRecordID)
        {
            int RowsAffected = 0;

            try
            {
                using (SqlConnection Connection = DbConnectionFactory.GetConnection())
                {
                    string Query = @"
                        DELETE FROM EventRecord
                        WHERE EventRecordID = @EventRecordID";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.Add("@EventRecordID", SqlDbType.Int)
                            .Value = EventRecordID;

                        Connection.Open();

                        RowsAffected = Command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception)
            {
                RowsAffected = 0;
            }

            return RowsAffected > 0;
        }
    }
}

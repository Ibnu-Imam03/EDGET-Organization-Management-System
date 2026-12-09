
using System;
using System.Data;
using System.Data.SqlClient;

namespace EDGET.DataAccess
{
    public  class clsTeachingRecordData
    {
        public static int AddNewTeachingRecord(DateTime TeachingDate,byte Shift,int ChildID,int MemberID,int RecordedByExecutiveID,
            string Subject,string Topic,string StartingPoint,string StoppingPoint,bool HomeworkAssigned,bool HomeworkCompleted)
        {
            int TeachingRecordID = -1;

            using (SqlConnection Connection = DbConnectionFactory.GetConnection())
            {
                string Query = @"INSERT INTO TeachingRecord
                (
                    TeachingDate, Shift, ChildID, MemberID,
                    RecordedByExecutiveID, Subject, Topic,
                    StartingPoint, StoppingPoint,
                    HomeworkAssigned, HomeworkCompleted
                )
                VALUES
                (
                    @TeachingDate, @Shift, @ChildID, @MemberID,
                    @RecordedByExecutiveID, @Subject, @Topic,
                    @StartingPoint, @StoppingPoint,
                    @HomeworkAssigned, @HomeworkCompleted
                );
                SELECT SCOPE_IDENTITY();";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@TeachingDate", TeachingDate);
                    Command.Parameters.AddWithValue("@Shift", Shift);
                    Command.Parameters.AddWithValue("@ChildID", ChildID);
                    Command.Parameters.AddWithValue("@MemberID", MemberID);
                    Command.Parameters.AddWithValue("@RecordedByExecutiveID", RecordedByExecutiveID);
                    Command.Parameters.AddWithValue("@Subject", Subject);
                    Command.Parameters.AddWithValue("@Topic", Topic);
                    Command.Parameters.AddWithValue("@StartingPoint", (object)StartingPoint ?? DBNull.Value);
                    Command.Parameters.AddWithValue("@StoppingPoint", (object)StoppingPoint ?? DBNull.Value);
                    Command.Parameters.AddWithValue("@HomeworkAssigned", HomeworkAssigned);
                    Command.Parameters.AddWithValue("@HomeworkCompleted", HomeworkCompleted);

                    try
                    {
                        Connection.Open();

                        object Result = Command.ExecuteScalar();

                        if (Result != null && int.TryParse(Result.ToString(), out int ID))
                            TeachingRecordID = ID;
                    }
                    catch
                    {
                        TeachingRecordID = -1;
                    }
                }
            }

            return TeachingRecordID;
        }

        public static bool UpdateTeachingRecord(int TeachingRecordID,DateTime TeachingDate,byte Shift,int ChildID,int MemberID,
            int RecordedByExecutiveID,string Subject,string Topic,string StartingPoint,string StoppingPoint,bool HomeworkAssigned,bool HomeworkCompleted)
        {
            int RowsAffected = 0;

            using (SqlConnection Connection = DbConnectionFactory.GetConnection())
            {
                string Query = @"UPDATE TeachingRecord SET
                    TeachingDate = @TeachingDate,
                    Shift = @Shift,
                    ChildID = @ChildID,
                    MemberID = @MemberID,
                    RecordedByExecutiveID = @RecordedByExecutiveID,
                    Subject = @Subject,
                    Topic = @Topic,
                    StartingPoint = @StartingPoint,
                    StoppingPoint = @StoppingPoint,
                    HomeworkAssigned = @HomeworkAssigned,
                    HomeworkCompleted = @HomeworkCompleted
                    WHERE TeachingRecordID = @TeachingRecordID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@TeachingRecordID", TeachingRecordID);
                    Command.Parameters.AddWithValue("@TeachingDate", TeachingDate);
                    Command.Parameters.AddWithValue("@Shift", Shift);
                    Command.Parameters.AddWithValue("@ChildID", ChildID);
                    Command.Parameters.AddWithValue("@MemberID", MemberID);
                    Command.Parameters.AddWithValue("@RecordedByExecutiveID", RecordedByExecutiveID);
                    Command.Parameters.AddWithValue("@Subject", Subject);
                    Command.Parameters.AddWithValue("@Topic", Topic);
                    Command.Parameters.AddWithValue("@StartingPoint", (object)StartingPoint ?? DBNull.Value);
                    Command.Parameters.AddWithValue("@StoppingPoint", (object)StoppingPoint ?? DBNull.Value);
                    Command.Parameters.AddWithValue("@HomeworkAssigned", HomeworkAssigned);
                    Command.Parameters.AddWithValue("@HomeworkCompleted", HomeworkCompleted);

                    try
                    {
                        Connection.Open();
                        RowsAffected = Command.ExecuteNonQuery();
                    }
                    catch
                    {
                        RowsAffected = 0;
                    }
                }
            }

            return RowsAffected > 0;
        }

        public static bool DeleteTeachingRecord(int TeachingRecordID)
        {
            int RowsAffected = 0;

            using (SqlConnection Connection = DbConnectionFactory.GetConnection())
            {
                string Query = "DELETE FROM TeachingRecord WHERE TeachingRecordID = @TeachingRecordID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@TeachingRecordID", TeachingRecordID);

                    try
                    {
                        Connection.Open();
                        RowsAffected = Command.ExecuteNonQuery();
                    }
                    catch
                    {
                        RowsAffected = 0;
                    }
                }
            }

            return RowsAffected > 0;
        }

        public static bool GetTeachingRecordByID(int TeachingRecordID,ref DateTime TeachingDate,ref byte Shift,ref int ChildID,ref int MemberID,
            ref int RecordedByExecutiveID,ref string Subject,ref string Topic,ref string StartingPoint,ref string StoppingPoint,ref bool HomeworkAssigned,ref bool HomeworkCompleted)
        {
            bool IsFound = false;

            using (SqlConnection Connection = DbConnectionFactory.GetConnection())
            {
                string Query = "SELECT * FROM TeachingRecord WHERE TeachingRecordID = @TeachingRecordID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@TeachingRecordID", TeachingRecordID);

                    try
                    {
                        Connection.Open();

                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                TeachingDate = (DateTime)Reader["TeachingDate"];
                                Shift = (byte)Reader["Shift"];
                                ChildID = (int)Reader["ChildID"];
                                MemberID = (int)Reader["MemberID"];
                                RecordedByExecutiveID = (int)Reader["RecordedByExecutiveID"];
                                Subject = (string)Reader["Subject"];
                                Topic = (string)Reader["Topic"];
                                StartingPoint = Reader["StartingPoint"] == DBNull.Value ? null : (string)Reader["StartingPoint"];
                                StoppingPoint = Reader["StoppingPoint"] == DBNull.Value ? null : (string)Reader["StoppingPoint"];
                                HomeworkAssigned = (bool)Reader["HomeworkAssigned"];
                                HomeworkCompleted = (bool)Reader["HomeworkCompleted"];

                                IsFound = true;
                            }
                        }
                    }
                    catch
                    {
                        IsFound = false;
                    }
                }
            }

            return IsFound;
        }

        public static DataTable GetAllTeachingRecords()
        {
            DataTable dt = new DataTable();

            using (SqlConnection Connection = DbConnectionFactory.GetConnection())
            {
                string Query = "SELECT * FROM TeachingRecord";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    try
                    {
                        Connection.Open();

                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            dt.Load(Reader);
                        }
                    }
                    catch
                    {
                    }
                }
            }

            return dt;
        }
    }
}

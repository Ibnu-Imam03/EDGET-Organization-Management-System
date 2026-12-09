using System;
using System.Data;
using System.Data.SqlClient;

namespace EDGET.DataAccess
{
    public class clsDocumentData
    {
        // Add New Document
        public static int AddNewDocument(string Title,string DownloadType,string Description,string FilePath,int UploadedByExecutiveID,DateTime UploadDate,bool Status)
        {
            int DocumentID = -1;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = @"INSERT INTO Document
                                (Title, DownloadType, Description, FilePath,
                                 UploadedByExecutiveID, UploadDate, Status)
                                OUTPUT INSERTED.DocumentID
                                VALUES
                                (@Title, @DownloadType, @Description, @FilePath,
                                 @UploadedByExecutiveID, @UploadDate, @Status)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value = Title;
                    command.Parameters.Add("@DownloadType", SqlDbType.VarChar, 50).Value = DownloadType;
                    command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value =(object)Description ?? DBNull.Value;
                    command.Parameters.Add("@FilePath", SqlDbType.NVarChar, 500).Value = FilePath;
                    command.Parameters.AddWithValue("@UploadedByExecutiveID", UploadedByExecutiveID);
                    command.Parameters.AddWithValue("@UploadDate", UploadDate);
                    command.Parameters.AddWithValue("@Status", Status);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                        DocumentID = Convert.ToInt32(result);
                }
            }

            return DocumentID;
        }

        // Update Document
        public static bool UpdateDocument(int DocumentID,string Title,string DownloadType,string Description,string FilePath,int UploadedByExecutiveID,DateTime UploadDate,
            bool Status)
        {
            int RowsAffected = 0;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = @"UPDATE Document
                                SET Title = @Title,
                                    DownloadType = @DownloadType,
                                    Description = @Description,
                                    FilePath = @FilePath,
                                    UploadedByExecutiveID = @UploadedByExecutiveID,
                                    UploadDate = @UploadDate,
                                    Status = @Status
                                WHERE DocumentID = @DocumentID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DocumentID", DocumentID);
                    command.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value = Title;
                    command.Parameters.Add("@DownloadType", SqlDbType.VarChar, 50).Value = DownloadType;
                    command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value =
                        (object)Description ?? DBNull.Value;
                    command.Parameters.Add("@FilePath", SqlDbType.NVarChar, 500).Value = FilePath;
                    command.Parameters.AddWithValue("@UploadedByExecutiveID", UploadedByExecutiveID);
                    command.Parameters.AddWithValue("@UploadDate", UploadDate);
                    command.Parameters.AddWithValue("@Status", Status);

                    connection.Open();

                    RowsAffected = command.ExecuteNonQuery();
                }
            }

            return RowsAffected > 0;
        }

        // Delete Document
        public static bool DeleteDocument(int DocumentID)
        {
            int RowsAffected = 0;

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = "DELETE FROM Document WHERE DocumentID = @DocumentID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DocumentID", DocumentID);

                    connection.Open();

                    RowsAffected = command.ExecuteNonQuery();
                }
            }

            return RowsAffected > 0;
        }

        // Get All Documents
        public static DataTable GetAllDocuments()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = "SELECT * FROM Document";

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

        // Get Document By ID (Using ref Parameters)
        public static bool GetDocumentByID(int DocumentID,ref string Title,ref string DownloadType,ref string Description,ref string FilePath,
            ref int UploadedByExecutiveID,ref DateTime UploadDate,ref bool Status)
        {
            using (SqlConnection connection = DbConnectionFactory.GetConnection())
            {
                string query = @"SELECT Title, DownloadType, Description, FilePath,
                                        UploadedByExecutiveID, UploadDate, Status
                                 FROM Document
                                 WHERE DocumentID = @DocumentID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DocumentID", DocumentID);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Title = reader["Title"].ToString();
                            DownloadType = reader["DownloadType"].ToString();

                            Description = reader["Description"] == DBNull.Value
                                ? null
                                : reader["Description"].ToString();

                            FilePath = reader["FilePath"].ToString();
                            UploadedByExecutiveID = Convert.ToInt32(reader["UploadedByExecutiveID"]);
                            UploadDate = Convert.ToDateTime(reader["UploadDate"]);
                            Status = Convert.ToBoolean(reader["Status"]);

                            return true;
                        }
                    }
                }
            }

            return false;
        }
    }
}
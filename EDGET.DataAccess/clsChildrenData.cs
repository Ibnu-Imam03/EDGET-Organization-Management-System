
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EDGET.DataAccess
{
    public  class clsChildrenData
    {
        // Get Child By ID
        public static bool GetChildByID(int ChildID,ref int PersonID,ref int FamilyID,ref int? Age,ref string Grade,ref string SchoolName)
        {
            try
            {
                using (SqlConnection conn = DbConnectionFactory.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT PersonID, FamilyID, Age, Grade, SchoolName
                      FROM Child
                      WHERE ChildID = @ChildID", conn))
                {
                    cmd.Parameters.Add("@ChildID", SqlDbType.Int).Value = ChildID;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            PersonID = (int)reader["PersonID"];
                            FamilyID = (int)reader["FamilyID"];

                            Age = reader["Age"] == DBNull.Value
                                ? (int?)null
                                : Convert.ToInt32(reader["Age"]);

                            Grade = reader["Grade"].ToString();
                            SchoolName = reader["SchoolName"].ToString();

                            return true;
                        }
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }

            return false;
        }


        // Get All Children
        public static DataTable GetAllChildren()
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = DbConnectionFactory.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT ChildID, PersonID, FamilyID, Age, Grade, SchoolName
              FROM Child", conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);


                      
                    }
                }

                
            }
            catch (Exception ex)
            {
                
            }

            return dt;
        }

        // Add New Child
        public static int AddNewChild(int PersonID, int FamilyID, int? Age, string Grade, string SchoolName)
        {
            try
            {
                using (SqlConnection conn = DbConnectionFactory.GetConnection())
                using (SqlCommand cmd = new SqlCommand(@"INSERT INTO Child (PersonID, FamilyID, Age, Grade, SchoolName)
                                                         VALUES (@PersonID, @FamilyID, @Age, @Grade, @SchoolName);
                                                         SELECT CAST(SCOPE_IDENTITY() AS INT);", conn))   
                {
                    cmd.Parameters.Add("@PersonID", SqlDbType.Int).Value = PersonID;
                    cmd.Parameters.Add("@FamilyID", SqlDbType.Int).Value = FamilyID;
                    cmd.Parameters.Add("@Age", SqlDbType.Int).Value = (object)Age ?? DBNull.Value;
                    cmd.Parameters.Add("@Grade", SqlDbType.VarChar, 30).Value = Grade;
                    cmd.Parameters.Add("@SchoolName", SqlDbType.NVarChar, 150).Value = SchoolName;

                    conn.Open();

                    object result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                        return -1;

                    return Convert.ToInt32(result);
                }
            }
            catch (Exception)
            {
                return -1;
            }
        }

        // Update Child
        public static bool UpdateChild(int ChildID,int PersonID,int FamilyID,int? Age,string Grade,string SchoolName)
        {
            try
            {
                using (SqlConnection conn = DbConnectionFactory.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    @"UPDATE Child
                      SET PersonID = @PersonID,
                          FamilyID = @FamilyID,
                          Age = @Age,
                          Grade = @Grade,
                          SchoolName = @SchoolName
                      WHERE ChildID = @ChildID", conn))
                {
                    cmd.Parameters.Add("@ChildID", SqlDbType.Int).Value = ChildID;
                    cmd.Parameters.Add("@PersonID", SqlDbType.Int).Value = PersonID;
                    cmd.Parameters.Add("@FamilyID", SqlDbType.Int).Value = FamilyID;
                    cmd.Parameters.Add("@Age", SqlDbType.Int).Value =
                        (object)Age ?? DBNull.Value;
                    cmd.Parameters.Add("@Grade", SqlDbType.VarChar, 30).Value = Grade;
                    cmd.Parameters.Add("@SchoolName", SqlDbType.NVarChar, 150).Value =
                        SchoolName;

                    conn.Open();

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }


        // Delete Child
        public static bool DeleteChild(int ChildID)
        {
            try
            {
                using (SqlConnection conn = DbConnectionFactory.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    @"DELETE FROM Child
                      WHERE ChildID = @ChildID", conn))
                {
                    cmd.Parameters.Add("@ChildID", SqlDbType.Int).Value = ChildID;

                    conn.Open();

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}

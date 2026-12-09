
using System;
using System.Data;
using EDGET.DataAccess;

namespace EDGET.Business
{
    public class clsZiyaraSessionBusiness
    {
        public enum enMode
        {
            AddNew = 0,
            Update = 1
        }

        public enMode Mode { get; set; }

        public int ZiyaraID { get; set; }
        public int LedByExecutiveID { get; set; }
        public DateTime VisitDate { get; set; }
        public string Destination { get; set; }
        public string Purpose { get; set; }
        public bool Status { get; set; }

        // Add New Constructor
        public clsZiyaraSessionBusiness()
        {
            ZiyaraID = -1;
            LedByExecutiveID = -1;
            VisitDate = DateTime.Now;
            Destination = "";
            Purpose = "";
            Status = false;

            Mode = enMode.AddNew;
        }

        // Update Constructor
        private clsZiyaraSessionBusiness(int ZiyaraID,int LedByExecutiveID,DateTime VisitDate,string Destination,string Purpose,bool Status)
        {
            this.ZiyaraID = ZiyaraID;
            this.LedByExecutiveID = LedByExecutiveID;
            this.VisitDate = VisitDate;
            this.Destination = Destination;
            this.Purpose = Purpose;
            this.Status = Status;

            Mode = enMode.Update;
        }

        // Add New
        private bool _AddNewZiyaraSession()
        {
            ZiyaraID = ZiyaraSession.AddNewZiyaraSession(LedByExecutiveID,VisitDate,Destination,Purpose,Status);

            return ZiyaraID != -1;
        }

        // Update
        private bool _UpdateZiyaraSession()
        {
            return ZiyaraSession.UpdateZiyaraSession(ZiyaraID,LedByExecutiveID,VisitDate,Destination,Purpose,Status);
        }

        // Save
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:

                    if (_AddNewZiyaraSession())
                    {
                        Mode = enMode.Update;
                        return true;
                    }

                    return false;

                case enMode.Update:

                    return _UpdateZiyaraSession();
            }

            return false;
        }

        // Find
        public static clsZiyaraSessionBusiness Find(int ZiyaraID)
        {
            DataTable dt = ZiyaraSession.GetZiyaraSessionByID(ZiyaraID);

            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];

            return new clsZiyaraSessionBusiness(Convert.ToInt32(row["ZiyaraID"]),Convert.ToInt32(row["LedByExecutiveID"]),Convert.ToDateTime(row["VisitDate"]),
                row["Destination"].ToString(),row["Purpose"].ToString(),Convert.ToBoolean(row["Status"])
            );
        }

        // Delete
        public static bool DeleteZiyaraSession(int ZiyaraID)
        {
            return ZiyaraSession.DeleteZiyaraSession(ZiyaraID);
        }

        // Get All
        public static DataTable GetAllZiyaraSessions()
        {
            return ZiyaraSession.GetAllZiyaraSessions();
        }

        // Get By ID
        public static DataTable GetZiyaraSessionByID(int ZiyaraID)
        {
            return ZiyaraSession.GetZiyaraSessionByID(ZiyaraID);
        }
    }
}


using System;
using System.Data;
using EDGET.DataAccess;

namespace EDGET.Business
{
    public class clsZiyaraRecordBusiness
    {
        public enum enMode
        {
            AddNew = 0,
            Update = 1
        }

        public enMode Mode { get; set; }

        public int ZiyaraRecordID { get; set; }
        public int ZiyaraSessionID { get; set; }
        public int ChildID { get; set; }
        public string VisitSummary { get; set; }
        public bool HomeTeachingProvided { get; set; }
        public bool FollowUpRequired { get; set; }
        public string Remarks { get; set; }

        // Add New Constructor
        public clsZiyaraRecordBusiness(int ZiyaraSessionID)
        {
            this.ZiyaraSessionID = ZiyaraSessionID;

            ZiyaraRecordID = -1;
            ChildID = -1;
            VisitSummary = "";
            HomeTeachingProvided = false;
            FollowUpRequired = false;
            Remarks = "";

            Mode = enMode.AddNew;
        }

        // Update Constructor
        private clsZiyaraRecordBusiness(int ZiyaraRecordID,int ZiyaraSessionID,int ChildID,string VisitSummary,bool HomeTeachingProvided,bool FollowUpRequired,string Remarks)
        {
            this.ZiyaraRecordID = ZiyaraRecordID;
            this.ZiyaraSessionID = ZiyaraSessionID;
            this.ChildID = ChildID;
            this.VisitSummary = VisitSummary;
            this.HomeTeachingProvided = HomeTeachingProvided;
            this.FollowUpRequired = FollowUpRequired;
            this.Remarks = Remarks;

            Mode = enMode.Update;
        }

        // Add New
        private bool _AddNewZiyaraRecord()
        {
            ZiyaraRecordID = ZiyaraRecord.AddNewZiyaraRecord(ZiyaraSessionID,ChildID,VisitSummary,HomeTeachingProvided,FollowUpRequired,Remarks);

            return ZiyaraRecordID != -1;
        }

        // Update
        private bool _UpdateZiyaraRecord()
        {
            return ZiyaraRecord.UpdateZiyaraRecord(ZiyaraRecordID,ZiyaraSessionID,ChildID,VisitSummary,HomeTeachingProvided,FollowUpRequired,Remarks);
        }

        // Save
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:

                    if (_AddNewZiyaraRecord())
                    {
                        Mode = enMode.Update;
                        return true;
                    }

                    return false;

                case enMode.Update:

                    return _UpdateZiyaraRecord();
            }

            return false;
        }

        // Find
        public static clsZiyaraRecordBusiness Find(int ZiyaraRecordID)
        {
            DataTable dt = ZiyaraRecord.GetZiyaraRecordByID(ZiyaraRecordID);

            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];

            return new clsZiyaraRecordBusiness(
                Convert.ToInt32(row["ZiyaraRecordID"]),
                Convert.ToInt32(row["ZiyaraSessionID"]),
                Convert.ToInt32(row["ChildID"]),
                row["VisitSummary"] == DBNull.Value ? "" : row["VisitSummary"].ToString(),
                Convert.ToBoolean(row["HomeTeachingProvided"]),
                Convert.ToBoolean(row["FollowUpRequired"]),
                row["Remarks"] == DBNull.Value ? "" : row["Remarks"].ToString()
            );
        }

        // Delete
        public static bool DeleteZiyaraRecord(int ZiyaraRecordID)
        {
            return ZiyaraRecord.DeleteZiyaraRecord(ZiyaraRecordID);
        }

        // Get All
        public static DataTable GetAllZiyaraRecords()
        {
            return ZiyaraRecord.GetAllZiyaraRecords();
        }

        // Get By ID
        public static DataTable GetZiyaraRecordByID(int ZiyaraRecordID)
        {
            return ZiyaraRecord.GetZiyaraRecordByID(ZiyaraRecordID);
        }
    }
}

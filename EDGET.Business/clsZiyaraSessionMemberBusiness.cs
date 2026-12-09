
using System;
using System.Data;
using EDGET.DataAccess;

namespace EDGET.Business
{
    public class clsZiyaraSessionMemberBusiness
    {
        public enum enMode
        {
            AddNew = 0,
            Update = 1
        }

        public enMode Mode { get; set; }

        public int ZiyaraSessionMemberID { get; set; }
        public int ZiyaraSessionID { get; set; }
        public int MemberID { get; set; }
        public bool AttendanceStatus { get; set; }

        // Constructor
        public clsZiyaraSessionMemberBusiness(int ZiyaraSessionID)
        {
            this.ZiyaraSessionID = ZiyaraSessionID;

            Mode = enMode.AddNew;
        }

        // Update Constructor
        private clsZiyaraSessionMemberBusiness(int ZiyaraSessionMemberID,int ZiyaraSessionID,int MemberID,bool AttendanceStatus)
        {
            this.ZiyaraSessionMemberID = ZiyaraSessionMemberID;
            this.ZiyaraSessionID = ZiyaraSessionID;
            this.MemberID = MemberID;
            this.AttendanceStatus = AttendanceStatus;

            Mode = enMode.Update;
        }

        // Add New
        private bool _AddNewZiyaraSessionMember()
        {
            ZiyaraSessionMemberID =ZiyaraSessionMember.AddNewZiyaraSessionMember(ZiyaraSessionID,MemberID,AttendanceStatus);

            return ZiyaraSessionMemberID != -1;
        }

        // Update
        private bool _UpdateZiyaraSessionMember()
        {
            return ZiyaraSessionMember.UpdateZiyaraSessionMember(ZiyaraSessionMemberID,ZiyaraSessionID,MemberID,AttendanceStatus);
        }

        // Save
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:

                    if (_AddNewZiyaraSessionMember())
                    {
                        Mode = enMode.Update;
                        return true;
                    }

                    return false;

                case enMode.Update:

                    return _UpdateZiyaraSessionMember();
            }

            return false;
        }

        // Find
        public static clsZiyaraSessionMemberBusiness Find(int ZiyaraSessionMemberID)
        {
            DataTable dt =ZiyaraSessionMember.GetZiyaraSessionMemberByID(ZiyaraSessionMemberID);

            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];

            return new clsZiyaraSessionMemberBusiness(Convert.ToInt32(row["ZiyaraSessionMemberID"]),Convert.ToInt32(row["ZiyaraSessionID"]),Convert.ToInt32(row["MemberID"]),Convert.ToBoolean(row["AttendanceStatus"])
            );
        }

        // Delete
        public static bool DeleteZiyaraSessionMember(int ZiyaraSessionMemberID)
        {
            return ZiyaraSessionMember.DeleteZiyaraSessionMember(ZiyaraSessionMemberID);
        }

        // Get All
        public static DataTable GetAllZiyaraSessionMembers()
        {
            return ZiyaraSessionMember.GetAllZiyaraSessionMembers();
        }

        // Get By ID
        public static DataTable GetZiyaraSessionMemberByID(int ZiyaraSessionMemberID)
        {
            return ZiyaraSessionMember.GetZiyaraSessionMemberByID(ZiyaraSessionMemberID);
        }
    }
}

using System;
using System.Data;
using EDGET.DataAccess;

namespace EDGET.Business
{
    public class clsExecutiveBusiness
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public int ExecutiveID { get; set; }
        public int MemberID { get; set; }
        public int SectorID { get; set; }
        public string Position { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // Add New Constructor
        public clsExecutiveBusiness()
        {
            ExecutiveID = -1;
            MemberID = -1;
            SectorID = -1;
            Position = "";
            StartDate = DateTime.Now;
            EndDate = null;

            Mode = enMode.AddNew;
        }

        // Update Constructor
        private clsExecutiveBusiness(int ExecutiveID,int MemberID,int SectorID,string Position,DateTime StartDate,DateTime? EndDate)
        {
            this.ExecutiveID = ExecutiveID;
            this.MemberID = MemberID;
            this.SectorID = SectorID;
            this.Position = Position;
            this.StartDate = StartDate;
            this.EndDate = EndDate;

            Mode = enMode.Update;
        }

        // Add New Executive
        private bool _AddNewExecutive()
        {
            ExecutiveID = clsExecutiveData.AddNewExecutive(MemberID,SectorID,Position,StartDate,EndDate);

            return ExecutiveID != -1;
        }

        // Update Executive
        private bool _UpdateExecutive()
        {
            return clsExecutiveData.UpdateExecutive(ExecutiveID,MemberID,SectorID,Position,StartDate,EndDate);
        }

        // Save
        public bool Save()
        {
            bool Result = false;

            switch (Mode)
            {
                case enMode.AddNew:
                    Result = _AddNewExecutive();

                    if (Result)
                        Mode = enMode.Update;

                    break;

                case enMode.Update:
                    Result = _UpdateExecutive();
                    break;
            }

            return Result;
        }

        // Find Executive
        public static clsExecutiveBusiness Find(int ExecutiveID)
        {
            int MemberID = -1;
            int SectorID = -1;
            string Position = "";
            DateTime StartDate = DateTime.MinValue;
            DateTime? EndDate = null;

            bool IsFound = clsExecutiveData.GetExecutiveByID(ExecutiveID,ref MemberID,ref SectorID,ref Position,ref StartDate,ref EndDate);

            if (IsFound)
            {
                return new clsExecutiveBusiness(ExecutiveID,MemberID,SectorID,Position,StartDate,EndDate);
            }

            return null;
        }

        // Delete Executive
        public static bool DeleteExecutive(int ExecutiveID)
        {
            return clsExecutiveData.DeleteExecutive(ExecutiveID);
        }

        // Get All Executives
        public static DataTable GetAllExecutives()
        {
            return clsExecutiveData.GetAllExecutives();
        }

       
    }
}
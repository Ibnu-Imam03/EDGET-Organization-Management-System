using System;
using System.Data;
using EDGET.DataAccess;

namespace EDGET.Business
{
    public class clsSectorBusiness
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;
        public int SectorID { get; set; }
        public string SectorName { get; set; }
        public string Description { get; set; }

        // Add New Constructor
        public clsSectorBusiness()
        {
            SectorID = -1;
            SectorName = "";
            Description = null;

            Mode = enMode.AddNew;
        }

        // Update Constructor
        private clsSectorBusiness(int SectorID, string SectorName, string Description)
        {
            this.SectorID = SectorID;
            this.SectorName = SectorName;
            this.Description = Description;

            Mode = enMode.Update;
        }

        // Add New Sector
        private bool _AddNewSector()
        {
            SectorID = clsSectorData.AddNewSector(SectorName, Description);

            return SectorID != -1;
        }

        // Update Sector
        private bool _UpdateSector()
        {
            return clsSectorData.UpdateSector(SectorID, SectorName, Description);
        }

        // Save
        public bool Save()
        {
            bool Result = false;

            switch (Mode)
            {
                case enMode.AddNew:
                    Result = _AddNewSector();

                    if (Result)
                        Mode = enMode.Update;

                    break;

                case enMode.Update:
                    Result = _UpdateSector();
                    break;
            }

            return Result;
        }

        // Find Sector
        public static clsSectorBusiness Find(int SectorID)
        {
            string SectorName = "";
            string Description = null;

            bool IsFound = clsSectorData.GetSectorByID(SectorID,ref SectorName,ref Description);

            if (IsFound)
            {
                return new clsSectorBusiness(SectorID,SectorName,Description);
            }

            return null;
        }

        // Delete Sector
        public static bool DeleteSector(int SectorID)
        {
            return clsSectorData.DeleteSector(SectorID);
        }

        // Get All Sectors
        public static DataTable GetAllSectors()
        {
            return clsSectorData.GetAllSectors();
        }

       
    }
}
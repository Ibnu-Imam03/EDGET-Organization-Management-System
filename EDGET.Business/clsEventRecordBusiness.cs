
using System;
using System.Data;
using EDGET.DataAccess;

namespace EDGET.Business
{
    public class clsEventRecordBusiness
    {
        public enum enMode { AddNew = 0,Update = 1}

        public enMode Mode = enMode.AddNew;

        public int EventRecordID { get; set; }
        public int LedByExecutiveID { get; set; }

        public string EventName { get; set; }
        public string EventType { get; set; }

        public DateTime EventDate { get; set; }

        public string Location { get; set; }
        public string Description { get; set; }

        public bool Status { get; set; }


        // Constructor
        public clsEventRecordBusiness()
        {
            EventRecordID = -1;
            LedByExecutiveID = -1;

            EventName = "";
            EventType = "";

            EventDate = DateTime.Now;

            Location = null;
            Description = null;

            Status = true;

            Mode = enMode.AddNew;
        }


        // Private Constructor
        private clsEventRecordBusiness(int EventRecordID,int LedByExecutiveID,string EventName,string EventType,
            DateTime EventDate,string Location,string Description,bool Status)
        {
            this.EventRecordID = EventRecordID;
            this.LedByExecutiveID = LedByExecutiveID;

            this.EventName = EventName;
            this.EventType = EventType;

            this.EventDate = EventDate;

            this.Location = Location;
            this.Description = Description;

            this.Status = Status;

            Mode = enMode.Update;
        }


        // Get Event Record By ID
        public static clsEventRecordBusiness GetEventRecordByID(int EventRecordID)
        {
            int LedByExecutiveID = -1;

            string EventName = "";
            string EventType = "";

            DateTime EventDate = DateTime.Now;

            string Location = null;
            string Description = null;

            bool Status = false;

            bool IsFound = clsEventRecordData.GetEventRecordByID(EventRecordID,ref LedByExecutiveID,ref EventName,ref EventType,
                ref EventDate,ref Location,ref Description,ref Status
            );

            if (IsFound)
            {
                return new clsEventRecordBusiness(EventRecordID,LedByExecutiveID,EventName,EventType,EventDate,Location,Description,Status);
            }

            return null;
        }


        // Get All Event Records
        public static DataTable GetAllEventRecords()
        {
            return clsEventRecordData.GetAllEventRecords();
        }


        // Save
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (boolSave())
                    {
                        Mode = enMode.Update;
                        return true;
                    }

                    return false;

                case enMode.Update:
                    return boolSave();
            }

            return false;
        }


        // boolSave
        private bool boolSave()
        {
            switch (Mode)
            {
                case enMode.AddNew:

                    EventRecordID = clsEventRecordData.AddNewEventRecord(LedByExecutiveID,EventName,EventType,EventDate,Location,Description,Status
                    );

                    return EventRecordID != -1;


                case enMode.Update:

                    return clsEventRecordData.UpdateEventRecord(EventRecordID,LedByExecutiveID,EventName,EventType,EventDate,Location,Description,Status
                    );
            }

            return false;
        }


        // Delete
        public static bool DeleteEventRecord(int EventRecordID)
        {
            return clsEventRecordData.DeleteEventRecord(EventRecordID);
        }
    }
}

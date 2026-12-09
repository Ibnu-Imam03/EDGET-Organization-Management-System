
using System;
using System.Data;
using EDGET.DataAccess;

namespace EDGET.Business
{
    public class clsTeachingRecordBusiness
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enum enShift { Morning = 1, Evening = 2 }

        public enMode Mode = enMode.AddNew;

        public int TeachingRecordID { get; set; }
        public DateTime TeachingDate { get; set; }
        public enShift Shift { get; set; }
        public int ChildID { get; set; }
        public int MemberID { get; set; }
        public int RecordedByExecutiveID { get; set; }
        public string Subject { get; set; }
        public string Topic { get; set; }
        public string StartingPoint { get; set; }
        public string StoppingPoint { get; set; }
        public bool HomeworkAssigned { get; set; }
        public bool HomeworkCompleted { get; set; }

        public clsTeachingRecordBusiness()
        {
            TeachingRecordID = -1;
            TeachingDate = DateTime.Now;
            Shift = enShift.Morning;
            ChildID = -1;
            MemberID = -1;
            RecordedByExecutiveID = -1;
            Subject = "";
            Topic = "";
            StartingPoint = "";
            StoppingPoint = "";
            HomeworkAssigned = false;
            HomeworkCompleted = false;

            Mode = enMode.AddNew;
        }

        private clsTeachingRecordBusiness(int TeachingRecordID,DateTime TeachingDate,enShift Shift,int ChildID,int MemberID,int RecordedByExecutiveID,
            string Subject,string Topic,string StartingPoint,string StoppingPoint,bool HomeworkAssigned,bool HomeworkCompleted)
        {
            this.TeachingRecordID = TeachingRecordID;
            this.TeachingDate = TeachingDate;
            this.Shift = Shift;
            this.ChildID = ChildID;
            this.MemberID = MemberID;
            this.RecordedByExecutiveID = RecordedByExecutiveID;
            this.Subject = Subject;
            this.Topic = Topic;
            this.StartingPoint = StartingPoint;
            this.StoppingPoint = StoppingPoint;
            this.HomeworkAssigned = HomeworkAssigned;
            this.HomeworkCompleted = HomeworkCompleted;

            Mode = enMode.Update;
        }

        private bool _AddNewTeachingRecord()
        {
            TeachingRecordID = clsTeachingRecordData.AddNewTeachingRecord(TeachingDate,(byte)Shift,ChildID,MemberID,RecordedByExecutiveID,
                Subject,Topic,StartingPoint,StoppingPoint,HomeworkAssigned,HomeworkCompleted);

            return TeachingRecordID != -1;
        }

        private bool _UpdateTeachingRecord()
        {
            return clsTeachingRecordData.UpdateTeachingRecord(TeachingRecordID,TeachingDate,(byte)Shift,ChildID,MemberID,RecordedByExecutiveID,
                Subject,Topic,StartingPoint,StoppingPoint,HomeworkAssigned,HomeworkCompleted
            );
        }

        private bool boolSave()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    return _AddNewTeachingRecord();

                case enMode.Update:
                    return _UpdateTeachingRecord();
            }

            return false;
        }

        public bool Save()
        {
            if (!boolSave())
                return false;

            Mode = enMode.Update;
            return true;
        }

        public static clsTeachingRecordBusiness GetTeachingRecordByID(int TeachingRecordID)
        {
            DateTime TeachingDate = DateTime.Now;
            byte Shift = 1;
            int ChildID = -1;
            int MemberID = -1;
            int RecordedByExecutiveID = -1;
            string Subject = "";
            string Topic = "";
            string StartingPoint = "";
            string StoppingPoint = "";
            bool HomeworkAssigned = false;
            bool HomeworkCompleted = false;

            bool IsFound = clsTeachingRecordData.GetTeachingRecordByID(TeachingRecordID,ref TeachingDate,ref Shift,ref ChildID,ref MemberID,ref RecordedByExecutiveID,
                ref Subject,ref Topic,ref StartingPoint,ref StoppingPoint,ref HomeworkAssigned,ref HomeworkCompleted);

            if (IsFound)
            {
                return new clsTeachingRecordBusiness(TeachingRecordID,TeachingDate,(enShift)Shift,ChildID,MemberID,
                    RecordedByExecutiveID,Subject,Topic,StartingPoint,StoppingPoint,HomeworkAssigned,HomeworkCompleted
                );
            }

            return null;
        }

        public static DataTable GetAllTeachingRecords()
        {
            return clsTeachingRecordData.GetAllTeachingRecords();
        }

        public static bool DeleteTeachingRecord(int TeachingRecordID)
        {
            return clsTeachingRecordData.DeleteTeachingRecord(TeachingRecordID);
        }
    }
}

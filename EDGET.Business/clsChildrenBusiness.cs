
using System.Data;
using EDGET.DataAccess;

namespace EDGET.Business
{
    public class clsChildrenBusiness
    {
        public int ChildID { get; private set; }
        public int PersonID { get; set; }
        public int FamilyID { get; set; }
        public int? Age { get; set; }

        enum enMode { AddNew = 0 , Update = 1 }
        enMode _Mode = enMode.AddNew;

        public ClsPersonBusiness GetPersonInfo
        {
            get
            {
                return ClsPersonBusiness.GetPersonByID(PersonID);
            }
        }

        public ClsFamilyBusiness GetFamilyInfo
        {
            get
            {
                return ClsFamilyBusiness.GetFamilyByID(FamilyID);
            }
        }

        public string Grade { get; set; }
        public string SchoolName { get; set; }

        public clsChildrenBusiness()
        {
            ChildID = -1;
            PersonID = -1;
            FamilyID = -1;
            Age = null;
            Grade = "";
            SchoolName = "";
            _Mode = enMode.AddNew;
        }
        public clsChildrenBusiness(int ChildID,int PersonID,int FamilyID,int? Age,string Grade,string SchoolName)
        {
            this.ChildID = ChildID;
            this.PersonID = PersonID;
            this.FamilyID = FamilyID;
            this.Age = Age;
            this.Grade = Grade;
            this.SchoolName = SchoolName;
            
            _Mode = enMode.Update;
        }

        // Find Child By ID
        public static clsChildrenBusiness Find(int ChildID)
        {

            int PersonID = -1;
            int FamilyID = -1;
            int? Age = null;
            string Grade = "";
            string SchoolName = "";

            bool IsFound = clsChildrenData.GetChildByID(ChildID,ref PersonID,ref FamilyID,ref Age,ref Grade,ref SchoolName);

            if (IsFound)
            {

                return new clsChildrenBusiness(ChildID, PersonID, FamilyID, Age, Grade, SchoolName);

            }
            return  null;
        }


        // Get All Children
        public static DataTable GetAllChildren()
        {
            return clsChildrenData.GetAllChildren();
        }


        // Add New Child
        private  int AddNewChild()
        {
            return clsChildrenData.AddNewChild(PersonID, FamilyID,Age,Grade,SchoolName);
        }


        // Update Child
        private bool Update()
        {
            return clsChildrenData.UpdateChild(ChildID,PersonID,FamilyID,Age,Grade,SchoolName);
        }

        public bool Save()
        {
            switch (_Mode) 
            {
                    case enMode.AddNew:
                    {
                        if ( AddNewChild() > 0)
                        {
                            _Mode = enMode.Update;
                            return true;
                        }
                        return false;
                    }
                    case enMode.Update:
                    {
                        return Update();
                    }

                    return false;
             
            }
            return false;
        }

        // Delete Child
        public static bool Delete(int ChildID)
        {
            return clsChildrenData.DeleteChild(ChildID);
        }
    }
}

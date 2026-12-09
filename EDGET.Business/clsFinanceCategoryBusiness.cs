
using System;
using System.Data;
using EDGET.DataAccess;

namespace EDGET.Business
{
    public class clsFinanceCategoryBusiness
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public bool TransactionType { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; }

        public clsFinanceCategoryBusiness()
        {
            CategoryID = -1;
            CategoryName = "";
            TransactionType = false;
            Description = "";
            Status = true;

            Mode = enMode.AddNew;
        }

        private clsFinanceCategoryBusiness(int CategoryID, string CategoryName,bool TransactionType, string Description, bool Status)
        {
            this.CategoryID = CategoryID;
            this.CategoryName = CategoryName;
            this.TransactionType = TransactionType;
            this.Description = Description;
            this.Status = Status;

            Mode = enMode.Update;
        }

        public static DataTable GetAllFinanceCategories()
        {
            return clsFinanceCategoryData.GetAllFinanceCategories();
        }

        public static clsFinanceCategoryBusiness GetFinanceCategoryByID(int CategoryID)
        {
            string CategoryName = "";
            bool TransactionType = false;
            string Description = "";
            bool Status = false;

            bool IsFound = clsFinanceCategoryData.GetFinanceCategoryByID(
                CategoryID,
                ref CategoryName,
                ref TransactionType,
                ref Description,
                ref Status);

            if (IsFound)
            {
                return new clsFinanceCategoryBusiness(CategoryID, CategoryName,TransactionType, Description, Status);
            }

            return null;
        }

        private bool _AddNewFinanceCategory()
        {
            CategoryID = clsFinanceCategoryData.AddNewFinanceCategory(CategoryName, TransactionType, Description, Status);

            return CategoryID != -1;
        }

        private bool _UpdateFinanceCategory()
        {
            return clsFinanceCategoryData.UpdateFinanceCategory(
                CategoryID, CategoryName,
                TransactionType, Description, Status);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:

                    if (_AddNewFinanceCategory())
                    {
                        Mode = enMode.Update;
                        return true;
                    }

                    return false;

                case enMode.Update:
                    return _UpdateFinanceCategory();
            }

            return false;
        }

        public static bool DeleteFinanceCategory(int CategoryID)
        {
            return clsFinanceCategoryData.DeleteFinanceCategory(CategoryID);
        }
    }
}

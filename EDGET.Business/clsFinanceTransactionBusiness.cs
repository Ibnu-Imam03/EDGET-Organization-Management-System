
using System;
using System.Data;
using EDGET.DataAccess;

namespace EDGET.Business
{
    public class clsFinanceTransactionBusiness
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public int TransactionID { get; set; }
        public int CategoryID { get; set; }
        public DateTime TransactionDate { get; set; }
        public bool TransactionType { get; set; }
        public int? UnitSale { get; set; }
        public decimal? UnitAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string StatusDescription { get; set; }
        public string ReferenceNumber { get; set; }
        public int RecordedByExecutiveID { get; set; }

        public clsFinanceTransactionBusiness()
        {
            TransactionID = -1;
            CategoryID = -1;
            TransactionDate = DateTime.Now;
            TransactionType = false;
            UnitSale = null;
            UnitAmount = null;
            TotalAmount = 0;
            StatusDescription = null;
            ReferenceNumber = null;
            RecordedByExecutiveID = -1;

            Mode = enMode.AddNew;
        }

        private clsFinanceTransactionBusiness(int TransactionID, int CategoryID, DateTime TransactionDate,bool TransactionType, int? UnitSale, decimal? UnitAmount,
            decimal TotalAmount, string StatusDescription,string ReferenceNumber, int RecordedByExecutiveID)
        {
            this.TransactionID = TransactionID;
            this.CategoryID = CategoryID;
            this.TransactionDate = TransactionDate;
            this.TransactionType = TransactionType;
            this.UnitSale = UnitSale;
            this.UnitAmount = UnitAmount;
            this.TotalAmount = TotalAmount;
            this.StatusDescription = StatusDescription;
            this.ReferenceNumber = ReferenceNumber;
            this.RecordedByExecutiveID = RecordedByExecutiveID;

            Mode = enMode.Update;
        }

        public static DataTable GetAllFinanceTransactions()
        {
            return clsFinanceTransactionData.GetAllFinanceTransactions();
        }

        public static clsFinanceTransactionBusiness GetFinanceTransactionByID(int TransactionID)
        {
            int CategoryID = -1;
            DateTime TransactionDate = DateTime.Now;
            bool TransactionType = false;
            int? UnitSale = null;
            decimal? UnitAmount = null;
            decimal TotalAmount = 0;
            string StatusDescription = null;
            string ReferenceNumber = null;
            int RecordedByExecutiveID = -1;

            bool IsFound = clsFinanceTransactionData.GetFinanceTransactionByID(
                TransactionID,
                ref CategoryID,
                ref TransactionDate,
                ref TransactionType,
                ref UnitSale,
                ref UnitAmount,
                ref TotalAmount,
                ref StatusDescription,
                ref ReferenceNumber,
                ref RecordedByExecutiveID);

            if (IsFound)
            {
                return new clsFinanceTransactionBusiness(
                    TransactionID, CategoryID, TransactionDate,
                    TransactionType, UnitSale, UnitAmount,
                    TotalAmount, StatusDescription,
                    ReferenceNumber, RecordedByExecutiveID);
            }

            return null;
        }

        private bool _AddNewFinanceTransaction()
        {
            TransactionID = clsFinanceTransactionData.AddNewFinanceTransaction(
                CategoryID, TransactionDate, TransactionType,
                UnitSale, UnitAmount, TotalAmount,
                StatusDescription, ReferenceNumber,
                RecordedByExecutiveID);

            return TransactionID != -1;
        }

        private bool _UpdateFinanceTransaction()
        {
            return clsFinanceTransactionData.UpdateFinanceTransaction(
                TransactionID, CategoryID, TransactionDate,
                TransactionType, UnitSale, UnitAmount,
                TotalAmount, StatusDescription, ReferenceNumber,
                RecordedByExecutiveID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewFinanceTransaction())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateFinanceTransaction();
            }

            return false;
        }

        public static bool DeleteFinanceTransaction(int TransactionID)
        {
            return clsFinanceTransactionData.DeleteFinanceTransaction(TransactionID);
        }
    }
}

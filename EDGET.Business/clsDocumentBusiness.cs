using System;
using System.Data;
using EDGET.DataAccess;

namespace EDGET.Business
{
    public class clsDocumentBusiness
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public int DocumentID { get; set; }
        public string Title { get; set; }
        public string DownloadType { get; set; }
        public string Description { get; set; }
        public string FilePath { get; set; }
        public int UploadedByExecutiveID { get; set; }
        public DateTime UploadDate { get; set; }
        public bool Status { get; set; }

        // Add New Constructor
        public clsDocumentBusiness()
        {
            DocumentID = -1;
            Title = "";
            DownloadType = "";
            Description = null;
            FilePath = "";
            UploadedByExecutiveID = -1;
            UploadDate = DateTime.Now;
            Status = true;

            Mode = enMode.AddNew;
        }

        // Update Constructor
        private clsDocumentBusiness(int DocumentID,string Title,string DownloadType,string Description,string FilePath,int UploadedByExecutiveID,DateTime UploadDate,
            bool Status)
        {
            this.DocumentID = DocumentID;
            this.Title = Title;
            this.DownloadType = DownloadType;
            this.Description = Description;
            this.FilePath = FilePath;
            this.UploadedByExecutiveID = UploadedByExecutiveID;
            this.UploadDate = UploadDate;
            this.Status = Status;

            Mode = enMode.Update;
        }

        // Add New Document
        private bool _AddNewDocument()
        {
            DocumentID = clsDocumentData.AddNewDocument(Title,DownloadType,Description,FilePath,UploadedByExecutiveID,UploadDate,Status);

            return DocumentID != -1;
        }

        // Update Document
        private bool _UpdateDocument()
        {
            return clsDocumentData.UpdateDocument(DocumentID,Title,DownloadType,Description,FilePath,UploadedByExecutiveID,UploadDate,Status);
        }

        // Save
        public bool Save()
        {
            bool Result = false;

            switch (Mode)
            {
                case enMode.AddNew:
                    Result = _AddNewDocument();

                    if (Result)
                        Mode = enMode.Update;

                    break;

                case enMode.Update:
                    Result = _UpdateDocument();
                    break;
            }

            return Result;
        }

        // Find Document
        public static clsDocumentBusiness Find(int DocumentID)
        {
            string Title = "";
            string DownloadType = "";
            string Description = null;
            string FilePath = "";
            int UploadedByExecutiveID = -1;
            DateTime UploadDate = DateTime.MinValue;
            bool Status = false;

            bool IsFound = clsDocumentData.GetDocumentByID(DocumentID,ref Title,ref DownloadType,ref Description,ref FilePath,
                ref UploadedByExecutiveID,ref UploadDate,ref Status);

            if (IsFound)
            {
                return new clsDocumentBusiness(DocumentID,Title,DownloadType,Description,FilePath,UploadedByExecutiveID,UploadDate,Status);
            }

            return null;
        }

        // Delete Document
        public static bool DeleteDocument(int DocumentID)
        {
            return clsDocumentData.DeleteDocument(DocumentID);
        }

        // Get All Documents
        public static DataTable GetAllDocuments()
        {
            return clsDocumentData.GetAllDocuments();
        }

        // Get Document By ID (Using ref Parameters)
        public static bool GetDocumentByID(int DocumentID,ref string Title,ref string DownloadType,ref string Description,ref string FilePath,
            ref int UploadedByExecutiveID,ref DateTime UploadDate,ref bool Status)
        {
            return clsDocumentData.GetDocumentByID(DocumentID,ref Title,ref DownloadType,ref Description,ref FilePath,ref UploadedByExecutiveID,ref UploadDate,ref Status);
        }
    }
}
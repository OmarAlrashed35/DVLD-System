using clsData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static clsBusiness.clsLicenses;

namespace clsBusiness
{
    public class clsInternationalLicense
    {
        private enum enMode { AddNew = 1, Update = 2 }
        private enMode _Mode = enMode.Update;

        public int InternationalLicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public int IssuedUsingLocalLicenseID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }
        public int CreatedByUserID { get; set; }
        //-------------------------------------------
        private bool _AddNew()
        {
            InternationalLicenseID = clsInternationalLicense_Data.AddNew_InternationalLicense( ApplicationID, DriverID,
             IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID);
            return InternationalLicenseID > 0;
        }
        //private bool _Update()
        //{
        //    return false;
        //}
        //-------------------------------------------
        private clsInternationalLicense(int InternationalLicenseID, int ApplicationID, int DriverID,
            int IssuedUsingLocalLicenseID, DateTime IssueDate, DateTime ExpirationDate, bool IsActive, int CreatedByUserID)
        {
            this.InternationalLicenseID = InternationalLicenseID;
            this.ApplicationID = ApplicationID;
            this.DriverID = DriverID;
            this.IssuedUsingLocalLicenseID = IssuedUsingLocalLicenseID;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.IsActive = IsActive;
            this.CreatedByUserID = CreatedByUserID;
        }
        public clsInternationalLicense()
        {
            this.InternationalLicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.IssuedUsingLocalLicenseID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.IsActive = false;
            this.CreatedByUserID = -1;
            _Mode = enMode.AddNew;
        }
        //-------------------------------------------

        static public clsInternationalLicense Find(int Inter_License_ID)
        {
            int ApplicationID = -1; 
            int DriverID = -1; 
            int IssuedUsingLocalLicenseID = -1;
            DateTime IssueDate = DateTime.Now; 
            DateTime ExpirationDate = DateTime.Now;
            bool IsActive = false; 
            int CreatedByUserID = -1; 
            if(clsInternationalLicense_Data.Find(Inter_License_ID,ref ApplicationID,ref DriverID,
            ref IssuedUsingLocalLicenseID,ref IssueDate,ref ExpirationDate,ref IsActive,ref CreatedByUserID))
                return new clsInternationalLicense(Inter_License_ID, ApplicationID, DriverID,
                IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID);
            return null;
        }

        public bool Save()
        {
            if (_Mode == enMode.AddNew)
            {
                if (_AddNew())
                {
                    _Mode = enMode.Update;
                    return true;
                }
            }
            //else
            //    return _Update();

            return false;
        }
    }
}

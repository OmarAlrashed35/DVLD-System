using clsData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace clsBusiness
{
    public class clsLicenses
    {
        public enum enIssueReason {FirstTime=1, Renew=2, ReplacementForDamaged=3, ReplacementForLost=4 }
        private enum enMode { AddNew=1,Update=2}
        private enMode _Mode = enMode.Update;
        public int License_ID { get;private set; }
        public int Application_ID { get; set; }
        public int Driver_ID { get; set; }
        public int LicenseClass_ID { get; set; }
        public clsLicenseClasses LicenseClass_Info { get; set; }=null;
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Notes { get; set; }
        public decimal PaidFee { get; set; }
        public bool IsActive { get; set; }
        public byte IssueReason { get; set; }
        public int CreatedByUser_ID { get; set; }

        //------------------
        private bool _AddNew()
        {
            License_ID = clsLicenses_Data.AddNewLicense(Application_ID, Driver_ID, LicenseClass_ID, IssueDate, ExpirationDate
                , Notes, PaidFee, IsActive, IssueReason, CreatedByUser_ID);
            return License_ID > 0;
        }
        //private bool _Update()
        //{
        //    return clsLicenses_Data.UpdateLicense(Application_ID, Driver_ID, LicenseClass_ID, IssueDate, ExpirationDate
        //        , Notes, PaidFee, IsActive, IssueReason, CreatedByUser_ID);
        //}

        //-------------------------------------
        private clsLicenses(int LicenseID, int ApplicationID, int DriverID, int LicenseClassID,
            DateTime issueDate, DateTime expirationDate, string notes, decimal paidFee, bool Isactive
            , byte IssueReason, int CreatedByUserID)
        {
            this.License_ID = LicenseID;
            this.Application_ID = ApplicationID;
            this.Driver_ID = DriverID;
            this.LicenseClass_ID = LicenseClassID;
            this.LicenseClass_Info = clsLicenseClasses.Find_ByID(LicenseClassID);
            this.IssueDate = issueDate;
            this.ExpirationDate = expirationDate;
            this.Notes = notes;
            this.PaidFee = paidFee;
            this.IsActive = Isactive;
            this.IssueReason = IssueReason;
            this.CreatedByUser_ID = CreatedByUserID;
        }
        public clsLicenses()
        {
            this.License_ID = -1;
            this.Application_ID = -1;
            this.Driver_ID = -1;
            this.LicenseClass_ID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.Notes = "";
            this.PaidFee  = -1;
            this.IsActive = false;
            this.IssueReason = 0;
            this.CreatedByUser_ID = -1;
            _Mode = enMode.AddNew;
        }
        //-------------------------------------
        static public bool IsExists(int LicenseID)
        {
            return clsLicenses_Data.IsExists(LicenseID);
        }
        static public bool Is_Active(int LicenseID)
        {
            return clsLicenses_Data.IsActive(LicenseID);
        }
        static public bool Is_Has_InternationalLicense_ByLocalLicense_ID(int LocalLicense_ID)
        {
            return clsLicenses_Data.Is_Has_InternationalLicense_ByLocalLicense_ID(LocalLicense_ID);
        }
        static public int Get_InterLicenseID_ByDriverID(int DriverID)
        {
            return clsLicenses_Data.Get_InterLicenseID_ByDriverID(DriverID);
        }
        //static public bool Is_Has_InternationalLicense_ByDriverID(int Driver_ID)
        //{
        //    return clsLicenses_Data.Is_Has_InternationalLicense_ByDriverID(Driver_ID);
        //}
        static public Dictionary<string, string> GetLicenseInfo(int LicenseID)
        {
            Dictionary<string, string> DriverLicenseInfo = new Dictionary<string, string>();
            if (clsLicenses_Data.GetLicenseInfo(LicenseID,ref DriverLicenseInfo))
            {
                return DriverLicenseInfo;
            }
            return null;
        }
        static public int GetLicenseID_ByAppID(int AppID)
        {
            return clsLicenses_Data.GetLicenseID_ByAppID(AppID);
        }
        static public DataTable GetAllLicenses(int PersonID)
        {
            return clsLicenses_Data.GetAllLicenses(PersonID);
        }
        static public clsLicenses Find(int LicenseID)
        {
            int Application_ID = 0;
            int Driver_ID = 0;
            int LicenseClass_ID = 0;
            DateTime IssueDate = DateTime.Now;
            DateTime ExpirationDate = DateTime.Now;
            string Notes = "";
            decimal PaidFee = 0;
            bool IsActive = false;
            byte IssueReason = 0;
            int CreatedByUser_ID = 0;
            if(clsLicenses_Data.Find(LicenseID,ref Application_ID,ref Driver_ID,ref LicenseClass_ID,ref IssueDate
                ,ref ExpirationDate,ref Notes,ref PaidFee,ref IsActive,ref IssueReason,ref CreatedByUser_ID))
            {
                return new clsLicenses(LicenseID, Application_ID, Driver_ID, LicenseClass_ID, IssueDate
                , ExpirationDate, Notes, PaidFee, IsActive, IssueReason, CreatedByUser_ID);
            }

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
        public bool Deactive()
        {
            return clsLicenses_Data.Deactive(this.License_ID);
        }
        public bool Activate()
        {
            return clsLicenses_Data.Activate(this.License_ID);
        }

        static public DataTable GetAll_InternationalLicenses()
        {
            return clsLicenses_Data.GetAll_InternationalLicenses();
        }
    }
}

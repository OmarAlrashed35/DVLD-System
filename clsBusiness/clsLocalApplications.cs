using clsData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace clsBusiness
{
    public class clsLocalApplications
    {
        private enum enMode { AddNew = 1, Update = 2 }
        private enMode _Mode = enMode.Update;
        public int LocalApplicationID { get; set; }
        public clsLicenseClasses LicenseClassesInfo;
        public clsApplications ApplicationInfo;

        //-----------------------------------------------
        public clsLocalApplications()
        {
            LocalApplicationID = 0;
            LicenseClassesInfo = null;
            ApplicationInfo = null;
            _Mode = enMode.AddNew;
        }
        private clsLocalApplications(int LocalAppID,int licenseClassesID,int applicationID)
        {
            LocalApplicationID = LocalAppID;
            LicenseClassesInfo = clsLicenseClasses.Find_ByID(licenseClassesID);
            ApplicationInfo = clsApplications.Find(applicationID);
        }

        //-----------------------------------------------
        private bool _AddNew()
        {
            LocalApplicationID = clsLocalApplications_Data.AddNew_LocalLicenseApp(LicenseClassesInfo.LicenseClassID, ApplicationInfo.App_ID);
            return LocalApplicationID > 0;
        }
        private bool _Update()
        {
            return clsLocalApplications_Data.Update_LocalLicenseApp(LocalApplicationID, LicenseClassesInfo.LicenseClassID);
        }
        //-----------------------------------------------
        
        static public DataTable GetAll_LocalApplications()
        {
            return clsLocalApplications_Data.GetAll_LocalApplications();
        }

        static public clsLocalApplications Find(int LDL_appID)
        {
            int AppId = 0;
            int LicenseClassId = 0;
            if(clsLocalApplications_Data.Find_ByLocalID(LDL_appID, ref AppId,ref LicenseClassId))
            {
                return new clsLocalApplications(LDL_appID, LicenseClassId, AppId);
            }
            return null;
        }
        public int Get_PassedTests()
        {
            return clsLocalApplications_Data.Get_PassedTests(this.LocalApplicationID);
        }
        static public string IsHaveSameApplication(string NationalNo, string ClassName)
        {
            return clsLocalApplications_Data.IsHaveSameApplication(NationalNo, ClassName);
        }
        public bool Save()
        {
            if (_Mode == enMode.AddNew)
            {
                bool result = _AddNew();
                _Mode = enMode.Update;
                return result;
            }
            return _Update();
        }

    }
}

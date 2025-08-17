using clsData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsBusiness
{
    public class ClsDetainedLicenses
    {
        private enum enMode { AddNew=1,Update=2}
        private enMode Mode = enMode.Update;
        public int DetainID { get; set; }
        public int LicenseID {get;set;}
        public DateTime DetainDate {get;set;}
        public decimal FineFees {get;set;}
        public int CreatedByUserID {get;set;}
        public bool IsReleased {get;set;}
        public DateTime ReleaseDate {get;set;}
        public int ReleasedByUserID {get;set;}
        public int ReleaseApplicationID {get;set;}
        //------------------------------------------------------
        private bool _AddNew()
        {
            DetainID = ClsDetainedLicenses_Data.AddNew( LicenseID, DetainDate,
             FineFees, CreatedByUserID, IsReleased, ReleaseDate,
             ReleasedByUserID, ReleaseApplicationID);
            return DetainID > 0;
        }
        private bool _Update()
        {
            return false;
        }
        //------------------------------------------------------
        private ClsDetainedLicenses(int DetainID, int LicenseID, DateTime DetainDate,
            decimal FineFees, int CreatedByUserID, bool IsReleased, DateTime ReleaseDate,
            int ReleasedByUserID, int ReleaseApplicationID)
        {
            this.DetainID = DetainID;
            this.LicenseID = LicenseID;
            this.DetainDate = DetainDate;
            this.FineFees = FineFees;
            this.CreatedByUserID = CreatedByUserID;
            this.IsReleased = IsReleased;
            this.ReleaseDate = ReleaseDate;
            this.ReleasedByUserID = ReleasedByUserID;
            this.ReleaseApplicationID = ReleaseApplicationID;
        }
        public ClsDetainedLicenses()
        {
            this.DetainID = -1;
            this.LicenseID = -1;
            this.DetainDate = DateTime.Now;
            this.FineFees = 0;
            this.CreatedByUserID = -1;
            this.IsReleased = false;
            this.ReleaseDate = Convert.ToDateTime("01/01/0001");
            this.ReleasedByUserID = -1;
            this.ReleaseApplicationID = -1;
            Mode = enMode.AddNew;
        }
        //------------------------------------------------------
        static public DataTable GetAllLicenses()
        {
            return ClsDetainedLicenses_Data.GetAllLicenses();
        }
        public bool Save()
        {
            if(Mode == enMode.AddNew)
            {
                if(_AddNew())
                {
                    Mode = enMode.Update;
                    return true;
                }
            }
            return _Update();
        }
        static public bool IsDetained(int License_ID)
        {
            return ClsDetainedLicenses_Data.IsDetained(License_ID);
        }
        static public ClsDetainedLicenses Find_ByLicenseID(int License_ID)
        {
            int Detain_ID = -1;
            DateTime Detain_Date = DateTime.Now;
            decimal Fine_Fees = 0;
            int CreatedByUser_ID = -1;
            bool Is_Released = false;
            DateTime Release_Date = Convert.ToDateTime("01/01/0001");
            int ReleasedByUser_ID = -1;
            int ReleaseApplication_ID = -1;

            if (ClsDetainedLicenses_Data.Find_ByLicenseID(ref Detain_ID, License_ID,ref Detain_Date,
            ref Fine_Fees,ref CreatedByUser_ID,ref Is_Released,ref Release_Date,
            ref ReleasedByUser_ID,ref ReleaseApplication_ID))
                return new ClsDetainedLicenses(Detain_ID, License_ID, Detain_Date,
             Fine_Fees, CreatedByUser_ID, Is_Released, Release_Date,
             ReleasedByUser_ID,  ReleaseApplication_ID);

            return null;
        }
        public bool Release()
        {
            return ClsDetainedLicenses_Data.Release(this.DetainID,this.ReleaseDate,this.ReleasedByUserID,this.ReleaseApplicationID);
        }

        
    }
}

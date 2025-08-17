using clsData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace clsBusiness
{
    public class clsApplications
    {
        private enum enMode {AddNew = 1,Update = 2 }
        private enMode _Mode = enMode.Update;
        public int App_ID { get; set; }
        public clsPeople PersonInfo { get; set; }
        public DateTime Date { get; set; }
        public clsServises ServisType { get; set; }
        public string Status { get; set; }
        public DateTime LastStatusDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUser_ID { get; set; }

        //------------------------------------------------------
        private clsApplications(int appID,int personId, DateTime date,int ServisID,string status,
                                DateTime lastStatusDate,decimal Fee,int CreatedUserId)
        {
            App_ID = appID;
            PersonInfo = clsPeople.Find(personId);
            Date = date;
            ServisType = clsServises.Find(ServisID);
            Status = status;
            LastStatusDate = lastStatusDate;
            PaidFees = Fee;
            CreatedByUser_ID = CreatedUserId;
        }

        public clsApplications(int servisID)
        {
            App_ID = 0;
            PersonInfo = null;
            Status = "New";
            CreatedByUser_ID = -1;
            //-----------
            Date = DateTime.Now.Date;
            ServisType = clsServises.Find(servisID);
            LastStatusDate = DateTime.Now.Date;
            PaidFees = ServisType.ServisFee;
            _Mode = enMode.AddNew;
        }
        //------------------------------------------------------
        private bool _AddNewApplication()
        {
            App_ID = clsApplications_Data.AddNew(PersonInfo.PersonId,Date,ServisType.ServisID,
                    (Status=="New")? 1:(Status == "Canceled") ? 2:3 , LastStatusDate, PaidFees,CreatedByUser_ID);
            return App_ID > 0;
        }
        private bool _UpdateApplication()
        {
            int status = (Status == "new") ?1: (Status == "Canceled") ?2:3;
            return clsApplications_Data.Update(App_ID, status, LastStatusDate, CreatedByUser_ID);
        }
        //------------------------------------------------------
        public bool Save()
        {
            if(_Mode == enMode.AddNew)
            {
                bool result = _AddNewApplication();
                _Mode = enMode.Update;
                return result;
            }
            return _UpdateApplication();
        }

        static public bool CancelApplication(int AppId,DateTime LastStatusDate,int CreatedByUserID)
        {
            return clsApplications_Data.Update(AppId,2, LastStatusDate, CreatedByUserID);
        }
        static public clsApplications Find(int Id)
        {
            int personId = 0;
            DateTime date = DateTime.Now.Date;
            int ServisId = 0;
            string status = "";
            DateTime status_lastDate = DateTime.Now.Date;
            decimal paid_fee = 0;
            int createdUserId = 0;
            if (clsApplications_Data.Find(Id, ref personId, ref date, ref ServisId,
                                         ref status, ref status_lastDate, ref paid_fee, ref createdUserId))
            {
                return new clsApplications(Id, personId,date,ServisId,status,status_lastDate,paid_fee,createdUserId);
            }
            return null;
        }




    }
}

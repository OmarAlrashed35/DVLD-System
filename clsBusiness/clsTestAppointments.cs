using clsData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsBusiness
{
    public class clsTestAppointments
    {
        private enum _enMode {AddNew = 1,Update = 2 }
        private _enMode _EnMode = _enMode.Update;
        public int Appointment_ID { get; set; }
        public int TestType_ID { get; set; }
        public int LDL_App_ID { get; set; }
        public DateTime Appointment_Date { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsLocked { get; set; }
        public int RetakeTestApp_ID { get; set; }

        private bool AddNewAppointment()
        {
            Appointment_ID = clsTestAppointment_Data.AddNewAppointment (TestType_ID, LDL_App_ID, Appointment_Date,
                                                    PaidFees, CreatedByUserID, IsLocked, RetakeTestApp_ID);
            return Appointment_ID > 0;
        }
        private bool UpdateAppointment()
        {
            return clsTestAppointment_Data.UpdateAppointment(Appointment_ID, Appointment_Date, CreatedByUserID, IsLocked);
        }

        //-----------------------------------------
        private clsTestAppointments(int Appointment_ID, int testType_ID, int LDL_AppID, DateTime appointment_Date,
                                   decimal paidFees, int createdByUserID, bool isLocked, int retakeTestApp_ID)
        {
            this.Appointment_ID = Appointment_ID;
            this.TestType_ID = testType_ID;
            this.LDL_App_ID = LDL_AppID;
            this.Appointment_Date = appointment_Date;
            this.PaidFees = paidFees;
            this.CreatedByUserID = createdByUserID;
            this.IsLocked = isLocked;
            this.RetakeTestApp_ID = retakeTestApp_ID;
        }
        public clsTestAppointments()
        {
            this.Appointment_ID = -1;
            this.TestType_ID = -1;
            this.LDL_App_ID = -1;
            this.Appointment_Date = DateTime.Now;
            this.PaidFees = -1;
            this.CreatedByUserID = -1;
            this.IsLocked = false;
            this.RetakeTestApp_ID = -1;
            _EnMode = _enMode.AddNew;
        }
        //-----------------------------------------

        static public DataTable getAllAppointments(int LDL_AppID, int TestType_ID)
        {
            return clsTestAppointment_Data.GetAllAppointments(LDL_AppID,TestType_ID);
        }

        static public bool LastTestAppointment_IsPassed(int LDL_AppID, int TestType_ID)
        {
            return clsTestAppointment_Data.LastTestAppointmentIsPassed(LDL_AppID,TestType_ID);
        }

        static public clsTestAppointments Find(int Appointment_ID)
        {
            int testType_ID = 0;
            int LDL_AppID = 0;
            DateTime appointment_Date = DateTime.Now;
            decimal paidFees = 0;
            int createdByUserID = 0;
            bool isLocked = false;
            int retakeTestApp_ID = 0;
            if (clsTestAppointment_Data.Find(Appointment_ID, ref testType_ID, ref LDL_AppID, ref appointment_Date,
                                            ref paidFees, ref createdByUserID, ref isLocked, ref retakeTestApp_ID))
            {
                return new clsTestAppointments(Appointment_ID, testType_ID, LDL_AppID, appointment_Date,
                                               paidFees, createdByUserID, isLocked ,retakeTestApp_ID);
            }

            return null;
        }

        public bool Save()
        {
            if (_EnMode == _enMode.AddNew)
            {
                if (AddNewAppointment())
                {
                    _EnMode = _enMode.Update;
                    return true;
                }
            }
            else
                return UpdateAppointment();
            return false;
        }



    }
}

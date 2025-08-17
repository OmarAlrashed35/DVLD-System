using clsData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsBusiness
{
    public class clsTestResult
    {
        public int TestResultID { get;private set; }
        public int TestAppointmentID { get; set; }
        public bool TestResult{ get; set; }
        public string Notes { get; set; }
        public int CreatedByUserID { get; set; }

        private bool _AddNew()
        {
            TestResultID = clsTestResult_Data.AddNew(TestAppointmentID, TestResult, Notes, CreatedByUserID);
            return TestResultID > 0;
        }
        //----------------------------------------
        private clsTestResult(int TestResultID, int TestAppointmentID, bool TestResult,
                                  string Notes, int CreatedByUserID)
        {
            this.TestResultID = TestResultID;
            this.TestAppointmentID = TestAppointmentID;
            this.TestResult = TestResult;
            this.Notes = Notes;
            this.CreatedByUserID = CreatedByUserID;
        }
        public clsTestResult()
        {
            this.TestResultID = -1;
            this.TestAppointmentID = -1;
            this.TestResult = false;
            this.Notes = "";
            this.CreatedByUserID = -1;
        }

        //----------------------------------------

        public bool Save()
        {
            return _AddNew();
        }
        static public clsTestResult Find_ByID(int Id)
        {
            int TestAppointmentID = 0;
            bool TestResult = false;
            string Notes = "";
            int CreatedByUserID = 0;

            if (clsTestResult_Data.Find(Id, ref TestAppointmentID, ref TestResult,
                                 ref Notes, ref CreatedByUserID))
            {
                return new clsTestResult(Id, TestAppointmentID, TestResult,
                                 Notes, CreatedByUserID);
            }
            return null;
        }

    }
}

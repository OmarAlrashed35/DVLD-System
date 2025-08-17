using clsData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsBusiness
{
    public class clsDrivers
    {
        public int Driver_ID { get; private set; }
        public int Person_ID { get; set; }
        public int CreatedByUser_ID { get; set; }
        public DateTime CreatedDate { get; set; }

        //------------------
        private bool _AddNew()
        {
            Driver_ID = clsDrivers_Data.AddNewDriver(Person_ID,CreatedByUser_ID,CreatedDate);
            return Driver_ID > 0;
        }
        //-------------------------------------
        private clsDrivers(int driver_ID, int person_ID, int createdByUser_ID, DateTime createdDate)
        {
            Driver_ID = driver_ID;
            Person_ID = person_ID;
            CreatedByUser_ID = createdByUser_ID;
            CreatedDate = createdDate;
        }
        public clsDrivers()
        {
            Driver_ID = -1;
            Person_ID = -1;
            CreatedByUser_ID = -1;
            CreatedDate = DateTime.Now;
        }
        //-------------------------------------
        static public DataTable GetAllDrivers()
        {
            return clsDrivers_Data.GetAllDrivers();
        }
        static public int GetDriver_ID(int PersonID)
        {
            return clsDrivers_Data.GetDriverID(PersonID);
        }
        public bool Save()
        {
            return _AddNew();
        }

    }
}

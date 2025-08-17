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
    public class clsManageTestTypes
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Fee { get; set; }
        //-------------------------------------------------
        public clsManageTestTypes(int id,string title,string desc,decimal fee)
        {
            ID = id;
            Title = title;
            Description = desc;
            Fee = fee;
        }
        //-------------------------------------------------
        static public DataTable GetAll_TestTypes()
        {
            return clsManageTestTypes_Data.GetAll_TestTypes();
        }
        static public clsManageTestTypes Find(int id)
        {
            string title = "";
            string desc = "";
            decimal fee = 0;
            if(clsManageTestTypes_Data.Find(id,ref title, ref desc, ref fee))
            {
                return new clsManageTestTypes(id, title, desc, fee);
            }
            return null;
        }
        static public bool Update(int Id, string Title, string Desc, decimal Fee)
        {
            return clsManageTestTypes_Data.Update(Id,Title,Desc,Fee);
        }



    }
}

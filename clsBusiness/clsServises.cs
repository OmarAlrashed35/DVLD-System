using clsData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsBusiness
{
    public class clsServises
    {

        public int ServisID { get; set; }
        public string ServisTitle { get; set;}
        public int ServisFee { get; set;}

        //---------------------------------------

        private clsServises(int ID,string Title,int Fee)
        {
            ServisID = ID;
            ServisTitle = Title;
            ServisFee = Fee;
        }

        //---------------------------------------

        static public DataTable GetAll_Servises()
        {
            return clsServises_Data.GetAll_Servises();
        }

        static public clsServises Find(int Id)
        {
            string Title = "";
            int Fee = 0;
            if (clsServises_Data.Find(Id,ref Title,ref Fee))
            {
                return new clsServises(Id, Title, Fee);
            }
            return null;
        }
        static public clsServises Find(string servisTitle)
        {
            int Id = 0;
            int Fee = 0;
            if (clsServises_Data.Find(ref Id, servisTitle, ref Fee))
            {
                return new clsServises(Id, servisTitle, Fee);
            }
            return null;
        }




    }
}

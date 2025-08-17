using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using clsData;

namespace clsBusiness
{
    public class clsManageApplicationTypes
    {


        static public DataTable GetAllServises()
        {
            return clsManageApplicationTypes_Data.GetAllServises();
        }

        static public bool Update(int Id,string Title,decimal Fee)
        {
            return clsManageApplicationTypes_Data.Update(Id, Title, Fee);
        }


    }
}

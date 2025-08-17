using clsData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsBusiness
{
    public class clsCountries
    {
        static public DataTable GetAllCountris()
        {
            return clsCountriesData.GetCountris();
        }



        static public string FindCountry(int ID)
        {
            return clsCountriesData.Find(ID);
        }


    }
}

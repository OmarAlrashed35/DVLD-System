using clsBusiness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_MyProject
{
    static public class clsGlobal
    {
        static public clsUser CurrentUser = null;
        static public bool _IsEmptyOrWhiteSpace(string value)
        {
            return (value == "" || string.IsNullOrWhiteSpace(value));
        }

    }
}

using clsData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsBusiness
{
    public class clsLicenseClasses
    {
        public int LicenseClassID { get; set; }
        public string ClassName { get; set; }
        public string ClassDescription { get; set; }
        public int MinAllowedAge { get; set; }
        public int DefaultValidityLength { get; set; }
        public decimal ClassFee { get; set; }


        private clsLicenseClasses(int licenseClassID, string className, string classDescription,
                                  int minAllowedAge, int defaultValidityLength, decimal classFee)
        {
            LicenseClassID = licenseClassID;
            ClassName = className;
            ClassDescription = classDescription;
            MinAllowedAge = minAllowedAge;
            DefaultValidityLength = defaultValidityLength;
            ClassFee = classFee;
        }
        
        //----------------------------------------
        
        static public DataTable GetAll_LicenseClasses()
        {
            return clsLicenseClassies_Data.GetAll_LicenseClasses();
        }

        static public clsLicenseClasses Find_ByID(int Id)
        {
            string className = "";
            string classDescription = "";
            int minAllowedAge = 0;
            int defaultValidityLength = 0;
            decimal classFee = 0;

            if (clsLicenseClassies_Data.Find(Id,ref className, ref classDescription,
                                 ref minAllowedAge, ref defaultValidityLength, ref classFee))
            {
                return new clsLicenseClasses(Id, className, classDescription,
                                 minAllowedAge, defaultValidityLength, classFee);
            }
            return null;
        }

    }
}

using clsBusiness;
using DVLD_MyProject.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_MyProject.UserControls
{
    public partial class ctrl_InternationalLicenseInfo : UserControl
    {

        public ctrl_InternationalLicenseInfo()
        {
            InitializeComponent();
        }

        public void ClearData()
        {
            lbl_Name.Text = "-";
            lbl_Inter_License_ID.Text = "-";
            lbl_L_License_ID.Text = "-";
            lbl_National_No.Text = "-";
            lbl_Gendor.Text = "-";
            lbl_Issue_Date.Text = "-";
            lbl_Application_ID.Text = "-";
            lbl_IsActive.Text = "-";
            lbl_DateOfBirth.Text = "-";
            lbl_Driver_ID.Text = "-";
            lbl_ExpirationDate.Text = "-";
            pb_Image.ImageLocation = null;
        }
        public void FillData(int Inter_License_ID)
        {
            if(Inter_License_ID <= 0)
            {
                ClearData();
                return;
            }
            clsInternationalLicense InterLicenseInfo = clsInternationalLicense.Find(Inter_License_ID);
            clsApplications appInfo = clsApplications.Find(InterLicenseInfo.ApplicationID);
            lbl_Name.Text = appInfo.PersonInfo.FullName;
            lbl_Inter_License_ID.Text = InterLicenseInfo.InternationalLicenseID.ToString();
            lbl_L_License_ID.Text = InterLicenseInfo.IssuedUsingLocalLicenseID.ToString();
            lbl_National_No.Text = appInfo.PersonInfo.NationalNo;
            lbl_Gendor.Text = (appInfo.PersonInfo.Gendor)?"Female":"Male";
            lbl_Issue_Date.Text = InterLicenseInfo.IssueDate.ToString();
            lbl_Application_ID.Text = InterLicenseInfo.ApplicationID.ToString();
            lbl_IsActive.Text = (InterLicenseInfo.IsActive) ?"Yes":"No";
            lbl_DateOfBirth.Text = appInfo.PersonInfo.DateOfBirth.ToString();
            lbl_Driver_ID.Text = InterLicenseInfo.DriverID.ToString();
            lbl_ExpirationDate.Text = InterLicenseInfo.ExpirationDate.ToString();
            if (appInfo.PersonInfo.ImagePath != "")
                pb_Image.ImageLocation = appInfo.PersonInfo.ImagePath;
            else if (appInfo.PersonInfo.Gendor)
                pb_Image.Image = Resources.girl;
            else
                pb_Image.Image = Resources.boy;
        }
    }
}

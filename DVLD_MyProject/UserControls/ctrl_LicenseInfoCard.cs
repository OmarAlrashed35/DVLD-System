using clsBusiness;
using DVLD_MyProject.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_MyProject.UserControls
{
    public partial class ctrl_LicenseInfoCard : UserControl
    {
        public enum enLabelsName
        {
            lbl_class = 0,
            lbl_Name = 1,
            lbl_LicenseID = 2,
            lbl_NationalNo = 3,
            lbl_Gender = 4,
            lbl_IssueDate = 5,
            lbl_Reason = 6,
            lbl_notes = 7,
            lbl_IsActive = 8,
            lbl_DateOfBirth = 9,
            lbl_DriverId = 10,
            lbl_ExpirationD = 11,
            lbl_IsDetained = 12
        }
        public ctrl_LicenseInfoCard()
        {
            InitializeComponent();
        }
        public void _RemoveData()
        {
            lbl_class.Text = "-";
            lbl_Name.Text = "-";
            lbl_LicenseID.Text = "-";
            lbl_NationalNo.Text = "-";
            lbl_Gender.Text = "-";
            lbl_IssueDate.Text = "-";
            lbl_Reason.Text = "-";
            lbl_notes.Text = "-";
            lbl_IsActive.Text = "-";
            lbl_DateOfBirth.Text = "-";
            lbl_DriverId.Text = "-";
            lbl_ExpirationDate.Text = "-";
            lbl_IsDetained.Text = "-";
            pb_Image.ImageLocation = "";
        }
        public void UpdateLabelValue(enLabelsName LabelName, string Value)
        {
            groupBox1.Controls[groupBox1.Controls.IndexOfKey(LabelName.ToString())].Text = Value;
        }
        public void _FillData(int LicenseID)
        {
            Dictionary<string, string> DriverLicenseInfo = clsLicenses.GetLicenseInfo(LicenseID);
            if (DriverLicenseInfo != null) 
            {
                lbl_class.Text = DriverLicenseInfo["ClassName"];
                lbl_Name.Text = DriverLicenseInfo["FullName"];
                lbl_LicenseID.Text = DriverLicenseInfo["LicenseID"];
                lbl_NationalNo.Text = DriverLicenseInfo["NationalNo"];
                lbl_Gender.Text = DriverLicenseInfo["Gendor"];
                lbl_IssueDate.Text = DriverLicenseInfo["IssueDate"];
                lbl_Reason.Text = DriverLicenseInfo["IssueReason"];
                lbl_notes.Text = DriverLicenseInfo["Notes"];
                lbl_IsActive.Text = DriverLicenseInfo["IsActive"];
                lbl_DateOfBirth.Text = DriverLicenseInfo["DateOfBirth"];
                lbl_DriverId.Text = DriverLicenseInfo["DriverID"];
                lbl_ExpirationDate.Text = DriverLicenseInfo["ExpirationDate"];
                lbl_IsDetained.Text = DriverLicenseInfo["IsDetained"];
                if (DriverLicenseInfo["ImagePath"] != "")
                    pb_Image.ImageLocation = DriverLicenseInfo["ImagePath"];
                else
                    pb_Image.Image = (DriverLicenseInfo["Gendor"] == "Female") ? Resources.girl : Resources.boy;
            }
            else if(lbl_class.Text != "")
            {
                _RemoveData();
            }
        }
    }
}

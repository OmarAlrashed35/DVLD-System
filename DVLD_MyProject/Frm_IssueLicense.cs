using clsBusiness;
using DVLD_MyProject.UserControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_MyProject
{
    public partial class Frm_IssueLicense : Form
    {
        clsLocalApplications LDL_AppInfo { get; set; } = null;
        public delegate void RefrashAfterDone();
        public event RefrashAfterDone RefrashData;
        //-----------------------------------------
        public Frm_IssueLicense(int LocalAppID)
        {
            InitializeComponent();
            LDL_AppInfo = clsLocalApplications.Find(LocalAppID);
        }
        //-----------------------------------------
        private void Frm_IssueLicense_Load(object sender, EventArgs e)
        {
            ctrl_ShowLocalApplicationDetilse1.FillData(LDL_AppInfo.LocalApplicationID);
            ctrl_ShowApplicationDetilse1.FillData(LDL_AppInfo.LocalApplicationID);
        }
        private void btn_Issue_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are You Sure To Issue The New License","Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
            {
                clsLicenses NewLicenseInfo = new clsLicenses();
                NewLicenseInfo.Driver_ID = clsDrivers.GetDriver_ID(LDL_AppInfo.ApplicationInfo.PersonInfo.PersonId);
                if(NewLicenseInfo.Driver_ID <= 0)
                {
                    clsDrivers newDriverInfo = new clsDrivers();
                    newDriverInfo.Person_ID = LDL_AppInfo.ApplicationInfo.PersonInfo.PersonId;
                    newDriverInfo.CreatedByUser_ID = clsGlobal.CurrentUser.UserID;
                    newDriverInfo.CreatedDate = DateTime.Now;
                    if (newDriverInfo.Save())
                        NewLicenseInfo.Driver_ID = newDriverInfo.Driver_ID;
                    else
                    {
                        MessageBox.Show("New Driver Not Saved, Check A Data", "Error Data Save", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                NewLicenseInfo.Application_ID = LDL_AppInfo.ApplicationInfo.App_ID;
                NewLicenseInfo.LicenseClass_ID = LDL_AppInfo.LicenseClassesInfo.LicenseClassID;
                NewLicenseInfo.IssueDate = DateTime.Now;
                NewLicenseInfo.ExpirationDate = DateTime.Now.Date.AddYears(LDL_AppInfo.LicenseClassesInfo.DefaultValidityLength);
                NewLicenseInfo.Notes = tb_Notes.Text;
                NewLicenseInfo.PaidFee = LDL_AppInfo.LicenseClassesInfo.ClassFee;
                NewLicenseInfo.IsActive = true;
                NewLicenseInfo.IssueReason = Convert.ToByte(clsLicenses.enIssueReason.FirstTime);
                NewLicenseInfo.CreatedByUser_ID = clsGlobal.CurrentUser.UserID;
                if (NewLicenseInfo.Save())
                {
                    clsApplications appInfo = LDL_AppInfo.ApplicationInfo;
                    appInfo.Status = "completed";
                    appInfo.Save();
                    MessageBox.Show("New License Saved Successfully","Data Saved",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    RefrashData?.Invoke();
                    this.Close();
                }
            }
        }
        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
    }
}

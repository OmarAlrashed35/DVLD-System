using clsBusiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DVLD_MyProject
{
    public partial class Frm_NewInternationalLicense_App : Form
    {
        private clsApplications application { get; set; } = null;
        private clsLicenses Local_LicenseInfo { get; set; } = null;
        private int InternationalLicense_ID { get; set; }
        public Frm_NewInternationalLicense_App()
        {
            InitializeComponent();
        }
        private void ApplicationFillData(bool clear = false)
        {
            if(clear)
            {
                lbl_i_L_AppID.Text = "-";
                lbl_AppDate.Text = "-";
                lbl_IssueDate.Text = "-";
                lbl_Fess.Text = "-";
                lbl_i_LicenseID.Text = "-";
                lbl_LocalLicenseID.Text = "-";
                lbl_ExpirationDate.Text = "-";
                lbl_CreatedBy.Text = "-";
            }
            else
            {
                lbl_AppDate.Text = DateTime.Now.ToString();
                lbl_IssueDate.Text = DateTime.Now.ToString();
                lbl_ExpirationDate.Text = DateTime.Now.AddYears(1).ToString();
                lbl_Fess.Text = clsServises.Find(6).ServisFee.ToString();
                lbl_CreatedBy.Text = clsGlobal.CurrentUser.UserName;
            }
        }
        //-----------------------------------

        private void ctrl_LicenseCard_WithFilter1_OnLicenseFound(int obj)
        {
            if (obj > 0)
            {
                btn_Issue.Enabled = true;
                btn_ShowHistory.Enabled = true;
                Local_LicenseInfo = clsLicenses.Find(obj);
                application = clsApplications.Find(Local_LicenseInfo.Application_ID);
                lbl_LocalLicenseID.Text = obj.ToString();
                if(clsLicenses.Is_Has_InternationalLicense_ByLocalLicense_ID(obj))
                {
                    InternationalLicense_ID = clsLicenses.Get_InterLicenseID_ByDriverID(Local_LicenseInfo.Driver_ID);
                    btn_ShowInfo.Enabled = true;
                }
            }
            else
            {
                btn_Issue.Enabled = false;
                btn_ShowHistory.Enabled = false;
                btn_ShowInfo.Enabled = false;
                application = null;
            }
            ApplicationFillData(obj <= 0);
        }
        //-----------------------------------

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Issue_Click(object sender, EventArgs e)
        {
            if (Local_LicenseInfo.LicenseClass_ID != 3)
            {
                MessageBox.Show("This License Class Is Not Alload \n You Can't Issue An International License", "Issue License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Local_LicenseInfo.IsActive)
            {
                MessageBox.Show("This License Is Not Active \n You Can't Issue An International License", "Issue License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (clsLicenses.Is_Has_InternationalLicense_ByLocalLicense_ID(Local_LicenseInfo.License_ID))
            {
                MessageBox.Show("This Person Is Already Has An International License \n You Can't Issue A New One", "Issue License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            clsInternationalLicense newInterLicense = new clsInternationalLicense();
            clsApplications newInterApp = new clsApplications(6);
            newInterApp.PersonInfo = application.PersonInfo;
            newInterApp.Status = "completed";
            newInterApp.CreatedByUser_ID = clsGlobal.CurrentUser.UserID;
            if(!newInterApp.Save())
            {
                MessageBox.Show("Save Is Not Successfully InterApp", "Issue License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            newInterLicense.ApplicationID = newInterApp.App_ID;
            newInterLicense.DriverID = Local_LicenseInfo.Driver_ID;
            newInterLicense.IssuedUsingLocalLicenseID = Local_LicenseInfo.License_ID;
            newInterLicense.IssueDate = DateTime.Now;
            newInterLicense.ExpirationDate = DateTime.Now.AddYears(1);
            newInterLicense.IsActive = true;
            newInterLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            if (!newInterLicense.Save())
            {
                MessageBox.Show("Save Is Not Successfully InterLicense", "Issue License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show("License Issued Successfully", "Issue License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            InternationalLicense_ID = newInterLicense.InternationalLicenseID;
            lbl_i_L_AppID.Text = newInterApp.App_ID.ToString();
            lbl_i_LicenseID.Text = newInterLicense.InternationalLicenseID.ToString();
            btn_ShowInfo.Enabled = true;
            btn_Issue.Enabled = false;
        }

        private void btn_ShowHistory_Click(object sender, EventArgs e)
        {
            Frm_LicenseHistory frm = new Frm_LicenseHistory(application.PersonInfo.PersonId);
            frm.ShowDialog();
        }

        private void btn_ShowInfo_Click(object sender, EventArgs e)
        {
            Frm_InternationalLicenseCard frm = new Frm_InternationalLicenseCard(InternationalLicense_ID);
            frm.ShowDialog();
        }
    }
}

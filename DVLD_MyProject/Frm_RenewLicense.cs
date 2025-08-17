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
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_MyProject
{
    public partial class Frm_RenewLicense : Form
    {
        private clsLicenses LocalLicense { get; set; } = null;
        private clsApplications AppInfo { get; set; } = null;
        private int renewedLicense_ID { get; set; } = -1;
        public Frm_RenewLicense()
        {
            InitializeComponent();
        }
        //--------------------------------------------------------------
        private void ApplicationFillData(bool clear = false)
        {
            if (clear)
            {
                lbl_R_L_AppID.Text = "-";
                lbl_AppDate.Text = "-";
                lbl_IssueDate.Text = "-";
                lbl_ApplicationFess.Text = "-";
                lbl_LicenseFee.Text = "-";
                lbl_Notes.Text = "-";
                lbl_Renewed_LicenseID.Text = "-";
                lbl_OldLicenseID.Text = "-";
                lbl_ExpirationDate.Text = "-";
                lbl_CreatedBy.Text = "-";
                lbl_TotalFees.Text = "-";
            }
            else
            {
                lbl_AppDate.Text = DateTime.Now.ToString();
                lbl_IssueDate.Text = DateTime.Now.ToString();
                lbl_CreatedBy.Text = clsGlobal.CurrentUser.UserName;
            }
        }
        //-----------------------------------
        private void ctrl_LicenseCard_WithFilter1_OnLicenseFound_1(int obj)
        {
            if (obj > 0)
            {
                LocalLicense = ctrl_LicenseCard_WithFilter1.LicenseInfo;
                if (LocalLicense.ExpirationDate > DateTime.Now)
                {
                    MessageBox.Show("License Is Not Expired \n You Can't Renew A License", "Renew License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btn_Renew.Enabled = false;
                    return;
                }
                if (!LocalLicense.IsActive)
                {
                    MessageBox.Show("This License Is Not Active \n You Can't Renew A License", "Renew License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btn_Renew.Enabled = false;
                    return;
                }
                btn_Renew.Enabled = true;
                btn_ShowHistory.Enabled = true;
                AppInfo = clsApplications.Find(LocalLicense.Application_ID);
                lbl_OldLicenseID.Text = LocalLicense.License_ID.ToString();
                lbl_ExpirationDate.Text = DateTime.Now.AddYears(clsLicenseClasses.Find_ByID(LocalLicense.LicenseClass_ID).DefaultValidityLength).ToString();
                //lbl_ExpirationDate.Text = LocalLicense.ExpirationDate.ToString();
                lbl_ApplicationFess.Text = clsServises.Find(2).ServisFee.ToString();
                lbl_LicenseFee.Text = LocalLicense.PaidFee.ToString();
                lbl_TotalFees.Text = (Convert.ToDecimal(lbl_ApplicationFess.Text.Trim()) + Convert.ToDecimal(lbl_LicenseFee.Text.Trim())).ToString();
                
            }
            else
            {
                btn_Renew.Enabled = false;
                btn_ShowHistory.Enabled = false;
                btn_ShowInfo.Enabled = false;

            }
            ApplicationFillData(obj < 0);
        }
        //-----------------------------------

        private void btn_Close_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Renew_Click(object sender, EventArgs e)
        {
            clsApplications RenewLicenseApp = new clsApplications(2);
            RenewLicenseApp.PersonInfo = AppInfo.PersonInfo;
            RenewLicenseApp.Status = "completed";
            RenewLicenseApp.CreatedByUser_ID = clsGlobal.CurrentUser.UserID;
            if (!RenewLicenseApp.Save())
            {
                MessageBox.Show("Save Is Not Successfully RenewApp", "Renew License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            clsLicenses ReewedLicenseInfo = new clsLicenses();
            ReewedLicenseInfo.Application_ID = RenewLicenseApp.App_ID;
            ReewedLicenseInfo.Driver_ID = LocalLicense.Driver_ID;
            ReewedLicenseInfo.LicenseClass_ID = LocalLicense.LicenseClass_ID;
            ReewedLicenseInfo.ExpirationDate = Convert.ToDateTime(lbl_ExpirationDate.Text);
            ReewedLicenseInfo.Notes = (lbl_Notes.Text == "-") ?"":lbl_Notes.Text;
            ReewedLicenseInfo.PaidFee = LocalLicense.LicenseClass_Info.ClassFee;
            ReewedLicenseInfo.IsActive = true;
            ReewedLicenseInfo.IssueReason = (byte)clsLicenses.enIssueReason.Renew;
            ReewedLicenseInfo.CreatedByUser_ID = clsGlobal.CurrentUser.UserID;

            if (!ReewedLicenseInfo.Save())
            {
                MessageBox.Show("Save Is Not Successfully RenewedLicense", "Renew License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show($"License Renewed Successfully \n New License ID = {ReewedLicenseInfo.License_ID}", "Renew License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (!LocalLicense.Deactive())
            {
                MessageBox.Show("Deactivation Not Successeded RenewedLicense", "Renew License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                
            }
            renewedLicense_ID = ReewedLicenseInfo.License_ID;
            lbl_R_L_AppID.Text = ReewedLicenseInfo.Application_ID.ToString();
            lbl_Renewed_LicenseID.Text = renewedLicense_ID.ToString();
            ctrl_LicenseCard_WithFilter1.UpdateLabelValue(ctrl_LicenseInfoCard.enLabelsName.lbl_IsActive,"No");
            btn_ShowInfo.Enabled = true;
            btn_Renew.Enabled = false;
        }

        private void btn_ShowInfo_Click_1(object sender, EventArgs e)
        {
            Frm_ShowLicenseInfo frm = new Frm_ShowLicenseInfo(renewedLicense_ID);
            frm.ShowDialog();
        }
        private void btn_ShowHistory_Click_1(object sender, EventArgs e)
        {
            Frm_LicenseHistory frm = new Frm_LicenseHistory(AppInfo.PersonInfo.PersonId);
            frm.ShowDialog();
        }

        private void Frm_RenewLicense_Load(object sender, EventArgs e)
        {

        }
    }
}

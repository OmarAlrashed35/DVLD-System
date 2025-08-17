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
    public partial class Frm_Replacement : Form
    {
        private enum _enReplaceMode {ForDamage=1,ForLost=2 }
        private _enReplaceMode _Mode = _enReplaceMode.ForDamage;
        private clsLicenses LicenseInfo { get; set; } = null;
        private clsApplications AppInfo { get; set; } = null;
        private int ReplacesLicense_ID { get; set; } = -1;
        private void _LoadChanges()
        {
            if (_Mode == _enReplaceMode.ForDamage)
            {
                lbl_Title.Text = "Replacement For Damaged License";
                lbl_ApplicationFess.Text = clsServises.Find(4).ServisFee.ToString();
            }
            else
            {
                lbl_Title.Text = "Replacement For Lost License";
                lbl_ApplicationFess.Text = clsServises.Find(3).ServisFee.ToString();
            }
        }
        private void _FillData()
        {
            _LoadChanges();
            lbl_AppDate.Text = DateTime.Now.ToString();
            lbl_CreatedBy.Text = clsGlobal.CurrentUser.UserName;
        }
        //-------------------  Publices ----------------------
        public Frm_Replacement()
        {
            InitializeComponent();
        }
        //-------------------- Events ------------------------
        private void ctrl_LicenseCard_WithFilter1_OnLicenseFound(int obj)
        {
            if(obj > 0)
            {
                LicenseInfo = ctrl_LicenseCard_WithFilter1.LicenseInfo;
                if(!LicenseInfo.IsActive)
                    MessageBox.Show("This License Is Not Active \n You Can't Replace A License", "Replace License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AppInfo = clsApplications.Find(LicenseInfo.Application_ID);
                lbl_OldLicenseID.Text = LicenseInfo.License_ID.ToString();
                btn_IssueReplacement.Enabled = true;
                btn_ShowHistory.Enabled = true;
            }
            else
            {
                lbl_OldLicenseID.Text = "-";
                btn_IssueReplacement.Enabled = false;
                btn_ShowHistory.Enabled = false;
                btn_ShowInfo.Enabled = false;
            }
            
        }
        private void Frm_Replacement_Load(object sender, EventArgs e)
        {
            _FillData();
        }

        private void rb_DamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
            if(rb_DamagedLicense.Checked)
                _Mode = _enReplaceMode.ForDamage;
            else
                _Mode = _enReplaceMode.ForLost;
            _LoadChanges();
        }

        private void btn_IssueReplacement_Click(object sender, EventArgs e)
        {
            clsLicenses ReplacedLicenseInfo = new clsLicenses();
            clsApplications ReplacementLicenseApp;
            if (_Mode == _enReplaceMode.ForDamage)
            {
                ReplacementLicenseApp = new clsApplications(4);
                ReplacedLicenseInfo.IssueReason = (byte)clsLicenses.enIssueReason.ReplacementForDamaged;
            }
            else
            {
                ReplacementLicenseApp = new clsApplications(3);
                ReplacedLicenseInfo.IssueReason = (byte)clsLicenses.enIssueReason.ReplacementForLost;
            }
            ReplacementLicenseApp.PersonInfo = AppInfo.PersonInfo;
            ReplacementLicenseApp.Status = "completed";
            ReplacementLicenseApp.PaidFees = Convert.ToDecimal(lbl_ApplicationFess.Text);
            ReplacementLicenseApp.CreatedByUser_ID = clsGlobal.CurrentUser.UserID;
            if (!ReplacementLicenseApp.Save())
            {
                MessageBox.Show("Save Is Not Successfully ReplaceApp", "Replace License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ReplacedLicenseInfo.Application_ID = ReplacementLicenseApp.App_ID;
            ReplacedLicenseInfo.Driver_ID = LicenseInfo.Driver_ID;
            ReplacedLicenseInfo.LicenseClass_ID = LicenseInfo.LicenseClass_ID;
            ReplacedLicenseInfo.ExpirationDate = LicenseInfo.ExpirationDate;
            ReplacedLicenseInfo.Notes = LicenseInfo.Notes;
            ReplacedLicenseInfo.PaidFee = LicenseInfo.LicenseClass_Info.ClassFee;
            ReplacedLicenseInfo.IsActive = true;
            ReplacedLicenseInfo.CreatedByUser_ID = clsGlobal.CurrentUser.UserID;

            if (!ReplacedLicenseInfo.Save())
            {
                MessageBox.Show("Save Is Not Successfully ReplacedLicense", "Replace License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show($"License Replaced Successfully \n New License ID = {ReplacedLicenseInfo.License_ID}", "Replace License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (!LicenseInfo.Deactive())
            {
                MessageBox.Show("Deactivation Not Successeded ReplacedLicense", "Replace License", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            ReplacesLicense_ID = ReplacedLicenseInfo.License_ID;
            lbl_R_AppID.Text = ReplacedLicenseInfo.Application_ID.ToString();
            lbl_ٌReplaced_LicenseID.Text = ReplacesLicense_ID.ToString();
            ctrl_LicenseCard_WithFilter1.UpdateLabelValue(ctrl_LicenseInfoCard.enLabelsName.lbl_IsActive, "No");
            btn_ShowInfo.Enabled = true;
            btn_IssueReplacement.Enabled = false;
        }

        private void btn_ShowHistory_Click(object sender, EventArgs e)
        {
            Frm_LicenseHistory frm = new Frm_LicenseHistory(AppInfo.PersonInfo.PersonId);
            frm.ShowDialog();
        }

        private void btn_ShowInfo_Click(object sender, EventArgs e)
        {
            Frm_ShowLicenseInfo frm = new Frm_ShowLicenseInfo(ReplacesLicense_ID);
            frm.ShowDialog();
        }
    }
}

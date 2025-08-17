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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DVLD_MyProject
{
    public partial class Frm_Detain_Release : Form
    {
        public enum _enMode { Detain = 1, Release = 2 }
        private _enMode _Mode = _enMode.Detain;
        private clsLicenses LicenseInfo { get; set; } = null;
        private clsApplications AppInfo { get; set; } = null;
        private ClsDetainedLicenses DetainedLicenseInfo { get; set; } = null;
        private bool Detain_Release_IsDone { get; set; } = false;
        private int LicenseID_ToRelease { get; set; }
        private void _FillData()
        {
            if (_Mode == _enMode.Detain)
            {
                lbl_Title.Text = "Detain License";
                //gb Release desable
                gb_Detain.Visible = true;
                btn_Detain.Text = "Detain";
                btn_Detain.Image = Image.FromFile("C:\\Users\\FALCON\\Desktop\\windows Forms Projects C#\\Bank_Project\\DVLD_Icons\\Detain 32.png");
                gb_Release.Visible = false;
                gb_Detain.Visible = true;
                lbl_DetainDate.Text = DateTime.Now.ToString();
                lbl_CreatedBy.Text = clsGlobal.CurrentUser.UserName;
                btn_ShowInfo.Enabled = false;
            }
            else
            {
                lbl_Title.Text = "Release License";
                gb_Detain.Visible = false;
                //gb Release Enable
                btn_Detain.Text = "Release";
                btn_Detain.Image = Image.FromFile("C:\\Users\\FALCON\\Desktop\\windows Forms Projects C#\\Bank_Project\\DVLD_Icons\\Release Detained License 32.png");
                gb_Detain.Visible = false;
                gb_Release.Visible = true;
            }
        }
        //-------------------  Publices ----------------------
        public delegate void RefrashAfterDone();
        public event RefrashAfterDone RefrashData;
        public Frm_Detain_Release(_enMode mode,int LicenseIDToRelease = -1)
        {
            InitializeComponent();
            _Mode = mode;
            LicenseID_ToRelease = LicenseIDToRelease;
        }
        //-------------------- Events ------------------------
        private void ctrl_LicenseCard_WithFilter1_OnLicenseFound(int obj)
        {
            if (obj > 0)
            {
                LicenseInfo = ctrl_LicenseCard_WithFilter1.LicenseInfo;
                if(_Mode == _enMode.Detain)
                {
                    if (ClsDetainedLicenses.IsDetained(obj))
                    {
                        MessageBox.Show("This License Is Allready Detained \n You Can't Detain A License", "Detain License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (!LicenseInfo.IsActive)
                    {
                        MessageBox.Show("This License Is Not Active \n You Can't Detain A License", "Detain License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    tb_FineFees.Enabled = true;
                    tb_FineFees.Focus();
                    AppInfo = clsApplications.Find(LicenseInfo.Application_ID);
                    lbl_LicenseID.Text = LicenseInfo.License_ID.ToString();
                }
                else
                {
                    if (!ClsDetainedLicenses.IsDetained(obj))
                    {
                        MessageBox.Show("This License Is Not Detained \n You Can't Release A License", "Detain License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    AppInfo = clsApplications.Find(LicenseInfo.Application_ID);
                    DetainedLicenseInfo = ClsDetainedLicenses.Find_ByLicenseID(obj);
                    lbl_DetainID_R_Info.Text = DetainedLicenseInfo.DetainID.ToString();
                    lbl_DetainDate_R_Info.Text = DetainedLicenseInfo.DetainDate.ToString();
                    lbl_ApplicationFees.Text = clsServises.Find(5).ServisFee.ToString();
                    lbl_LicenseID_R_Info.Text = DetainedLicenseInfo.LicenseID.ToString();
                    lbl_FineFees_Release.Text = DetainedLicenseInfo.FineFees.ToString();
                    lbl_TotalFess.Text = (Convert.ToDecimal(lbl_ApplicationFees.Text) + Convert.ToDecimal(lbl_FineFees_Release.Text)).ToString();
                    lbl_CreatedByID_R_Info.Text = clsGlobal.CurrentUser.UserName;
                    btn_ShowInfo.Enabled = true;

                }
                
                btn_Detain.Enabled = true;
                btn_ShowHistory.Enabled = true;
            }
            else
            {
                lbl_LicenseID.Text = "-";
                btn_Detain.Enabled = false;
                btn_ShowHistory.Enabled = false;
                btn_ShowInfo.Enabled = false;
                tb_FineFees.Enabled = false;
            }
        }

        private void Frm_Detain_Release_Load(object sender, EventArgs e)
        {
            if(LicenseID_ToRelease > 0)
                ctrl_LicenseCard_WithFilter1.ShowLicenseInfo_ByLicenseID(LicenseID_ToRelease);
            _FillData();
        }

        private void btn_ShowHistory_Click(object sender, EventArgs e)
        {
            Frm_LicenseHistory frm = new Frm_LicenseHistory(AppInfo.PersonInfo.PersonId);
            frm.ShowDialog();
        }

        private void btn_ShowInfo_Click(object sender, EventArgs e)
        {
            Frm_ShowLicenseInfo frm = new Frm_ShowLicenseInfo(LicenseInfo.License_ID);
            frm.ShowDialog();
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
            if (Detain_Release_IsDone)
                RefrashData?.Invoke();
        }

        private void btn_Detain_Click(object sender, EventArgs e)
        {
            if (_Mode == _enMode.Detain)
            {
                if (clsGlobal._IsEmptyOrWhiteSpace(tb_FineFees.Text) || Convert.ToInt32(tb_FineFees.Text) <= 0)
                {
                    MessageBox.Show("Enter A Correct Data to Fine ( Greater than zero )", "Error Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (MessageBox.Show($"Are You sure To Detain License With ID = {LicenseInfo.License_ID}", "Save Data", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    ClsDetainedLicenses DetainLicenseInfo = new ClsDetainedLicenses();
                    DetainLicenseInfo.LicenseID = LicenseInfo.License_ID;
                    DetainLicenseInfo.DetainDate = DateTime.Now;
                    DetainLicenseInfo.FineFees = Convert.ToDecimal(tb_FineFees.Text);
                    DetainLicenseInfo.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                    if (DetainLicenseInfo.Save())
                    {
                        MessageBox.Show("License Detained Seccessfully", "Save Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        lbl_Detain_ID.Text = DetainLicenseInfo.DetainID.ToString();
                        btn_Detain.Enabled = false;
                        btn_ShowInfo.Enabled = true;
                        if (!LicenseInfo.Deactive())
                            MessageBox.Show("\" Wrong \" License Is Not Deactivated", "Save Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        ctrl_LicenseCard_WithFilter1.UpdateLabelValue(ctrl_LicenseInfoCard.enLabelsName.lbl_IsActive, "No");
                        ctrl_LicenseCard_WithFilter1.UpdateLabelValue(ctrl_LicenseInfoCard.enLabelsName.lbl_IsDetained, "Yes");
                        tb_FineFees.Enabled = false;
                        Detain_Release_IsDone = true;
                    }
                    else
                    {
                        MessageBox.Show("\" Wrong \" License Not Detained", "Save Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                if (MessageBox.Show($"Are You sure To Release a License With ID = {LicenseInfo.License_ID}", "Save Data", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    clsApplications releaseApp = new clsApplications(5);
                    releaseApp.PersonInfo = AppInfo.PersonInfo;
                    releaseApp.Status = "completed";
                    releaseApp.CreatedByUser_ID = clsGlobal.CurrentUser.UserID;
                    if (!releaseApp.Save())
                    {
                        MessageBox.Show("\" Wrong \" Release Application Not Saved", "Save Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    DetainedLicenseInfo.IsReleased = true;
                    DetainedLicenseInfo.ReleaseDate = DateTime.Now;
                    DetainedLicenseInfo.ReleasedByUserID = clsGlobal.CurrentUser.UserID;
                    DetainedLicenseInfo.ReleaseApplicationID = releaseApp.App_ID;
                    if(!DetainedLicenseInfo.Release())
                    {
                        MessageBox.Show("\" Wrong \" License Not Released", "Save Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (!LicenseInfo.Activate())
                    {
                        MessageBox.Show("\" Wrong \" License Not Activated", "Save Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    MessageBox.Show("License Released Seccessfully", "Save Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lbl_ReleaseApp_ID.Text = releaseApp.App_ID.ToString();
                    btn_Detain.Enabled = false;
                    ctrl_LicenseCard_WithFilter1.UpdateLabelValue(ctrl_LicenseInfoCard.enLabelsName.lbl_IsDetained,"No");
                    ctrl_LicenseCard_WithFilter1.UpdateLabelValue(ctrl_LicenseInfoCard.enLabelsName.lbl_IsActive,"Yes");
                    Detain_Release_IsDone = true;
                }
                        
            }
            
            
        }
        private void tb_FineFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !(e.KeyChar == (char)8);
            if (e.KeyChar == (char)13)
                btn_Detain_Click(null, null);
        }
    }
}

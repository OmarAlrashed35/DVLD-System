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

namespace DVLD_MyProject
{
    public partial class Frm_AddNewLocalApplication : Form
    {
        private enum enMode { AddNew = 1, Update = 2 }
        private enMode _Mode = enMode.Update;

        public bool IsSeved = false;
        clsLocalApplications LocalApplication = null;
        clsApplications NewApplication = null;
        public Frm_AddNewLocalApplication()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
            NewApplication = new clsApplications(1);
            LocalApplication =new clsLocalApplications();
        }
        public Frm_AddNewLocalApplication(int LocalID)
        {
            InitializeComponent();
            LocalApplication = clsLocalApplications.Find(LocalID);
            NewApplication = LocalApplication.ApplicationInfo;

        }
        //---------------------------------------------
        private void _AppPanelVisiblety(bool IsVisible)
        {
            pnl_ApplicationInfo.Visible = IsVisible;
            btn_Save.Visible = IsVisible;
            btn_Cancel.Visible = IsVisible;
            btn_Next.Visible = !IsVisible;
            btn_Back.Visible = IsVisible;
                
        }
        private void _LoadApplicationInfoData()
        {

            cb_LicenseClasses.DataSource = clsLicenseClasses.GetAll_LicenseClasses();
            cb_LicenseClasses.DisplayMember = "ClassName";
            cb_LicenseClasses.ValueMember = "LicenseClassID";
            if(_Mode == enMode.AddNew)
            {
                cb_LicenseClasses.SelectedIndex = 0;
                lbl_ApplicationDate.Text = DateTime.Now.Date.ToString();
            }else
            {
                cb_LicenseClasses.SelectedIndex = LocalApplication.LicenseClassesInfo.LicenseClassID-1;
                lbl_ApplicationDate.Text = NewApplication.Date.ToString();
                lbl_NewLDL_AppID.Text = LocalApplication.LocalApplicationID.ToString();
            }
            lbl_AppFee.Text = NewApplication.ServisType.ServisFee.ToString();
            lbl_CreatedByUser.Text = clsGlobal.CurrentUser.UserName;
            
        }
        private bool _IsReadyToSave(ref string ErrorMessage)
        {
            if (NewApplication == null)
            {
                ErrorMessage = "Check Application Data !";
                return false;
            }
            string result = clsLocalApplications.IsHaveSameApplication(ctrl_SearchPerson1.personInfo.NationalNo,cb_LicenseClasses.Text);
            if (result != "")
            {
                ErrorMessage = $"This Person Is Already Have A Same {result} Aplication ! \n Change License Class";
                return false;
            }

            return true;
        }
        //---------------------------------------------
        private void Frm_AddNewLocalApplication_Load(object sender, EventArgs e)
        {
            if(_Mode == enMode.AddNew)
            {
                lbl_FormTitle.Text = "New Local License Application";
                _LoadApplicationInfoData();
            }
            else
            {
                lbl_FormTitle.Text = "Update Local License Application";
                ctrl_SearchPerson1.UpdateMode(NewApplication.PersonInfo);
                _LoadApplicationInfoData();
            }
        }
        private void btn_Next_Click(object sender, EventArgs e)
        {
            if(ctrl_SearchPerson1.personInfo != null)
            {
                _AppPanelVisiblety(true);
                _LoadApplicationInfoData();
            }else
            {
                MessageBox.Show("You Need To Inter A Person Data","Data Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            
        }

        private void btn_Back_Click(object sender, EventArgs e)
        {
            _AppPanelVisiblety(false);
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btn_Save_Click(object sender, EventArgs e)
        {
            string ErrorMessage = "";
            if (_IsReadyToSave(ref ErrorMessage))
            {
                if (MessageBox.Show("Are You Sure to Wante Save This Application ?", "Save Data", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if(_Mode == enMode.AddNew)
                    {
                        NewApplication.PersonInfo = ctrl_SearchPerson1.personInfo;
                        NewApplication.Date = DateTime.Now.Date;
                        NewApplication.PaidFees = NewApplication.ServisType.ServisFee;
                    }
                    NewApplication.LastStatusDate = DateTime.Now.Date;
                    NewApplication.CreatedByUser_ID = clsGlobal.CurrentUser.UserID;

                    LocalApplication.LicenseClassesInfo = clsLicenseClasses.Find_ByID((int)cb_LicenseClasses.SelectedValue);
                    if (LocalApplication.LicenseClassesInfo == null)
                    {
                        return;
                    }
                    if(_Mode == enMode.AddNew)
                    {
                        if (!NewApplication.Save())
                            return;
                    }
                    LocalApplication.ApplicationInfo = NewApplication;
                    if (LocalApplication.Save())
                    {
                        if (_Mode == enMode.AddNew)
                        { 
                            lbl_NewLDL_AppID.Text = LocalApplication.LocalApplicationID.ToString();
                            MessageBox.Show("Data Saved Successfully", "Save Data", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        }
                        else
                            MessageBox.Show("Data Updated Successfully", "Update Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("LocalApplication Not Saved , Check A Data", "Save Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    IsSeved = true;

                }
            }
            else
                MessageBox.Show(ErrorMessage, "Save Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

    }
}

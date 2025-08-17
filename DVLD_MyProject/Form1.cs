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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_People F_People = new Frm_People();
            F_People.ShowDialog();
            
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_ManageUsers F_People = new Frm_ManageUsers();
            F_People.ShowDialog();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = null;
            this.Close();
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_ShowUserDetailes ShowCurrentUser = new Frm_ShowUserDetailes(clsGlobal.CurrentUser.UserID);
            ShowCurrentUser.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_ChengePassword CurrentUserChangePassword = new Frm_ChengePassword(clsGlobal.CurrentUser.UserID);
            CurrentUserChangePassword.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = null;
            this.Close();
            Application.Exit();
        }

        private void manageApplicationsTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_ManageApplicationTypes M_A_T = new Frm_ManageApplicationTypes();
            M_A_T.ShowDialog();
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_ManageTestTypes M_A_T = new Frm_ManageTestTypes();
            M_A_T.ShowDialog();
        }

        private void localLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_ManageLocalLicenseApplications frm = new Frm_ManageLocalLicenseApplications();
            frm.ShowDialog();
        }

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_AddNewLocalApplication frm = new Frm_AddNewLocalApplication();
            frm.ShowDialog();
        }

        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_Drivers frm = new Frm_Drivers();
            frm.ShowDialog();
        }

        private void internationalLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_Manage_InternationalLicense frm = new Frm_Manage_InternationalLicense();
            frm.ShowDialog();
        }

        private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_NewInternationalLicense_App frm = new Frm_NewInternationalLicense_App();
            frm.ShowDialog();
        }

        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_RenewLicense frm = new Frm_RenewLicense();
            frm.ShowDialog();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Frm_Replacement frm = new Frm_Replacement();
            frm.ShowDialog();
        }

        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_ManageLocalLicenseApplications frm = new Frm_ManageLocalLicenseApplications();
            frm.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_Detain_Release frm = new Frm_Detain_Release(Frm_Detain_Release._enMode.Detain);
            frm.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_Detain_Release frm = new Frm_Detain_Release(Frm_Detain_Release._enMode.Release);
            frm.ShowDialog();
        }

        private void releaseDetainedDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_Detain_Release frm = new Frm_Detain_Release(Frm_Detain_Release._enMode.Release);
            frm.ShowDialog();
        }

        private void manageDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_ManageDetainedLicenses frm = new Frm_ManageDetainedLicenses();
            frm.ShowDialog();
        }
    }
}

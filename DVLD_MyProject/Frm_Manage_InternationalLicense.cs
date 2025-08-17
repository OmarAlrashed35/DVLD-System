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
    public partial class Frm_Manage_InternationalLicense : Form
    {
        public Frm_Manage_InternationalLicense()
        {
            InitializeComponent();
        }
        //--------------------------------------------

        private DataTable All_InternationalLicenses = new DataTable();
        private void _DGV_Formating()
        {
            dgv_InternationalApplications.Columns[7].Visible = false;
            dgv_InternationalApplications.Columns[8].Visible = false;
            dgv_InternationalApplications.Columns[0].HeaderText = "Inter.License_ID";
            dgv_InternationalApplications.Columns[3].HeaderText = "L.License_ID";
        }
        private void _RefrashData()
        {
            All_InternationalLicenses = clsLicenses.GetAll_InternationalLicenses();
            dgv_InternationalApplications.DataSource = All_InternationalLicenses;
            _DGV_Formating();
            lbl_Recordes.Text = dgv_InternationalApplications.Rows.Count.ToString();
        }

        private void Frm_Manage_InternationalLicense_Load(object sender, EventArgs e)
        {
            _RefrashData();
        }

        private void btn_AddUser_Click(object sender, EventArgs e)
        {
            Frm_NewInternationalLicense_App frm = new Frm_NewInternationalLicense_App();
            frm.ShowDialog();
        }

        private void cmsi_showLicense_Click(object sender, EventArgs e)
        {
            Frm_InternationalLicenseCard frm = new Frm_InternationalLicenseCard((int)dgv_InternationalApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void cmsi_showPersonLicensesHistory_Click(object sender, EventArgs e)
        {
            Frm_LicenseHistory frm = new Frm_LicenseHistory((int)dgv_InternationalApplications.CurrentRow.Cells[8].Value);
            frm.ShowDialog();
        }

        private void cmsi_showApplication_Click(object sender, EventArgs e)
        {
            ShowPersonDetails frm = new ShowPersonDetails((int)dgv_InternationalApplications.CurrentRow.Cells[8].Value);
            frm.ShowDialog();
        }
    }
}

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
    public partial class Frm_ManageLocalLicenseApplications : Form
    {
        public Frm_ManageLocalLicenseApplications()
        {
            InitializeComponent();
        }

        private DataTable _All_LocalApplications = null;
        private void _DGV_SizeFormating()
        {
            dgv_LocalApplications.Columns[0].Width = 100;
            dgv_LocalApplications.Columns[1].Width = 246;
            dgv_LocalApplications.Columns[2].Width = 100;
            dgv_LocalApplications.Columns[3].Width = 246;
            dgv_LocalApplications.Columns[4].Width = 173;
            dgv_LocalApplications.Columns[5].Width = 100;
            dgv_LocalApplications.Columns[6].Width = 161;
            dgv_LocalApplications.Columns[7].Visible=false;
        }
        private void _Refresh_DGV_Data()
        {
            _All_LocalApplications = clsLocalApplications.GetAll_LocalApplications();
            dgv_LocalApplications.DataSource = _All_LocalApplications;
            dgv_LocalApplications.Sort(dgv_LocalApplications.Columns["ApplicationDate"], ListSortDirection.Descending);
            _DGV_SizeFormating();
            lbl_Recordes.Text = dgv_LocalApplications.Rows.Count.ToString();
            cb_FilterBy.SelectedIndex = 0;
        }
        private void _ContextMenuItemsEnableation()
        {

            bool result = dgv_LocalApplications.CurrentRow.Cells["Status"].Value.ToString() == "new";

            cmsi_Edite.Enabled = result && dgv_LocalApplications.CurrentRow.Cells["IsHasApointment"].Value == DBNull.Value;
            cmsi_Delete.Enabled = result;
            cmsi_Cancel.Enabled = result;
            cmsi_Tests.Enabled = result;
            cmsi_showLicense.Enabled = dgv_LocalApplications.CurrentRow.Cells["Status"].Value.ToString() == "completed";

            //----------------------------
            switch ((int)dgv_LocalApplications.CurrentRow.Cells["PassedTests"].Value)
            {
                case 0:
                    cmsi_VisionTest.Enabled = true;
                    cmsi_WrittenTest.Enabled = false;
                    cmsi_StreetTest.Enabled = false;
                    break;
                case 1:
                    cmsi_VisionTest.Enabled = false;
                    cmsi_WrittenTest.Enabled = true;
                    cmsi_StreetTest.Enabled = false;
                    break;
                case 2:
                    cmsi_VisionTest.Enabled = false;
                    cmsi_WrittenTest.Enabled = false;
                    cmsi_StreetTest.Enabled = true;
                    break;
                case 3:
                    cmsi_Tests.Enabled = false;
                    cmsi_issueLicenseFirstTime.Enabled = !(dgv_LocalApplications.CurrentRow.Cells["Status"].Value.ToString() == "completed");
                    break;
            }
        }
        //-------------------------------------------
        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Frm_ManageLocalLicenseApplications_Load(object sender, EventArgs e)
        {
            _Refresh_DGV_Data();
            
        }

        private void cb_FilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cb_FilterBy.SelectedIndex != 0)
            {
                if (cb_FilterBy.SelectedItem.ToString() == "Status")
                {
                    tb_FilterInput.Visible = false;
                    cb_Status.Visible = true;
                    cb_Status.SelectedIndex = 0;
                }else
                {
                    tb_FilterInput.Clear();
                    tb_FilterInput.Visible = true;
                    cb_Status.Visible = false;
                }

            }else
            {
                _Refresh_DGV_Data();
                tb_FilterInput.Visible = false;
                cb_Status.Visible = false;
            }
        }

        private void tb_FilterInput_TextChanged(object sender, EventArgs e)
        {
            DataView DV = _All_LocalApplications.DefaultView;
            if(tb_FilterInput.Text != "")
            {
                DV.RowFilter = $"CONVERT({cb_FilterBy.SelectedItem},'System.String') like '{tb_FilterInput.Text}%'";
                dgv_LocalApplications.DataSource = _All_LocalApplications;
            }else
            {
                DV.RowFilter = "";
                dgv_LocalApplications.DataSource = _All_LocalApplications;
            }
            
        }

        private void cb_Status_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataView DV = _All_LocalApplications.DefaultView;
            if(cb_Status.SelectedIndex != 0)
            {
                DV.RowFilter = $"Status = '{cb_Status.SelectedItem}'";
                dgv_LocalApplications.DataSource = _All_LocalApplications;
            }else
            {
                DV.RowFilter = "";
                dgv_LocalApplications.DataSource = _All_LocalApplications;
            }
            
        }

        private void tb_FilterInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(cb_FilterBy.SelectedItem.ToString() == "LDL_AppID")
            {
                e.Handled = !(char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar));
            }else
            {
                e.Handled = e.KeyChar == '[' || e.KeyChar == ']' || e.KeyChar == '%' || e.KeyChar == '*';
            }
        }

        private void btn_AddUser_Click(object sender, EventArgs e)
        {
            Frm_AddNewLocalApplication frm = new Frm_AddNewLocalApplication();
            frm.ShowDialog();
            if (frm.IsSeved)
                _Refresh_DGV_Data();
        }

        private void editApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_AddNewLocalApplication frm = new Frm_AddNewLocalApplication((int)dgv_LocalApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            if (frm.IsSeved)
                _Refresh_DGV_Data();
        }

        private void showApplicationDetilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_ShowLDL_Detilse frm = new Frm_ShowLDL_Detilse((int)dgv_LocalApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are You Sure To Cancel This Application ?","Cancel App",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (clsApplications.CancelApplication(clsLocalApplications.Find((int)dgv_LocalApplications.CurrentRow.Cells[0].Value).ApplicationInfo.App_ID,DateTime.Now,clsGlobal.CurrentUser.UserID))
                    _Refresh_DGV_Data();
                else
                    MessageBox.Show("App Cancelation Is Faild");
            }
        }

        private void cms_localApplications_Opening(object sender, CancelEventArgs e)
        {
            _ContextMenuItemsEnableation();
        }

        private void cmsi_VisionTest_Click(object sender, EventArgs e)
        {
            Frm_VisionTestAppointments frm = new Frm_VisionTestAppointments((int)dgv_LocalApplications.CurrentRow.Cells[0].Value,1);
            frm.RefrashDataAfterDone += _Refresh_DGV_Data;
            frm.ShowDialog();
        }

        private void cmsi_WrittenTest_Click(object sender, EventArgs e)
        {
            Frm_VisionTestAppointments frm = new Frm_VisionTestAppointments((int)dgv_LocalApplications.CurrentRow.Cells[0].Value, 2);
            frm.RefrashDataAfterDone += _Refresh_DGV_Data;
            frm.ShowDialog();
        }

        private void cmsi_StreetTest_Click(object sender, EventArgs e)
        {
            Frm_VisionTestAppointments frm = new Frm_VisionTestAppointments((int)dgv_LocalApplications.CurrentRow.Cells[0].Value, 3);
            frm.RefrashDataAfterDone += _Refresh_DGV_Data;
            frm.ShowDialog();
        }

        private void cmsi_issueLicenseFirstTime_Click(object sender, EventArgs e)
        {
            Frm_IssueLicense frm = new Frm_IssueLicense((int)dgv_LocalApplications.CurrentRow.Cells[0].Value);
            frm.RefrashData += _Refresh_DGV_Data;
            frm.ShowDialog();

        }

        private void cmsi_showLicense_Click(object sender, EventArgs e)
        {
            clsLocalApplications lAppInfo = clsLocalApplications.Find((int)dgv_LocalApplications.CurrentRow.Cells[0].Value);
            Frm_ShowLicenseInfo frm = new Frm_ShowLicenseInfo(clsLicenses.GetLicenseID_ByAppID(lAppInfo.ApplicationInfo.App_ID));
            frm.ShowDialog();
        }

        private void cmsi_showPersonLicensesHistory_Click(object sender, EventArgs e)
        {
            clsLocalApplications lAppInfo = clsLocalApplications.Find((int)dgv_LocalApplications.CurrentRow.Cells[0].Value);
            Frm_LicenseHistory frm = new Frm_LicenseHistory(lAppInfo.ApplicationInfo.PersonInfo.PersonId);
            frm.ShowDialog();
        }
    }
}

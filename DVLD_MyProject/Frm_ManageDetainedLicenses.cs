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
    public partial class Frm_ManageDetainedLicenses : Form
    {
        public Frm_ManageDetainedLicenses()
        {
            InitializeComponent();
        }
        private DataView DV_License;
        private void _DGV_Formating()
        {
            dgv_DetainedLicenses.Columns[9].Visible = false;
            dgv_DetainedLicenses.Columns[0].Width = 83;
            dgv_DetainedLicenses.Columns[1].Width = 83;
            dgv_DetainedLicenses.Columns[2].Width = 175;
            dgv_DetainedLicenses.Columns[3].Width = 100;
            dgv_DetainedLicenses.Columns[4].Width = 114;
            dgv_DetainedLicenses.Columns[5].Width = 175;
            dgv_DetainedLicenses.Columns[6].Width = 83;
            dgv_DetainedLicenses.Columns[7].Width = 350;
            dgv_DetainedLicenses.Columns[8].Width = 83;
        }
        private void _DGV_RefrashData()
        {
            DV_License = ClsDetainedLicenses.GetAllLicenses().DefaultView;
            dgv_DetainedLicenses.DataSource = DV_License;
            _DGV_Formating();
            lbl_Recordes.Text = DV_License.Count.ToString();
        }
        //----------------------------------------
        private void Frm_ManageDetainedLicenses_Load(object sender, EventArgs e)
        {
            _DGV_RefrashData();
            cb_Filter.SelectedIndex = 0;
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pb_Detain_Click(object sender, EventArgs e)
        {
            Frm_Detain_Release frm = new Frm_Detain_Release(Frm_Detain_Release._enMode.Detain);
            frm.RefrashData += _DGV_RefrashData;
            frm.ShowDialog();
        }
        private void pb_Release_Click(object sender, EventArgs e)
        {
            Frm_Detain_Release frm = new Frm_Detain_Release(Frm_Detain_Release._enMode.Release);
            frm.RefrashData += _DGV_RefrashData;
            frm.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_Detain_Release frm = new Frm_Detain_Release(Frm_Detain_Release._enMode.Release, (int)dgv_DetainedLicenses.CurrentRow.Cells[1].Value);
            frm.RefrashData += _DGV_RefrashData;
            frm.ShowDialog();
        }

        private void cmsi_showPersonLicensesHistory_Click(object sender, EventArgs e)
        {
            Frm_LicenseHistory frm = new Frm_LicenseHistory((int)dgv_DetainedLicenses.CurrentRow.Cells[9].Value);
            frm.ShowDialog();
        }

        private void cmsi_showLicense_Click(object sender, EventArgs e)
        {
            Frm_ShowLicenseInfo frm = new Frm_ShowLicenseInfo((int)dgv_DetainedLicenses.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
        }

        private void cmsi_showApplication_Click(object sender, EventArgs e)
        {
            ShowPersonDetails frm = new ShowPersonDetails((int)dgv_DetainedLicenses.CurrentRow.Cells[9].Value);
            frm.ShowDialog();
        }

        private void cms_DetainedLicenses_Opening(object sender, CancelEventArgs e)
        {
            if ((bool)dgv_DetainedLicenses.CurrentRow.Cells[3].Value)
                cms_Item_Release.Enabled = false;
            else
                cms_Item_Release.Enabled = true;
        }

        private void cb_Filter_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch(cb_Filter.SelectedItem.ToString())
            {
                case "None":
                    DV_License.RowFilter = "";
                    dgv_DetainedLicenses.DataSource = DV_License;
                    tb_Search.Visible = false;
                    cb_ReleaseStatus.Visible = false;
                    tb_Search.Clear();
                    break;
                case "Is Released":
                    tb_Search.Visible = false;
                    cb_ReleaseStatus.Visible = true;
                    cb_ReleaseStatus.SelectedIndex = 0;
                    break;
                default:
                    DV_License.RowFilter = "";
                    dgv_DetainedLicenses.DataSource = DV_License;
                    tb_Search.Visible = true;
                    cb_ReleaseStatus.Visible = false;
                    tb_Search.Clear() ;
                    break;
            }
        }

        private void tb_Search_TextChanged(object sender, EventArgs e)
        {
            switch (cb_Filter.SelectedItem.ToString())
            {
                case "Detain ID":
                    DV_License.RowFilter = $"CONVERT(DetainID,'System.String') Like '{tb_Search.Text}%'";
                    dgv_DetainedLicenses.DataSource = DV_License;
                    break;
                case "National No":
                    DV_License.RowFilter = $"NationalNo Like '{tb_Search.Text}%'";
                    dgv_DetainedLicenses.DataSource = DV_License;
                    break;
                case "Full Name":
                    DV_License.RowFilter = $"FullName Like '{tb_Search.Text}%'";
                    dgv_DetainedLicenses.DataSource = DV_License;
                    break;
            }
        }

        private void cb_ReleaseStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            DV_License.RowFilter = $"IsReleased = {cb_ReleaseStatus.SelectedIndex}";
            dgv_DetainedLicenses.DataSource= DV_License;
        }
    }
}

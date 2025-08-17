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
    public partial class Frm_LicenseHistory : Form
    {
        private int Person_ID { get; set; }
        public Frm_LicenseHistory(int PersonID)
        {
            InitializeComponent();
            this.Person_ID = PersonID;
        }
        private void _DGV_Formating()
        {
            dgv_LocalLicenses.Columns[0].Width = 75;
            dgv_LocalLicenses.Columns[1].Width = 75;
            dgv_LocalLicenses.Columns[2].Width = 300;
            dgv_LocalLicenses.Columns[3].Width = 200;
            dgv_LocalLicenses.Columns[4].Width = 200;
            dgv_LocalLicenses.Columns[5].Width = 50;
        }
        private void _RefrashLocalData()
        {
            ctrl_PersonCard1.FiilPersonDetails(Person_ID);
            dgv_LocalLicenses.DataSource = clsLicenses.GetAllLicenses(Person_ID);
            _DGV_Formating();
            lbl_Recordes.Text = dgv_LocalLicenses.Rows.Count.ToString();
        }
        private void Frm_LicenseHistory_Load(object sender, EventArgs e)
        {
            _RefrashLocalData();
        }
        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

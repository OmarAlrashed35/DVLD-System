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
    public partial class Frm_Drivers : Form
    {
        public Frm_Drivers()
        {
            InitializeComponent();
        }

        private void _DGV_Formating()
        {
            dgv_Drivers.Columns[0].Width = 100;
            dgv_Drivers.Columns[1].Width = 100;
            dgv_Drivers.Columns[2].Width = 100;
            dgv_Drivers.Columns[3].Width = 284;
            dgv_Drivers.Columns[4].Width = 192;
            dgv_Drivers.Columns[5].Width = 100;
        }
        private void _RefrashData()
        {
            dgv_Drivers.DataSource = clsDrivers.GetAllDrivers();
            _DGV_Formating();
            lbl_Recordes.Text = dgv_Drivers.Rows.Count.ToString();
        }
        private void Frm_Drivers_Load(object sender, EventArgs e)
        {
            _RefrashData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

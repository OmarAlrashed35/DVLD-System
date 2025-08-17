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
    public partial class Frm_ShowLicenseInfo : Form
    {
        private int License_ID { get; set; }
        public Frm_ShowLicenseInfo(int LicenseID)
        {
            InitializeComponent();
            License_ID = LicenseID;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Frm_ShowLicenseInfo_Load(object sender, EventArgs e)
        {
            ctrl_LicenseInfoCard1._FillData(License_ID);
        }
    }
}

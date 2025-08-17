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
    public partial class Frm_InternationalLicenseCard : Form
    {
        private int InterLicense_ID { get; set; }
        public Frm_InternationalLicenseCard(int InterLicenseID)
        {
            InitializeComponent();
            InterLicense_ID = InterLicenseID;
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Frm_InternationalLicenseCard_Load(object sender, EventArgs e)
        {
            if(InterLicense_ID <= 0)
            {
                MessageBox.Show("License Not Found !","Show Data",MessageBoxButtons.OK,MessageBoxIcon.Error);
                this.Close();
                return;
            }
            ctrl_InternationalLicenseInfo1.FillData(InterLicense_ID);
        }
    }
}

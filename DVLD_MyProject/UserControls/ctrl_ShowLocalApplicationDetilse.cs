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

namespace DVLD_MyProject.UserControls
{
    public partial class ctrl_ShowLocalApplicationDetilse : UserControl
    {
        public ctrl_ShowLocalApplicationDetilse()
        {
            InitializeComponent();
        }

        //------------------------------------

        public void FillData(int LocalApp_ID)
        {
            if (LocalApp_ID > 0) 
            {
                clsLocalApplications LDL_Info = clsLocalApplications.Find(LocalApp_ID);
                lbl_LDL_ID.Text = LDL_Info.LocalApplicationID.ToString();
                lbl_PassedTests.Text = LDL_Info.Get_PassedTests().ToString();
                lbl_LicenseClass.Text = LDL_Info.LicenseClassesInfo.ClassName;
                if(lbl_PassedTests.Text == "3")
                {
                    btn_ShowLicenseInfo.Enabled = true;
                }
            }
        }

        private void btn_ShowLicenseInfo_Click(object sender, EventArgs e)
        {
            // leater on
        }
    }
}

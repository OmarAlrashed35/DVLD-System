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
    public partial class Ctrl_LicenseCard_WithFilter : UserControl
    {
        private int License_Id { get; set; } = -1;
        public clsLicenses LicenseInfo
        {
            get
            {
                if(License_Id <= 0)
                    return null;
                return clsLicenses.Find(License_Id);
            }
        }

        public event Action<int> OnLicenseFound;
        protected virtual void LicenseFound(int LicenseID)
        {
            Action<int> handler = OnLicenseFound;
            if (handler != null)
                handler(LicenseID);

        }
        public Ctrl_LicenseCard_WithFilter()
        {
            InitializeComponent();
        }
        public void UpdateLabelValue(ctrl_LicenseInfoCard.enLabelsName LabelsName,string Value)
        {
            ctrl_LicenseInfoCard1.UpdateLabelValue(LabelsName, Value);
        }
        private void pb_Search_Click(object sender, EventArgs e)
        {
            int Lic_ID = int.Parse(tb_LicenseID_Input.Text);
            if (clsLicenses.IsExists(Lic_ID))
            {
                ctrl_LicenseInfoCard1._FillData(Lic_ID);
                License_Id = Lic_ID;
                LicenseFound(Lic_ID);
                //if(clsLicenses.Is_Active(Lic_ID))
                //{
                //    ctrl_LicenseInfoCard1._FillData(Lic_ID);
                //    LicenseFound(Lic_ID);
                //}else
                //{
                //    ctrl_LicenseInfoCard1._RemoveData();
                //    tb_LicenseID_Input.Clear();
                //    LicenseFound(-1);
                //    MessageBox.Show($"This License With ID '{Lic_ID}' Is ( Not Active )", "Find Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //}

            }
            else
            {
                ctrl_LicenseInfoCard1._RemoveData();
                tb_LicenseID_Input.Clear();
                gb_Filter.Enabled = true;
                LicenseFound(-1);
                MessageBox.Show($"License Is Not Found With ID \'{Lic_ID}\'", "Find Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void ShowLicenseInfo_ByLicenseID(int LicenseID)
        {
            tb_LicenseID_Input.Text = LicenseID.ToString();
            gb_Filter.Enabled = false;
            pb_Search_Click(null,null);
        }
        private void tb_LicenseID_Input_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar)) && !(e.KeyChar == (char)8))
            {
                e.Handled = true;
            }
            if (e.KeyChar == (char)13)
                pb_Search_Click(null,null) ;
        }
    }
}

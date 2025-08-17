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
    public partial class ctrl_ShowApplicationDetilse : UserControl
    {
        private int PersonID { get; set; } = 0;
        public ctrl_ShowApplicationDetilse()
        {
            InitializeComponent();
        }


        public void FillData(int LocalApp_ID)
        {
            clsLocalApplications LApp_Info = clsLocalApplications.Find(LocalApp_ID);
            lbl_ID.Text = LApp_Info.ApplicationInfo.App_ID.ToString();
            lbl_Status.Text = LApp_Info.ApplicationInfo.Status;
            lbl_Fees.Text = LApp_Info.ApplicationInfo.ServisType.ServisFee.ToString();
            lbl_Type.Text = LApp_Info.ApplicationInfo.ServisType.ServisTitle;
            lbl_Applicant.Text = LApp_Info.ApplicationInfo.PersonInfo.FullName;
            lbl_Data.Text = LApp_Info.ApplicationInfo.Date.ToString();
            lbl_StatusDate.Text = LApp_Info.ApplicationInfo.LastStatusDate.ToString();
            lbl_CreatedBy.Text = LApp_Info.ApplicationInfo.CreatedByUser_ID.ToString();
            PersonID = LApp_Info.ApplicationInfo.PersonInfo.PersonId;
        }

        private void btn_ViewPersonInfo_Click(object sender, EventArgs e)
        {
            if (PersonID != 0)
            {
                ShowPersonDetails personCard = new ShowPersonDetails(PersonID);
                personCard.ShowDialog();
            }
            else
                MessageBox.Show("No Value");
        }
    }
}

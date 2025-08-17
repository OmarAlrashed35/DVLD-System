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
    public partial class ctrl_SearchPerson : UserControl
    {
        public ctrl_SearchPerson()
        {
            InitializeComponent();
        }

        public clsPeople personInfo = null;
        private void ctrl_SearchPerson_Load(object sender, EventArgs e)
        {
            cb_FilterBy.SelectedIndex = 0;
        }
        public void UpdateMode(clsPeople PersonInfo)
        {
            personInfo = PersonInfo;
            if (personInfo != null)
            {
                tb_SearchInput.Text = personInfo.NationalNo.ToString();
                pnl_Filter.Enabled = false;
                ctrl_PersonCard.FiilPersonDetails(personInfo);
            }
        }
        private void btn_Search_Click(object sender, EventArgs e)
        {
            if(cb_FilterBy.SelectedIndex == 1)
            {
                ctrl_PersonCard.FiilPersonDetails(personInfo = clsPeople.Find(Convert.ToInt32(tb_SearchInput.Text)));
            }
            else
            {
                ctrl_PersonCard.FiilPersonDetails(personInfo = clsPeople.Find(tb_SearchInput.Text));
            }
        }

        private void btn_AddNewPerson_Click(object sender, EventArgs e)
        {
            frm_AddPerson AddPerson = new frm_AddPerson(-1);
            AddPerson.ShowDialog();
            if(AddPerson.isSaved)
            {
                personInfo = AddPerson.PeopleInfo;
                ctrl_PersonCard.FiilPersonDetails(personInfo);
                tb_SearchInput.Text = personInfo.NationalNo.ToString();
            }
        }
    }
}

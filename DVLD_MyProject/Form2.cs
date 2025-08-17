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
using clsBusiness;

namespace DVLD_MyProject
{
    public partial class Frm_People : Form
    {
        private DataTable dtPeopleInfo = new DataTable();
        public Frm_People()
        {
            InitializeComponent();
        }
        private void _RefreshPeopleData()
        {
            dtPeopleInfo = clsPeople.GetAllPeople();
            DataView dvPeopleInfo = dtPeopleInfo.DefaultView;
            dgv_People.DataSource = dvPeopleInfo;
            lbl_Recordes.Text = dvPeopleInfo.Count.ToString();
        }
        private void Frm_People_Load(object sender, EventArgs e)
        {
            _RefreshPeopleData();
            for (int i =0;i < dtPeopleInfo.Columns.Count;i++)
            {
                cb_FilterModes.Items.Add(dtPeopleInfo.Columns[i].ColumnName);
            }
        }

        private void cb_FilterModes_SelectedIndexChanged(object sender, EventArgs e)
        {
            tb_FilterInput.Visible = true;
            btn_Clear.Visible = true;
        }

        private void tb_FilterInput_TextChanged(object sender, EventArgs e)
        {
            DataView dvPeopleInfo = dtPeopleInfo.DefaultView;
            dvPeopleInfo.RowFilter = $"CONVERT({cb_FilterModes.SelectedItem},'System.String') Like '{tb_FilterInput.Text}%'";
            dgv_People.DataSource = dvPeopleInfo;
        }
        private void btn_Clear_Click(object sender, EventArgs e)
        {
            tb_FilterInput.Text = string.Empty;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_AddPerson_Click(object sender, EventArgs e)
        {
            frm_AddPerson f_AddPerson = new frm_AddPerson(-1);

            f_AddPerson.ShowDialog();
            if (f_AddPerson.isSaved)
            {
                _RefreshPeopleData();
            };
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_AddPerson f_AddPerson = new frm_AddPerson((int)dgv_People.CurrentRow.Cells[0].Value);

            f_AddPerson.ShowDialog();
            if (f_AddPerson.isSaved)
            {
                _RefreshPeopleData();
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are Uou Sure To Delete This Person ? ","Delete Message",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if(clsPeople.Delete((int)dgv_People.CurrentRow.Cells[0].Value))
                {
                    _RefreshPeopleData();
                }
                
            }
        }

        private void showInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowPersonDetails PersonInfo = new ShowPersonDetails((int)dgv_People.CurrentRow.Cells[0].Value);

            PersonInfo.ShowDialog();
            if (PersonInfo.PersonIsUpdated)
                _RefreshPeopleData();
        }
    }
}

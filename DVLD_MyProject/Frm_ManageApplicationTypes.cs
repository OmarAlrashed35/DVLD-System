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
    public partial class Frm_ManageApplicationTypes : Form
    {
        public Frm_ManageApplicationTypes()
        {
            InitializeComponent();
        }

        private void _RefreshData()
        {
            dgv_ManageApplicationTypes.DataSource = clsManageApplicationTypes.GetAllServises();
            lbl_Recordes.Text = dgv_ManageApplicationTypes.RowCount.ToString();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Frm_ManageApplicationTypes_Load(object sender, EventArgs e)
        {
            _RefreshData();
        }

        private void editeApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            panel1.Visible = true;
            lbl_ID.Text = dgv_ManageApplicationTypes.CurrentRow.Cells[0].Value.ToString();
            tb_newTitle.Text = dgv_ManageApplicationTypes.CurrentRow.Cells[1].Value.ToString();
            tb_newFee.Text = Convert.ToDecimal(dgv_ManageApplicationTypes.CurrentRow.Cells[2].Value).ToString("0");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            panel1.Visible=false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if((tb_newTitle.Text != "" && tb_newFee.Text != ""))
            {
                if (MessageBox.Show("Are You Sure To Update ?", "Save Data", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (clsManageApplicationTypes.Update(int.Parse(lbl_ID.Text), tb_newTitle.Text, Convert.ToDecimal(tb_newFee.Text)))
                    {
                        _RefreshData();
                        panel1.Visible = false;
                    }
                    else
                        MessageBox.Show("Is Not Updated");
                }
                
            }
            else
            {
                MessageBox.Show("uncomplate Data","value error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }
    }
}

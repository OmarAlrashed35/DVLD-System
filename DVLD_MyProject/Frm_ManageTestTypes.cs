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
    public partial class Frm_ManageTestTypes : Form
    {
        public Frm_ManageTestTypes()
        {
            InitializeComponent();
        }
        private void _DGV_SizeFormating()
        {
            dgv_ManageTestTypes.Columns[0].Width = 70;
            dgv_ManageTestTypes.Columns[1].Width = 270;
            dgv_ManageTestTypes.Columns[2].Width = 240;
            dgv_ManageTestTypes.Columns[3].Width = 100;
        }
        private void _RefreshData()
        {
            dgv_ManageTestTypes.DataSource = clsManageTestTypes.GetAll_TestTypes();
            _DGV_SizeFormating();
            lbl_Recordes.Text = dgv_ManageTestTypes.RowCount.ToString();
        }
        private void _PanelVisibilty(bool isVisible)
        {
            pnl_Update.Visible = isVisible;
            btn_Save.Visible = isVisible;
            btn_Cancel.Visible = isVisible;
            if (isVisible)
                lbl_MainTitle.Text = "Edit Test Type Info";
            else
                lbl_MainTitle.Text = "Manage Test Types";
        }
        private bool _UpdateValueIsReadyToSave()
        {
            if (clsGlobal._IsEmptyOrWhiteSpace(tb_newTitle.Text)|| clsGlobal._IsEmptyOrWhiteSpace(tb_newFee.Text)||
                clsGlobal._IsEmptyOrWhiteSpace(tb_NewDesc.Text))
                return false;
            else
                return true;
        }
        //------------------------------------------------------
        private void Frm_ManageTestTypes_Load(object sender, EventArgs e)
        {
            _RefreshData();
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editeApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _PanelVisibilty(true);
            lbl_ID.Text = dgv_ManageTestTypes.CurrentRow.Cells[0].Value.ToString();
            tb_newTitle.Text = dgv_ManageTestTypes.CurrentRow.Cells[1].Value.ToString();
            tb_NewDesc.Text = dgv_ManageTestTypes.CurrentRow.Cells[2].Value.ToString();
            tb_newFee.Text = Convert.ToDecimal(dgv_ManageTestTypes.CurrentRow.Cells[3].Value).ToString("0");
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            _PanelVisibilty(false);
        }
        private void btn_Save_Click(object sender, EventArgs e)
        {
            if(_UpdateValueIsReadyToSave())
            {
                if (MessageBox.Show("Are You Sure To Update A Data ?", "Data Save", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if(clsManageTestTypes.Update(int.Parse(lbl_ID.Text),tb_newTitle.Text,tb_NewDesc.Text,Convert.ToDecimal(tb_newFee.Text)))
                    {
                        _RefreshData();
                        _PanelVisibilty(false);
                    }else
                        MessageBox.Show("Data Is Not Saved", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
            else
            {
                MessageBox.Show("Data Is Wrong, Check An Inputs", "Save Error",MessageBoxButtons.OK,MessageBoxIcon.Error) ;
            }
        }
    }
}

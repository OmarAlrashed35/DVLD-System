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
    public partial class Frm_ManageUsers : Form
    {
        DataTable UsersInfo = new DataTable();
        public Frm_ManageUsers()
        {
            InitializeComponent();
        }
        private void _RefreshUsersInfo()
        {
            UsersInfo = clsUser.GetAllUsers();
            dgv_Users.DataSource = UsersInfo;
            lbl_Recordes.Text = UsersInfo.Rows.Count.ToString();
        }
        private void Frm_ManageUsers_Load(object sender, EventArgs e)
        {
            _RefreshUsersInfo();
            cb_AccountStatusItams.SelectedIndex = 0;
            cb_FilterBy.SelectedIndex = 0;

        }

        private void cb_FilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cb_FilterBy.SelectedIndex != 0)
            {
                btn_FilterSearch.Visible = true;
                if(cb_FilterBy.SelectedIndex == 4)
                {
                    tb_FilterInput.Visible = false;
                    cb_AccountStatusItams.Visible = true;
                }
                else
                {
                    cb_AccountStatusItams.Visible = false;
                    tb_FilterInput.Visible = true;
                }
            }
            else
            {
                btn_FilterSearch.Visible = false;
                cb_AccountStatusItams.Visible = false;
                tb_FilterInput.Visible = false;
                _RefreshUsersInfo();
            }
        }

        private void btn_FilterSearch_Click(object sender, EventArgs e)
        {
            DataView DV_UsersInfo = UsersInfo.DefaultView;
            if (cb_FilterBy.SelectedIndex != 4)
            {
                if (tb_FilterInput.Text != string.Empty)
                {
                    DV_UsersInfo.RowFilter = $"{cb_FilterBy.SelectedItem} = '{tb_FilterInput.Text}'";
                    dgv_Users.DataSource = DV_UsersInfo;
                }else
                {
                    DV_UsersInfo.RowFilter = "";
                    dgv_Users.DataSource = DV_UsersInfo;
                }
                
            }else
            {
                if(cb_AccountStatusItams.SelectedIndex != 0)
                {
                    DV_UsersInfo.RowFilter = $"IsActive = '{Convert.ToBoolean(cb_AccountStatusItams.SelectedIndex-1)}'";
                    dgv_Users.DataSource = DV_UsersInfo;

                }
                else
                {
                    DV_UsersInfo.RowFilter = "";
                    dgv_Users.DataSource = DV_UsersInfo;
                }
            }
        }

        private void btn_AddUser_Click(object sender, EventArgs e)
        {
            Frm_AddNewUser newUser = new Frm_AddNewUser(-1);
            newUser.ShowDialog();
            if (newUser.IsSaved)
                _RefreshUsersInfo();
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_AddNewUser newUser = new Frm_AddNewUser((int)dgv_Users.CurrentRow.Cells[0].Value);
            newUser.ShowDialog();
            if (newUser.IsSaved)
                _RefreshUsersInfo();
        }

        private void showDetalsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_ShowUserDetailes newUser = new Frm_ShowUserDetailes((int)dgv_Users.CurrentRow.Cells[0].Value);
            newUser.ShowDialog();
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Is Not Ready Now");
        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Is Not Ready Now");
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_ChengePassword chengePassword = new Frm_ChengePassword((int)dgv_Users.CurrentRow.Cells[0].Value);
            chengePassword.ShowDialog();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Later On
        }
    }
}

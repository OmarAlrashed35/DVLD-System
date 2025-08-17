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
    public partial class Frm_ChengePassword : Form
    {
        private int UserID { get; }
        private clsUser UserInfo { get; set; }

        public Frm_ChengePassword(int userId)
        {
            InitializeComponent();
            UserID = userId;
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Frm_ChengePassword_Load(object sender, EventArgs e)
        {
            UserInfo = clsUser.Find_ByUserID(UserID);
            ctrl_UserCard1.Fill_DataInCard(UserInfo);
        }

        private void tb_Validating(object sender, CancelEventArgs e)
        {
            TextBox TB = (TextBox)sender;
            if (TB.Text != string.Empty)
            {
                errorProvider1.SetError(TB, "");
                switch (TB.Name)
                {
                    case "tb_CurrentPassword":
                        if (tb_CurrentPassword.Text != UserInfo.Password)
                        { 
                            errorProvider1.SetError(TB, "This Value Is Not A Current Password !");
                            TB.Tag = false;
                        }
                        else
                        {
                            errorProvider1.SetError(TB,"");
                            TB.Tag = true;
                        }
                        break;
                    case "tb_NewPassword":
                        if (tb_NewPassword.Text == tb_CurrentPassword.Text)
                        {
                            errorProvider1.SetError(TB, "This Value Is A Current Password , Enter Other One ");
                            TB.Tag = false;
                        }
                        else
                        {
                            if (tb_ConfirmPassword.Text != "" && tb_NewPassword.Text != tb_ConfirmPassword.Text)
                            {
                                errorProvider1.SetError(TB, "The New Password Is Not Confirm ");
                                TB.Tag = false;
                                break;
                            }
                            errorProvider1.SetError(TB, "");
                            TB.Tag = true;
                        }
                        break;
                    case "tb_ConfirmPassword":
                        if (tb_ConfirmPassword.Text != tb_NewPassword.Text)
                        {
                            errorProvider1.SetError(TB, "The New Password Is Not Confirm ");
                            TB.Tag = false;
                        }
                        else
                        {
                            errorProvider1.SetError(TB, "");
                            TB.Tag = true;
                        }
                        break;
                }
            }
            else
            {
                errorProvider1.SetError(TB,"No Value");
                TB.Tag = false;
            }
        }

        private bool IsReadyToSave()
        {
            if(tb_CurrentPassword.Text != string.Empty)
            {
                return ((bool)tb_CurrentPassword.Tag && (bool)tb_NewPassword.Tag && (bool)tb_ConfirmPassword.Tag);
            }
            return false;
        }
        private void btn_Save_Click(object sender, EventArgs e)
        {
            if(IsReadyToSave() && MessageBox.Show("Are Yue Sure To Update Password ?", "Data Save", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                UserInfo.Password = tb_ConfirmPassword.Text;
                if (UserInfo.Save())
                {
                    MessageBox.Show("Password Changed Successfully");
                    this.Close();
                }else
                    MessageBox.Show("Not Saved ", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else
                MessageBox.Show("Not Saved , Check A Data","Save Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
        }
    }
}

using clsBusiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_MyProject
{
    public partial class Frm_Login : Form
    {
        public Frm_Login()
        {
            InitializeComponent();
        }
        private void FillUserAccountData()
        {
            string[] UserAccData = File.ReadAllText("C:\\Users\\FALCON\\Desktop\\DVLD Project\\DVLD_UserLoginAccount.txt").Split(',');
            if (UserAccData[0] != string.Empty)
            {
                chb_RememberMe.Checked = true;
                tb_UserName.Text = UserAccData[0];
                tb_Password.Text = UserAccData[1];
            }
        }

        //--------------------------------------------

        private void Frm_Login_Load(object sender, EventArgs e)
        {
            FillUserAccountData();
        }
        private void btn_Ok_Click(object sender, EventArgs e)
        {
            if(clsGlobal._IsEmptyOrWhiteSpace(tb_UserName.Text) || clsGlobal._IsEmptyOrWhiteSpace(tb_Password.Text))
            {
                MessageBox.Show("Input Value Is Wrong ! ", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            clsUser UserInfo = clsUser.Find_ByUserName(tb_UserName.Text);
            if (UserInfo != null) 
            {
                if (!UserInfo.IsActive)
                {
                    MessageBox.Show("This User Acount IS Not Active , see A Mohammed Abu_Hadhoud", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (UserInfo.Password == tb_Password.Text)
                {
                    clsGlobal.CurrentUser = UserInfo;
                    if (chb_RememberMe.Checked)
                        File.WriteAllText("C:\\Users\\FALCON\\Desktop\\windows Forms Projects C#\\Bank_Project\\DVLD_UserLoginAccount.txt", $"{tb_UserName.Text},{tb_Password.Text}");
                    else
                        File.WriteAllText("C:\\Users\\FALCON\\Desktop\\windows Forms Projects C#\\Bank_Project\\DVLD_UserLoginAccount.txt", string.Empty);
                    this.Hide();
                    Form1 MainForm = new Form1();
                    MainForm.ShowDialog();
                    if(chb_RememberMe.Checked == false)
                    {
                        tb_UserName.Text = "";
                        tb_Password.Text = "";
                    }
                    this.Show();
                    return;
                }
            }
            MessageBox.Show("UserName / Password , Is Wrong","Login Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

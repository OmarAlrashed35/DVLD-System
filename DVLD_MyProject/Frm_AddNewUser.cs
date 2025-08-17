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
    public partial class Frm_AddNewUser : Form
    {
        public int UserID { get; }
        public Frm_AddNewUser(int UserId)
        {
            InitializeComponent();
            UserID = UserId;
        }

        private enum enMode{AddNew=1,Update=2};
        enMode _Mode = enMode.Update;

        private clsUser _UserInfo = null;
        private clsPeople _personInfo = null;
        private bool _isReadyToSave_NoValue = false;
        private bool _isReadyToSave_UserName = false;
        private bool _isReadyToSave_Password = false;
        public bool IsSaved = false;
        private void Frm_AddNewUser_Load(object sender, EventArgs e)
        {
            if (UserID > 0)
            {
                _UserInfo = clsUser.Find_ByUserID(UserID);
                _personInfo = clsPeople.Find(_UserInfo.UserPersonID.PersonId);
                lbl_Title.Text = "Update User";
                ctrl_SearchPerson.UpdateMode(_personInfo);
                lbl_NewUserID.Text = _UserInfo.UserID.ToString();
                tb_UserName.Text = _UserInfo.UserName.ToString();
                tb_Password1.Text = _UserInfo.Password.ToString();
                tb_Password2.Text = _UserInfo.Password.ToString();
                chb_IsActiveUser.Checked = _UserInfo.IsActive;
                _isReadyToSave_NoValue = true;
                _isReadyToSave_UserName = true;
                _isReadyToSave_Password = true;
            }
            else
            {
                _Mode = enMode.AddNew;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Next_Click(object sender, EventArgs e)
        {
            if(_Mode == enMode.AddNew)
            {
                if (ctrl_SearchPerson.personInfo != null)
                {
                    _personInfo = ctrl_SearchPerson.personInfo;
                    clsUser userInfo = clsUser.Find_ByPersonID(_personInfo.PersonId);
                    if (userInfo != null)
                        MessageBox.Show("This Person Is Already User In System !", "Wrong information", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    else
                        tc.SelectedTab = tp_UserInfo;
                }
                else
                {
                    MessageBox.Show("You Need Select A Person Before Next Step !", "Incomplete information", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }else
                tc.SelectedTab = tp_UserInfo;

        }

        private void tb_Validating(object sender, CancelEventArgs e)
        {
            TextBox TB = (TextBox)sender;
            if (TB.Text == string.Empty)
            {
                errorProvider1.SetError(TB,"No Value");
                _isReadyToSave_NoValue = false;
            }
            else if(TB.Name == tb_UserName.Name)
            {
                if (clsUser.IsExists(tb_UserName.Text)&&_Mode == enMode.AddNew)
                {
                    errorProvider1.SetError(TB, "This UserName Is Already Using In System , Enter Other One !");
                    _isReadyToSave_UserName = false;
                }
                else
                {
                    errorProvider1.SetError(TB, "");
                    _isReadyToSave_UserName = true;
                }

            }
            else if(TB.Name == tb_Password2.Name)
            {
                if(tb_Password1.Text != tb_Password2.Text)
                {
                    errorProvider1.SetError(TB, "Password Is Not Confirm");
                    _isReadyToSave_Password = false;
                }
                else
                {
                    errorProvider1.SetError(TB, "");
                    _isReadyToSave_Password = true;
                }
            }
            else
            {
                errorProvider1.SetError(TB, "");
                _isReadyToSave_NoValue = true;
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(tb_Password1.UseSystemPasswordChar == true)
            {
                tb_Password1.UseSystemPasswordChar = false;
                tb_Password2.UseSystemPasswordChar = false;
            }
            else
            {
                tb_Password1.UseSystemPasswordChar = true;
                tb_Password2.UseSystemPasswordChar = true;
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            if ((_isReadyToSave_NoValue) && (_isReadyToSave_Password) && (_isReadyToSave_UserName) && _personInfo != null)
            {
                if(_Mode == enMode.AddNew)
                {
                    clsUser NewUserInfo = new clsUser();
                    NewUserInfo.UserPersonID = _personInfo;
                    NewUserInfo.UserName = tb_UserName.Text;
                    NewUserInfo.Password = tb_Password2.Text;
                    NewUserInfo.IsActive = chb_IsActiveUser.Checked;
                    if (NewUserInfo.Save())
                    {
                        IsSaved = true;
                        lbl_NewUserID.Text = NewUserInfo.UserID.ToString();
                        MessageBox.Show("User Seved Seccessfully");
                    }
                    else
                    {
                        MessageBox.Show("New User Is Not Saved");
                    }
                }else
                {
                    _UserInfo.UserPersonID = _personInfo;
                    _UserInfo.UserName = tb_UserName.Text;
                    _UserInfo.Password = tb_Password2.Text;
                    _UserInfo.IsActive = chb_IsActiveUser.Checked;
                    if (_UserInfo.Save())
                    {
                        IsSaved = true;
                        MessageBox.Show("User Updated Seccessfully");
                    }
                    else
                    {
                        MessageBox.Show("New User Is Not Updated");
                    }
                }
            }
            else
            {
                MessageBox.Show("Data Is Incompleted , Check All information !", "Incomplete information", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

    }
}

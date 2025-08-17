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
    public partial class ctrl_UserCard : UserControl
    {
        public ctrl_UserCard()
        {
            InitializeComponent();
        }

        public void Fill_DataInCard(clsUser UserInfo)
        {
            if(UserInfo != null)
            {
                ctrl_PersonCard.FiilPersonDetails(UserInfo.UserPersonID);
                lbl_UserID.Text = UserInfo.UserID.ToString();
                lbl_UserName.Text = UserInfo.UserName.ToString();
                chb_IsActive.Checked = UserInfo.IsActive;
            }
        }
        public void Fill_DataInCard(int UserID)
        {
            clsUser UserInfo = clsUser.Find_ByUserID(UserID);
            if (UserInfo != null)
            {
                ctrl_PersonCard.FiilPersonDetails(UserInfo.UserPersonID);
                lbl_UserID.Text = UserInfo.UserID.ToString();
                lbl_UserName.Text = UserInfo.UserName.ToString();
                chb_IsActive.Checked = UserInfo.IsActive;
            }
        }

    }
}

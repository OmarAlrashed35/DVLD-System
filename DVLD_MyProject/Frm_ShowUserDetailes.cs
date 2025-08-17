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
    public partial class Frm_ShowUserDetailes : Form
    {
        private int UserID { get; }
        public Frm_ShowUserDetailes(int userId)
        {
            InitializeComponent();
            this.UserID = userId;
        }

        private void Frm_ShowUserDetailes_Load(object sender, EventArgs e)
        {
            ctrl_UserCard1.Fill_DataInCard(UserID);
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

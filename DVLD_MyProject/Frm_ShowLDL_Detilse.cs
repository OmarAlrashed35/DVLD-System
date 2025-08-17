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
    public partial class Frm_ShowLDL_Detilse : Form
    {
        private int LocalApp_ID { get; set; }
        public Frm_ShowLDL_Detilse(int LDL_ID)
        {
            InitializeComponent();
            LocalApp_ID = LDL_ID;
        }

        private void Frm_ShowLDL_Detilse_Load(object sender, EventArgs e)
        {
            ctrl_ShowLocalApplicationDetilse2.FillData(LocalApp_ID);
            ctrl_ShowApplicationDetilse1.FillData(LocalApp_ID);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

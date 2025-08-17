using clsBusiness;
using DVLD_MyProject.Properties;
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
    public partial class ShowPersonDetails : Form
    {
        private int _PersonID { set; get; }
        public bool PersonIsUpdated { private set; get; } = false;
        public ShowPersonDetails(int ID)
        {
            InitializeComponent();
            _PersonID = ID;
        }

        private void ShowPersonDetails_Load(object sender, EventArgs e)
        {
            ctrl_PersonCard.FiilPersonDetails(_PersonID);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PersonIsUpdated = ctrl_PersonCard.IsUpdated;
            this.Close();
        }
    }
}

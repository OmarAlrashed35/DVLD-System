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
    public partial class Frm_VisionTestAppointments : Form
    {
        private int _LocalApp_ID = 0;
        private enum _enTestType {Vision=1,Written=2,Street=3}
        private _enTestType _TestType;
        private DataTable _All_Appointments { get; set; } = null;
        public bool DataChanged = false;
        public delegate void RefrashParantData();
        public event RefrashParantData RefrashDataAfterDone;
        //------------------------------------------------
        public Frm_VisionTestAppointments(int Local_ID,int testTypeID)
        {
            InitializeComponent();
            _LocalApp_ID = Local_ID;
            _TestType = (_enTestType)testTypeID;
        }
        private void _Refresh_DGV_Data(bool dataChanged)
        {
            _All_Appointments = clsTestAppointments.getAllAppointments(_LocalApp_ID, (int)_TestType);
            if(_All_Appointments != null)
            {
                dgv_Appointments.DataSource = _All_Appointments.DefaultView.ToTable(true,"TestAppointmentID", "AppointmentDate", "PaidFees", "IsLocked");
                dgv_Appointments.Sort(dgv_Appointments.Columns["AppointmentDate"], ListSortDirection.Descending);
            }
            lbl_Recordes.Text = dgv_Appointments.Rows.Count.ToString();
            DataChanged = dataChanged;

        }
        //------------------------------------------------
        private void btn_Close_Click(object sender, EventArgs e)
        {
            if (DataChanged)
                RefrashDataAfterDone?.Invoke();
            this.Close();
        }

        private void Frm_VisionTestAppointments_Load(object sender, EventArgs e)
        {
            ctrl_ShowLocalApplicationDetilse1.FillData(_LocalApp_ID);
            ctrl_ShowApplicationDetilse1.FillData(_LocalApp_ID);
            switch (_TestType)
            {
                case _enTestType.Vision:
                    pb_HeroImage.ImageLocation = "C:/Users/FALCON/Desktop/windows Forms Projects C#/Bank_Project/DVLD_Icons/Vision 512.png";
                    lbl_Title.Text = _TestType.ToString();
                    _Refresh_DGV_Data(false);
                    break;
                case _enTestType.Written:
                    pb_HeroImage.ImageLocation = "C:/Users/FALCON/Desktop/windows Forms Projects C#/Bank_Project/DVLD_Icons/Written Test 512.png";
                    lbl_Title.Text = _TestType.ToString();
                    _Refresh_DGV_Data(false);
                    break;
                case _enTestType.Street:
                    pb_HeroImage.ImageLocation = "C:/Users/FALCON/Desktop/windows Forms Projects C#/Bank_Project/DVLD_Icons/driving-test 512.png";
                    lbl_Title.Text = _TestType.ToString();
                    _Refresh_DGV_Data(false);
                    break;
            }
        }

        private void btn_AddUser_Click(object sender, EventArgs e)
        {
            if(dgv_Appointments.Rows.Count == 0)
            {
                Frm_AddTestAppintment frm = new Frm_AddTestAppintment(_LocalApp_ID, (int)_TestType);
                frm.RefrashAfterDone += _Refresh_DGV_Data;
                frm.ShowDialog();
            }
            else
            {
                if (Convert.ToInt32(dgv_Appointments.Rows[dgv_Appointments.Rows.Count - 1].Cells["IsLocked"].Value) == 1)
                {
                    if (!clsTestAppointments.LastTestAppointment_IsPassed(_LocalApp_ID, (int)_TestType))
                    {
                        Frm_AddTestAppintment frm = new Frm_AddTestAppintment(_LocalApp_ID , (int)_TestType, -1,true);
                        frm.RefrashAfterDone += _Refresh_DGV_Data;
                        frm.ShowDialog();
                    }
                    else
                        MessageBox.Show("This Appointment Test Is Success Passed \n Can Not be create a new Apointment from same Test Type","Error",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                }else
                    MessageBox.Show("Already Created This Test Appointment\n Can Not be create a new Apointment", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_AddTestAppintment frm = new Frm_AddTestAppintment(_LocalApp_ID, (int)_TestType,(int)dgv_Appointments.CurrentRow.Cells[0].Value);
            frm.RefrashAfterDone += _Refresh_DGV_Data;
            frm.ShowDialog();
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_TakeTest frm = new Frm_TakeTest((int)dgv_Appointments.CurrentRow.Cells[0].Value,dgv_Appointments.Rows.Count-1);
            frm.ShowDialog();
            if (frm.dataChanged)
                _Refresh_DGV_Data(true);

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (Convert.ToInt32(dgv_Appointments.CurrentRow.Cells["IsLocked"].Value) == 1)
            {
                dgv_Appointments.CurrentRow.ContextMenuStrip.Items[0].Enabled = false;
                dgv_Appointments.CurrentRow.ContextMenuStrip.Items[2].Enabled = false;
            }
        }
    }
}

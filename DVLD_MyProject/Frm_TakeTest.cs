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
    public partial class Frm_TakeTest : Form
    {
        private clsTestAppointments Appointment_Info { get; set; } = null;
        private clsLocalApplications LDL_AppInfo { get; set; } = null;
        private int Trials { get; set; }
        public bool dataChanged = false;

        private void _FillData()
        {
            switch (Appointment_Info.TestType_ID)
            {
                case 1:
                    gb_Main.Text = "Vision Test";
                    pb_HeroImage.ImageLocation = "C:/Users/FALCON/Desktop/windows Forms Projects C#/Bank_Project/DVLD_Icons/Vision 512.png";
                    lbl_Title.Text = "Vision Test";
                    break;
                case 2:
                    gb_Main.Text = "Written Test";
                    pb_HeroImage.ImageLocation = "C:/Users/FALCON/Desktop/windows Forms Projects C#/Bank_Project/DVLD_Icons/Written Test 512.png";
                    lbl_Title.Text = "Written Test";
                    break;
                case 3:
                    gb_Main.Text = "Street Test";
                    pb_HeroImage.ImageLocation = "C:/Users/FALCON/Desktop/windows Forms Projects C#/Bank_Project/DVLD_Icons/driving-test 512.png";
                    lbl_Title.Text = "Street Test";
                    break;
            }
            lbl_ID.Text = Appointment_Info.LDL_App_ID.ToString();
            lbl_Class.Text = LDL_AppInfo.LicenseClassesInfo.ClassName;
            lbl_Name.Text = LDL_AppInfo.ApplicationInfo.PersonInfo.FullName;
            lbl_Trial.Text = Trials.ToString();
            lbl_Date.Text = Appointment_Info.Appointment_Date.ToString();
            lbl_Fees.Text = Appointment_Info.PaidFees.ToString("0");
        }
        //--------------------------------------
        public Frm_TakeTest(int Appointment_id,int Trial)
        {
            InitializeComponent();
            Appointment_Info = clsTestAppointments.Find(Appointment_id);
            LDL_AppInfo = clsLocalApplications.Find(Appointment_Info.LDL_App_ID);
            Trials = Trial;
        }
        //--------------------------------------

        private void Frm_TakeTest_Load(object sender, EventArgs e)
        {
            btn_Save.Enabled = true;
            _FillData();
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are You Sure To Take ?","Data Saving",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
            {
                clsTestResult TakeTest = new clsTestResult();
                TakeTest.TestAppointmentID = Appointment_Info.Appointment_ID;
                TakeTest.TestResult = rb_Pass.Checked;
                TakeTest.Notes = tb_Notes.Text;
                TakeTest.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                Appointment_Info.IsLocked = true;
                if(Appointment_Info.Save())
                {
                    dataChanged = true;
                    if (TakeTest.Save())
                    {
                        MessageBox.Show($"Test Taked Successfully \n Test ID = {TakeTest.TestResultID}");
                        btn_Save.Enabled = false;
                    }
                    else
                    {
                        MessageBox.Show("Wrong Data Save ! \n Check A Data", "Data Saving Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Appointment_Info.IsLocked = false;
                        Appointment_Info.Save();
                    }

                }else
                    MessageBox.Show("Error In Update Appointment ! \n Check A Data", "Data Saving Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
    }
}

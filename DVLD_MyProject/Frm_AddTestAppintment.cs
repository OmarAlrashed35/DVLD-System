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
    public partial class Frm_AddTestAppintment : Form
    {
        private enum _enMode {AddNew = 1,Update = 2}
        private _enMode _EnMode { get; set; }
        private bool IsRetake { get; set; }
        private bool IsSaved { get; set; }
        private clsLocalApplications LDL_App_Info { get; set; } = null;
        private clsManageTestTypes TestTypeInfo { get; set; } = null;
        private clsTestAppointments Appointment_Info { get; set; } = null;


        public delegate void RefrashDataAfterAdding(bool DataChanged);
        public event RefrashDataAfterAdding RefrashAfterDone;
        private void _FillData(string Title,DateTime AppointmentDate)
        {
            lbl_Title.Text = Title;
            lbl_ID.Text = LDL_App_Info.LocalApplicationID.ToString();
            lbl_Class.Text = LDL_App_Info.LicenseClassesInfo.ClassName;
            lbl_Name.Text = LDL_App_Info.ApplicationInfo.PersonInfo.FullName;
            if (_EnMode == _enMode.AddNew && IsRetake == false)
                lbl_Trial.Text = "0";
            else
                lbl_Trial.Text = (clsTestAppointments.getAllAppointments(LDL_App_Info.LocalApplicationID, TestTypeInfo.ID).Rows.Count-1).ToString();
            dtp_Date.Value = AppointmentDate;
            lbl_Fees.Text = TestTypeInfo.Fee.ToString("0");
            if(IsRetake)
            {
                gb_Retake.Enabled = true;
                lbl_Retake_App_Fee.Text = clsServises.Find(7).ServisFee.ToString();
                lbl_TotalFees.Text = (Convert.ToInt32(lbl_Retake_App_Fee.Text)+ Convert.ToInt32(lbl_Fees.Text)).ToString();
            }
        }
        //--------------------------------------
        public Frm_AddTestAppintment(int LDL_AppID,int TestType_ID,int Appointment_Id = -1,bool Is_Retake = false)
        {
            InitializeComponent();
            this.LDL_App_Info = clsLocalApplications.Find(LDL_AppID);
            this.TestTypeInfo = clsManageTestTypes.Find(TestType_ID);
            this.Appointment_Info = clsTestAppointments.Find(Appointment_Id);
            if (Appointment_Id > 0)
                _EnMode = _enMode.Update;
            else
                _EnMode = _enMode.AddNew;
            this.IsRetake = Is_Retake;
        }
        //--------------------------------------

        private void Frm_AddTestAppintment_Load(object sender, EventArgs e)
        {
            dtp_Date.MinDate = DateTime.Now;
            switch(TestTypeInfo.ID)
            {
                case 1:
                    pb_HeroImage.ImageLocation = "C:/Users/FALCON/Desktop/windows Forms Projects C#/Bank_Project/DVLD_Icons/Vision 512.png";
                    gb_Main.Text = "Vision Test";
                    break;
                case 2:
                    pb_HeroImage.ImageLocation = "C:/Users/FALCON/Desktop/windows Forms Projects C#/Bank_Project/DVLD_Icons/Written Test 512.png";
                    gb_Main.Text = "Written Test";
                    break;
                case 3:
                    pb_HeroImage.ImageLocation = "C:/Users/FALCON/Desktop/windows Forms Projects C#/Bank_Project/DVLD_Icons/driving-test 512.png";
                    gb_Main.Text = "Street Test";
                    break;
            }
            if (_EnMode == _enMode.AddNew)
            {
                if(IsRetake)
                    _FillData("Retake Test", DateTime.Now);
                else
                    _FillData("New Test", DateTime.Now);
            }
            else
                _FillData("Edit Test", Appointment_Info.Appointment_Date);

        }
        private void btn_Save_Click(object sender, EventArgs e)
        {
            if (_EnMode == _enMode.AddNew)
            {
                if (IsRetake)
                {
                    clsApplications reTakeApp = new clsApplications(7);
                    reTakeApp.PersonInfo = LDL_App_Info.ApplicationInfo.PersonInfo;
                    reTakeApp.CreatedByUser_ID = clsGlobal.CurrentUser.UserID;
                    if(reTakeApp.Save())
                    {
                        clsTestAppointments newAppointment = new clsTestAppointments();
                        newAppointment.TestType_ID = TestTypeInfo.ID;
                        newAppointment.LDL_App_ID = LDL_App_Info.LocalApplicationID;
                        newAppointment.Appointment_Date = dtp_Date.Value;
                        newAppointment.PaidFees = Convert.ToDecimal(lbl_Fees.Text);
                        newAppointment.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                        newAppointment.RetakeTestApp_ID = reTakeApp.App_ID;
                        if (newAppointment.Save())
                        {
                            this.IsSaved = true;
                            MessageBox.Show($"Appointment Saved Successfully , New ID = {newAppointment.Appointment_ID}", "Data Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            lbl_Retake_NewID.Text = reTakeApp.App_ID.ToString();
                        }
                        else
                        {
                            // Delete Last Application
                            MessageBox.Show("Data Dont Saved, Check a Data", "Data Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                    }else
                        MessageBox.Show("Data Dont Saved, Check a Data", "Data Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else
                {
                    clsTestAppointments newAppointment = new clsTestAppointments();
                    newAppointment.TestType_ID = TestTypeInfo.ID;
                    newAppointment.LDL_App_ID = LDL_App_Info.LocalApplicationID;
                    newAppointment.Appointment_Date = dtp_Date.Value;
                    newAppointment.PaidFees = Convert.ToDecimal(lbl_Fees.Text);
                    newAppointment.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                    if(newAppointment.Save())
                    {
                        this.IsSaved = true;
                        MessageBox.Show($"Appointment Saved Successfully , New ID = {newAppointment.Appointment_ID}","Data Save",MessageBoxButtons.OK,MessageBoxIcon.Information);
                        button1_Click(null,null);
                    }
                    else
                        MessageBox.Show("Data Dont Saved, Check a Data", "Data Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
            else
            {
                Appointment_Info.Appointment_Date = dtp_Date.Value;
                Appointment_Info.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                if (Appointment_Info.Save())
                {
                    this.IsSaved = true;
                    MessageBox.Show($"Appointment Updated Successfully", "Data Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    button1_Click(null, null);
                }
                else
                    MessageBox.Show("Data Dont Updated, Check a Data", "Data Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RefrashAfterDone?.Invoke(true);
            this.Close();
        }
    }
}

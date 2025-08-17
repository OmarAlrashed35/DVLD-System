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

namespace DVLD_MyProject.UserControls
{
    public partial class ctrl_PersonCard : UserControl
    {
        private int PersonID { set; get; }
        public bool IsUpdated { private set; get; } = false;
        public ctrl_PersonCard()
        {
            InitializeComponent();
        }

        private void _FillDefultDetails()
        {
            lbl_Name.Text = $"-";
            lbl_NationalNo.Text = "-";
            lbl_Gendor.Text = "-";
            lbl_Address.Text = "-";
            lbl_DateOfBirth.Text = "-";
            lbl_Phone.Text = "-";
            lbl_Country.Text = "-";
            lbl_Email.Text = "-";
            pb_personImage.ImageLocation = "C:\\Users\\FALCON\\Desktop\\windows Forms Projects C#\\Bank_Project\\DVLD_Images\\noImage.png";
            btn_EditPerson.Visible = false;
        }
        public void FiilPersonDetails(int ID)
        {
            clsPeople PersonInfo = clsPeople.Find(ID);
            if (PersonInfo != null)
            {
                PersonID = PersonInfo.PersonId;
                lbl_Name.Text = $"{PersonInfo.FirstName} {PersonInfo.SecondName} {PersonInfo.ThirdName} {PersonInfo.LastName}";
                lbl_NationalNo.Text = PersonInfo.NationalNo;
                lbl_Gendor.Text = (PersonInfo.Gendor == false) ? "Mail" : "Femail";
                lbl_Address.Text = PersonInfo.Address;
                lbl_DateOfBirth.Text = PersonInfo.DateOfBirth.Date.Date.ToString();
                lbl_Phone.Text = PersonInfo.Phone;
                lbl_Country.Text = clsCountries.FindCountry(PersonInfo.Country);
                lbl_Email.Text = PersonInfo.Email;
                if (PersonInfo.ImagePath == string.Empty)
                    pb_personImage.Image = (PersonInfo.Gendor == false) ? Resources.boy : Resources.girl;
                else
                    pb_personImage.ImageLocation = PersonInfo.ImagePath;
                btn_EditPerson.Visible = true;
            }
            else
            {
                _FillDefultDetails();
                MessageBox.Show("Person Not Found !");
            }
        }
        public void FiilPersonDetails(clsPeople PersonInfo)
        {
            if (PersonInfo != null)
            {
                PersonID = PersonInfo.PersonId;
                lbl_Name.Text = $"{PersonInfo.FirstName} {PersonInfo.SecondName} {PersonInfo.ThirdName} {PersonInfo.LastName}";
                lbl_NationalNo.Text = PersonInfo.NationalNo;
                lbl_Gendor.Text = (PersonInfo.Gendor == false) ? "Mail" : "Femail";
                lbl_Address.Text = PersonInfo.Address;
                lbl_DateOfBirth.Text = PersonInfo.DateOfBirth.Date.Date.ToString();
                lbl_Phone.Text = PersonInfo.Phone;
                lbl_Country.Text = clsCountries.FindCountry(PersonInfo.Country);
                lbl_Email.Text = PersonInfo.Email;
                if (PersonInfo.ImagePath == string.Empty)
                    pb_personImage.Image = (PersonInfo.Gendor == false) ? Resources.boy : Resources.girl;
                else
                    pb_personImage.ImageLocation = PersonInfo.ImagePath;
                btn_EditPerson.Visible = true;
            }
            else
            {
                _FillDefultDetails();
                MessageBox.Show("Person Not Found !");
            }
        }
        private void btn_EditPerson_Click(object sender, EventArgs e)
        {
            frm_AddPerson f_AddPerson = new frm_AddPerson(PersonID);
            f_AddPerson.ShowDialog();
            if (f_AddPerson.isSaved)
            {
                FiilPersonDetails(f_AddPerson.PeopleInfo);
                IsUpdated = true;
            }
        }
    }
}

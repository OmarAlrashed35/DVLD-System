
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using DVLD_MyProject.Properties;
using clsBusiness;

namespace DVLD_MyProject
{
    public partial class frm_AddPerson : Form
    {
        private enum _enMode {AddNew=1,Update=2 };
        private _enMode _Mode = _enMode.Update;

        public clsPeople PeopleInfo = null;
        private int _PersonID { get; set; }

        public frm_AddPerson(int id)
        {
            InitializeComponent();
            _PersonID = id;
            if(id > 0)
            {
                _Mode = _enMode.Update;
                PeopleInfo = clsPeople.Find(id);
            }
            else
            {
                _Mode = _enMode.AddNew;
                PeopleInfo = new clsPeople();
            }
            
        }

        public bool isSaved { get; set; } = false;

        private void frm_AddPerson_Load(object sender, EventArgs e)
        {
            cb_Countrys.DataSource = clsCountries.GetAllCountris();
            cb_Countrys.DisplayMember = "CountryName";
            cb_Countrys.ValueMember = "CountryID";

            if (_Mode == _enMode.Update)
            {
                lbl_Title.Text = "Update Person";
                lbl_PersonID.Text = _PersonID.ToString();
                if (PeopleInfo != null)
                {
                    tb_fName.Text = PeopleInfo.FirstName;
                    tb_sName.Text = PeopleInfo.SecondName;
                    tb_thiName.Text = PeopleInfo.ThirdName;
                    tb_lName.Text = PeopleInfo.LastName;
                    tb_NationalNo.Text = PeopleInfo.NationalNo;
                    dtp_DataOfBirth.Value = PeopleInfo.DateOfBirth;
                    if (PeopleInfo.Gendor == false)
                        radioButton1.Checked = true;
                    else 
                        radioButton2.Checked = true;
                    tb_Address.Text = PeopleInfo.Address;
                    tb_Phone.Text = PeopleInfo.Phone;
                    tb_Email.Text = PeopleInfo.Email;
                    cb_Countrys.SelectedIndex = cb_Countrys.FindString(clsCountries.FindCountry(PeopleInfo.Country));
                    if (PeopleInfo.ImagePath != string.Empty)
                        pb_person_Image.ImageLocation = PeopleInfo.ImagePath;
                    else if(radioButton1.Checked == true)
                        pb_person_Image.Image = Resources.boy;
                    else
                        pb_person_Image.Image = Resources.girl;

                }
                else
                    MessageBox.Show("Person Object Is Null");
            }
            else
            {
                lbl_Title.Text = "Add New Person";
                dtp_DataOfBirth.MaxDate = DateTime.Now.AddYears(-18);
                cb_Countrys.SelectedIndex = cb_Countrys.FindString("Iraq");
            }
        }

        private bool CheckTextBoxesValue(TextBox[] arr)
        {
            foreach (TextBox item in arr) 
            {
                if(item.Text == string.Empty || string.IsNullOrWhiteSpace(item.Text))
                    return false;
            }
            return true;
        }
        private void ErrorProviderActivation()
        {
            tb_fName.Focus();
            tb_sName.Focus();
            tb_thiName.Focus();
            tb_lName.Focus();
            tb_NationalNo.Focus();
            tb_Phone.Focus();
            tb_Address.Focus();
            tb_fName.Focus();
        }

        
        private void tb_Validating(object sender, CancelEventArgs e)
        {
            TextBox TB = (TextBox)sender;
            if (TB.Text == string.Empty || string.IsNullOrWhiteSpace(TB.Text))
            {
                errorProvider1.SetError(TB, "No Value !");
                TB.Clear();
            }
            else
            {
                errorProvider1.Clear();
            }
        }
        private void tb_NationalNo_Validating(object sender, CancelEventArgs e)
        {
            tb_Validating(sender,e);
            if (tb_NationalNo.Name == "tb_NationalNo" && tb_NationalNo.Text != string.Empty)
            {
                if (clsPeople.IsExists(tb_NationalNo.Text))
                    errorProvider1.SetError(tb_NationalNo, "This National Number Is Unavailable !");
                else
                    errorProvider1.SetError(tb_NationalNo, "");
            }
        }
        private void ChangeDefultImages()
        {
            if (btn_RemoveImage.Visible == false)
            {
                pb_person_Image.Image = (radioButton1.Checked) ? Resources.boy : Resources.girl;
                
            }
        }
        private void radio_CheckedChanged(object sender, EventArgs e)
        {
            ChangeDefultImages();
        }

        private void tb_Phone_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar);
        }
        private void FillDataInObjectFromTextboxes()
        {
            PeopleInfo.NationalNo = tb_NationalNo.Text;
            PeopleInfo.FirstName = tb_fName.Text;
            PeopleInfo.SecondName = tb_sName.Text;
            PeopleInfo.ThirdName = tb_thiName.Text;
            PeopleInfo.LastName = tb_lName.Text;
            PeopleInfo.DateOfBirth = (DateTime)dtp_DataOfBirth.Value;
            PeopleInfo.Gendor = radioButton2.Checked;
            PeopleInfo.Address = tb_Address.Text;
            PeopleInfo.Phone = tb_Phone.Text;
            PeopleInfo.Email = tb_Email.Text;
            PeopleInfo.Country = Convert.ToInt32(cb_Countrys.SelectedValue);
            PeopleInfo.ImagePath = pb_person_Image.ImageLocation;
        }
        private void btn_save_Click(object sender, EventArgs e)
        {

            if(_Mode == _enMode.Update)
            {
                TextBox[] TextBoxes = { tb_fName, tb_sName, tb_thiName, tb_lName,tb_NationalNo
                                    ,tb_Phone,tb_Address};
                if (CheckTextBoxesValue(TextBoxes))
                {
                    FillDataInObjectFromTextboxes();
                    if (PeopleInfo.Save())
                    {
                        isSaved = true;
                        MessageBox.Show("Update Complate Successfully");
                    }
                    else
                    {
                        MessageBox.Show("Is Not Updated");
                    }
                }else
                {
                    MessageBox.Show("Data Is UnCoplete", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ErrorProviderActivation();
                }
                
            }else
            {
                TextBox[] TextBoxes = { tb_fName, tb_sName, tb_thiName, tb_lName,tb_NationalNo
                                    ,tb_Phone,tb_Address};
                if (CheckTextBoxesValue(TextBoxes))
                {
                    FillDataInObjectFromTextboxes();
                    if (PeopleInfo.Save())
                    {
                        isSaved = true;
                        MessageBox.Show("New Person Is Saved");
                        lbl_PersonID.Text = PeopleInfo.PersonId.ToString();
                        lbl_Title.Text = "Update Person";
                    }
                    else
                    {
                        MessageBox.Show("New Person Is Not Saved");
                    }
                }
                else
                {
                    MessageBox.Show("Data Is UnCoplete", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ErrorProviderActivation();
                }
            }
        }
        private void btn_cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Set_Img_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Title = "Choose a Pictur";

            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string FilePath = openFileDialog.FileName;

                pb_person_Image.ImageLocation = FilePath;
                
                btn_RemoveImage.Visible = true;
                btn_Set_Img.Text = "Change Image";
            }
            
        }

        private void btn_RemoveImage_Click(object sender, EventArgs e)
        {
            pb_person_Image.ImageLocation = "";
            btn_RemoveImage.Visible = false;
            btn_Set_Img.Text = "Set Image";
            ChangeDefultImages();
        }

    }
}

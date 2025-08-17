using clsData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace clsBusiness
{
    public class clsPeople
    {
        private enum enMode {AddNew = 1,Update = 2}
        private enMode _Mode = enMode.Update;
        public int PersonId { get;private set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; }
        public DateTime DateOfBirth { get; set; }
        public bool Gendor { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int Country { get; set; }
        public string ImagePath { get; set; }
        //--------------------------------------------------
        private clsPeople(int personId,string nationalNo, string firstName, string secondName
            , string thirdName, string lastName, DateTime dateOfBirth, bool gendor
            , string address, string phone, string email, int country, string imagePath)
        {
            PersonId = personId;
            NationalNo = nationalNo;
            FirstName = firstName;
            SecondName = secondName;
            ThirdName = thirdName;
            LastName = lastName;
            FullName = FirstName + " " + SecondName + " " + ThirdName + " " + LastName;
            DateOfBirth = dateOfBirth;
            Gendor = gendor;
            Address = address;
            Phone = phone;
            Email = email;
            Country = country;
            ImagePath = imagePath;
        }
        public clsPeople()
        {
            PersonId = 0;
            NationalNo = "";
            FirstName = "";
            SecondName= "";
            ThirdName = "";
            LastName = "";
            DateOfBirth = DateTime.Now;
            Gendor = false;
            Address = "";
            Phone = "";
            Email = "";
            Country = 0;
            ImagePath = "";
            _Mode = enMode.AddNew;
        }


        private bool _AddNewPerson()
        {
            this.PersonId = clsPeopleData.AddNewPersonData(this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth, this.Gendor
                                                  ,this.Address,this.Phone,this.Email,this.Country,this.ImagePath);
            return this.PersonId > 0;
        }


        private bool _UpdatePerson()
        {
            return clsPeopleData.UpdatePersonData(this.PersonId,this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth, this.Gendor
                                                  , this.Address, this.Phone, this.Email, this.Country, this.ImagePath);
        }



        //--------------------------------------------------


        static public DataTable GetAllPeople()
        {
            return clsPeopleData.GetAllPeople();
        }
        
        static public bool IsExists(string NationalNo)
        {
            return clsPeopleData.IsExists(NationalNo);
        }
        static public bool IsExists(int ID)
        {
            return clsPeopleData.IsExists(ID);
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    break;
                case enMode.Update:
                    return _UpdatePerson();
            }
            return false;
        }

        static public clsPeople Find(int id)
        {
            string NationalNo = "";
            string FirstName = "";
            string SecondName = "";
            string ThirdName = "";
            string LastName = "";
            DateTime DateOfBirth = DateTime.Now;
            bool Gendor = false;
            string Address = "";
            string Phone = "";
            string Email = "";
            int Country = -1;
            string ImagePath = "";

            if (clsPeopleData.Find(id, ref NationalNo, ref FirstName, ref SecondName,
             ref ThirdName, ref LastName,
             ref DateOfBirth, ref Gendor, ref Address, ref Phone,
             ref Email, ref Country, ref ImagePath))
            {
                return new clsPeople(id, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor
                                     , Address, Phone, Email, Country, ImagePath);
            }
            return null;
        }
        static public clsPeople Find(string nationalNo)
        {
            int ID = 0;
            string FirstName = "";
            string SecondName = "";
            string ThirdName = "";
            string LastName = "";
            DateTime DateOfBirth = DateTime.Now;
            bool Gendor = false;
            string Address = "";
            string Phone = "";
            string Email = "";
            int Country = -1;
            string ImagePath = "";

            if (clsPeopleData.Find(ref ID, nationalNo, ref FirstName, ref SecondName,
             ref ThirdName, ref LastName,
             ref DateOfBirth, ref Gendor, ref Address, ref Phone,
             ref Email, ref Country, ref ImagePath))
            {
                return new clsPeople(ID, nationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor
                                     , Address, Phone, Email, Country, ImagePath);
            }
            return null;
        }

        static public bool Delete(int id)
        {
            return clsPeopleData.Delete(id);
        }




    }
}

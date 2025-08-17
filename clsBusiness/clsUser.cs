using clsData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsBusiness
{
    public class clsUser
    {
        private enum enMode { AddNew = 1, Update = 2 }
        private enMode _Mode = enMode.Update;
        public int UserID { set; get; }
        public clsPeople UserPersonID { set; get; }
        public string UserName { set; get; }
        public string Password { set; get; }
        public bool IsActive { set; get; }

        public clsUser()
        {
            UserID = 0;
            UserPersonID = null;
            UserName = string.Empty;
            Password = string.Empty;
            IsActive = false;
            _Mode = enMode.AddNew;
        }
        private clsUser(int userId,int personId,string userName,string password,bool isActive)
        {
            UserID = userId;
            UserPersonID = clsPeople.Find(personId);
            UserName = userName;
            Password = password;
            IsActive = isActive;
        }

        //---------------------------------------------------
        private bool _AddNewUser()
        {
            this.UserID = clsUserData.AddNewUserData(UserPersonID.PersonId, UserName, Password, IsActive);
            return this.UserID > 0;
        }
        private bool _UpdatePerson()
        {
            return clsUserData.UpdateUserData(UserID, UserName, Password, IsActive);
        }
        //---------------------------------------------------



        static public DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }

        static public bool IsExists(int ID)
        {
            return clsUserData.IsExists(ID);
        }
        static public bool IsExists(string UserName)
        {
            return clsUserData.IsExists(UserName);
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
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
        public bool DeleteUser(int userId)
        {
            return clsUserData.DeleteUserData(userId);
        }

        static public clsUser Find_ByUserID(int id)
        {
            int personId = 0;
            string userName = string.Empty;
            string password = string.Empty;
            bool isActive = false;

            if(clsUserData.Find_ByUserID(id,ref personId,ref userName,ref password,ref isActive))
            {
                return new clsUser(id, personId, userName, password, isActive);
            }
            return null;
        }
        static public clsUser Find_ByPersonID(int id)
        {
            int UserId = 0;
            string userName = string.Empty;
            string password = string.Empty;
            bool isActive = false;

            if (clsUserData.Find_ByPersonID(ref UserId, id, ref userName, ref password, ref isActive))
            {
                return new clsUser(UserId, id, userName, password, isActive);
            }
            return null;
        }
        static public clsUser Find_ByUserName(string userName)
        {
            int UserId = 0;
            int personID = 0;
            string password = string.Empty;
            bool isActive = false;

            if (clsUserData.Find_ByUserName(ref UserId, ref personID, userName, ref password, ref isActive))
            {
                return new clsUser(UserId, personID, userName, password, isActive);
            }
            return null;
        }






    }
}

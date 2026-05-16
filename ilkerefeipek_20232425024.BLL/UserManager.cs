using ilkerefeipek_20232425024.DAL;
using ilkerefeipek_20232425024.Entities;
using System.Collections.Generic;
using System.Configuration;

namespace ilkerefeipek_20232425024.BLL
{
    public class UserManager
    {
        public List<User> GetAllUser()
        {
           return new UserDAL().GetAllUsers();
        }
        public void AddUser(User user)
        {
            new UserDAL().AddUser(user);
        }

        public void UpdateUser(User user)
        {
            new UserDAL().UpdateUser(user);
        }

        public void DeleteUserCascade(int userID)
        {
            new UserDAL().DeleteUserCascade(userID);
        }

    }
}

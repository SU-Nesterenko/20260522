using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace Job
{
    static public class Authentication
    {
        private static int Role;

        public static string HashPassword(string password)
        {
            byte[] salt;
            byte[] buffer2;
            if (password == null)
            {
                throw new ArgumentNullException("password");
            }
            using (Rfc2898DeriveBytes bytes = new Rfc2898DeriveBytes(password, 0x10, 0x3e8))
            {
                salt = bytes.Salt;
                buffer2 = bytes.GetBytes(0x20);
            }
            byte[] dst = new byte[0x31];
            Buffer.BlockCopy(salt, 0, dst, 1, 0x10);
            Buffer.BlockCopy(buffer2, 0, dst, 0x11, 0x20);
            return Convert.ToBase64String(dst);
        }

        public static bool LogIn(string login, string password)
        {
            dbDataSet.UsersDataTable table = new dbDataSet.UsersDataTable();
            dbDataSetTableAdapters.UsersTableAdapter usersTableAdapter = new dbDataSetTableAdapters.UsersTableAdapter();
            var hash = HashPassword(password);
            usersTableAdapter.CheckPassword(table, login, hash);
            if (table.Rows.Count > 0) {
                //Определение роли аутентифицировавшегося пользователя
                Role = table[0].RoleID;
                return true;
            } else
            {
                return false;
            }
        }

        public static bool UserIsEmployer()
        {
            return Role == 1;
        }

        public static bool UserIsEmployee()
        {
            return Role == 2;
        }

        public static bool UserIsAdvertiser()
        {
            return Role == 3;
        }

        public static bool UserIsAdmin()
        {
            return true;//Role == 4;
        }
    }
}

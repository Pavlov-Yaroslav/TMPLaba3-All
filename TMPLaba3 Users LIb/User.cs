using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace TMPLaba3_Users_LIb
{
    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public Dictionary<string, int> AccessRights { get; set; }

        public User(string username, string password, Dictionary<string, int> accessRights)
        {
            Username = username;
            Password = password;
            AccessRights = accessRights;
        }

        public override string ToString()
        {
            return $"Пользователь: {Username}, Пароль: {Password}, Количество прав: {AccessRights.Count}";
        }
    }
}

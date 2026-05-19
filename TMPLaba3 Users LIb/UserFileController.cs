using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;


namespace TMPLaba3_Users_LIb
{
    public class UserFileController
    {
        public string CurrentFileName = "USERS.txt";

        public UserFileController(string FileName)
        {
            CurrentFileName = FileName;
        }

        public List<User> LoadUsers()
        {
            List<User> users = new List<User>();

            if (!File.Exists(CurrentFileName))
            {
                Console.WriteLine($"Ошибка: Файл {CurrentFileName} не найден!");
                return users;
            }

            try
            {
                string[] lines = File.ReadAllLines(CurrentFileName, Encoding.UTF8);
                User currentUser = null;
                Dictionary<string, int> currentRights = null;

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    string trimmedLine = line.Trim();

                    if (trimmedLine.StartsWith("#"))
                    {
                        if (currentUser != null && currentRights != null)
                        {
                            currentUser.AccessRights = new Dictionary<string, int>(currentRights);
                            users.Add(currentUser);
                        }

                        string[] userParts = trimmedLine.Substring(1).Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        if (userParts.Length >= 2)
                        {
                            string username = userParts[0];
                            string password = userParts[1];
                            currentUser = new User(username, password, null);
                            currentRights = new Dictionary<string, int>();
                        }
                        else
                        {
                            currentUser = null;
                            currentRights = null;
                        }
                    }
                    else if (currentUser != null && currentRights != null)
                    {
                        string[] rightParts = trimmedLine.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        if (rightParts.Length >= 2)
                        {
                            string menuItem = rightParts[0];
                            if (int.TryParse(rightParts[1], out int status))
                            {
                                currentRights[menuItem] = status;
                            }
                        }
                    }
                }

                if (currentUser != null && currentRights != null)
                {
                    currentUser.AccessRights = new Dictionary<string, int>(currentRights);
                    users.Add(currentUser);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при чтении файла: {ex.Message}");
            }

            return users;
        }

        public bool Authenticate(string username, string password, List<User> users)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                Console.WriteLine("Ошибка: Имя пользователя и пароль не могут быть пустыми");
                return false;
            }

            User foundUser = users.Find(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

            if (foundUser == null)
            {
                Console.WriteLine($"Ошибка: Пользователь '{username}' не найден");
                return false;
            }

            if (foundUser.Password == password)
            {
                Console.WriteLine($"Успешная авторизация пользователя: {username}");
                return true;
            }
            else
            {
                Console.WriteLine($"Ошибка: Неверный пароль для пользователя '{username}'");
                return false;
            }
        }
    }
}

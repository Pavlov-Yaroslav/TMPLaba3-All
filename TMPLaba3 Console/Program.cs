using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPLaba3_Menu_LIb;
using TMPLaba3_Users_LIb;

namespace TMPLaba3_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== Тестирование загрузки пользователей из USERS.txt ===\n");

            UserFileController controller = new UserFileController("USERS.txt");

            List<User> users = controller.LoadUsers();

            Console.WriteLine($"Загружено пользователей: {users.Count}\n");

            foreach (User user in users)
            {
                Console.WriteLine($"--- {user.Username} ---");
                Console.WriteLine($"Пароль: {user.Password}");
                Console.WriteLine($"Количество пунктов меню: {user.AccessRights.Count}");
                Console.WriteLine("Права доступа:");

                foreach (var right in user.AccessRights)
                {
                    string statusText = right.Value switch
                    {
                        0 => "Виден и доступен",
                        1 => "Виден, но недоступен",
                        2 => "Не виден",
                        _ => "Неизвестный статус"
                    };
                    Console.WriteLine($"  • {right.Key}: {statusText} (статус: {right.Value})");
                }
                Console.WriteLine();
            }

            Console.WriteLine("\n=== Тестирование аутентификации ===");

            Console.WriteLine("\n1. Попытка входа Boss с паролем 12345:");
            bool authResult = controller.Authenticate("Boss", "12345", users);

            Console.WriteLine("\n2. Попытка входа HR с паролем hrpass:");
            authResult = controller.Authenticate("HR", "hrpass", users);

            Console.WriteLine("\n3. Попытка входа OO с неверным паролем:");
            authResult = controller.Authenticate("OO", "wrongpass", users);

            Console.WriteLine("\n4. Попытка входа несуществующего пользователя:");
            authResult = controller.Authenticate("Unknown", "pass", users);

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
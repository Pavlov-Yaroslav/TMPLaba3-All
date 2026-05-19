using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace TMPLaba3_Menu_LIb
{
    public class MenuController
    {
        public string CurrentFileName = "MENU.txt";
        private Dictionary<string, Action> _handlers;
        private List<MenuItem> _menuItems;

        public event Action<string> OnError;
        public event Action<string> OnWarning;

        public MenuController(Dictionary<string, Action> handlers)
        {
            _handlers = handlers;
            _menuItems = new List<MenuItem>();
        }

        public List<MenuItem> LoadMenu()
        {
            _menuItems.Clear();

            if (!File.Exists(CurrentFileName))
            {
                OnError?.Invoke($"Файл {CurrentFileName} не найден!");
                return _menuItems;
            }

            try
            {
                string[] lines = File.ReadAllLines(CurrentFileName, Encoding.UTF8);
                Stack<MenuItem> parentStack = new Stack<MenuItem>();
                int currentLevel = -1;

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    string[] parts = line.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    if (parts.Length < 2)
                    {
                        OnWarning?.Invoke($"Некорректная строка меню: {line}");
                        continue;
                    }

                    if (!int.TryParse(parts[0], out int level))
                    {
                        OnWarning?.Invoke($"Некорректный уровень в строке: {line}");
                        continue;
                    }

                    string handlerName = null;
                    string title;

                    string lastPart = parts[parts.Length - 1];
                    bool hasHandler = !IsNumeric(lastPart);

                    if (hasHandler && parts.Length >= 3)
                    {
                        title = string.Join(" ", parts, 1, parts.Length - 2);
                        handlerName = lastPart;
                    }
                    else
                    {
                        title = string.Join(" ", parts, 1, parts.Length - 1);
                    }

                    MenuItem newItem = new MenuItem(level, title, handlerName);
                    AddToHierarchy(newItem, level, ref currentLevel, parentStack);
                }
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"Ошибка при чтении файла меню: {ex.Message}");
            }

            return _menuItems;
        }

        private bool IsNumeric(string str)
        {
            return int.TryParse(str, out _);
        }

        private void AddToHierarchy(MenuItem newItem, int level, ref int currentLevel, Stack<MenuItem> parentStack)
        {
            if (level == 0)
            {
                _menuItems.Add(newItem);
                parentStack.Clear();
                parentStack.Push(newItem);
                currentLevel = 0;
            }
            else if (level > currentLevel)
            {
                if (parentStack.Count > 0)
                {
                    parentStack.Peek().Children.Add(newItem);
                    parentStack.Push(newItem);
                }
                currentLevel = level;
            }
            else if (level == currentLevel)
            {
                if (parentStack.Count > 1)
                {
                    parentStack.Pop();
                }
                if (parentStack.Count > 0)
                {
                    parentStack.Peek().Children.Add(newItem);
                    parentStack.Push(newItem);
                }
            }
            else
            {
                int levelsToPop = currentLevel - level;
                for (int i = 0; i <= levelsToPop; i++)
                {
                    if (parentStack.Count > 1)
                        parentStack.Pop();
                }
                if (parentStack.Count > 0)
                {
                    parentStack.Peek().Children.Add(newItem);
                    parentStack.Push(newItem);
                }
                currentLevel = level;
            }
        }

        public void ExecuteHandler(string handlerName)
        {
            if (string.IsNullOrEmpty(handlerName))
            {
                OnWarning?.Invoke("Имя обработчика не указано");
                return;
            }

            if (_handlers != null && _handlers.ContainsKey(handlerName))
            {
                _handlers[handlerName]?.Invoke();
            }
            else
            {
                OnWarning?.Invoke($"Обработчик '{handlerName}' не найден");
            }
        }

        public MenuItem FindMenuItem(string title)
        {
            return FindMenuItemRecursive(_menuItems, title);
        }

        private MenuItem FindMenuItemRecursive(List<MenuItem> items, string title)
        {
            foreach (var item in items)
            {
                if (item.Title == title)
                    return item;

                var found = FindMenuItemRecursive(item.Children, title);
                if (found != null)
                    return found;
            }
            return null;
        }
        public void PrintMenuStructure()
        {
            foreach (var item in _menuItems)
            {
                PrintMenuItem(item, 0);
            }
        }

        private void PrintMenuItem(MenuItem item, int indent)
        {
            string indentStr = new string(' ', indent * 2);
            Console.WriteLine($"{indentStr}• {item.Title} {(item.HasHandler ? $"[{item.HandlerName}]" : "[подменю]")} (Уровень {item.Level})");
            foreach (var child in item.Children)
            {
                PrintMenuItem(child, indent + 1);
            }
        }
    }
}

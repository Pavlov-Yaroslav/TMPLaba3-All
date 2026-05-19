using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using TMPLaba3_Menu_LIb;
using TMPLaba3_Users_LIb;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TMPLaba3_Front
{
    public partial class WorkspaceWindow : Window
    {
        private MenuController _menuController;
        private string _currentUser;
        private Dictionary<string, Action> _handlers;
        private List<TMPLaba3_Menu_LIb.MenuItem> _fullMenu;
        private TMPLaba3_Users_LIb.User _userData;

        public WorkspaceWindow(string username)
        {
            InitializeComponent();
            _currentUser = username;

            LoadUserData();

            InitializeHandlers();

            _menuController = new MenuController(_handlers);

            _menuController.OnError += (msg) =>
                MessageBox.Show(msg, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            _menuController.OnWarning += (msg) =>
                MessageBox.Show(msg, "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);

            _fullMenu = _menuController.LoadMenu();
            var filteredMenu = FilterMenuByAccessRights(_fullMenu);

            BuildMenu(filteredMenu);

            this.Title = $"АИС Отдел кадров - Пользователь: {_currentUser}";
        }

        private void LoadUserData()
        {
            var userController = new UserFileController("USERS.txt");
            var users = userController.LoadUsers();
            _userData = users.Find(u => u.Username.Equals(_currentUser, StringComparison.OrdinalIgnoreCase));

            if (_userData == null)
            {
                _userData = new TMPLaba3_Users_LIb.User(_currentUser, "", new Dictionary<string, int>());
            }
        }

        private List<TMPLaba3_Menu_LIb.MenuItem> FilterMenuByAccessRights(List<TMPLaba3_Menu_LIb.MenuItem> menuItems)
        {
            List<TMPLaba3_Menu_LIb.MenuItem> filtered = new List<TMPLaba3_Menu_LIb.MenuItem>();

            foreach (var item in menuItems)
            {
                int accessStatus = GetAccessStatus(item.Title);

                if (accessStatus == 2)
                    continue;

                var newItem = new TMPLaba3_Menu_LIb.MenuItem(item.Level, item.Title, item.HandlerName);

                newItem.Children = FilterMenuByAccessRights(item.Children);

                if (accessStatus == 1)
                {
                    newItem.IsEnabled = false;
                }

                filtered.Add(newItem);
            }

            return filtered;
        }

        private int GetAccessStatus(string menuTitle)
        {
            if (_userData == null || _userData.AccessRights == null)
                return 0;

            if (_userData.AccessRights.ContainsKey(menuTitle))
                return _userData.AccessRights[menuTitle];

            return 0;
        }

        private void InitializeHandlers()
        {
            _handlers = new Dictionary<string, Action>
            {
                { "Others", () => ShowMessage("Разное") },
                { "Stuff", () => ShowMessage("Сотрудники") },
                { "Orders", () => ShowMessage("Приказы") },
                { "Docs", () => ShowMessage("Документы") },
                { "Departs", () => ShowMessage("Отделы") },
                { "Towns", () => ShowMessage("Города") },
                { "Posts", () => ShowMessage("Должности") },
                { "Window", () => ShowMessage("Окно") },
                { "Help", () => ShowMessage("Справка") },
                { "Content", () => ShowMessage("Оглавление") },
                { "About", () => ShowMessage("О программе") }
            };
        }

        private void BuildMenu(List<TMPLaba3_Menu_LIb.MenuItem> menuItems)
        {
            MainMenu.Items.Clear();

            foreach (var item in menuItems)
            {
                System.Windows.Controls.MenuItem menuItem = CreateMenuItem(item);
                MainMenu.Items.Add(menuItem);
            }
        }

        private System.Windows.Controls.MenuItem CreateMenuItem(TMPLaba3_Menu_LIb.MenuItem menuItemData)
        {
            var menuItem = new System.Windows.Controls.MenuItem
            {
                Header = menuItemData.Title,
                Tag = menuItemData,
                IsEnabled = menuItemData.IsEnabled
            };


            if (menuItemData.Children.Count == 0 && menuItemData.HasHandler)
            {
                menuItem.Click += (s, e) =>
                {
                    _menuController.ExecuteHandler(menuItemData.HandlerName);
                };
            }
            else if (menuItemData.Children.Count > 0)
            {
                menuItem.Header = menuItemData.Title;
            }

            foreach (var child in menuItemData.Children)
            {
                menuItem.Items.Add(CreateMenuItem(child));
            }

            return menuItem;
        }

        private void ShowMessage(string menuName)
        {
            MessageBox.Show(
                $"Выбран пункт: {menuName}\n" +
                $"Пользователь: {_currentUser}\n" +
                $"Время: {DateTime.Now:HH:mm:ss}",
                "Выбор пункта меню",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}

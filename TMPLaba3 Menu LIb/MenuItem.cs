using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Collections.Generic;

namespace TMPLaba3_Menu_LIb
{
    public class MenuItem
    {
        public int Level { get; set; }
        public string Title { get; set; }
        public string HandlerName { get; set; }
        public List<MenuItem> Children { get; set; }
        public bool IsEnabled { get; set; }

        public MenuItem(string title, string handlerName = null)
        {
            Title = title;
            HandlerName = handlerName;
            Children = new List<MenuItem>();
            IsEnabled = true;
        }

        public MenuItem(int level, string title, string handlerName)
        {
            Level = level;
            Title = title;
            HandlerName = handlerName;
            Children = new List<MenuItem>();
            IsEnabled = true;
        }

        public bool HasChildren => Children.Count > 0;
        public bool HasHandler => !string.IsNullOrEmpty(HandlerName);
    }
}
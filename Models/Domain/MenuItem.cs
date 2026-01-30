using System.Windows.Input;

namespace SataStockManagement.ViewModels
{
    public class MenuItem
    {
        public string Name { get; set; }
        public string Icon { get; set; }
        public ICommand Command { get; set; }
        public bool IsSelected { get; set; }
        public bool HasSubMenu { get; set; }
        public bool IsExpanded { get; set; }
        public System.Collections.ObjectModel.ObservableCollection<MenuItem> SubMenus { get; set; }

        public MenuItem()
        {
            SubMenus = new System.Collections.ObjectModel.ObservableCollection<MenuItem>();
        }
    }
}
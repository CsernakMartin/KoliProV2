using Microsoft.UI.Xaml.Controls;
using System.Collections.Generic;
using System.Linq;
using KoliProV2.Models;

namespace KoliProV2.Views.Admin
{
    public sealed partial class AddPorterForm : UserControl
    {
        public string PorterUsername => UsernameTextBox.Text?.Trim();
        public string PorterFullName => FullNameTextBox.Text?.Trim();
        public string PorterPassword => PasswordBox.Password;

        public AddPorterForm()
        {
            this.InitializeComponent();
        }

        public void SetPorters(IEnumerable<User> porters)
        {
            PortersListView.ItemsSource = porters.OrderBy(p => p.FullName).ToList();
        }
    }
}
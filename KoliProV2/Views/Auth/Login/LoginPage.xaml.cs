using KoliProV2.ViewModels.Auth;
using KoliProV2.ViewModels.Auth.Login;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace KoliProV2.Views.Auth.Login
{
    public sealed partial class LoginPage : Page
    {
        public LoginViewModel? ViewModel { get; set; }

        public LoginPage()
        {
            this.InitializeComponent();

            this.ViewModel = App.Current.Services.GetService<LoginViewModel>();

            if (ViewModel != null)
            {
                ViewModel.OnLoginSuccess += (role) =>
                {
                    if (role?.ToLower() == "admin")
                    {
                        this.Frame.Navigate(typeof(KoliProV2.Views.Admin.AdminShellPage));
                    }
                    if (role?.ToLower() == "concierge")
                    {
                        this.Frame.Navigate(typeof(KoliProV2.Views.Concierge.ConciergeShellPage));
                    }

                };
            }


            this.PasswordInput.PasswordChanged += PasswordInput_PasswordChanged;
        }

        private void PasswordInput_PasswordChanged(object sender, RoutedEventArgs e)
        {
            ViewModel.Password = PasswordInput.Password;
        }

        private void ConfigureSupabase_Click(object sender, RoutedEventArgs e)
        {
            this.Frame?.Navigate(typeof(KoliProV2.Views.Setup.SupabaseSetupPage));
        }
    }
}
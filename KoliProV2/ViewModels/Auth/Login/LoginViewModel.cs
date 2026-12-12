using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KoliProV2.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KoliProV2.ViewModels.Auth.Login
{
    public partial class LoginViewModel: ObservableObject
    {
        public event Action<string?>? OnLoginSuccess;

        private readonly IAuthService _authService;

        public LoginViewModel(IAuthService authService)
        {
            _authService = authService;
        }

        [ObservableProperty]
        private string _userName = string.Empty;

        [ObservableProperty] 
        private string _password = string.Empty;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        [ObservableProperty]
        private bool _isLoading = false;


        [RelayCommand]
        private async Task LoginAsync()
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            try
            {
                var user = await _authService.LoginAsync(UserName, Password);

                if (user != null)
                {
                    OnLoginSuccess?.Invoke(user.Role);
                }
                else
                {
                    ErrorMessage = "Hibás felhasználónév vagy jelszó!";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Rendszerhiba: " + ex.Message;
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}

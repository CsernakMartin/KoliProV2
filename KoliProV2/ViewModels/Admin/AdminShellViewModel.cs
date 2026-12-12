using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using KoliProV2.Services;
using KoliProV2.Models;

namespace KoliProV2.ViewModels.Admin
{
    public partial class AdminShellViewModel: ObservableObject
    {
        private readonly IAuthService _authService;

        [ObservableProperty]
        private User? _currentUser;

        [ObservableProperty]
        private string _currentPageTitle = "Kezdőlap";

        public AdminShellViewModel(IAuthService authService)
        {
            _authService = authService;

            CurrentUser = authService.CurrentUser;
        }

        public void UpdateHeader(string tag)
        {
            CurrentPageTitle = tag switch
            {
                "dashboard" => "Kezdőlap",
                "users" => "Lakók kezelése",
                "rooms" => "Szobák állapota",
                "events" => "Eseménynaptár",
                "settings" => "Beállítások",
                _ => "KoliPro Admin"
            };
        }
    }
}

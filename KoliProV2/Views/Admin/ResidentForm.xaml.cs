using KoliProV2.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Storage.Pickers;


namespace KoliProV2.Views.Admin
{
    public sealed partial class ResidentForm : UserControl, IValidatableForm
    {
        public string? SelectedPhotoPath { get; private set; }
        public ResidentForm()
        {
            InitializeComponent();
        }

        private async void SelectPhotoButton_Click(object sender, RoutedEventArgs e)
        {
            var picker = new FileOpenPicker();

            picker.ViewMode = PickerViewMode.Thumbnail;
            picker.SuggestedStartLocation = PickerLocationId.PicturesLibrary;
            picker.FileTypeFilter.Add(".jpg");
            picker.FileTypeFilter.Add(".jpeg");
            picker.FileTypeFilter.Add(".png");

            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(((App)App.Current).MainWindow);
            WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);

            var file = await picker.PickSingleFileAsync();

            if (file != null)
            {
                SelectedPhotoPath = file.Path;

                BitmapImage bitmap = new BitmapImage();
                await bitmap.SetSourceAsync(await file.OpenAsync(Windows.Storage.FileAccessMode.Read));
                PhotoPreview.ProfilePicture = bitmap;
            }
        }

        public bool Validate()
        {
            ErrorBanner.IsOpen = false; 

            var validationService = App.Current.Services.GetService<KoliProV2.Services.IValidationService>();

            if (validationService == null)
            {
                ShowError("BELSŐ HIBA: A ValidationService nincs regisztrálva!");
                return false;
            }

            var result = validationService.ValidateResidentData(
                FullName, NeptunCode, Email, PhoneNumber, RoomNumber, Address);

            if (!result.IsValid)
            {
                ShowError(result.ErrorMessage);
                return false;
            }

            return true; 
        }

        public void Populate(Resident resident)
        {
            NameInput.Text = resident.FullName ?? "";
            NeptunInput.Text = resident.NeptunCode ?? "";
            RoomInput.Text = resident.RoomNumber ?? "";
            PhoneInput.Text = resident.PhoneNumber ?? "";
            EmailInput.Text = resident.Email ?? "";
            AddressInput.Text = resident.Address ?? "";

            if (resident.BirthDate.HasValue)
            {
                BirthDateInput.Date = new DateTimeOffset(resident.BirthDate.Value);
            }

            if (!string.IsNullOrEmpty(resident.PhotoUrl))
            {
                PhotoPreview.ProfilePicture = new BitmapImage(new Uri(resident.PhotoUrl));
            }
        }

        private void ShowError(string message)
        {
            ErrorBanner.Message = message;
            ErrorBanner.IsOpen = true;
        }


        public string FullName => NameInput.Text;
        public string NeptunCode => NeptunInput.Text;
        public string RoomNumber => RoomInput.Text;
        public string PhoneNumber => PhoneInput.Text;
        public string Email => EmailInput.Text;

        public string Address => AddressInput.Text;
        public DateTime? BirthDate => BirthDateInput.Date?.DateTime;
        
        
    }
}

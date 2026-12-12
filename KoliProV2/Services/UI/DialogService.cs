using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace KoliProV2.Services
{
    public class DialogService : IDialogService
    {
        public static XamlRoot? MainXamlRoot { get; set; }

        public async Task<ContentDialogResult> ShowAsync(string title, object content, string primaryButtonText)
        {
            if (MainXamlRoot == null) return ContentDialogResult.None;

            if (Windows.Storage.ApplicationData.Current.LocalSettings.Values.TryGetValue("PlayWarningSounds", out var playSounds) && (bool)playSounds)
            {
                if (title.Contains("Hiba", StringComparison.OrdinalIgnoreCase) ||
                    title.Contains("Figyelem", StringComparison.OrdinalIgnoreCase))
                {
                    System.Media.SystemSounds.Exclamation.Play();
                }
                else
                {
                    System.Media.SystemSounds.Asterisk.Play(); 
                }
            }

            var dialog = new ContentDialog
            {
                Title = title,
                Content = content,
                PrimaryButtonText = primaryButtonText,
                CloseButtonText = "Mégse",
                XamlRoot = MainXamlRoot,
                DefaultButton = ContentDialogButton.Primary
            };

            dialog.PrimaryButtonClick += (sender, args) =>
            {
                if (content is KoliProV2.Models.IValidatableForm validatableForm)
                {
                    if (!validatableForm.Validate())
                    {
                        args.Cancel = true;

                    }
                }
            };

            return await dialog.ShowAsync();
        }

        public async Task<bool> ShowConfirmationAsync(string title, string message)
        {
            if (MainXamlRoot == null) return false;

            if (Windows.Storage.ApplicationData.Current.LocalSettings.Values.TryGetValue("PlayWarningSounds", out var playSounds) && (bool)playSounds)
            {
                System.Media.SystemSounds.Question.Play();
            }


            var dialog = new ContentDialog
            {
                Title = title,
                Content = message,
                PrimaryButtonText = "Igen",
                CloseButtonText = "Mégse",
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = MainXamlRoot
            };

            var result = await dialog.ShowAsync();

            return result == ContentDialogResult.Primary;
        }
    }
}
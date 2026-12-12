using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KoliProV2.Services
{
    public interface IDialogService
    {
        Task<ContentDialogResult> ShowAsync(string title, object content, string primaryButtonText);
        Task<bool> ShowConfirmationAsync(string title, string message);
    }
}

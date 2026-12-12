using KoliProV2.ViewModels.Admin;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;

namespace KoliProV2.Views.Admin
{
    public sealed partial class FinancePage : Page
    {
        public FinanceViewModel ViewModel { get; }
        public FinancePage()
        {
            this.InitializeComponent();

            ViewModel = App.Current.Services.GetService<FinanceViewModel>();
        }
    }
}
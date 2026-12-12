using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using KoliProV2.ViewModels.Concierge;


namespace KoliProV2.Views.Concierge
{
    public sealed partial class IssueReportPage : Page
    {
        public IssueReportViewModel ViewModel { get; }

        public IssueReportPage()
        {
            this.InitializeComponent();

            if (Application.Current is App app && app.Services != null)
            {
                ViewModel = app.Services.GetService(typeof(IssueReportViewModel)) as IssueReportViewModel;
            }
        }
        private void IssuesGrid_RightTapped(object sender, Microsoft.UI.Xaml.Input.RightTappedRoutedEventArgs e)
        {
            var clickedElement = e.OriginalSource as FrameworkElement;

            if (clickedElement?.DataContext is KoliProV2.Models.IssueReport clickedIssue)
            {
                IssuesGrid.SelectedItem = clickedIssue;
            }
        }
    }
}

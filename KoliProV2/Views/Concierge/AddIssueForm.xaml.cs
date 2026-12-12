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

namespace KoliProV2.Views.Concierge
{
    public sealed partial class AddIssueForm : UserControl
    {
        public string ReporterName => ReporterNameTextBox.Text?.Trim();
        public string Location => LocationTextBox.Text?.Trim();
        public string Description => DescriptionTextBox.Text?.Trim();

        public AddIssueForm()
        {
            this.InitializeComponent();
        }
    }
}

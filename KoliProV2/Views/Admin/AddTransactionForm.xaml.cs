using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Collections.Generic;
using System.Linq;
using KoliProV2.Models;

namespace KoliProV2.Views.Admin
{
    public sealed partial class AddTransactionForm : UserControl
    {
        public bool IsIncome { get; }
        public Resident SelectedResident => ResidentComboBox.SelectedItem as Resident;
        public long TransactionAmount => (long)(AmountBox.Value is double d && !double.IsNaN(d) ? d : 0);
        public string TransactionCategory => CategoryBox.Text?.Trim();
        public string TransactionDescription => DescriptionBox.Text?.Trim();

        public AddTransactionForm(bool isIncome, IEnumerable<Resident> residents)
        {
            this.InitializeComponent();
            IsIncome = isIncome;

            if (isIncome)
            {
   
                ResidentComboBox.Visibility = Visibility.Visible;
                ResidentComboBox.ItemsSource = residents.OrderBy(r => r.FullName).ToList();

                CategoryBox.Visibility = Visibility.Collapsed;
                CategoryBox.Text = "Kollégiumi díj";

                AmountBox.Value = 10000; 
                DescriptionBox.Text = $"{System.DateTime.Now.Year}. {System.DateTime.Now.ToString("MMMM")} havi díj";
            }
            else
            {
                ResidentComboBox.Visibility = Visibility.Collapsed;
                CategoryBox.Visibility = Visibility.Visible;
                AmountBox.Value = double.NaN;
            }
        }
    }
}
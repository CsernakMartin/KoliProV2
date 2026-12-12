using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using KoliProV2.Models;

namespace KoliProV2.Views.Concierge
{
    public sealed partial class GuestVisitForm : UserControl
    {

        private List<Resident> _allResidents = new();
        private Resident _selectedHost;

        public string GuestName => GuestNameTextBox.Text?.Trim();
        public string IdCardNumber => IdCardTextBox.Text?.Trim();

        public Resident SelectedHost => _selectedHost;

        public GuestVisitForm()
        {
            this.InitializeComponent();
        }

        public void SetResidents(IEnumerable<Resident> residents)
        {
            _allResidents = residents.OrderBy(r => r.FullName).ToList();
        }

        private void HostAutoSuggestBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
        {
            if (args.Reason == AutoSuggestionBoxTextChangeReason.UserInput)
            {
                var query = sender.Text.ToLower().Trim();

                if (string.IsNullOrWhiteSpace(query))
                {
                    sender.ItemsSource = null;
                    _selectedHost = null;
                    return;
                }

                var suggestions = _allResidents.Where(r =>
                    r.FullName.ToLower().Contains(query) ||
                    r.RoomNumber.ToLower().Contains(query)).ToList();

                if (suggestions.Count == 0)
                {
                    sender.ItemsSource = null;
                }
                else
                {
                    sender.ItemsSource = suggestions.Cast<object>().ToList();
                }
            }
        }

        private void HostAutoSuggestBox_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
        {
            var selectedResident = args.SelectedItem as Resident;

            if (selectedResident != null)
            {
                _selectedHost = selectedResident;
                sender.Text = selectedResident.FullName;
            }
        }

        public void Populate(GuestVisit visit)
        {
            if (visit.Guest != null)
            {
                GuestNameTextBox.Text = visit.Guest.FullName;
                IdCardTextBox.Text = visit.Guest.IdCardNumber;
            }

            if (visit.Host != null)
            {
                _selectedHost = _allResidents.FirstOrDefault(r => r.Id == visit.HostResidentId);
                HostAutoSuggestBox.Text = _selectedHost?.FullName;
            }
        }
    }
}
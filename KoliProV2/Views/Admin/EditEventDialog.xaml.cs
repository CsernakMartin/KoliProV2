using Microsoft.UI.Xaml.Controls;
using System;
using System.Linq;
using KoliProV2.Models;

namespace KoliProV2.Views.Admin
{
    public sealed partial class EditEventDialog : ContentDialog
    {
        public CalendarEvent EditingEvent { get; private set; }

        public EditEventDialog(CalendarEvent eventToEdit)
        {
            this.InitializeComponent();
            EditingEvent = eventToEdit;

            TitleTextBox.Text = eventToEdit.Title;
            EventDatePicker.Date = eventToEdit.StartTime;
            StartTimePicker.Time = eventToEdit.StartTime.TimeOfDay;
            EndTimePicker.Time = eventToEdit.EndTime.TimeOfDay;

            var item = ColorComboBox.Items.Cast<ComboBoxItem>().FirstOrDefault(x => x.Tag.ToString() == eventToEdit.Color);
            if (item != null) ColorComboBox.SelectedItem = item;
        }

        public bool ApplyChanges()
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text)) return false;

            var date = EventDatePicker.Date.DateTime;
            var startTime = StartTimePicker.Time;
            var endTime = EndTimePicker.Time;

            var fullStartDateTime = new DateTime(date.Year, date.Month, date.Day, startTime.Hours, startTime.Minutes, 0);
            var fullEndDateTime = new DateTime(date.Year, date.Month, date.Day, endTime.Hours, endTime.Minutes, 0);

            if (fullEndDateTime <= fullStartDateTime) return false;

            EditingEvent.Title = TitleTextBox.Text;
            EditingEvent.StartTime = fullStartDateTime;
            EditingEvent.EndTime = fullEndDateTime;
            EditingEvent.Color = (ColorComboBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "#0078D7";

            return true;
        }
    }
}
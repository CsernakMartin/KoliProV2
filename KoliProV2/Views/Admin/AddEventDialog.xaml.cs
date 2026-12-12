using Microsoft.UI.Xaml.Controls;
using System;
using KoliProV2.Models;

namespace KoliProV2.Views.Admin
{
    public sealed partial class AddEventDialog : ContentDialog
    {
        public CalendarEvent ResultEvent { get; private set; }

        public AddEventDialog()
        {
            this.InitializeComponent();
            EventDatePicker.Date = DateTimeOffset.Now;
            StartTimePicker.Time = DateTimeOffset.Now.TimeOfDay;
            EndTimePicker.Time = DateTimeOffset.Now.TimeOfDay.Add(TimeSpan.FromHours(1));
        }


        public bool ValidateAndBuildResult()
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
                return false;

            var date = EventDatePicker.Date.DateTime;
            var startTime = StartTimePicker.Time;
            var endTime = EndTimePicker.Time;

            var fullStartDateTime = new DateTime(date.Year, date.Month, date.Day, startTime.Hours, startTime.Minutes, 0);
            var fullEndDateTime = new DateTime(date.Year, date.Month, date.Day, endTime.Hours, endTime.Minutes, 0);

            if (fullEndDateTime <= fullStartDateTime)
                return false;

            string selectedColor = (ColorComboBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "#0078D7";

            ResultEvent = new CalendarEvent
            {
                Title = TitleTextBox.Text,
                StartTime = fullStartDateTime,
                EndTime = fullEndDateTime,
                Color = selectedColor
            };

            return true;
        }
    }
}
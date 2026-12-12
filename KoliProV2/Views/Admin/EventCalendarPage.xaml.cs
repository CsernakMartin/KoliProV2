using KoliProV2.ViewModels.Admin;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Web.WebView2.Core;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace KoliProV2.Views.Admin
{
    public sealed partial class EventCalendarPage : Page
    {
        public EventCalendarViewModel ViewModel { get; }

        public EventCalendarPage()
        {
            this.InitializeComponent();
            this.ViewModel = App.Current.Services.GetService<EventCalendarViewModel>();
            this.DataContext = ViewModel;

            ViewModel.EventsRefreshed += ViewModel_EventsRefreshed;

            LoadCalendarHtml();
        }

        private async void LoadCalendarHtml()
        {
            string htmlTemplate = @"
                <!DOCTYPE html>
                <html lang='hu'>
                <head>
                    <meta charset='utf-8' />
                    <script src='https://cdn.jsdelivr.net/npm/fullcalendar@6.1.11/index.global.min.js'></script>
                    <style>
                        body { margin: 0; padding: 10px; font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; background-color: transparent;}
                        #calendar { height: 95vh; background-color: #ffffff; padding: 15px; border-radius: 10px; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }
                        .fc-toolbar-title { font-size: 1.2em !important; font-weight: bold; }
                        .fc-event { cursor: pointer; border: none; border-radius: 4px; padding: 2px;}
                    </style>
                    <script>
                        var calendar;
                        document.addEventListener('DOMContentLoaded', function() {
                            var calendarEl = document.getElementById('calendar');
                            calendar = new FullCalendar.Calendar(calendarEl, {
                                initialView: 'timeGridWeek',
                                locale: 'hu',
                                headerToolbar: {
                                    left: 'prev,next today',
                                    center: 'title',
                                    right: 'dayGridMonth,timeGridWeek,timeGridDay'
                                },
                                slotMinTime: '06:00:00',
                                allDaySlot: false,
                                events: [],
                                eventClick: function(info) {
                                    info.jsEvent.preventDefault(); 
                
                                    window.chrome.webview.postMessage(info.event.id);
                                }
                            });
                            calendar.render();
                        });

                        function loadEventsFromCSharp(jsonString) {
                            var newEvents = JSON.parse(jsonString);
                            calendar.removeAllEvents();
                            newEvents.forEach(function(evt) {
                                calendar.addEvent(evt);
                            });
                        }
                    </script>
                </head>
                <body>
                    <div id='calendar'></div>
                </body>
                </html>";
            await CalendarWebView.EnsureCoreWebView2Async();
            CalendarWebView.NavigateToString(htmlTemplate);
        }

        private async void CalendarWebView_NavigationCompleted(WebView2 sender, CoreWebView2NavigationCompletedEventArgs args)
        {
            if (args.IsSuccess)
            {

                await ViewModel.LoadCalendarDataAsync();
            }
        }

        private async void ViewModel_EventsRefreshed(object sender, EventArgs e)
        {

            string safeJson = ViewModel.JsonEventsString.Replace("'", "\\'").Replace("\"", "\\\"");
            string script = $"loadEventsFromCSharp('{safeJson}');";
            await CalendarWebView.ExecuteScriptAsync(script);
        }

        private async void AddEvent_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddEventDialog
            {
                XamlRoot = this.XamlRoot 
            };

            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary)
            {
                if (dialog.ValidateAndBuildResult())
                {

                    await ViewModel.SaveNewEventAsync(dialog.ResultEvent);
                }

            }
        }
        private async void CalendarWebView_WebMessageReceived(WebView2 sender, Microsoft.Web.WebView2.Core.CoreWebView2WebMessageReceivedEventArgs args)
        {
            string clickedEventId = args.TryGetWebMessageAsString().Replace("\"", "");


            var eventToEdit = ViewModel.CurrentEvents.FirstOrDefault(e => e.Id.ToString() == clickedEventId);

            if (eventToEdit == null) return;

     
            var dialog = new EditEventDialog(eventToEdit)
            {
                XamlRoot = this.XamlRoot
            };

            var result = await dialog.ShowAsync();

           
            if (result == ContentDialogResult.Primary)
            {
                if (dialog.ApplyChanges())
                {
                    await ViewModel.UpdateEventAsync(dialog.EditingEvent);
                }
            }
            else if (result == ContentDialogResult.Secondary)
            {
                await ViewModel.DeleteEventAsync(dialog.EditingEvent);
            }
        }
    }
}
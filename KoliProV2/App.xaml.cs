using CommunityToolkit.Mvvm.DependencyInjection;
using KoliProV2.Services;
using KoliProV2.Services.Data;
using KoliProV2.ViewModels;
using KoliProV2.ViewModels.Admin;
using KoliProV2.ViewModels.Auth;
using KoliProV2.ViewModels.Auth.Login;
using KoliProV2.ViewModels.Concierge;
using KoliProV2.Views.Auth.Login;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.Foundation;
using Windows.Foundation.Collections;

namespace KoliProV2
{
    public partial class App : Application
    {
        public Window MainWindow { get; private set; }
        public IServiceProvider Services { get; private set; }
        public static new App Current => (App)Application.Current;

        public ResourceDictionary HighContrastDict { get; private set; }

        public App()
        {
            InitializeComponent();
            Services = ConfigureServices();

            this.UnhandledException += App_UnhandledException;
            TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
        }

        private static IServiceProvider? ConfigureServices()
        {
            var services = new ServiceCollection();

            services.AddSingleton<IAuthService, AuthService>();
            services.AddSingleton<IDialogService, DialogService>();
            services.AddSingleton<IStorageService, StorageService>();
            services.AddSingleton<ISecretStorageService, SecretStorageService>();
            services.AddSingleton<ILoggingService, FileLoggingService>();
            services.AddSingleton<IExceptionHandler, ExceptionHandlerService>();
            services.AddSingleton<IValidationService, ValidationService>();
            services.AddSingleton<IImageProcessorService, ImageProcessorService>();
            services.AddSingleton<IExcelExportService, ExcelExportService>();
            services.AddSingleton<IResidentService, ResidentService>();
            services.AddSingleton<IRoomService, RoomService>();
            services.AddSingleton<IGuestService, GuestService>();
            services.AddSingleton<IIssueService, IssueService>();
            services.AddSingleton<IKeyService, KeyService>();
            services.AddSingleton<ICalendarService, CalendarService>();

            services.AddTransient<LoginViewModel>();
            services.AddTransient<AdminShellViewModel>();
            services.AddTransient<DashboardViewModel>();
            services.AddTransient<ResidentsViewModel>();
            services.AddTransient<FloorPlanViewModel>();
            services.AddTransient<GuestBookViewModel>();
            services.AddTransient<IssueReportViewModel>();
            services.AddTransient<RoomOccupancyViewModel>();
            services.AddTransient<ActivityLogViewModel>();
            services.AddTransient<SettingsViewModel>();
            services.AddTransient<EventCalendarViewModel>();
            services.AddTransient<ElectronicDevicesViewModel>();
            services.AddTransient<FinanceViewModel>();

            return services.BuildServiceProvider();
        }

        protected override async void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            MainWindow = new MainWindow();

            IntPtr hWnd = WinRT.Interop.WindowNative.GetWindowHandle(MainWindow);
            WindowId windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hWnd);
            AppWindow appWindow = AppWindow.GetFromWindowId(windowId);

            appWindow.Title = "KoliPro V2";

            if (appWindow.Presenter is OverlappedPresenter presentor)
            {
                presentor.Maximize();
            }

            Frame rootFrame = new Frame();
            var settings = Windows.Storage.ApplicationData.Current.LocalSettings.Values;

            if (settings.TryGetValue("AppTheme", out var savedTheme))
            {
                rootFrame.RequestedTheme = (int)savedTheme switch
                {
                    1 => ElementTheme.Light,
                    2 => ElementTheme.Dark,
                    _ => ElementTheme.Default,
                };
            }

            double targetFontSize = 14.0;
            if (settings.TryGetValue("FontSizeScale", out var savedFontSize))
            {
                targetFontSize = Convert.ToDouble(savedFontSize);
            }

            double scale = targetFontSize / 14.0;

            Application.Current.Resources["CaptionTextBlockFontSize"] = 12.0 * scale;
            Application.Current.Resources["BodyTextBlockFontSize"] = 14.0 * scale;
            Application.Current.Resources["BodyStrongTextBlockFontSize"] = 14.0 * scale;
            Application.Current.Resources["SubtitleTextBlockFontSize"] = 20.0 * scale;
            Application.Current.Resources["TitleTextBlockFontSize"] = 28.0 * scale;
            Application.Current.Resources["ControlContentThemeFontSize"] = 14.0 * scale;

            rootFrame.FontSize = targetFontSize;

            if (settings.TryGetValue("IsCompactMode", out var isCompact) && (bool)isCompact)
            {
                Application.Current.Resources["ListViewItemMinHeight"] = 24.0;
            }
            else
            {
                Application.Current.Resources["ListViewItemMinHeight"] = 40.0;
            }

            MainWindow.Content = rootFrame;

            // Validate Supabase configuration at startup
            var envKey = Environment.GetEnvironmentVariable("KOLIPRO_SUPABASE_KEY");
            var supabaseKey = envKey ?? (settings.ContainsKey("SupabaseKey") ? settings["SupabaseKey"] as string : null);

            if (string.IsNullOrEmpty(supabaseKey))
            {
                // Try to read encrypted stored key, then fall back to showing Settings so user can enter key
                var logger = Services?.GetService(typeof(ILoggingService)) as ILoggingService;
                var secretService = Services?.GetService(typeof(ISecretStorageService)) as ISecretStorageService;
                string? storedKey = null;

                if (secretService != null)
                {
                    try
                    {
                        storedKey = await secretService.RetrieveSupabaseKeyAsync();
                    }
                    catch (Exception ex)
                    {
                        _ = logger?.LogErrorAsync("Failed reading stored Supabase key", ex);
                    }
                }

                if (!string.IsNullOrEmpty(storedKey))
                {
                    supabaseKey = storedKey;
                }
                else
                {
                    _ = (Services?.GetService(typeof(ILoggingService)) as ILoggingService)?.LogErrorAsync("Supabase key not configured at startup.");

                    // Navigate to the XAML-based SupabaseSetupPage so user can enter the Supabase key
                    MainWindow?.DispatcherQueue?.TryEnqueue(() => rootFrame.Navigate(typeof(KoliProV2.Views.Setup.SupabaseSetupPage)));
                    MainWindow.Activate();
                    return;
                }
            }

            rootFrame.Navigate(typeof(KoliProV2.Views.Auth.Login.LoginPage));
            MainWindow.Activate();
        }

        private void App_UnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
        {
            e.Handled = true;
            ShowCrashPage(e.Exception);
        }

        private void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
        {
            e.SetObserved();

            MainWindow?.DispatcherQueue?.TryEnqueue(() =>
            {
                ShowCrashPage(e.Exception);
            });
        }

        private void ShowCrashPage(Exception ex)
        {
            try
            {
                string fullError = $"Hibaüzenet: {ex.Message}\n\nNyomvonal (Stack Trace):\n{ex.StackTrace}";

                if (MainWindow?.Content is Frame rootFrame)
                {
                    rootFrame.BackStack.Clear();
                    // Log the crash and navigate to the error page
                    var logger = Services?.GetService(typeof(ILoggingService)) as ILoggingService;
                    _ = logger?.LogErrorAsync("Unhandled exception", ex);

                    rootFrame.Navigate(typeof(KoliProV2.Views.Common.ErrorPage), fullError);
                }
            }
            catch
            {
                // Fallback: try to close the main window gracefully
                try
                {
                    MainWindow?.DispatcherQueue?.TryEnqueue(() => MainWindow?.Close());
                }
                catch
                {
                    // best-effort only
                }
            }
        }

        public void ToggleHighContrastMode(bool enable)
        {
            if (enable && HighContrastDict == null)
            {
                HighContrastDict = new ResourceDictionary { Source = new Uri("ms-appx:///Styles/HighContrastTheme.xaml") };
                App.Current.Resources.MergedDictionaries.Add(HighContrastDict);
            }
            else if (!enable && HighContrastDict != null)
            {
                App.Current.Resources.MergedDictionaries.Remove(HighContrastDict);
                HighContrastDict = null;
            }
        }
    }
}
using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Windows.Storage;

namespace KoliProV2.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _developerName = "Csernák Martin";

        [ObservableProperty]
        private string _appVersion = "KoliPro V2.0";


        private int _themeIndex;
        public int ThemeIndex
        {
            get => _themeIndex;
            set
            {
                if (SetProperty(ref _themeIndex, value))
                    ApplicationData.Current.LocalSettings.Values["AppTheme"] = value;
            }
        }

        private int _fontSizeScale;
        public int FontSizeScale
        {
            get => _fontSizeScale;
            set
            {
                if (SetProperty(ref _fontSizeScale, value))
                    ApplicationData.Current.LocalSettings.Values["FontSizeScale"] = value;
            }
        }

        private bool _isCompactMode;
        public bool IsCompactMode
        {
            get => _isCompactMode;
            set
            {
                if (SetProperty(ref _isCompactMode, value))
                    ApplicationData.Current.LocalSettings.Values["IsCompactMode"] = value;
            }
        }

        private int _autoLogoutIndex;
        public int AutoLogoutIndex
        {
            get => _autoLogoutIndex;
            set
            {
                if (SetProperty(ref _autoLogoutIndex, value))
                    ApplicationData.Current.LocalSettings.Values["AutoLogoutIndex"] = value;
            }
        }

        private bool _playWarningSounds;
        public bool PlayWarningSounds
        {
            get => _playWarningSounds;
            set
            {
                if (SetProperty(ref _playWarningSounds, value))
                    ApplicationData.Current.LocalSettings.Values["PlayWarningSounds"] = value;
            }
        }

        public SettingsViewModel()
        {

            _themeIndex = GetSavedSetting("AppTheme", 0);
            _fontSizeScale = GetSavedSetting("FontSizeScale", 14); 
            _isCompactMode = GetSavedSetting("IsCompactMode", false);
            _autoLogoutIndex = GetSavedSetting("AutoLogoutIndex", 0);
            _playWarningSounds = GetSavedSetting("PlayWarningSounds", true);
        }

        private T GetSavedSetting<T>(string key, T defaultValue)
        {
            if (ApplicationData.Current.LocalSettings.Values.TryGetValue(key, out var value))
            {
                return (T)value;
            }
            return defaultValue;
        }
    }
}
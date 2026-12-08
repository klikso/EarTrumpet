using System;
using System.ComponentModel;

namespace EarTrumpet.UI.Helpers
{
    // Fork addition: static, bindable copies of the display settings so XAML can bind to them
    // with {Binding Path=(helpers:FlyoutPrefs.HideSystemSounds)} and update live when they change.
    public static class FlyoutPrefs
    {
        public static event EventHandler<PropertyChangedEventArgs> StaticPropertyChanged;

        private static bool s_hideSystemSounds = true;
        private static bool s_showAppNames = true;

        public static bool HideSystemSounds
        {
            get => s_hideSystemSounds;
            private set { s_hideSystemSounds = value; Raise(nameof(HideSystemSounds)); }
        }

        public static bool ShowAppNames
        {
            get => s_showAppNames;
            private set { s_showAppNames = value; Raise(nameof(ShowAppNames)); }
        }

        public static void Refresh(AppSettings settings)
        {
            HideSystemSounds = settings.HideSystemSounds;
            ShowAppNames = settings.ShowAppNames;
        }

        private static void Raise(string name) =>
            StaticPropertyChanged?.Invoke(null, new PropertyChangedEventArgs(name));
    }
}

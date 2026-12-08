using System.Collections.ObjectModel;
using System.Linq;

namespace EarTrumpet.UI.ViewModels
{
    // Fork addition: "Devices and apps" settings page - choose which playback devices
    // appear in the flyout, and tidy up the app list.
    public class EarTrumpetDevicesSettingsPageViewModel : SettingsPageViewModel
    {
        public class DeviceToggle : BindableBase
        {
            private readonly AppSettings _settings;

            public DeviceToggle(AppSettings settings, string id, string name)
            {
                _settings = settings;
                Id = id;
                Name = name;
            }

            public string Id { get; }
            public string Name { get; }

            public bool IsShown
            {
                get => !_settings.IsDeviceHidden(Id);
                set
                {
                    _settings.SetDeviceHidden(Id, !value);
                    RaisePropertyChanged(nameof(IsShown));
                }
            }
        }

        public ObservableCollection<DeviceToggle> Devices { get; } = new ObservableCollection<DeviceToggle>();

        public bool HideSystemSounds
        {
            get => _settings.HideSystemSounds;
            set => _settings.HideSystemSounds = value;
        }

        public bool ShowAppNames
        {
            get => _settings.ShowAppNames;
            set => _settings.ShowAppNames = value;
        }

        private readonly AppSettings _settings;
        private readonly DeviceCollectionViewModel _devices;

        public EarTrumpetDevicesSettingsPageViewModel(AppSettings settings, DeviceCollectionViewModel devices) : base(null)
        {
            _settings = settings;
            _devices = devices;
            Title = "Devices and apps";
            Glyph = "\xE7F5";

            _devices.AllDevices.CollectionChanged += (_, __) => Rebuild();
            Rebuild();
        }

        private void Rebuild()
        {
            Devices.Clear();
            foreach (var device in _devices.AllDevices.OrderBy(d => d.DisplayName))
            {
                Devices.Add(new DeviceToggle(_settings, device.Id, device.DisplayName));
            }
        }
    }
}

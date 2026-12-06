using TechStationIMS.WPF.Core;

namespace TechStationIMS.WPF.MVVM.Model
{
    public class Storage_zone : ObservableObject
    {
        public string Zone_code { get; set; }
        public string Zone_name { get; set; }
        public string Categories { get; set; }
        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                _isSelected = value;
                OnPropertyChanged(nameof(IsSelected));
            }
        }

        public Storage_zone(string zone_code, string zone_name)
        {
            Zone_code = zone_code;
            Zone_name = zone_name;
            _isSelected = false;
            Categories = string.Empty;
        }

        public Storage_zone(string zone_code, string zone_name, string categories)
        {
            Zone_code = zone_code;
            Zone_name = zone_name;
            _isSelected = false;
            Categories = categories;
        }

        public override string ToString()
        {
            return Zone_name;
        }
    }
}

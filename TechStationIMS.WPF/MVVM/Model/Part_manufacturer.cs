using TechStationIMS.WPF.Core;

namespace TechStationIMS.WPF.MVVM.Model
{
    public class Part_manufacturer : ObservableObject
    {
        public string Manufacturer_code { get; set; }
        public string Manufacturer_name { get; set; }
        public string Country { get; set; }
        public string Website { get; set; }
        public string Email { get; set; }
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

        public Part_manufacturer(string manufacturer_code, string manufacturer_name, string country, string website, string email)
        {
            Manufacturer_code = manufacturer_code;
            Manufacturer_name = manufacturer_name;
            Country = country;
            Website = website;
            Email = email;
            _isSelected = false;
        }

        public override string ToString()
        {
            return Manufacturer_name;
        }
    }
}

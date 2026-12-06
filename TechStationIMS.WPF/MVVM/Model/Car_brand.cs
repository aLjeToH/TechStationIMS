using TechStationIMS.WPF.Core;

namespace TechStationIMS.WPF.MVVM.Model
{
    public class Car_brand : ObservableObject
    {
        public string Brand_code { get; set; }
        public string Brand_name { get; set; }
        public string Country { get; set; }
        public string Website { get; set; }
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

        public Car_brand(string brand_code, string brand_name, string country, string website)
        {
            Brand_code = brand_code;
            Brand_name = brand_name;
            Country = country;
            Website = website;
            _isSelected = false;
        }

        public override string ToString()
        {
            return Brand_name;
        }
    }
}

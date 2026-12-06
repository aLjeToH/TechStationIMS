using TechStationIMS.WPF.Core;

namespace TechStationIMS.WPF.MVVM.Model
{
    public class Part_category : ObservableObject
    {
        public string Category_code { get; set; }
        public string Category_name { get; set; }
        public string Zone_name { get; set; }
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

        public Part_category(string category_code, string category_name, string zone_name)
        {
            Category_code = category_code;
            Category_name = category_name;
            Zone_name = zone_name;
            _isSelected = false;
        }

        public override string ToString()
        {
            return Category_name;
        }
    }
}

using TechStationIMS.WPF.Core;

namespace TechStationIMS.WPF.MVVM.Model
{
    public class Supplier : ObservableObject
    {
        public string Supplier_code { get; set; }
        public string Supplier_name { get; set; }
        public string Supplier_phone_number { get; set; }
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

        public Supplier(string supplier_code, string supplier_name, string supplier_phone_number)
        {
            Supplier_code = supplier_code;
            Supplier_name = supplier_name;
            Supplier_phone_number = supplier_phone_number;
            _isSelected = false;
        }

        public override string ToString()
        {
            return Supplier_name;
        }
    }
}

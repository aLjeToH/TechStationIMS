using TechStationIMS.WPF.Core;

namespace TechStationIMS.WPF.MVVM.Model
{
    public class Part_batch : ObservableObject
    {
        public string Batch_code { get; set; }
        public string Part_code { get; set; }
        public string SKU_code { get; set; }
        public string Part_name { get; set; }
        public string Category_name { get; set; }
        public string Invoice_code { get; set; }
        public DateTime Delivery_date { get; set; }
        public int Current_batch_quantity { get; set; }
        public int Arrival_quantity { get; set; }
        public int Unallocated_batch_quantity { get; set; }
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

        public Part_batch(string batch_code,
                          string part_code,
                          string sku_code,
                          string part_name,
                          string category_name,
                          string invoice_code,
                          DateTime delivery_date,
                          int current_batch_quantity,
                          int arrival_quantity,
                          int unallocated_batch_quantity)
        {
            Batch_code = batch_code;
            Part_code = part_code;
            SKU_code = sku_code;
            Part_name = part_name;
            Category_name = category_name;
            Invoice_code = invoice_code;
            Delivery_date = delivery_date;
            Current_batch_quantity = current_batch_quantity;
            Arrival_quantity = arrival_quantity;
            Unallocated_batch_quantity = unallocated_batch_quantity;
            IsSelected = false;
        }
    }
}

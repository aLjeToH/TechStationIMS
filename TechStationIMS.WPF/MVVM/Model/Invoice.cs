using System.Collections.ObjectModel;

namespace TechStationIMS.WPF.MVVM.Model
{
    public class Invoice
    {
        public string Invoice_code { get; set; }
        public DateTime Delivery_date { get; set; }
        public string Supplier_name { get; set; }
        public ObservableCollection<Invoice_line> Lines { get; set; }

        public Invoice(string invoice_code, DateTime delivery_date, string supplier_name, ObservableCollection<Invoice_line> lines)
        {
            Invoice_code = invoice_code;
            Delivery_date = delivery_date;
            Supplier_name = supplier_name;
            Lines = lines;
        }
    }
}

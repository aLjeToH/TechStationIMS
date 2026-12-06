namespace TechStationIMS.WPF.MVVM.Model
{
    public class Invoice_line
    {
        public int Line_number { get; set; }
        public string Invoice_code { get; set; }
        public string Part_code { get; set; }
        public string SKU_code { get; set; }
        public string Part_name { get; set; }
        public int Arrival_quantity { get; set; }
        public double Purchase_price { get; set; }

        public Invoice_line(int line_number, string invoice_code, string part_code, string sku_code, string part_name, int arrival_quantity, double purchase_price)
        {
            Line_number = line_number;
            Invoice_code = invoice_code;
            Part_code = part_code;
            SKU_code = sku_code;
            Part_name = part_name;
            Arrival_quantity = arrival_quantity;
            Purchase_price = purchase_price;
        }
    }
}

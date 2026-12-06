namespace TechStationIMS.WPF.MVVM.Model
{
    public class Stock_balance
    {
        public string Invoice_code { get; set; }
        public string Part_code { get; set; }
        public string SKU_code { get; set; }
        public string Part_name { get; set; }
        public string Batch_code { get; set; }
        public string Zone_code { get; set; }
        public string Cell_code { get; set; }
        public int Batch_cell_quantity { get; set; }
        public DateTime Delivery_date { get; set; }

        public Stock_balance(string invoice_code,
                             string part_code, 
                             string sku_code,
                             string part_name, 
                             string batch_code, 
                             string zone_code, 
                             string cell_code, 
                             int batch_cell_quantity,
                             DateTime delivery_date)
        {
            Invoice_code = invoice_code;
            Part_code = part_code;
            SKU_code = sku_code;
            Part_name = part_name;
            Batch_code = batch_code;
            Zone_code = zone_code;
            Cell_code = cell_code;
            Batch_cell_quantity = batch_cell_quantity;
            Delivery_date = delivery_date;
        }
    }
}

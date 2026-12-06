namespace TechStationIMS.WPF.MVVM.Model
{
    public class Part_storage_stock
    {
        public string SKU_code { get; set; }
        public string Part_name { get; set; }
        public int Total_quantity { get; set; }
        public string Storage_zones_and_cells { get; set; }

        public Part_storage_stock(string sku_code, string part_name, int total_quantity, string storage_zones_and_cells)
        {
            SKU_code = sku_code;
            Part_name = part_name;
            Total_quantity = total_quantity;
            Storage_zones_and_cells = storage_zones_and_cells;
        }
    }
}

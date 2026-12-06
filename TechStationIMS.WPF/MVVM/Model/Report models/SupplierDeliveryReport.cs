namespace TechStationIMS.WPF.MVVM.Model.Report_models
{
    public class SupplierDeliveryReport
    {
        public string SupplierName { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string SKU { get; set; }
        public string PartName { get; set; }
        public int Quantity { get; set; }
    }
}

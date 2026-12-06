namespace TechStationIMS.WPF.MVVM.Model.Report_models
{
    public class PurchaseExpensesReport
    {
        public string SKU { get; set; }
        public string PartName { get; set; }
        public int TotalQuantity { get; set; }
        public decimal TotalCost { get; set; }
    }
}

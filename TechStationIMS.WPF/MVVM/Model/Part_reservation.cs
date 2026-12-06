namespace TechStationIMS.WPF.MVVM.Model
{
    public class Part_reservation
    {
        public string Reservation_code { get; set; }
        public string Mechanic_name { get; set; }
        public string Part_code { get; set; }
        public string SKU_code { get; set; }
        public string Part_name { get; set; }
        public string Batch_code { get; set; }
        public string Zone_code { get; set; }
        public string Cell_code { get; set; }
        public int Reserved_quantity { get; set; }
        public DateTime Reservation_date { get; set; }
        public DateTime Issue_date { get; set; }
        public string Status { get; set; }

        public Part_reservation(string reservation_code,
                                string mechanic_name,
                                string part_code,
                                string sku_code,
                                string part_name,
                                string batch_code,
                                string zone_code,
                                string cell_code,
                                int reserved_quantity,
                                DateTime reservation_date,
                                DateTime issue_date,
                                string status)
        {
            Reservation_code = reservation_code;
            Mechanic_name = mechanic_name;
            Part_code = part_code;
            SKU_code = sku_code;
            Part_name = part_name;
            Batch_code = batch_code;
            Zone_code = zone_code;
            Cell_code = cell_code;
            Reserved_quantity = reserved_quantity;
            Reservation_date = reservation_date;
            Issue_date = issue_date;
            Status = status;
        }
    }
}

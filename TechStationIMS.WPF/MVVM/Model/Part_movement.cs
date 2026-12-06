namespace TechStationIMS.WPF.MVVM.Model
{
    public class Part_movement
    {
        public string Moved_part { get; set; }
        public string From_location { get; set; }
        public string To_location { get; set; }
        public DateTime Movement_date { get; set; }
        public int Moved_quantity { get; set; }
        public string Movement_type { get; set; }

        public Part_movement(string moved_part, string from_location, string to_location, DateTime movement_date, int moved_quantity, string movement_type)
        {
            Moved_part = moved_part;
            From_location = from_location;
            To_location = to_location;
            Movement_date = movement_date;
            Moved_quantity = moved_quantity;
            Movement_type = movement_type;
        }
    }
}

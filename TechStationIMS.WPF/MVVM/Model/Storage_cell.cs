using System.Collections.ObjectModel;
using TechStationIMS.WPF.Core;

namespace TechStationIMS.WPF.MVVM.Model
{
    public class Storage_cell : ObservableObject
    {
        public string Zone_code { get; set; }
        public string Zone_name { get; set; }
        public string Cell_code { get; set; }
        public int Max_capacity { get; set; }
        public int Current_capacity { get; set; }
        public ObservableCollection<Stock_balance> Stock_balances { get; set; }

        public Storage_cell(string zone_code,
                            string zone_name,
                            string cell_code,
                            int max_capacity,
                            int current_capacity,
                            ObservableCollection<Stock_balance> stock_balances)
        {
            Zone_code = zone_code;
            Zone_name = zone_name;
            Cell_code = cell_code;
            Max_capacity = max_capacity;
            Current_capacity = current_capacity;
            Stock_balances = stock_balances;
        }

        public Storage_cell(string zone_code,
                            string cell_code,
                            int max_capacity)
        {
            Zone_code = zone_code;
            Cell_code = cell_code;
            Max_capacity = max_capacity;
            Current_capacity = 0;
        }

        public override string ToString()
        {
            return $"{Cell_code} ({Zone_name})";
        }
    }
}

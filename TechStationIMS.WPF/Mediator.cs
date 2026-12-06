namespace TechStationIMS.WPF
{
    public class Mediator
    {
        private static Mediator _instance;
        public static Mediator Instance => _instance ?? (_instance = new Mediator());

        // Part and stock connection
        public event Action<string>? SelectedPartChanged;
        public event Action<string>? SelectedStockChanged;
        public event Action<string>? PartsTabButtonChanged;
        public event Action<string>? WarehouseTabButtonChanged;
        // Batch and invoice connection
        public event Action<string>? SelectedBatchChanged;
        public event Action<string>? InvoicesTabButtonChanged;
        // public event Action<string>? WarehouseTabButtonChanged;
        // Menu button change
        public event Action<string>? MenuButtonChanged;
        // Menu tabbutton change
        public event Action<string>? WarehouseButtonChanged;
        public event Action<string>? ReservationButtonChanged;
        public event Action<string>? InvoiceButtonChanged;
        public event Action<string>? PartButtonChanged;
        // Update cells after move parts
        public event Action? StorageCellsUpdated;
        // Get user
        public event Action<string>? UserAuthenticated;

        public void NotifyStorageCellsUpdated()
        {
            StorageCellsUpdated?.Invoke();
        }

        // Part and stock connection
        public void ChangeSelectedPart(string selectedValue)
        {
            SelectedPartChanged?.Invoke(selectedValue);
        }

        public void ChangeSelectedPartStock(string selectedValue)
        {
            SelectedStockChanged?.Invoke(selectedValue);
        }

        public void PartsWarehouseChangeTabButton(string partsTabButtonValue, string warehouseTabButtonValue)
        {
            PartsTabButtonChanged?.Invoke(partsTabButtonValue);
            WarehouseTabButtonChanged?.Invoke(warehouseTabButtonValue);
        }

        // Batch and invoice connection
        public void ChangeSelectedPartBatch(string selectedValue)
        {
            SelectedBatchChanged?.Invoke(selectedValue);
        }

        public void InvoicesWarehouseChangeTabButton(string invoicesTabButtonValue, string warehouseTabButtonValue)
        {
            InvoicesTabButtonChanged?.Invoke(invoicesTabButtonValue);
            WarehouseTabButtonChanged?.Invoke(warehouseTabButtonValue);
        }

        // Menu button change
        public void ChangeMenuButton(string buttonValue)
        {
            MenuButtonChanged?.Invoke(buttonValue);
        }

        public void ChangeMenuButtonsAfterExit(string buttonWarehouse, string buttonReservation, string buttonInvoice, string buttonPart)
        {
            WarehouseButtonChanged?.Invoke(buttonWarehouse);
            ReservationButtonChanged?.Invoke(buttonReservation);
            InvoiceButtonChanged?.Invoke(buttonInvoice);
            PartButtonChanged?.Invoke(buttonPart);
        }

        // Get user
        public void NotifyUserAuthenticated(string login)
        {
            UserAuthenticated?.Invoke(login);
        }
    }
}

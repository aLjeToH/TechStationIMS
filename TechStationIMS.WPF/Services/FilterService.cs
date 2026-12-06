using System.Text.RegularExpressions;
using TechStationIMS.WPF.MVVM.Model;

namespace TechStationIMS.WPF.Services
{
    public interface IFilterService
    {
        // Filter by string
        IEnumerable<Part> ApplyPartsFilter(IEnumerable<Part> parts, string filter);
        IEnumerable<Part_manufacturer> ApplyManufacturersFilter(IEnumerable<Part_manufacturer> manufacturers, string filter);
        IEnumerable<Car_brand> ApplyBrandsFilter(IEnumerable<Car_brand> brands, string filter);
        IEnumerable<Part_category> ApplyCategoriesFilter(IEnumerable<Part_category> categories, string filter);
        IEnumerable<Storage_zone> ApplyStorageZonesWithCategoriesFilter(IEnumerable<Storage_zone> zones, string filter);
        IEnumerable<Supplier> ApplySuppliersFilter(IEnumerable<Supplier> suppliers, string filter);
        IEnumerable<Invoice> ApplyInvoicesFilter(IEnumerable<Invoice> invoices, string filter);
        IEnumerable<Part_batch> ApplyBatchesFilter(IEnumerable<Part_batch> batches, string filter);
        IEnumerable<Part_batch> ApplyUnallocatedBatchFilter(IEnumerable<Part_batch> batches, bool filterByNonZero);
        IEnumerable<Part_batch> ApplyCurrentBatchFilter(IEnumerable<Part_batch> batches, bool filterByNonZero);
        IEnumerable<Storage_cell> ApplyCellsFilter(IEnumerable<Storage_cell> cells, string filter);
        IEnumerable<Part_storage_stock> ApplyPartsStorageStockFilter(IEnumerable<Part_storage_stock> parts, string filter);
        IEnumerable<Part_movement> ApplyMovementsFilter(IEnumerable<Part_movement> movements, string filter);
        IEnumerable<Part_reservation> ApplyReservationsFilter(IEnumerable<Part_reservation> reservations, string filter);
        public IEnumerable<Part_reservation> ApplyReservationsByIssueFilter(IEnumerable<Part_reservation> reservations, string filter);
        // Filter by date
        IEnumerable<Part_batch> ApplyBatchesFilter(IEnumerable<Part_batch> batches, DateTime? filter);
        IEnumerable<Part_batch> ApplyBatchesFilter(IEnumerable<Part_batch> batches, DateTime? startDate, DateTime? endDate, bool isStartOnly = false, bool isEndOnly = false);
        IEnumerable<Invoice> ApplyInvoicesFilter(IEnumerable<Invoice> invoices, DateTime? filter);
        IEnumerable<Invoice> ApplyInvoicesFilter(IEnumerable<Invoice> invoices, DateTime? startDate, DateTime? endDate, bool isStartOnly = false, bool isEndOnly = false);
        IEnumerable<Part_movement> ApplyMovementsFilter(IEnumerable<Part_movement> movements, DateTime? filter);
        IEnumerable<Part_movement> ApplyMovementsFilter(IEnumerable<Part_movement> movements, DateTime? startDate, DateTime? endDate, bool isStartOnly = false, bool isEndOnly = false);
        // Filter by class list
        IEnumerable<Part> ApplyPartsFilter(IEnumerable<Part> parts, IEnumerable<Part_category> filter);
        IEnumerable<Part> ApplyPartsFilter(IEnumerable<Part> parts, IEnumerable<Car_brand> filter);
        IEnumerable<Part> ApplyPartsFilter(IEnumerable<Part> parts, IEnumerable<Part_manufacturer> filter);
        IEnumerable<Invoice> ApplyInvoicesFilter(IEnumerable<Invoice> invoices, IEnumerable<Supplier> filter);
        IEnumerable<Part_storage_stock> ApplyPartsStorageStockFilter(IEnumerable<Part_storage_stock> parts, IEnumerable<Storage_zone> filter);
        IEnumerable<Storage_cell> ApplyCellsFilter(IEnumerable<Storage_cell> cells, IEnumerable<Storage_zone> filter);
        IEnumerable<Part_movement> ApplyMovementsByFromZoneFilter(IEnumerable<Part_movement> movements, IEnumerable<Storage_zone> filter);
        IEnumerable<Part_movement> ApplyMovementsByToZoneFilter(IEnumerable<Part_movement> movements, IEnumerable<Storage_zone> filter);
    }

    public class FilterService : IFilterService
    {
        // Filter by string
        public IEnumerable<Part> ApplyPartsFilter(IEnumerable<Part> parts, string filter)
        {
            if (string.IsNullOrWhiteSpace(filter))
                return parts;

            return parts.Where(part =>
                part.SKU_code.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                part.Part_name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                part.Category_name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                part.Part_description.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                part.Brand_name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                part.Manufacturer_name.Contains(filter, StringComparison.OrdinalIgnoreCase)
            );
        }

        public IEnumerable<Part_manufacturer> ApplyManufacturersFilter(IEnumerable<Part_manufacturer> manufacturers, string filter)
        {
            if (string.IsNullOrWhiteSpace(filter))
                return manufacturers;

            return manufacturers.Where(manufacturer =>
                manufacturer.Manufacturer_name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                manufacturer.Country.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                manufacturer.Website.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                manufacturer.Email.Contains(filter, StringComparison.OrdinalIgnoreCase)
            );
        }

        public IEnumerable<Car_brand> ApplyBrandsFilter(IEnumerable<Car_brand> brands, string filter)
        {
            if (string.IsNullOrWhiteSpace(filter))
                return brands;

            return brands.Where(brand =>
                brand.Brand_name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                brand.Country.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                brand.Website.Contains(filter, StringComparison.OrdinalIgnoreCase)
            );
        }

        public IEnumerable<Part_category> ApplyCategoriesFilter(IEnumerable<Part_category> categories, string filter)
        {
            if (string.IsNullOrWhiteSpace(filter))
                return categories;

            return categories.Where(category =>
                category.Category_name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                category.Zone_name.Contains(filter, StringComparison.OrdinalIgnoreCase)
            );
        }

        public IEnumerable<Storage_zone> ApplyStorageZonesWithCategoriesFilter(IEnumerable<Storage_zone> zones, string filter)
        {
            if (string.IsNullOrWhiteSpace(filter))
                return zones;

            return zones.Where(zone =>
                zone.Zone_name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                zone.Categories.Contains(filter, StringComparison.OrdinalIgnoreCase)
            );
        }

        public IEnumerable<Supplier> ApplySuppliersFilter(IEnumerable<Supplier> suppliers, string filter)
        {
            if (string.IsNullOrWhiteSpace(filter))
                return suppliers;

            return suppliers.Where(supplier =>
                supplier.Supplier_name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                supplier.Supplier_phone_number.Contains(filter, StringComparison.OrdinalIgnoreCase)
            );
        }

        public IEnumerable<Invoice> ApplyInvoicesFilter(IEnumerable<Invoice> invoices, string filter)
        {
            if (string.IsNullOrWhiteSpace(filter))
                return invoices;

            return invoices.Where(invoice =>
                invoice.Invoice_code.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                invoice.Supplier_name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                invoice.Delivery_date.ToString("yyyy-MM-dd").Contains(filter, StringComparison.OrdinalIgnoreCase)
            );
        }

        public IEnumerable<Part_batch> ApplyBatchesFilter(IEnumerable<Part_batch> batches, string filter)
        {
            if (string.IsNullOrWhiteSpace(filter))
                return batches;

            return batches.Where(batch =>
                batch.SKU_code.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                batch.Part_name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                batch.Invoice_code.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                batch.Delivery_date.ToString("yyyy-MM-dd").Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                batch.Current_batch_quantity.ToString().Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                batch.Arrival_quantity.ToString().Contains(filter, StringComparison.OrdinalIgnoreCase)
            );
        }

        public IEnumerable<Part_batch> ApplyUnallocatedBatchFilter(IEnumerable<Part_batch> batches, bool filterByNonZero)
        {
            return filterByNonZero
                ? batches.Where(b => b.Unallocated_batch_quantity != 0)
                : batches.Where(b => b.Unallocated_batch_quantity == 0);
        }

        public IEnumerable<Part_batch> ApplyCurrentBatchFilter(IEnumerable<Part_batch> batches, bool filterByNonZero)
        {
            return filterByNonZero
                ? batches.Where(b => b.Current_batch_quantity != 0)
                : batches.Where(b => b.Current_batch_quantity == 0);
        }

        public IEnumerable<Storage_cell> ApplyCellsFilter(IEnumerable<Storage_cell> cells, string filter)
        {
            if (string.IsNullOrWhiteSpace(filter))
                return cells;

            return cells.Where(cell =>
                cell.Cell_code.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                cell.Zone_name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                cell.Max_capacity.ToString().Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                cell.Current_capacity.ToString().Contains(filter, StringComparison.OrdinalIgnoreCase)
            );
        }

        public IEnumerable<Part_storage_stock> ApplyPartsStorageStockFilter(IEnumerable<Part_storage_stock> parts, string filter)
        {
            if (string.IsNullOrWhiteSpace(filter))
                return parts;

            return parts.Where(part =>
                part.SKU_code.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                part.Part_name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                part.Total_quantity.ToString().Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                part.Storage_zones_and_cells.Contains(filter, StringComparison.OrdinalIgnoreCase)
            );
        }

        public IEnumerable<Part_movement> ApplyMovementsFilter(IEnumerable<Part_movement> movements, string filter)
        {
            if (string.IsNullOrWhiteSpace(filter))
                return movements;

            return movements.Where(movement =>
                movement.Moved_part.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                movement.From_location.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                movement.To_location.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                movement.Movement_date.ToString().Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                movement.Moved_quantity.ToString().Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                movement.Movement_type.Contains(filter, StringComparison.OrdinalIgnoreCase)
            );
        }

        public IEnumerable<Part_reservation> ApplyReservationsFilter(IEnumerable<Part_reservation> reservations, string filter)
        {
            if (string.IsNullOrWhiteSpace(filter))
                return reservations;

            return reservations.Where(reservation =>
                reservation.Mechanic_name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                reservation.SKU_code.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                reservation.Part_name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                reservation.Reserved_quantity.ToString().Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                reservation.Reservation_date.ToString().Contains(filter, StringComparison.OrdinalIgnoreCase)
            );
        }

        public IEnumerable<Part_reservation> ApplyReservationsByIssueFilter(IEnumerable<Part_reservation> reservations, string filter)
        {
            if (string.IsNullOrWhiteSpace(filter))
                return reservations;

            return reservations.Where(reservation =>
                reservation.Mechanic_name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                reservation.SKU_code.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                reservation.Part_name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                reservation.Reserved_quantity.ToString().Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                reservation.Issue_date.ToString().Contains(filter, StringComparison.OrdinalIgnoreCase)
            );
        }

        // Filter by date
        public IEnumerable<Part_batch> ApplyBatchesFilter(IEnumerable<Part_batch> batches, DateTime? filter)
        {
            if (filter == null || filter == DateTime.MinValue)
                return batches;

            return batches.Where(batch => batch.Delivery_date.Date == filter.Value.Date);
        }

        public IEnumerable<Part_batch> ApplyBatchesFilter(IEnumerable<Part_batch> batches, DateTime? startDate, DateTime? endDate, bool isStartOnly = false, bool isEndOnly = false)
        {
            if (startDate == null && endDate == null)
                return batches;

            return batches.Where(batch =>
            {
                if (isStartOnly)
                    return batch.Delivery_date.Date >= startDate.Value.Date;

                if (isEndOnly)
                    return batch.Delivery_date.Date <= endDate.Value.Date;

                if (startDate != null && endDate != null)
                    return batch.Delivery_date.Date >= startDate.Value.Date && batch.Delivery_date.Date <= endDate.Value.Date;

                return false;
            });
        }

        public IEnumerable<Invoice> ApplyInvoicesFilter(IEnumerable<Invoice> invoices, DateTime? filter)
        {
            if (filter == null || filter == DateTime.MinValue)
                return invoices;

            return invoices.Where(invoice => invoice.Delivery_date.Date == filter.Value.Date);
        }

        public IEnumerable<Invoice> ApplyInvoicesFilter(IEnumerable<Invoice> invoices, DateTime? startDate, DateTime? endDate, bool isStartOnly = false, bool isEndOnly = false)
        {
            if (startDate == null && endDate == null)
                return invoices;

            return invoices.Where(invoice =>
            {
                if (isStartOnly)
                    return invoice.Delivery_date.Date >= startDate.Value.Date;

                if (isEndOnly)
                    return invoice.Delivery_date.Date <= endDate.Value.Date;

                if (startDate != null && endDate != null)
                    return invoice.Delivery_date.Date >= startDate.Value.Date && invoice.Delivery_date.Date <= endDate.Value.Date;

                return false;
            });
        }

        public IEnumerable<Part_movement> ApplyMovementsFilter(IEnumerable<Part_movement> movements, DateTime? filter)
        {
            if (filter == null || filter == DateTime.MinValue)
                return movements;

            return movements.Where(movement => movement.Movement_date.Date == filter.Value.Date);
        }

        public IEnumerable<Part_movement> ApplyMovementsFilter(IEnumerable<Part_movement> movements, DateTime? startDate, DateTime? endDate, bool isStartOnly = false, bool isEndOnly = false)
        {
            if (startDate == null && endDate == null)
                return movements;

            return movements.Where(movement =>
            {
                if (isStartOnly)
                    return movement.Movement_date.Date >= startDate.Value.Date;

                if (isEndOnly)
                    return movement.Movement_date.Date <= endDate.Value.Date;

                if (startDate != null && endDate != null)
                    return movement.Movement_date.Date >= startDate.Value.Date && movement.Movement_date.Date <= endDate.Value.Date;

                return false;
            });
        }

        // Filter by class list
        public IEnumerable<Part> ApplyPartsFilter(IEnumerable<Part> parts, IEnumerable<Part_category> filter)
        {
            var selectedCategoryNames = new HashSet<string>(
                filter.Where(c => c.IsSelected).Select(c => c.Category_name),
                StringComparer.OrdinalIgnoreCase);

            if (!selectedCategoryNames.Any())
                return parts;

            var filteredParts = parts.Where(part => selectedCategoryNames.Contains(part.Category_name));
            return filteredParts;
        }

        public IEnumerable<Part> ApplyPartsFilter(IEnumerable<Part> parts, IEnumerable<Car_brand> filter)
        {
            var selectedBrandNames = new HashSet<string>(
                filter.Where(c => c.IsSelected).Select(c => c.Brand_name),
                StringComparer.OrdinalIgnoreCase);

            if (!selectedBrandNames.Any())
                return parts;

            var filteredParts = parts.Where(part =>
            {
                var partBrands = part.Brand_name
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(b => b.Trim());

                return partBrands.Any(brand => selectedBrandNames.Contains(brand));
            });

            return filteredParts;
        }

        public IEnumerable<Part> ApplyPartsFilter(IEnumerable<Part> parts, IEnumerable<Part_manufacturer> filter)
        {
            var selectedManufacturerNames = new HashSet<string>(
                filter.Where(c => c.IsSelected).Select(c => c.Manufacturer_name),
                StringComparer.OrdinalIgnoreCase);

            if (!selectedManufacturerNames.Any())
                return parts;

            var filteredParts = parts.Where(part => selectedManufacturerNames.Contains(part.Manufacturer_name));
            return filteredParts;
        }

        public IEnumerable<Invoice> ApplyInvoicesFilter(IEnumerable<Invoice> invoices, IEnumerable<Supplier> filter)
        {
            var selectedSuppliers = new HashSet<string>(
                filter.Where(s => s.IsSelected).Select(s => s.Supplier_name),
                StringComparer.OrdinalIgnoreCase);

            if (!selectedSuppliers.Any())
                return invoices;

            return invoices.Where(invoice => selectedSuppliers.Contains(invoice.Supplier_name));
        }

        public IEnumerable<Part_storage_stock> ApplyPartsStorageStockFilter(IEnumerable<Part_storage_stock> parts, IEnumerable<Storage_zone> filter)
        {
            var selectedStorageNames = new HashSet<string>(
                filter.Where(c => c.IsSelected).Select(c => c.Zone_name),
                StringComparer.OrdinalIgnoreCase);

            if (!selectedStorageNames.Any())
                return parts;

            var filteredParts = parts.Where(part =>
            {
                var zones = part.Storage_zones_and_cells
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(zone =>
                    {
                        var cleanedZone = Regex.Replace(zone, @"\([^)]*\)", "").Trim();
                        return cleanedZone;
                    })
                    .ToList();

                return zones.Any(zone => selectedStorageNames.Any(selectedZone => zone.Contains(selectedZone, StringComparison.OrdinalIgnoreCase)));
            });

            return filteredParts;
        }

        public IEnumerable<Storage_cell> ApplyCellsFilter(IEnumerable<Storage_cell> cells, IEnumerable<Storage_zone> filter)
        {
            var selectedZones = new HashSet<string>(
                filter.Where(s => s.IsSelected).Select(s => s.Zone_name),
                StringComparer.OrdinalIgnoreCase);

            if (!selectedZones.Any())
                return cells;

            return cells.Where(invoice => selectedZones.Contains(invoice.Zone_name));
        }

        public IEnumerable<Part_movement> ApplyMovementsByFromZoneFilter(IEnumerable<Part_movement> movements, IEnumerable<Storage_zone> filter)
        {
            var selectedStorageNames = new HashSet<string>(
                filter.Where(c => c.IsSelected).Select(c => c.Zone_name),
                StringComparer.OrdinalIgnoreCase);

            if (!selectedStorageNames.Any())
                return movements;

            var filteredMovements = movements.Where(movement =>
            {
                var zones = movement.From_location
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(zone =>
                    {
                        var cleanedZone = Regex.Replace(zone, @"\([^)]*\)", "").Trim();
                        return cleanedZone;
                    })
                    .ToList();

                return zones.Any(zone => selectedStorageNames.Any(selectedZone => zone.Contains(selectedZone, StringComparison.OrdinalIgnoreCase)));
            });

            return filteredMovements;
        }

        public IEnumerable<Part_movement> ApplyMovementsByToZoneFilter(IEnumerable<Part_movement> movements, IEnumerable<Storage_zone> filter)
        {
            var selectedStorageNames = new HashSet<string>(
                filter.Where(c => c.IsSelected).Select(c => c.Zone_name),
                StringComparer.OrdinalIgnoreCase);

            if (!selectedStorageNames.Any())
                return movements;

            var filteredMovements = movements.Where(movement =>
            {
                var zones = movement.To_location
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(zone =>
                    {
                        var cleanedZone = Regex.Replace(zone, @"\([^)]*\)", "").Trim();
                        return cleanedZone;
                    })
                    .ToList();

                return zones.Any(zone => selectedStorageNames.Any(selectedZone => zone.Contains(selectedZone, StringComparison.OrdinalIgnoreCase)));
            });

            return filteredMovements;
        }
    }
}

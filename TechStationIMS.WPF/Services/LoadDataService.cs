using Microsoft.Data.SqlClient;
using System.Collections.ObjectModel;
using System.Diagnostics;
using TechStationIMS.WPF.DataBase;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.MVVM.Model.Report_models;

namespace TechStationIMS.WPF.Services
{
    public interface ILoadDataService
    {
        Task<List<Part_category>> GetPartCategoriesAsync();
        Task<List<Part>> GetPartsAsync();
        Task<List<Part>> GetPartsWithImageAsync();
        Task<List<Car_brand>> GetCarBrandsAsync();
        Task<List<Part_manufacturer>> GetPartManufacturersAsync();
        Task<List<Storage_zone>> GetStorageZonesAsync();
        Task<List<Storage_zone>> GetStorageZonesWithCategoriesAsync();
        Task<List<Supplier>> GetSuppliersAsync();
        Task<List<Invoice>> GetInvoicesAsync();
        Task<List<Part_batch>> GetPartBatchesAsync();
        Task<List<Storage_cell>> GetStorageCellsAsync();
        Task<Storage_cell> GetStorageCellAsync(string zoneCode, string cellCode);
        Task<List<Storage_cell>> GetStorageCellsByZoneAsync(string zoneCode);
        Task<string> GetStorageZoneCodeByPartAsync(string partCode);
        Task<string> GetStorageZoneCodeByCellCodeAsync(string cellCode);
        Task<List<Part_storage_stock>> GetPartStorageStockAsync();
        Task<List<Part_movement>> GetPartMovementsAsync();
        Task<List<Part_reservation>> GetPartReservationsAsync();
        Task<List<SupplierDeliveryReport>> GetSupplierDeliveriesAsync(DateTime startDate, DateTime endDate);
        Task<List<SupplierDeliveryReport>> GetSupplierDeliveriesByCategoriesAsync(DateTime startDate, DateTime endDate, string categoryName);
        Task<List<AvailablePartsReport>> GetAvailablePartsAsync();
        Task<List<AvailablePartsReport>> GetAvailablePartsByCategoriesAsync(string categoryName);
        Task<List<OutOfStockPartsReport>> GetOutOfStockPartsAsync();
        Task<List<OutOfStockPartsReport>> GetOutOfStockPartsByCategoriesAsync(string categoryName);
        Task<List<PurchaseExpensesReport>> GetPurchaseExpensesAsync(DateTime startDate, DateTime endDate);
        Task<List<PurchaseExpensesReport>> GetPurchaseExpensesByCategoriesAsync(DateTime startDate, DateTime endDate, string categoryName);
    }

    public class LoadDataService : ILoadDataService
    {
        public async Task<List<Part>> GetPartsAsync()
        {
            List<Part> parts = new List<Part>();
            string query = @"
            SELECT 
                P.Part_code,
                P.SKU_code,
                P.Part_name,
                PC.Category_name AS Part_category,
                P.Part_description,
                PM.Manufacturer_name
            FROM 
                Part P
            JOIN 
                Part_manufacturer PM ON P.Manufacturer_code_FK = PM.Manufacturer_code
            JOIN 
                Part_category PC ON P.Category_code_FK = PC.Category_code;";

            try
            {
                using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
                {
                    await connection.OpenAsync();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                parts.Add(new Part(
                                    reader["Part_code"]?.ToString() ?? string.Empty,
                                    reader["SKU_code"]?.ToString() ?? string.Empty,
                                    reader["Part_name"]?.ToString() ?? string.Empty,
                                    reader["Part_category"]?.ToString() ?? string.Empty,
                                    reader["Part_description"]?.ToString() ?? string.Empty,
                                    "",
                                    reader["Manufacturer_name"]?.ToString() ?? string.Empty
                                ));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            return parts;
        }

        public async Task<List<Part>> GetPartsWithImageAsync()
        {
            List<Part> parts = new List<Part>();
            string query = @"
                SELECT 
                    P.Part_code,
                    P.SKU_code,
                    P.Part_name,
                    PC.Category_name AS Part_category,
                    P.Part_description,
                    BrandList.Brand_List,
                    PM.Manufacturer_name,
                    PI.Image_url
                FROM 
                    Part P
                JOIN 
                    Part_manufacturer PM ON P.Manufacturer_code_FK = PM.Manufacturer_code
                JOIN 
                    Part_category PC ON P.Category_code_FK = PC.Category_code
                LEFT JOIN 
                    Part_image PI ON P.Part_code = PI.Part_code_FK
                OUTER APPLY (
                    SELECT STRING_AGG(cb.Brand_name, ', ') AS Brand_List
                    FROM Part_brand pb
                    JOIN Car_brand cb ON pb.Brand_code_FK = cb.Brand_code
                    WHERE pb.Part_code_FK = P.Part_code
                ) BrandList;";

            try
            {
                using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
                {
                    await connection.OpenAsync();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                parts.Add(new Part(
                                    reader["Part_code"]?.ToString() ?? string.Empty,
                                    reader["SKU_code"]?.ToString() ?? string.Empty,
                                    reader["Part_name"]?.ToString() ?? string.Empty,
                                    reader["Part_category"]?.ToString() ?? string.Empty,
                                    reader["Part_description"]?.ToString() ?? string.Empty,
                                    reader["Brand_List"]?.ToString() ?? string.Empty,
                                    reader["Manufacturer_name"]?.ToString() ?? string.Empty,
                                    reader["Image_url"]?.ToString() ?? string.Empty
                                ));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            return parts;
        }

        public async Task<List<Part_category>> GetPartCategoriesAsync()
        {
            List<Part_category> part_category = new List<Part_category>();
            string query = @"
            SELECT 
                pc.Category_code,
                pc.Category_name,
                sz.Zone_name
            FROM 
                Part_category pc
            JOIN 
                Storage_zone sz ON pc.Zone_code_FK = sz.Zone_code;";

            try
            {
                using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
                {
                    await connection.OpenAsync().ConfigureAwait(false);

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = await command.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                part_category.Add(new Part_category(
                                    reader["Category_code"]?.ToString() ?? string.Empty,
                                    reader["Category_name"]?.ToString() ?? string.Empty,
                                    reader["Zone_name"]?.ToString() ?? string.Empty
                                ));
                            }
                        }

                        await connection.CloseAsync();
                    }
                }
            }
            finally
            {

            }

            return part_category;
        }

        public async Task<List<Car_brand>> GetCarBrandsAsync()
        {
            List<Car_brand> car_brand = new List<Car_brand>();
            string query = @"
            SELECT 
                Brand_code,
                Brand_name,
                Country,
                Website
            FROM 
                Car_brand;";

            try
            {
                using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
                {
                    await connection.OpenAsync().ConfigureAwait(false);

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                car_brand.Add(new Car_brand(
                                    reader["Brand_code"]?.ToString() ?? string.Empty,
                                    reader["Brand_name"]?.ToString() ?? string.Empty,
                                    reader["Country"]?.ToString() ?? string.Empty,
                                    reader["Website"]?.ToString() ?? string.Empty
                                ));
                            }
                        }
                    }

                    await connection.CloseAsync();
                }
            }
            finally
            {

            }

            return car_brand;
        }

        public async Task<List<Part_manufacturer>> GetPartManufacturersAsync()
        {
            List<Part_manufacturer> part_manufacturer = new List<Part_manufacturer>();
            string query = @"
            SELECT 
                Manufacturer_code,
                Manufacturer_name,
                Country,
                Website,
                Email
            FROM 
                Part_manufacturer;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            part_manufacturer.Add(new Part_manufacturer(
                                reader["Manufacturer_code"]?.ToString() ?? string.Empty,
                                reader["Manufacturer_name"]?.ToString() ?? string.Empty,
                                reader["Country"]?.ToString() ?? string.Empty,
                                reader["Website"]?.ToString() ?? string.Empty,
                                reader["Email"]?.ToString() ?? string.Empty
                            ));
                        }
                    }
                }

                await connection.CloseAsync();
            }

            return part_manufacturer;
        }

        public async Task<List<Storage_zone>> GetStorageZonesAsync()
        {
            List<Storage_zone> storage_zone = new List<Storage_zone>();
            string query = @"
            SELECT 
                Zone_code,
                Zone_name
            FROM 
                Storage_zone;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            storage_zone.Add(new Storage_zone(
                                reader["Zone_code"]?.ToString() ?? string.Empty,
                                reader["Zone_name"]?.ToString() ?? string.Empty
                            ));
                        }
                    }
                }

                await connection.CloseAsync();
            }

            return storage_zone;
        }

        public async Task<List<Storage_zone>> GetStorageZonesWithCategoriesAsync()
        {
            List<Storage_zone> storage_zone = new List<Storage_zone>();
            string query = @"
                SELECT 
                    sz.Zone_code,
                    sz.Zone_name,
                    STRING_AGG(pc.Category_name, ', ') AS Categories
                FROM 
                    Storage_zone sz
                LEFT JOIN 
                    Part_category pc ON sz.Zone_code = pc.Zone_code_FK
                GROUP BY 
                    sz.Zone_code, sz.Zone_name
                ORDER BY 
                    sz.Zone_name;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            storage_zone.Add(new Storage_zone(
                                reader["Zone_code"]?.ToString() ?? string.Empty,
                                reader["Zone_name"]?.ToString() ?? string.Empty,
                                reader["Categories"]?.ToString() ?? string.Empty
                            ));
                        }
                    }
                }

                await connection.CloseAsync();
            }

            return storage_zone;
        }

        public async Task<List<Supplier>> GetSuppliersAsync()
        {
            List<Supplier> suppliers = new List<Supplier>();
            string query = @"
            SELECT 
                Supplier_code,
                Supplier_name,
                Supplier_phone_number
            FROM 
                Supplier;";

            try
            {
                using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
                {
                    await connection.OpenAsync().ConfigureAwait(false);

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                suppliers.Add(new Supplier(
                                    reader["Supplier_code"]?.ToString() ?? string.Empty,
                                    reader["Supplier_name"]?.ToString() ?? string.Empty,
                                    reader["Supplier_phone_number"]?.ToString() ?? string.Empty
                                ));
                            }
                        }
                    }

                    await connection.CloseAsync();
                }
            }
            finally
            {

            }

            return suppliers;
        }

        public async Task<List<Invoice>> GetInvoicesAsync()
        {
            List<Invoice> invoices = new List<Invoice>();
            string query = @"
            SELECT
                i.Invoice_code,
                i.Delivery_date,
                s.Supplier_name
            FROM 
                Invoice i
            JOIN Supplier s ON i.Supplier_code_FK = s.Supplier_code;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            string invoiceCode = reader["Invoice_code"]?.ToString() ?? string.Empty;
                            ObservableCollection<Invoice_line> lines = await GetInvoiceLinesAsync(invoiceCode);

                            DateTime deliveryDate = Convert.ToDateTime(reader["Delivery_date"]);

                            invoices.Add(new Invoice(
                                invoiceCode,
                                deliveryDate,
                                reader["Supplier_name"]?.ToString() ?? string.Empty,
                                lines
                            ));
                        }
                    }
                }

                await connection.CloseAsync();
            }

            return invoices;
        }

        private async Task<ObservableCollection<Invoice_line>> GetInvoiceLinesAsync(string invoice_code)
        {
            ObservableCollection<Invoice_line> invoiceLines = new ObservableCollection<Invoice_line>();
            string query = @"
            SELECT 
                il.Line_number,
                p.Part_code,
                p.SKU_code, 
                p.Part_name, 
                il.Arrival_quantity,
                il.Purchase_price
            FROM Invoice_line il
            JOIN Part p ON il.Part_code_FK = p.Part_code
            WHERE il.Invoice_code_FK = @InvoiceCode;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@InvoiceCode", invoice_code);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            invoiceLines.Add(new Invoice_line(
                                Convert.ToInt32(reader["Line_number"]),
                                invoice_code,
                                reader["Part_code"]?.ToString() ?? string.Empty,
                                reader["SKU_code"]?.ToString() ?? string.Empty,
                                reader["Part_name"]?.ToString() ?? string.Empty,
                                Convert.ToInt32(reader["Arrival_quantity"]),
                                Convert.ToDouble(reader["Purchase_price"])
                            ));
                        }
                    }
                }

                await connection.CloseAsync();
            }

            return invoiceLines;
        }

        public async Task<List<Part_batch>> GetPartBatchesAsync()
        {
            List<Part_batch> partBatches = new List<Part_batch>();
            string query = @"
            SELECT 
                pb.Batch_code,
                p.Part_code,
                p.SKU_code,
                p.Part_name,
                pc.Category_name,
                il.Invoice_code_FK,
                i.Delivery_date,
                pb.Current_batch_quantity,
                il.Arrival_quantity,
                pb.Unallocated_batch_quantity
            FROM 
                Part_batch pb
                INNER JOIN Part p ON pb.Part_code_FK = p.Part_code
                INNER JOIN Invoice_line il ON pb.Invoice_code_FK = il.Invoice_code_FK AND pb.Line_number_FK = il.Line_number
                INNER JOIN Invoice i ON il.Invoice_code_FK = i.Invoice_code
                INNER JOIN Part_category pc ON p.Category_code_FK = pc.Category_code;";

            try
            {
                using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
                {
                    await connection.OpenAsync().ConfigureAwait(false);

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                partBatches.Add(new Part_batch(
                                    reader["Batch_code"]?.ToString() ?? string.Empty,
                                    reader["Part_code"]?.ToString() ?? string.Empty,
                                    reader["SKU_code"]?.ToString() ?? string.Empty,
                                    reader["Part_name"]?.ToString() ?? string.Empty,
                                    reader["Category_name"]?.ToString() ?? string.Empty,
                                    reader["Invoice_code_FK"]?.ToString() ?? string.Empty,
                                    reader["Delivery_date"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["Delivery_date"]),
                                    Convert.ToInt32(reader["Current_batch_quantity"] ?? 0),
                                    Convert.ToInt32(reader["Arrival_quantity"] ?? 0),
                                    Convert.ToInt32(reader["Unallocated_batch_quantity"] ?? 0)
                                ));
                            }
                        }
                    }

                    await connection.CloseAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка при завантаженні партій: {ex.Message}");
            }

            return partBatches;
        }

        public async Task<List<Storage_cell>> GetStorageCellsAsync()
        {
            List<Storage_cell> storageCells = new List<Storage_cell>();

            string query = @"
                SELECT 
                    sc.Zone_code_FK AS Zone_code,
                    z.Zone_name,
                    sc.Cell_code AS Cell_code,
                    sc.Max_capacity,
                    sc.Current_capacity
                FROM Storage_cell sc
                INNER JOIN Storage_zone z ON sc.Zone_code_FK = z.Zone_code;";

            try
            {
                using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
                {
                    await connection.OpenAsync().ConfigureAwait(false);

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                string zoneCode = reader["Zone_code"]?.ToString() ?? string.Empty;
                                string cellCode = reader["Cell_code"]?.ToString() ?? string.Empty;

                                ObservableCollection<Stock_balance> stockBalances = await GetStockBalancesAsync(zoneCode, cellCode);

                                storageCells.Add(new Storage_cell(
                                    zoneCode,
                                    reader["Zone_name"]?.ToString() ?? string.Empty,
                                    cellCode,
                                    reader.GetInt32(reader.GetOrdinal("Max_capacity")),
                                    reader.GetInt32(reader.GetOrdinal("Current_capacity")),
                                    stockBalances
                                ));
                            }
                        }
                    }

                    await connection.CloseAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка завантаження всіх комірок: {ex.Message}");
            }

            return storageCells;
        }

        private async Task<ObservableCollection<Stock_balance>> GetStockBalancesAsync(string zone_сode, string cell_сode)
        {
            ObservableCollection<Stock_balance> stockBalances = new ObservableCollection<Stock_balance>();
            string query = @"
                SELECT 
                    sb.Part_code_FK AS Part_code,
                    p.SKU_code,
                    p.Part_name,
                    sb.Batch_code_FK AS Batch_code,
                    sb.Zone_code_FK AS Zone_code,
                    sb.Cell_code_FK AS Cell_code,
                    sb.Batch_cell_quantity,
                    pb.Invoice_code_FK AS Invoice_code,
                    i.Delivery_date
                FROM 
                    Stock_balance sb
                INNER JOIN Part p ON sb.Part_code_FK = p.Part_code
                INNER JOIN Part_batch pb ON sb.Batch_code_FK = pb.Batch_code
                INNER JOIN Invoice i ON pb.Invoice_code_FK = i.Invoice_code
                WHERE sb.Zone_code_FK = @ZoneCode AND sb.Cell_code_FK = @CellCode;";

            try
            {
                using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
                {
                    await connection.OpenAsync().ConfigureAwait(false);

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ZoneCode", zone_сode);
                        command.Parameters.AddWithValue("@CellCode", cell_сode);

                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                stockBalances.Add(new Stock_balance(
                                    reader["Invoice_code"]?.ToString() ?? string.Empty,
                                    reader["Part_code"]?.ToString() ?? string.Empty,
                                    reader["SKU_code"]?.ToString() ?? string.Empty,
                                    reader["Part_name"]?.ToString() ?? string.Empty,
                                    reader["Batch_code"]?.ToString() ?? string.Empty,
                                    reader["Zone_code"]?.ToString() ?? string.Empty,
                                    reader["Cell_code"]?.ToString() ?? string.Empty,
                                    reader.GetInt32(reader.GetOrdinal("Batch_cell_quantity")),
                                    reader.GetDateTime(reader.GetOrdinal("Delivery_date"))
                                ));
                            }
                        }
                    }

                    await connection.CloseAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка завантаження Stock_balance: {ex.Message}");
            }

            return stockBalances;
        }

        public async Task<Storage_cell> GetStorageCellAsync(string zoneCode, string cellCode)
        {
            string query = @"
                SELECT 
                    sc.Zone_code_FK AS Zone_code,
                    z.Zone_name,
                    sc.Cell_code AS Cell_code,
                    sc.Max_capacity,
                    sc.Current_capacity
                FROM Storage_cell sc
                INNER JOIN Storage_zone z ON sc.Zone_code_FK = z.Zone_code
                WHERE sc.Zone_code_FK = @ZoneCode AND sc.Cell_code = @CellCode;";

            try
            {
                using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
                {
                    await connection.OpenAsync().ConfigureAwait(false);

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ZoneCode", zoneCode);
                        command.Parameters.AddWithValue("@CellCode", cellCode);

                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                ObservableCollection<Stock_balance> stockBalances = await GetStockBalancesAsync(zoneCode, cellCode);

                                return new Storage_cell(
                                    reader["Zone_code"]?.ToString() ?? string.Empty,
                                    reader["Zone_name"]?.ToString() ?? string.Empty,
                                    reader["Cell_code"]?.ToString() ?? string.Empty,
                                    reader.GetInt32(reader.GetOrdinal("Max_capacity")),
                                    reader.GetInt32(reader.GetOrdinal("Current_capacity")),
                                    stockBalances
                                );
                            }
                        }
                    }

                    await connection.CloseAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка завантаження комірки {cellCode} у зоні {zoneCode}: {ex.Message}");
            }

            return null;
        }

        public async Task<List<Storage_cell>> GetStorageCellsByZoneAsync(string zoneCode)
        {
            List<Storage_cell> storageCells = new List<Storage_cell>();

            string query = @"
                SELECT 
                    sc.Zone_code_FK AS Zone_code,
                    z.Zone_name,
                    sc.Cell_code AS Cell_code,
                    sc.Max_capacity,
                    sc.Current_capacity
                FROM Storage_cell sc
                INNER JOIN Storage_zone z ON sc.Zone_code_FK = z.Zone_code
                WHERE sc.Zone_code_FK = @Zone_code;";

            try
            {
                using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
                {
                    await connection.OpenAsync().ConfigureAwait(false);

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Zone_code", zoneCode);

                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                storageCells.Add(new Storage_cell(
                                    reader["Zone_code"]?.ToString() ?? string.Empty,
                                    reader["Zone_name"]?.ToString() ?? string.Empty,
                                    reader["Cell_code"]?.ToString() ?? string.Empty,
                                    reader.GetInt32(reader.GetOrdinal("Max_capacity")),
                                    reader.GetInt32(reader.GetOrdinal("Current_capacity")),
                                    new ObservableCollection<Stock_balance>() // Порожній список, бо тут тільки список комірок
                                ));
                            }
                        }
                    }

                    await connection.CloseAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка завантаження комірок для зони {zoneCode}: {ex.Message}");
            }

            return storageCells;
        }

        public async Task<string> GetStorageZoneCodeByPartAsync(string partCode)
        {
            string zoneCode = null;
            string query = @"
                SELECT sz.Zone_code
                FROM Storage_zone sz
                JOIN Part_category pc ON sz.Zone_code = pc.Zone_code_FK
                JOIN Part p ON pc.Category_code = p.Category_code_FK
                WHERE p.Part_code = @PartCode;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PartCode", partCode);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            zoneCode = reader["Zone_code"]?.ToString();
                        }
                    }
                }

                await connection.CloseAsync();
            }

            return zoneCode;
        }

        public async Task<string> GetStorageZoneCodeByCellCodeAsync(string cellCode)
        {
            string zoneCode = null;
            string query = @"
                SELECT Zone_code_FK
                FROM Storage_cell
                WHERE Cell_code = @CellCode;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CellCode", cellCode);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            zoneCode = reader["Zone_code_FK"]?.ToString();
                        }
                    }
                }

                await connection.CloseAsync();
            }

            return zoneCode;
        }

        public async Task<List<Part_storage_stock>> GetPartStorageStockAsync()
        {
            List<Part_storage_stock> partStorageSummaryList = new List<Part_storage_stock>();
            string query = @"
                SELECT 
                    p.SKU_code,
                    P.Part_name,
                    SUM(SB.Batch_cell_quantity) AS Total_quantity,
                    STUFF(
                        (SELECT DISTINCT ', ' + SZ.Zone_name + ' (' + 
                                STUFF(
                                    (SELECT DISTINCT ', ' + SC.Cell_code
                                     FROM Stock_balance SB2
                                     JOIN Storage_cell SC ON SB2.Zone_code_FK = SC.Zone_code_FK AND SB2.Cell_code_FK = SC.Cell_code
                                     WHERE SB2.Part_code_FK = P.Part_code AND SB2.Zone_code_FK = SZ.Zone_code
                                     FOR XML PATH (''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, ''
                                ) + ')'
                         FROM Stock_balance SB2
                         JOIN Storage_cell SC ON SB2.Zone_code_FK = SC.Zone_code_FK AND SB2.Cell_code_FK = SC.Cell_code
                         JOIN Storage_zone SZ ON SC.Zone_code_FK = SZ.Zone_code
                         WHERE SB2.Part_code_FK = P.Part_code
                         FOR XML PATH (''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, ''
                    ) AS Storage_zones_and_cells
                FROM Part P
                JOIN Part_batch PB ON P.Part_code = PB.Part_code_FK
                JOIN Stock_balance SB ON PB.Batch_code = SB.Batch_code_FK
                GROUP BY P.SKU_code, P.Part_name, P.Part_code;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            partStorageSummaryList.Add(new Part_storage_stock(
                                reader["SKU_code"]?.ToString() ?? string.Empty,
                                reader["Part_name"]?.ToString() ?? string.Empty,
                                reader.GetInt32(reader.GetOrdinal("Total_quantity")),
                                reader["Storage_zones_and_cells"]?.ToString() ?? string.Empty
                            ));
                        }
                    }
                }

                await connection.CloseAsync();
            }

            return partStorageSummaryList;
        }

        public async Task<List<Part_movement>> GetPartMovementsAsync()
        {
            List<Part_movement> partMovements = new List<Part_movement>();

            string query = @"
                SELECT 
                    p.Part_name + ' (' + p.SKU_code + ')' AS Moved_part,
                    COALESCE(fz.Zone_name, '-') + CASE WHEN pm.From_cell_code_FK IS NOT NULL THEN ' (' + pm.From_cell_code_FK + ')' ELSE '' END AS From_location,
                    COALESCE(tz.Zone_name, '-') + CASE WHEN pm.To_cell_code_FK IS NOT NULL THEN ' (' + pm.To_cell_code_FK + ')' ELSE '' END AS To_location,
                    FORMAT(pm.Movement_date, 'yyyy-MM-dd HH:mm:ss') AS Movement_date,
                    pm.Quantity AS Moved_quantity,
                    pm.Movement_type AS Movement_type
                FROM Part_movement pm
                JOIN Part_batch pb ON pm.Batch_code_FK = pb.Batch_code
                JOIN Part p ON pb.Part_code_FK = p.Part_code
                LEFT JOIN Storage_cell fc ON pm.From_zone_code_FK = fc.Zone_code_FK AND pm.From_cell_code_FK = fc.Cell_code
                LEFT JOIN Storage_zone fz ON fc.Zone_code_FK = fz.Zone_code
                LEFT JOIN Storage_cell tc ON pm.To_zone_code_FK = tc.Zone_code_FK AND pm.To_cell_code_FK = tc.Cell_code
                LEFT JOIN Storage_zone tz ON tc.Zone_code_FK = tz.Zone_code;";

            try
            {
                using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
                {
                    await connection.OpenAsync().ConfigureAwait(false);

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                partMovements.Add(new Part_movement(
                                    reader["Moved_part"]?.ToString() ?? string.Empty,
                                    reader["From_location"]?.ToString() ?? string.Empty,
                                    reader["To_location"]?.ToString() ?? string.Empty,
                                    DateTime.TryParse(reader["Movement_date"]?.ToString(), out DateTime movementDate) ? movementDate : DateTime.MinValue,
                                    reader.GetInt32(reader.GetOrdinal("Moved_quantity")),
                                    reader["Movement_type"]?.ToString() ?? string.Empty
                                ));
                            }
                        }
                    }

                    await connection.CloseAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка завантаження переміщень: {ex.Message}");
            }

            return partMovements;
        }

        public async Task<List<Part_reservation>> GetPartReservationsAsync()
        {
            List<Part_reservation> partReservations = new List<Part_reservation>();

            string query = @"
                SELECT 
                    pr.Reservation_code AS Reservation_code,
                    pr.Mechanic_name AS Mechanic_name,
                    pr.Part_code_FK AS Part_code,
                    p.SKU_code AS SKU_code,
                    p.Part_name AS Part_name,
                    pr.Batch_code_FK AS Batch_code,
                    pr.Zone_code_FK AS Zone_code,
                    pr.Cell_code_FK AS Cell_code,
                    pr.Reserved_quantity AS Reserved_quantity,
                    pr.Reservation_date AS Reservation_date,
                    pr.Issue_date AS Issue_date,
                    pr.Status_ AS Status
                FROM Part_reservation pr
                JOIN Part p ON pr.Part_code_FK = p.Part_code;";

            try
            {
                using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
                {
                    await connection.OpenAsync().ConfigureAwait(false);

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                partReservations.Add(new Part_reservation(
                                    reader["Reservation_code"]?.ToString() ?? string.Empty,
                                    reader["Mechanic_name"]?.ToString() ?? string.Empty,
                                    reader["Part_code"]?.ToString() ?? string.Empty,
                                    reader["SKU_code"]?.ToString() ?? string.Empty,
                                    reader["Part_name"]?.ToString() ?? string.Empty,
                                    reader["Batch_code"]?.ToString() ?? string.Empty,
                                    reader["Zone_code"]?.ToString() ?? string.Empty,
                                    reader["Cell_code"]?.ToString() ?? string.Empty,
                                    reader.GetInt32(reader.GetOrdinal("Reserved_quantity")),
                                    DateTime.TryParse(reader["Reservation_date"]?.ToString(), out DateTime reservationDate) ? reservationDate : DateTime.MinValue,
                                    DateTime.TryParse(reader["Issue_date"]?.ToString(), out DateTime issueDate) ? issueDate : DateTime.MinValue,
                                    reader["Status"]?.ToString() ?? string.Empty
                                ));
                            }
                        }
                    }

                    await connection.CloseAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка завантаження резервувань: {ex.Message}");
            }

            return partReservations;
        }

        // Load data for reports
        public async Task<List<SupplierDeliveryReport>> GetSupplierDeliveriesAsync(DateTime startDate, DateTime endDate)
        {
            List<SupplierDeliveryReport> reports = new List<SupplierDeliveryReport>();

            string query = @"
                SELECT 
                    s.Supplier_name AS SupplierName,
                    i.Delivery_date AS DeliveryDate,
                    p.SKU_code AS SKU,
                    p.Part_name AS PartName,
                    il.Arrival_quantity AS Quantity
                FROM Invoice i
                JOIN Supplier s ON i.Supplier_code_FK = s.Supplier_code
                JOIN Invoice_line il ON i.Invoice_code = il.Invoice_code_FK
                JOIN Part p ON il.Part_code_FK = p.Part_code
                WHERE i.Delivery_date BETWEEN @StartDate AND @EndDate
                ORDER BY i.Delivery_date;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StartDate", startDate);
                    command.Parameters.AddWithValue("@EndDate", endDate);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            reports.Add(new SupplierDeliveryReport
                            {
                                SupplierName = reader["SupplierName"].ToString(),
                                DeliveryDate = reader.GetDateTime(reader.GetOrdinal("DeliveryDate")),
                                SKU = reader["SKU"].ToString(),
                                PartName = reader["PartName"].ToString(),
                                Quantity = reader.GetInt32(reader.GetOrdinal("Quantity"))
                            });
                        }
                    }
                }
            }

            return reports;
        }

        public async Task<List<SupplierDeliveryReport>> GetSupplierDeliveriesByCategoriesAsync(DateTime startDate, DateTime endDate, string categoryName)
        {
            List<SupplierDeliveryReport> reports = new List<SupplierDeliveryReport>();

            string query = @"
                SELECT 
                    s.Supplier_name AS SupplierName,
                    i.Delivery_date AS DeliveryDate,
                    p.SKU_code AS SKU,
                    p.Part_name AS PartName,
                    il.Arrival_quantity AS Quantity
                FROM Invoice i
                JOIN Supplier s ON i.Supplier_code_FK = s.Supplier_code
                JOIN Invoice_line il ON i.Invoice_code = il.Invoice_code_FK
                JOIN Part p ON il.Part_code_FK = p.Part_code
                JOIN Part_category pc ON p.Category_code_FK = pc.Category_code
                WHERE (i.Delivery_date BETWEEN @StartDate AND @EndDate)
                    AND pc.Category_name = @CategoryName
                ORDER BY i.Delivery_date;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StartDate", startDate);
                    command.Parameters.AddWithValue("@EndDate", endDate);
                    command.Parameters.AddWithValue("@CategoryName", categoryName);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            reports.Add(new SupplierDeliveryReport
                            {
                                SupplierName = reader["SupplierName"].ToString(),
                                DeliveryDate = reader.GetDateTime(reader.GetOrdinal("DeliveryDate")),
                                SKU = reader["SKU"].ToString(),
                                PartName = reader["PartName"].ToString(),
                                Quantity = reader.GetInt32(reader.GetOrdinal("Quantity"))
                            });
                        }
                    }
                }
            }

            return reports;
        }

        public async Task<List<AvailablePartsReport>> GetAvailablePartsAsync()
        {
            List<AvailablePartsReport> reports = new List<AvailablePartsReport>();

            string query = @"
                SELECT 
                    p.SKU_code AS SKU,
                    p.Part_name AS PartName,
                    SUM(sb.Batch_cell_quantity) AS Quantity
                FROM Stock_balance sb
                JOIN Part p ON sb.Part_code_FK = p.Part_code
                GROUP BY p.SKU_code, p.Part_name
                HAVING SUM(sb.Batch_cell_quantity) > 0
                ORDER BY p.Part_name;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            reports.Add(new AvailablePartsReport
                            {
                                SKU = reader["SKU"].ToString(),
                                PartName = reader["PartName"].ToString(),
                                Quantity = reader.GetInt32(reader.GetOrdinal("Quantity"))
                            });
                        }
                    }
                }
            }

            return reports;
        }

        public async Task<List<AvailablePartsReport>> GetAvailablePartsByCategoriesAsync(string categoryName)
        {
            List<AvailablePartsReport> reports = new List<AvailablePartsReport>();

            string query = @"
                SELECT 
                    p.SKU_code AS SKU,
                    p.Part_name AS PartName,
                    SUM(sb.Batch_cell_quantity) AS Quantity
                FROM Stock_balance sb
                JOIN Part p ON sb.Part_code_FK = p.Part_code
                JOIN Part_category pc ON p.Category_code_FK = pc.Category_code
                WHERE pc.Category_name = @CategoryName
                GROUP BY p.SKU_code, p.Part_name
                HAVING SUM(sb.Batch_cell_quantity) > 0
                ORDER BY p.Part_name;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CategoryName", categoryName);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            reports.Add(new AvailablePartsReport
                            {
                                SKU = reader["SKU"].ToString(),
                                PartName = reader["PartName"].ToString(),
                                Quantity = reader.GetInt32(reader.GetOrdinal("Quantity"))
                            });
                        }
                    }
                }
            }

            return reports;
        }

        public async Task<List<OutOfStockPartsReport>> GetOutOfStockPartsAsync()
        {
            List<OutOfStockPartsReport> reports = new List<OutOfStockPartsReport>();

            string query = @"
                SELECT 
                    p.SKU_code AS SKU,
                    p.Part_name AS PartName
                FROM Part p
                LEFT JOIN Stock_balance sb ON p.Part_code = sb.Part_code_FK
                GROUP BY p.SKU_code, p.Part_name
                HAVING COALESCE(SUM(sb.Batch_cell_quantity), 0) = 0
                ORDER BY p.Part_name;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            reports.Add(new OutOfStockPartsReport
                            {
                                SKU = reader["SKU"].ToString(),
                                PartName = reader["PartName"].ToString()
                            });
                        }
                    }
                }
            }

            return reports;
        }

        public async Task<List<OutOfStockPartsReport>> GetOutOfStockPartsByCategoriesAsync(string categoryName)
        {
            List<OutOfStockPartsReport> reports = new List<OutOfStockPartsReport>();

            string query = @"
                SELECT 
                    p.SKU_code AS SKU,
                    p.Part_name AS PartName
                FROM Part p
                LEFT JOIN Stock_balance sb ON p.Part_code = sb.Part_code_FK
                JOIN Part_category pc ON p.Category_code_FK = pc.Category_code
                WHERE pc.Category_name = @CategoryName
                GROUP BY p.SKU_code, p.Part_name
                HAVING COALESCE(SUM(sb.Batch_cell_quantity), 0) = 0
                ORDER BY p.Part_name;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CategoryName", categoryName);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            reports.Add(new OutOfStockPartsReport
                            {
                                SKU = reader["SKU"].ToString(),
                                PartName = reader["PartName"].ToString()
                            });
                        }
                    }
                }
            }

            return reports;
        }

        public async Task<List<PurchaseExpensesReport>> GetPurchaseExpensesAsync(DateTime startDate, DateTime endDate)
        {
            List<PurchaseExpensesReport> reports = new List<PurchaseExpensesReport>();

            string query = @"
                SELECT 
                    p.SKU_code AS SKU,
                    p.Part_name AS PartName,
                    SUM(il.Arrival_quantity) AS TotalQuantity,
                    SUM(il.Arrival_quantity * il.Purchase_price) AS TotalCost
                FROM Invoice i
                JOIN Invoice_line il ON i.Invoice_code = il.Invoice_code_FK
                JOIN Part p ON il.Part_code_FK = p.Part_code
                WHERE i.Delivery_date BETWEEN @StartDate AND @EndDate
                GROUP BY p.SKU_code, p.Part_name
                ORDER BY TotalCost DESC;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StartDate", startDate);
                    command.Parameters.AddWithValue("@EndDate", endDate);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            reports.Add(new PurchaseExpensesReport
                            {
                                SKU = reader["SKU"].ToString(),
                                PartName = reader["PartName"].ToString(),
                                TotalQuantity = reader.GetInt32(reader.GetOrdinal("TotalQuantity")),
                                TotalCost = reader.GetDecimal(reader.GetOrdinal("TotalCost"))
                            });
                        }
                    }
                }
            }

            return reports;
        }

        public async Task<List<PurchaseExpensesReport>> GetPurchaseExpensesByCategoriesAsync(DateTime startDate, DateTime endDate, string categoryName)
        {
            List<PurchaseExpensesReport> reports = new List<PurchaseExpensesReport>();

            string query = @"
                SELECT 
                    p.SKU_code AS SKU,
                    p.Part_name AS PartName,
                    SUM(il.Arrival_quantity) AS TotalQuantity,
                    SUM(il.Arrival_quantity * il.Purchase_price) AS TotalCost
                FROM Invoice i
                JOIN Invoice_line il ON i.Invoice_code = il.Invoice_code_FK
                JOIN Part p ON il.Part_code_FK = p.Part_code
                JOIN Part_category pc ON p.Category_code_FK = pc.Category_code
                WHERE (i.Delivery_date BETWEEN @StartDate AND @EndDate)
                  AND pc.Category_name = @CategoryName
                GROUP BY p.SKU_code, p.Part_name
                ORDER BY TotalCost DESC;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StartDate", startDate);
                    command.Parameters.AddWithValue("@EndDate", endDate);
                    command.Parameters.AddWithValue("@CategoryName", categoryName);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            reports.Add(new PurchaseExpensesReport
                            {
                                SKU = reader["SKU"].ToString(),
                                PartName = reader["PartName"].ToString(),
                                TotalQuantity = reader.GetInt32(reader.GetOrdinal("TotalQuantity")),
                                TotalCost = reader.GetDecimal(reader.GetOrdinal("TotalCost"))
                            });
                        }
                    }
                }
            }

            return reports;
        }
    }
}

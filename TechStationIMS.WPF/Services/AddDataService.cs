using Microsoft.Data.SqlClient;
using System.Collections.ObjectModel;
using TechStationIMS.WPF.DataBase;
using TechStationIMS.WPF.MVVM.Model;

namespace TechStationIMS.WPF.Services
{
    public interface IAddDataService
    {
        Task AddPartAsync(Part newPart);
        Task AddManufacturerAsync(Part_manufacturer newManufacturer);
        Task AddBrandAsync(Car_brand newBrand);
        Task AddCategoryAsync(Part_category newCategory);
        Task AddZoneAsync(Storage_zone newZone);
        Task AddSupplierAsync(Supplier newSupplier);
        Task AddInvoiceAsync(Invoice newInvoice);
        Task AddCellAsync(Storage_cell newCell);
    }

    public class AddDataService : IAddDataService
    {
        private readonly IGenerateCodeService _generateCodeService;

        public AddDataService(IGenerateCodeService generateCodeService)
        {
            _generateCodeService = generateCodeService;
        }

        public async Task AddPartAsync(Part newPart)
        {
            string insertPartQuery = @"
                INSERT INTO Part 
                (Part_code, SKU_Code, Part_name, Part_description, Manufacturer_code_FK, Category_code_FK)
                VALUES 
                (@PartCode, @SKUCode, @PartName, @PartDescription, @ManufacturerCodeFK, @CategoryCodeFK);";

            string getBrandCodeQuery = @"
                SELECT Brand_code 
                FROM Car_brand 
                WHERE Brand_name = @BrandName;";

            string insertPartBrandQuery = @"
                INSERT INTO Part_brand (Part_code_FK, Brand_code_FK)
                VALUES (@PartCodeFK, @BrandCodeFK);";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand insertPartCmd = new SqlCommand(insertPartQuery, connection, transaction))
                        {
                            insertPartCmd.Parameters.AddWithValue("@PartCode", newPart.Part_code);
                            insertPartCmd.Parameters.AddWithValue("@SKUCode", newPart.SKU_code);
                            insertPartCmd.Parameters.AddWithValue("@PartName", newPart.Part_name);
                            insertPartCmd.Parameters.AddWithValue("@PartDescription", newPart.Part_description);
                            insertPartCmd.Parameters.AddWithValue("@ManufacturerCodeFK", newPart.Manufacturer_name);
                            insertPartCmd.Parameters.AddWithValue("@CategoryCodeFK", newPart.Category_name);

                            await insertPartCmd.ExecuteNonQueryAsync();
                        }

                        var brandNames = newPart.Brand_name
                            .Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Select(b => b.Trim())
                            .Distinct(StringComparer.OrdinalIgnoreCase);

                        foreach (var brandName in brandNames)
                        {
                            string brandCode = null;

                            using (var getBrandCmd = new SqlCommand(getBrandCodeQuery, connection, transaction))
                            {
                                getBrandCmd.Parameters.AddWithValue("@BrandName", brandName);
                                var result = await getBrandCmd.ExecuteScalarAsync();
                                brandCode = result?.ToString();
                            }

                            if (!string.IsNullOrEmpty(brandCode))
                            {
                                using (var insertBrandCmd = new SqlCommand(insertPartBrandQuery, connection, transaction))
                                {
                                    insertBrandCmd.Parameters.AddWithValue("@PartCodeFK", newPart.Part_code);
                                    insertBrandCmd.Parameters.AddWithValue("@BrandCodeFK", brandCode);
                                    await insertBrandCmd.ExecuteNonQueryAsync();
                                }
                            }
                            else
                            {
                                throw new Exception($"Бренд \"{brandName}\" не знайдено в таблиці Car_brand.");
                            }
                        }

                        await transaction.CommitAsync();
                    }
                    catch (Exception)
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                }

                connection.Close();
            }
        }

        public async Task AddManufacturerAsync(Part_manufacturer newManufacturer)
        {
            string query = @"
                INSERT INTO Part_manufacturer 
                (Manufacturer_code, Manufacturer_name, Country, Website, Email)
                VALUES 
                (@ManufacturerCode, @ManufacturerName, @Country, @Website, @Email);";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ManufacturerCode", newManufacturer.Manufacturer_code);
                    command.Parameters.AddWithValue("@ManufacturerName", newManufacturer.Manufacturer_name);
                    command.Parameters.AddWithValue("@Country", newManufacturer.Country);
                    command.Parameters.AddWithValue("@Website", newManufacturer.Website);
                    command.Parameters.AddWithValue("@Email", newManufacturer.Email);

                    await command.ExecuteNonQueryAsync();
                }

                connection.Close();
            }
        }

        public async Task AddBrandAsync(Car_brand newBrand)
        {
            string query = @"
                INSERT INTO Car_brand 
                (Brand_code, Brand_name, Country, Website)
                VALUES 
                (@BrandCode, @BrandName, @Country, @Website);";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BrandCode", newBrand.Brand_code);
                    command.Parameters.AddWithValue("@BrandName", newBrand.Brand_name);
                    command.Parameters.AddWithValue("@Country", newBrand.Country);
                    command.Parameters.AddWithValue("@Website", newBrand.Website);

                    await command.ExecuteNonQueryAsync();
                }

                connection.Close();
            }
        }

        public async Task AddCategoryAsync(Part_category newCategory)
        {
            string query = @"
                INSERT INTO Part_category 
                (Category_code, Category_name, Zone_code_FK)
                VALUES 
                (@CategoryCode, @CategoryName, @ZoneCodeFK);";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CategoryCode", newCategory.Category_code);
                    command.Parameters.AddWithValue("@CategoryName", newCategory.Category_name);
                    command.Parameters.AddWithValue("@ZoneCodeFK", newCategory.Zone_name);

                    await command.ExecuteNonQueryAsync();
                }

                connection.Close();
            }
        }

        public async Task AddZoneAsync(Storage_zone newZone)
        {
            string query = @"
                INSERT INTO Storage_zone 
                (Zone_code, Zone_name)
                VALUES 
                (@ZoneCode, @ZoneName);";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ZoneCode", newZone.Zone_code);
                    command.Parameters.AddWithValue("@ZoneName", newZone.Zone_name);

                    await command.ExecuteNonQueryAsync();
                }

                connection.Close();
            }
        }

        public async Task AddSupplierAsync(Supplier newSupplier)
        {
            string query = @"
                INSERT INTO Supplier 
                (Supplier_code, Supplier_name, Supplier_phone_number)
                VALUES 
                (@SupplierCode, @SupplierName, @SupplierPhoneNumber);";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SupplierCode", newSupplier.Supplier_code);
                    command.Parameters.AddWithValue("@SupplierName", newSupplier.Supplier_name);
                    command.Parameters.AddWithValue("@SupplierPhoneNumber", newSupplier.Supplier_phone_number);

                    await command.ExecuteNonQueryAsync();
                }

                connection.Close();
            }
        }

        public async Task AddInvoiceAsync(Invoice newInvoice)
        {
            string invoiceQuery = @"
                INSERT INTO Invoice 
                (Invoice_code, Delivery_date, Supplier_code_FK)
                VALUES 
                (@InvoiceCode, @DeliveryDate, @SupplierCodeFK);";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(invoiceQuery, connection))
                {
                    command.Parameters.AddWithValue("@InvoiceCode", newInvoice.Invoice_code);
                    command.Parameters.AddWithValue("@DeliveryDate", newInvoice.Delivery_date);
                    command.Parameters.AddWithValue("@SupplierCodeFK", newInvoice.Supplier_name);

                    await command.ExecuteNonQueryAsync();
                }

                await AddInvoiceLinesAsync(connection, newInvoice.Lines, newInvoice.Invoice_code);
                await AddPartBatchesAsync(connection, newInvoice.Lines, newInvoice.Invoice_code);

                connection.Close();
            }
        }

        private async Task AddInvoiceLinesAsync(SqlConnection connection, ObservableCollection<Invoice_line> lines, string invoiceCode)
        {
            string lineQuery = @"
                INSERT INTO Invoice_line 
                (Line_number, Invoice_code_FK, Part_code_FK, Arrival_quantity, Purchase_price) 
                VALUES 
                (@LineNumber, @InvoiceCodeFK, @PartCodeFK, @ArrivalQuantity, @PurchasePrice);";

            foreach (var line in lines)
            {
                using (SqlCommand command = new SqlCommand(lineQuery, connection))
                {
                    command.Parameters.AddWithValue("@LineNumber", line.Line_number);
                    command.Parameters.AddWithValue("@InvoiceCodeFK", invoiceCode);
                    command.Parameters.AddWithValue("@PartCodeFK", line.Part_code);
                    command.Parameters.AddWithValue("@ArrivalQuantity", line.Arrival_quantity);
                    command.Parameters.AddWithValue("@PurchasePrice", line.Purchase_price);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        private async Task AddPartBatchesAsync(SqlConnection connection, ObservableCollection<Invoice_line> lines, string invoiceCode)
        {
            string batchQuery = @"
                INSERT INTO Part_batch 
                (Batch_code, Part_code_FK, Invoice_code_FK, Line_number_FK, Current_batch_quantity, Unallocated_batch_quantity) 
                VALUES 
                (@BatchCode, @PartCodeFK, @InvoiceCodeFK, @LineNumberFK, @CurrentBatchQuantity, @UnallocatedBatchQuantity);";

            using (SqlTransaction transaction = (SqlTransaction) await connection.BeginTransactionAsync())
            {
                try
                {
                    foreach (var line in lines)
                    {
                        string batchCode = await _generateCodeService.GenerateBatchCodeAsync(connection, transaction);

                        using (SqlCommand command = new SqlCommand(batchQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@BatchCode", batchCode);
                            command.Parameters.AddWithValue("@PartCodeFK", line.Part_code);
                            command.Parameters.AddWithValue("@InvoiceCodeFK", invoiceCode);
                            command.Parameters.AddWithValue("@LineNumberFK", line.Line_number);
                            command.Parameters.AddWithValue("@CurrentBatchQuantity", 0);
                            command.Parameters.AddWithValue("@UnallocatedBatchQuantity", line.Arrival_quantity);

                            await command.ExecuteNonQueryAsync();
                        }
                    }

                    await transaction.CommitAsync();
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
        }

        public async Task AddCellAsync(Storage_cell newCell)
        {
            string query = @"
                INSERT INTO Storage_cell 
                (Zone_code_FK, Cell_code, Max_capacity, Current_capacity)
                VALUES 
                (@ZoneCodeFK, @CellCode, @MaxCapacity, @CurrentCapacity);";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ZoneCodeFK", newCell.Zone_code);
                    command.Parameters.AddWithValue("@CellCode", newCell.Cell_code);
                    command.Parameters.AddWithValue("@MaxCapacity", newCell.Max_capacity);
                    command.Parameters.AddWithValue("@CurrentCapacity", newCell.Current_capacity);

                    await command.ExecuteNonQueryAsync();
                }

                connection.Close();
            }
        }
    }
}

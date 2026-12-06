using Microsoft.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using TechStationIMS.WPF.DataBase;
using TechStationIMS.WPF.MVVM.Model;

namespace TechStationIMS.WPF.Services
{
    public interface IUpdateDataService
    {
        Task UpdatePartAsync(Part updatedPart);
        Task UpdatePartImageAsync(string imageCode, string partCode, string imageUrl);
        Task UpdatePartManufacturerAsync(Part_manufacturer updatedManufacturer);
        Task UpdateCarBrandAsync(Car_brand updatedBrand);
        Task UpdatePartCategoryAsync(Part_category updatedCategory);
        Task UpdateStorageZoneAsync(Storage_zone updatedZone);
        Task UpdateSupplierAsync(Supplier updatedSupplier);
        Task UpdateCellAsync(Storage_cell updatedCell);
        Task UpdateReservationStatusAsync(Part_reservation updatedReservation);
    }

    public class UpdateDataService : IUpdateDataService
    {
        private readonly ICodeByNameService _codeByNameService;

        public UpdateDataService(ICodeByNameService codeByNameService)
        {
            _codeByNameService = codeByNameService;
        }

        public async Task UpdatePartAsync(Part updatedPart)
        {
            string updatePartQuery = @"
                UPDATE Part
                SET 
                    SKU_code = @SKUCode,
                    Part_name = @PartName,
                    Part_description = @PartDescription,
                    Manufacturer_code_FK = @ManufacturerCodeFK,
                    Category_code_FK = @CategoryCodeFK
                WHERE 
                    Part_code = @PartCode;";

            string deleteOldBrandsQuery = @"
                DELETE FROM Part_brand
                WHERE Part_code_FK = @PartCode;";

            string insertBrandQuery = @"
                INSERT INTO Part_brand (Part_code_FK, Brand_code_FK)
                VALUES (@PartCode, @BrandCodeFK);";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        using (var updateCmd = new SqlCommand(updatePartQuery, connection, transaction))
                        {
                            updateCmd.Parameters.AddWithValue("@PartCode", updatedPart.Part_code);
                            updateCmd.Parameters.AddWithValue("@SKUCode", updatedPart.SKU_code);
                            updateCmd.Parameters.AddWithValue("@PartName", updatedPart.Part_name);
                            updateCmd.Parameters.AddWithValue("@PartDescription", updatedPart.Part_description);
                            updateCmd.Parameters.AddWithValue("@ManufacturerCodeFK", updatedPart.Manufacturer_name);
                            updateCmd.Parameters.AddWithValue("@CategoryCodeFK", updatedPart.Category_name);

                            await updateCmd.ExecuteNonQueryAsync();
                        }

                        using (var deleteCmd = new SqlCommand(deleteOldBrandsQuery, connection, transaction))
                        {
                            deleteCmd.Parameters.AddWithValue("@PartCode", updatedPart.Part_code);
                            await deleteCmd.ExecuteNonQueryAsync();
                        }

                        var brandNames = updatedPart.Brand_name.Split(',')
                                            .Select(b => b.Trim())
                                            .Where(b => !string.IsNullOrEmpty(b));

                        foreach (var brandName in brandNames)
                        {
                            string brandCode = await _codeByNameService.GetBrandCodeByName(brandName);
                            if (brandCode != null)
                            {
                                using (var insertCmd = new SqlCommand(insertBrandQuery, connection, transaction))
                                {
                                    insertCmd.Parameters.AddWithValue("@PartCode", updatedPart.Part_code);
                                    insertCmd.Parameters.AddWithValue("@BrandCodeFK", brandCode);
                                    await insertCmd.ExecuteNonQueryAsync();
                                }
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

        public async Task UpdatePartImageAsync(string imageCode, string partCode, string imageUrl)
        {
            string selectQuery = "SELECT COUNT(*) FROM Part_image WHERE Part_code_FK = @PartCode;";
            string insertQuery = @"
                INSERT INTO Part_image (Image_code, Part_code_FK, Image_url)
                VALUES (@ImageCode, @PartCode, @ImageUrl);";
            string updateQuery = @"
                UPDATE Part_image 
                SET Image_url = @ImageUrl
                WHERE Part_code_FK = @PartCode;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                string? oldImageUrl = null;

                using (var selectCmd = new SqlCommand(selectQuery, connection))
                {
                    selectCmd.Parameters.AddWithValue("@PartCode", partCode);
                    var result = await selectCmd.ExecuteScalarAsync();
                    oldImageUrl = result as string;
                }

                if (!string.IsNullOrEmpty(oldImageUrl))
                {
                    string basePath = AppDomain.CurrentDomain.BaseDirectory;
                    string destinationFolder = Path.Combine(basePath, "Resources", "Images");
                    string oldImagePath = Path.Combine(destinationFolder, oldImageUrl);

                    if (File.Exists(oldImagePath))
                    {
                        try
                        {
                            File.Delete(oldImagePath);
                        }
                        catch (IOException ioEx)
                        {
                            Debug.WriteLine($"Не вдалося видалити старе зображення: {ioEx.Message}");
                        }
                    }

                    using (var updateCmd = new SqlCommand(updateQuery, connection))
                    {
                        updateCmd.Parameters.AddWithValue("@PartCode", partCode);
                        updateCmd.Parameters.AddWithValue("@ImageUrl", imageUrl);
                        await updateCmd.ExecuteNonQueryAsync();
                    }
                }
                else
                {
                    using (var insertCmd = new SqlCommand(insertQuery, connection))
                    {
                        insertCmd.Parameters.AddWithValue("@ImageCode", imageCode);
                        insertCmd.Parameters.AddWithValue("@PartCode", partCode);
                        insertCmd.Parameters.AddWithValue("@ImageUrl", imageUrl);
                        await insertCmd.ExecuteNonQueryAsync();
                    }
                }
            }
        }

        public async Task UpdatePartManufacturerAsync(Part_manufacturer updatedManufacturer)
        {
            string query = @"
                UPDATE Part_manufacturer
                SET 
                    Manufacturer_name = @ManufacturerName,
                    Country = @Country,
                    Website = @Website,
                    Email = @Email
                WHERE 
                    Manufacturer_code = @ManufacturerCode;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ManufacturerName", updatedManufacturer.Manufacturer_name);
                    command.Parameters.AddWithValue("@Country", updatedManufacturer.Country);
                    command.Parameters.AddWithValue("@Website", updatedManufacturer.Website);
                    command.Parameters.AddWithValue("@Email", updatedManufacturer.Email);
                    command.Parameters.AddWithValue("@ManufacturerCode", updatedManufacturer.Manufacturer_code);

                    await command.ExecuteNonQueryAsync();
                }

                connection.Close();
            }
        }

        public async Task UpdateCarBrandAsync(Car_brand updatedBrand)
        {
            string query = @"
                UPDATE Car_brand
                SET 
                    Brand_name = @BrandName,
                    Country = @Country,
                    Website = @Website
                WHERE 
                    Brand_code = @BrandCode;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BrandName", updatedBrand.Brand_name);
                    command.Parameters.AddWithValue("@Country", updatedBrand.Country);
                    command.Parameters.AddWithValue("@Website", updatedBrand.Website);
                    command.Parameters.AddWithValue("@BrandCode", updatedBrand.Brand_code);

                    await command.ExecuteNonQueryAsync();
                }

                connection.Close();
            }
        }

        public async Task UpdatePartCategoryAsync(Part_category updatedCategory)
        {
            string query = @"
                UPDATE Part_category
                SET 
                    Category_name = @CategoryName,
                    Zone_code_FK = @ZoneCodeFK
                WHERE 
                    Category_code = @CategoryCode;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CategoryName", updatedCategory.Category_name);
                    command.Parameters.AddWithValue("@ZoneCodeFK", updatedCategory.Zone_name);
                    command.Parameters.AddWithValue("@CategoryCode", updatedCategory.Category_code);

                    await command.ExecuteNonQueryAsync();
                }

                connection.Close();
            }
        }

        public async Task UpdateStorageZoneAsync(Storage_zone updatedZone)
        {
            string query = @"
                UPDATE Storage_zone
                SET 
                    Zone_name = @ZoneName
                WHERE 
                    Zone_code = @ZoneCode;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ZoneName", updatedZone.Zone_name);
                    command.Parameters.AddWithValue("@ZoneCode", updatedZone.Zone_code);

                    await command.ExecuteNonQueryAsync();
                }

                connection.Close();
            }
        }

        public async Task UpdateSupplierAsync(Supplier updatedSupplier)
        {
            string query = @"
                UPDATE Supplier
                SET 
                    Supplier_name = @SupplierName,
                    Supplier_phone_number = @SupplierPhoneNumber
                WHERE 
                    Supplier_code = @SupplierCode;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SupplierName", updatedSupplier.Supplier_name);
                    command.Parameters.AddWithValue("@SupplierPhoneNumber", updatedSupplier.Supplier_phone_number);
                    command.Parameters.AddWithValue("@SupplierCode", updatedSupplier.Supplier_code);

                    await command.ExecuteNonQueryAsync();
                }

                connection.Close();
            }
        }

        public async Task UpdateCellAsync(Storage_cell updatedCell)
        {
            string query = @"
                UPDATE Storage_cell
                SET 
                    Max_capacity = @MaxCapacity
                WHERE 
                    Zone_code_FK = @ZodeCodeFK AND Cell_code = @CellCode;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CellCode", updatedCell.Cell_code);
                    command.Parameters.AddWithValue("@MaxCapacity", updatedCell.Max_capacity);
                    command.Parameters.AddWithValue("@ZodeCodeFK", updatedCell.Zone_code);

                    await command.ExecuteNonQueryAsync();
                }

                connection.Close();
            }
        }

        public async Task UpdateReservationStatusAsync(Part_reservation updatedReservation)
        {
            string query = @"
                UPDATE Part_reservation
                SET 
                    Status_ = 'Очікує видачі'
                WHERE 
                    Reservation_code = @ReservationCode;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ReservationCode", updatedReservation.Reservation_code);

                    await command.ExecuteNonQueryAsync();
                }

                connection.Close();
            }
        }
    }
}

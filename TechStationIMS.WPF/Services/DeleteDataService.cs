using Microsoft.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using TechStationIMS.WPF.DataBase;
using TechStationIMS.WPF.MVVM.Model;

namespace TechStationIMS.WPF.Services
{
    public interface IDeleteDataService
    {
        Task DeletePartAsync(Part deletedPart);
        Task DeletePartManufacturerAsync(Part_manufacturer deletedManufacturer);
        Task DeleteCarBrandAsync(Car_brand deletedBrand);
        Task DeletePartCategoryAsync(Part_category deletedCategory);
        Task DeleteStorageZoneAsync(Storage_zone deletedZone);
        Task DeleteSupplierAsync(Supplier deletedSupplier);
        Task DeleteInvoiceAsync(Invoice deletedInvoice);
        Task DeleteCellAsync(Storage_cell deletedCell);
    }

    public class DeleteDataService : IDeleteDataService
    {
        //public async Task DeletePartAsync(Part deletedPart)
        //{
        //    string deletePartBrandQuery = @"
        //        DELETE FROM Part_brand
        //        WHERE Part_code_FK = @PartCode;";

        //    string deletePartQuery = @"
        //        DELETE FROM Part
        //        WHERE Part_code = @PartCode;";

        //    using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
        //    {
        //        await connection.OpenAsync();

        //        using (var transaction = connection.BeginTransaction())
        //        {
        //            try
        //            {
        //                using (var deleteBrandCmd = new SqlCommand(deletePartBrandQuery, connection, transaction))
        //                {
        //                    deleteBrandCmd.Parameters.AddWithValue("@PartCode", deletedPart.Part_code);
        //                    await deleteBrandCmd.ExecuteNonQueryAsync();
        //                }

        //                using (var deletePartCmd = new SqlCommand(deletePartQuery, connection, transaction))
        //                {
        //                    deletePartCmd.Parameters.AddWithValue("@PartCode", deletedPart.Part_code);
        //                    await deletePartCmd.ExecuteNonQueryAsync();
        //                }

        //                await transaction.CommitAsync();
        //            }
        //            catch (Exception)
        //            {
        //                await transaction.RollbackAsync();
        //                throw;
        //            }
        //        }

        //        connection.Close();
        //    }
        //}

        public async Task DeletePartAsync(Part deletedPart)
        {
            string selectImageQuery = @"
                SELECT Image_url FROM Part_image 
                WHERE Part_code_FK = @PartCode;";

            string deleteImageQuery = @"
                DELETE FROM Part_image 
                WHERE Part_code_FK = @PartCode;";

            string deletePartBrandQuery = @"
                DELETE FROM Part_brand
                WHERE Part_code_FK = @PartCode;";

            string deletePartQuery = @"
                DELETE FROM Part
                WHERE Part_code = @PartCode;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string? imageUrl = null;
                        using (var selectImageCmd = new SqlCommand(selectImageQuery, connection, transaction))
                        {
                            selectImageCmd.Parameters.AddWithValue("@PartCode", deletedPart.Part_code);
                            var result = await selectImageCmd.ExecuteScalarAsync();
                            if (result != null && result != DBNull.Value)
                                imageUrl = result.ToString();
                        }

                        using (var deleteImageCmd = new SqlCommand(deleteImageQuery, connection, transaction))
                        {
                            deleteImageCmd.Parameters.AddWithValue("@PartCode", deletedPart.Part_code);
                            await deleteImageCmd.ExecuteNonQueryAsync();
                        }

                        using (var deleteBrandCmd = new SqlCommand(deletePartBrandQuery, connection, transaction))
                        {
                            deleteBrandCmd.Parameters.AddWithValue("@PartCode", deletedPart.Part_code);
                            await deleteBrandCmd.ExecuteNonQueryAsync();
                        }

                        using (var deletePartCmd = new SqlCommand(deletePartQuery, connection, transaction))
                        {
                            deletePartCmd.Parameters.AddWithValue("@PartCode", deletedPart.Part_code);
                            await deletePartCmd.ExecuteNonQueryAsync();
                        }

                        await transaction.CommitAsync();

                        if (!string.IsNullOrEmpty(imageUrl))
                        {
                            string basePath = AppDomain.CurrentDomain.BaseDirectory;
                            string destinationFolder = Path.Combine(basePath, "Resources", "Images");
                            string imagePath = Path.Combine(destinationFolder, imageUrl);

                            if (File.Exists(imagePath))
                            {
                                try
                                {
                                    File.Delete(imagePath);
                                }
                                catch (IOException ioEx)
                                {
                                    Debug.WriteLine($"Не вдалося видалити зображення: {ioEx.Message}");
                                }
                            }
                        }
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

        public async Task DeletePartManufacturerAsync(Part_manufacturer deletedManufacturer)
        {
            string query = @"
                DELETE FROM Part_manufacturer
                WHERE Manufacturer_code = @ManufacturerCode;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ManufacturerCode", deletedManufacturer.Manufacturer_code);

                    await command.ExecuteNonQueryAsync();
                }

                connection.Close();
            }
        }

        public async Task DeleteCarBrandAsync(Car_brand deletedBrand)
        {
            string query = @"
                DELETE FROM Car_brand
                WHERE Brand_code = @BrandCode;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BrandCode", deletedBrand.Brand_code);

                    await command.ExecuteNonQueryAsync();
                }

                connection.Close();
            }
        }

        public async Task DeletePartCategoryAsync(Part_category deletedCategory)
        {
            string query = @"
                DELETE FROM Part_category
                WHERE Category_code = @CategoryCode;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CategoryCode", deletedCategory.Category_code);

                    await command.ExecuteNonQueryAsync();
                }

                connection.Close();
            }
        }

        public async Task DeleteStorageZoneAsync(Storage_zone deletedZone)
        {
            string query = @"
                DELETE FROM Storage_zone
                WHERE Zone_code = @ZoneCode;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ZoneCode", deletedZone.Zone_code);

                    await command.ExecuteNonQueryAsync();
                }

                connection.Close();
            }
        }

        public async Task DeleteSupplierAsync(Supplier deletedSupplier)
        {
            string query = @"
                DELETE FROM Supplier
                WHERE Supplier_code = @SupplierCode;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SupplierCode", deletedSupplier.Supplier_code);

                    await command.ExecuteNonQueryAsync();
                }

                connection.Close();
            }
        }

        public async Task DeleteInvoiceAsync(Invoice deletedInvoice)
        {
            await DeletePartBatchesAsync(deletedInvoice.Invoice_code);
            await DeleteInvoiceLinesAsync(deletedInvoice.Invoice_code);

            string query = @"
                DELETE FROM Invoice
                WHERE Invoice_code = @InvoiceCode;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@InvoiceCode", deletedInvoice.Invoice_code);

                    await command.ExecuteNonQueryAsync();
                }

                connection.Close();
            }
        }

        private async Task DeleteInvoiceLinesAsync(string deletedInvoiceCode)
        {
            string query = @"
                DELETE FROM Invoice_line
                WHERE Invoice_code_FK = @InvoiceCode;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@InvoiceCode", deletedInvoiceCode);

                    await command.ExecuteNonQueryAsync();
                }

                connection.Close();
            }
        }

        private async Task DeletePartBatchesAsync(string deletedInvoiceCode)
        {
            string query = @"
                DELETE FROM Part_batch
                WHERE Invoice_code_FK = @InvoiceCode;";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@InvoiceCode", deletedInvoiceCode);
                    await command.ExecuteNonQueryAsync();
                }

                connection.Close();
            }
        }

        public async Task DeleteCellAsync(Storage_cell deletedCell)
        {
            string query = @"
                DELETE FROM Storage_cell
                WHERE Cell_code = @CellCode AND Zone_code_FK = @ZoneCodeFK";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CellCode", deletedCell.Cell_code);
                    command.Parameters.AddWithValue("@ZoneCodeFK", deletedCell.Zone_code);

                    await command.ExecuteNonQueryAsync();
                }

                connection.Close();
            }
        }
    }
}

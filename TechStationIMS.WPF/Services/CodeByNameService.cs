using Microsoft.Data.SqlClient;
using TechStationIMS.WPF.DataBase;

namespace TechStationIMS.WPF.Services
{
    public interface ICodeByNameService
    {
        Task<string> GetBrandCodeByName(string name);
        Task<string> GetManufacturerCodeByName(string name);
        Task<string> GetCategoryCodeByName(string name);
        Task<string> GetZoneCodeByName(string name);
        Task<string> GetSupplierCodeByName(string name);
        Task<string> GetPartCodeBySKU(string name);
        Task<string> GetPartSKU(string name);
    }

    public class CodeByNameService : ICodeByNameService
    {
        public async Task<string> GetBrandCodeByName(string name)
        {
            return await GetCodeByNameAsync("Car_brand", "Brand_code", "Brand_name", name);
        }

        public async Task<string> GetManufacturerCodeByName(string name)
        {
            return await GetCodeByNameAsync("Part_manufacturer", "Manufacturer_code", "Manufacturer_name", name);
        }

        public async Task<string> GetCategoryCodeByName(string name)
        {
            return await GetCodeByNameAsync("Part_category", "Category_code", "Category_name", name);
        }

        public async Task<string> GetZoneCodeByName(string name)
        {
            return await GetCodeByNameAsync("Storage_zone", "Zone_code", "Zone_name", name);
        }

        public async Task<string> GetSupplierCodeByName(string name)
        {
            return await GetCodeByNameAsync("Supplier", "Supplier_code", "Supplier_name", name);
        }

        public async Task<string> GetPartCodeBySKU(string name)
        {
            int startIndex = name.LastIndexOf('(');
            int endIndex = name.LastIndexOf(')');

            if (startIndex != -1 && endIndex != -1 && startIndex < endIndex - 1)
                name = name.Substring(startIndex + 1, endIndex - startIndex - 1).Trim();
            else
                return null;

            return await GetCodeByNameAsync("Part", "Part_code", "SKU_code", name);
        }

        public async Task<string> GetPartSKU(string name)
        {
            int startIndex = name.LastIndexOf('(');
            int endIndex = name.LastIndexOf(')');
            string sku;

            if (startIndex != -1 && endIndex != -1 && startIndex < endIndex - 1)
                sku = name.Substring(startIndex + 1, endIndex - startIndex - 1).Trim();
            else
                return null;

            return sku;
        }

        private async Task<string> GetCodeByNameAsync(string tableName, string codeColumn, string nameColumn, string nameValue)
        {
            string query = $"SELECT {codeColumn} FROM {tableName} WHERE {nameColumn} = @Name";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", nameValue);

                    object result = await command.ExecuteScalarAsync();

                    if (result != null && result != DBNull.Value)
                        return result.ToString();
                    else
                        throw new InvalidOperationException($"No record found for '{nameValue}' in table '{tableName}'.");
                }
            }
        }
    }
}

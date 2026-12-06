using Microsoft.Data.SqlClient;
using TechStationIMS.WPF.DataBase;

namespace TechStationIMS.WPF.Services
{
    public interface IGenerateCodeService
    {
        Task<string> GeneratePartManufacturerCodeAsync();
        Task<string> GenerateCarBrandCodeAsync();
        Task<string> GeneratePartCodeAsync();
        Task<string> GeneratePartCategoryCodeAsync();
        Task<string> GenerateStorageZoneCodeAsync();
        Task<string> GenerateSupplierCodeAsync();
        Task<string> GenerateInvoiceCodeAsync();
        Task<string> GenerateReservationCodeAsync();
        Task<string> GeneratePartImageCodeAsync();
        Task<string> GenerateBatchCodeAsync(SqlConnection connection, SqlTransaction transaction);
    }

    public class GenerateCodeService : IGenerateCodeService
    {
        public async Task<string> GeneratePartManufacturerCodeAsync()
        {
            int lastId = await GetLastIdFromDatabaseAsync("Part_manufacturer", "Manufacturer_code", "MAN");
            if (lastId == 0)
                return $"MAN00001";
            return $"MAN{(lastId + 1).ToString("D5")}";
        }

        public async Task<string> GenerateCarBrandCodeAsync()
        {
            int lastId = await GetLastIdFromDatabaseAsync("Car_brand", "Brand_code", "BR");
            if (lastId == 0)
                return $"BR000001";
            return $"BR{(lastId + 1).ToString("D6")}";
        }

        public async Task<string> GeneratePartCodeAsync()
        {
            int lastId = await GetLastIdFromDatabaseAsync("Part", "Part_code", "P");
            if (lastId == 0)
                return $"P0000001";
            return $"P{(lastId + 1).ToString("D7")}";
        }

        public async Task<string> GeneratePartCategoryCodeAsync()
        {
            int lastId = await GetLastIdFromDatabaseAsync("Part_category", "Category_code", "CAT");
            if (lastId == 0)
                return $"CAT00001";
            return $"CAT{(lastId + 1).ToString("D5")}";
        }

        public async Task<string> GenerateStorageZoneCodeAsync()
        {
            int lastId = await GetLastIdFromDatabaseAsync("Storage_zone", "Zone_code", "ZONE");
            if (lastId == 0)
                return $"ZONE0001";
            return $"ZONE{(lastId + 1).ToString("D4")}";
        }

        public async Task<string> GenerateSupplierCodeAsync()
        {
            int lastId = await GetLastIdFromDatabaseAsync("Supplier", "Supplier_code", "SUP");
            if (lastId == 0)
                return $"SUP00001";
            return $"SUP{(lastId + 1).ToString("D5")}";
        }

        public async Task<string> GenerateInvoiceCodeAsync()
        {
            int lastId = await GetLastIdFromDatabaseAsync("Invoice", "Invoice_code", "INV");
            if (lastId == 0)
                return $"INV00001";
            return $"INV{(lastId + 1).ToString("D5")}";
        }

        public async Task<string> GenerateReservationCodeAsync()
        {
            int lastId = await GetLastIdFromDatabaseAsync("Part_reservation", "Reservation_code", "RES");
            if (lastId == 0)
                return $"RES000000001";
            return $"RES{(lastId + 1).ToString("D9")}";
        }

        public async Task<string> GenerateBatchCodeAsync(SqlConnection connection, SqlTransaction transaction)
        {
            int lastId = await GetLastIdFromDatabaseAsync(connection, transaction, "Part_batch", "Batch_code", "BAT");
            if (lastId == 0)
                return $"BAT00001";
            return $"BAT{(lastId + 1).ToString("D5")}";
        }

        public async Task<string> GeneratePartImageCodeAsync()
        {
            int lastId = await GetLastIdFromDatabaseAsync("Part_image", "Image_code", "IM");
            if (lastId == 0)
                return $"IM000001";
            return $"IM{(lastId + 1).ToString("D6")}";
        }

        private async Task<int> GetLastIdFromDatabaseAsync(string tableName, string columnName, string prefix)
        {
            string query = $@"
                SELECT MAX({columnName}) AS LastCode 
                FROM {tableName}
                WHERE {columnName} LIKE '{prefix}%';";

            using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    var result = await command.ExecuteScalarAsync();

                    if (result != null && result != DBNull.Value)
                    {
                        string lastCode = result.ToString();
                        return ExtractNumberFromCode(lastCode, prefix);
                    }
                }

                connection.Close();
            }

            return 0;
        }

        private async Task<int> GetLastIdFromDatabaseAsync(SqlConnection connection, SqlTransaction transaction, string tableName, string columnName, string prefix)
        {
            string query = $@"
        SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
        SELECT MAX({columnName}) AS LastCode 
        FROM {tableName}
        WHERE {columnName} LIKE '{prefix}%';";

            using (SqlCommand command = new SqlCommand(query, connection, transaction)) // Передаємо підключення та транзакцію
            {
                var result = await command.ExecuteScalarAsync();
                return result != null && result != DBNull.Value ? ExtractNumberFromCode(result.ToString(), prefix) : 0;
            }
        }

        private int ExtractNumberFromCode(string code, string prefix)
        {
            string numberPart = code.Replace(prefix, "");
            return int.TryParse(numberPart, out int number) ? number : 0;
        }
    }
}

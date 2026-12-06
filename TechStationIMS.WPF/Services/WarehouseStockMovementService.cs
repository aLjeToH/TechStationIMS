using Microsoft.Data.SqlClient;
using System.Data;
using System.Diagnostics;
using TechStationIMS.WPF.DataBase;

namespace TechStationIMS.WPF.Services
{
    public interface IWarehouseStockMovementService
    {
        Task<bool> DistributePartsToCellAsync(string batchCode, string zoneCode, string cellCode, int quantity);
        Task<bool> MovePartsBetweenCellsAsync(string batchCode, string fromZone, string fromCell, string toZone, string toCell, int quantity);
        // Reservation movement
        Task<bool> CreateReservationAsync(string mechanicName, string partCode, int quantity);
        Task<bool> CancelReservationAsync(string reservationCode);
        Task<bool> IssueReservedPartsAsync(string reservationCode);
    }

    public class WarehouseStockMovementService : IWarehouseStockMovementService
    {
        private readonly IGenerateCodeService _generateCodeService;

        public WarehouseStockMovementService(IGenerateCodeService generateCodeService)
        {
            _generateCodeService = generateCodeService;
        }
        public async Task<bool> DistributePartsToCellAsync(string batchCode, string zoneCode, string cellCode, int quantity)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand("DistributePartsToCell", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Batch_code", batchCode);
                    command.Parameters.AddWithValue("@Zone_code", zoneCode);
                    command.Parameters.AddWithValue("@Cell_code", cellCode);
                    command.Parameters.AddWithValue("@Quantity", quantity);

                    try
                    {
                        await command.ExecuteNonQueryAsync();
                        return true;
                    }
                    catch (SqlException ex)
                    {
                        Debug.WriteLine($"Помилка переміщення запчастин: {ex.Message}\n{ex.StackTrace}");
                        return false;
                    }
                }
            }
        }

        public async Task<bool> MovePartsBetweenCellsAsync(string batchCode, string fromZone, string fromCell, string toZone, string toCell, int quantity)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand("MovePartsBetweenCells", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Batch_code", batchCode);
                    command.Parameters.AddWithValue("@From_Zone", fromZone);
                    command.Parameters.AddWithValue("@From_Cell", fromCell);
                    command.Parameters.AddWithValue("@To_Zone", toZone);
                    command.Parameters.AddWithValue("@To_Cell", toCell);
                    command.Parameters.AddWithValue("@Quantity", quantity);

                    try
                    {
                        await command.ExecuteNonQueryAsync();
                        return true;
                    }
                    catch (SqlException ex)
                    {
                        Debug.WriteLine($"Помилка переміщення запчастин: {ex.Message}\n{ex.StackTrace}");
                        return false;
                    }
                }
            }
        }

        public async Task<bool> CreateReservationAsync(string mechanicName, string partCode, int quantity)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand("CreateReservation", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Reservation_code", await _generateCodeService.GenerateReservationCodeAsync());
                    command.Parameters.AddWithValue("@Mechanic_name", mechanicName);
                    command.Parameters.AddWithValue("@Part_code", partCode);
                    command.Parameters.AddWithValue("@Quantity", quantity);

                    try
                    {
                        await command.ExecuteNonQueryAsync();
                        return true;
                    }
                    catch (SqlException ex)
                    {
                        Debug.WriteLine($"Помилка резервування запчастин: {ex.Message}\n{ex.StackTrace}");
                        return false;
                    }
                }
            }
        }

        public async Task<bool> CancelReservationAsync(string reservationCode)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand("CancelReservation", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Reservation_code", reservationCode);

                    try
                    {
                        await command.ExecuteNonQueryAsync();
                        return true;
                    }
                    catch (SqlException ex)
                    {
                        Debug.WriteLine($"Помилка скасування резервування запчастин: {ex.Message}\n{ex.StackTrace}");
                        return false;
                    }
                }
            }
        }

        public async Task<bool> IssueReservedPartsAsync(string reservationCode)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand("IssueReservedParts", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Reservation_code", reservationCode);

                    try
                    {
                        await command.ExecuteNonQueryAsync();
                        return true;
                    }
                    catch (SqlException ex)
                    {
                        Debug.WriteLine($"Помилка видачі запчастин: {ex.Message}\n{ex.StackTrace}");
                        return false;
                    }
                }
            }
        }
    }
}

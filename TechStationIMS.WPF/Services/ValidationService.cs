using TechStationIMS.WPF.MVVM.Model;

namespace TechStationIMS.WPF.Services
{
    public interface IValidationService
    {
        Task<ValidationResult> ValidateUpdateCellAsync(string zoneCode, string cellCode, int maxCapacity);
        Task<ValidationResult> ValidateAddCellAsync(string zoneCode, string cellCode, int maxCapacity);
    }

    public class ValidationService : IValidationService
    {
        private readonly ILoadDataService _loadDataService;

        public ValidationService(ILoadDataService loadDataService)
        {
            _loadDataService = loadDataService;
        }

        public async Task<ValidationResult> ValidateUpdateCellAsync(string zoneCode, string cellCode, int maxCapacity)
        {
            if (string.IsNullOrWhiteSpace(cellCode))
                return ValidationResult.Failure("Поле 'Код' є обов'язковим.");

            if (maxCapacity <= 0)
                return ValidationResult.Failure("Поле 'Місткість' має бути більше 0.");

            Storage_cell existingCell = await _loadDataService.GetStorageCellAsync(zoneCode, cellCode);
            if (existingCell == null)
                return ValidationResult.Failure("Комірку не знайдено.");

            if (maxCapacity < existingCell.Current_capacity)
                return ValidationResult.Failure($"Нова місткість ({maxCapacity}) не може бути меншою за поточну ({existingCell.Current_capacity}).");

            return ValidationResult.Success();
        }

        public async Task<ValidationResult> ValidateAddCellAsync(string zoneCode, string cellCode, int maxCapacity)
        {
            if (string.IsNullOrWhiteSpace(cellCode))
                return ValidationResult.Failure("Поле 'Код' є обов'язковим.");

            if (string.IsNullOrWhiteSpace(zoneCode))
                return ValidationResult.Failure("Поле 'Зона' є обов'язковим.");

            if (maxCapacity <= 0)
                return ValidationResult.Failure("Поле 'Місткість' має бути більше 0.");

            Storage_cell existingCell = await _loadDataService.GetStorageCellAsync(zoneCode, cellCode);
            if (existingCell != null)
                return ValidationResult.Failure("Комірка з таким кодом вже існує в обраній зоні.");

            return ValidationResult.Success();
        }
    }
}

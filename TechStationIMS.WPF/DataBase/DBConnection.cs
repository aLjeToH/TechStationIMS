using Microsoft.Data.SqlClient;
using System.Diagnostics;
using System.IO;

namespace TechStationIMS.WPF.DataBase
{
    public static class DBConnection
    {
        private static string connectionString = GetConnectionStringFromFile();
        private static SqlConnection sqlConnection = new SqlConnection(connectionString);

        private static string GetConnectionStringFromFile()
        {
            try
            {
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ConnectionString.txt");

                if (!File.Exists(filePath))
                    throw new FileNotFoundException($"Файл {filePath} не знайдено.");

                return File.ReadAllText(filePath).Trim();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Помилка при читанні рядка підключення: {ex.Message}");
                return string.Empty;
            }
        }

        public static SqlConnection GetConnection()
        {
            return sqlConnection;
        }

        public static string GetConnectionString()
        {
            return connectionString;
        }
    }
}

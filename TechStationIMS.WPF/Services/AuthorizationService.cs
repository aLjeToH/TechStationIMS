using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using TechStationIMS.WPF.DataBase;

namespace TechStationIMS.WPF.Services
{
    public interface IAuthorizationService
    {
        Task<bool> AuthenticateUserAsync(string login, string password);
    }

    public class AuthorizationService : IAuthorizationService
    {
        public async Task<bool> AuthenticateUserAsync(string login, string password)
        {
            string query = @"SELECT COUNT(*) FROM Users WHERE Login_ = @login COLLATE SQL_Latin1_General_CP1_CS_AS AND Password_ = @password";

            try
            {
                using (var connection = new SqlConnection(DBConnection.GetConnectionString()))
                {
                    await connection.OpenAsync();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@login", login);
                        command.Parameters.Add("@password", SqlDbType.VarBinary, 64).Value = HashPassword(password);

                        int userCount = (int)await command.ExecuteScalarAsync();
                        return userCount > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        private byte[] HashPassword(string password)
        {
            using (SHA512 sha512 = SHA512.Create())
            {
                return sha512.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }
    }
}

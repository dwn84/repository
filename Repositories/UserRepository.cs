using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp6.Repositories.Interfaces;
using WinFormsApp6.Models;

namespace WinFormsApp6.Repositories
{
    public class UserRepository : RepositoryBase<WinFormsApp6.Models.User>, IUserRepository
    {
        public UserRepository(string connectionString) : base(connectionString) { }

        public async Task<WinFormsApp6.Models.User> GetUserByEmailAsync(string email)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT * FROM Users WHERE Email = @Email";
                command.Parameters.AddWithValue("@Email", email);
                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        var user = new WinFormsApp6.Models.User();
                        MapDataReaderToEntity(reader, user);
                        return user;
                    }
                }
            }
            return null;
        }

       
    }
}

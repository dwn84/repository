using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp6.Repositories.Interfaces;

namespace WinFormsApp6.Repositories
{
    public abstract class RepositoryBase<T> : IRepository<T> where T : class, new()
    {
        protected readonly string _connectionString;

        public RepositoryBase(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            var entities = new List<T>();
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = connection.CreateCommand();
                command.CommandText = $"SELECT * FROM {typeof(T).Name}s";
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var entity = new T();
                        MapDataReaderToEntity(reader, entity);
                        entities.Add(entity);
                    }
                }
            }
            return entities;
        }

        public async Task<T> GetByIdAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = connection.CreateCommand();
                command.CommandText = $"SELECT * FROM {typeof(T).Name}s WHERE Id = @Id";
                command.Parameters.AddWithValue("@Id", id);
                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        var entity = new T();
                        MapDataReaderToEntity(reader, entity);
                        return entity;
                    }
                }
            }
            return null;
        }

        public async Task<int> AddAsync(T entity)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = connection.CreateCommand();
                command.CommandText = GenerateInsertSql(entity);
                AddParametersToCommand(command, entity);
                return await command.ExecuteNonQueryAsync();
            }
        }

        public async Task<int> UpdateAsync(T entity)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = connection.CreateCommand();
                command.CommandText = GenerateUpdateSql(entity);
                AddParametersToCommand(command, entity);
                return await command.ExecuteNonQueryAsync();
            }
        }

        public async Task<int> DeleteAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var command = connection.CreateCommand();
                command.CommandText = $"DELETE FROM {typeof(T).Name}s WHERE Id = @Id";
                command.Parameters.AddWithValue("@Id", id);
                return await command.ExecuteNonQueryAsync();
            }
        }

        protected void MapDataReaderToEntity(SqlDataReader reader, T entity)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                string columnName = reader.GetName(i);
                PropertyInfo property = entity.GetType().GetProperty(columnName, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                if (property != null && !reader.IsDBNull(i))
                {
                    object value = reader.GetValue(i);
                    property.SetValue(entity, value);
                }
            }
        }

        protected string GenerateInsertSql(T entity)
        {
            var properties = entity.GetType().GetProperties();
            var columns = string.Join(", ", properties.Select(p => p.Name));
            var parameters = string.Join(", ", properties.Select(p => $"@{p.Name}"));
            return $"INSERT INTO {typeof(T).Name}s ({columns}) VALUES ({parameters})";
        }

        protected string GenerateUpdateSql(T entity)
        {
            var properties = entity.GetType().GetProperties().Where(p => p.Name != "Id");
            var setClauses = string.Join(", ", properties.Select(p => $"{p.Name} = @{p.Name}"));
            return $"UPDATE {typeof(T).Name}s SET {setClauses} WHERE Id = @Id";
        }

        protected void AddParametersToCommand(SqlCommand command, T entity)
        {
            foreach (var property in entity.GetType().GetProperties())
            {
                object value = property.GetValue(entity);
                command.Parameters.AddWithValue($"@{property.Name}", value ?? DBNull.Value);
            }
        }
    }
}

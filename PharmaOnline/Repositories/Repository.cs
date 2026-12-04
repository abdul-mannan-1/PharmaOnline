using Dapper;
using Microsoft.Data.SqlClient;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace PharmaOnline.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly string _connectionString;
    protected readonly string _tableName;

    public Repository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection not found.");
        _tableName = typeof(T).Name + "s";
    }

    protected SqlConnection CreateConnection() => new(_connectionString);

    public virtual async Task<IEnumerable<T>> GetAllAsync()
    {
        using var conn = CreateConnection();
        return await conn.QueryAsync<T>($"SELECT * FROM {_tableName}");
    }

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        using var conn = CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<T>(
            $"SELECT * FROM {_tableName} WHERE Id = @Id", new { Id = id });
    }

    public virtual async Task<int> AddAsync(T entity)
    {
        var props = GetColumnProperties();
        var columns = string.Join(", ", props.Select(p => p.Name));
        var parameters = string.Join(", ", props.Select(p => "@" + p.Name));

        using var conn = CreateConnection();
        return await conn.ExecuteScalarAsync<int>(
            $"INSERT INTO {_tableName} ({columns}) VALUES ({parameters}); SELECT CAST(SCOPE_IDENTITY() AS int);",
            entity);
    }

    public virtual async Task UpdateAsync(T entity)
    {
        var props = GetColumnProperties();
        var setClause = string.Join(", ", props.Select(p => $"{p.Name} = @{p.Name}"));

        using var conn = CreateConnection();
        await conn.ExecuteAsync(
            $"UPDATE {_tableName} SET {setClause} WHERE Id = @Id",
            entity);
    }

    public virtual async Task DeleteAsync(int id)
    {
        using var conn = CreateConnection();
        await conn.ExecuteAsync(
            $"DELETE FROM {_tableName} WHERE Id = @Id", new { Id = id });
    }

    private static List<PropertyInfo> GetColumnProperties()
    {
        return typeof(T).GetProperties()
            .Where(p => p.Name != "Id" && !Attribute.IsDefined(p, typeof(NotMappedAttribute)))
            .Where(p =>
            {
                var type = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType;
                return type.IsPrimitive || type == typeof(string) || type == typeof(decimal) || type == typeof(DateTime);
            })
            .ToList();
    }
}

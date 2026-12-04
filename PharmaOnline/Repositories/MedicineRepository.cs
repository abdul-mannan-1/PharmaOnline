using Dapper;
using PharmaOnline.Models;

namespace PharmaOnline.Repositories;

public class MedicineRepository : Repository<Medicine>, IMedicineRepository
{
    public MedicineRepository(IConfiguration configuration) : base(configuration)
    {
    }

    public override async Task<IEnumerable<Medicine>> GetAllAsync()
    {
        using var conn = CreateConnection();
        return await conn.QueryAsync<Medicine>("SELECT * FROM Medicines ORDER BY Name");
    }

    public async Task<IEnumerable<Medicine>> SearchAsync(string query)
    {
        using var conn = CreateConnection();
        return await conn.QueryAsync<Medicine>(
            @"SELECT * FROM Medicines
              WHERE Name LIKE @q OR GenericName LIKE @q OR Category LIKE @q
              ORDER BY Name",
            new { q = $"%{query}%" });
    }

    public async Task<IEnumerable<Medicine>> GetByCategoryAsync(string category)
    {
        using var conn = CreateConnection();
        return await conn.QueryAsync<Medicine>(
            "SELECT * FROM Medicines WHERE Category = @Category ORDER BY Name",
            new { Category = category });
    }
}

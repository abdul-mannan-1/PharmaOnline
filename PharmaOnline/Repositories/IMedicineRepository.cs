using PharmaOnline.Models;

namespace PharmaOnline.Repositories;

public interface IMedicineRepository : IRepository<Medicine>
{
    Task<IEnumerable<Medicine>> SearchAsync(string query);
    Task<IEnumerable<Medicine>> GetByCategoryAsync(string category);
}

using PharmaOnline.Models;
using PharmaOnline.Repositories;
using Xunit;

namespace PharmaOnline.Tests;

// Beginner-level Unit Tests for a single Repository (CRUD: Create, Read, Update, Delete)
public class RepositoryCrudTests
{
    // Simple in-memory fake repository implementing IRepository<Medicine>
    // so unit tests run fast without needing a real SQL Server database.
    private class FakeMedicineRepository : IRepository<Medicine>
    {
        private readonly List<Medicine> _items = new();
        private int _nextId = 1;

        public Task<int> AddAsync(Medicine entity)
        {
            entity.Id = _nextId++;
            _items.Add(entity);
            return Task.FromResult(entity.Id);
        }

        public Task<Medicine?> GetByIdAsync(int id)
        {
            var item = _items.FirstOrDefault(m => m.Id == id);
            return Task.FromResult(item);
        }

        public Task<IEnumerable<Medicine>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Medicine>>(_items.ToList());
        }

        public Task UpdateAsync(Medicine entity)
        {
            var existing = _items.FirstOrDefault(m => m.Id == entity.Id);
            if (existing != null)
            {
                existing.Name = entity.Name;
                existing.Category = entity.Category;
                existing.Price = entity.Price;
                existing.Stock = entity.Stock;
            }
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var existing = _items.FirstOrDefault(m => m.Id == id);
            if (existing != null)
            {
                _items.Remove(existing);
            }
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task Create_AddAsync_ShouldAddMedicine()
    {
        var repo = new FakeMedicineRepository();
        var med = new Medicine { Name = "Panadol", Category = "Painkiller", Price = 50, Stock = 10 };

        var id = await repo.AddAsync(med);
        var saved = await repo.GetByIdAsync(id);

        Assert.NotNull(saved);
        Assert.Equal("Panadol", saved!.Name);
    }

    [Fact]
    public async Task Read_GetAllAsync_ShouldReturnAllMedicines()
    {
        var repo = new FakeMedicineRepository();
        await repo.AddAsync(new Medicine { Name = "Panadol", Category = "Painkiller", Price = 50, Stock = 10 });
        await repo.AddAsync(new Medicine { Name = "Brufen", Category = "Painkiller", Price = 80, Stock = 5 });

        var all = await repo.GetAllAsync();

        Assert.Equal(2, all.Count());
    }

    [Fact]
    public async Task Update_UpdateAsync_ShouldModifyMedicine()
    {
        var repo = new FakeMedicineRepository();
        var id = await repo.AddAsync(new Medicine { Name = "Panadol", Category = "Painkiller", Price = 50, Stock = 10 });

        var med = await repo.GetByIdAsync(id);
        med!.Price = 75;
        await repo.UpdateAsync(med);

        var updated = await repo.GetByIdAsync(id);
        Assert.Equal(75, updated!.Price);
    }

    [Fact]
    public async Task Delete_DeleteAsync_ShouldRemoveMedicine()
    {
        var repo = new FakeMedicineRepository();
        var id = await repo.AddAsync(new Medicine { Name = "Panadol", Category = "Painkiller", Price = 50, Stock = 10 });

        await repo.DeleteAsync(id);
        var deleted = await repo.GetByIdAsync(id);

        Assert.Null(deleted);
    }
}

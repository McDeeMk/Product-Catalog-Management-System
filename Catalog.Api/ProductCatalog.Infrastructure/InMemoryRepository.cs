using ProductCatalog.Core.Interfaces;
using ProductCatalog.Core.Models;

namespace ProductCatalog.Infrastructure.Repositories
{
    public class InMemoryRepository<T> : IRepository<T> where T : IEntity
    {
        private readonly List<T> _items = new();
        public Task<IEnumerable<T>> GetAllAsync() => Task.FromResult(_items.AsEnumerable());
        public Task<T?> GetByIdAsync(int id) => Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
        public Task AddAsync(T entity)
        {
            int newId = _items.Count > 0 ? _items.Max(x => x.Id) + 1 : 1; 
            entity.Id = newId;
            _items.Add(entity); 
            return Task.CompletedTask;
        }
        public Task UpdateAsync(T entity, int id) {
            var existing = _items.FirstOrDefault(x => x.Id == entity.Id); 
            if (existing != null) 
            { 
              _items.Remove(existing); 
              _items.Add(entity); 
            }
            return Task.CompletedTask;
        }
        public Task DeleteAsync(int id) {
            var item = _items.FirstOrDefault(x => x.Id == id); if (item != null) 
            _items.Remove(item); 
            return Task.CompletedTask;
        }
        public Task GetByFilterWithPagination(ProductRequestDto request) { return Task.CompletedTask; }
    }
}

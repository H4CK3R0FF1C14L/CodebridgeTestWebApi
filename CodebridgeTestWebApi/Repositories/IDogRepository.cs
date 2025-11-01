using CodebridgeTestWebApi.Models;

namespace CodebridgeTestWebApi.Repositories
{
    public interface IDogRepository
    {
        public Task AddAsync(Dog dog);
        public Task<List<Dog>> GetAllAsync();
        public Task<Dog?> GetByNameAsync(string name);
        public Task SaveChangesAsync();
        public IQueryable<Dog> Query();
    }
}

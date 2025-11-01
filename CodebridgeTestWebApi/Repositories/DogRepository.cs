using CodebridgeTestWebApi.Data;
using CodebridgeTestWebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CodebridgeTestWebApi.Repositories
{
    public class DogRepository : IDogRepository
    {
        private readonly ApplicationDbContext _applicationDbContext;

        public DogRepository(ApplicationDbContext applicationDbContext) 
        { 
            _applicationDbContext = applicationDbContext; 
        }

        public async Task AddAsync(Dog dog) 
            => await _applicationDbContext.Dogs.AddAsync(dog);

        public IQueryable<Dog> Query() 
            => _applicationDbContext.Dogs.AsNoTracking();

        public async Task<List<Dog>> GetAllAsync() 
            => await _applicationDbContext.Dogs.AsNoTracking().ToListAsync();

        public async Task<Dog?> GetByNameAsync(string name) 
            => await _applicationDbContext.Dogs.FirstOrDefaultAsync(d => d.Name.ToLower() == name.ToLower());

        public async Task SaveChangesAsync() 
            => await _applicationDbContext.SaveChangesAsync();
    }
}

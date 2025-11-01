using CodebridgeTestWebApi.DTOs;
using CodebridgeTestWebApi.Models;
using CodebridgeTestWebApi.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace CodebridgeTestWebApi.Services
{
    public class DogService : IDogService 
    {
        private readonly IDogRepository _dogRepository;

        public DogService(IDogRepository dogRepository) 
        { 
            _dogRepository = dogRepository; 
        }

        public async Task<IEnumerable<DogDto>> QueryDogsAsync(string? attribute, string? order, int pageNumber, int pageSize)
        {
            IQueryable<Dog> query = _dogRepository.Query();

            bool isDesc = string.Equals(order, "desc", StringComparison.OrdinalIgnoreCase);
            string attributes = attribute?.Replace("_", "").ToLowerInvariant() ?? "";

            query = attributes switch
            {
                "name" => isDesc ? query.OrderByDescending(d => d.Name)
                                 : query.OrderBy(d => d.Name),

                "color" => isDesc ? query.OrderByDescending(d => d.Color)
                                  : query.OrderBy(d => d.Color),

                "taillength" => isDesc ? query.OrderByDescending(d => d.TailLength)
                                       : query.OrderBy(d => d.TailLength),

                "weight" => isDesc ? query.OrderByDescending(d => d.Weight)
                                   : query.OrderBy(d => d.Weight),

                _ => query.OrderBy(d => d.Id)
            };

            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;

            query = query.Skip((pageNumber - 1) * pageSize).Take(pageSize);

            List<Dog> list = await query.ToListAsync();

            return list.Select(d => new DogDto
            {
                Name = d.Name,
                Color = d.Color.Replace(" ", "").Replace("&", "&"), // spec asked `red&amber` and `black&white`
                TailLength = d.TailLength,
                Weight = d.Weight
            });
        }

        public async Task<DogDto> CreateDogAsync(CreateDogDto createDogDto)
        {
            if (createDogDto == null)
                throw new ArgumentNullException(nameof(createDogDto));

            if (string.IsNullOrWhiteSpace(createDogDto.Name))
                throw new ArgumentException("Name is required");

            if (!createDogDto.TailLength.HasValue)
                throw new ArgumentException("Tail length is required");

            if (!createDogDto.Weight.HasValue)
                throw new ArgumentException("Weight is required");

            if (createDogDto.TailLength < 0)
                throw new ArgumentException("Tail length must be non-negative");

            Dog? existing = await _dogRepository.GetByNameAsync(createDogDto.Name);
            if (existing != null)
                throw new DuplicateNameException($"Dog with name '{createDogDto.Name}' already exists");

            Dog dog = new Dog
            {
                Name = createDogDto.Name.Trim(),
                Color = createDogDto.Color?.Trim() ?? string.Empty,
                TailLength = createDogDto.TailLength.Value,
                Weight = createDogDto.Weight.Value
            };

            await _dogRepository.AddAsync(dog);
            await _dogRepository.SaveChangesAsync();

            return new DogDto
            {
                Name = dog.Name,
                Color = dog.Color.Replace(" ", "").Replace("&", "&"),
                TailLength = dog.TailLength,
                Weight = dog.Weight
            };
        }
    }
}

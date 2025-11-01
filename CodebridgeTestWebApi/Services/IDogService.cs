using CodebridgeTestWebApi.DTOs;

namespace CodebridgeTestWebApi.Services
{
    public interface IDogService
    {
        public Task<IEnumerable<DogDto>> QueryDogsAsync(string? attribute, string? order, int pageNumber, int pageSize);
        public Task<DogDto> CreateDogAsync(CreateDogDto createDogDto);
    }
}

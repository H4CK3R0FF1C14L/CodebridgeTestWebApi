using CodebridgeTestWebApi.DTOs;
using CodebridgeTestWebApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CodebridgeTestWebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DogsController : ControllerBase
    {
        private readonly IDogService _dogService;
        public DogsController(IDogService dogService) 
        { 
            _dogService = dogService; 
        }

        [HttpGet("/ping")]
        public IActionResult Ping() 
            => Ok("Dogshouseservice.Version1.0.1");

        [HttpGet("/dogs")]
        public async Task<IActionResult> GetDogs([FromQuery] string? attribute = null, [FromQuery] string? order = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
            => Ok(await _dogService.QueryDogsAsync(attribute, order, pageNumber, pageSize));
        
        [HttpPost("/dog")]
        public async Task<IActionResult> CreateDog([FromBody] CreateDogDto createDogDto)
        {
            DogDto dogDto = await _dogService.CreateDogAsync(createDogDto);
            return CreatedAtAction(nameof(GetDogs), new { name = dogDto.Name }, dogDto);
        }
    }
}

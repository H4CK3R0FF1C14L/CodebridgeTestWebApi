using CodebridgeTestWebApi.Data;
using CodebridgeTestWebApi.DTOs;
using CodebridgeTestWebApi.Models;
using CodebridgeTestWebApi.Repositories;
using CodebridgeTestWebApi.Services;
using Microsoft.EntityFrameworkCore;
using Moq;
using System.Data;
using Xunit;

namespace CodebridgeTestWebApi.Tests
{
    public class DogServiceTests
    {
        [Fact]
        public async Task CreateDog_DuplicateName_Throws()
        {
            Mock<IDogRepository> dogRepostioryMock = new Mock<IDogRepository>();
            dogRepostioryMock.Setup(r => r.GetByNameAsync(It.IsAny<string>())).ReturnsAsync(new Dog { Name = "Neo" });
            DogService dogService = new DogService(dogRepostioryMock.Object);

            await Assert.ThrowsAsync<DuplicateNameException>(async () =>
            {
                await dogService.CreateDogAsync(new CreateDogDto { Name = "Neo", Color = "red", TailLength = 10, Weight = 10 });
            });
        }


        [Fact]
        public async Task CreateDog_NegativeTail_ThrowsArgument()
        {
            Mock<IDogRepository> dogRepostioryMock = new Mock<IDogRepository>();
            dogRepostioryMock.Setup(r => r.GetByNameAsync(It.IsAny<string>())).ReturnsAsync((Dog?)null);
            DogService dogService = new DogService(dogRepostioryMock.Object);

            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await dogService.CreateDogAsync(new CreateDogDto { Name = "Buddy", Color = "black", TailLength = -1, Weight = 10 });
            });
        }


        [Fact]
        public async Task QueryDogs_SortingAndPaging_Works()
        {
            string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=DogsTestDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

            DbContextOptions<ApplicationDbContext> options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            using (ApplicationDbContext applicationDbContext = new ApplicationDbContext(options))
            {
                applicationDbContext.Database.EnsureDeleted();
                applicationDbContext.Database.EnsureCreated();
            }

            using (var applicationDbContext = new ApplicationDbContext(options))
            {
                applicationDbContext.Dogs.AddRange(
                    new Dog { Name = "A", Color = "c1", TailLength = 5, Weight = 5 },
                    new Dog { Name = "B", Color = "c2", TailLength = 2, Weight = 10 }
                );
                applicationDbContext.SaveChanges();
            }

            using (ApplicationDbContext applicationDbContext = new ApplicationDbContext(options))
            {
                DogRepository dogRepository = new DogRepository(applicationDbContext);
                DogService dogService = new DogService(dogRepository);

                IEnumerable<DogDto> result = await dogService.QueryDogsAsync("weight", "desc", 1, 10);

                Assert.Equal("B", result.First().Name);
            }
        }
    }
}

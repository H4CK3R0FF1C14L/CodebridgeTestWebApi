using CodebridgeTestWebApi.Models;

namespace CodebridgeTestWebApi.Data
{
    public class ApplicationDbInitializer
    {
        public static void Initialize(ApplicationDbContext applicationDbContext)
        {
            if (!applicationDbContext.Dogs.Any())
            {
                applicationDbContext.Dogs.Add(new Dog { Name = "Neo", Color = "red & amber", TailLength = 22, Weight = 32 });
                applicationDbContext.Dogs.Add(new Dog { Name = "Jessy", Color = "black & white", TailLength = 7, Weight = 14 });
                applicationDbContext.SaveChanges();
            }
        }
    }
}

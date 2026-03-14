using GymManagmentDAL.Data.Contexts;
using GymManagmentDAL.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GymManagmentDAL.Data.DataSeeding
{
    public static class GymDbContextSeed
    {
        public static bool SeedData(GymDbContext dbContext)
        {
            try
            {
                var hasPlans = dbContext.Plans.Any();
                var hasCategories = dbContext.Categories.Any();
                if (hasPlans && hasCategories) return false;
                if (!hasPlans)
                {
                    var plans = LoadData<Plan>("Plans.json");
                    if (plans.Any())
                        dbContext.Plans.AddRange(plans);
                }
                if (!hasCategories)
                {
                    var categories = LoadData<Category>("Categories.json");
                    if (categories.Any())
                        dbContext.Categories.AddRange(categories);
                }
                return dbContext.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return false;
            }
        }
        private static List<T> LoadData<T>(string fileName)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Files", fileName);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"The file {fileName} was not found at path {filePath}");
            }
            var jsonData = File.ReadAllText(filePath);
            var Options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<List<T>>(jsonData, Options)??[];
        }
        
    }
}

using InventorySales.MVC.Models.Domain;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace InventorySales.MVC.Helpers
{
    public static class SqlSeeder
    {
        public static async Task ExecuteSqlScriptsFromEmbeddedResources(IServiceProvider services, string resourceNamespace)
        {
            using var scope = services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

            // Get all embedded resources
            var assembly = Assembly.GetExecutingAssembly();
            var resourceNames = assembly.GetManifestResourceNames()
                                        .Where(r => r.StartsWith(resourceNamespace) && r.EndsWith(".sql"));

            foreach (var resourceName in resourceNames)
            {
                using var stream = assembly.GetManifestResourceStream(resourceName);
                using var reader = new StreamReader(stream ?? throw new InvalidOperationException($"Resource {resourceName} not found"));
                var sql = await reader.ReadToEndAsync();

                // Execute the SQL script
                await dbContext.Database.ExecuteSqlRawAsync(sql);
            }
        }
    }
}

using Microsoft.EntityFrameworkCore;

namespace EFCore_CodeFirst.Db
{
    // Slide 17 - Registering the DbContext as a service
    public static class DbServiceExtension
    {
        public static void AddDatabaseService(this IServiceCollection services, string connectionString)
            => services.AddDbContext<CodeFirstDemoContext>(options => options.UseSqlServer(connectionString));
    }
}

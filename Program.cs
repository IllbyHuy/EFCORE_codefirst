using EFCore_CodeFirst;
using EFCore_CodeFirst.Db;
using EFCore_CodeFirst.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Slide 19 - Modifying the Startup class (ConfigureServices)
builder.Services.AddTransient<IPlayerService, PlayerService>();

// Slide 17 - Registering the DbContext as a service (dùng extension method DbServiceExtension)
// Slide 19 - Setting the database ConnectionString
builder.Services.AddDatabaseService(
    builder.Configuration.GetConnectionString("CodeFirstDemoDb"));

builder.Services.AddControllers();

// Slide 23 - Auto mapping (AutoMapper)
builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Tự động apply migration khi khởi động (tiện cho dev)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CodeFirstDemoContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "EFCore CodeFirst v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

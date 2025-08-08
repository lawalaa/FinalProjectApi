using Microsoft.EntityFrameworkCore;
using FinalProjectApi.Data;

var builder = WebApplication.CreateBuilder(args);

// MVC controllers
builder.Services.AddControllers();

// EF Core (SQLite local DB)
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite("Data Source=finalproject.db"));

// NSwag (OpenAPI/Swagger UI)
builder.Services.AddOpenApiDocument(cfg =>
{
    cfg.Title = "FinalProjectApi";
});

var app = builder.Build();

app.UseHttpsRedirection();
app.MapControllers();

// NSwag middleware
app.UseOpenApi();    
app.UseSwaggerUi();  
app.Run();

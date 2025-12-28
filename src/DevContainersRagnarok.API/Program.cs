using Microsoft.EntityFrameworkCore;
using DevContainersRagnarok.API.Data;
using DevContainersRagnarok.API.Endpoints;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configurar Entity Framework Core con SQL Server
builder.Services.AddDbContext<RagnarokDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

WebApplication app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Mapear endpoints
app.MapCharacterEndpoints();
app.MapQueryEndpoints();

app.Run();

using MyInternProject.Data;
using MyInternProject.Middleware;
using MyInternProject.Repositories;
using MyInternProject.Services;

var builder = WebApplication.CreateBuilder(args);


//  Asp.net provide class (connection string) for Anything 
builder.Services.AddSingleton<DatabaseConnection>();

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
// تم ربطها ب البايب لاين
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();

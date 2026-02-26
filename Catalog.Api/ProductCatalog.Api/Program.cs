using Microsoft.OpenApi;
using ProductCatalog.Api.Middleware;
using ProductCatalog.Api.Serialization;
using ProductCatalog.Core.Interfaces;
using ProductCatalog.Core.Models;
using ProductCatalog.Core.Utilities;
using ProductCatalog.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IRepository<ProductDto>, InMemoryRepository<ProductDto>>(); 
builder.Services.AddSingleton<IRepository<CategoryDto>, InMemoryRepository<CategoryDto>>();
builder.Services.AddScoped<GenericFuzzySearchEngine<ProductDto>>();
builder.Services.AddScoped<GenericFuzzySearchEngine<CategoryDto>>();
builder.Services.AddCors(options => { options.AddPolicy("AllowAll", builder => builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()); });
builder.Services.AddControllers().AddJsonOptions(
    options =>
    {
        options.JsonSerializerOptions.Converters.Add(new ProductDtoJsonConverter());
    });

// Swagger/OpenAPI setup
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Product Catalog API",
        Version = "v1",
        Description = "API for managing products and categories"
    });
});

var app = builder.Build();

app.UseMiddleware<RequestLoggingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Product Catalog API v1");
        c.RoutePrefix = string.Empty; // Swagger UI at root
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();

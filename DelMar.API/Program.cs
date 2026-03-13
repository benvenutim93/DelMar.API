using DelMar.API.DAL;
using DelMar.API.DAL.Interfaces;
using DelMar.API.DAL.Repositories;
using DelMar.API.Mappings;
using DelMar.API.Models;
using DelMar.API.Services;
using DelMar.API.Services.Interfaces;
using DelMar.API.Validadores;
using DelMar.API.Validadores.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

#region DB Connection - UOW - Repositorios

var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<DelMarContext>(opt => opt.UseSqlServer(connectionString));

builder.Services.AddScoped<IDelMarUOW, DelMarUOW>();
builder.Services.AddScoped<IGenericRepository<Articulo>, GenericRepository<Articulo>>();

#endregion

#region Services

builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IProveedorService, ProveedorService>();
builder.Services.AddScoped<IArticuloService, ArticuloService>();

#endregion

#region Validadores

builder.Services.AddScoped<ICategoriaValidador, CategoriaValidador>();
builder.Services.AddScoped<IProveedorValidador, ProveedorValidador>();
builder.Services.AddScoped<IArticuloValidador, ArticuloValidador>();

#endregion

#region Mappers

builder.Services.AddAutoMapper(typeof(ArticuloMappingProfile));
builder.Services.AddAutoMapper(typeof(CategoriaMappingProfile));
builder.Services.AddAutoMapper(typeof(ProveedorMappingProfile));

#endregion



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

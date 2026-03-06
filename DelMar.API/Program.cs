using DelMar.API.DAL;
using DelMar.API.DAL.Interfaces;
using DelMar.API.DAL.Repositories;
using DelMar.API.Models;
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

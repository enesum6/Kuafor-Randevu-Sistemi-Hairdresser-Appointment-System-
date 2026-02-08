using Microsoft.EntityFrameworkCore;
using Web_Api.Models;
using Web_Api.Services;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");


// DbContext'i servislere kaydetme
builder.Services.AddDbContext<RandevuContext>(options =>
    options.UseSqlServer(connectionString));
// Add services to the container.
builder.Services.AddScoped<IRandevuService,RandevuService>();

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

app.UseAuthorization();

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage(); 
   
}

app.Run();

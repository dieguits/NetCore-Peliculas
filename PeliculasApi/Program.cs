using Microsoft.EntityFrameworkCore;
using PeliculasApi;
using PeliculasApi.Utilities;
using AutoMapper; // Ensure AutoMapper namespace is included  

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.  

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi  
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Fix for CS1503: Use an Action<IMapperConfigurationExpression> instead of typeof(AutoMapperProfiles)  
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<AutoMapperProfiles>();
});

builder.Services.AddDbContext<ApplicationDBContext>(options =>
    options.UseSqlServer("name=DefaultConnection")
);

builder.Services.AddOutputCache(options =>
{
    options.DefaultExpirationTimeSpan = TimeSpan.FromSeconds(60);
});

//Injection dependency

//Origins
var allowOrigins = builder.Configuration.GetValue<string>("AllowedOrigins")!.Split(",");

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(optionsCors =>
    {
        optionsCors.WithOrigins(allowOrigins).AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

app.UseCors();

app.UseOutputCache();

app.UseAuthorization();

app.MapControllers();

app.Run();

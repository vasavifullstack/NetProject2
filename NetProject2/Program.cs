using Introduction.Controllers;
using Introduction.Interfaces;
using Introduction.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
//builder.Services.AddScoped<IEmployeeV2Repositoty, InMemoryEmployeeRepositoty>();
// IemployeeV2Repositoty  repo = new InMemoryEmployeeRepositoty();
//addsingleton
//addtransistent
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<ISingletonCoffee, CoffeeService>();

//builder.Services.AddScoped<IScopedCoffee, CoffeeService>();


//builder.Services.AddTransient<ITransientCoffee, CoffeeService>();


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

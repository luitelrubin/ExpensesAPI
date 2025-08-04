using Expenses.API.Data;
using Expenses.API.Data.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = "server=localhost;port=3306;user=enterusername;password=enterpassword;database=enterdb";
var serverVersion = new MySqlServerVersion(new Version(9, 3, 0));

builder.Services.AddDbContext<AppDbContext>(opt => opt.UseMySql(connectionString, serverVersion).LogTo(Console.WriteLine, LogLevel.Information));
builder.Services.AddScoped<ITransactionService, TransactionsService>();
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

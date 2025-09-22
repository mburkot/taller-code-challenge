using CodeChallenge.Data;
using CodeChallenge.Extensions;
using CodeChallenge.Extensions.Middlewares;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Using InMemory
builder.Services.AddDbContext<ReportContext>(opt => opt.UseInMemoryDatabase("Reporting Database"));

// Using Secret provider
//var secretProvider = new LocalSecretProvider();
//builder.Services.AddDbContext<ReportContext>(async opt => opt.UseSqlServer(await secretProvider.GetSecretAsync("conn")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseMiddleware(typeof(GlobalApiExceptionHandler));

app.UseAuthorization();

app.MapControllers();

app.Run();

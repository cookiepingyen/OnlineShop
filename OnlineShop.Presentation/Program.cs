using Microsoft.Extensions.DependencyInjection;
using OnlineShop.Infrastructure.Persistence;
using OnlineShop.Infrastructure;
using OnlineShop.Application;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOnlineShopDBRegistration(builder.Configuration);
builder.Services.AddOnlineShopInfrastructureRegistration(builder.Configuration);
builder.Services.AddOnlineShopApplicationRegistration(builder.Configuration);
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

app.Run();

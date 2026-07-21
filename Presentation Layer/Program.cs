using BLL;
using DAL.Interfaces;
using DAL.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//  ”ÃÌ· «·‹ Repository Ê«·‹ Service ›Ì «·‹ DI Container

builder.Services.AddScoped<IWalletRepository>(provider =>
    new WalletRepository(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<WalletService>();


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

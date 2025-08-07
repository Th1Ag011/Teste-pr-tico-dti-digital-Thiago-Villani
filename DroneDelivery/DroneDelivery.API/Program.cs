using DroneDelivery.Application.Interfaces;
using DroneDelivery.Application.Services;
using DroneDelivery.Domain.Interfaces;
using DroneDelivery.Infrastructure.Data;
using DroneDelivery.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// --- Adiciona serviços ao contêiner ---

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(doc =>
{
    doc.SwaggerDoc("v1", new()
    {
        Title = "Drone Delivery API",
        Version = "V1",
        Description = "API - Gerenciamento de Entregas Via Drone",
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("PoliticaCors", policy =>
    {
        policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod();
    });
});


builder.Services.AddDbContext<DroneDeliveryDb>(connection =>
                                 connection.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IDroneRepository, DroneRepository>();
builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();
builder.Services.AddScoped<IVooRepository, VooRepository>();
builder.Services.AddScoped<IDroneService, DroneService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<IVooService, VooService>();
builder.Services.AddScoped<IModeloDroneRepository, ModeloDroneRepository>();
builder.Services.AddScoped<IModeloDroneService, ModeloDroneService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("PoliticaCors");
app.UseAuthorization();
app.MapControllers();

app.Run();

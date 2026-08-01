using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SistemaVentasDW.Worker;
using SistemaVentasDW.Worker.Extractors;
using SistemaVentasDW.Worker.Interfaces;
using SistemaVentasDW.Worker.Services;
using SistemaVentasDW.Worker.DAOs;
using SistemaVentasDW.Worker.DataBase;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<ConexionSQL>();

builder.Services.AddSingleton<DaoCliente>();
builder.Services.AddSingleton<DaoProducto>();
builder.Services.AddSingleton<DaoPedido>();
builder.Services.AddSingleton<DaoDetallePedido>();
builder.Services.AddSingleton<DaoFactVentas>();

builder.Services.AddSingleton<ETLService>();
builder.Services.AddSingleton<IExtractor, DatabaseExtractor>();
builder.Services.AddSingleton<DatabaseExtractor>();

builder.Services.AddHostedService<Worker>();



var host = builder.Build();
host.Run();

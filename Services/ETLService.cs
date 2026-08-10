using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CsvHelper;
using SistemaVentasDW.Worker.Modelos;
using SistemaVentasDW.Worker.DAOs;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using SistemaVentasDW.Worker.Extractors;

namespace SistemaVentasDW.Worker.Services
{
    public class ETLService
    {
        private readonly DatabaseExtractor databaseExtractor;
        private readonly DaoCliente daoCliente;
        private readonly DaoProducto daoProducto;
        private readonly DaoFactVentas daoFactVentas;
        private readonly ILogger<ETLService> logger;

        public ETLService(
            DatabaseExtractor databaseExtractor,
            DaoCliente daoCliente,
            DaoProducto daoProducto,
            DaoFactVentas daoFactVentas,
            ILogger<ETLService> logger)
        {
            this.databaseExtractor = databaseExtractor;
            this.daoCliente = daoCliente;
            this.daoProducto = daoProducto;
            this.daoFactVentas = daoFactVentas;
            this.logger = logger;
        }

        public async Task EjecutarETLAsync()
        {
            try
            {
                logger.LogInformation("======================================");
                logger.LogInformation("INICIANDO ETL");
                logger.LogInformation("======================================");

                // ==========================================
                // 1. CLIENTES
                // ==========================================

                var clientes =
                    await databaseExtractor.ExtraerClientesAsync();

                logger.LogInformation(
                    "Clientes listos para cargar: {cantidad}",
                    clientes.Count);

                int clientesExistentes =
                    daoCliente.Contar();

                if (clientesExistentes >= clientes.Count)
                {
                    logger.LogInformation(
                        "DimCliente ya contiene {cantidad} clientes. Se omite la carga.",
                        clientesExistentes);
                }
                else
                {
                    foreach (var cliente in clientes)
                    {
                        daoCliente.Insertar(cliente);
                    }

                    logger.LogInformation(
                        "Clientes cargados correctamente.");
                }

                // ==========================================
                // 2. PRODUCTOS
                // ==========================================

                var productos =
                    await databaseExtractor.ExtraerProductosAsync();

                logger.LogInformation(
                    "Productos listos para cargar: {cantidad}",
                    productos.Count);

                int productosExistentes =
                    daoProducto.Contar();

                if (productosExistentes >= productos.Count)
                {
                    logger.LogInformation(
                        "DimProducto ya contiene {cantidad} productos. Se omite la carga.",
                        productosExistentes);
                }
                else
                {
                    foreach (var producto in productos)
                    {
                        daoProducto.Insertar(producto);
                    }

                    logger.LogInformation(
                        "Productos cargados correctamente.");
                }

                // ==========================================
                // 3. PEDIDOS Y DETALLES
                // ==========================================

                var pedidos =
                    await databaseExtractor.ExtraerPedidosAsync();

                var detalles =
                    await databaseExtractor.ExtraerDetallesAsync();

                logger.LogInformation(
                    "Pedidos extraídos: {cantidad}",
                    pedidos.Count);

                logger.LogInformation(
                    "Detalles extraídos: {cantidad}",
                    detalles.Count);

                // ==========================================
                // 4. LIMPIAR Y CARGAR FACTVENTAS
                // ==========================================

                int ventasExistentes =
                    daoFactVentas.Contar();

                logger.LogInformation(
                    "FactVentas contiene actualmente: {cantidad}",
                    ventasExistentes);

                logger.LogInformation(
                    "Limpiando FactVentas antes de realizar la carga...");

                daoFactVentas.Limpiar();

                logger.LogInformation(
                    "FactVentas limpiada correctamente.");

                logger.LogInformation(
                    "Iniciando carga de FactVentas...");

                int cargadas =
                    daoFactVentas.CargarDesdeOrigen();

                logger.LogInformation(
                    "Total de ventas cargadas: {cantidad}",
                    cargadas);

                logger.LogInformation("======================================");
                logger.LogInformation("ETL FINALIZADO");
                logger.LogInformation("======================================");
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Error durante el proceso ETL.");
            }
        }
    }
}
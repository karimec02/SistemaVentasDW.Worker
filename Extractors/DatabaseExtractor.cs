using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SistemaVentasDW.Worker.Interfaces;
using SistemaVentasDW.Worker.Modelos;

namespace SistemaVentasDW.Worker.Extractors
{
    public class DatabaseExtractor : IExtractor
    {
        private readonly ILogger<DatabaseExtractor> logger;
        private readonly string connectionString;

        public DatabaseExtractor(
            ILogger<DatabaseExtractor> logger,
            IConfiguration configuration)
        {
            this.logger = logger;

            connectionString =
                configuration.GetConnectionString("SourceConnection");
        }

        public async Task ExtraerAsync()
        {
            try
            {
                logger.LogInformation(
                    "======================================");

                logger.LogInformation(
                    "INICIANDO EXTRACCIÓN DESDE SISTEMAVENTAS");

                logger.LogInformation(
                    "======================================");

                using SqlConnection conexion =
                    new SqlConnection(connectionString);

                await conexion.OpenAsync();

                logger.LogInformation(
                    "Conexión a SistemaVentas establecida.");

                await MostrarCantidad(
                    conexion,
                    "Clientes");

                await MostrarCantidad(
                    conexion,
                    "Productos");

                await MostrarCantidad(
                    conexion,
                    "Pedidos");

                await MostrarCantidad(
                    conexion,
                    "DetallePedidos");

                logger.LogInformation(
                    "Extracción desde SistemaVentas finalizada.");
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Error durante la extracción desde SistemaVentas.");
            }
        }

        public async Task<List<Cliente>> ExtraerClientesAsync()
        {
            List<Cliente> clientes = new List<Cliente>();

            try
            {
                using SqlConnection conexion =
                    new SqlConnection(connectionString);

                await conexion.OpenAsync();

                logger.LogInformation(
                    "Extrayendo clientes desde SistemaVentas...");

                string query = @"
              SELECT
              IdCliente,
              Nombre,
              Apellido,
              Correo,
              Telefono,
              Ciudad,
              Pais
              FROM Clientes";

                using SqlCommand comando =
                new SqlCommand(query, conexion);

                comando.CommandTimeout = 120;

                using SqlDataReader reader =
                    await comando.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    Cliente cliente = new Cliente
                    {
                        CustomerID = reader.GetInt32(
                            reader.GetOrdinal("IdCliente")),

                        FirstName = reader["Nombre"]?.ToString(),
                        LastName = reader["Apellido"]?.ToString(),
                        Email = reader["Correo"]?.ToString(),
                        Phone = reader["Telefono"]?.ToString(),
                        City = reader["Ciudad"]?.ToString(),
                        Country = reader["Pais"]?.ToString()
                    };

                    clientes.Add(cliente);
                }

                logger.LogInformation(
                    "Clientes extraídos: {cantidad}",
                    clientes.Count);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Error extrayendo clientes desde SistemaVentas.");
            }

            return clientes;
        }

        public async Task<List<Producto>> ExtraerProductosAsync()
        {
            List<Producto> productos = new List<Producto>();

            try
            {
                using SqlConnection conexion =
                    new SqlConnection(connectionString);

                await conexion.OpenAsync();

                logger.LogInformation(
                    "Extrayendo productos desde SistemaVentas...");

                string query = @"
            SELECT
                IdProducto,
                NombreProducto,
                Categoria,
                Precio,
                Stock
            FROM Productos";

                using SqlCommand comando =
                    new SqlCommand(query, conexion);

                comando.CommandTimeout = 120;

                using SqlDataReader reader =
                    await comando.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    Producto producto = new Producto
                    {
                        ProductID = reader.GetInt32(
                            reader.GetOrdinal("IdProducto")),

                        ProductName = reader["NombreProducto"]?.ToString(),
                        Category = reader["Categoria"]?.ToString(),
                        Price = Convert.ToDecimal(reader["Precio"]),
                        Stock = Convert.ToInt32(reader["Stock"])
                    };

                    productos.Add(producto);
                }

                logger.LogInformation(
                    "Productos extraídos: {cantidad}",
                    productos.Count);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Error extrayendo productos desde SistemaVentas.");
            }

            return productos;
        }
        public async Task<List<Pedido>> ExtraerPedidosAsync()
        {
            List<Pedido> pedidos = new List<Pedido>();

            try
            {
                using SqlConnection conexion =
                    new SqlConnection(connectionString);

                await conexion.OpenAsync();

                logger.LogInformation(
                    "Extrayendo pedidos desde SistemaVentas...");

                string query = @"
            SELECT
                IdPedido,
                IdCliente,
                FechaPedido,
                Estado
            FROM Pedidos";

                using SqlCommand comando =
                    new SqlCommand(query, conexion);

                comando.CommandTimeout = 120;

                using SqlDataReader reader =
                    await comando.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    Pedido pedido = new Pedido
                    {
                        OrderID = reader.GetInt32(
                            reader.GetOrdinal("IdPedido")),

                        CustomerID = reader.GetInt32(
                            reader.GetOrdinal("IdCliente")),

                        OrderDate = reader.GetDateTime(
                            reader.GetOrdinal("FechaPedido")),

                        Status = reader["Estado"]?.ToString()
                    };

                    pedidos.Add(pedido);
                }

                logger.LogInformation(
                    "Pedidos extraídos: {cantidad}",
                    pedidos.Count);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Error extrayendo pedidos desde SistemaVentas.");
            }

            return pedidos;
        }


        public async Task<List<DetallePedido>> ExtraerDetallesAsync()
        {
            List<DetallePedido> detalles = new List<DetallePedido>();

            try
            {
                using SqlConnection conexion =
                    new SqlConnection(connectionString);

                await conexion.OpenAsync();

                logger.LogInformation(
                    "Extrayendo detalles desde SistemaVentas...");

                string query = @"
            SELECT
                IdDetalle,
                IdPedido,
                IdProducto,
                Cantidad,
                TotalVenta
            FROM DetallePedidos";

                using SqlCommand comando =
                    new SqlCommand(query, conexion);

                comando.CommandTimeout = 120;

                using SqlDataReader reader =
                    await comando.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    DetallePedido detalle = new DetallePedido
                    {
                        IdDetalle = reader.GetInt32(
                          reader.GetOrdinal("IdDetalle")),

                        OrderID = reader.GetInt32(
                          reader.GetOrdinal("IdPedido")),

                        ProductID = reader.GetInt32(
                          reader.GetOrdinal("IdProducto")),

                        Quantity = reader.GetInt32(
                          reader.GetOrdinal("Cantidad")),

                        TotalPrice = Convert.ToDecimal(
                          reader["TotalVenta"])
                    };

                    detalles.Add(detalle);
                }

                logger.LogInformation(
                    "Detalles extraídos: {cantidad}",
                    detalles.Count);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Error extrayendo detalles desde SistemaVentas.");
            }

            return detalles;
        }

        private async Task MostrarCantidad(
            SqlConnection conexion,
            string tabla)
        {
            string query =
                $"SELECT COUNT(*) FROM {tabla}";

            using SqlCommand cmd =
                new SqlCommand(query, conexion);

            int cantidad =
                Convert.ToInt32(
                    await cmd.ExecuteScalarAsync());

            logger.LogInformation(
                "{tabla}: {cantidad} registros encontrados.",
                tabla,
                cantidad);
        }
    }
}
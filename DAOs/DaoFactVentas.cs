using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using SistemaVentasDW.Worker.DataBase;

namespace SistemaVentasDW.Worker.DAOs
{
    public class DaoFactVentas
    {
        private readonly ConexionSQL conexion;

        public DaoFactVentas(ConexionSQL conexion)
        {
            this.conexion = conexion;
        }

        public int Contar()
        {
            using var con = conexion.ObtenerConexionDW();

            con.Open();

            string query = "SELECT COUNT(*) FROM FactVentas";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void Limpiar()
        {
            using var con =
                conexion.ObtenerConexionDW();

            con.Open();

            string query =
                "DELETE FROM FactVentas";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.ExecuteNonQuery();
        }

        public int CargarDesdeOrigen()
        {
            using var origen =
                conexion.ObtenerConexionOrigen();

            using var destino =
                conexion.ObtenerConexionDW();

            origen.Open();
            destino.Open();

            string query = @"
                SELECT
                    p.IdCliente,
                    d.IdProducto,
                    CAST(p.FechaPedido AS DATE) AS Fecha,
                    d.Cantidad,
                    pr.Precio,
                    d.TotalVenta
                FROM DetallePedidos d
                INNER JOIN Pedidos p
                    ON d.IdPedido = p.IdPedido
                INNER JOIN Productos pr
                    ON d.IdProducto = pr.IdProducto";

            using SqlCommand cmd =
                new SqlCommand(query, origen);

            cmd.CommandTimeout = 120;

            using SqlDataReader reader =
                cmd.ExecuteReader();

            int contador = 0;

            while (reader.Read())
            {
                DateTime fecha =
                    reader.GetDateTime(
                        reader.GetOrdinal("Fecha"));

                int idTiempo =
                    ObtenerIdTiempo(destino, fecha);

                using SqlCommand insertar =
                    new SqlCommand(@"
                        INSERT INTO FactVentas
                        (
                            IdCliente,
                            IdProducto,
                            IdTiempo,
                            IdFuente,
                            Cantidad,
                            PrecioUnitario,
                            TotalVenta
                        )
                        VALUES
                        (
                            @IdCliente,
                            @IdProducto,
                            @IdTiempo,
                            1,
                            @Cantidad,
                            @PrecioUnitario,
                            @TotalVenta
                        )", destino);

                insertar.Parameters.AddWithValue(
                    "@IdCliente",
                    reader.GetInt32(
                        reader.GetOrdinal("IdCliente")));

                insertar.Parameters.AddWithValue(
                    "@IdProducto",
                    reader.GetInt32(
                        reader.GetOrdinal("IdProducto")));

                insertar.Parameters.AddWithValue(
                    "@IdTiempo",
                    idTiempo);

                insertar.Parameters.AddWithValue(
                    "@Cantidad",
                    reader.GetInt32(
                        reader.GetOrdinal("Cantidad")));

                insertar.Parameters.AddWithValue(
                    "@PrecioUnitario",
                    reader.GetDecimal(
                        reader.GetOrdinal("Precio")));

                insertar.Parameters.AddWithValue(
                    "@TotalVenta",
                    reader.GetDecimal(
                        reader.GetOrdinal("TotalVenta")));

                insertar.ExecuteNonQuery();

                contador++;

                if (contador % 500 == 0)
                {
                    Console.WriteLine(
                        $"FactVentas cargadas: {contador}");
                }
            }

            return contador;
        }

        private int ObtenerIdTiempo(
            SqlConnection conexion,
            DateTime fecha)
        {
            string query = @"
                SELECT IdTiempo
                FROM DimTiempo
                WHERE Fecha = @Fecha";

            using SqlCommand cmd =
                new SqlCommand(query, conexion);

            cmd.Parameters.AddWithValue(
                "@Fecha",
                fecha.Date);

            return Convert.ToInt32(
                cmd.ExecuteScalar());
        }
    }
}
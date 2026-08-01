using Microsoft.Data.SqlClient;
using SistemaVentasDW.Worker.DataBase;
using SistemaVentasDW.Worker.Modelos;

namespace SistemaVentasDW.Worker.DAOs
{
    public class DaoProducto
    {
        private readonly ConexionSQL conexion;

        public DaoProducto(ConexionSQL conexion)
        {
            this.conexion = conexion;
        }
        public bool Insertar(Producto producto)
        {
            try
            {
                using var con =
                conexion.ObtenerConexionDW();

                con.Open();

                using SqlCommand cmd =
                    new SqlCommand(
                        "sp_InsertarProducto",
                        con);

                cmd.CommandType =
                    System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@IdProducto",
                    producto.ProductID);

                cmd.Parameters.AddWithValue(
                    "@NombreProducto",
                    producto.ProductName);

                cmd.Parameters.AddWithValue(
                    "@Categoria",
                    producto.Category);

                cmd.Parameters.AddWithValue(
                    "@Precio",
                    producto.Price);

                cmd.Parameters.AddWithValue(
                    "@Stock",
                    producto.Stock);

                cmd.ExecuteNonQuery();

                return true;
            }


            catch (Exception ex)
            {
                Console.WriteLine(
                    $"ERROR INSERTANDO PRODUCTO {producto.ProductID}: {ex.Message}");

                return false;
            }

        }
        public int Contar()
        {
            using var con =
                conexion.ObtenerConexionDW();

            con.Open();

            string query =
                "SELECT COUNT(*) FROM DimProducto";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            return Convert.ToInt32(
                cmd.ExecuteScalar());
        }
    }
}
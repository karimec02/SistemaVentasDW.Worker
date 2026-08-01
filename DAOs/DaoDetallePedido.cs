using Microsoft.Data.SqlClient;
using SistemaVentasDW.Worker.DataBase;
using SistemaVentasDW.Worker.Modelos;

namespace SistemaVentasDW.Worker.DAOs
{
    public class DaoDetallePedido
    {
        private readonly ConexionSQL conexion;

        public DaoDetallePedido(ConexionSQL conexion)
        {
            this.conexion = conexion;
        }
        public bool Insertar(DetallePedido detalle)
        {
            try
            {
                using var con =
                    conexion.ObtenerConexion();

                con.Open();

                using SqlCommand cmd =
                    new SqlCommand(
                        "sp_InsertarDetallePedido",
                        con);

                cmd.CommandType =
                    System.Data.CommandType.StoredProcedure;


                cmd.Parameters.AddWithValue(
                    "@IdPedido",
                    detalle.OrderID);

                cmd.Parameters.AddWithValue(
                    "@IdProducto",
                    detalle.ProductID);

                cmd.Parameters.AddWithValue(
                    "@Cantidad",
                    detalle.Quantity);

                cmd.Parameters.AddWithValue(
                    "@TotalVenta",
                    detalle.TotalPrice);

                cmd.ExecuteNonQuery();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR DETALLE: " + ex.Message);
                return false;
            }
        }
    }
}
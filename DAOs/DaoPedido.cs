using Microsoft.Data.SqlClient;
using SistemaVentasDW.Worker.DataBase;
using SistemaVentasDW.Worker.Modelos;

namespace SistemaVentasDW.Worker.DAOs
{
    public class DaoPedido
    {
        private readonly ConexionSQL conexion;

        public DaoPedido(ConexionSQL conexion)
        {
            this.conexion = conexion;
        }
        public bool Insertar(Pedido pedido)
        {
            try
            {
                using var con =
              conexion.ObtenerConexionDW();

                con.Open();

                using SqlCommand cmd =
                    new SqlCommand(
                        "sp_InsertarPedido",
                        con);

                cmd.CommandType =
                    System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@IdPedido",
                    pedido.OrderID);

                cmd.Parameters.AddWithValue(
                    "@IdCliente",
                    pedido.CustomerID);

                cmd.Parameters.AddWithValue(
                    "@FechaPedido",
                    pedido.OrderDate);

                cmd.Parameters.AddWithValue(
                    "@Estado",
                    pedido.Status);

                cmd.ExecuteNonQuery();

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
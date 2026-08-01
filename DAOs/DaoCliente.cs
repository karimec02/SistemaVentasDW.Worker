using Microsoft.Data.SqlClient;
using SistemaVentasDW.Worker.DataBase;
using SistemaVentasDW.Worker.Modelos;

namespace SistemaVentasDW.Worker.DAOs
{
    public class DaoCliente
    {
        private readonly ConexionSQL conexionSQL;

        public DaoCliente(ConexionSQL conexionSQL)
        {
            this.conexionSQL = conexionSQL;
        }

        public void Insertar(Cliente cliente)
        {
            using SqlConnection conexion =
                conexionSQL.ObtenerConexionDW();

            conexion.Open();

            string query = @"
                INSERT INTO DimCliente
                (
                    IdCliente,
                    Nombre,
                    Apellido,
                    Ciudad,
                    Pais
                )
                VALUES
                (
                    @IdCliente,
                    @Nombre,
                    @Apellido,
                    @Ciudad,
                    @Pais
                )";

            using SqlCommand comando =
                new SqlCommand(query, conexion);

            comando.Parameters.AddWithValue(
                "@IdCliente", cliente.CustomerID);

            comando.Parameters.AddWithValue(
                "@Nombre", cliente.FirstName ?? "");

            comando.Parameters.AddWithValue(
                "@Apellido", cliente.LastName ?? "");

            comando.Parameters.AddWithValue(
                "@Ciudad", cliente.City ?? "");

            comando.Parameters.AddWithValue(
                "@Pais", cliente.Country ?? "");

            comando.ExecuteNonQuery();
        }
        public int Contar()
        {
            using SqlConnection conexion =
                conexionSQL.ObtenerConexionDW();

            conexion.Open();

            string query = "SELECT COUNT(*) FROM DimCliente";

            using SqlCommand comando =
                new SqlCommand(query, conexion);

            return Convert.ToInt32(comando.ExecuteScalar());
        }
    }
}
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace SistemaVentasDW.Worker.DataBase
{
    public class ConexionSQL
    {
        private readonly string sourceConnectionString;
        private readonly string dwConnectionString;

        public ConexionSQL(IConfiguration configuration)
        {
            sourceConnectionString =
                configuration.GetConnectionString("SourceConnection");

            dwConnectionString =
                configuration.GetConnectionString("DWConnection");
        }

        public SqlConnection ObtenerConexionOrigen()
        {
            return new SqlConnection(sourceConnectionString);
        }

        public SqlConnection ObtenerConexionDW()
        {
            return new SqlConnection(dwConnectionString);
        }
        public SqlConnection ObtenerConexion()
        {
            return ObtenerConexionOrigen();
        }
    }
}
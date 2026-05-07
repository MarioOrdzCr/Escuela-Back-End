using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using ApplicationCore.Interface;

using System.Data;

namespace Infrastructure
{
    public class DbConnectionFactory: IDbConnectionFactory
    {
        private readonly string _connectionString;

        // Inyectamos IConfiguration para leer el appsettings
        public DbConnectionFactory(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("GestionInscripcionAlumnos")
                ?? throw new ArgumentNullException("La cadena de conexión no existe.");
        }

        public IDbConnection CreateConnection()
        {
          return  new SqlConnection(_connectionString);
        }

    }

}


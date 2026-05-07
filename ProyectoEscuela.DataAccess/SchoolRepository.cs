using ApplicationCore.Entities;
using ApplicationCore.Interface;
using Dapper;
using System.Data;
using System.Net.Sockets;
namespace Infrastucture
{
    public class SchoolRepository : ISchoolRepository
    {

        private readonly IDbConnectionFactory _connectionFactory;

        public SchoolRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }


        public async Task<School?> GetSchoolById(int id)
        {
            using (var connection = _connectionFactory.CreateConnection())
            { 
                return await connection.QuerySingleOrDefaultAsync<School>(
                    "SpSelectEscuelaPorId",
                    new { escuelaId = id },
                    commandType: CommandType.StoredProcedure);
               
            }

        }

        public async Task<int> CreateSchool(School school)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                var newId = await connection.ExecuteScalarAsync<int>(
                    "SpInsertEscuela",
                    new
                    {
                        nombre = school.Nombre,
                        capacidadMaxima = school.CapacidadMaxima,
                        activa = school.Activa
                    },
                    commandType: CommandType.StoredProcedure
                );

                return newId;
            }
        }

        public async Task<bool> UpdateSchool(School school)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                var rowsAffected = await connection.ExecuteAsync(
                    "SpUpdateEscuela",
                    new
                    {
                        id = school.Id,
                        nombre = school.Nombre,
                        capacidadMaxima = school.CapacidadMaxima,
                        activa = school.Activa
                    },
                    commandType: CommandType.StoredProcedure
                );

                return rowsAffected > 0;
            }
        }

        public async Task<IEnumerable<School>> GetAllSchools()
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                return await connection.QueryAsync<School>(
                    "SpSelectEscuelaAll",
                    commandType: CommandType.StoredProcedure
                );
            }
        }

        public async Task<bool> DeleteSchool(int id)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                var rowsAffected = await connection.ExecuteAsync(
                    "SpDeleteEscuela",
                    new { id = id },
                    commandType: CommandType.StoredProcedure
                );

                return rowsAffected > 0;
            }
        }
    }
}

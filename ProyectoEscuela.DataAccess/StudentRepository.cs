using ApplicationCore.Entities;
using ApplicationCore.Interface;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    internal class StudentRepository: IStudentRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public StudentRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<Student?> GetStudentById(int id)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                return await connection.QuerySingleOrDefaultAsync<Student>(
                    "SpSelectEstudiantePorId",
                    new { Id = id },
                    commandType: CommandType.StoredProcedure);
            }

        }
    }
}

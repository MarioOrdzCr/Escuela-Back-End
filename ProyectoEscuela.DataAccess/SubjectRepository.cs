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
    internal class SubjectRepository : ISubjectRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public SubjectRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<Subject?> GetSubjectById(int id)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                return await connection.QuerySingleOrDefaultAsync<Subject>(
                    "SpSelectMateriaPorId",
                    new { Id = id },
                    commandType: CommandType.StoredProcedure);
            }

        }
    }
}

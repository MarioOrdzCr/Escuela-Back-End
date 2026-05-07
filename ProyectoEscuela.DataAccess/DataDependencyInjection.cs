using ApplicationCore.Interface;
using Infrastucture;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public static class DataDependencyInjection
    {

        public static IServiceCollection AddDataQueries(this IServiceCollection services)
        {
            // Aquí registramos Dapper y la Factory
            services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();

            // Registramos los repositorios
            services.AddScoped<ISchoolRepository, SchoolRepository>();

            services.AddScoped<IStudentRepository, StudentRepository>();

            services.AddScoped<ISubjectRepository, SubjectRepository>();

            return services;
        }
    }
}

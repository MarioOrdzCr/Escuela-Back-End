using ApplicationCore.Interface;
using ApplicationCore.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationCore
{
    public static class ServiceDependencyInjection
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            // Registramos los repositorios
            services.AddScoped<ISchoolServices, SchoolServices>();

            services.AddScoped<IStudentServices, StudentServices>();

            services.AddScoped<ISubjectServices, SubjectServices>();

            return services;
        }
    }
}

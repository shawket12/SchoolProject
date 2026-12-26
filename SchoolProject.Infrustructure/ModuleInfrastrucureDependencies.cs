using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace SchoolProject.Infrustructure
{
    public static class ModuleInfrastrucureDependencies
    {
        public static IServiceCollection AddInfrastructureDependencies(this IServiceCollection services)
        {
            services.AddScoped<Absracts.IStudentRepository, Repositories.StudentRepository>();
            return services;
        }
    }
}

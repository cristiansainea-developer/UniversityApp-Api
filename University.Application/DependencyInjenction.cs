using Microsoft.Extensions.DependencyInjection;
using MyApp.Application.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using University.Application.Interfaces;
using University.Application.Services;


namespace University.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IStudentAppService, StudentAppService>();
            services.AddScoped<IEnrollmentService, EnrollmentService>();
            return services;
        }
    }
}

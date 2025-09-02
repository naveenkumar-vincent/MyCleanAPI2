using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyCleanAPI2.Application.Common;
using MyCleanAPI2.Domain.Repositories;
using MyCleanAPI2.Infrastructure.Data;
using MyCleanAPI2.Infrastructure.Repositories;
using MyCleanAPI2.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyCleanAPI2.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Database
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            // Repositories
            services.AddScoped<IUserRepository, UserRepository>();

            // JWT Service
            services.AddScoped<IJwtService, JwtService>();

            return services;
        }
    }
}

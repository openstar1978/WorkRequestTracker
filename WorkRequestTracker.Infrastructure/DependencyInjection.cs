using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using WorkRequestTracker.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using WorkRequestTracker.Core.RepositoryContracts;
using WorkRequestTracker.Infrastructure.Repositories;

namespace WorkRequestTracker.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            services.AddScoped<IWorkRequestRepository, WorkRequestRepositories>();
            return services;
        }
    }
}

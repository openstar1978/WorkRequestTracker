using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkRequestTracker.Core.ServiceContracts;
using WorkRequestTracker.Core.Services;

namespace WorkRequestTracker.Core
{
    public static class DependencyInjection
    {
        public static IServiceCollection addCore(this IServiceCollection service)
        {

            service.AddScoped<IWorkRequestServices, WorkRequestServices>();
            return service;
        }
    }
}

using Ecommerce.Application.Interfaces.IRepos;
using Ecommerce.Infrastructure.Data;
using Ecommerce.Infrastructure.Repos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Infrastructure.Helpers
{
    public static class InfrastructureRegistration
    {
        public static IServiceCollection InfrastructureConfiguration(this IServiceCollection services, IConfiguration configuration) 
        {
            services.AddScoped(typeof(IGenericRepo<>),typeof(GenericRepo<>));

            //services.AddScoped<IPhotoRepo,PhotoRepo>();
            //services.AddScoped<ICategoryRepo,CategoryRepo>();
            //services.AddScoped<IProductRepo,ProductRepo>();

            // apply uni of work
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // apply DbContext
            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(
                configuration.GetConnectionString("DevelopmentConnection")));

            return services;
        }
    }
}

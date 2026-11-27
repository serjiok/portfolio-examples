using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using WebApiApplication.Interfaces;
using WebApiApplication.Services;
using WebApiDatabase;
using WebApiDatabase.Interfaces;
using WebApiDatabase.Models;
using WebApiDatabase.Repositories;
using System.Reflection;

namespace WebApiApplication.Configuration;

public static class Settings
{
    extension(IServiceCollection services)
    {
        public IServiceCollection UseSQLiteDBSetting()
        {
            services.AddDbContext<ContextDB>((s, o) =>
                {
                    o.UseSqlite($"Data Source={Path.Combine(AppContext.BaseDirectory, "database.db")}");
                }, ServiceLifetime.Transient);
            return services.ConfigurateRepositories();
        }

        public IServiceCollection UseMongoDBSetting(string connectionStr)
        {
            services.AddDbContext<ContextDB>((s, o) =>
            {
                o.UseMongoDB(connectionStr);
            }, ServiceLifetime.Transient);
            return services.ConfigurateRepositories();
        }

        private IServiceCollection ConfigurateRepositories()
        {
            services.AddTransient<IWrite<Guid, User>, UserRepository>();
            services.AddTransient<IRead<Guid, User>, UserRepository>();
            services.AddTransient<IEntityService<Guid, User>, UserService>();
            return services;
        }

        public IServiceCollection AddMediatr()
            => services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
    }
}

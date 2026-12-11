using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OutboxPattern.Infrastructure.BackgroundServices;
using OutboxPattern.Infrastructure.Context;

namespace OutboxPattern.Infrastructure
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddInfrastructureRegistered(this IServiceCollection services, IConfiguration configuration) 
        {
            services.AddDbContext<OutboxPatternDbContext>(opt =>
            {
                opt.UseSqlServer(configuration.GetConnectionString("SqlServer"));
            });

            services.AddFluentEmail("ahmetdilliblgsyr@gmail.com").AddSmtpSender("localhost", 25); // default 25 portta çalışır

            services.AddHostedService<OrderOutboxBackgroundService>();

            return services;
        }
    }
}

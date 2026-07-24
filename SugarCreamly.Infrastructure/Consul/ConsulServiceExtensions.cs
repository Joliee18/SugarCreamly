using Consul;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace SugarCreamly.Infrastructure.Consul
{
    public static class ConsulServiceExtensions
    {
        public static IServiceCollection AddConsul(this IServiceCollection services, IConfiguration configuration)
        {
            var consulConfig = configuration.GetSection("Consul");
            var serviceName = consulConfig["ServiceName"] ?? "unknown-service";
            var serviceId = consulConfig["ServiceId"] ?? $"{serviceName}-{Guid.NewGuid():N}";
            var consulHost = consulConfig["Host"] ?? "http://localhost:8500";
            var serviceHost = consulConfig["ServiceHost"] ?? "localhost";
            var servicePort = int.Parse(consulConfig["ServicePort"] ?? "5000");

            services.AddSingleton<IConsulClient>(sp =>
                new ConsulClient(config =>
                {
                    config.Address = new Uri(consulHost);
                }));

            services.AddSingleton<IHostedService, ConsulRegistrationService>(sp =>
                new ConsulRegistrationService(
                    sp.GetRequiredService<IConsulClient>(),
                    serviceName,
                    serviceId,
                    serviceHost,
                    servicePort));

            return services;
        }
    }

    public class ConsulRegistrationService : IHostedService
    {
        private readonly IConsulClient _consul;
        private readonly string _serviceName;
        private readonly string _serviceId;
        private readonly string _serviceHost;
        private readonly int _servicePort;

        public ConsulRegistrationService(
            IConsulClient consul,
            string serviceName,
            string serviceId,
            string serviceHost,
            int servicePort)
        {
            _consul = consul;
            _serviceName = serviceName;
            _serviceId = serviceId;
            _serviceHost = serviceHost;
            _servicePort = servicePort;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            try
            {
                var registration = new AgentServiceRegistration
                {
                    ID = _serviceId,
                    Name = _serviceName,
                    Address = _serviceHost,
                    Port = _servicePort,
                    Tags = new[] { "microservice", "sugarcreamly" },
                    Check = new AgentServiceCheck
                    {
                        HTTP = $"http://{_serviceHost}:{_servicePort}/health",
                        Interval = TimeSpan.FromSeconds(10),
                        Timeout = TimeSpan.FromSeconds(5),
                        DeregisterCriticalServiceAfter = TimeSpan.FromMinutes(1)
                    }
                };

                await _consul.Agent.ServiceRegister(registration, cancellationToken);
                Console.WriteLine($"[CONSUL] Servicio '{_serviceName}' registrado con ID '{_serviceId}' en {_serviceHost}:{_servicePort}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CONSUL] ADVERTENCIA: No se pudo registrar en Consul. El servicio continuará funcionando sin service discovery: {ex.Message}");
            }
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            try
            {
                await _consul.Agent.ServiceDeregister(_serviceId, cancellationToken);
                Console.WriteLine($"[CONSUL] Servicio '{_serviceName}' deregistrado (ID: {_serviceId})");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CONSUL] ADVERTENCIA: No se pudo deregistrar de Consul: {ex.Message}");
            }
        }
    }
}

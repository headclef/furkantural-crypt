using furkantural_crypt.Services;

namespace furkantural_crypt.Registrations
{
    public static class ServiceRegistration
    {
        public static void AddServices(this IServiceCollection services)
        {
            services.AddScoped<ILogService, LogService>();
            services.AddScoped<IEncryptionService, EncryptionService>();
        }
    }
}

using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HybridAuth.JwtManager;

public static class ServiceCollectionExtensions
{
  public static IServiceCollection AddHybridJwtManager(this IServiceCollection services, IConfiguration configuration, string sectionName = "JwtSettings")
  {
    services.Configure<JwtOptions>(configuration.GetSection(sectionName));
    services.AddSingleton<IJwtTokenManager, JwtTokenManager>();
    return services;
  }

  public static IServiceCollection AddHybridJwtManager(this IServiceCollection services, Action<JwtOptions> configure)
  {
    services.Configure(configure);
    services.AddSingleton<IJwtTokenManager, JwtTokenManager>();
    return services;
  }
}

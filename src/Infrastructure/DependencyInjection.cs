// ReSharper disable RedundantUsingDirective
using System.Text;
using Application.Interfaces;
using Infrastructure.Blockchain.Factories;
using Infrastructure.Blockchain.Services;
using Infrastructure.Configurations;
using Infrastructure.HostedServices;
using Infrastructure.Time;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SharedKernel;
// ReSharper disable UnusedParameter.Local

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration) =>
        services
            .AddServices()
            .AddHostedServices()
            .AddBlockchainSettings(configuration)
            .AddDatabase(configuration)
            .AddHealthChecks(configuration)
            .AddAuthenticationInternal(configuration)
            .AddAuthorizationInternal();

    private static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

        services.AddHttpClient<IPinataService, PinataService>();
        services.AddSingleton<IPinataService, PinataService>();
        
        services.AddSingleton(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<EthereumSettings>>().Value;
            return Web3Factory.GetOrCreate(settings);
        });
        services.AddSingleton<IEthereumService, EthereumService>();
        services.AddSingleton<ISolanaService, SolanaService>();

        return services;
    }

    private static IServiceCollection AddHostedServices(this IServiceCollection services)
    {
        //services.AddHostedService<EthereumListener>();
        //services.AddHostedService<SolanaListener>();
        //services.AddHostedService<TonListener>();
        
        return services;
    }
    
    private static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        /*
        var connectionString = configuration.GetConnectionString("Database");

        services.AddDbContext<SomeDbContext>(
            options => options
                .UseNpgsql(connectionString, npgsqlOptions =>
                    npgsqlOptions.MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Default)));

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<SomeDbContext>());
        */
        return services;
    }

    private static IServiceCollection AddHealthChecks(this IServiceCollection services, IConfiguration configuration)
    {
        /*
        services
            .AddHealthChecks()
            .AddNpgSql(configuration.GetConnectionString("Database")!);
        */

        return services;
    }

    private static IServiceCollection AddBlockchainSettings(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddOptions<EthereumSettings>()
            .Bind(configuration.GetSection(EthereumSettings.ConfigurationSectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services
            .AddOptions<PinataSettings>()
            .Bind(configuration.GetSection(PinataSettings.ConfigurationSectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        
        return services;
    }

    private static IServiceCollection AddAuthenticationInternal(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        /*
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(o =>
            {
                o.RequireHttpsMetadata = false;
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Secret"]!)),
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddHttpContextAccessor();
        */
        return services;
    }

    private static IServiceCollection AddAuthorizationInternal(this IServiceCollection services)
    {
        /*
        services.AddAuthorization();

        services.AddScoped<PermissionProvider>();

        services.AddTransient<IAuthorizationHandler, PermissionAuthorizationHandler>();

        services.AddTransient<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();
        */
        return services;
    }
}

using System.Text.Json.Serialization;

using Microsoft.OpenApi.Models;

using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api;

internal static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            var basePath = AppContext.BaseDirectory;

            var xmlPath = Path.Combine(basePath, "Web.API.xml");
            options.IncludeXmlComments(xmlPath);
            
            options.EnableAnnotations();
            
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Web3 Starter API (.NET)",
                Version = "v1",
                Description = "Web3: Ethereum • Solana • TON • IPFS via Pinata"
            });
            
            options.CustomSchemaIds(t => t.FullName);
            options.SchemaFilter<NullablePropertiesSchemaFilter>();
            
            options.AddServer(new OpenApiServer { Url = "http://localhost:5014", Description = "Local" });
            options.AddServer(new OpenApiServer { Url = "http://localhost:8080", Description = "Docker" });
        });

        services.AddControllers().AddJsonOptions(o =>
            o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }
}

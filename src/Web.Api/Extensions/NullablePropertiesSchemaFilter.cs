using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Web.Api.Extensions;
 
public class NullablePropertiesSchemaFilter : ISchemaFilter
{
    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        if (schema.Properties == null)
            return;

        foreach (var prop in schema.Properties)
        {
            if (prop.Value.Nullable)
            {
                prop.Value.Example = new OpenApiNull();
            }
        }
    }
}
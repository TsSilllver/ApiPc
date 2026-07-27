using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;              
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ApiPc.Options;

public class ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider) : IConfigureOptions<SwaggerGenOptions>
{
    public void Configure(SwaggerGenOptions options)
    {
        foreach (var description in provider.ApiVersionDescriptions)
        {
            options.SwaggerDoc(description.GroupName, new OpenApiInfo   
            {
                Title = $"API для управления товарами и категориями {description.GroupName}",
                Version = description.ApiVersion.ToString(),
                Description = description.IsDeprecated ? "Эта версия API устарела" : string.Empty
            });
        }
    }
}
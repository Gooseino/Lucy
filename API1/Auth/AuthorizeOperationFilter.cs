using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace API1.Auth
{
    public class AuthorizeOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var metadata = context.ApiDescription.ActionDescriptor.EndpointMetadata;

            if (metadata.OfType<EnableRateLimitingAttribute>().Any())
                operation.Responses.TryAdd("429", new OpenApiResponse { Description = "Слишком много попыток" });

            var isProtected = metadata.OfType<IAuthorizeData>().Any()
                && !metadata.OfType<IAllowAnonymous>().Any();
            if (!isProtected) return;

            operation.Responses.TryAdd("401", new OpenApiResponse { Description = "Нет токена или токен недействителен" });
            operation.Responses.TryAdd("403", new OpenApiResponse { Description = "Недостаточно прав" });

            var scheme = new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            };
            operation.Security = new List<OpenApiSecurityRequirement>
            {
                new() { [scheme] = Array.Empty<string>() }
            };
        }
    }
}

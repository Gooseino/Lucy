using System.Text;
using System.Threading.RateLimiting;
using API1.Auth;
using API1.Controllers;
using API1.Mapping;
using API1.Models;
using API1.Repositories;
using API1.Services;
using API1.Swagger;
using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace API1
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<VsropClothingContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("con")));

            builder.Services.AddAutoMapper(typeof(MappingProfile));

            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            builder.Services.AddScoped<IRepository<Product>, ProductRepository>();
            builder.Services.AddScoped<IRepository<User>, UserRepository>();
            builder.Services.AddScoped<IRepository<Order>, OrderRepository>();
            builder.Services.AddScoped<IRepository<OrderItem>, OrderItemRepository>();
            builder.Services.AddScoped<IRepository<Cart>, CartRepository>();
            builder.Services.AddScoped<IRepository<CartItem>, CartItemRepository>();
            builder.Services.AddScoped<IRepository<Reservation>, ReservationRepository>();

            builder.Services.AddScoped<IRoleService, RoleService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<IOrderStatusService, OrderStatusService>();
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IOrderService, OrderService>();
            builder.Services.AddScoped<IOrderItemService, OrderItemService>();
            builder.Services.AddScoped<ICartService, CartService>();
            builder.Services.AddScoped<ICartItemService, CartItemService>();
            builder.Services.AddScoped<IReservationService, ReservationService>();

            builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
            builder.Services.AddScoped<ITokenService, JwtTokenService>();
            builder.Services.AddScoped<IAuthService, AuthService>();

            AddJwtAuthentication(builder);
            AddPolicies(builder);
            AddFrontendCors(builder);
            AddLoginRateLimiter(builder);

            builder.Services.AddControllers();
            builder.Services.AddProblemDetails();
            // Без [ApiVersion] библиотека считает контроллер версией по умолчанию и,
            // при AssumeDefaultVersionWhenUnspecified = false, требует api-version.
            // Поэтому две версии объявлены только у Products, а остальные контроллеры
            // помечены [ApiVersionNeutral] и продолжают работать по прежним адресам.
            builder.Services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = false;
                options.ReportApiVersions = true;
                options.ApiVersionReader = new QueryStringApiVersionReader("api-version");
            })
            .AddMvc()
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = false;
            });
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("all", new OpenApiInfo
                {
                    Title = "VSROP Clothing API — выбор версии в методе",
                    Version = "all",
                    Description = "В Products выберите api-version = 1.0 или 2.0 в параметрах каждого HTTP-метода."
                });
                options.DocInclusionPredicate((documentName, description) => true);

                // OpenAPI не допускает два GET с одинаковым URL, даже если
                // сервер различает их по api-version. Показываем один GET
                // с выпадающим списком версий; серверные действия не объединяем.
                // Дубликаты одного и того же метода (в том числе AuthController) допустимы.
                options.ResolveConflictingActions(descriptions =>
                {
                    var candidates = descriptions.ToArray();
                    var actionMethods = candidates
                        .Select(d => (d.ActionDescriptor as ControllerActionDescriptor)?.MethodInfo)
                        .Distinct()
                        .ToArray();

                    var isSameAction = actionMethods.Length == 1 && actionMethods[0] is not null;
                    var isProductsGetVersions = candidates.Length >= 2 &&
                        candidates.All(d => d.ActionDescriptor is ControllerActionDescriptor cad &&
                            cad.ControllerTypeInfo.AsType() == typeof(ProductsController) &&
                            (cad.ActionName == "GetAll" || cad.ActionName == "GetAllV2")) &&
                        candidates
                            .Select(d => ((ControllerActionDescriptor)d.ActionDescriptor).ActionName)
                            .Distinct()
                            .Count() == 2;

                    if (!isSameAction && !isProductsGetVersions)
                    {
                        throw new InvalidOperationException(
                            "Swagger: неожиданный конфликт двух разных операций: " +
                            string.Join(", ", candidates.Select(d => d.ActionDescriptor.DisplayName)));
                    }

                    // Для GET предпочитаем v1: её формат ответа используется
                    // как базовый, различия v2 поясняются в Swagger.
                    if (isProductsGetVersions)
                    {
                        return candidates.First(d =>
                            ((ControllerActionDescriptor)d.ActionDescriptor).ActionName == "GetAll");
                    }

                    return candidates[0];
                });

                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Вставьте accessToken, полученный в POST api/Auth/login"
                });
                options.OperationFilter<AuthorizeOperationFilter>();
                options.OperationFilter<ApiVersionDropdownOperationFilter>();
            });

            var app = builder.Build();

            if (args.Contains("--init-db"))
            {
                using var scope = app.Services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<VsropClothingContext>();
                await db.Database.EnsureCreatedAsync();
                foreach (var role in new[] { AppRoles.Admin, AppRoles.Customer })
                    if (!await db.Roles.AnyAsync(r => r.RoleName == role))
                        db.Roles.Add(new Role { RoleName = role });
                await db.SaveChangesAsync();
                return;
            }

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/swagger/all/swagger.json", "VSROP Clothing API — все версии");
                });
            }

            app.UseHttpsRedirection();

            app.UseCors("Frontend");
            app.UseRateLimiter();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }

        private static void AddJwtAuthentication(WebApplicationBuilder builder)
        {
            var section = builder.Configuration.GetSection(JwtOptions.SectionName);
            var jwt = section.Get<JwtOptions>() ?? throw new InvalidOperationException("Missing Jwt configuration.");
            if (string.IsNullOrWhiteSpace(jwt.Key) && builder.Environment.IsDevelopment())
                jwt.Key = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
            if (string.IsNullOrWhiteSpace(jwt.Key) || Encoding.UTF8.GetByteCount(jwt.Key) < 32)
                throw new InvalidOperationException("Set Jwt__Key to a random secret of at least 32 bytes.");
            builder.Services.AddSingleton(Microsoft.Extensions.Options.Options.Create(jwt));

            builder.Services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.MapInboundClaims = false;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwt.Issuer,
                        ValidateAudience = true,
                        ValidAudience = jwt.Audience,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                        NameClaimType = JwtRegisteredClaimNames.UniqueName,
                        RoleClaimType = "role"
                    };
                    options.Events = new JwtBearerEvents
                    {
                        OnTokenValidated = async context =>
                        {
                            var users = context.HttpContext.RequestServices.GetRequiredService<IRepository<User>>();
                            var id = context.Principal!.GetUserId();
                            var role = context.Principal!.FindFirst("role")?.Value;
                            if (id is null || !await users.ExistsAsync(u => u.IdUser == id && u.IsActive && u.Role.RoleName == role))
                            {
                                context.HttpContext.Items["AuthError"] = "Учётная запись недоступна или её роль изменилась";
                                context.Fail("User is inactive");
                            }
                        },
                        OnChallenge = async context =>
                        {
                            context.HandleResponse();
                            var detail = context.HttpContext.Items["AuthError"] as string ?? context.AuthenticateFailure switch
                            {
                                SecurityTokenExpiredException => "Срок действия токена истёк",
                                null => "Требуется токен доступа (заголовок Authorization: Bearer ...)",
                                _ => "Токен недействителен: неверная подпись, издатель или аудитория"
                            };
                            context.Response.Headers.WWWAuthenticate = "Bearer";
                            await WriteProblemAsync(context.HttpContext, StatusCodes.Status401Unauthorized, "Unauthorized", detail);
                        },
                        OnForbidden = context =>
                            WriteProblemAsync(context.HttpContext, StatusCodes.Status403Forbidden, "Forbidden",
                                "Недостаточно прав для выполнения действия")
                    };
                });
        }

        private static void AddPolicies(WebApplicationBuilder builder)
        {
            builder.Services.AddSingleton<IAuthorizationHandler, OwnerOrAdminHandler>();

            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy(Policies.AdminOnly, policy => policy
                    .RequireAuthenticatedUser()
                    .RequireRole(AppRoles.Admin));

                options.AddPolicy(Policies.OwnerOrAdmin, policy => policy
                    .RequireAuthenticatedUser()
                    .AddRequirements(new OwnerOrAdminRequirement()));
            });
        }

        private static void AddFrontendCors(WebApplicationBuilder builder)
        {
            var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("Frontend", policy => policy
                    .WithOrigins(origins)
                    .WithHeaders("Authorization", "Content-Type")
                    .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE")
                    .WithExposedHeaders("X-Total-Count", "Retry-After"));
            });
        }

        private static void AddLoginRateLimiter(WebApplicationBuilder builder)
        {
            var permitLimit = builder.Configuration.GetValue("RateLimiting:Login:PermitLimit", 5);
            var window = TimeSpan.FromSeconds(builder.Configuration.GetValue("RateLimiting:Login:WindowSeconds", 60));

            builder.Services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                options.AddPolicy(Policies.LoginRateLimit, httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = permitLimit,
                            Window = window,
                            QueueLimit = 0
                        }));

                options.OnRejected = async (context, token) =>
                {
                    var seconds = context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter)
                        ? (int)Math.Ceiling(retryAfter.TotalSeconds)
                        : (int)window.TotalSeconds;
                    context.HttpContext.Response.Headers.RetryAfter = seconds.ToString();
                    await WriteProblemAsync(context.HttpContext, StatusCodes.Status429TooManyRequests, "Too Many Requests",
                        $"Слишком много попыток входа. Повторите через {seconds} с");
                };
            });
        }

        private static Task WriteProblemAsync(HttpContext httpContext, int status, string title, string detail)
        {
            httpContext.Response.StatusCode = status;
            return httpContext.Response.WriteAsJsonAsync(
                new ProblemDetails { Status = status, Title = title, Detail = detail },
                options: null,
                contentType: "application/problem+json");
        }
    }
}

using System.Text;
using DarkKitchen.BusinessLogic.Services;
using DarkKitchen.DataAccess;
using DarkKitchen.IBusinessLogic;
using DarkKitchen.IDataAccess;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace DarkKitchen.Api.DependencyInjection;

public static class ServiceRegistration
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<DarkKitchenContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DarkKitchenDb")));
        return services;
    }

    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IPromotionRepository, PromotionRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IDeliveryTypeRepository, DeliveryTypeRepository>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        return services;
    }

    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IPromotionService, PromotionService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IDeliveryTypeService, DeliveryTypeService>();
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<AuditLogObserver>();
        return services;
    }

    public static IServiceCollection AddFileService(this IServiceCollection services, IWebHostEnvironment env)
    {
        var uploadsFolder = Path.Combine(env.WebRootPath, "uploads");
        services.AddSingleton<IFileService>(new FileService(uploadsFolder));
        return services;
    }

    public static IServiceCollection AddImporter(this IServiceCollection services)
    {
        var pluginsFolder = Path.Combine(AppContext.BaseDirectory, "Plugins");
        services.AddSingleton<IImporterService>(sp =>
            new ImporterService(pluginsFolder, sp.GetRequiredService<IServiceScopeFactory>()));
        return services;
    }

    public static IServiceCollection AddAngularCors(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("AllowAngular", policy =>
            {
                policy.WithOrigins("http://localhost:4200")
                      .AllowAnyHeader()
                      .AllowAnyMethod();
            });
        });
        return services;
    }

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!))
                };
            });
        return services;
    }
}

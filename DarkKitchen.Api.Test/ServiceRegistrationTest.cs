using DarkKitchen.Api.DependencyInjection;
using DarkKitchen.IBusinessLogic;
using DarkKitchen.IDataAccess;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace DarkKitchen.Api.Test;

[TestClass]
public class ServiceRegistrationTest
{
    [TestMethod]
    public void AddRepositories_RegistersAllRepositories()
    {
        var services = new ServiceCollection();
        services.AddRepositories();

        Assert.IsTrue(services.Any(s => s.ServiceType == typeof(IUserRepository)));
        Assert.IsTrue(services.Any(s => s.ServiceType == typeof(IProductRepository)));
        Assert.IsTrue(services.Any(s => s.ServiceType == typeof(IPromotionRepository)));
        Assert.IsTrue(services.Any(s => s.ServiceType == typeof(IOrderRepository)));
    }

    [TestMethod]
    public void AddServices_RegistersAllServices()
    {
        var services = new ServiceCollection();
        services.AddServices();

        Assert.IsTrue(services.Any(s => s.ServiceType == typeof(IUserService)));
        Assert.IsTrue(services.Any(s => s.ServiceType == typeof(IProductService)));
        Assert.IsTrue(services.Any(s => s.ServiceType == typeof(IPromotionService)));
        Assert.IsTrue(services.Any(s => s.ServiceType == typeof(IOrderService)));
        Assert.IsTrue(services.Any(s => s.ServiceType == typeof(ITokenService)));
    }

    [TestMethod]
    public void AddDatabase_RegistersDbContext()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DarkKitchenDb"] = "Server=test;Database=test;"
            })
            .Build();

        services.AddDatabase(configuration);

        Assert.IsTrue(services.Any(s => s.ServiceType == typeof(DarkKitchen.DataAccess.DarkKitchenContext)));
    }

    [TestMethod]
    public void AddJwtAuthentication_RegistersAuthentication()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "CAMBIAR_POR_CLAVE_SECRETA_DE_AL_MENOS_32_CARACTERES",
                ["Jwt:Issuer"] = "DarkKitchen",
                ["Jwt:Audience"] = "DarkKitchen"
            })
            .Build();

        services.AddJwtAuthentication(configuration);

        Assert.IsTrue(services.Any(s => s.ServiceType.FullName!.Contains("IAuthenticationSchemeProvider")));
    }

    [TestMethod]
    public void AddJwtAuthentication_ConfiguresJwtBearerOptions()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "CAMBIAR_POR_CLAVE_SECRETA_DE_AL_MENOS_32_CARACTERES",
                ["Jwt:Issuer"] = "DarkKitchen",
                ["Jwt:Audience"] = "DarkKitchen"
            })
            .Build();

        services.AddJwtAuthentication(configuration);

        var provider = services.BuildServiceProvider();
        var options = provider
            .GetRequiredService<IOptionsMonitor<JwtBearerOptions>>()
            .Get(JwtBearerDefaults.AuthenticationScheme);

        Assert.IsTrue(options.TokenValidationParameters.ValidateIssuer);
        Assert.IsTrue(options.TokenValidationParameters.ValidateAudience);
        Assert.IsTrue(options.TokenValidationParameters.ValidateLifetime);
        Assert.IsTrue(options.TokenValidationParameters.ValidateIssuerSigningKey);
        Assert.AreEqual("DarkKitchen", options.TokenValidationParameters.ValidIssuer);
        Assert.AreEqual("DarkKitchen", options.TokenValidationParameters.ValidAudience);
        Assert.IsNotNull(options.TokenValidationParameters.IssuerSigningKey);
    }
}

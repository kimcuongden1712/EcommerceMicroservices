using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Product.API.Extensions;
using Product.API.Repositories.Interfaces;
using Product.API.Services.V1.Interfaces;
using Shared.Configurations;
using Swashbuckle.AspNetCore.Swagger;

namespace Product.API.Tests;

public sealed class ProductInfrastructureRegistrationTests
{
    private static IConfiguration Configuration()=>new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>{
        ["DatabaseSettings:ConnectionString"]="Server=localhost;Database=registration_only",
        ["ApiConfiguration:ApiName"]="product",["ApiConfiguration:ApiVersion"]="v1",
        ["ApiConfiguration:IssuerUri"]="https://identity.test",["ApiConfiguration:IdentityServerBaseUrl"]="https://identity.test"
    }).Build();

    [Fact]
    public void Infrastructure_registers_resolvable_services_and_problem_details_for_model_errors()
    {
        var configuration=Configuration();
        var builder=WebApplication.CreateBuilder(new WebApplicationOptions{EnvironmentName="Testing",ApplicationName=typeof(ServiceExtensions).Assembly.FullName});
        var services=builder.Services;services.AddSingleton(configuration);
        var configure=typeof(ServiceExtensions).GetMethod("AddConfigurationSettings",BindingFlags.NonPublic|BindingFlags.Static)!;
        configure.Invoke(null,[services,configuration]);
        services.AddInfrastructure(configuration, builder.Environment);
        using var provider=services.BuildServiceProvider();using var scope=provider.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IProductRepository>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IAdminCatalogService>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IPublicCatalogService>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IProductImageGalleryService>());
        Assert.True(provider.GetRequiredService<IOptions<RouteOptions>>().Value.LowercaseUrls);
        var model=new ModelStateDictionary();model.AddModelError("name","Required");model.AddModelError("size","");model.SetModelValue("valid", "1", "1");
        var action=new ActionContext(new DefaultHttpContext(),new RouteData(),new ActionDescriptor(),model);
        var result=Assert.IsType<BadRequestObjectResult>(provider.GetRequiredService<IOptions<ApiBehaviorOptions>>().Value.InvalidModelStateResponseFactory(action));
        Assert.Equal(400,result.StatusCode);Assert.Contains("application/problem+json",result.ContentTypes);
        var swagger=provider.GetRequiredService<ISwaggerProvider>().GetSwagger("v1");
        Assert.Equal("Product API V1",swagger.Info.Title);Assert.NotEmpty(swagger.Security!);
    }

    [Fact]
    public void Missing_database_configuration_fails_before_registration()
    {
        var services=new ServiceCollection();var configuration=new ConfigurationBuilder().Build();
        var error=Assert.Throws<TargetInvocationException>(()=>typeof(ServiceExtensions).GetMethod("AddConfigurationSettings",BindingFlags.NonPublic|BindingFlags.Static)!.Invoke(null,[services,configuration]));
        Assert.IsType<ArgumentNullException>(error.InnerException);
    }

    [Theory]
    [InlineData("database_only")] [InlineData("missing_issuer")] [InlineData("missing_api_name")]
    public void Incomplete_api_configuration_is_rejected(string scenario)
    {
        var values=new Dictionary<string,string?>{["DatabaseSettings:ConnectionString"]="Server=localhost;Database=registration_only"};
        if(scenario=="missing_issuer")values["ApiConfiguration:ApiName"]="product";
        if(scenario=="missing_api_name")values["ApiConfiguration:IssuerUri"]="https://identity.test";
        var configuration=new ConfigurationBuilder().AddInMemoryCollection(values).Build();
        var services=new ServiceCollection();services.AddSingleton<IConfiguration>(configuration);
        typeof(ServiceExtensions).GetMethod("AddConfigurationSettings",BindingFlags.NonPublic|BindingFlags.Static)!.Invoke(null,[services,configuration]);
        Assert.Throws<Exception>(()=>services.AddInfrastructure(configuration, Moq.Mock.Of<Microsoft.Extensions.Hosting.IHostEnvironment>()));
    }

    [Theory]
    [InlineData("Development", false)]
    [InlineData("Local", false)]
    [InlineData("Testing", true)]
    [InlineData("Staging", true)]
    [InlineData("Production", true)]
    public async Task Authority_bearer_registration_validates_tokens_and_limits_http_metadata_to_local_environments(string environment, bool requireHttps)
    {
        var configuration = Configuration();
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = environment });
        var services = builder.Services;
        services.AddSingleton(configuration);
        typeof(ServiceExtensions).GetMethod("AddConfigurationSettings", BindingFlags.NonPublic | BindingFlags.Static)!
            .Invoke(null, [services, configuration]);
        services.AddInfrastructure(configuration, builder.Environment);
        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptionsMonitor<JwtBearerOptions>>().Get(JwtBearerDefaults.AuthenticationScheme);
        Assert.Equal("https://identity.test", options.Authority);
        Assert.Equal("product", options.Audience);
        Assert.Equal(requireHttps, options.RequireHttpsMetadata);
        Assert.True(options.TokenValidationParameters.ValidateIssuer);
        Assert.True(options.TokenValidationParameters.ValidateAudience);
        Assert.True(options.TokenValidationParameters.ValidateLifetime);
        Assert.True(options.TokenValidationParameters.ValidateIssuerSigningKey);
        Assert.Equal("product", options.TokenValidationParameters.ValidAudience);
        Assert.Null(options.TokenValidationParameters.IssuerSigningKey);
        var schemes = provider.GetRequiredService<Microsoft.AspNetCore.Authentication.IAuthenticationSchemeProvider>();
        Assert.Equal("Bearer", (await schemes.GetDefaultAuthenticateSchemeAsync())!.Name);
        Assert.Equal("Bearer", (await schemes.GetDefaultChallengeSchemeAsync())!.Name);
    }
}

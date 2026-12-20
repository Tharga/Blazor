using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Tharga.Blazor.Features.BreadCrumbs;
using Tharga.Blazor.Framework;

namespace Tharga.Blazor.Tests;

public class AddThargaBlazorTests
{
    private const string BlazoredNamespace = "Blazored";

    [Fact]
    public void AddThargaBlazor_RegistersBreadCrumbService()
    {
        var services = new ServiceCollection();
        services.AddScoped<Microsoft.AspNetCore.Components.NavigationManager>(_ => new FakeNavigationManager());

        services.AddThargaBlazor();

        var provider = services.BuildServiceProvider();
        var service = provider.GetService<BreadCrumbService>();
        Assert.NotNull(service);
    }

    [Fact]
    public void AddThargaBlazor_BreadCrumbService_UsesRegisteredTextProvider()
    {
        var services = new ServiceCollection();
        services.AddScoped<Microsoft.AspNetCore.Components.NavigationManager>(_ => new FakeNavigationManager("https://localhost/cases"));
        services.AddScoped<IBreadCrumbTextProvider, SwedishTextProvider>();

        services.AddThargaBlazor();

        var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<BreadCrumbService>();
        Assert.Equal("Ärenden", service.BreadCrumbItems.Single().Text);
    }

    [Fact]
    public void AddThargaBlazor_BreadCrumbService_WorksWithoutTextProvider()
    {
        var services = new ServiceCollection();
        services.AddScoped<Microsoft.AspNetCore.Components.NavigationManager>(_ => new FakeNavigationManager("https://localhost/cases"));

        services.AddThargaBlazor();

        var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<BreadCrumbService>();
        Assert.Equal("Cases", service.BreadCrumbItems.Single().Text);
    }

    private class SwedishTextProvider : IBreadCrumbTextProvider
    {
        public string? GetText(string segment, string path) => segment == "cases" ? "Ärenden" : null;
    }

    [Fact]
    public void AddThargaBlazor_RegistersNothingFromBlazored()
    {
        var services = new ServiceCollection();

        services.AddThargaBlazor();

        Assert.DoesNotContain(services, d => d.ServiceType.Namespace?.StartsWith(BlazoredNamespace) == true);
    }

    [Fact]
    public void AddThargaBlazor_RegistersBlazorOptionsWithTitle()
    {
        var services = new ServiceCollection();

        services.AddThargaBlazor(o => o.Title = "My App");

        var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<BlazorOptions>>();
        Assert.Equal("My App", options.Value.Title);
    }

    [Fact]
    public void AddThargaBlazor_WithoutTitle_RegistersBlazorOptionsWithNullTitle()
    {
        var services = new ServiceCollection();

        services.AddThargaBlazor();

        var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<BlazorOptions>>();
        Assert.Null(options.Value.Title);
    }

    [Fact]
    public void AddThargaBlazor_WithConfiguration_BindsTitleFromConfig()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Tharga:Blazor:Title"] = "Config Title"
            })
            .Build();

        services.AddThargaBlazor(configuration: configuration);

        var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<BlazorOptions>>();
        Assert.Equal("Config Title", options.Value.Title);
    }

    [Fact]
    public void AddThargaBlazor_CodeOverridesConfiguration()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Tharga:Blazor:Title"] = "Config Title"
            })
            .Build();

        services.AddThargaBlazor(o => o.Title = "Code Title", configuration);

        var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<BlazorOptions>>();
        Assert.Equal("Code Title", options.Value.Title);
    }
}

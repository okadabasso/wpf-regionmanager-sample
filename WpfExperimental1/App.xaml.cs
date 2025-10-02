using System.Configuration;
using System.Data;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using NLog.Extensions.Logging;
using WpfExperimental1.ViewModels;
using WpfExperimental1.Views;
using System.IO;
using Microsoft.Extensions.Hosting;
using DryIoc.Microsoft.DependencyInjection;
using DryIoc;
using System.Reflection;

namespace WpfExperimental1;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private IServiceProvider _serviceProvider = null!;

    override protected void OnStartup(StartupEventArgs e)
    {
        Console.WriteLine("OnStartup");

        var host = CreateHostBuilder().Build();
        _serviceProvider = host.Services;

        base.OnStartup(e);
        MainWindow mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        if (mainWindow == null)
        {
            throw new ConfigurationErrorsException("MainWindow not found");
        }
        mainWindow.Show();
    }

    private IHostBuilder CreateHostBuilder()
    {
        return Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration((context, builder) =>
            {
                var env = context.HostingEnvironment;
                builder.SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true, reloadOnChange: true);
    

        })
            .ConfigureServices((context, services) =>
            {
                ConfigureLogging(services, context.Configuration);
                ConfigureDbContext(services, context.Configuration);
                ConfigureSettings(services, context.Configuration);

            })
            .UseServiceProviderFactory(new DryIocServiceProviderFactory())
            .ConfigureContainer<Container>((context, container) =>
            {
                ConfigureContainer(container);
            });
    }
    private void ConfigureLogging(IServiceCollection services, IConfiguration configuration)
    {
        services.AddLogging(builder =>
        {
            NLog.LogManager.Configuration = new NLogLoggingConfiguration(configuration.GetSection("NLog"));

            builder.ClearProviders();
            builder.SetMinimumLevel(LogLevel.Trace);
            builder.AddNLog(configuration);
        });
    }
    private void ConfigureDbContext(IServiceCollection services, IConfiguration configuration)
    {
        // todo: add dbcontext configuration
    }
    private void ConfigureSettings(IServiceCollection services, IConfiguration configuration)
    {
        // var sampleSettings = new SampleSettings();
        // configuration.GetSection("SampleSettings").Bind(sampleSettings);
        // services.AddSingleton(sampleSettings);
   }
    private void ConfigureContainer(IContainer container)
    {

        container.Register<MainWindow>();
        container.Register<MainWindowViewModel>(Reuse.Singleton);
    }
}


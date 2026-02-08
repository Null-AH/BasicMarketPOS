using Market;
using Market.Data;
using Market.Services;
using Market.Stores;
using Market.ViewModels;
using Market.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Configuration;
using System.Data;
using System.IO;
using System.Windows;
namespace Market
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : System.Windows.Application
    {
        private readonly IHost _host;

        public App()
        {
            _host = Host.CreateDefaultBuilder().ConfigureAppConfiguration((context, config) =>
            {
                config.SetBasePath(Directory.GetCurrentDirectory());
                config.AddJsonFile("appsetting.json", optional: false, reloadOnChange: true);
            })
                .ConfigureServices((context, services) =>
                {
                    string connectionString = context.Configuration.GetConnectionString("DefaultConnection");
                    
                    services.AddDbContext<MarketDbContext>(options =>
                    options.UseSqlServer(connectionString),
                    ServiceLifetime.Transient
                    );

                    services.AddTransient<MarketViewModel>();
                    services.AddTransient<InventoryViewModel>();
                    services.AddTransient<MarketBillsViewModel>();
                    services.AddTransient<PrintService>();

                    services.AddSingleton<MainWindow>();
                    services.AddSingleton<InventoryStore>();
                    services.AddSingleton<BillStore>();

                    services.AddTransient<MarketSellingWindow>();

                })
                .Build();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            await _host.StartAsync();

            var mainWindow = _host.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();

            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            await _host.StopAsync();
            _host.Dispose();
            base.OnExit(e);
        }
    }

}

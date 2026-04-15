using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using PdfAnalyzer.App.ViewModels;
using PdfAnalyzer.Core.Services;

namespace PdfAnalyzer.App;

public partial class App : Application
{
    private ServiceProvider? _serviceProvider;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();

        // Core services
        services.AddSingleton<IContentStreamParser, ContentStreamParser>();
        services.AddSingleton<IPdfParsingService, PdfParsingService>();
        services.AddSingleton<IContentStreamComparer, ContentStreamComparer>();
        services.AddSingleton<ISearchService, SearchService>();
        services.AddSingleton<IStructureService, StructureService>();

        // ViewModels
        services.AddTransient<MainViewModel>();

        _serviceProvider = services.BuildServiceProvider();

        var mainWindow = new MainWindow
        {
            DataContext = _serviceProvider.GetRequiredService<MainViewModel>()
        };
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider?.Dispose();
        base.OnExit(e);
    }
}

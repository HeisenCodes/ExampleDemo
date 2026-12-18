using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using ExampleDemo.ViewModels;
using ExampleDemo.Views;

namespace ExampleDemo;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
		// Register all the services needed for the application to run
        var collection = new ServiceCollection();
        collection.AddCommonServices();

		// Creates a ServiceProvider containing services from the provided IServiceCollection
        var services = collection.BuildServiceProvider();

		// Register your DI-aware ViewLocator
        DataTemplates.Add(new ViewLocator(services));

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindowView()
			{
				DataContext = services.GetRequiredService<MainWindowViewModel>()
			};

			desktop.Exit += (_,_) => services.Dispose();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
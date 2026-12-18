using Microsoft.Extensions.DependencyInjection;
using ExampleDemo.ViewModels;

namespace ExampleDemo;

public static class ServiceCollectionExtensions
{
	public static void AddCommonServices(this IServiceCollection collection)
	{
		// ViewModels
		collection.AddSingleton<MainWindowViewModel>();	
	}
}
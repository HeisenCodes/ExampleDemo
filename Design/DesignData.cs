using System;
using Microsoft.Extensions.DependencyInjection;
using ExampleDemo.ViewModels;

namespace ExampleDemo.Design;

public static class DesignData
{
	private static readonly IServiceProvider _provider;

	static DesignData()
	{
		var collection = new ServiceCollection();

		// Register ViewModels Here
		collection.AddSingleton<MainWindowViewModel>();

		_provider = collection.BuildServiceProvider();
	}

	// For Design.DataContext
	public static MainWindowViewModel MainWindowViewModel => _provider.GetRequiredService<MainWindowViewModel>();
}

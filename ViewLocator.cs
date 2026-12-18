using System;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using ExampleDemo.ViewModels;

namespace ExampleDemo;

public class ViewLocator : IDataTemplate
{
	private readonly IServiceProvider _services;

    public ViewLocator(IServiceProvider services)
    {
        _services = services;
    }

    public Control? Build(object? data)
    {
        return data switch
		{
			// MainWindowViewModel => _services.GetRequiredService<MainWindowView>(),  Just for reference, not needed for root window, it is assigned manually.
			_ => new TextBlock { Text = $"No view for {data?.GetType().Name}" }
		};
    }

    public bool Match(object? data)
    {
        return data is ViewModelBase;
    }
}

using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExampleDemo.Models;

namespace ExampleDemo.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
	public ObservableCollection<ItemModel> Items { get; } = [];

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(RemoveItemCommand))]
	public partial ItemModel? SelectedItem {get; set;}

	public int TotalCountSum => Items.Sum(x => x.Count);

	public MainWindowViewModel()
	{
		Items.CollectionChanged += OnCollectionChanged;
	}

	void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
	{
		OnPropertyChanged(nameof(TotalCountSum));
	}

	[RelayCommand]
	private void AddItem()
	{
		var rnd = new Random();
		var newItem = new ItemModel(rnd.Next(1, 11));
		Items.Add(newItem);
		SelectedItem = newItem;
	}


	private bool CanRemoveItem => SelectedItem != null;
	[RelayCommand(CanExecute = nameof(CanRemoveItem))]
	private void RemoveItem()
	{
		if (SelectedItem is not null)
		{
			Items.Remove(SelectedItem);
		}
	}
}

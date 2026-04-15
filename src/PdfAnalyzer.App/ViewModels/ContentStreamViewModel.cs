using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using PdfAnalyzer.App.Messages;
using PdfAnalyzer.Core.Models;

namespace PdfAnalyzer.App.ViewModels;

public partial class ContentStreamViewModel : ObservableObject
{
    [ObservableProperty] private ContentStreamModel? _contentStream;
    [ObservableProperty] private ContentOperator? _selectedOperator;
    [ObservableProperty] private string _rawStreamText = string.Empty;
    [ObservableProperty] private OperatorCategory? _categoryFilter;

    public ObservableCollection<ContentOperator> Operators { get; } = [];
    public ICollectionView FilteredOperators { get; }

    public ObservableCollection<OperatorCategory> AvailableCategories { get; } = [];

    public ContentStreamViewModel()
    {
        FilteredOperators = CollectionViewSource.GetDefaultView(Operators);
        FilteredOperators.Filter = FilterOperator;

        foreach (var cat in Enum.GetValues<OperatorCategory>())
        {
            AvailableCategories.Add(cat);
        }
    }

    public void LoadContentStream(ContentStreamModel stream)
    {
        ContentStream = stream;
        Operators.Clear();
        foreach (var op in stream.Operators)
        {
            Operators.Add(op);
        }
        RawStreamText = stream.RawText;
    }

    partial void OnCategoryFilterChanged(OperatorCategory? value)
    {
        FilteredOperators.Refresh();
    }

    partial void OnSelectedOperatorChanged(ContentOperator? value)
    {
        if (value != null)
        {
            WeakReferenceMessenger.Default.Send(new OperatorSelectedMessage(value));
        }
    }

    [RelayCommand]
    private void ClearFilter()
    {
        CategoryFilter = null;
    }

    private bool FilterOperator(object obj)
    {
        if (CategoryFilter == null) return true;
        return obj is ContentOperator op && op.Category == CategoryFilter;
    }
}

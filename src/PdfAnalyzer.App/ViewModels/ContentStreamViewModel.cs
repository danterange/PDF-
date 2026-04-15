using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using PdfAnalyzer.App.Messages;
using PdfAnalyzer.Core.Models;
using PdfAnalyzer.Core.Services;

namespace PdfAnalyzer.App.ViewModels;

public partial class ContentStreamViewModel : ObservableObject
{
    [ObservableProperty] private ContentStreamModel? _contentStream;
    [ObservableProperty] private ContentOperator? _selectedOperator;
    [ObservableProperty] private string _rawStreamText = string.Empty;
    [ObservableProperty] private string _editableStreamText = string.Empty;
    [ObservableProperty] private OperatorCategory? _categoryFilter;
    [ObservableProperty] private bool _isEdited;

    // Fired when we need the View to scroll the DataGrid to a specific row
    public event Action<int>? ScrollToOperatorRequested;

    // Info needed for the "Apply & Preview" feature
    public string? SourcePdfPath { get; set; }
    public int SourcePageNumber { get; set; }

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

        // Subscribe: when a search result is clicked, select + scroll to the operator
        WeakReferenceMessenger.Default.Register<SearchResultSelectedMessage>(this, (_, msg) =>
        {
            var idx = msg.Result.ContentStreamOperatorIndex;
            if (idx >= 0 && idx < Operators.Count)
            {
                SelectedOperator = Operators[idx];
                ScrollToOperatorRequested?.Invoke(idx);
            }
        });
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
        EditableStreamText = stream.RawText;
        IsEdited = false;
    }

    partial void OnEditableStreamTextChanged(string value)
    {
        IsEdited = value != RawStreamText;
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

    [RelayCommand]
    private void ResetEdit()
    {
        EditableStreamText = RawStreamText;
        IsEdited = false;
    }

    [RelayCommand]
    private void ApplyAndPreview()
    {
        if (string.IsNullOrEmpty(SourcePdfPath) || SourcePageNumber <= 0)
        {
            MessageBox.Show("No source PDF loaded.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            var writer = new PdfContentStreamWriter();
            var tempPath = writer.CreateModifiedPdf(SourcePdfPath, SourcePageNumber, EditableStreamText);

            // Open with system default PDF viewer
            Process.Start(new ProcessStartInfo(tempPath) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to create modified PDF:\n{ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private bool FilterOperator(object obj)
    {
        if (CategoryFilter == null) return true;
        return obj is ContentOperator op && op.Category == CategoryFilter;
    }
}

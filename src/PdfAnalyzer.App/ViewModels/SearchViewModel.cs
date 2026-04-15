using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using PdfAnalyzer.App.Messages;
using PdfAnalyzer.Core.Models;
using PdfAnalyzer.Core.Services;

namespace PdfAnalyzer.App.ViewModels;

public partial class SearchViewModel : ObservableObject
{
    private readonly ISearchService _searchService;

    [ObservableProperty] private string _searchQuery = string.Empty;
    [ObservableProperty] private bool _caseSensitive;
    [ObservableProperty] private bool _wholeWord;
    [ObservableProperty] private bool _useRegex;
    [ObservableProperty] private bool _isSearching;
    [ObservableProperty] private SearchResult? _selectedResult;
    [ObservableProperty] private string _resultSummary = string.Empty;

    public PdfDocumentModel? Document { get; set; }
    public ObservableCollection<SearchResult> Results { get; } = [];

    public SearchViewModel(ISearchService searchService)
    {
        _searchService = searchService;
    }

    [RelayCommand]
    private async Task ExecuteSearchAsync()
    {
        if (Document == null || string.IsNullOrWhiteSpace(SearchQuery))
            return;

        IsSearching = true;
        Results.Clear();

        try
        {
            var options = new SearchOptions
            {
                CaseSensitive = CaseSensitive,
                WholeWord = WholeWord,
                UseRegex = UseRegex,
            };

            var results = await Task.Run(() => _searchService.Search(Document, SearchQuery, options));

            foreach (var result in results)
            {
                Results.Add(result);
            }

            ResultSummary = string.Format(
                System.Globalization.CultureInfo.CurrentCulture,
                "{0} results found", results.Count);
        }
        catch (Exception ex)
        {
            ResultSummary = $"Error: {ex.Message}";
        }
        finally
        {
            IsSearching = false;
        }
    }

    partial void OnSelectedResultChanged(SearchResult? value)
    {
        if (value != null)
        {
            WeakReferenceMessenger.Default.Send(new SearchResultSelectedMessage(value));
        }
    }
}

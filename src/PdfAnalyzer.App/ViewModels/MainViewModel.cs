using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Win32;
using PdfAnalyzer.App.Messages;
using PdfAnalyzer.Core.Models;
using PdfAnalyzer.Core.Services;

namespace PdfAnalyzer.App.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IPdfParsingService _parsingService;
    private readonly ISearchService _searchService;
    private readonly IContentStreamComparer _comparer;
    private readonly IStructureService _structureService;

    [ObservableProperty] private PdfDocumentModel? _leftDocument;
    [ObservableProperty] private PdfDocumentModel? _rightDocument;
    [ObservableProperty] private bool _isComparisonMode;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string _statusText = string.Empty;
    [ObservableProperty] private int _activeBottomTab;

    public PdfDocumentViewModel LeftDocumentVm { get; }
    public PdfDocumentViewModel RightDocumentVm { get; }
    public SearchViewModel SearchVm { get; }
    public ComparisonViewModel ComparisonVm { get; }

    public MainViewModel(
        IPdfParsingService parsingService,
        ISearchService searchService,
        IContentStreamComparer comparer,
        IStructureService structureService)
    {
        _parsingService = parsingService;
        _searchService = searchService;
        _comparer = comparer;
        _structureService = structureService;

        LeftDocumentVm = new PdfDocumentViewModel(parsingService, structureService, isLeft: true);
        RightDocumentVm = new PdfDocumentViewModel(parsingService, structureService, isLeft: false);
        SearchVm = new SearchViewModel(searchService);
        ComparisonVm = new ComparisonViewModel(comparer);

        // When a search result is clicked: switch to Content Stream tab,
        // and navigate to the correct page if needed
        WeakReferenceMessenger.Default.Register<SearchResultSelectedMessage>(this, async (_, msg) =>
        {
            var result = msg.Result;

            // If the result is on a different page, navigate first
            if (LeftDocumentVm.SelectedPage?.PageNumber != result.PageNumber)
            {
                await LeftDocumentVm.SelectPageAsync(result.PageNumber);
            }

            // Switch bottom tab to Content Stream
            ActiveBottomTab = 0;
        });
    }

    [RelayCommand]
    private async Task OpenLeftDocumentAsync()
    {
        var path = ShowOpenFileDialog();
        if (path == null) return;

        IsLoading = true;
        StatusText = "Loading...";
        try
        {
            LeftDocument?.Dispose();
            LeftDocument = await Task.Run(() => _parsingService.OpenDocument(path));
            await LeftDocumentVm.LoadDocumentAsync(LeftDocument);
            SearchVm.Document = LeftDocument;

            // Pass file path to ContentStreamViewModel for "Apply & Preview"
            LeftDocumentVm.ContentStreamVm.SourcePdfPath = path;

            StatusText = $"{LeftDocument.FileName} - {LeftDocument.PageCount} pages";
            WeakReferenceMessenger.Default.Send(new DocumentOpenedMessage(path, true));
        }
        catch (Exception ex)
        {
            MessageBox.Show($"{ex.Message}\n\n{ex.StackTrace}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            StatusText = "Failed to load document";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task OpenRightDocumentAsync()
    {
        var path = ShowOpenFileDialog();
        if (path == null) return;

        IsLoading = true;
        try
        {
            RightDocument?.Dispose();
            RightDocument = await Task.Run(() => _parsingService.OpenDocument(path));
            await RightDocumentVm.LoadDocumentAsync(RightDocument);
            IsComparisonMode = true;
            WeakReferenceMessenger.Default.Send(new DocumentOpenedMessage(path, false));
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void ComparePages()
    {
        if (LeftDocumentVm.SelectedPage != null && RightDocumentVm.SelectedPage != null)
        {
            ComparisonVm.CompareStreams(
                LeftDocumentVm.SelectedPage.ContentStream,
                RightDocumentVm.SelectedPage.ContentStream);
            ActiveBottomTab = 2;
        }
    }

    [RelayCommand]
    private void SwitchLanguage(string cultureName)
    {
        var culture = new System.Globalization.CultureInfo(cultureName);
        System.Threading.Thread.CurrentThread.CurrentUICulture = culture;
        System.Threading.Thread.CurrentThread.CurrentCulture = culture;
        WeakReferenceMessenger.Default.Send(new LanguageChangedMessage(cultureName));
    }

    private static string? ShowOpenFileDialog()
    {
        var dialog = new OpenFileDialog
        {
            Filter = "PDF Files (*.pdf)|*.pdf|All Files (*.*)|*.*",
            Title = "Open PDF File"
        };
        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }
}

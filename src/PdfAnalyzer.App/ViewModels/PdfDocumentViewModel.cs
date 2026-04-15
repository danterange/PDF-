using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using PdfAnalyzer.App.Messages;
using PdfAnalyzer.Core.Models;
using PdfAnalyzer.Core.Services;

namespace PdfAnalyzer.App.ViewModels;

public partial class PdfDocumentViewModel : ObservableObject
{
    private readonly IPdfParsingService _parsingService;
    private readonly IStructureService _structureService;
    private readonly bool _isLeft;
    private bool _isLoadingDocument;

    [ObservableProperty] private PdfDocumentModel? _document;
    [ObservableProperty] private PdfPageModel? _selectedPage;
    [ObservableProperty] private int _selectedPageIndex = -1;

    public ObservableCollection<PageListItem> Pages { get; } = [];
    public ContentStreamViewModel ContentStreamVm { get; } = new();
    public ResourceInspectorViewModel ResourcesVm { get; } = new();
    public StructureTreeViewModel StructureVm { get; }

    public PdfDocumentViewModel(IPdfParsingService parsingService, IStructureService structureService, bool isLeft)
    {
        _parsingService = parsingService;
        _structureService = structureService;
        _isLeft = isLeft;
        StructureVm = new StructureTreeViewModel(structureService);
    }

    public async Task LoadDocumentAsync(PdfDocumentModel document)
    {
        _isLoadingDocument = true;
        try
        {
            Document = document;
            Pages.Clear();

            for (int i = 1; i <= document.PageCount; i++)
            {
                Pages.Add(new PageListItem { PageNumber = i });
            }
        }
        finally
        {
            _isLoadingDocument = false;
        }

        if (document.PageCount > 0)
        {
            await SelectPageAsync(1);
        }

        try
        {
            StructureVm.LoadDocument(document);
        }
        catch
        {
            // Structure loading is non-critical
        }
    }

    public async Task SelectPageAsync(int pageNumber)
    {
        if (Document == null) return;

        try
        {
            var page = await Task.Run(() => _parsingService.LoadPage(Document, pageNumber));
            SelectedPage = page;

            _isLoadingDocument = true;
            SelectedPageIndex = pageNumber - 1;
            _isLoadingDocument = false;

            ContentStreamVm.SourcePageNumber = pageNumber;
            ContentStreamVm.LoadContentStream(page.ContentStream);
            ResourcesVm.LoadResources(page.Resources, page.OptionalContentGroups);
            WeakReferenceMessenger.Default.Send(new PageSelectedMessage(pageNumber, _isLeft));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"SelectPageAsync error: {ex}");
        }
    }

    partial void OnSelectedPageIndexChanged(int value)
    {
        if (_isLoadingDocument) return;
        if (value >= 0 && value < Pages.Count)
        {
            _ = SelectPageAsync(value + 1);
        }
    }
}

public class PageListItem
{
    public int PageNumber { get; init; }
    public override string ToString() => $"Page {PageNumber}";
}

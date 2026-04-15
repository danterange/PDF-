using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PdfAnalyzer.Core.Models;
using PdfAnalyzer.Core.Services;

namespace PdfAnalyzer.App.ViewModels;

public partial class StructureTreeViewModel : ObservableObject
{
    private readonly IStructureService _structureService;
    private PdfDocumentModel? _document;

    [ObservableProperty] private int _activeView; // 0=ObjectTree, 1=PageTree, 2=XRef

    public ObservableCollection<ObjectNodeViewModel> RootNodes { get; } = [];
    public ObservableCollection<CrossReferenceEntry> XRefEntries { get; } = [];

    public StructureTreeViewModel(IStructureService structureService)
    {
        _structureService = structureService;
    }

    public void LoadDocument(PdfDocumentModel document)
    {
        _document = document;
        LoadObjectTree();
    }

    [RelayCommand]
    private void SwitchView(string view)
    {
        ActiveView = view switch
        {
            "ObjectTree" => 0,
            "PageTree" => 1,
            "XRef" => 2,
            _ => 0
        };

        switch (ActiveView)
        {
            case 0: LoadObjectTree(); break;
            case 1: LoadPageTree(); break;
            case 2: LoadXRefTable(); break;
        }
    }

    private void LoadObjectTree()
    {
        if (_document == null) return;
        RootNodes.Clear();
        try
        {
            var root = _structureService.BuildObjectTree(_document);
            RootNodes.Add(new ObjectNodeViewModel(root));
        }
        catch { }
    }

    private void LoadPageTree()
    {
        if (_document == null) return;
        RootNodes.Clear();
        try
        {
            var root = _structureService.BuildPageTree(_document);
            foreach (var child in root.Children)
            {
                RootNodes.Add(new ObjectNodeViewModel(child));
            }
        }
        catch { }
    }

    private void LoadXRefTable()
    {
        if (_document == null) return;
        XRefEntries.Clear();
        try
        {
            var entries = _structureService.GetCrossReferenceTable(_document);
            foreach (var entry in entries)
            {
                XRefEntries.Add(entry);
            }
        }
        catch { }
    }
}

public partial class ObjectNodeViewModel : ObservableObject
{
    public PdfObjectNode Node { get; }

    [ObservableProperty] private bool _isExpanded;

    public string Label => Node.Label;
    public string Value => Node.Value;
    public string ObjectType => Node.ObjectType;
    public bool HasChildren => Node.Children.Count > 0;

    public ObservableCollection<ObjectNodeViewModel> Children { get; } = [];

    public ObjectNodeViewModel(PdfObjectNode node)
    {
        Node = node;
        if (node.Children.Count > 0)
        {
            // Add placeholder for lazy loading
            foreach (var child in node.Children)
            {
                Children.Add(new ObjectNodeViewModel(child));
            }
        }
    }
}

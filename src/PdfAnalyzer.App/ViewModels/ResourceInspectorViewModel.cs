using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using PdfAnalyzer.Core.Models;

namespace PdfAnalyzer.App.ViewModels;

public partial class ResourceInspectorViewModel : ObservableObject
{
    [ObservableProperty] private int _selectedTab;

    public ObservableCollection<FontInfo> Fonts { get; } = [];
    public ObservableCollection<ImageInfo> Images { get; } = [];
    public ObservableCollection<XObjectInfo> FormXObjects { get; } = [];
    public ObservableCollection<OcgLayerInfo> Layers { get; } = [];
    public ObservableCollection<KeyValuePair<string, string>> ExtGState { get; } = [];
    public ObservableCollection<KeyValuePair<string, string>> ColorSpaces { get; } = [];

    public void LoadResources(PageResources resources, IReadOnlyList<OcgLayerInfo> ocgLayers)
    {
        Fonts.Clear();
        Images.Clear();
        FormXObjects.Clear();
        Layers.Clear();
        ExtGState.Clear();
        ColorSpaces.Clear();

        foreach (var f in resources.Fonts) Fonts.Add(f);
        foreach (var i in resources.Images) Images.Add(i);
        foreach (var x in resources.FormXObjects) FormXObjects.Add(x);
        foreach (var l in ocgLayers) Layers.Add(l);
        foreach (var e in resources.ExtGState) ExtGState.Add(e);
        foreach (var c in resources.ColorSpaces) ColorSpaces.Add(c);
    }
}

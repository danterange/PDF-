using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PdfAnalyzer.Core.Models;
using PdfAnalyzer.Core.Services;

namespace PdfAnalyzer.App.ViewModels;

public partial class ComparisonViewModel : ObservableObject
{
    private readonly IContentStreamComparer _comparer;

    [ObservableProperty] private ComparisonResult? _result;
    [ObservableProperty] private string _summary = string.Empty;
    [ObservableProperty] private int _currentDiffIndex = -1;

    public ObservableCollection<DiffLine> LeftLines { get; } = [];
    public ObservableCollection<DiffLine> RightLines { get; } = [];

    private readonly List<int> _diffIndices = [];

    public ComparisonViewModel(IContentStreamComparer comparer)
    {
        _comparer = comparer;
    }

    public void CompareStreams(ContentStreamModel left, ContentStreamModel right)
    {
        Result = _comparer.Compare(left, right);

        LeftLines.Clear();
        RightLines.Clear();
        _diffIndices.Clear();

        foreach (var line in Result.LeftLines)
        {
            LeftLines.Add(line);
        }
        foreach (var line in Result.RightLines)
        {
            RightLines.Add(line);
        }

        for (int i = 0; i < LeftLines.Count; i++)
        {
            if (LeftLines[i].ChangeType != DiffChangeType.Unchanged)
                _diffIndices.Add(i);
        }

        Summary = $"+{Result.AddedCount}  -{Result.RemovedCount}  ={Result.UnchangedCount}";
        CurrentDiffIndex = _diffIndices.Count > 0 ? 0 : -1;
    }

    [RelayCommand]
    private void NextDifference()
    {
        if (_diffIndices.Count == 0) return;
        CurrentDiffIndex = (CurrentDiffIndex + 1) % _diffIndices.Count;
    }

    [RelayCommand]
    private void PreviousDifference()
    {
        if (_diffIndices.Count == 0) return;
        CurrentDiffIndex = (CurrentDiffIndex - 1 + _diffIndices.Count) % _diffIndices.Count;
    }

    public int CurrentDiffLineIndex => CurrentDiffIndex >= 0 && CurrentDiffIndex < _diffIndices.Count
        ? _diffIndices[CurrentDiffIndex] : -1;
}

using System.Windows.Controls;
using PdfAnalyzer.App.ViewModels;

namespace PdfAnalyzer.App.Views;

public partial class ContentStreamView : UserControl
{
    public ContentStreamView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object sender, System.Windows.DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue is ContentStreamViewModel oldVm)
            oldVm.ScrollToOperatorRequested -= ScrollToOperator;

        if (e.NewValue is ContentStreamViewModel newVm)
            newVm.ScrollToOperatorRequested += ScrollToOperator;
    }

    private void ScrollToOperator(int operatorIndex)
    {
        if (OperatorGrid.Items.Count == 0) return;

        // Find the item with this Index in the (potentially filtered) view
        foreach (var item in OperatorGrid.Items)
        {
            if (item is Core.Models.ContentOperator op && op.Index == operatorIndex)
            {
                OperatorGrid.SelectedItem = op;
                OperatorGrid.ScrollIntoView(op);
                return;
            }
        }

        // Fallback: scroll to the closest item
        if (operatorIndex < OperatorGrid.Items.Count)
        {
            var item = OperatorGrid.Items[operatorIndex];
            OperatorGrid.SelectedItem = item;
            OperatorGrid.ScrollIntoView(item);
        }
    }
}

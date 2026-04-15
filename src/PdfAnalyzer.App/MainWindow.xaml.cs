using System.Windows;
using System.Windows.Controls;
using PdfAnalyzer.App.ViewModels;

namespace PdfAnalyzer.App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void LanguageCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (sender is ComboBox combo && DataContext is MainViewModel vm)
        {
            var cultureName = combo.SelectedIndex == 1 ? "zh-CN" : "en-US";
            vm.SwitchLanguageCommand.Execute(cultureName);
        }
    }
}

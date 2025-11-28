using Avalonia.Controls;
using Avalonia.Interactivity;
using global::LifeGame;

namespace LifeGame.Avalonia;

public partial class FavoritesWindow : Window
{
    private Scanner? _scanner;
    
    public FavoritesWindow()
    {
        InitializeComponent();
    }
    
    public FavoritesWindow(Terrain terrain) : this()
    {
        _scanner = new Scanner(terrain);
        this.DataContext = _scanner;
        this.Resources.Add("Patterns", _scanner.Patterns);
        _scanner.Scan(terrain.Cells);
    }
    
    public void ToggleScannerButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_scanner == null)
            return;
        
        _scanner.ToggleScanning();
        
        if (sender is Button button)
        {
            button.Content = _scanner.IsEnabled ? "Disable Scanner" : "Enable Scanner";
        }
    }
}


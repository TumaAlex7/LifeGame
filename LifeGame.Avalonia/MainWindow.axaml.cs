using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using global::LifeGame;

namespace LifeGame.Avalonia;

public partial class MainWindow : Window
{
    private Terrain? _terrain;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void InitializeGame(int width, int height)
    {
        _terrain = new Terrain(width, height);
        this.DataContext = _terrain;

        GameSetForm.IsVisible = false;
        ActingPanel.IsVisible = true;

        FavoritesWindow favoritesWindow = new(_terrain);
        favoritesWindow.Show();

        System.Threading.Tasks.Task.Run(() => _terrain.SimulationLoop());
    }

    public void StartButton_Click(object? sender, RoutedEventArgs eventArgs)
    => InitializeGame((int)WidthInput.Value, (int)HeightInput.Value);

    public void ToggleButton_Click(object? sender, RoutedEventArgs eventArgs)
    {
        if (_terrain == null)
            return;
        
        _terrain.ToggleSimulation();
        
        if (sender is Button button)
        {
            button.Content = _terrain.IsRunning ? "Pause" : "Resume";
        }
    }
}
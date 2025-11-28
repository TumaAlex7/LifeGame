using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;

namespace LifeGame
{
    public class Scanner : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public int Height { get; private set; }
        public int Width { get; private set; }
        public List<RlePattern> Patterns { get; private set; } = new();
        public int[,] PatternMatches { get; private set; }
        
        private Terrain? _terrain;
        
        private bool _isEnabled = true;
        public bool IsEnabled
        {
            get => _isEnabled;
            set
            {
                _isEnabled = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsEnabled)));
            }
        }

        private static readonly (int dx, int dy)[] NeighborOffsets = new (int, int)[]
        {
            (-1, -1), (-1, 0), (-1, 1),
            (0, -1),            (0, 1),
            (1, -1),  (1, 0),   (1, 1)
        };

        public IEnumerable<int> PatternMatchesFlat
        {
            get
            {
                // Transpose: yield in column-major order (y first, then x)
                // This fixes the y=-x reflection issue
                for (int y = 0; y < Width; y++)
                    for (int x = 0; x < Height; x++)
                        yield return PatternMatches[x, y];
            }
        }

        public Scanner(Terrain terrain)
        {
            _terrain = terrain;
            Width = terrain.Width;
            Height = terrain.Height;
            PatternMatches = new int[Height, Width];
            for (int x = 0; x < Height; x++)
                for (int y = 0; y < Width; y++)
                    PatternMatches[x, y] = -1;

            LoadPatterns();

            terrain.TurnFinished += Scan;
        }

        private void LoadPatterns()
        {
            var assemblyLocation = System.Reflection.Assembly.GetExecutingAssembly().Location;
            var assemblyDirectory = Path.GetDirectoryName(assemblyLocation) ?? Directory.GetCurrentDirectory();
            var patternsPath = Path.Combine(assemblyDirectory, "Patterns");

            if (!Directory.Exists(patternsPath))
                return;

            foreach (var file in Directory.GetFiles(patternsPath, "*.rle"))
            {
                try
                {
                    var pattern = RlePattern.Parse(File.ReadAllText(file));
                    Patterns.Add(pattern);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to load pattern from {file}: {ex.Message}");
                }
            }
        }

        public void Scan(object? sender, EventArgs e)
        {
            if (!IsEnabled)
                return;
                
            if (sender is Terrain terrain)
                Scan(terrain.Cells);
        }

        public void Scan(BitMatrix cells)
        {
            if (!IsEnabled)
                return;
                
            for (int x = 0; x < Height; x++)
                for (int y = 0; y < Width; y++)
                    PatternMatches[x, y] = -1;

            BitMatrix visited = new(Height, Width);

            ((int X, int Y) start, BitMatrix colony) GetColony(int startX, int startY)
            {
                List<(int x, int y)> coordinates = new();
                Queue<(int x, int y)> queue = new();

                queue.Enqueue((startX, startY));
                visited[startX, startY] = true;

                int minX = startX, maxX = startX;
                int minY = startY, maxY = startY;

                while (queue.Count > 0)
                {
                    var (currentX, currentY) = queue.Dequeue();
                    coordinates.Add((currentX, currentY));
                    minX = Math.Min(minX, currentX);
                    maxX = Math.Max(maxX, currentX);
                    minY = Math.Min(minY, currentY);
                    maxY = Math.Max(maxY, currentY);

                    foreach (var (dx, dy) in NeighborOffsets)
                    {
                        int nx = currentX + dx;
                        int ny = currentY + dy;
                        if (nx < 0 || nx >= Height || ny < 0 || ny >= Width)
                            continue;
                        if (visited[nx, ny] || !cells[nx, ny])
                            continue;

                        visited[nx, ny] = true;
                        queue.Enqueue((nx, ny));
                    }
                }

                int componentHeight = maxX - minX + 1;
                int componentWidth = maxY - minY + 1;
                BitMatrix component = new(componentHeight, componentWidth);
                foreach (var (cx, cy) in coordinates)
                    component[cx - minX, cy - minY] = true;

                return ((minX, minY), component);
            }

            for (int x = 0; x < Height; x++)
            {
                for (int y = 0; y < Width; y++)
                {
                    if (!cells[x, y] || visited[x, y])
                        continue;

                    var component = GetColony(x, y);
                    int patternIndex = FindPattern(component.colony);
                    if (patternIndex == -1)
                        continue;

                    for (int i = 0; i < component.colony.Height; i++)
                        for (int j = 0; j < component.colony.Width; j++)
                            if (component.colony[i, j])
                                PatternMatches[component.start.X + i, component.start.Y + j] = patternIndex;
                }
            }

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(PatternMatchesFlat)));
        }

        private int FindPattern(BitMatrix cells) =>
            Patterns.FindIndex(pattern => pattern.Matches(cells));
        
        public void ToggleScanning()
        {
            IsEnabled = !IsEnabled;
            
            if (IsEnabled && _terrain != null)
            {
                Scan(_terrain.Cells);
            }
        }
    }
}
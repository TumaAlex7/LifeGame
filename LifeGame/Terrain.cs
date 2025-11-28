using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;

namespace LifeGame
{
    public class Terrain : INotifyPropertyChanged
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        public BitMatrix Cells { get; private set; }
        
        private bool _isRunning;
        public bool IsRunning
        {
            get => _isRunning;
            set
            {
                _isRunning = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsRunning)));
            }
        }
        
        public event PropertyChangedEventHandler? PropertyChanged;

        public event EventHandler? TurnFinished;

        public Terrain(int width, int height)
        {
            Width = width;
            Height = height;
            Cells = new(height, width);
            IsRunning = true;

            Cells.Randomize();
        }

        public void Turn()
        {
            Cells = Turn(Cells);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Cells)));
            TurnFinished?.Invoke(this, EventArgs.Empty);
        }

        public static BitMatrix Turn(BitMatrix cells)
        {
            bool IsAlive(int x, int y) => CountAliveNeighbors(cells, x, y) switch
            {
                3 when !cells[x, y] => true,
                < 2 or > 3 when cells[x, y] => false,
                _ => cells[x, y]
            };

            BitMatrix newCells = new(cells.Height, cells.Width);
            for(int x = 0; x < cells.Height; x++)
                for(int y = 0; y < cells.Width; y++)
                    newCells[x, y] = IsAlive(x, y);
            
            cells = newCells;

            return newCells;
        }

        private static int CountAliveNeighbors(BitMatrix cells, int x, int y)
        {
            int count = 0;
            for(int i = -1; i <= 1; i++)
                for(int j = -1; j <= 1; j++)
                    if((i != 0 || j != 0) && cells.TryGet(x + i, y + j))
                        count++;
            return count;
        }

        public void SimulationLoop()
        {
            while(true)
            {
                if (IsRunning)
                {
                    Turn();
                    Thread.Sleep(1000);
                }
                else
                {
                    Thread.Sleep(100);
                }
            }
        }
        
        public void ToggleSimulation()
        {
            IsRunning = !IsRunning;
        }
    }
}
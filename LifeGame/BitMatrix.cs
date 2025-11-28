using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace LifeGame
{
    public class BitMatrix : INotifyPropertyChanged
    {
        public int Height { get; private set; }
        public int Width { get; private set; }
        public BitArray Bits { get; private set
        {
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Bits)));
        }}

        public BitMatrix(int height, int width)
        {
            Height = height;
            Width = width;
            Bits = new BitArray(height * width);
        }

        public bool this[int x, int y]
        {
            get => Bits[x * Width + y];
            set => Bits[x * Width + y] = value;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public BitMatrix Clone()
        {
            BitMatrix clone = new(Height, Width);
            for(int i = 0; i < Height; i++)
                for(int j = 0; j < Width; j++)
                    clone[i, j] = this[i, j];
            return clone;
        }

        public bool TryGet(int x, int y) => 
            x >= 0 && x < Height && y >= 0 && y < Width ? this[x, y] : false;

        public BitMatrix GetSubMatrix(int x, int y, int height, int width)
        {
            if(x + height > Height || y + width > Width)
                return new BitMatrix(0, 0);
            BitMatrix subMatrix = new(height, width);
            for(int i = 0; i < height; i++)
                for(int j = 0; j < width; j++)
                    subMatrix[i,j] = this[x+i,y+j];
            return subMatrix;
        }

        public void Randomize()
        {
            Random random = new(DateTime.Now.Millisecond);
            byte[] buffer = new byte[(Width * Height + 7) / 8];
            random.NextBytes(buffer);
            Bits = new BitArray(buffer);
        }

        public BitMatrix Rotate90()
        {
            BitMatrix rotated = new(Width, Height);
            for(int x = 0; x < Height; x++)
                for(int y = 0; y < Width; y++)
                    rotated[y, Height - 1 - x] = this[x, y];
            return rotated;
        }

        public BitMatrix Flip()
        {
            BitMatrix flipped = new(Height, Width);
            for(int x = 0; x < Height; x++)
                for(int y = 0; y < Width; y++)
                    flipped[x, Width - y - 1] = this[x, y];
            return flipped;
        }

        public IEnumerable<BitMatrix> GetAllSymmetries()
        {
            var current = this;
            yield return current;
            for(int i = 0; i < 3; i++)
            {
                current = current.Rotate90();
                yield return current;
            }
            current = this.Flip();
            yield return current;
            for(int i = 0; i < 3; i++)
            {
                current = current.Rotate90();
                yield return current;
            }
        }

        public bool IsEqual(BitMatrix other)
        {
            if (other == null || (Width != other.Width && Width != other.Height))
                return false;
            
            return GetAllSymmetries().Any(symmetry => symmetry.Equals(other));
        }

        public bool Equals(BitMatrix other)
        {
            if (other == null || Width != other.Width || Height != other.Height)
                return false;
            
            for (int i = 0; i < Bits.Length; i++)
            {
                if (Bits[i] != other.Bits[i])
                    return false;
            }
            return true;
        }
    }
}
    
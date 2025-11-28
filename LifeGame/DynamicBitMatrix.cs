using System;
using System.Collections;


namespace LifeGame
{
    public class DynamicBitMatrix
    {
        private BitMatrix _matrix;

        public DynamicBitMatrix(BitMatrix matrix)
        {
            _matrix = matrix;
        }

        public DynamicBitMatrix(int width, int height)
        {
            _matrix = new BitMatrix(height, width);
        }

        public int Width => _matrix.Width;
        public int Height => _matrix.Height;

        public BitMatrix Matrix => _matrix;

        public void Set(int x, int y, bool value)
        {
            _matrix[x, y] = value;
        }

        public bool Get(int x, int y)
        {
            return _matrix.TryGet(x, y);
        }

        public bool this[int x, int y]
        {
            get => Get(x, y);
            set => Set(x, y, value);
        }

        public void InsertRow(BitArray row, int index)
        {
            BitMatrix newMatrix = new(_matrix.Height + 1, _matrix.Width);
            for(int i = 0; i < index; i++)
                for(int j = 0; j < _matrix.Width; j++)
                    newMatrix[i, j] = _matrix[i, j];
            for(int i = 0; i < _matrix.Width; i++)
                newMatrix[index, i] = row[i];
            for(int i = index + 1; i < _matrix.Height + 1; i++)
                for(int j = 0; j < _matrix.Width; j++)
                    newMatrix[i, j] = _matrix[i - 1, j];
            _matrix = newMatrix;
        }

        public void InsertColumn(BitArray column, int index)
        {
            BitMatrix newMatrix = new(_matrix.Height, _matrix.Width + 1);
            for(int i = 0; i < index; i++)
                for(int j = 0; j < _matrix.Height; j++)
                    newMatrix[j, i] = _matrix[j, i];
            for(int i = 0; i < _matrix.Height; i++)
                newMatrix[i, index] = column[i];
            for(int i = 0; i < _matrix.Height; i++)
                for(int j = index + 1; j < _matrix.Width + 1; j++)
                    newMatrix[i, j] = _matrix[i, j - 1];
            _matrix = newMatrix;
        }

        public void RemoveRow(int index)
        {
            BitMatrix newMatrix = new(_matrix.Height - 1, _matrix.Width);
            for(int i = 0; i < index; i++)
                for(int j = 0; j < _matrix.Width; j++)
                    newMatrix[i, j] = _matrix[i, j];
            for(int i = index; i < _matrix.Height - 1; i++)
                for(int j = 0; j < _matrix.Width; j++)
                    newMatrix[i, j] = _matrix[i + 1, j];
            _matrix = newMatrix;
        }

        public void RemoveColumn(int index)
        {
            BitMatrix newMatrix = new(_matrix.Height, _matrix.Width - 1);
            for(int i = 0; i < index; i++)
                for(int j = 0; j < _matrix.Height; j++)
                    newMatrix[j, i] = _matrix[j, i];
            for(int i = index; i < _matrix.Width - 1; i++)
                for(int j = 0; j < _matrix.Height; j++)
                    newMatrix[j, i] = _matrix[j, i + 1];
            _matrix = newMatrix;
        }

        public void Insert(int x, int y, bool value)
        {
            while(x < 0)
            {
                InsertRow(new BitArray(_matrix.Width), 0);
                x++;
            }

            while(y < 0)
            {
                InsertColumn(new BitArray(_matrix.Height), 0);
                y++;
            }

            while(x >= _matrix.Height)
                InsertRow(new BitArray(_matrix.Width), _matrix.Height);

            while(y >= _matrix.Width)
                InsertColumn(new BitArray(_matrix.Height), _matrix.Width);

            this[x, y] = value;
        }

        public void Trim()
        {
            TrimRowsFromTop();
            TrimRowsFromBottom();
            TrimColumnsFromLeft();
            TrimColumnsFromRight();
        }

        private void TrimRowsFromTop()
                {
            while(_matrix.Height > 0 && IsRowEmpty(0))
                    RemoveRow(0);
            }

        private void TrimRowsFromBottom()
            {
            while(_matrix.Height > 0 && IsRowEmpty(_matrix.Height - 1))
                    RemoveRow(_matrix.Height - 1);
            }

        private void TrimColumnsFromLeft()
        {
            while(_matrix.Width > 0 && IsColumnEmpty(0))
                RemoveColumn(0);
        }

        private void TrimColumnsFromRight()
        {
            while(_matrix.Width > 0 && IsColumnEmpty(_matrix.Width - 1))
                RemoveColumn(_matrix.Width - 1);
        }

        private bool IsRowEmpty(int row)
            {
            for(int column = 0; column < _matrix.Width; column++)
                {
                if(_matrix[row, column])
                    return false;
            }

            return true;
                    }

        private bool IsColumnEmpty(int column)
            {
            for(int row = 0; row < _matrix.Height; row++)
                {
                if(_matrix[row, column])
                    return false;
            }

            return true;
        }
    }
}
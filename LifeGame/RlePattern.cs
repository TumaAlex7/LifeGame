using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;

namespace LifeGame
{
    public class RlePattern()
    {
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; }
        public List<BitMatrix> States { get; private set; } = new();
        

        private List<BitMatrix>? _allSymmetries;

        public static RlePattern Parse(string rle)
        {
            var reader = new StringReader(rle);
            string? name = null;
            string description = string.Empty;

            while (reader.Peek() == '#')
            {
                reader.Read();
                int next = reader.Read();
                if (next == 'N')
                    name = reader.ReadLine()?.TrimStart();
                else
                    description += reader.ReadLine()?.TrimStart();
            }

            RlePattern pattern = new()
            {
                Name = name ?? throw new InvalidOperationException("Name is required"),
                Description = description,
            };
            int width = 0, height = 0;
            var dimensions = reader.ReadLine()?.Replace(" ", "").Split(',') ?? throw new InvalidOperationException("Dimensions are required");
            foreach (var dimension in dimensions)
            {
                if (dimension.StartsWith("x"))
                    width = int.Parse(dimension.Split('=')[1]);
                else if (dimension.StartsWith("y"))
                    height = int.Parse(dimension.Split('=')[1]);
            }
            if (width == 0 || height == 0)
                throw new InvalidOperationException("Dimensions are required");
            
            BitMatrix state = new(height, width);
            int x = 0, y = 0;
            int count = 0;
            while (true)
            {
                char c = (char)reader.Read();
                if (char.IsWhiteSpace(c))
                    continue;
                if (c == '!')
                    break;
                if (c == '$')
                {
                    x++;
                    y = 0;
                    count = 0;
                    continue;
                }
                if (char.IsDigit(c))
                {
                    count = count * 10 + (c - '0');
                }
                else
                {
                    bool isAlive;
                    switch (c)
                    {
                        case 'o':
                            isAlive = true;
                            break;
                        case 'b':
                            isAlive = false;
                            break;
                        default:
                            throw new InvalidOperationException($"Invalid character: {c}");
                    }
                    int runs = count == 0 ? 1 : count;
                    for (int i = 0; i < runs; i++)
                        state[x, y++] = isAlive;
                    count = 0;
                }
            }
            pattern.States = GetAllStates(state).ToList();
            
            pattern._allSymmetries = pattern.States
                .SelectMany(s => s.GetAllSymmetries())
                .ToList();
            
            return pattern;
        }
        
        public bool Matches(BitMatrix cells)
        {
            if (_allSymmetries == null || _allSymmetries.Count == 0)
                return false;
            
            if (cells == null)
                return false;
            
            foreach (var symmetry in _allSymmetries)
            {
                if (symmetry.Equals(cells))
                    return true;
            }
            return false;
        }

        private static IEnumerable<BitMatrix> GetAllStates(BitMatrix state)
        {
            const int maxIterations = 512;

            var initialDynamic = new DynamicBitMatrix(state.Clone());
            initialDynamic.Trim();
            var initialState = initialDynamic.Matrix.Clone();
            yield return initialState.Clone();

            var current = new DynamicBitMatrix(initialState.Clone());
            for(int iteration = 0; iteration < maxIterations; iteration++)
            {
                current.Insert(-1, -1, false);
                current.Insert(current.Height, current.Width, false);

                var nextGeneration = Terrain.Turn(current.Matrix);
                current = new DynamicBitMatrix(nextGeneration);
                current.Trim();

                if(current.Matrix.Equals(initialState))
                    yield break;

                yield return current.Matrix.Clone();
            }

            throw new InvalidOperationException("Pattern evolution did not stabilize within the iteration limit.");
        }
    }
}
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace LifeGame.Avalonia.Controls;

/// <summary>
/// Контрол для отображения BitMatrix
/// </summary>
public class BitMatrixView : Control
{
    public static readonly StyledProperty<LifeGame.BitMatrix?> MatrixProperty =
        AvaloniaProperty.Register<BitMatrixView, LifeGame.BitMatrix?>(nameof(Matrix));

    public static readonly StyledProperty<double> CellSizeProperty =
        AvaloniaProperty.Register<BitMatrixView, double>(nameof(CellSize), 8.0);

    public static readonly StyledProperty<Color> AliveColorProperty =
        AvaloniaProperty.Register<BitMatrixView, Color>(nameof(AliveColor), Colors.White);

    public static readonly StyledProperty<Color> DeadColorProperty =
        AvaloniaProperty.Register<BitMatrixView, Color>(nameof(DeadColor), Colors.Black);

    public static readonly StyledProperty<Color> GridColorProperty =
        AvaloniaProperty.Register<BitMatrixView, Color>(nameof(GridColor), Colors.Gray);

    public static readonly StyledProperty<bool> ShowGridProperty =
        AvaloniaProperty.Register<BitMatrixView, bool>(nameof(ShowGrid), true);

    public LifeGame.BitMatrix? Matrix
    {
        get => GetValue(MatrixProperty);
        set => SetValue(MatrixProperty, value);
    }

    public double CellSize
    {
        get => GetValue(CellSizeProperty);
        set => SetValue(CellSizeProperty, value);
    }

    public Color AliveColor
    {
        get => GetValue(AliveColorProperty);
        set => SetValue(AliveColorProperty, value);
    }

    public Color DeadColor
    {
        get => GetValue(DeadColorProperty);
        set => SetValue(DeadColorProperty, value);
    }

    public Color GridColor
    {
        get => GetValue(GridColorProperty);
        set => SetValue(GridColorProperty, value);
    }

    public bool ShowGrid
    {
        get => GetValue(ShowGridProperty);
        set => SetValue(ShowGridProperty, value);
    }

    static BitMatrixView()
    {
        AffectsRender<BitMatrixView>(
            MatrixProperty,
            CellSizeProperty,
            AliveColorProperty,
            DeadColorProperty,
            GridColorProperty,
            ShowGridProperty);

        AffectsMeasure<BitMatrixView>(MatrixProperty, CellSizeProperty);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        if (Matrix == null)
            return new Size(0, 0);

        return new Size(Matrix.Width * CellSize, Matrix.Height * CellSize);
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        if (Matrix == null)
            return;

        var cellSize = CellSize;
        var aliveBrush = new SolidColorBrush(AliveColor);
        var deadBrush = new SolidColorBrush(DeadColor);
        var gridPen = ShowGrid ? new Pen(new SolidColorBrush(GridColor), 1) : null;

        // Отрисовка клеток
        for (int y = 0; y < Matrix.Height; y++)
        {
            for (int x = 0; x < Matrix.Width; x++)
            {
                var rect = new Rect(x * cellSize, y * cellSize, cellSize, cellSize);
                var brush = Matrix[x, y] ? aliveBrush : deadBrush;
                
                context.FillRectangle(brush, rect);
                
                if (gridPen != null)
                {
                    context.DrawRectangle(gridPen, rect);
                }
            }
        }
    }
}


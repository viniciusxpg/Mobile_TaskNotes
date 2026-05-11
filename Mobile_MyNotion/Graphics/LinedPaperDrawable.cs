namespace Mobile_MyNotion.Graphics;

public class LinedPaperDrawable : IDrawable
{
    public Color LineColor { get; set; } = Color.FromArgb("#E8E8E8");

    // Measured at runtime from a probe Label with the same FontSize
    public float LineH { get; set; } = 22f;

    // First rule position: LineH + Editor's internal top padding
    public float TopOffset { get; set; } = 27f;

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.StrokeColor = LineColor;
        canvas.StrokeSize = 0.8f;

        var y = TopOffset;
        while (y <= dirtyRect.Height)
        {
            canvas.DrawLine(dirtyRect.Left, y, dirtyRect.Right, y);
            y += LineH;
        }
    }
}

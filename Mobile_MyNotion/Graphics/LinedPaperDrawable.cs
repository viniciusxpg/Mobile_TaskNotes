namespace Mobile_MyNotion.Graphics;

public class LinedPaperDrawable : IDrawable
{
    public Color LineColor { get; set; } = Color.FromArgb("#E8E8E8");

    // Should match the Editor's effective line height for FontSize=15
    public float LineSpacing { get; set; } = 26f;

    // Vertical offset of the first line, accounting for Editor's internal top padding
    public float TopOffset { get; set; } = 26f;

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.StrokeColor = LineColor;
        canvas.StrokeSize = 0.8f;

        var y = TopOffset;
        while (y <= dirtyRect.Height)
        {
            canvas.DrawLine(dirtyRect.Left, y, dirtyRect.Right, y);
            y += LineSpacing;
        }
    }
}

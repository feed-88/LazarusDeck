using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace TabPanel;

/// <summary>
/// Icons for the connection window. Simple glyphs come from the Windows icon font;
/// the filled card icons, the logo and the connected badge are drawn with GDI+.
/// Every bitmap is a new instance: the caller owns and disposes it.
/// </summary>
static class Icons
{
    public const char Copy = '';
    public const char Sync = '';
    public const char Refresh = '';
    public const char Close = '';
    public const char InfoSolid = '';

    // Segoe Fluent Icons ships with Windows 11; Segoe MDL2 Assets (same code points) with Windows 10.
    static readonly string GlyphFontName = PickGlyphFont();

    static string PickGlyphFont()
    {
        using var installed = new InstalledFontCollection();
        return installed.Families.Any(f => f.Name == "Segoe Fluent Icons")
            ? "Segoe Fluent Icons"
            : "Segoe MDL2 Assets";
    }

    /// <param name="trailingGap">Transparent pixels after the glyph, to space it from button text.</param>
    public static Bitmap Glyph(char glyph, int size, Color color, int trailingGap = 0)
    {
        var bmp = new Bitmap(size + trailingGap, size);
        var g = Graphics.FromImage(bmp);
        using (g)
        using (var font = new Font(GlyphFontName, size, GraphicsUnit.Pixel))
        using (var brush = new SolidBrush(color))
        // NoClip and no LineLimit: the font's line is taller than the glyph box and must still draw.
        using (var format = new StringFormat(StringFormatFlags.NoClip)
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
        })
        {
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.DrawString(glyph.ToString(), font, brush, new RectangleF(0, 0, size, size), format);
        }
        return bmp;
    }

    public static Bitmap Monitor(int size, Color color)
    {
        float s = size;
        var (bmp, g) = Canvas(size);
        using (g)
        using (var pen = new Pen(color, s * 0.09f) { LineJoin = LineJoin.Round })
        using (var brush = new SolidBrush(color))
        using (var screen = RoundRect(new RectangleF(s * 0.08f, s * 0.14f, s * 0.84f, s * 0.54f), s * 0.06f))
        using (var foot = RoundRect(new RectangleF(s * 0.26f, s * 0.80f, s * 0.48f, s * 0.08f), s * 0.03f))
        {
            g.DrawPath(pen, screen);
            g.FillRectangle(brush, s * 0.44f, s * 0.68f, s * 0.12f, s * 0.14f);
            g.FillPath(brush, foot);
        }
        return bmp;
    }

    public static Bitmap Lock(int size, Color color)
    {
        float s = size;
        var (bmp, g) = Canvas(size);
        using (g)
        using (var pen = new Pen(color, s * 0.1f))
        using (var brush = new SolidBrush(color))
        using (var shackle = new GraphicsPath())
        using (var body = RoundRect(new RectangleF(s * 0.14f, s * 0.42f, s * 0.72f, s * 0.50f), s * 0.08f))
        using (var keyhole = new GraphicsPath(FillMode.Winding))
        {
            shackle.AddLine(s * 0.30f, s * 0.46f, s * 0.30f, s * 0.31f);
            shackle.AddArc(s * 0.30f, s * 0.11f, s * 0.40f, s * 0.40f, 180, 180);
            shackle.AddLine(s * 0.70f, s * 0.31f, s * 0.70f, s * 0.46f);
            g.DrawPath(pen, shackle);
            g.FillPath(brush, body);

            keyhole.AddEllipse(s * 0.43f, s * 0.55f, s * 0.14f, s * 0.14f);
            keyhole.AddRectangle(new RectangleF(s * 0.47f, s * 0.63f, s * 0.06f, s * 0.15f));
            Erase(g, keyhole);
        }
        return bmp;
    }

    public static Bitmap People(int size, Color color)
    {
        float s = size;
        var (bmp, g) = Canvas(size);
        using (g)
        using (var brush = new SolidBrush(color))
        using (var back = Person(s * 0.70f, s * 0.35f, s * 0.13f, s * 0.50f, s * 0.58f, s * 0.44f, s * 0.90f))
        using (var front = Person(s * 0.37f, s * 0.29f, s * 0.17f, s * 0.06f, s * 0.53f, s * 0.62f, s * 0.90f))
        using (var gap = new Pen(Color.Transparent, s * 0.12f))
        {
            g.FillPath(brush, back);
            // Cut a thin outline around the front person so the two figures stay apart.
            g.CompositingMode = CompositingMode.SourceCopy;
            g.DrawPath(gap, front);
            g.CompositingMode = CompositingMode.SourceOver;
            g.FillPath(brush, front);
        }
        return bmp;
    }

    public static Bitmap ConnectedBadge(int size)
    {
        float s = size;
        var (bmp, g) = Canvas(size);
        using (g)
        using (var circle = new SolidBrush(Color.FromArgb(46, 184, 92)))
        using (var check = new Pen(Color.White, s * 0.12f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round,
        })
        {
            g.FillEllipse(circle, 0.5f, 0.5f, s - 1, s - 1);
            g.DrawLines(check, new[]
            {
                new PointF(s * 0.29f, s * 0.52f),
                new PointF(s * 0.44f, s * 0.67f),
                new PointF(s * 0.72f, s * 0.37f),
            });
        }
        return bmp;
    }

    public static Bitmap Logo(int size)
    {
        float s = size;
        var (bmp, g) = Canvas(size);
        using (g)
        using (var tile = RoundRect(new RectangleF(0.5f, 0.5f, s - 1, s - 1), s * 0.2f))
        using (var fill = new LinearGradientBrush(new RectangleF(0, 0, s, s),
            Color.FromArgb(52, 140, 240), Color.FromArgb(17, 91, 174), LinearGradientMode.Vertical))
        using (var white = new SolidBrush(Color.White))
        using (var bar = RoundRect(new RectangleF(s * 0.24f, s * 0.23f, s * 0.52f, s * 0.15f), s * 0.03f))
        using (var stem = RoundRect(new RectangleF(s * 0.425f, s * 0.23f, s * 0.15f, s * 0.54f), s * 0.03f))
        {
            g.FillPath(fill, tile);
            g.FillPath(white, bar);
            g.FillPath(white, stem);
        }
        return bmp;
    }

    static GraphicsPath Person(float headX, float headY, float headR,
        float bodyX, float bodyTop, float bodyWidth, float bodyBottom)
    {
        var path = new GraphicsPath(FillMode.Winding);
        path.AddEllipse(headX - headR, headY - headR, headR * 2, headR * 2);
        path.StartFigure();
        float shoulder = bodyWidth * 0.42f;
        path.AddArc(bodyX, bodyTop, bodyWidth, shoulder * 2, 180, 180);
        path.AddLine(bodyX + bodyWidth, bodyTop + shoulder, bodyX + bodyWidth, bodyBottom);
        path.AddLine(bodyX + bodyWidth, bodyBottom, bodyX, bodyBottom);
        path.CloseFigure();
        return path;
    }

    static void Erase(Graphics g, GraphicsPath path)
    {
        g.CompositingMode = CompositingMode.SourceCopy;
        using (var clear = new SolidBrush(Color.Transparent)) g.FillPath(clear, path);
        g.CompositingMode = CompositingMode.SourceOver;
    }

    static (Bitmap, Graphics) Canvas(int size)
    {
        var bmp = new Bitmap(size, size);
        var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        return (bmp, g);
    }

    static GraphicsPath RoundRect(RectangleF r, float radius)
    {
        float d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

using System.Drawing.Drawing2D;
using CDS.ImageDisplay.WinForms.Overlays;

namespace OpenCvSharp;

/// <summary>
/// Overloads of the <see cref="OverlayManager"/> <c>Add*</c> methods that take OpenCvSharp geometry
/// types, so OpenCV results can be drawn without converting them first. Coordinates are in image
/// pixels, as for the <see cref="OverlayManager"/> methods they call.
/// </summary>
public static class OverlayManagerExtensions
{
    /// <summary>Adds a rectangle.</summary>
    /// <param name="overlays">The overlay manager to add to.</param>
    /// <param name="rect">The rectangle, in image coordinates.</param>
    /// <param name="lineColor">The outline colour. Defaults to red if not specified.</param>
    /// <param name="lineWidth">The outline width, in image pixels. Defaults to 1.</param>
    /// <param name="fillColor">The fill colour. Left transparent if not specified.</param>
    /// <param name="lineStyle">The outline dash style. Defaults to solid.</param>
    public static void AddRectangle(
        this OverlayManager overlays,
        Rect rect,
        Color? lineColor = null,
        float lineWidth = 1f,
        Color? fillColor = null,
        DashStyle lineStyle = DashStyle.Solid)
        => NotNull(overlays).AddRectangle(rect.ToDrawingRectangle(), lineColor, lineWidth, fillColor, lineStyle);

    /// <summary>Adds a rectangle.</summary>
    /// <param name="overlays">The overlay manager to add to.</param>
    /// <param name="rect">The rectangle, in image coordinates.</param>
    /// <param name="lineColor">The outline colour. Defaults to red if not specified.</param>
    /// <param name="lineWidth">The outline width, in image pixels. Defaults to 1.</param>
    /// <param name="fillColor">The fill colour. Left transparent if not specified.</param>
    /// <param name="lineStyle">The outline dash style. Defaults to solid.</param>
    public static void AddRectangle(
        this OverlayManager overlays,
        Rect2f rect,
        Color? lineColor = null,
        float lineWidth = 1f,
        Color? fillColor = null,
        DashStyle lineStyle = DashStyle.Solid)
        => NotNull(overlays).AddRectangle(rect.ToDrawingRectangleF(), lineColor, lineWidth, fillColor, lineStyle);

    /// <summary>Adds a circle.</summary>
    /// <param name="overlays">The overlay manager to add to.</param>
    /// <param name="centre">The centre, in image coordinates.</param>
    /// <param name="radius">The radius, in image pixels.</param>
    /// <param name="lineColor">The outline colour. Defaults to red if not specified.</param>
    /// <param name="lineWidth">The outline width, in image pixels. Defaults to 1.</param>
    /// <param name="fillColor">The fill colour. Left transparent if not specified.</param>
    /// <param name="lineStyle">The outline dash style. Defaults to solid.</param>
    public static void AddCircle(
        this OverlayManager overlays,
        Point centre,
        float radius,
        Color? lineColor = null,
        float lineWidth = 1f,
        Color? fillColor = null,
        DashStyle lineStyle = DashStyle.Solid)
        => NotNull(overlays).AddCircle(centre.ToDrawingPoint(), radius, lineColor, lineWidth, fillColor, lineStyle);

    /// <summary>Adds a circle.</summary>
    /// <param name="overlays">The overlay manager to add to.</param>
    /// <param name="centre">The centre, in image coordinates.</param>
    /// <param name="radius">The radius, in image pixels.</param>
    /// <param name="lineColor">The outline colour. Defaults to red if not specified.</param>
    /// <param name="lineWidth">The outline width, in image pixels. Defaults to 1.</param>
    /// <param name="fillColor">The fill colour. Left transparent if not specified.</param>
    /// <param name="lineStyle">The outline dash style. Defaults to solid.</param>
    public static void AddCircle(
        this OverlayManager overlays,
        Point2f centre,
        float radius,
        Color? lineColor = null,
        float lineWidth = 1f,
        Color? fillColor = null,
        DashStyle lineStyle = DashStyle.Solid)
        => NotNull(overlays).AddCircle(centre.ToDrawingPointF(), radius, lineColor, lineWidth, fillColor, lineStyle);

    /// <summary>
    /// Adds the ellipse inscribed in a <see cref="RotatedRect"/>, as drawn by
    /// <c>Cv2.Ellipse(Mat, RotatedRect, …)</c> and returned by <c>Cv2.FitEllipse</c>.
    /// </summary>
    /// <param name="overlays">The overlay manager to add to.</param>
    /// <param name="box">
    /// The bounding box: its centre, full width and height, and clockwise rotation in degrees.
    /// </param>
    /// <param name="lineColor">The outline colour. Defaults to red if not specified.</param>
    /// <param name="lineWidth">The outline width, in image pixels. Defaults to 1.</param>
    /// <param name="fillColor">The fill colour. Left transparent if not specified.</param>
    /// <param name="lineStyle">The outline dash style. Defaults to solid.</param>
    public static void AddEllipse(
        this OverlayManager overlays,
        RotatedRect box,
        Color? lineColor = null,
        float lineWidth = 1f,
        Color? fillColor = null,
        DashStyle lineStyle = DashStyle.Solid)
        => NotNull(overlays).AddEllipse(
            box.Center.ToDrawingPointF(), box.Size.Width, box.Size.Height, box.Angle, lineColor, lineWidth, fillColor, lineStyle);

    /// <summary>
    /// Adds a rotated rectangle, as returned by <c>Cv2.MinAreaRect</c>.
    /// </summary>
    /// <param name="overlays">The overlay manager to add to.</param>
    /// <param name="rect">
    /// The rectangle: its centre, full width and height, and clockwise rotation in degrees.
    /// </param>
    /// <param name="lineColor">The outline colour. Defaults to red if not specified.</param>
    /// <param name="lineWidth">The outline width, in image pixels. Defaults to 1.</param>
    /// <param name="fillColor">The fill colour. Left transparent if not specified.</param>
    /// <param name="lineStyle">The outline dash style. Defaults to solid.</param>
    public static void AddRotatedRectangle(
        this OverlayManager overlays,
        RotatedRect rect,
        Color? lineColor = null,
        float lineWidth = 1f,
        Color? fillColor = null,
        DashStyle lineStyle = DashStyle.Solid)
        => NotNull(overlays).AddRotatedRectangle(
            rect.Center.ToDrawingPointF(), rect.Size.Width, rect.Size.Height, rect.Angle, lineColor, lineWidth, fillColor, lineStyle);

    /// <summary>Adds a straight line.</summary>
    /// <param name="overlays">The overlay manager to add to.</param>
    /// <param name="start">The start point, in image coordinates.</param>
    /// <param name="end">The end point, in image coordinates.</param>
    /// <param name="lineColor">The line colour. Defaults to red if not specified.</param>
    /// <param name="lineWidth">The line width, in image pixels. Defaults to 1.</param>
    /// <param name="lineStyle">The line dash style. Defaults to solid.</param>
    public static void AddLine(
        this OverlayManager overlays,
        Point start,
        Point end,
        Color? lineColor = null,
        float lineWidth = 1f,
        DashStyle lineStyle = DashStyle.Solid)
        => NotNull(overlays).AddLine(start.ToDrawingPoint(), end.ToDrawingPoint(), lineColor, lineWidth, lineStyle);

    /// <summary>Adds a straight line.</summary>
    /// <param name="overlays">The overlay manager to add to.</param>
    /// <param name="start">The start point, in image coordinates.</param>
    /// <param name="end">The end point, in image coordinates.</param>
    /// <param name="lineColor">The line colour. Defaults to red if not specified.</param>
    /// <param name="lineWidth">The line width, in image pixels. Defaults to 1.</param>
    /// <param name="lineStyle">The line dash style. Defaults to solid.</param>
    public static void AddLine(
        this OverlayManager overlays,
        Point2f start,
        Point2f end,
        Color? lineColor = null,
        float lineWidth = 1f,
        DashStyle lineStyle = DashStyle.Solid)
        => NotNull(overlays).AddLine(start.ToDrawingPointF(), end.ToDrawingPointF(), lineColor, lineWidth, lineStyle);

    /// <summary>Adds a polygon, such as one contour from <c>Cv2.FindContours</c>.</summary>
    /// <param name="overlays">The overlay manager to add to.</param>
    /// <param name="points">The vertices, in image coordinates.</param>
    /// <param name="lineColor">The outline colour. Defaults to red if not specified.</param>
    /// <param name="lineWidth">The outline width, in image pixels. Defaults to 1.</param>
    /// <param name="fillColor">The fill colour. Left transparent if not specified.</param>
    /// <param name="lineStyle">The outline dash style. Defaults to solid.</param>
    /// <exception cref="ArgumentNullException"><paramref name="points"/> is <see langword="null"/>.</exception>
    public static void AddPolygon(
        this OverlayManager overlays,
        IEnumerable<Point> points,
        Color? lineColor = null,
        float lineWidth = 1f,
        Color? fillColor = null,
        DashStyle lineStyle = DashStyle.Solid)
    {
        if (points is null) { throw new ArgumentNullException(nameof(points)); }

        NotNull(overlays).AddPolygon(points.Select(point => (PointF)point.ToDrawingPoint()), lineColor, lineWidth, fillColor, lineStyle);
    }

    /// <summary>Adds a polygon.</summary>
    /// <param name="overlays">The overlay manager to add to.</param>
    /// <param name="points">The vertices, in image coordinates.</param>
    /// <param name="lineColor">The outline colour. Defaults to red if not specified.</param>
    /// <param name="lineWidth">The outline width, in image pixels. Defaults to 1.</param>
    /// <param name="fillColor">The fill colour. Left transparent if not specified.</param>
    /// <param name="lineStyle">The outline dash style. Defaults to solid.</param>
    /// <exception cref="ArgumentNullException"><paramref name="points"/> is <see langword="null"/>.</exception>
    public static void AddPolygon(
        this OverlayManager overlays,
        IEnumerable<Point2f> points,
        Color? lineColor = null,
        float lineWidth = 1f,
        Color? fillColor = null,
        DashStyle lineStyle = DashStyle.Solid)
    {
        if (points is null) { throw new ArgumentNullException(nameof(points)); }

        NotNull(overlays).AddPolygon(points.Select(point => point.ToDrawingPointF()), lineColor, lineWidth, fillColor, lineStyle);
    }

    /// <summary>Adds a crosshair.</summary>
    /// <param name="overlays">The overlay manager to add to.</param>
    /// <param name="centre">The centre, in image coordinates.</param>
    /// <param name="length">The length of each arm, in image pixels. Defaults to 10.</param>
    /// <param name="centreGap">The gap between the centre and each arm, in image pixels. Defaults to 2.</param>
    /// <param name="lineColor">The line colour. Defaults to red if not specified.</param>
    /// <param name="lineWidth">The line width, in image pixels. Defaults to 1.</param>
    /// <param name="lineStyle">The line dash style. Defaults to solid.</param>
    public static void AddCrosshair(
        this OverlayManager overlays,
        Point centre,
        float length = 10f,
        float centreGap = 2f,
        Color? lineColor = null,
        float lineWidth = 1f,
        DashStyle lineStyle = DashStyle.Solid)
        => NotNull(overlays).AddCrosshair(centre.ToDrawingPoint(), length, centreGap, lineColor, lineWidth, lineStyle);

    /// <summary>Adds a crosshair.</summary>
    /// <param name="overlays">The overlay manager to add to.</param>
    /// <param name="centre">The centre, in image coordinates.</param>
    /// <param name="length">The length of each arm, in image pixels. Defaults to 10.</param>
    /// <param name="centreGap">The gap between the centre and each arm, in image pixels. Defaults to 2.</param>
    /// <param name="lineColor">The line colour. Defaults to red if not specified.</param>
    /// <param name="lineWidth">The line width, in image pixels. Defaults to 1.</param>
    /// <param name="lineStyle">The line dash style. Defaults to solid.</param>
    public static void AddCrosshair(
        this OverlayManager overlays,
        Point2f centre,
        float length = 10f,
        float centreGap = 2f,
        Color? lineColor = null,
        float lineWidth = 1f,
        DashStyle lineStyle = DashStyle.Solid)
        => NotNull(overlays).AddCrosshair(centre.ToDrawingPointF(), length, centreGap, lineColor, lineWidth, lineStyle);

    /// <summary>
    /// Adds a piece of text at a location on the image. For a caption box of readouts, use
    /// <see cref="OverlayManager.TextPanel"/> instead.
    /// </summary>
    /// <param name="overlays">The overlay manager to add to.</param>
    /// <param name="text">The text to display.</param>
    /// <param name="location">The top-left corner of the text, in image coordinates.</param>
    /// <param name="color">The text colour. Defaults to red if not specified.</param>
    /// <param name="fontSize">The font size. Defaults to 12.</param>
    /// <param name="fontName">The font name. Defaults to "Arial".</param>
    /// <param name="fontStyle">The font style. Defaults to <see cref="FontStyle.Regular"/>.</param>
    public static void AddText(
        this OverlayManager overlays,
        string text,
        Point location,
        Color? color = null,
        int fontSize = 12,
        string fontName = "Arial",
        FontStyle fontStyle = FontStyle.Regular)
        => NotNull(overlays).AddText(text, location.ToDrawingPoint(), color, fontSize, fontName, fontStyle);

    /// <summary>
    /// Adds a piece of text at a location on the image. For a caption box of readouts, use
    /// <see cref="OverlayManager.TextPanel"/> instead.
    /// </summary>
    /// <param name="overlays">The overlay manager to add to.</param>
    /// <param name="text">The text to display.</param>
    /// <param name="location">The top-left corner of the text, in image coordinates.</param>
    /// <param name="color">The text colour. Defaults to red if not specified.</param>
    /// <param name="fontSize">The font size. Defaults to 12.</param>
    /// <param name="fontName">The font name. Defaults to "Arial".</param>
    /// <param name="fontStyle">The font style. Defaults to <see cref="FontStyle.Regular"/>.</param>
    public static void AddText(
        this OverlayManager overlays,
        string text,
        Point2f location,
        Color? color = null,
        int fontSize = 12,
        string fontName = "Arial",
        FontStyle fontStyle = FontStyle.Regular)
        => NotNull(overlays).AddText(text, location.ToDrawingPointF(), color, fontSize, fontName, fontStyle);

    private static OverlayManager NotNull(OverlayManager overlays)
        => overlays ?? throw new ArgumentNullException(nameof(overlays));
}

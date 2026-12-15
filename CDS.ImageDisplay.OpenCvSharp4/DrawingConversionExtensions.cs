namespace OpenCvSharp;

/// <summary>
/// Conversions between OpenCvSharp geometry types and their <see cref="System.Drawing"/>
/// equivalents, for passing OpenCV results to WinForms APIs and selections back to OpenCV.
/// </summary>
public static class DrawingConversionExtensions
{
    /// <summary>Converts an OpenCV <see cref="Rect"/> to a <see cref="System.Drawing.Rectangle"/>.</summary>
    /// <param name="rect">The rectangle to convert.</param>
    /// <returns>A rectangle with the same position and size.</returns>
    public static System.Drawing.Rectangle ToDrawingRectangle(this Rect rect)
        => new(rect.X, rect.Y, rect.Width, rect.Height);

    /// <summary>Converts a <see cref="System.Drawing.Rectangle"/> to an OpenCV <see cref="Rect"/>.</summary>
    /// <param name="rectangle">The rectangle to convert.</param>
    /// <returns>A rectangle with the same position and size.</returns>
    public static Rect ToOpenCvRect(this System.Drawing.Rectangle rectangle)
        => new(rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height);

    /// <summary>Converts an OpenCV <see cref="Rect2f"/> to a <see cref="System.Drawing.RectangleF"/>.</summary>
    /// <param name="rect">The rectangle to convert.</param>
    /// <returns>A rectangle with the same position and size.</returns>
    public static System.Drawing.RectangleF ToDrawingRectangleF(this Rect2f rect)
        => new(rect.X, rect.Y, rect.Width, rect.Height);

    /// <summary>Converts a <see cref="System.Drawing.RectangleF"/> to an OpenCV <see cref="Rect2f"/>.</summary>
    /// <param name="rectangle">The rectangle to convert.</param>
    /// <returns>A rectangle with the same position and size.</returns>
    public static Rect2f ToOpenCvRect2f(this System.Drawing.RectangleF rectangle)
        => new(rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height);

    /// <summary>Converts an OpenCV <see cref="Point"/> to a <see cref="System.Drawing.Point"/>.</summary>
    /// <param name="point">The point to convert.</param>
    /// <returns>A point with the same coordinates.</returns>
    public static System.Drawing.Point ToDrawingPoint(this Point point)
        => new(point.X, point.Y);

    /// <summary>Converts a <see cref="System.Drawing.Point"/> to an OpenCV <see cref="Point"/>.</summary>
    /// <param name="point">The point to convert.</param>
    /// <returns>A point with the same coordinates.</returns>
    public static Point ToOpenCvPoint(this System.Drawing.Point point)
        => new(point.X, point.Y);

    /// <summary>Converts an OpenCV <see cref="Point2f"/> to a <see cref="System.Drawing.PointF"/>.</summary>
    /// <param name="point">The point to convert.</param>
    /// <returns>A point with the same coordinates.</returns>
    public static System.Drawing.PointF ToDrawingPointF(this Point2f point)
        => new(point.X, point.Y);

    /// <summary>Converts a <see cref="System.Drawing.PointF"/> to an OpenCV <see cref="Point2f"/>.</summary>
    /// <param name="point">The point to convert.</param>
    /// <returns>A point with the same coordinates.</returns>
    public static Point2f ToOpenCvPoint2f(this System.Drawing.PointF point)
        => new(point.X, point.Y);

    /// <summary>Converts an OpenCV <see cref="Size"/> to a <see cref="System.Drawing.Size"/>.</summary>
    /// <param name="size">The size to convert.</param>
    /// <returns>A size with the same width and height.</returns>
    public static System.Drawing.Size ToDrawingSize(this Size size)
        => new(size.Width, size.Height);

    /// <summary>Converts a <see cref="System.Drawing.Size"/> to an OpenCV <see cref="Size"/>.</summary>
    /// <param name="size">The size to convert.</param>
    /// <returns>A size with the same width and height.</returns>
    public static Size ToOpenCvSize(this System.Drawing.Size size)
        => new(size.Width, size.Height);
}

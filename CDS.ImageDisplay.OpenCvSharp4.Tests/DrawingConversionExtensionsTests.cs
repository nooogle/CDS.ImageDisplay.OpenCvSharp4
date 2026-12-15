using AwesomeAssertions;
using OpenCvSharp;

namespace CDS.ImageDisplay.OpenCvSharp4.Tests;

/// <summary>
/// Tests for <see cref="DrawingConversionExtensions"/>.
/// </summary>
[TestClass]
public sealed class DrawingConversionExtensionsTests
{
    [TestMethod]
    public void RectConvertsBothWays()
    {
        var rect = new Rect(1, -2, 30, 40);

        rect.ToDrawingRectangle().Should().Be(new Rectangle(1, -2, 30, 40));
        rect.ToDrawingRectangle().ToOpenCvRect().Should().Be(rect);
    }

    [TestMethod]
    public void Rect2fConvertsBothWays()
    {
        var rect = new Rect2f(1.5f, -2.25f, 30.5f, 40.75f);

        rect.ToDrawingRectangleF().Should().Be(new RectangleF(1.5f, -2.25f, 30.5f, 40.75f));
        rect.ToDrawingRectangleF().ToOpenCvRect2f().Should().Be(rect);
    }

    [TestMethod]
    public void PointConvertsBothWays()
    {
        var point = new OpenCvSharp.Point(7, -8);

        point.ToDrawingPoint().Should().Be(new System.Drawing.Point(7, -8));
        point.ToDrawingPoint().ToOpenCvPoint().Should().Be(point);
    }

    [TestMethod]
    public void Point2fConvertsBothWays()
    {
        var point = new Point2f(7.5f, -8.25f);

        point.ToDrawingPointF().Should().Be(new PointF(7.5f, -8.25f));
        point.ToDrawingPointF().ToOpenCvPoint2f().Should().Be(point);
    }

    [TestMethod]
    public void SizeConvertsBothWays()
    {
        var size = new OpenCvSharp.Size(640, 480);

        size.ToDrawingSize().Should().Be(new System.Drawing.Size(640, 480));
        size.ToDrawingSize().ToOpenCvSize().Should().Be(size);
    }
}

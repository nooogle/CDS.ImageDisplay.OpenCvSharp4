using System.Drawing.Imaging;
using AwesomeAssertions;
using CDS.ImageDisplay.WinForms.BitmapDisplay;
using CDS.ImageDisplay.WinForms.Overlays;
using OpenCvSharp;

namespace CDS.ImageDisplay.OpenCvSharp4.Tests;

/// <summary>
/// Tests for <see cref="OverlayManagerExtensions"/>. Each test paints a 100×100 black image at 1:1, so
/// image and display coordinates coincide, and samples pixels inside and outside the filled shape.
/// </summary>
/// <remarks>
/// Painting runs on an STA thread with the WinForms synchronization context, because the upstream
/// drawing code refuses any other.
/// </remarks>
[TestClass]
public sealed class OverlayManagerExtensionsTests
{
    private const int ImageSide = 100;

    private static readonly int s_fill = Color.Red.ToArgb();

    [TestMethod]
    public void AddRectangleRectFillsTheRectangle()
    {
        using Bitmap canvas = Render(overlays => overlays.AddRectangle(new Rect(20, 30, 40, 20), fillColor: Color.Red));

        canvas.GetPixel(25, 35).ToArgb().Should().Be(s_fill);
        canvas.GetPixel(55, 45).ToArgb().Should().Be(s_fill);
        canvas.GetPixel(15, 35).ToArgb().Should().NotBe(s_fill);
        canvas.GetPixel(25, 55).ToArgb().Should().NotBe(s_fill);
    }

    [TestMethod]
    public void AddRectangleRect2fFillsTheRectangle()
    {
        using Bitmap canvas = Render(overlays => overlays.AddRectangle(new Rect2f(20f, 30f, 40f, 20f), fillColor: Color.Red));

        canvas.GetPixel(25, 35).ToArgb().Should().Be(s_fill);
        canvas.GetPixel(65, 35).ToArgb().Should().NotBe(s_fill);
    }

    [TestMethod]
    public void AddCirclePointFillsTheCircle()
    {
        using Bitmap canvas = Render(overlays => overlays.AddCircle(new OpenCvSharp.Point(50, 50), 20f, fillColor: Color.Red));

        canvas.GetPixel(50, 35).ToArgb().Should().Be(s_fill);
        canvas.GetPixel(50, 25).ToArgb().Should().NotBe(s_fill);
    }

    [TestMethod]
    public void AddCirclePoint2fFillsTheCircle()
    {
        using Bitmap canvas = Render(overlays => overlays.AddCircle(new Point2f(50f, 50f), 20f, fillColor: Color.Red));

        canvas.GetPixel(35, 50).ToArgb().Should().Be(s_fill);
        canvas.GetPixel(25, 50).ToArgb().Should().NotBe(s_fill);
    }

    [TestMethod]
    public void AddEllipseRotatedRectUsesFullWidthAlongTheXAxis()
    {
        var box = new RotatedRect(new Point2f(50f, 50f), new Size2f(80f, 20f), 0f);

        using Bitmap canvas = Render(overlays => overlays.AddEllipse(box, fillColor: Color.Red));

        canvas.GetPixel(15, 50).ToArgb().Should().Be(s_fill, "the width is the full axis length, not the semi-axis");
        canvas.GetPixel(50, 35).ToArgb().Should().NotBe(s_fill);
    }

    [TestMethod]
    public void AddEllipseRotatedRectTallerThanWideUsesHeightAlongTheYAxis()
    {
        var box = new RotatedRect(new Point2f(50f, 50f), new Size2f(20f, 80f), 0f);

        using Bitmap canvas = Render(overlays => overlays.AddEllipse(box, fillColor: Color.Red));

        canvas.GetPixel(50, 15).ToArgb().Should().Be(s_fill);
        canvas.GetPixel(35, 50).ToArgb().Should().NotBe(s_fill);
    }

    [TestMethod]
    public void AddEllipseRotatedRectRotatesClockwise()
    {
        var box = new RotatedRect(new Point2f(50f, 50f), new Size2f(90f, 10f), 45f);

        using Bitmap canvas = Render(overlays => overlays.AddEllipse(box, fillColor: Color.Red));

        canvas.GetPixel(70, 70).ToArgb().Should().Be(s_fill, "a positive angle turns the x axis towards +y, as in OpenCV");
        canvas.GetPixel(70, 30).ToArgb().Should().NotBe(s_fill);
    }

    [TestMethod]
    public void AddRotatedRectangleRotatesClockwise()
    {
        var rect = new RotatedRect(new Point2f(50f, 50f), new Size2f(90f, 10f), 45f);

        using Bitmap canvas = Render(overlays => overlays.AddRotatedRectangle(rect, fillColor: Color.Red));

        canvas.GetPixel(75, 75).ToArgb().Should().Be(s_fill);
        canvas.GetPixel(75, 25).ToArgb().Should().NotBe(s_fill);
    }

    [TestMethod]
    public void AddPolygonPointsFillsThePolygon()
    {
        OpenCvSharp.Point[] triangle = [new(10, 10), new(90, 10), new(10, 90)];

        using Bitmap canvas = Render(overlays => overlays.AddPolygon(triangle, fillColor: Color.Red));

        canvas.GetPixel(20, 20).ToArgb().Should().Be(s_fill);
        canvas.GetPixel(80, 80).ToArgb().Should().NotBe(s_fill);
    }

    [TestMethod]
    public void AddPolygonPoint2fsFillsThePolygon()
    {
        Point2f[] triangle = [new(10f, 10f), new(90f, 10f), new(10f, 90f)];

        using Bitmap canvas = Render(overlays => overlays.AddPolygon(triangle, fillColor: Color.Red));

        canvas.GetPixel(20, 20).ToArgb().Should().Be(s_fill);
        canvas.GetPixel(80, 80).ToArgb().Should().NotBe(s_fill);
    }

    [TestMethod]
    public void AddLinePointsDrawsTheLine()
    {
        using Bitmap canvas = Render(overlays =>
            overlays.AddLine(new OpenCvSharp.Point(10, 50), new OpenCvSharp.Point(90, 50), Color.Red, lineWidth: 6f));

        canvas.GetPixel(50, 50).ToArgb().Should().Be(s_fill);
        canvas.GetPixel(50, 40).ToArgb().Should().NotBe(s_fill);
    }

    [TestMethod]
    public void AddLinePoint2fsDrawsTheLine()
    {
        using Bitmap canvas = Render(overlays =>
            overlays.AddLine(new Point2f(50f, 10f), new Point2f(50f, 90f), Color.Red, lineWidth: 6f));

        canvas.GetPixel(50, 50).ToArgb().Should().Be(s_fill);
        canvas.GetPixel(40, 50).ToArgb().Should().NotBe(s_fill);
    }

    [TestMethod]
    public void AddCrosshairDrawsArmsAroundTheCentre()
    {
        using Bitmap canvas = Render(overlays =>
            overlays.AddCrosshair(new Point2f(50f, 50f), length: 30f, centreGap: 5f, Color.Red, lineWidth: 4f));

        canvas.GetPixel(70, 50).ToArgb().Should().Be(s_fill);
        canvas.GetPixel(50, 70).ToArgb().Should().Be(s_fill);
        canvas.GetPixel(70, 70).ToArgb().Should().NotBe(s_fill);
    }

    [TestMethod]
    public void AddTextDrawsBelowAndRightOfTheLocation()
    {
        using Bitmap canvas = Render(overlays =>
            overlays.AddText("MMMM", new OpenCvSharp.Point(50, 50), Color.Red, fontSize: 20));

        CountRed(canvas, new Rectangle(50, 50, 50, 50)).Should().BePositive();
        CountRed(canvas, new Rectangle(0, 0, 50, 50)).Should().Be(0);
    }

    [TestMethod]
    public void AddRectangleNullOverlaysThrows()
    {
        OverlayManager? overlays = null;

        var act = () => overlays!.AddRectangle(new Rect(0, 0, 1, 1));

        act.Should().Throw<ArgumentNullException>().WithParameterName("overlays");
    }

    [TestMethod]
    public void AddPolygonNullPointsThrows()
    {
        using var overlays = new OverlayManager();

        var act = () => overlays.AddPolygon((IEnumerable<Point2f>)null!);

        act.Should().Throw<ArgumentNullException>().WithParameterName("points");
    }

    private static int CountRed(Bitmap canvas, Rectangle area)
    {
        int count = 0;
        for (int y = area.Top; y < area.Bottom; y++)
        {
            for (int x = area.Left; x < area.Right; x++)
            {
                Color pixel = canvas.GetPixel(x, y);
                if (pixel.R > 128 && pixel.G < 64 && pixel.B < 64)
                {
                    count++;
                }
            }
        }

        return count;
    }

    /// <summary>
    /// Attaches an <see cref="OverlayManager"/> to a panel showing a black image at 1:1, lets
    /// <paramref name="addShapes"/> add to it, and returns the painted panel.
    /// </summary>
    private static Bitmap Render(Action<OverlayManager> addShapes)
    {
        Bitmap? result = null;
        Exception? failure = null;

        var thread = new Thread(() =>
        {
            try
            {
                using var panel = new BitmapDisplayPanel
                {
                    Size = new System.Drawing.Size(ImageSide, ImageSide),
                    DisplayMode = BitmapDisplayMode.FitToWindowCentred,
                };
                _ = panel.Handle;

                using (var image = new Bitmap(ImageSide, ImageSide, PixelFormat.Format24bppRgb))
                {
                    panel.SetImage(image);
                }

                using var overlays = new OverlayManager { BitmapDisplayPanel = panel };
                addShapes(overlays);

                var canvas = new Bitmap(ImageSide, ImageSide, PixelFormat.Format32bppArgb);
                panel.DrawToBitmap(canvas, new Rectangle(0, 0, ImageSide, ImageSide));
                result = canvas;
            }
            catch (Exception ex)
            {
                failure = ex;
            }
        })
        { IsBackground = true };

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join(TimeSpan.FromSeconds(30)).Should().BeTrue("the UI thread should finish painting");

        if (failure is not null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
        }

        return result ?? throw new InvalidOperationException("Nothing was rendered.");
    }
}

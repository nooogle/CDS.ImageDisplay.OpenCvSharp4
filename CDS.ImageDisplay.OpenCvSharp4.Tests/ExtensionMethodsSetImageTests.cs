using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using AwesomeAssertions;
using CDS.ImageDisplay.WinForms.BitmapDisplay;
using OpenCvSharp;

namespace CDS.ImageDisplay.OpenCvSharp4.Tests;

/// <summary>
/// Tests for <c>SetImage(BitmapDisplayPanel, Mat)</c>, reading the pixels back from the panel's
/// bitmap to check that unpadded strides and sub-Mat views are displayed unsheared.
/// </summary>
[TestClass]
public sealed class ExtensionMethodsSetImageTests
{
    [TestMethod]
    public void SetImageGreyscaleAlignedStrideDisplaysPixels()
    {
        using var mat = MakeGradient(rows: 10, cols: 16, MatType.CV_8UC1);

        DisplayedRowsOf(mat).Should().BeEquivalentTo(RowsOf(mat), options => options.WithStrictOrdering());
    }

    [TestMethod]
    public void SetImageBgrUnalignedStrideDisplaysPixels()
    {
        // 13 * 3 = 39 bytes per row: not a multiple of 4.
        using var mat = MakeGradient(rows: 10, cols: 13, MatType.CV_8UC3);

        DisplayedRowsOf(mat).Should().BeEquivalentTo(RowsOf(mat), options => options.WithStrictOrdering());
    }

    [TestMethod]
    public void SetImageGreyscaleUnalignedStrideDisplaysPixels()
    {
        using var mat = MakeGradient(rows: 7, cols: 11, MatType.CV_8UC1);

        DisplayedRowsOf(mat).Should().BeEquivalentTo(RowsOf(mat), options => options.WithStrictOrdering());
    }

    [TestMethod]
    public void SetImageBgraDisplaysPixels()
    {
        using var mat = MakeGradient(rows: 6, cols: 9, MatType.CV_8UC4);

        DisplayedRowsOf(mat).Should().BeEquivalentTo(RowsOf(mat), options => options.WithStrictOrdering());
    }

    [TestMethod]
    public void SetImageSubMatDisplaysOnlyTheRegion()
    {
        using var parent = MakeGradient(rows: 20, cols: 30, MatType.CV_8UC3);
        using var roi = new Mat(parent, new Rect(3, 4, 13, 9));

        roi.IsContinuous().Should().BeFalse();
        DisplayedRowsOf(roi).Should().BeEquivalentTo(RowsOf(roi), options => options.WithStrictOrdering());
    }

    private static Mat MakeGradient(int rows, int cols, MatType type)
    {
        var mat = new Mat(rows, cols, type);
        int rowBytes = cols * mat.Channels();
        var row = new byte[rowBytes];
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < rowBytes; x++)
            {
                row[x] = (byte)((y * 31) + (x * 7));
            }

            Marshal.Copy(row, 0, mat.Ptr(y), rowBytes);
        }

        return mat;
    }

    private static byte[][] RowsOf(Mat mat)
    {
        int height = mat.Height;
        int rowBytes = mat.Width * mat.Channels();
        var rows = new byte[height][];
        for (int y = 0; y < height; y++)
        {
            rows[y] = new byte[rowBytes];
            Marshal.Copy(mat.Ptr(y), rows[y], 0, rowBytes);
        }

        return rows;
    }

    private static byte[][] DisplayedRowsOf(Mat mat)
    {
        using var panel = new BitmapDisplayPanel();
        panel.SetImage(mat);

        Bitmap bitmap = panel.DisplayImage ?? throw new InvalidOperationException("The panel has no image.");
        bitmap.Size.Should().Be(new System.Drawing.Size(mat.Width, mat.Height));

        int rowBytes = mat.Width * mat.Channels();
        var data = bitmap.LockBits(new Rectangle(System.Drawing.Point.Empty, bitmap.Size), ImageLockMode.ReadOnly, bitmap.PixelFormat);
        try
        {
            var rows = new byte[bitmap.Height][];
            for (int y = 0; y < bitmap.Height; y++)
            {
                rows[y] = new byte[rowBytes];
                Marshal.Copy(data.Scan0 + (y * data.Stride), rows[y], 0, rowBytes);
            }

            return rows;
        }
        finally
        {
            bitmap.UnlockBits(data);
        }
    }
}

using CDS.ImageDisplay.WinForms.BitmapDisplay;
using CDS.ImageDisplay.OpenCvSharp4;

namespace OpenCvSharp;

/// <summary>
/// Extension methods for displaying <see cref="Mat"/> images and setting them on a
/// <see cref="CDS.ImageDisplay.WinForms.BitmapDisplay.BitmapDisplayPanel"/>.
/// </summary>
public static class ExtensionMethods
{
    /// <summary>
    /// Opens a modal dialog displaying the <see cref="OpenCvSharp.Mat"/> image.
    /// </summary>
    /// <param name="mat">The image to display.</param>
    /// <param name="title">The dialog title.</param>
    public static void Show(this Mat mat, string title)
    {
        MatViewerSimple.ShowImage(title, mat);
    }

    /// <summary>
    /// Opens a modal dialog displaying the <see cref="OpenCvSharp.Mat"/> image.
    /// </summary>
    /// <param name="mat">The image to display.</param>
    public static void Show(this Mat mat)
        => Show(mat, "Image");

    /// <summary>
    /// Opens a modal dialog displaying the <see cref="OpenCvSharp.Mat"/> image alongside
    /// its per-channel histogram.
    /// </summary>
    /// <param name="mat">The image to display.</param>
    /// <param name="title">The dialog title.</param>
    public static void ShowWithHistogram(this Mat mat, string title)
    {
        MatViewerDetailed.ShowImage(title, mat);
    }

    /// <summary>
    /// Opens a modal dialog displaying the <see cref="OpenCvSharp.Mat"/> image alongside
    /// its per-channel histogram.
    /// </summary>
    /// <param name="mat">The image to display.</param>
    public static void ShowWithHistogram(this Mat mat)
        => mat.ShowWithHistogram("Image");


    /// <summary>
    /// Displays an <see cref="OpenCvSharp.Mat"/> image on the <see cref="BitmapDisplayPanel"/>.
    /// </summary>
    /// <remarks>
    /// The control copies the pixel data into its own bitmap, row by row when the
    /// <paramref name="mat"/> stride is not the bitmap's, so unpadded strides and sub-Mat views
    /// (ROIs) are displayed without any intermediate copy. The <paramref name="mat"/> may be
    /// safely disposed after this call returns.
    /// </remarks>
    /// <param name="bitmapDisplay">The <see cref="BitmapDisplayPanel"/> on which to display the image.</param>
    /// <param name="mat">The <see cref="OpenCvSharp.Mat"/> image to display.</param>
    /// <exception cref="System.NotSupportedException">
    /// Thrown when <paramref name="mat"/> has an unsupported type. See <see cref="MatImageSource"/>
    /// for the list of supported types.
    /// </exception>
    public static void SetImage(this BitmapDisplayPanel bitmapDisplay, OpenCvSharp.Mat mat)
    {
        if (bitmapDisplay is null) { throw new ArgumentNullException(nameof(bitmapDisplay)); }

        bitmapDisplay.SetImage(new MatImageSource(mat));
    }
}

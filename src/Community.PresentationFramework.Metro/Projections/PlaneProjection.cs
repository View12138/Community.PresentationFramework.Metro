using System.Windows;
using System.Windows.Media.Media3D;

namespace Metro.Projections;

/// <summary>
/// Represents a perspective projection of a plane in three-dimensional
/// space. This is a WPF implementation of the Silverlight
/// <c>PlaneProjection</c> API.
/// </summary>
public class PlaneProjection : Projection
{
    public double CenterOfRotationX { get => (double)GetValue(CenterOfRotationXProperty); set => SetValue(CenterOfRotationXProperty, value); }
    public static readonly DependencyProperty CenterOfRotationXProperty =
        DependencyProperty.Register(nameof(CenterOfRotationX), typeof(double), typeof(PlaneProjection),
            new PropertyMetadata(0.5, (d, e) => ((PlaneProjection)d).OnProjectionChanged()));

    public double CenterOfRotationY { get => (double)GetValue(CenterOfRotationYProperty); set => SetValue(CenterOfRotationYProperty, value); }
    public static readonly DependencyProperty CenterOfRotationYProperty =
        DependencyProperty.Register(nameof(CenterOfRotationY), typeof(double), typeof(PlaneProjection),
            new PropertyMetadata(0.5, (d, e) => ((PlaneProjection)d).OnProjectionChanged()));

    public double CenterOfRotationZ { get => (double)GetValue(CenterOfRotationZProperty); set => SetValue(CenterOfRotationZProperty, value); }
    public static readonly DependencyProperty CenterOfRotationZProperty =
        DependencyProperty.Register(nameof(CenterOfRotationZ), typeof(double), typeof(PlaneProjection),
            new PropertyMetadata(0.0, (d, e) => ((PlaneProjection)d).OnProjectionChanged()));

    public double GlobalOffsetX { get => (double)GetValue(GlobalOffsetXProperty); set => SetValue(GlobalOffsetXProperty, value); }
    public static readonly DependencyProperty GlobalOffsetXProperty =
        DependencyProperty.Register(nameof(GlobalOffsetX), typeof(double), typeof(PlaneProjection),
            new PropertyMetadata(0.0, (d, e) => ((PlaneProjection)d).OnProjectionChanged()));

    public double GlobalOffsetY { get => (double)GetValue(GlobalOffsetYProperty); set => SetValue(GlobalOffsetYProperty, value); }
    public static readonly DependencyProperty GlobalOffsetYProperty =
        DependencyProperty.Register(nameof(GlobalOffsetY), typeof(double), typeof(PlaneProjection),
            new PropertyMetadata(0.0, (d, e) => ((PlaneProjection)d).OnProjectionChanged()));

    public double GlobalOffsetZ { get => (double)GetValue(GlobalOffsetZProperty); set => SetValue(GlobalOffsetZProperty, value); }
    public static readonly DependencyProperty GlobalOffsetZProperty =
        DependencyProperty.Register(nameof(GlobalOffsetZ), typeof(double), typeof(PlaneProjection),
            new PropertyMetadata(0.0, (d, e) => ((PlaneProjection)d).OnProjectionChanged()));

    public double LocalOffsetX { get => (double)GetValue(LocalOffsetXProperty); set => SetValue(LocalOffsetXProperty, value); }
    public static readonly DependencyProperty LocalOffsetXProperty =
        DependencyProperty.Register(nameof(LocalOffsetX), typeof(double), typeof(PlaneProjection),
            new PropertyMetadata(0.0, (d, e) => ((PlaneProjection)d).OnProjectionChanged()));

    public double LocalOffsetY { get => (double)GetValue(LocalOffsetYProperty); set => SetValue(LocalOffsetYProperty, value); }
    public static readonly DependencyProperty LocalOffsetYProperty =
        DependencyProperty.Register(nameof(LocalOffsetY), typeof(double), typeof(PlaneProjection),
            new PropertyMetadata(0.0, (d, e) => ((PlaneProjection)d).OnProjectionChanged()));

    public double LocalOffsetZ { get => (double)GetValue(LocalOffsetZProperty); set => SetValue(LocalOffsetZProperty, value); }
    public static readonly DependencyProperty LocalOffsetZProperty =
        DependencyProperty.Register(nameof(LocalOffsetZ), typeof(double), typeof(PlaneProjection),
            new PropertyMetadata(0.0, (d, e) => ((PlaneProjection)d).OnProjectionChanged()));

    public double RotationX { get => (double)GetValue(RotationXProperty); set => SetValue(RotationXProperty, value); }
    public static readonly DependencyProperty RotationXProperty =
        DependencyProperty.Register(nameof(RotationX), typeof(double), typeof(PlaneProjection),
            new PropertyMetadata(0.0, (d, e) => ((PlaneProjection)d).OnProjectionChanged()));

    public double RotationY { get => (double)GetValue(RotationYProperty); set => SetValue(RotationYProperty, value); }
    public static readonly DependencyProperty RotationYProperty =
        DependencyProperty.Register(nameof(RotationY), typeof(double), typeof(PlaneProjection),
            new PropertyMetadata(0.0, (d, e) => ((PlaneProjection)d).OnProjectionChanged()));

    public double RotationZ { get => (double)GetValue(RotationZProperty); set => SetValue(RotationZProperty, value); }
    public static readonly DependencyProperty RotationZProperty =
        DependencyProperty.Register(nameof(RotationZ), typeof(double), typeof(PlaneProjection),
            new PropertyMetadata(0.0, (d, e) => ((PlaneProjection)d).OnProjectionChanged()));

    /// <inheritdoc />
    public override bool IsIdentity => RotationX == 0 && RotationY == 0 && RotationZ == 0
        && GlobalOffsetX == 0 && GlobalOffsetY == 0 && GlobalOffsetZ == 0
        && LocalOffsetX == 0 && LocalOffsetY == 0 && LocalOffsetZ == 0;

    /// <inheritdoc />
    public override Matrix3D ToMatrix3D(Size elementSize)
    {
        var width = Math.Max(elementSize.Width, 0);
        var height = Math.Max(elementSize.Height, 0);

        var center = new Point3D((CenterOfRotationX - 0.5) * width, (0.5 - CenterOfRotationY) * height, CenterOfRotationZ);

        var localOffset = new Vector3D(LocalOffsetX, -LocalOffsetY, LocalOffsetZ);
        var globalOffset = new Vector3D(GlobalOffsetX, -GlobalOffsetY, GlobalOffsetZ);

        var rotation = ProjectionMath.CreateRotationMatrix(RotationX, -RotationY, RotationZ);

        var result = Matrix3D.Identity;
        result *= ProjectionMath.CreateTranslation(-center.X, -center.Y, -center.Z);
        result *= ProjectionMath.CreateTranslation(localOffset.X, localOffset.Y, localOffset.Z);
        result *= rotation;
        result *= ProjectionMath.CreateTranslation(center.X, center.Y, center.Z);
        result *= ProjectionMath.CreateTranslation(globalOffset.X, globalOffset.Y, globalOffset.Z);
        return result;
    }

    /// <inheritdoc />
    protected override Freezable CreateInstanceCore() => new PlaneProjection();
}

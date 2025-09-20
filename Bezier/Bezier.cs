
using System.Runtime.CompilerServices;

namespace TweeningSharp;

public static partial class Bezier
{
    /// <summary> It's the same thing as Lerp</summary>
    [MethodImpl(INLINE)]
    public static real_t LinearBezier(real_t start, real_t end, real_t t) => start + (end - start) * t;

    public static real_t QuadBezier(real_t start, real_t control, real_t end, real_t t)
    {
        var o = 1f - t;
        return o * o * start +
            o * t * 2f * control +
            t * t * end;
    }
    /// <summary>Get the slope/tangent</summary>
    public static real_t QuadBezierFirstDerivative(real_t start, real_t control, real_t end, real_t t)
    {
        return 2f * (1f - t) * (control - start) +
            2f * t * (end - control);
    }

    public static real_t CubicBezier(real_t start, real_t control0, real_t control1, real_t end, real_t t)
    {
        var o = 1f - t;
        var oo = o * o;
        var tt = t * t;

        return oo * o * start +
            3f * oo * t * control0 +
            3f * o * tt * control1 +
            tt * t * end;
    }
    /// <summary>Get the slope/tangent</summary>
    public static real_t CubicBezierFirstDerivative(real_t start, real_t control0, real_t control1, real_t end, real_t t)
    {
        var o = 1f - t;
        return (control0 - start) * 3f * o * o +
            (control1 - control0) * 6f * o * t +
            (end - control1) * 3f * t * t;
    }

    public static real_t CubicHermiteSpline(real_t start, real_t tangent0, real_t tangent1, real_t end, real_t t)
    {
        real_t tt = t * t;
        real_t ttt = t * t * t;

        return (2f * ttt - 3f * tt + 1f) * start +
            (ttt - 2f * tt + t) * tangent0 +
            (-2f * ttt + 3f * tt) * end +
            (ttt - tt) * tangent1;
    }


    /// <summary> https://solhsa.com/interpolation/index.html Spline</summary>
    public static real_t Catmullrom(real_t p0, real_t p1, real_t p2, real_t p3, real_t t)
    {
        return 0.5f * ((2f * p1) + (-p0 + p2) * t + 
            (2f * p0 - 5f * p1 + 4f * p2 - p3) * t * t + 
            (-p0 + 3f * p1 - 3f * p2 + p3) * t * t * t);
    }

}

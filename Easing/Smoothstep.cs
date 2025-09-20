using System.Runtime.CompilerServices;

namespace TweeningSharp;

// https://en.Wikipedia.org/wiki/Smoothstep
public static class Smoothstep
{
    //[MethodImpl(INLINE)] public static real_t Step(real_t a, real_t b) => a <= b ? 1f : 0f;

    [MethodImpl(INLINE)] public static real_t LinearStep(real_t x, real_t edge0 = 0f, real_t edge1 = 1f) => (x - edge0) / (edge1 - edge0);


    #region SOL_HSA | https://solhsa.com/interpolation/index.html

    [MethodImpl(INLINE)] public static real_t Sine(real_t x) => MathF.Sin(x * MathConst.TAU_90);
    [MethodImpl(INLINE)] public static real_t WeightedAverage(real_t x, real_t slowdownFactor) => (x * slowdownFactor - x + 1f) / slowdownFactor;

    #endregion

    #region https://iquilezles.org/articles/smoothsteps/
    // Inv = Inverse

    #region Polynomial Smoothstep

    /// <summary>Smoothstep</summary>
    [MethodImpl(INLINE)] public static real_t CubicSmoothstep(real_t x) => x * x * (3f - 2f * x);
    [MethodImpl(INLINE)] public static real_t CubicInvSmoothstep(real_t x) => (real_t)(0.5f - MathF.Sin(MathF.Asin(1f - 2f * x) / 3f));

    [MethodImpl(INLINE)] public static real_t QuarticSmoothstep(real_t x) => x * x * (2f - x * x);
    [MethodImpl(INLINE)] public static real_t QuarticInvSmoothstep(real_t x) => MathF.Sqrt(1f - MathF.Sqrt(1f - x));

    /// <summary>Smootherstep</summary>
    [MethodImpl(INLINE)] public static real_t QuinticSmoothstep(real_t x) => x * x * x * (x * (x * 6f - 15f) + 10f);

    #endregion

    #region Rational Smoothstep

    [MethodImpl(INLINE)] public static real_t RatQuadraticSmoothstep(real_t x) => x * x / (2f * x * x - 2f * x + 1f);
    [MethodImpl(INLINE)] public static real_t RatQuadraticInvSmoothstep(real_t x) => (x - MathF.Sqrt(x * (1f - x))) / (2f * x - 1f);

    [MethodImpl(INLINE)] public static real_t RatCubicSmoothstep(real_t x) => x * x * x / (3f * x * x - 3f * x + 1f);
    [MethodImpl(INLINE)]
    public static real_t RatCubicInvSmoothstep(real_t x)
    {
        var a = MathF.Pow(x, 1f / 3f);
        var b = MathF.Pow(1f - x, 1f / 3f);
        return a / (a + b);
    }

    [MethodImpl(INLINE)] public static real_t RationalSmoothstep(real_t x, real_t n) => MathF.Pow(x, n) / (MathF.Pow(x, n) + MathF.Pow(1f - x, n));
    [MethodImpl(INLINE)] public static real_t RationalInvSmoothstep(real_t x, real_t n) => RationalSmoothstep(x, 1f / n);

    #endregion

    #region Piecewise Smoothstep

    [MethodImpl(INLINE)] public static real_t PiecewiseQuadraticSmoothstep(real_t x) => (x < 0.5f) ? 2f * x * x : 2f * x * (2f - x) - 1f;
    [MethodImpl(INLINE)] public static real_t PiecewiseQuadraticInvSmoothstep(real_t x) => (x < 0.5f) ? MathF.Sqrt(0.5f * x) : 1f - MathF.Sqrt(0.5f - 0.5f * x);

    [MethodImpl(INLINE)] public static real_t PiecewisePolynomialSmoothstep(real_t x, real_t n) => (x < 0.5f) ? 0.5f * MathF.Pow(2f * x, n) : 1f - 0.5f * MathF.Pow(2f * (1f - x), n);
    [MethodImpl(INLINE)] public static real_t PiecewisePolynomialInvSmoothstep(real_t x, real_t n) => (x < 0.5f) ? 0.5f * MathF.Pow(2f * x, 1f / n) : 1f - 0.5f * MathF.Pow(2f * (1f - x), 1f / n);

    #endregion

    #region Trigonometric Smoothstep

    [MethodImpl(INLINE)] public static real_t TrigonometricSmoothstep(real_t x) => 0.5f - 0.5f * MathF.Cos(MathConst.TAU_180 * x);
    [MethodImpl(INLINE)] public static real_t TrigonometricInvSmoothstep(real_t x) => MathF.Acos(1f - 2f * x) / MathConst.TAU_180;

    #endregion

    #endregion

    #region IQ Funcs | https://iquilezles.org/articles/functions/

    public static real_t AlmostIdentity(real_t x, real_t m, real_t n)
    {
        if (x > m)
            return x;
        real_t a = 2f * n - m;
        real_t b = 2f * m - 3f * n;
        real_t t = x / m;
        return (a * t + b) * t * t + n;
    }

    public static real_t AlmostIdentity2(real_t x, real_t n) => MathF.Sqrt(x * x + n);

    public static real_t AlmostUnitIdentity(real_t x) => x * x * (2f - x);
    public static real_t IntegralSmoothstep(real_t x, real_t t)
    {
        if (x > t)
            return x - t / 2f;
        return x * x * x * (1f - x * 0.5f / t) / t / t;
    }

    public static real_t ExpImpulse(real_t x, real_t k)
    {
        real_t h = k * x;
        return h * MathF.Exp(1f - h);
    }

    public static real_t QuaImpulse(real_t x, real_t k) => 2f * MathF.Sqrt(k) * x / (1f + k * x * x);
    public static real_t PolyImpulse(real_t k, real_t n, real_t x) => n / (n - 1f) * MathF.Pow((n - 1f) * k, 1f / n) * x / (1f + k * MathF.Pow(x, n));

    public static real_t ExpSustainedImpulse(real_t x, real_t f, real_t k)
    {
        real_t s = Math.Max(x - f, 0f);
        return Math.Min(x * x / (f * f), 1f + 2f / f * s * MathF.Exp(-k * s));
    }

    public static real_t CubicPulse(real_t c, real_t w, real_t x)
    {
        x = Math.Abs(x - c);
        if (x > w)
            return 0f;
        x /= w;
        return 1f - x * x * (3f - 2f * x);
    }

    public static real_t ExpStep(real_t x, real_t k, real_t n) => MathF.Exp(-k * MathF.Pow(x, n));

    public static real_t Gain(real_t x, real_t k)
    {
        real_t a = 0.5f * MathF.Pow(2f * ((x < 0.5) ? x : 1f - x), k);
        return (x < 0.5f) ? a : 1f - a;
    }

    public static real_t Parabola(real_t x, real_t k) => MathF.Pow(4f * x * (1f - x), k);

    public static real_t Pcurve(real_t x, real_t a, real_t b)
    {
        real_t k = MathF.Pow(a + b, a + b) / (MathF.Pow(a, a) * MathF.Pow(b, b));
        return k * MathF.Pow(x, a) * MathF.Pow(1f - x, b);
    }

    public static real_t Sinc(real_t x, real_t k)
    {
        real_t a = MathConst.TAU_180 * (k * x - 1f);
        return MathF.Sin(a) / a;
    }

    #endregion

}

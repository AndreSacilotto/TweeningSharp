using System.Runtime.CompilerServices;

namespace TweeningSharp;

public class QuadBezierCurve : IBezierCurve<real_t>
{
    private readonly real_t _ax, _ay;
    private readonly real_t _bx, _by;

    private readonly real_t[]? _sampledSpline;
    private readonly real_t _sampledStep;

    /// <param name="x">control point X</param>
    /// <param name="y">control point Y</param>
    public QuadBezierCurve(real_t x, real_t y, int tableSize = CubicBezierCurve.SPLINE_TABLE_SIZE)
    {
        QuadBezierCoefficients(x, out _ax, out _bx);
        QuadBezierCoefficients(y, out _ay, out _by);

        //Sample Spline
        if (x == y) // check for linearity
        {
            _sampledSpline = null;
            _sampledStep = 0;
        }
        else
        {
            _sampledSpline = new real_t[tableSize];
            _sampledStep = 1f / (tableSize - 1);
            for (int i = 0; i < tableSize; i++)
                _sampledSpline[i] = HornerMethodQuad(_ax, _bx, 0f, i * _sampledStep); // get the curve
        }
    }

    public void GetControlPoint(out real_t x, out real_t y)
    {
        x = _bx / 2f;
        y = _by / 2f;
        // or (1 - ax)/2f
    }

    public real_t Sample(real_t t)
    {
        if (t <= 0f)
            return 0f;

        if (t >= 1f)
            return 1f;

        if (_sampledSpline == null) // means it is linear
            return t;

        int sampleIndex;
        for (sampleIndex = 1; sampleIndex < _sampledSpline.Length; sampleIndex++)
            if (t <= _sampledSpline[sampleIndex])
                break;

        int previusIndex = sampleIndex - 1;
        real_t interpolate = (t - _sampledSpline[previusIndex]) / (_sampledSpline[sampleIndex] - _sampledSpline[previusIndex]);
        real_t interval = previusIndex * _sampledStep;
        real_t guessedT = interval + interpolate * _sampledStep;

        real_t guessedSlope = HornerMethodQuadFirstDerivative(_ax, _bx, guessedT);

        real_t xT;

        //If the slope is too small NewtonRaphson iteration wont'x converge on a root
        if (guessedSlope >= CubicBezierCurve.NEWTON_MIN_SLOPE)
        {
            xT = NewtonRaphsonQuad(_ax, _bx, 0f, t, guessedT);
        }
        //If NewtonRaphson fail and the slope is 0, bisection will not work
        else if (MathF.Abs(guessedSlope) < MathConst.EPSILON_FLOAT)
            xT = guessedT;
        else
            xT = BisectionMethodQuad(_ax, _bx, 0f, t, interval, interval + _sampledStep);

        return HornerMethodQuad(_ay, _by, 0f, xT);
    }

    #region Horner Method

    /// <summary>
    /// Calculate polynomial coefficients, where first and last control points are (0,0) and (1,1)<br/>
    /// So [p0 = 0] and [p3 = 1] the quad bezier expanded equation becomes:<br/>
    /// "2ct - 2ct^2 + t^2"<br/>
    /// By applying Horner’s method it becomes:<br/> 
    /// "((1 - 2c) * t + 2c) * t"<br/>
    /// <br/>Note: p1 = c
    /// </summary>
    /// <param name="a">(1 - 2c) = 1 - 2 * p1</param>
    /// <param name="b">(2c) = 2 * p1</param>
    public static void QuadBezierCoefficients(real_t p1, out real_t a, out real_t b)
    {
        // d = 0; //since start is 0
        b = 2 * p1;
        a = 1 - b;
    }

    /// <summary> quadratic function (a * x^2 + b * x + c) expanded by Horner's rule</summary>
    [MethodImpl(INLINE)] public static real_t HornerMethodQuad(real_t a, real_t b, real_t c, real_t x) => ((a * x) + b) * x + c;

    /// <summary> quadratic first derivative function (2 * a * x + 1 * b + 0 * c) expanded by Horner's rule</summary>
    [MethodImpl(INLINE)] public static real_t HornerMethodQuadFirstDerivative(real_t a, real_t b, real_t x) => 2f * a * x + b;

    #endregion

    // https://en.wikipedia.org/wiki/Newton%27s_method
    public static real_t NewtonRaphsonQuad(real_t a, real_t b, real_t c, real_t t, real_t t2, int iterations = CubicBezierCurve.NEWTON_ITERATIONS)
    {
        for (int i = 0; i < iterations; i++)
        {
            // Trying to find [f(x) = t] not [f(x) = t2], so [t2 - t == 0]
            real_t currentT = HornerMethodQuad(a, b, c, t2) - t;
            if (MathF.Abs(currentT) < MathConst.EPSILON_FLOAT)
                return t2; // success
            real_t currentSlope = HornerMethodQuadFirstDerivative(a, b, t2);
            if (MathF.Abs(currentSlope) < MathConst.EPSILON_FLOAT) // if slope == 0, means it's not a valid function
                break; // fail
            t2 -= currentT / currentSlope; //f(x)/f'(x)
        }
        return t2; // fail
    }

    //https://en.wikipedia.org/wiki/Bisection_method
    public static real_t BisectionMethodQuad(real_t a, real_t b, real_t c, real_t t, real_t startT = 0f, real_t endT = 1f)
    {
        real_t t2 = t;

        while (startT < endT)
        {
            real_t currentT = HornerMethodQuad(a, b, c, t2);

            // check if middle point is root
            if (MathF.Abs(currentT - t) < MathConst.EPSILON_FLOAT)
                return t2; //success

            // decide the side to repeat the steps
            if (t > currentT)
                startT = t2; // left
            else
                endT = t2; // right

            t2 = (endT + startT) * 0.5f; // middle point same as [start + (end - start) * 0.5]
        }

        return t2; // fail
    }

}

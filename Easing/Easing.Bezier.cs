namespace TweeningSharp;

using vec2 = System.Numerics.Vector2;

// https://forum.unity.com/threads/custom-easing-functions.293141/
partial class Easing
{
    public static EaseFunc QuadBezierCurve(vec2 control)
    {
        var bez = new QuadBezierCurve(control.X, control.Y);

        real_t Func(real_t time, real_t initial, real_t change, real_t duration)
        {
            var t = time / duration;

            var s = bez.Sample(t);

            return initial + s * change;
        }
        return Func;
    }

    public static EaseFunc CubicBezierCurve(vec2 control0, vec2 control1)
    {
        var bez = new CubicBezierCurve(control0.X, control0.Y, control1.X, control1.Y);

        real_t Func(real_t time, real_t initial, real_t change, real_t duration)
        {
            var t = time / duration;

            var s = bez.Sample(t);

            return initial + s * change;
        }
        return Func;
    }
}

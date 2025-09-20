/**
* Author: 5Spectra
* Credit: Godot Engine 3.5 and Robert Penner
*/
namespace TweeningSharp;

/// <summary>
/// Robert Penner's Easing Functions<br/><br/>
/// For explanation go to:<br/>
/// <see href="http://robertpenner.com/easing/"/><br/>
/// <see href="https://gist.Github.com/xanathar/735e17ac129a72a277ee"/>
/// </summary>
public static partial class Easing
{
    // t || time = current time; (Alias position)
    // b || initial = starting/initial value of the property. (Alias beginning)
    // c || change = the change/difference between the beginning and final value of the property (intitial - final). (Alias distance, delta)
    // d || duration = duration of animation; (Alias total_time)
    // t & d need to use the same measure of time which could be frames, seconds, milliseconds or whatever.

    // { c * (t / d) + b } or { change * (time / duration) + initial }
    // The parenthesized portion is the percentage of completion

    public static real_t LinearIn(real_t time, real_t initial, real_t change, real_t duration) => change * time / duration + initial;

    #region Sine or Sinusoidal
    public static real_t SineIn(real_t time, real_t initial, real_t change, real_t duration)
    {
        return change * (1f + MathF.Cos(time / duration * MathConst.TAU_90) * -1f) + initial;
    }

    public static real_t SineOut(real_t time, real_t initial, real_t change, real_t duration)
    {
        return change * MathF.Sin(time / duration * MathConst.TAU_90) + initial;
    }

    public static real_t SineInOut(real_t time, real_t initial, real_t change, real_t duration)
    {
        return -0.5f * change * (MathF.Cos(MathConst.TAU_180 * time / duration) - 1f) + initial;
    }

    public static real_t SineOutIn(real_t time, real_t initial, real_t change, real_t duration)
    {
        var halfDelta = change * 0.5f;
        if (time < duration * 0.5f)
            return SineOut(time * 2f, initial, halfDelta, duration);
        return SineIn(time * 2f - duration, initial + halfDelta, halfDelta, duration);
    }

    #endregion

    #region Cubic
    public static real_t CubicIn(real_t time, real_t initial, real_t change, real_t duration)
    {
        time /= duration;
        return change * MathConst.PowCubic(time) + initial;
    }

    public static real_t CubicOut(real_t time, real_t initial, real_t change, real_t duration)
    {
        time /= duration - 1f;
        return change * (MathConst.PowCubic(time) + 1f) + initial;
    }

    public static real_t CubicInOut(real_t time, real_t initial, real_t change, real_t duration)
    {
        time = 2f * time / duration;
        if (time < 1f)
            return 0.5f * change * MathConst.PowCubic(time) + initial;
        time -= 2f;
        return 0.5f * change * (MathConst.PowCubic(time) + 2f) + initial;
    }

    public static real_t CubicOutIn(real_t time, real_t initial, real_t change, real_t duration)
    {
        var halfDelta = change * 0.5f;
        if (time < duration * 0.5f)
            return CubicOut(time * 2f, initial, halfDelta, duration);
        return CubicIn(time * 2f - duration, initial + halfDelta, halfDelta, duration);
    }
    #endregion
    
    #region (Quad)dratic
    public static real_t QuadIn(real_t time, real_t initial, real_t change, real_t duration)
    {
        return change * MathConst.PowSquare(time / duration) + initial;
    }

    public static real_t QuadOut(real_t time, real_t initial, real_t change, real_t duration)
    {
        time /= duration;
        return -change * time * (time - 2f) + initial;
    }

    public static real_t QuadInOut(real_t time, real_t initial, real_t change, real_t duration)
    {
        time = 2f * time / duration;
        if (time < 1f)
            return 0.5f * change * MathConst.PowSquare(time) + initial;
        return -0.5f * change * ((time - 1f) * (time - 3f) - 1f) + initial;
    }

    public static real_t QuadOutIn(real_t time, real_t initial, real_t change, real_t duration)
    {
        var halfDelta = change * .5f;
        if (time < duration * 0.5f)
            return QuadOut(time * 2f, initial, halfDelta, duration);
        return QuadIn(time * 2f - duration, initial + halfDelta, halfDelta, duration);
    }
    #endregion

    #region (Quint)ic
    public static real_t QuintIn(real_t time, real_t initial, real_t change, real_t duration)
    {
        return change * MathConst.PowQuintic(time / duration) + initial;
    }

    public static real_t QuintOut(real_t time, real_t initial, real_t change, real_t duration)
    {
        return change * (MathConst.PowQuintic(time / duration - 1f) + 1f) + initial;
    }

    public static real_t QuintInOut(real_t time, real_t initial, real_t change, real_t duration)
    {
        time = 2f * time / duration;
        if (time < 1f)
            return 0.5f * change * MathConst.PowQuintic(time) + initial;
        return 0.5f * change * (MathConst.PowQuintic(time - 2f) + 2f) + initial;
    }

    public static real_t QuintOutIn(real_t time, real_t initial, real_t change, real_t duration)
    {
        var halfDelta = change * 0.5f;
        if (time < duration * 0.5f)
            return QuintOut(time * 2f, initial, halfDelta, duration);
        return QuintIn(time * 2f - duration, initial + halfDelta, halfDelta, duration);
    }

    #endregion

    #region Quart
    public static real_t QuartIn(real_t time, real_t initial, real_t change, real_t duration)
    {
        return change * MathConst.PowQuartic(time / duration) + initial;
    }

    public static real_t QuartOut(real_t time, real_t initial, real_t change, real_t duration)
    {
        return -change * (MathConst.PowQuartic(time / duration - 1f) - 1f) + initial;
    }

    public static real_t QuartInOut(real_t time, real_t initial, real_t change, real_t duration)
    {
        time = 2f * time / duration;
        if (time < 1f)
            return 0.5f * change * MathConst.PowQuartic(time) + initial;
        return -0.5f * change * (MathConst.PowQuartic(time - 2f) - 2f) + initial;
    }

    public static real_t QuartOutIn(real_t time, real_t initial, real_t change, real_t duration)
    {
        var halfDelta = change * 0.5f;
        if (time < duration * 0.5f)
            return QuartOut(time * 2f, initial, halfDelta, duration);
        return QuartIn(time * 2f - duration, initial + halfDelta, halfDelta, duration);
    }
    #endregion

    #region (Expo)nential
    public static real_t ExpoIn(real_t time, real_t initial, real_t change, real_t duration)
    {
        if (time == 0f)
            return initial;
        return change * (MathF.Pow(2f, 10f * (time / duration - 1f)) - 0.001f) + initial;
    }

    public static real_t ExpoOut(real_t time, real_t initial, real_t change, real_t duration)
    {
        if (time == duration)
            return initial + change;
        return change * 1.001f * (-MathF.Pow(2f, -10f * time / duration) + 1f) + initial;
    }

    public static real_t ExpoInOut(real_t time, real_t initial, real_t change, real_t duration)
    {
        if (time == 0f)
            return initial;

        if (time == duration)
            return initial + change;

        time = 2f * time / duration;

        if (time < 1f)
            return change * (0.5f * MathF.Pow(2f, 10 * (time - 1f)) - 0.0005f) + initial;

        return 0.5f * change * 1.0005f * (-MathF.Pow(2f, -10 * (time - 1f)) + 2f) + initial;
    }

    public static real_t ExpoOutIn(real_t time, real_t initial, real_t change, real_t duration)
    {
        var halfDelta = change * 0.5f;
        if (time < duration * 0.5f)
            return ExpoOut(time * 2f, initial, halfDelta, duration);
        return ExpoIn(time * 2f - duration, initial + halfDelta, halfDelta, duration);
    }
    #endregion

    #region Elastic
    public static real_t ElasticIn(real_t time, real_t initial, real_t change, real_t duration)
    {
        if (time == 0f)
            return initial;

        time /= duration;
        if (time == 1f)
            return initial + change;

        time -= 1f;
        real_t p = duration * 0.3f;

        return -(change * MathF.Pow(2f, 10 * time) * MathF.Sin((time * duration - p * 0.25f) * MathConst.TAU_360 / p)) + initial;
    }

    public static real_t ElasticOut(real_t time, real_t initial, real_t change, real_t duration)
    {
        if (time == 0f)
            return initial;

        time /= duration;
        if (time == 1f)
            return initial + change;

        real_t p = duration * 0.3f;
        return change * (MathF.Pow(2f, -10 * time) * MathF.Sin((time * duration - p * 0.25f) * MathConst.TAU_360 / p) + 1f) + initial;
    }

    public static real_t ElasticInOut(real_t time, real_t initial, real_t change, real_t duration)
    {
        if (time == 0f)
            return initial;

        time = 2f * time / duration;
        if (time == 2f)
            return initial + change;

        real_t p = duration * (0.3f * 1.5f);
        real_t s = p * 0.25f;

        time -= 1f;
        if (time < 0f)
            return -0.5f * change * MathF.Pow(2f, 10 * time) * MathF.Sin((time * duration - s) * MathConst.TAU_360 / p) + initial;

        return change * (0.5f * MathF.Pow(2f, -10 * time) * MathF.Sin((time * duration - s) * MathConst.TAU_360 / p) + 1f) + initial;
    }

    public static real_t ElasticOutIn(real_t time, real_t initial, real_t change, real_t duration)
    {
        var halfDelta = change * 0.5f;
        if (time < duration * 0.5f)
            return ElasticOut(time * 2f, initial, halfDelta, duration);
        return ElasticIn(time * 2f - duration, initial + halfDelta, halfDelta, duration);
    }
    #endregion

    #region (Circ)ular
    public static real_t CircIn(real_t time, real_t initial, real_t change, real_t duration)
    {
        time /= duration;
        return -change * (MathF.Sqrt(1f - MathConst.PowSquare(time)) - 1f) + initial;
    }

    public static real_t CircOut(real_t time, real_t initial, real_t change, real_t duration)
    {
        time /= duration - 1f;
        return change * MathF.Sqrt(1f - MathConst.PowSquare(time)) + initial;
    }

    public static real_t CircInOut(real_t time, real_t initial, real_t change, real_t duration)
    {
        time = 2f * time / duration;
        if (time < 1f)
            return -0.5f * change * (MathF.Sqrt(1f - MathConst.PowSquare(time)) - 1f) + initial;
        time -= 2f;
        return 0.5f * change * (MathF.Sqrt(1f - MathConst.PowSquare(time)) + 1f) + initial;
    }

    public static real_t CircOutIn(real_t time, real_t initial, real_t change, real_t duration)
    {
        var halfDelta = change * .5f;
        if (time < duration * 0.5f)
            return CircOut(time * 2f, initial, halfDelta, duration);
        return CircIn(time * 2f - duration, initial + halfDelta, halfDelta, duration);
    }
    #endregion

    #region Bounce
    public static real_t BounceOut(real_t time, real_t initial, real_t change, real_t duration)
    {
        const real_t elevenByFour = 11f / 4f;

        time /= duration;

        if (time < 1f / elevenByFour)
            return change * (7.5625f * time * time) + initial;

        if (time < 2f / elevenByFour)
        {
            time -= 1.5f / elevenByFour;
            return change * (7.5625f * time * time + 0.75f) + initial;
        }

        if (time < 2.5f / elevenByFour)
        {
            time -= 2.25f / elevenByFour;
            return change * (7.5625f * time * time + 0.9375f) + initial;
        }

        time -= 2.625f / elevenByFour;
        return change * (7.5625f * time * time + 0.984375f) + initial;
    }

    public static real_t BounceIn(real_t time, real_t initial, real_t change, real_t duration)
    {
        return change - BounceOut(duration - time, 0f, change, duration) + initial;
    }

    public static real_t BounceInOut(real_t time, real_t initial, real_t change, real_t duration)
    {
        var halfDelta = change * 0.5f;
        if (time < duration * 0.5f)
            return BounceIn(time * 2f, initial, halfDelta, duration);
        return BounceOut(time * 2f - duration, initial + halfDelta, halfDelta, duration);
    }

    public static real_t BounceOutIn(real_t time, real_t initial, real_t change, real_t duration)
    {
        var halfDelta = change * 0.5f;
        if (time < duration * 0.5f)
            return BounceOut(time * 2f, initial, halfDelta, duration);
        return BounceIn(time * 2f - duration, initial + halfDelta, halfDelta, duration);
    }
    #endregion

    #region Back
    public static real_t BackIn(real_t time, real_t initial, real_t change, real_t duration)
    {
        const real_t s = 1.70158f;
        time /= duration;

        return change * time * time * ((s + 1f) * time - s) + initial;
    }

    public static real_t BackOut(real_t time, real_t initial, real_t change, real_t duration)
    {
        const real_t s = 1.70158f;
        time /= duration - 1f;

        return change * (time * time * ((s + 1f) * time + s) + 1f) + initial;
    }

    public static real_t BackInOut(real_t time, real_t initial, real_t change, real_t duration)
    {
        const real_t s = 1.70158f * 1.525f;
        time = 2f * time / duration;

        if (time < 1f)
            return 0.5f * change * (time * time * ((s + 1f) * time - s)) + initial;

        time -= 2f;
        return 0.5f * change * (time * time * ((s + 1f) * time + s) + 2f) + initial;
    }

    public static real_t BackOutIn(real_t time, real_t initial, real_t change, real_t duration)
    {
        var halfDelta = change * .5f;
        if (time < duration * 0.5f)
            return BackOut(time * 2f, initial, halfDelta, duration);
        return BackIn(time * 2f - duration, initial + halfDelta, halfDelta, duration);
    }
    #endregion

}

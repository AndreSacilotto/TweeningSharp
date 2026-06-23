using System.Runtime.CompilerServices;

namespace TweeningSharp;

public static class MathConst
{
    #region Constansts

    public const real_t SQTR_2 = (real_t)1.41421356237;

    #endregion

    #region PI

    /// <summary>Same as PI / 180, used to convert degree to radians</summary>
    public const real_t TAU_01 = TAU_360 / 360;

    /// <summary>Same as PI / 6</summary>
    public const real_t TAU_30 = TAU_360 / 12;

    /// <summary>Same as PI / 4</summary>
    public const real_t TAU_45 = TAU_360 / 8;

    /// <summary>Same as PI / 3</summary>
    public const real_t TAU_60 = TAU_360 / 6;

    /// <summary>Same as PI / 2</summary>
    public const real_t TAU_90 = TAU_360 / 4;

    /// <summary>Same as 2*PI/3</summary>
    public const real_t TAU_120 = TAU_360 / 3;

    /// <summary>Same as 3*PI/4</summary>
    public const real_t TAU_135 = 3 * TAU_360 / 8;

    /// <summary>Same as 5*PI/6</summary>
    public const real_t TAU_150 = 5 * TAU_360 / 12;

    /// <summary>Same as PI</summary>
    public const real_t TAU_180 = (real_t)Math.PI;

    /// <summary>Same as 3*PI/2</summary>
    public const real_t TAU_270 = 3 * TAU_360 / 4;

    /// <summary>Same as 2*PI</summary>
    public const real_t TAU_360 = (real_t)Math.PI * 2;

    #endregion

    public const real_t EPSILON_FLOAT = (real_t)1E-06;
    //public const double EPSILON_DOUBLE = 1E-12f;

    #region Pow

    [MethodImpl(INLINE)] public static real_t PowSquare(real_t value) => value * value;
    [MethodImpl(INLINE)] public static real_t PowCubic(real_t value) => value * value * value;
    [MethodImpl(INLINE)] public static real_t PowQuartic(real_t value) => value * value * value * value;
    [MethodImpl(INLINE)] public static real_t PowQuintic(real_t value) => value * value * value * value * value;

    #endregion
}

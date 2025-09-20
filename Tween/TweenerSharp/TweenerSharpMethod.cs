namespace TweeningSharp;

public class TweenerSharpMethod : TweenerSharpEasing
{
    public delegate void InterpFunc(real_t interpolation);

    protected InterpFunc interpolationFunc;

    public TweenerSharpMethod(real_t duration, InterpFunc interpolationFunc, Easing.EaseFunc easingFunc) : base(duration, easingFunc)
    {
        this.interpolationFunc = interpolationFunc;
        this.easingFunc = easingFunc;
    }

    protected override void EaseStep()
    {
        var ease = easingFunc(accumulator, 0f, 1f, Duration);
        interpolationFunc(ease);
    }

    #region Delegate Funcs
    public InterpFunc InterpolationFunc 
    {
        get => interpolationFunc;
        set => interpolationFunc = value;
    }
    #endregion

}

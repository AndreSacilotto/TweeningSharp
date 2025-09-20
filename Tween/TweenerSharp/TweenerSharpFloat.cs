namespace TweeningSharp;

public class TweenerSharpFloat : TweenerSharpEasing
{
    public delegate void InterpFunc(real_t t, real_t current);

    protected InterpFunc interpolationFunc;

    private real_t from, to, distance;

    public TweenerSharpFloat(real_t from, real_t to, real_t duration, InterpFunc interpolationFunc, Easing.EaseFunc easingFunc) : base(duration, easingFunc)
    {
        this.interpolationFunc = interpolationFunc;
        Setup(from, to, duration);
    }

    protected override void EaseStep()
    {
        var ease = easingFunc(accumulator, from, distance, Duration);
        interpolationFunc(ease, from + ease * distance);
    }

    public InterpFunc InterpolationFunc
    {
        get => interpolationFunc;
        set => interpolationFunc = value;
    }

    public real_t Change => distance;

    public real_t From
    {
        get => from;
        set { from = value; SetDistance(); }
    }
    public real_t To
    {
        get => to;
        set { to = value; SetDistance(); }
    }

    public void Setup(real_t from, real_t to, real_t duration)
    {
        Duration = duration;
        this.from = from;
        this.to = to;
        SetDistance();
    }
    private void SetDistance() => distance = to - from;

    public void Invert() 
    {
        (to, from) = (from, to);
        SetDistance();
    }

}

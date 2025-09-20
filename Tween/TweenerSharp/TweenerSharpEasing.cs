namespace TweeningSharp;

public abstract class TweenerSharpEasing : TweenerSharpDelay
{
    protected Easing.EaseFunc easingFunc;

    public TweenerSharpEasing(real_t duration, Easing.EaseFunc easingFunc) : base(duration) => this.easingFunc = easingFunc;

    public Easing.EaseFunc EasingFunc
    {
        get => easingFunc;
        set => easingFunc = value;
    }
    public void SetEasingFunc(Easing.EaseEquation easing) => easingFunc = Easing.GetEaseEquation(easing);
}

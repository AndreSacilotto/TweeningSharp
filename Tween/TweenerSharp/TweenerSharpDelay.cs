namespace TweeningSharp;

public class TweenerSharpDelay : IRequireGameLoop<real_t>
{
    public event Action? OnTweenerFinish;

    protected real_t accumulator = 0f;
    protected bool complete = false;

    /// <summary>Total Time of the tweener animation</summary>
    public real_t Duration { get; set; } = 1f;

    /// <summary>Time spent doing the tweener animation</summary>
    public real_t Accumulator { get => accumulator; set => real_t.Max(accumulator, Duration); }

    /// <summary>True if the tweener has completed his animation, false otherwise</summary>
    public bool HasFinish => complete;

    public TweenerSharpDelay(real_t duration) => Duration = duration;

    public void Complete() 
    {
        accumulator = Duration;
        complete = true;
        OnTweenerFinish?.Invoke();
    }

    /// <summary>Reset the tweener to be able to play again</summary>
    public void Reset()
    {
        accumulator = 0f;
        complete = false;
    }

    public void Step(real_t delta)
    {
        if (complete)
            return;

        accumulator += delta;
        EaseStep();

        if (accumulator >= Duration)
            Complete();
    }

    protected virtual void EaseStep() { }

    public virtual void Close() => OnTweenerFinish = null;
}

using System.Numerics;

namespace TweeningSharp;

public class TimerSharp<TNumber>(TNumber delay) : ITween<TNumber>, IRequireGameLoop<TNumber> where TNumber : unmanaged, IFloatingPoint<TNumber>
{
    #region Event

    private Action? _onTimeout;

    /// <summary>Timeout is invoked every time the timer ends or a new loop starts</summary>
    public event Action OnTimeout
    {
        add
        {
            _onTimeout += value;
        }
        remove
        {
            _onTimeout -= value;
            if (_onTimeout == null)
                Stop();
        }
    }

    #endregion

    private int _loops, _loopsLeft;

    private bool _paused = true;
    private bool _finished = false;

    private TNumber _timeAccumulator;

    public bool IsFinished => _paused;
    public bool IsPaused => _paused;
    public TNumber Time => _timeAccumulator;
    public int LoopsLeft => _loopsLeft;

    public int Loops
    {
        get => _loops;
        set
        {
            _loops = value;
            _loopsLeft = Math.Min(_loops, _loopsLeft);
        }
    }

    public TNumber Delay
    {
        get => delay;
        set
        {
            delay = value;
            _timeAccumulator = TNumber.Min(_timeAccumulator, delay);
        }
    }

    public TNumber LoopPercentage => _timeAccumulator / delay;
    public TNumber TotalPercentage => _timeAccumulator / GetCompletationTime();

    public void Step(TNumber delta)
    {
        if (_paused)
            return;
        _timeAccumulator += delta;
        if (_timeAccumulator >= delay)
        {
            if (NextLoop()) 
            {
                _onTimeout?.Invoke();
                var overshot = _timeAccumulator - delay;
                Reset();
                Step(overshot);
            }
            else
                End();
        }
    }
    
    private void End() 
    {
        _finished = true;
        _paused = true;
        _onTimeout?.Invoke();
    }

    private bool NextLoop()
    {
        if (_loopsLeft < 0)
            return true;
        if (_loopsLeft > 0)
        {
            _loopsLeft--;
            return true;
        }
        return false;
    }

    public void Reset()
    {
        _timeAccumulator = TNumber.Zero;
        _loopsLeft = _loops;
    }

    public void Start()
    {
        if (_finished)
            Reset();
        _paused = false;
    }

    public void Pause() => _paused = true;

    public void Stop()
    {
        Pause();
        Reset();
    }

    public void Complete() 
    {
        if (_loops < 0)
            return;
        End();
    }

    public void Close()
    {
        _onTimeout = null;
    }

    public TNumber GetCompletationTime()
    {
        if (_loops < 0)
            return TNumber.NegativeOne;
        return delay * (TNumber.One + TNumber.CreateChecked(_loops));
    }

    public TNumber GetTimeLeft()
    {
        if (_loops < 0)
            return TNumber.NegativeOne;
        return GetCompletationTime() - _timeAccumulator;
    }

}

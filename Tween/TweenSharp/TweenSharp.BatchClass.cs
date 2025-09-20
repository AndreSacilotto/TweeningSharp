using System.Collections;

namespace TweeningSharp;

partial class TweenSharp
{
    internal interface ITweenerBatch : IRequireGameLoop<real_t>, IEnumerable<TweenerSharpDelay>
    {
        int Size { get; }
        TweenerSharpDelay GetLongestTweener();
        real_t GetOvershot();
    }

    internal class TweenerBatchSingle : ITweenerBatch
    {
        private readonly TweenerSharpDelay tweener;
        public TweenerBatchSingle(TweenerSharpDelay tweener) => this.tweener = tweener;

        public int Size => 1;
        public TweenerSharpDelay GetLongestTweener() => tweener;
        public real_t GetOvershot() => tweener.Accumulator - tweener.Duration;
        public void Step(real_t delta) => tweener.Step(delta);

        private IEnumerable<TweenerSharpDelay> EnumerableTween()
        {
            yield return tweener;
        }
        public IEnumerator<TweenerSharpDelay> GetEnumerator() => EnumerableTween().GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => EnumerableTween().GetEnumerator();
    }

    internal class TweenerBatchMultiple : ITweenerBatch
    {
        private readonly TweenerSharpDelay[] tweeners;
        public TweenerBatchMultiple(TweenerSharpDelay[] tweeners)
        {
            this.tweeners = tweeners;
        }

        public int Size => tweeners.Length;
        public TweenerSharpDelay GetLongestTweener()
        {
            var bigger = tweeners[0];
            for (int i = 1; i < tweeners.Length; i++)
                if (tweeners[i].Duration > bigger.Duration)
                    bigger = tweeners[i];
            return bigger;
        }
        public real_t GetOvershot()
        {
            var bigger = GetLongestTweener();
            return bigger.Accumulator - bigger.Duration;
        }
        public void Step(real_t delta)
        {
            for (int i = 0; i < tweeners.Length; i++)
                tweeners[i].Step(delta);
        }

        public IEnumerator<TweenerSharpDelay> GetEnumerator() => ((IEnumerable<TweenerSharpDelay>)tweeners).GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => tweeners.GetEnumerator();
    }

}

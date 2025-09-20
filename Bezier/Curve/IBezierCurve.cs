
using System.Numerics;

namespace TweeningSharp;

internal interface IBezierCurve<T> where T : INumber<T>
{
    T Sample(T t);
}

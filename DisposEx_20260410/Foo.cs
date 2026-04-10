using DisposeEx;

namespace DisposEx_20260410;

internal class Foo
{
    private int _suspendCount;

    //public void SuspendEvents() => _suspendCount++;
    public void ResumeEvents() => _suspendCount--;

    //void FireSomeEvent()
    //{
    //    if (_suspendCount == 0)
    //        Console.WriteLine(">>> == 0");
    //    Console.WriteLine(">>> != 0");
    //}

    //public IDisposable SuspendEvents()
    //{
    //    _suspendCount++;
    //    return new SuspendToken(this);
    //}

    //class SuspendToken(Foo foo) : IDisposable
    //{
    //    public void Dispose()
    //    {
    //        if(foo != null) foo._suspendCount--;
    //        foo = null;
    //    }
    //}

    public IDisposable SuspendEvents()
    {
        _suspendCount++;
        return Disposable.Create(() => _suspendCount--);
    }
}

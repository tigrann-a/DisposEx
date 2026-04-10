namespace DisposeEx;

public class Disposable : IDisposable
{
    public Action _onDispose;

    private Disposable(Action onDispose)
    => _onDispose = onDispose;

    public static Disposable Create(Action onDispose)
    => new Disposable(onDispose);

    public void Dispose()
    {
        _onDispose();
        _onDispose = null;
    }
}

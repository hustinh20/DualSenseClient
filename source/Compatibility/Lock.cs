namespace System.Threading;

/// <summary>
/// Stand-in for the .NET 9 <c>System.Threading.Lock</c> on net6.0, backed by
/// <see cref="Monitor"/>. The compiler lowers <c>lock</c> statements on this type to
/// <see cref="EnterScope"/>, so it has to expose the same shape.
/// </summary>
internal sealed class Lock
{
    private readonly object _sync = new object();

    /// <summary>
    /// Gets whether the current thread holds the lock.
    /// </summary>
    public bool IsHeldByCurrentThread
    {
        get
        {
            return Monitor.IsEntered(_sync);
        }
    }

    /// <summary>
    /// Enters the lock, waiting until it is available.
    /// </summary>
    public void Enter() => Monitor.Enter(_sync);

    /// <summary>
    /// Tries to enter the lock without waiting.
    /// </summary>
    /// <returns>True if the lock was entered.</returns>
    public bool TryEnter() => Monitor.TryEnter(_sync);

    /// <summary>
    /// Tries to enter the lock, waiting up to <paramref name="millisecondsTimeout"/>.
    /// </summary>
    /// <param name="millisecondsTimeout">Maximum wait in milliseconds.</param>
    /// <returns>True if the lock was entered.</returns>
    public bool TryEnter(int millisecondsTimeout) => Monitor.TryEnter(_sync, millisecondsTimeout);

    /// <summary>
    /// Exits the lock.
    /// </summary>
    public void Exit() => Monitor.Exit(_sync);

    /// <summary>
    /// Enters the lock and returns a scope that exits it when disposed.
    /// </summary>
    /// <returns>The scope holding the lock.</returns>
    public Scope EnterScope()
    {
        Monitor.Enter(_sync);
        return new Scope(this);
    }

    /// <summary>
    /// Holds a <see cref="Lock"/> until disposed.
    /// </summary>
    public ref struct Scope
    {
        private readonly Lock _owner;

        /// <summary>
        /// Initializes a scope for an entered lock.
        /// </summary>
        /// <param name="owner">The entered lock.</param>
        internal Scope(Lock owner)
        {
            _owner = owner;
        }

        /// <summary>
        /// Exits the lock.
        /// </summary>
        public void Dispose() => _owner.Exit();
    }
}

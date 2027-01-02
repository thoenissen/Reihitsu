namespace Reihitsu.Formatter.Pipeline;

/// <summary>
/// The scope of an observer that <see cref="FormattingPipeline.ObserveContexts"/> opens; disposing it restores the observer
/// that was open before
/// </summary>
internal sealed class FormattingContextObserverScope : IDisposable
{
    #region Fields

    /// <summary>
    /// Restores the observer that was open before the scope
    /// </summary>
    private readonly Action _restore;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="restore">Restores the observer that was open before the scope</param>
    public FormattingContextObserverScope(Action restore)
    {
        _restore = restore;
    }

    #endregion // Constructor

    #region IDisposable

    /// <inheritdoc/>
    public void Dispose()
    {
        _restore();
    }

    #endregion // IDisposable
}
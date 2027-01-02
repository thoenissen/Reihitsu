using System.Runtime.ExceptionServices;
using System.Threading;

namespace Reihitsu.Formatter.Test.Helpers;

/// <summary>
/// Runs work that recurses deeply. How large the stack of a test thread is depends on the platform, so the work runs on a
/// thread with a stack of its own
/// </summary>
public static class LargeStackThread
{
    #region Constants

    /// <summary>
    /// The stack size of the thread, far larger than the nesting depth of any test needs
    /// </summary>
    private const int StackSize = 64 * 1024 * 1024;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Runs the work on a new thread with a stack of <see cref="StackSize"/> and waits for it. An exception of the work reaches
    /// the caller. The large stack covers only what the work runs on that thread itself, not what it hands to other threads
    /// </summary>
    /// <typeparam name="TResult">Type of the result</typeparam>
    /// <param name="work">The work</param>
    /// <returns>The result of the work</returns>
    public static TResult Run<TResult>(Func<TResult> work)
    {
        TResult result = default;
        ExceptionDispatchInfo workException = null;

        var thread = new Thread(() =>
                                {
                                    try
                                    {
                                        result = work();
                                    }
                                    catch (Exception exception)
                                    {
                                        workException = ExceptionDispatchInfo.Capture(exception);
                                    }
                                },
                                StackSize);

        thread.Start();
        thread.Join();
        workException?.Throw();

        return result;
    }

    #endregion // Methods
}
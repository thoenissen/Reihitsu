using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Tooling.Test.Helpers;

/// <summary>
/// Starts a script and reads its standard output only as far as a test asks for, then closes it while the script still runs
/// </summary>
internal sealed class ScriptOutputReader : IDisposable
{
    #region Fields

    /// <summary>
    /// The longest time the lines a test asks for may take, far above the time a script needs for them
    /// </summary>
    private static readonly TimeSpan _patience = TimeSpan.FromSeconds(40);

    /// <summary>
    /// The script
    /// </summary>
    private readonly Process _process;

    /// <summary>
    /// Reads standard error to its end, so the script never waits for a reader of it
    /// </summary>
    private readonly Task<string> _error;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="ScriptOutputReader"/> class and starts the script
    /// </summary>
    /// <param name="startInfo">How to start the script, with both streams redirected</param>
    internal ScriptOutputReader(ProcessStartInfo startInfo)
    {
        _process = new Process
                   {
                       StartInfo = startInfo
                   };
        _process.Start();
        _error = _process.StandardError.ReadToEndAsync();
        Exit = _process.WaitForExitAsync();
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// Completes when the script has ended
    /// </summary>
    internal Task Exit { get; }

    /// <summary>
    /// Exit code of the script, once it has ended
    /// </summary>
    internal int ExitCode => _process.ExitCode;

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Reads lines from standard output, and fails the test when they take too long or the output ends before
    /// </summary>
    /// <param name="count">Number of lines</param>
    /// <param name="cancellationToken">Token that cancels waiting</param>
    /// <returns>A task representing the asynchronous operation</returns>
    internal async Task ReadLinesAsync(int count, CancellationToken cancellationToken)
    {
        for (var index = 0; index < count; index++)
        {
            var line = await _process.StandardOutput.ReadLineAsync(CancellationToken.None)
                                                    .AsTask()
                                                    .WaitAsync(_patience, cancellationToken);

            if (line == null)
            {
                Assert.Fail($"The output ended after {index} of {count} lines: {await _error.WaitAsync(_patience, cancellationToken)}");
            }
        }
    }

    /// <summary>
    /// Closes standard output, so the next write of the script to it fails
    /// </summary>
    internal void Close()
    {
        _process.StandardOutput.Dispose();
    }

    #endregion // Methods

    #region IDisposable

    /// <inheritdoc/>
    public void Dispose()
    {
        _process.Dispose();
    }

    #endregion // IDisposable
}
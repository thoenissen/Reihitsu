using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for <see cref="StackLimitedScriptRunner"/>: the tests that run a script under several stack sizes pass without a
/// limit too, so only this class notices when the limit no longer reaches the script
/// </summary>
[TestClass]
public sealed class StackLimitedScriptRunnerTests
{
    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that a script sees the requested stack limit and receives its arguments unchanged
    /// </summary>
    /// <param name="stackKilobytes">Stack size in kilobytes</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(1024)]
    [DataRow(2048)]
    public async Task ScriptSeesTheRequestedStackLimitAndItsArguments(int stackKilobytes)
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var directory = new TemporaryDirectoryFixture())
        {
            directory.CreateFile("probe.sh", "ulimit -s\nprintf '%s\\n' \"$@\"\n");

            // Act
            var (exitCode, output, error) = await StackLimitedScriptRunner.RunAsync(bash,
                                                                                    stackKilobytes,
                                                                                    System.IO.Path.Combine(directory.Path, "probe.sh"),
                                                                                    ["first", "second argument"],
                                                                                    TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(0, exitCode, error);
            Assert.AreEqual($"{stackKilobytes}\nfirst\nsecond argument\n", output);
        }
    }

    #endregion // Methods
}
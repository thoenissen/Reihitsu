using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests that <see cref="TriviaFreeCommand"/> measures a file with two adjacent range operators, a spread of a range in a
/// collection expression, as valid output: neither the formatted written file nor the formatted trivia-free form reads the two
/// operators as one, and the file passes
/// </summary>
[TestClass]
public sealed class TriviaFreeCommandRangeOperatorTests
{
    #region Constants

    /// <summary>
    /// An extension that lets a range be spread, so the files below compile
    /// </summary>
    private const string RangeEnumeratorSource = "using System.Collections.Generic;\n\ninternal static class RangeExtensions\n{\n    public static IEnumerator<int> GetEnumerator(this System.Range range)\n    {\n        yield break;\n    }\n}\n";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that a spread of a range written next to its range operator, in a collection expression, is measured as valid
    /// output and passes, under LF and CRLF: the spread of a range with an end operand, the spread of a range without operands,
    /// the same nested one collection expression deeper, and with a comment between the two operators that the measurement
    /// removes first
    /// </summary>
    /// <param name="expression">The collection expression</param>
    /// <param name="lineEnding">Line ending of the written file</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("[.. ..5]", "\n")]
    [DataRow("[.. ..5]", "\r\n")]
    [DataRow("[.. ..]", "\n")]
    [DataRow("[.. ..]", "\r\n")]
    [DataRow("[[.. ..5]]", "\n")]
    [DataRow("[[.. ..5]]", "\r\n")]
    [DataRow("[.. /* c */ ..5]", "\n")]
    [DataRow("[.. /* c */ ..5]", "\r\n")]
    public async Task ExecuteAsyncMeasuresASpreadOfARangeAsValidOutput(string expression, string lineEnding)
    {
        // Arrange
        var type = expression.StartsWith("[[", StringComparison.Ordinal) ? "int[][]" : "int[]";
        var source = $"internal class C\n{{\n    internal void M()\n    {{\n        {type} b = {expression};\n    }}\n}}\n";

        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("Double.cs", source.Replace("\n", lineEnding, StringComparison.Ordinal));
            fixture.CreateFile("Ext.cs", RangeEnumeratorSource.Replace("\n", lineEnding, StringComparison.Ordinal));

            // Act
            var (exitCode, output, error) = await RunAsync([fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains("measured: 2", output);
            Assert.Contains("invalid output: 0", output);
            Assert.DoesNotContain("Double.cs", output);
            Assert.Contains("passed: 2 / 2", output);
        }
    }

    /// <summary>
    /// Runs the command and captures its exit code and both streams
    /// </summary>
    /// <param name="arguments">Command arguments</param>
    /// <returns>The exit code, the standard output, and the standard error</returns>
    private async Task<(int ExitCode, string Output, string Error)> RunAsync(string[] arguments)
    {
        var output = new StringWriter();
        var error = new StringWriter();
        var exitCode = await TriviaFreeCommand.ExecuteAsync(arguments, output, error, TestContext.CancellationToken);

        return (exitCode, output.ToString(), error.ToString());
    }

    #endregion // Methods
}
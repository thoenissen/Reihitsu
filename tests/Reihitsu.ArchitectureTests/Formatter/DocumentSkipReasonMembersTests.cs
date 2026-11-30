using System;
using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Data.Enumerations;

namespace Reihitsu.ArchitectureTests.Formatter;

/// <summary>
/// Pins the members of <see cref="DocumentSkipReason"/>, so a reason added later names the callers that map each reason
/// </summary>
[TestClass]
public sealed class DocumentSkipReasonMembersTests
{
    #region Methods

    /// <summary>
    /// Verifies that the members of <see cref="DocumentSkipReason"/> and their values are still the ones every caller that
    /// maps a reason lists. Those callers switch over the reason with their own message text and throw on a value they do
    /// not list, so a reason added later fails at run time in each of them; this test fails first and names them.
    /// </summary>
    [TestMethod]
    public void DocumentSkipReasonMembersAreTheOnesEveryCallerLists()
    {
        // Arrange
        string[] expected = [
                                "None = 0",
                                "SyntaxErrors = 1",
                                "Generated = 2",
                                "HiddenCode = 3"
                            ];

        // Act
        var actual = Enum.GetValues<DocumentSkipReason>()
                         .Select(value => $"{value} = {(int)value}")
                         .ToArray();

        // Assert
        Assert.AreSequenceEqual(expected,
                                actual,
                                $"""
                                 The members of DocumentSkipReason changed: [{string.Join(", ", actual)}].
                                 Each caller that maps a reason has to handle the change with its own text, in place of the throwing default:
                                 FormatCommandHandler.GetSkipResult (src/Reihitsu.Cli/FormatCommandHandler.cs),
                                 PipelineTraceCommand.GetInvalidTraceExitCode (src/Reihitsu.Cli/Diagnostics/PipelineTraceCommand.cs), and
                                 PlaygroundFormatter.Format (src/Reihitsu.Playground/PlaygroundFormatter.cs), together with the Playground page
                                 that shows its result. Review ReihitsuFormatterHelpers.GetDocumentSkipReason, which owns the order, and the specs
                                 that state it (FMT-PIPE-005, FMT-PIPE-006, FMT-PIPE-033, CLI-007, CLI-008, CLI-021, PLAY-009); then update the
                                 expected members of this test.
                                 """);
    }

    #endregion // Methods
}
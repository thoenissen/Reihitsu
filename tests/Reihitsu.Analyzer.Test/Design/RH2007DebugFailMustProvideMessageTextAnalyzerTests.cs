using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Design;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Design;

/// <summary>
/// Test methods for <see cref="RH2007DebugFailMustProvideMessageTextAnalyzer"/>
/// </summary>
[TestClass]
public class RH2007DebugFailMustProvideMessageTextAnalyzerTests : AnalyzerTestsBase<RH2007DebugFailMustProvideMessageTextAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifying that Debug.Fail calls with null or whitespace message text trigger diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2007-001")]
    [Requirement("RH2007-002")]
    [Requirement("RH2007-003")]
    [Requirement("RH2007-004")]
    public async Task VerifyDiagnostics()
    {
        const string testData = """
                                using System.Diagnostics;
                                using static System.Diagnostics.Debug;

                                namespace Reihitsu.Analyzer.Test.Design.Resources;

                                internal static class Sample
                                {
                                    internal static void Verify()
                                    {
                                        {|#0:Debug.Fail(null)|};
                                        {|#1:Fail("")|};
                                        {|#2:Debug.Fail("   ", "detail")|};

                                        Debug.Fail("Do not get here.");
                                        Fail("Do not get here.");
                                        Debug.Fail("Do not get here.", "detail");
                                        CustomDebug.Fail(null);
                                    }

                                    private static class CustomDebug
                                    {
                                        public static void Fail(string message)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2007DebugFailMustProvideMessageTextAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies that the message parameter is analyzed when named arguments are in reverse source order
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2007-001")]
    public async Task VerifyReorderedNamedMessageArgumentIsAnalyzed()
    {
        const string testData = """
                                using System.Diagnostics;

                                internal static class Sample
                                {
                                    internal static void Verify()
                                    {
                                        {|#0:Debug.Fail(detailMessage: "detail", message: "")|};
                                        Debug.Fail(detailMessage: "detail", message: "Do not get here.");
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2007DebugFailMustProvideMessageTextAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that every form of a compile-time constant without text is reported, and that text and values not
    /// known at compile time are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-001")]
    [Requirement("RH2007-001")]
    public async Task VerifyEveryFormOfConstantWithoutTextIsReported()
    {
        const string testData = """
                                using System.Diagnostics;

                                class C
                                {
                                    const string Empty = "";

                                    string Describe() => "described";

                                    void M(string message, int value)
                                    {
                                        {|#0:Debug.Fail(null)|};
                                        {|#1:Debug.Fail(default)|};
                                        {|#2:Debug.Fail((string)null)|};
                                        {|#3:Debug.Fail("")|};
                                        {|#4:Debug.Fail(" \t\n")|};
                                        {|#5:Debug.Fail(" ")|};
                                        {|#6:Debug.Fail(Empty)|};
                                        {|#7:Debug.Fail("" + " ")|};
                                        {|#8:Debug.Fail($"")|};
                                        {|#9:Debug.Fail($"{Empty}")|};
                                        Debug.Fail("Unreachable branch.");
                                        Debug.Fail(message);
                                        Debug.Fail(Describe());
                                        Debug.Fail($"Value {value}");
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2007DebugFailMustProvideMessageTextAnalyzer.DiagnosticId, MessageFormat, 10));
    }

    /// <summary>
    /// Verifying the spec example of failures with and without message text, called directly, through
    /// <see langword="using"/> <see langword="static"/>, and with named arguments
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2007-001")]
    [Requirement("RH2007-004")]
    public async Task VerifyFailuresWithoutMessageTextAreReported()
    {
        const string testData = """
                                using System.Diagnostics;
                                using static System.Diagnostics.Debug;

                                class C
                                {
                                    void M()
                                    {
                                        {|#0:Debug.Fail(null)|};
                                        {|#1:Fail("")|};
                                        {|#2:Debug.Fail(detailMessage: "Detail", message: "")|};
                                        Debug.Fail("Unreachable branch.");
                                        Fail("Unreachable branch.");
                                        Debug.Fail(detailMessage: "Detail", message: "Unreachable branch.");
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2007DebugFailMustProvideMessageTextAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifying that only the message argument decides, whatever the detail message holds
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2007-002")]
    public async Task VerifyOnlyMessageArgumentIsChecked()
    {
        const string testData = """
                                using System.Diagnostics;

                                class C
                                {
                                    void M()
                                    {
                                        Debug.Fail("Unreachable branch.", "");
                                        Debug.Fail("Unreachable branch.", null);
                                        {|#0:Debug.Fail("   ", "Detail")|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2007DebugFailMustProvideMessageTextAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that methods named <c>Fail</c> on other types are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2007-003")]
    public async Task VerifyFailMethodsOfOtherTypesAreNotReported()
    {
        const string testData = """
                                using System.Diagnostics;

                                class C
                                {
                                    void M()
                                    {
                                        Trace.Fail("");
                                        Check.Fail(null);
                                    }

                                    static class Check
                                    {
                                        public static void Fail(string message)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that the diagnostic covers the whole invocation when the call spans several lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2007-004")]
    public async Task VerifyDiagnosticCoversWholeMultiLineInvocation()
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        {|#0:System.Diagnostics.Debug.Fail(
                                            "",
                                            "Detail")|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2007DebugFailMustProvideMessageTextAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying the specification example of <see cref="string.Empty"/> as the message, and that it is reported however
    /// the type is written, inside parentheses, behind the null-forgiving operator, as a named argument, and in the
    /// overload with a detail message, but not as the detail message
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-002")]
    [Requirement("RH2007-001")]
    public async Task VerifyStringEmptyMessageIsReportedHoweverWritten()
    {
        const string testData = """
                                using System;
                                using System.Diagnostics;
                                using static System.String;

                                class C
                                {
                                    void M()
                                    {
                                        {|#0:Debug.Fail(string.Empty)|};
                                        {|#1:Debug.Fail(String.Empty)|};
                                        {|#2:Debug.Fail(global::System.String.Empty)|};
                                        {|#3:Debug.Fail(Empty)|};
                                        {|#4:Debug.Fail((string.Empty)!)|};
                                        {|#5:Debug.Fail(detailMessage: "Detail", message: string.Empty)|};
                                        {|#6:Debug.Fail(string.Empty, "Detail")|};
                                        Debug.Fail("Unreachable branch.", string.Empty);
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2007DebugFailMustProvideMessageTextAnalyzer.DiagnosticId, MessageFormat, 7));
    }

    /// <summary>
    /// Verifying that a field named <c>Empty</c> of another type and a value computed from <see cref="string.Empty"/> are
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-002")]
    public async Task VerifyOtherFieldsAndValuesDerivedFromStringEmptyAreNotReported()
    {
        const string testData = """
                                using System.Diagnostics;

                                static class Strings
                                {
                                    public static readonly string Empty = "";
                                }

                                class C
                                {
                                    void M()
                                    {
                                        Debug.Fail(Strings.Empty);
                                        Debug.Fail(string.Empty.Trim());
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying the specification example of conditionals for <c>Debug.Fail</c>, and that conditional
    /// and <see langword="switch"/> expressions without text on every path are reported, while those with a path that
    /// may have text or without a value on any path are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-003")]
    [Requirement("RH2007-001")]
    public async Task VerifyConditionalsWithoutTextAreReported()
    {
        const string testData = """
                                using System;
                                using System.Diagnostics;

                                class C
                                {
                                    void M(bool flag, int value, string message)
                                    {
                                        {|#0:Debug.Fail(flag ? " " : "")|};
                                        {|#1:Debug.Fail(flag ? string.Empty : null)|};
                                        {|#2:Debug.Fail((flag ? "" : default)!)|};
                                        {|#3:Debug.Fail(flag ? "" : throw new InvalidOperationException())|};
                                        {|#4:Debug.Fail(value switch { 1 => "", 2 when flag => string.Empty, _ => throw new InvalidOperationException() })|};
                                        {|#5:Debug.Fail(flag ? "" : value switch { _ => null })|};
                                        Debug.Fail(flag ? "" : "Unreachable branch.");
                                        Debug.Fail(flag ? "" : message);
                                        Debug.Fail(value switch { 1 => "", _ => "Unreachable branch." });
                                        Debug.Fail(value switch { _ => throw new InvalidOperationException() });
                                        Debug.Fail(flag ? throw new InvalidOperationException() : throw new ArgumentException());
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2007DebugFailMustProvideMessageTextAnalyzer.DiagnosticId, MessageFormat, 6));
    }

    /// <summary>
    /// Verifying that a conditional expression whose branch is a <see langword="switch"/> expression none of whose arms
    /// produces a value is not reported: that branch is a value the rule cannot know, as it is when it is the whole
    /// message
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-003")]
    public async Task VerifyConditionalWithBranchThatNeverProducesAValueIsNotReported()
    {
        const string testData = """
                                using System;
                                using System.Diagnostics;

                                class C
                                {
                                    void M(bool flag, int value)
                                    {
                                        Debug.Fail(flag ? (value switch { _ => throw new InvalidOperationException() }) : null);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a nested conditional expression with one <see langword="throw"/> branch is judged by its other
    /// branch: when that has no text, the message is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-003")]
    [Requirement("SHARED-DIAG-005")]
    public async Task VerifyNestedConditionalWithThrowBranchAndBranchWithoutTextIsReported()
    {
        const string testData = """
                                using System;
                                using System.Diagnostics;

                                class C
                                {
                                    void M(bool flag, bool other)
                                    {
                                        {|#0:Debug.Fail(flag ? (other ? throw new InvalidOperationException() : null) : "")|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2007DebugFailMustProvideMessageTextAnalyzer.DiagnosticId, MessageFormat));
    }

    #endregion // Tests
}
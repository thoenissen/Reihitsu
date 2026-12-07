using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Design;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Design;

/// <summary>
/// Test methods for <see cref="RH2006DebugAssertMustProvideMessageTextAnalyzer"/>
/// </summary>
[TestClass]
public class RH2006DebugAssertMustProvideMessageTextAnalyzerTests : AnalyzerTestsBase<RH2006DebugAssertMustProvideMessageTextAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifying that Debug.Assert calls without message text trigger diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2006-001")]
    [Requirement("RH2006-003")]
    [Requirement("RH2006-004")]
    public async Task VerifyDiagnostics()
    {
        const string testData = """
                                using System.Diagnostics;
                                using static System.Diagnostics.Debug;

                                namespace Reihitsu.Analyzer.Test.Design.Resources;

                                internal static class Sample
                                {
                                    internal static void Verify(object value)
                                    {
                                        {|#0:Debug.Assert(value != null)|};
                                        {|#1:Assert(value != null)|};

                                        Debug.Assert(value != null, "Value must not be null.");
                                        Assert(value != null, "Value must not be null.");
                                        CustomDebug.Assert(value != null);
                                    }

                                    private static class CustomDebug
                                    {
                                        public static void Assert(bool condition)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2006DebugAssertMustProvideMessageTextAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying that constant messages without text trigger diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-001")]
    [Requirement("RH2006-001")]
    public async Task VerifyNullEmptyAndWhitespaceMessagesTriggerDiagnostics()
    {
        const string testData = """
                                using System.Diagnostics;

                                namespace Reihitsu.Analyzer.Test.Design.Resources;

                                internal static class Sample
                                {
                                    internal static void Verify(bool condition)
                                    {
                                        {|#0:Debug.Assert(condition, null)|};
                                        {|#1:Debug.Assert(condition, "")|};
                                        {|#2:Debug.Assert(condition, "  \t")|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2006DebugAssertMustProvideMessageTextAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifying that named arguments are associated with the message parameter rather than their source order
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2006-001")]
    public async Task VerifyReversedNamedArgumentsUseMessageParameter()
    {
        const string testData = """
                                using System.Diagnostics;

                                namespace Reihitsu.Analyzer.Test.Design.Resources;

                                internal static class Sample
                                {
                                    internal static void Verify()
                                    {
                                        {|#0:Debug.Assert(message: "", condition: true)|};
                                        Debug.Assert(message: "Condition must hold.", condition: true);
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2006DebugAssertMustProvideMessageTextAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that descriptive and nonconstant messages do not trigger diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-001")]
    [Requirement("RH2006-001")]
    public async Task VerifyNonemptyAndNonconstantMessagesDoNotTriggerDiagnostics()
    {
        const string testData = """
                                using System.Diagnostics;

                                namespace Reihitsu.Analyzer.Test.Design.Resources;

                                internal static class Sample
                                {
                                    internal static void Verify(bool condition, string message)
                                    {
                                        Debug.Assert(condition, "Condition must hold.");
                                        Debug.Assert(condition, message);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that every form of a compile-time constant without text is reported, and that text and values not
    /// known at compile time are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-001")]
    [Requirement("RH2006-001")]
    public async Task VerifyEveryFormOfConstantWithoutTextIsReported()
    {
        const string testData = """
                                using System.Diagnostics;

                                class C
                                {
                                    const string Empty = "";

                                    string Describe() => "described";

                                    void M(bool condition, string message, int value)
                                    {
                                        const string localEmpty = " ";

                                        {|#0:Debug.Assert(condition, null)|};
                                        {|#1:Debug.Assert(condition, default)|};
                                        {|#2:Debug.Assert(condition, (string)null)|};
                                        {|#3:Debug.Assert(condition, "")|};
                                        {|#4:Debug.Assert(condition, " \t\n")|};
                                        {|#5:Debug.Assert(condition, " ")|};
                                        {|#6:Debug.Assert(condition, Empty)|};
                                        {|#7:Debug.Assert(condition, localEmpty)|};
                                        {|#8:Debug.Assert(condition, "" + " ")|};
                                        {|#9:Debug.Assert(condition, $"")|};
                                        {|#10:Debug.Assert(condition, $"{Empty}")|};
                                        Debug.Assert(condition, "Condition must hold.");
                                        Debug.Assert(condition, message);
                                        Debug.Assert(condition, Describe());
                                        Debug.Assert(condition, $"Value {value}");
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2006DebugAssertMustProvideMessageTextAnalyzer.DiagnosticId, MessageFormat, 11));
    }

    /// <summary>
    /// Verifying the spec example of assertions with and without message text, called directly, through
    /// <see langword="using"/> <see langword="static"/>, and with named arguments
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2006-001")]
    [Requirement("RH2006-004")]
    public async Task VerifyAssertionsWithoutMessageTextAreReported()
    {
        const string testData = """
                                using System.Diagnostics;
                                using static System.Diagnostics.Debug;

                                class C
                                {
                                    void M(bool condition)
                                    {
                                        {|#0:Debug.Assert(condition)|};
                                        {|#1:Assert(condition)|};
                                        {|#2:Debug.Assert(condition, "")|};
                                        {|#3:Debug.Assert(message: "", condition: condition)|};
                                        Debug.Assert(condition, "Condition must hold.");
                                        Assert(condition, "Condition must hold.");
                                        Debug.Assert(message: "Condition must hold.", condition: condition);
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2006DebugAssertMustProvideMessageTextAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifying that only the message argument decides, whatever the detail message holds
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2006-002")]
    public async Task VerifyOnlyMessageArgumentIsChecked()
    {
        const string testData = """
                                using System.Diagnostics;

                                class C
                                {
                                    void M(bool condition)
                                    {
                                        Debug.Assert(condition, "Condition must hold.", "");
                                        Debug.Assert(condition, "Condition must hold.", null);
                                        {|#0:Debug.Assert(condition, "", "Detail")|};
                                        {|#1:Debug.Assert(condition, "", "Detail {0}", 1)|};
                                        {|#2:Debug.Assert(condition, detailMessage: "Detail", message: null)|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2006DebugAssertMustProvideMessageTextAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifying that methods named <c>Assert</c> on other types are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2006-003")]
    public async Task VerifyAssertMethodsOfOtherTypesAreNotReported()
    {
        const string testData = """
                                using System.Diagnostics;

                                class C
                                {
                                    void M(bool condition)
                                    {
                                        Trace.Assert(condition);
                                        Trace.Assert(condition, "");
                                        Check.Assert(condition);
                                    }

                                    static class Check
                                    {
                                        public static void Assert(bool condition)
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
    [Requirement("RH2006-004")]
    public async Task VerifyDiagnosticCoversWholeMultiLineInvocation()
    {
        const string testData = """
                                using System.Diagnostics;

                                class C
                                {
                                    void M(bool condition)
                                    {
                                        {|#0:System.Diagnostics.Debug.Assert(
                                            condition,
                                            "")|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2006DebugAssertMustProvideMessageTextAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying the specification example of <see cref="string.Empty"/> as the message: it is reported however the type
    /// is written and inside parentheses
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-002")]
    [Requirement("RH2006-001")]
    public async Task VerifySpecExampleOfStringEmptyMessageIsReported()
    {
        const string testData = """
                                using System;
                                using System.Diagnostics;

                                class C
                                {
                                    void M(bool condition)
                                    {
                                        {|#0:Debug.Assert(condition, string.Empty)|};
                                        {|#1:Debug.Assert(condition, String.Empty)|};
                                        {|#2:Debug.Assert(condition, (string.Empty))|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2006DebugAssertMustProvideMessageTextAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifying that <see cref="string.Empty"/> is reported when written with its namespace, with the global alias,
    /// through <see langword="using"/> <see langword="static"/>, and behind the null-forgiving operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-002")]
    [Requirement("RH2006-001")]
    public async Task VerifyStringEmptyMessageIsReportedHoweverWritten()
    {
        const string testData = """
                                using System.Diagnostics;
                                using static System.String;

                                class C
                                {
                                    void M(bool condition)
                                    {
                                        {|#0:Debug.Assert(condition, System.String.Empty)|};
                                        {|#1:Debug.Assert(condition, global::System.String.Empty)|};
                                        {|#2:Debug.Assert(condition, Empty)|};
                                        {|#3:Debug.Assert(condition, string.Empty!)|};
                                        {|#4:Debug.Assert(condition, (string.Empty)!)|};
                                        {|#5:Debug.Assert(condition, ((string.Empty)))|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2006DebugAssertMustProvideMessageTextAnalyzer.DiagnosticId, MessageFormat, 6));
    }

    /// <summary>
    /// Verifying that <see cref="string.Empty"/> is reported as a named message argument and in the overloads with a
    /// detail message, and that it is not reported as the detail message
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-002")]
    [Requirement("RH2006-001")]
    [Requirement("RH2006-002")]
    public async Task VerifyStringEmptyIsJudgedOnlyAsTheMessageArgument()
    {
        const string testData = """
                                using System.Diagnostics;

                                class C
                                {
                                    void M(bool condition, int value)
                                    {
                                        {|#0:Debug.Assert(condition, message: string.Empty)|};
                                        {|#1:Debug.Assert(detailMessage: "Detail", message: string.Empty, condition: condition)|};
                                        {|#2:Debug.Assert(condition, string.Empty, "Detail")|};
                                        {|#3:Debug.Assert(condition, string.Empty, "Detail {0}", value)|};
                                        Debug.Assert(condition, "Condition must hold.", string.Empty);
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2006DebugAssertMustProvideMessageTextAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifying that a field named <c>Empty</c> of another type, a value computed from <see cref="string.Empty"/>, and
    /// the name of the field are not <see cref="string.Empty"/> and are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-002")]
    [Requirement("SHARED-DEBUG-001")]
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
                                    void M(bool condition)
                                    {
                                        Debug.Assert(condition, Strings.Empty);
                                        Debug.Assert(condition, string.Empty.Trim());
                                        Debug.Assert(condition, nameof(string.Empty));
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying the specification example of conditional and <see langword="switch"/> expressions: one without text on
    /// every path is reported, one with a path that may have text is not, and one none of whose paths produces a value
    /// is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-003")]
    [Requirement("RH2006-001")]
    public async Task VerifySpecExampleOfConditionalsWithoutTextIsReported()
    {
        const string testData = """
                                using System;
                                using System.Diagnostics;

                                class C
                                {
                                    void M(bool condition, bool flag, int value, string message)
                                    {
                                        {|#0:Debug.Assert(condition, flag ? "" : "")|};
                                        {|#1:Debug.Assert(condition, flag ? "" : null)|};
                                        {|#2:Debug.Assert(condition, flag ? " " : string.Empty)|};
                                        {|#3:Debug.Assert(condition, flag ? "" : (value > 0 ? null : string.Empty))|};
                                        {|#4:Debug.Assert(condition, flag ? "" : throw new InvalidOperationException())|};
                                        {|#5:Debug.Assert(condition, value switch { 1 => "", _ => null })|};
                                        Debug.Assert(condition, flag ? "" : "Condition must hold.");
                                        Debug.Assert(condition, flag ? "" : message);
                                        Debug.Assert(condition, value switch { 1 => "", _ => "Condition must hold." });
                                        Debug.Assert(condition, value switch { _ => throw new InvalidOperationException() });
                                        Debug.Assert(condition, flag ? throw new InvalidOperationException() : throw new ArgumentException());
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2006DebugAssertMustProvideMessageTextAnalyzer.DiagnosticId, MessageFormat, 6));
    }

    /// <summary>
    /// Verifying that a conditional without text on every path is reported with <see langword="default"/>, a cast of
    /// <see langword="null"/>, and a constant interpolated string as branches, inside parentheses, and behind the
    /// null-forgiving operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-003")]
    [Requirement("RH2006-001")]
    public async Task VerifyConditionalWithoutTextIsReportedInEveryForm()
    {
        const string testData = """
                                using System.Diagnostics;

                                class C
                                {
                                    const string Empty = "";

                                    void M(bool condition, bool flag)
                                    {
                                        {|#0:Debug.Assert(condition, flag ? "" : default)|};
                                        {|#1:Debug.Assert(condition, flag ? (string)null : "")|};
                                        {|#2:Debug.Assert(condition, flag ? $"" : Empty)|};
                                        {|#3:Debug.Assert(condition, (flag ? "" : null))|};
                                        {|#4:Debug.Assert(condition, (flag ? "" : null)!)|};
                                        {|#5:Debug.Assert(condition, flag ? ("") : (string.Empty)!)|};
                                        {|#6:Debug.Assert(condition, message: flag ? "" : null)|};
                                        {|#7:Debug.Assert(condition, flag ? "" : null, "Detail")|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2006DebugAssertMustProvideMessageTextAnalyzer.DiagnosticId, MessageFormat, 8));
    }

    /// <summary>
    /// Verifying that a <see langword="switch"/> expression without text on every arm is reported with
    /// <see cref="string.Empty"/>, a guarded arm, a <see langword="throw"/> arm, and a nested conditional or
    /// <see langword="switch"/>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-003")]
    [Requirement("RH2006-001")]
    public async Task VerifySwitchExpressionWithoutTextIsReportedInEveryForm()
    {
        const string testData = """
                                using System;
                                using System.Diagnostics;

                                class C
                                {
                                    void M(bool condition, bool flag, int value)
                                    {
                                        {|#0:Debug.Assert(condition, value switch { 1 => "", 2 when flag => string.Empty, _ => throw new InvalidOperationException() })|};
                                        {|#1:Debug.Assert(condition, value switch { 1 => flag ? "" : null, _ => " " })|};
                                        {|#2:Debug.Assert(condition, flag ? "" : value switch { _ => null })|};
                                        {|#3:Debug.Assert(condition, value switch { 1 => value switch { 2 => "", _ => null }, _ => "" })|};
                                        {|#4:Debug.Assert(condition, (value switch { _ => string.Empty })!)|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2006DebugAssertMustProvideMessageTextAnalyzer.DiagnosticId, MessageFormat, 5));
    }

    /// <summary>
    /// Verifying that a conditional or <see langword="switch"/> expression with one path that may have text is not
    /// reported, also when that path is nested or follows a <see langword="throw"/> branch
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-003")]
    public async Task VerifyConditionalWithOnePathWithTextIsNotReported()
    {
        const string testData = """
                                using System;
                                using System.Diagnostics;

                                class C
                                {
                                    string Describe() => "described";

                                    void M(bool condition, bool flag, int value, string message)
                                    {
                                        Debug.Assert(condition, flag ? string.Empty : Describe());
                                        Debug.Assert(condition, flag ? "" : (value > 0 ? null : "Condition must hold."));
                                        Debug.Assert(condition, flag ? throw new InvalidOperationException() : message);
                                        Debug.Assert(condition, value switch { 1 => "", 2 => message, _ => throw new InvalidOperationException() });
                                        Debug.Assert(condition, value switch { 1 => flag ? "" : message, _ => null });
                                        Debug.Assert(condition, flag ? "" : message ?? "");
                                        Debug.Assert(condition, flag ? "" : $"Value {value}");
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a conditional or <see langword="switch"/> expression none of whose paths produces a value is not
    /// reported, also inside parentheses
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-003")]
    public async Task VerifyConditionalWithoutValueOnAnyPathIsNotReported()
    {
        const string testData = """
                                using System;
                                using System.Diagnostics;

                                class C
                                {
                                    void M(bool condition, bool flag, int value)
                                    {
                                        Debug.Assert(condition, value switch { _ => throw new InvalidOperationException() });
                                        Debug.Assert(condition, value switch { 1 => throw new ArgumentException(), _ => throw new InvalidOperationException() });
                                        Debug.Assert(condition, flag ? throw new InvalidOperationException() : throw new ArgumentException());
                                        Debug.Assert(condition, (flag ? throw new InvalidOperationException() : throw new ArgumentException()));
                                    }
                                }
                                """;

        await Verify(testData);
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
                                    void M(bool condition, bool flag, int value)
                                    {
                                        Debug.Assert(condition, flag ? (value switch { _ => throw new InvalidOperationException() }) : "");
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a <see langword="switch"/> expression whose arm is a <see langword="switch"/> expression none of
    /// whose arms produces a value is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-003")]
    public async Task VerifySwitchWithArmThatIsSwitchWithoutValueIsNotReported()
    {
        const string testData = """
                                using System;
                                using System.Diagnostics;

                                class C
                                {
                                    void M(bool condition, int value)
                                    {
                                        Debug.Assert(condition, value switch { 1 => "", _ => (value switch { _ => throw new InvalidOperationException() }) });
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a <see langword="switch"/> expression whose arm is a conditional expression both of whose branches
    /// are <see langword="throw"/> expressions is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-003")]
    public async Task VerifySwitchWithArmThatIsConditionalWithoutValueIsNotReported()
    {
        const string testData = """
                                using System;
                                using System.Diagnostics;

                                class C
                                {
                                    void M(bool condition, bool flag, int value)
                                    {
                                        Debug.Assert(condition, value switch { 1 => "", _ => flag ? throw new InvalidOperationException() : throw new ArgumentException() });
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a branch none of whose paths produces a value is not reported behind the null-forgiving operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-003")]
    public async Task VerifyBranchThatNeverProducesAValueBehindNullForgivingOperatorIsNotReported()
    {
        const string testData = """
                                using System;
                                using System.Diagnostics;

                                class C
                                {
                                    void M(bool condition, bool flag, bool other, int value)
                                    {
                                        Debug.Assert(condition, flag ? (value switch { _ => throw new InvalidOperationException() })! : "");
                                        Debug.Assert(condition, flag ? (other ? throw new InvalidOperationException() : throw new ArgumentException())! : "");
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a branch none of whose paths produces a value, two levels deep, makes the conditional around it a
    /// value that may have text, so the message is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-003")]
    public async Task VerifyBranchThatNeverProducesAValueTwoLevelsDeepIsNotReported()
    {
        const string testData = """
                                using System;
                                using System.Diagnostics;

                                class C
                                {
                                    void M(bool condition, bool flag, bool other, int value)
                                    {
                                        Debug.Assert(condition, flag ? (other ? (value switch { _ => throw new InvalidOperationException() }) : null) : "");
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a branch none of whose paths produces a value is not reported as a named message argument and next
    /// to a detail message
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-003")]
    public async Task VerifyBranchThatNeverProducesAValueIsNotReportedInEveryArgumentForm()
    {
        const string testData = """
                                using System;
                                using System.Diagnostics;

                                class C
                                {
                                    void M(bool condition, bool flag, int value)
                                    {
                                        Debug.Assert(condition, message: flag ? "" : (value switch { _ => throw new InvalidOperationException() }));
                                        Debug.Assert(condition, flag ? "" : (value switch { _ => throw new InvalidOperationException() }), "Detail");
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a nested conditional or <see langword="switch"/> expression with one <see langword="throw"/> branch
    /// or arm is judged by its other branch or arm: when that has no text, the message is reported, also behind the
    /// null-forgiving operator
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
                                    void M(bool condition, bool flag, bool other, int value)
                                    {
                                        {|#0:Debug.Assert(condition, flag ? (other ? throw new InvalidOperationException() : null) : "")|};
                                        {|#1:Debug.Assert(condition, value switch { 1 => "", _ => flag ? throw new InvalidOperationException() : string.Empty })|};
                                        {|#2:Debug.Assert(condition, flag ? (value switch { 1 => throw new InvalidOperationException(), _ => "" })! : null)|};
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2006DebugAssertMustProvideMessageTextAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifying that a constant condition does not select a branch: a conditional with a constant condition and one
    /// branch that may have text is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DEBUG-003")]
    public async Task VerifyConditionalWithConstantConditionAndOneBranchWithTextIsNotReported()
    {
        const string testData = """
                                using System.Diagnostics;

                                class C
                                {
                                    void M(bool condition, string message)
                                    {
                                        Debug.Assert(condition, true ? "" : message);
                                        Debug.Assert(condition, false ? message : "");
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that a cast of <see cref="string.Empty"/> to <see langword="string"/> is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyCastOfStringEmptyIsNotReported()
    {
        const string testData = """
                                using System.Diagnostics;

                                class C
                                {
                                    void M(bool condition)
                                    {
                                        Debug.Assert(condition, (string)string.Empty);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    #endregion // Tests
}
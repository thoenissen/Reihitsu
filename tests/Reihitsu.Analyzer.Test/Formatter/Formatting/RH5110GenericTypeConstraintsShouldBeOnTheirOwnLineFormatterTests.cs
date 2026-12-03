using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer"/>
/// </summary>
[TestClass]
public class RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineFormatterTests : FormatterTestsBase<RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter moves generic constraints onto their own line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string input = """
                             internal class Example<T> where T : class
                             {
                                 public int Bar { get; set; }
                             }
                             """;
        const string fixedData = """
                                 internal class Example<T>
                                     where T : class
                                 {
                                     public int Bar { get; set; }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, 1, 27, 1, 32, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter moves a wrapped constraint clause onto its own line and lays out its constraints one
    /// per line, aligned under the first constraint, so the analyzer reports nothing on the result
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolationWithWrappedConstraints()
    {
        const string input = """
                             internal class Example<T> where T : class,
                                 new()
                             {
                                 public int Bar { get; set; }
                             }
                             """;
        const string fixedData = """
                                 internal class Example<T>
                                     where T : class,
                                               new()
                                 {
                                     public int Bar { get; set; }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, 1, 27, 1, 32, MessageFormat));
    }

    /// <summary>
    /// Verifies that a constraint clause behind a comment that starts its line in the constraint column is not reported and stays as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-001")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task VerifyConstraintBehindLeadingCommentInConstraintColumnIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    void N<T>()
                                        /* c */ where T : class
                                    {
                                    }
                                }
                                """;

        await VerifyFormatter(testData);
    }

    /// <summary>
    /// Verifies that the formatter moves the clauses of an extension block onto their own lines, so the rule no longer reports
    /// them, and keeps that output on a second pass
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-023")]
    public async Task VerifyFormatterFixesExtensionBlockViolation()
    {
        const string input = """
                             static class E
                             {
                                 extension<T, U>((T, U) pair) {|RH5110:where|} T : class where U : struct
                                 {
                                     public T First => pair.Item1;
                                 }
                             }
                             """;
        const string fixedData = """
                                 static class E
                                 {
                                     extension<T, U>((T, U) pair)
                                         where T : class
                                         where U : struct
                                     {
                                         public T First => pair.Item1;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    #endregion // Tests
}
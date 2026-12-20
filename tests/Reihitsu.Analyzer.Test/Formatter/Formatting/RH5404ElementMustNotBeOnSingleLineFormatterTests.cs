using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5404ElementMustNotBeOnSingleLineAnalyzer"/>
/// </summary>
[TestClass]
public class RH5404ElementMustNotBeOnSingleLineFormatterTests : FormatterTestsBase<RH5404ElementMustNotBeOnSingleLineAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter expands single-line elements
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string input = """
                             internal class {|#0:Example|} { public void Foo() { } }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     public void Foo()
                                     {
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter places every member of a single-line type on its own line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterPlacesEveryMemberOnItsOwnLine()
    {
        const string input = """
                             internal class {|#0:Example|} { public void Foo() { } public void Bar() { } }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     public void Foo()
                                     {
                                     }

                                     public void Bar()
                                     {
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter moves the opening brace onto its own line when a leading using
    /// directive precedes the single-line type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterMovesOpeningBraceWithLeadingUsing()
    {
        const string input = """
                             using System;

                             [Serializable]
                             internal class {|#0:TestClass|} { private int _value; }
                             """;
        const string fixedData = """
                                 using System;

                                 [Serializable]
                                 internal class TestClass
                                 {
                                     private int _value;
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter lays out an extension block with members and an empty one written on one line, so the rule no
    /// longer reports them, and keeps that output on a second pass
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-002")]
    public async Task VerifyFormatterFixesExtensionBlockViolations()
    {
        const string input = """
                             static class X
                             {
                                 {|RH5404:extension|}(int value) { public int Doubled => value * 2; }

                                 {|RH5404:extension|}(long value) { }
                             }
                             """;
        const string fixedData = """
                                 static class X
                                 {
                                     extension(int value)
                                     {
                                         public int Doubled => value * 2;
                                     }

                                     extension(long value)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter lays out bodies whose braces share their line with the body's code, so the rule no longer
    /// reports them, and keeps that output on a second pass
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesBracesThatShareTheirLineWithTheBody()
    {
        const string input = """
                             class {|RH5404:J|} { int _y; int _z;
                             }

                             class {|RH5404:K|}
                             {
                                 int _y; }

                             enum {|RH5404:F|}
                             {
                                 A, B }

                             static class X
                             {
                                 {|RH5404:extension|}(int value) { public int A => value;
                                 }
                             }
                             """;
        const string fixedData = """
                                 class J
                                 {
                                     int _y;
                                     int _z;
                                 }

                                 class K
                                 {
                                     int _y;
                                 }

                                 enum F
                                 {
                                     A,
                                     B
                                 }

                                 static class X
                                 {
                                     extension(int value)
                                     {
                                         public int A => value;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter lays out a type and an extension block with a semicolon behind their closing brace and
    /// removes the semicolon, so the rule no longer reports them, and keeps that output on a second pass
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesDeclarationsWithASemicolonBehindTheirBraces()
    {
        const string input = """
                             class {|RH5404:C|} { int _x; };

                             static class X
                             {
                                 {|RH5404:extension|}(int value) { public int Doubled => value * 2; };
                             }
                             """;
        const string fixedData = """
                                 class C
                                 {
                                     int _x;
                                 }

                                 static class X
                                 {
                                     extension(int value)
                                     {
                                         public int Doubled => value * 2;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that formatter output that keeps a comment behind the opening brace, with the first member on the next line, is
    /// left unchanged and not reported: a comment is not a token of the body
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-005")]
    public async Task VerifyFormatterOutputWithACommentBehindTheOpeningBraceIsNotReported()
    {
        const string input = """
                             class P
                             { /* c */
                                 int _a;
                             }

                             class Q
                             { /* a
                                b */
                                 int _a;
                             }

                             class R
                             { // c
                                 int _a;
                             }

                             class S
                             {
                                 int _y; /* c */
                             }
                             """;

        await VerifyFormatter(input);
    }

    /// <summary>
    /// Verifies that formatter output that keeps the closing brace behind the closing line of a multi-line comment, with the last
    /// member on an earlier line, is left unchanged and not reported: a comment is not a token of the body
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-005")]
    public async Task VerifyFormatterOutputWithAMultiLineCommentInFrontOfTheClosingBraceIsNotReported()
    {
        const string input = """
                             class K
                             {
                                 int _y; /* a
                                 b */ }

                             class L
                             { /* a
                                b */
                                 int _a; /* c
                                d */ }
                             """;

        await VerifyFormatter(input);
    }

    #endregion // Tests
}
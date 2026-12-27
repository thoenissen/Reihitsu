using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzer"/>
/// </summary>
[TestClass]
public class RH8303ElementDocumentationHeaderMustBePrecededByBlankLineFormatterTests : FormatterTestsBase<RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter inserts a blank line before documentation headers
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string input = """
                             internal class Example
                             {
                                 void First()
                                 {
                                 }
                                 {|#0:///|} <summary>
                                 /// Summary.
                                 /// </summary>
                                 void Second()
                                 {
                                 }
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     void First()
                                     {
                                     }
                                 
                                     /// <summary>
                                     /// Summary.
                                     /// </summary>
                                     void Second()
                                     {
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies formatter parity and second-pass stability for delimited documentation headers
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesDelimitedDocumentationAndIsIdempotent()
    {
        const string input = """
                             internal class Example
                             {
                                 void First()
                                 {
                                 }
                                 {|#0:/**|} <summary>Second.</summary> */
                                 void Second()
                                 {
                                 }
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     void First()
                                     {
                                     }

                                     /** <summary>Second.</summary> */
                                     void Second()
                                     {
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter inserts the blank line above a documentation header below a multi-line block comment
    /// behind the previous member, whose inner line break the analyzer does not count as a blank line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterSeparatesDocumentationBelowMultiLineTrailingBlockComment()
    {
        const string input = """
                             internal class Example
                             {
                                 private string _d; /* a
                                 b */
                                 {|#0:///|} <summary>
                                 /// Summary.
                                 /// </summary>
                                 public string Description { get; set; }
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private string _d; /* a
                                     b */

                                     /// <summary>
                                     /// Summary.
                                     /// </summary>
                                     public string Description { get; set; }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter inserts the blank line above a delimited documentation header below a multi-line
    /// block comment behind the previous member
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterSeparatesDelimitedDocumentationBelowMultiLineTrailingBlockComment()
    {
        const string input = """
                             internal class Example
                             {
                                 private string _d; /* a
                                 b */
                                 {|#0:/**|} <summary>Description.</summary> */
                                 public string Description { get; set; }
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private string _d; /* a
                                     b */

                                     /** <summary>Description.</summary> */
                                     public string Description { get; set; }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter leaves a documentation header directly after an opening brace with a trailing block comment unchanged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterKeepsDocumentationAfterOpeningBraceWithTrailingBlockComment()
    {
        const string input = """
                             public class C
                             { /* a */
                                 /// <summary>
                                 /// Doc.
                                 /// </summary>
                                 public int P { get; set; }
                             }
                             """;

        await VerifyFormatter(input);
    }

    /// <summary>
    /// Verifies that the formatter leaves a documentation header directly after an opening brace with a multi-line trailing block comment unchanged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterKeepsDocumentationAfterOpeningBraceWithMultiLineTrailingBlockComment()
    {
        const string input = """
                             public class C
                             { /* a
                                 b */
                                 /// <summary>
                                 /// Doc.
                                 /// </summary>
                                 public int P { get; set; }
                             }
                             """;

        await VerifyFormatter(input);
    }

    /// <summary>
    /// Verifies that the formatter removes the blank line between an opening brace with a multi-line trailing block
    /// comment and the documentation header below it, and that the result is analyzer-clean
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterRemovesBlankLineAfterOpeningBraceWithMultiLineTrailingBlockComment()
    {
        const string input = """
                             public class C
                             { /* a
                                 b */

                                 /// <summary>
                                 /// Doc.
                                 /// </summary>
                                 public int P { get; set; }
                             }
                             """;
        const string fixedData = """
                                 public class C
                                 { /* a
                                     b */
                                     /// <summary>
                                     /// Doc.
                                     /// </summary>
                                     public int P { get; set; }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter removes the blank line between an opening brace with a trailing block comment and the
    /// documentation header below it, and that the result is analyzer-clean
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterRemovesBlankLineAfterOpeningBraceWithTrailingBlockComment()
    {
        const string input = """
                             public class C
                             { /* a */

                                 /// <summary>
                                 /// Doc.
                                 /// </summary>
                                 public int P { get; set; }
                             }
                             """;
        const string fixedData = """
                                 public class C
                                 { /* a */
                                     /// <summary>
                                     /// Doc.
                                     /// </summary>
                                     public int P { get; set; }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter inserts the blank line above a documentation header after a member whose trailing
    /// comment ends with a brace, matching the analyzer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterSeparatesDocumentationAfterMemberWithTrailingCommentEndingInBrace()
    {
        const string input = """
                             public class C
                             {
                                 public int A; // {
                                 {|#0:///|} <summary>
                                 /// Doc.
                                 /// </summary>
                                 public int P { get; set; }
                             }
                             """;
        const string fixedData = """
                                 public class C
                                 {
                                     public int A; // {

                                     /// <summary>
                                     /// Doc.
                                     /// </summary>
                                     public int P { get; set; }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter moves an opening brace glued behind a documentation comment behind a type name onto its
    /// own line, and that the result is analyzer-clean
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterMovesOpeningBraceBehindGluedDocumentationOntoOwnLine()
    {
        const string input = """
                             public class C /** Doc */ {
                                 private int _a;
                             }
                             """;
        const string fixedData = """
                                 public class C /** Doc */
                                 {
                                     private int _a;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that formatted documentation of the first parameter of a record's parameter list, without a blank line
    /// above it, stays unchanged and is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-002")]
    [Requirement("FMT-BLANK-011")]
    public async Task VerifyFormatterKeepsFirstParameterDocumentationWithoutBlankLine()
    {
        const string input = """
                             public record R(
                                             /// <summary>
                                             /// first
                                             /// </summary>
                                             int A,
                                             int B);
                             """;

        await VerifyFormatter(input);
    }

    /// <summary>
    /// Verifies that the formatter inserts the blank line above the documentation header of a field behind a field of its
    /// group, so the field groups leave no violation of the rule
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    public async Task VerifyFormatterSeparatesDocumentedFieldFromFieldOfItsGroup()
    {
        const string input = """
                             internal class Example
                             {
                                 private int _a;
                                 {|#0:///|} <summary>
                                 /// B
                                 /// </summary>
                                 private int _b;
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private int _a;

                                     /// <summary>
                                     /// B
                                     /// </summary>
                                     private int _b;
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter writes no blank line above a <c>/** */</c> comment that documents nothing and shares its line with code, and
    /// that the rule does not ask for one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8303-001")]
    [Requirement("FMT-BLANK-018")]
    [Requirement("SHARED-DIAG-010")]
    public async Task CommentThatSharesItsLineWithCodeGetsNoBlankLineAndIsNotReported()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 [Obsolete]
                                 /** x */ void M(int a)
                                 {
                                     a++;
                                     /** y */ a--;
                                     N(a,
                                       /** z */ 2);

                                     if (a > 0)
                                     {
                                         a++;
                                     /** b */ }
                                     /** e */ else
                                     {
                                         a--;
                                     }

                                     a++;

                                     /** f */ a--;
                                 }

                                 void N(int a, int b)
                                 {
                                 }

                                 int _a;

                                 /** documents _b */ int _b;
                             }
                             """;

        await VerifyFormatter(input);
    }

    #endregion // Tests
}
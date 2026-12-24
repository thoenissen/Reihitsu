using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Formatter;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer"/>
/// </summary>
[TestClass]
public class RH5408SimpleAutoPropertiesShouldBeSingleLinedFormatterTests : FormatterTestsBase<RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer>
{
    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that the formatter collapses a multi-line get/set auto-property to one line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesGetSetAutoProperty()
    {
        const string input = """
                             internal class Example
                             {
                                 {|#0:internal int Value
                                 {
                                     get;
                                     set;
                                 }|}
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     internal int Value { get; set; }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter collapses a multi-line get-only auto-property to one line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesGetOnlyAutoProperty()
    {
        const string input = """
                             internal class Example
                             {
                                 {|#0:internal int Value
                                 {
                                     get;
                                 }|}
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     internal int Value { get; }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter collapses a multi-line property-attributed auto-property to one line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesPropertyAttributedAutoProperty()
    {
        const string input = """
                             sealed class TestAttribute : System.Attribute;

                             internal class Example
                             {
                                 [Test]
                                 {|#0:internal int Value
                                 {
                                     get;
                                     set;
                                 }|}
                             }
                             """;
        const string fixedData = """
                                 sealed class TestAttribute : System.Attribute;

                                 internal class Example
                                 {
                                     [Test]
                                     internal int Value { get; set; }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter leaves a multi-line accessor-attributed auto-property exactly as written,
    /// because an accessor carrying its own attribute list is no longer simple and RH5408 must not force it
    /// onto one line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterLeavesAccessorAttributedAutoPropertyAsWritten()
    {
        const string input = """
                             sealed class TestAttribute : System.Attribute;

                             internal class Example
                             {
                                 internal int Value
                                 {
                                     [Test]
                                     get;
                                     [Test]
                                     set;
                                 }
                             }
                             """;

        await VerifyFormatter(input);
    }

    /// <summary>
    /// Verifies that the formatter leaves the issue's exact reported shape — a property-level attribute
    /// combined with accessor-level attributes, written multi-line — exactly as written under LF and CRLF, and
    /// stable on a second pass. This is the shape the shipped code fix could not converge on before the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterLeavesPropertyAndAccessorAttributedAutoPropertyAsWritten()
    {
        const string input = """
                             sealed class TestAttribute : System.Attribute;

                             internal class Example
                             {
                                 [Test]
                                 internal int Value
                                 {
                                     [Test]
                                     get;
                                     [Test]
                                     set;
                                 }
                             }
                             """;

        await VerifyFormatter(input);
    }

    /// <summary>
    /// Verifies that the formatter never routes a single-line accessor-attributed auto-property into the
    /// Allman brace-normalization branch. A guard that merely refuses to collapse (rather than bypassing both
    /// branches) would force this already-correct single-line declaration apart — precisely the forced
    /// multi-line expansion this fix must not reintroduce
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterKeepsSingleLineAccessorAttributedAutoPropertyStable()
    {
        const string input = """
                             sealed class TestAttribute : System.Attribute;

                             internal class Example
                             {
                                 internal int Value { [Test] get; [Test] set; }
                             }
                             """;

        await VerifyFormatter(input);
    }

    /// <summary>
    /// Verifies that the formatter keeps a single-line auto-property stable when it combines a property-level
    /// attribute on its own line with accessor-level attributes inline. Before the span repair, the shared
    /// single-line predicate wrongly counted the property attribute's own line and treated the declaration as
    /// multi-line, which made RH5530 tear the accessor attributes apart on a document RH5408 never touched
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterKeepsSinglePropertyAndAccessorAttributedAutoPropertyStable()
    {
        const string input = """
                             sealed class TestAttribute : System.Attribute;

                             internal class Example
                             {
                                 [Test]
                                 internal int Value { [Test] get; [Test] set; }
                             }
                             """;

        await VerifyFormatter(input);
    }

    /// <summary>
    /// Verifies that the formatter collapses a multi-line auto-property whose accessor list is followed by a
    /// trailing comment, so analyzer and formatter agree on that shape
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesAutoPropertyWithTrailingComment()
    {
        const string input = """
                             internal class Example
                             {
                                 {|#0:internal int Value
                                 {
                                     get;
                                     set;
                                 }|} // explanation
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     internal int Value { get; set; } // explanation
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter leaves a single-line auto-property with a trailing comment untouched, so
    /// analyzer-clean code stays stable
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterKeepsSingleLineAutoPropertyWithTrailingComment()
    {
        const string input = """
                             internal class Example
                             {
                                 internal int Value { get; set; } // explanation
                             }
                             """;

        await VerifyFormatter(input);
    }

    /// <summary>
    /// Verifies that the formatter joins a terminating semicolon that sits on its own line, so the diagnostic the
    /// analyzer reports for that shape can be cleared
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesOwnLineDeclarationSemicolonAutoProperty()
    {
        const string input = """
                             internal class Example
                             {
                                 {|#0:internal int Value { get; set; } = 1
                                     ;|}
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     internal int Value { get; set; } = 1;
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter collapses the accessor list and joins the terminating semicolon in one pass, so
    /// the two line-break subphases cooperate on the same declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesMultiLineAccessorListWithOwnLineDeclarationSemicolon()
    {
        const string input = """
                             internal class Example
                             {
                                 {|#0:internal int Value
                                 {
                                     get;
                                     set;
                                 } = 1
                                     ;|}
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     internal int Value { get; set; } = 1;
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an auto-property carrying a comment between the initializer value and a semicolon on the same line is
    /// reported, and that the formatter refuses the input and returns it unchanged, because a comment in front of the
    /// <c>;</c> of a declaration is unsupported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public async Task VerifyAutoPropertyWithTrailingInitializerCommentIsReportedAndRefusedByTheFormatter()
    {
        const string input = """
                             internal class Example
                             {
                                 {|#0:internal int Value
                                 {
                                     get;
                                     set;
                                 } = 1 /* note */;|}
                             }
                             """;
        const string source = """
                              internal class Example
                              {
                                  internal int Value
                                  {
                                      get;
                                      set;
                                  } = 1 /* note */;
                              }
                              """;

        await Verify(input, Diagnostics(RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat));

        var result = ReihitsuFormatter.FormatSyntaxTree(CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.CancellationToken),
                                                        cancellationToken: TestContext.CancellationToken);

        Assert.IsNotNull(result.Unsupported, "The formatter must refuse a comment in front of the semicolon of a declaration.");
        Assert.AreEqual("a comment in front of the ; of a declaration or a directive", result.Unsupported.Reason);
        Assert.AreEqual(source, result.Output.ToString());
    }

    /// <summary>
    /// Verifies that the formatter joins every line break of a wrapped head the rule reports, so its output is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-001")]
    [Requirement("SHARED-JOIN-003")]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyFormatterJoinsAWrappedHead()
    {
        const string input = """
                             unsafe class C
                             {
                                 {|RH5408:public int
                                     A
                                 {
                                     get;
                                     set;
                                 }|}

                                 {|RH5408:public
                                     int B { get; set; }|}

                                 {|RH5408:public (int X,
                                         int Y) D
                                 {
                                     get;
                                     set;
                                 }|}

                                 {|RH5408:(int X,
                                  int Y) E { get; set; }|}

                                 {|RH5408:int[
                                     ] F { get; set; }|}

                                 {|RH5408:delegate* unmanaged[Cdecl,
                                                     SuppressGCTransition]<int, void> G
                                 {
                                     get;
                                     set;
                                 }|}
                             }
                             """;
        const string fixedData = """
                                 unsafe class C
                                 {
                                     public int A { get; set; }

                                     public int B { get; set; }

                                     public (int X, int Y) D { get; set; }

                                     (int X, int Y) E { get; set; }

                                     int[] F { get; set; }

                                     delegate* unmanaged[Cdecl, SuppressGCTransition]<int, void> G { get; set; }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData, static test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject));
    }

    /// <summary>
    /// Verifies that the formatter puts the declaration on one line around a value that keeps a line break, a comment, or a directive, and
    /// that the rule does not report the result
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5408-002")]
    [Requirement("RH5408-003")]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyFormatterPutsADeclarationOnOneLineAroundAWrappedValue()
    {
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 {|RH5408:int A
                                 {
                                     get;
                                     set;
                                 } = N(1,
                                       2);|}

                                 {|RH5408:int
                                     B { get; set; } = N(1,
                                                         2);|}

                                 {|RH5408:public Dictionary<int, string> D
                                 {
                                     get;
                                     set;
                                 } = new Dictionary<int, string>
                                     {
                                         // The default name
                                         [0] = "none"
                                     };|}

                                 {|RH5408:int E
                                 {
                                     get;
                                     set;
                                 } = N(/* first */ 1, 2);|}

                                 {|RH5408:int F
                                 {
                                     get;
                                     set;
                                 } = N(1,
                             #pragma warning disable CS0618
                                       2);|}
                             #pragma warning restore CS0618

                                 static int N(int a, int b)
                                 {
                                     return a;
                                 }
                             }
                             """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     int A { get; set; } = N(1,
                                                             2);

                                     int B { get; set; } = N(1,
                                                             2);

                                     public Dictionary<int, string> D { get; set; } = new Dictionary<int, string>
                                                                                      {
                                                                                          // The default name
                                                                                          [0] = "none"
                                                                                      };

                                     int E { get; set; } = N(/* first */ 1, 2);

                                     int F { get; set; } = N(1,
                                 #pragma warning disable CS0618
                                                             2);
                                 #pragma warning restore CS0618

                                     static int N(int a, int b)
                                     {
                                         return a;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    #endregion // Tests
}
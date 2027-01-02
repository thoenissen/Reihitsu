using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Formatter;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzer"/>
/// </summary>
[TestClass]
public class RH5113DeclarationSemicolonMustStayOnDeclarationLineFormatterTests : FormatterTestsBase<RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzer>
{
    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that the formatter collapses a stray field-declaration semicolon onto the declaration line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesFieldDeclarationViolation()
    {
        const string input = """
                             internal class Example
                             {
                                 private int _value
                                     ;
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private int _value;
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzer.DiagnosticId,
                                                 4,
                                                 9,
                                                 4,
                                                 10,
                                                 MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter collapses a stray event-field-declaration semicolon onto the declaration line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesEventFieldDeclarationViolation()
    {
        const string input = """
                             internal class Example
                             {
                                 public event System.EventHandler Changed
                                     ;
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     public event System.EventHandler Changed;
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzer.DiagnosticId,
                                                 4,
                                                 9,
                                                 4,
                                                 10,
                                                 MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter collapses a stray delegate-declaration semicolon onto the declaration line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesDelegateDeclarationViolation()
    {
        const string input = """
                             internal class Example
                             {
                                 public delegate void Handler(int value)
                                     ;
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     public delegate void Handler(int value);
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzer.DiagnosticId,
                                                 4,
                                                 9,
                                                 4,
                                                 10,
                                                 MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter collapses a stray property-declaration semicolon onto the declaration line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesPropertyDeclarationViolation()
    {
        const string input = """
                             internal class Example
                             {
                                 public int Value { get; set; } = 1
                                     ;
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     public int Value { get; set; } = 1;
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzer.DiagnosticId,
                                                 4,
                                                 9,
                                                 4,
                                                 10,
                                                 MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter joins an expression-bodied property's wrapped terminating semicolon onto the expression's
    /// line, which this analyzer does not report, and that the result stays analyzer-clean
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-009")]
    public async Task VerifyFormatterJoinsExpressionBodiedPropertySemicolon()
    {
        const string input = """
                             internal class Example
                             {
                                 public int Value => 1
                                     ;
                             }
                             """;
        const string expected = """
                                internal class Example
                                {
                                    public int Value => 1;
                                }
                                """;

        await VerifyFormatter(input, expected);
    }

    /// <summary>
    /// Verifies that a semicolon the author put on the line behind a comment that ends the declaration's line is not reported,
    /// because this analyzer exempts the shape when a comment sits in the gap, and that the formatter refuses the input and
    /// returns it unchanged, because a comment in front of the <c>;</c> of a declaration is unsupported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public async Task VerifySemicolonBehindACommentOnTheLineAboveIsNotReportedAndRefusedByTheFormatter()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private int A { get; } = 1 // c
                                        ;

                                    private int _b;
                                }
                                """;

        await Verify(testData);

        var result = ReihitsuFormatter.FormatSyntaxTree(CSharpSyntaxTree.ParseText(testData, cancellationToken: TestContext.CancellationToken),
                                                        cancellationToken: TestContext.CancellationToken);

        Assert.IsNotNull(result.Unsupported, "The formatter must refuse a comment in front of the semicolon of a declaration.");
        Assert.AreEqual("a comment in front of the ; of a declaration or a directive", result.Unsupported.Reason);
        Assert.AreEqual(testData, result.Output.ToString());
    }

    #endregion // Tests
}
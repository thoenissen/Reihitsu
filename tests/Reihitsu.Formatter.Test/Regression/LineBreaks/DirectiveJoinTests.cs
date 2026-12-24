using System.Threading;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.LineBreaks;
using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Line-join operations must never remove the end-of-line that terminates a preprocessor
/// directive, which would re-emit the directive mid-line (CS1040).
/// These mirror <see cref="CommentJoinTests"/> for the directive family that previously passed the
/// comment-only join guard
/// </summary>
[TestClass]
public class DirectiveJoinTests
{
    #region Fields

    /// <summary>
    /// Preprocessor symbols that keep the directive branch active
    /// </summary>
    private static readonly string[] _preprocessorSymbols = ["DEBUG"];

    #endregion // Fields

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Executes the <see cref="LineBreakPhase"/> on the given input, parsing with <c>DEBUG</c>
    /// defined so the conditional branch stays active and the directive trivia sits in the join gap
    /// </summary>
    /// <param name="input">The C# source text</param>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns>The formatted source text</returns>
    private static string ExecutePhase(string input, CancellationToken cancellationToken)
    {
        var parseOptions = new CSharpParseOptions(preprocessorSymbols: _preprocessorSymbols);
        var tree = CSharpSyntaxTree.ParseText(input, parseOptions, cancellationToken: cancellationToken);
        var context = new FormattingContext(Environment.NewLine);
        var result = new LineBreakPhase().Execute(tree.GetRoot(cancellationToken), context, cancellationToken);

        return result.ToFullString();
    }

    /// <summary>
    /// Asserts that the line-break phase leaves the input unchanged because a preprocessor directive
    /// in the join gap forbids the collapse
    /// </summary>
    /// <param name="input">The C# source text</param>
    private void AssertUnchanged(string input)
    {
        var actual = ExecutePhase(input, TestContext.CancellationToken);

        Assert.AreEqual(input, actual, "The join must be skipped so the directive is preserved on its own line.");
    }

    /// <summary>
    /// Asserts that the formatter refuses the input as unsupported before the line-break phase runs, parsing with <c>DEBUG</c>
    /// defined: the input is returned unchanged with the given reason
    /// </summary>
    /// <param name="input">The C# source text</param>
    /// <param name="reason">The reason the formatter has to give</param>
    private void AssertRefusedAsUnsupported(string input, string reason)
    {
        var parseOptions = new CSharpParseOptions(preprocessorSymbols: _preprocessorSymbols);
        var tree = CSharpSyntaxTree.ParseText(input, parseOptions, cancellationToken: TestContext.CancellationToken);

        var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken);

        Assert.AreEqual(input, result.Output.ToString(), "The formatter must return a refused input unchanged.");
        Assert.AreEqual(reason, result.Unsupported?.Reason);
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies that a directive behind an assignment operator is refused as unsupported before the line-break phase runs, so the
    /// join behind the operator never meets it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-020")]
    public void DirectiveBehindAssignmentOperatorIsRefusedBeforeTheJoin()
    {
        const string input = """
                             x =
                             #if DEBUG
                                 5;
                             #endif
                             """;

        AssertRefusedAsUnsupported(input, "a comment or directive behind an assignment operator or the = of a declaration");
    }

    /// <summary>
    /// Verifies that an assignment operator is not collapsed up across a directive on the target line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    public void AssignmentOperatorIsNotCollapsedAcrossDirective()
    {
        const string input = """
                             x
                             #if DEBUG
                                 = 5;
                             #endif
                             """;

        AssertUnchanged(input);
    }

    /// <summary>
    /// Verifies that a directive behind the equals token of a variable declarator is refused as unsupported before the line-break
    /// phase runs, so the join behind the equals token never meets it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-020")]
    public void DirectiveBehindVariableInitializerEqualsIsRefusedBeforeTheJoin()
    {
        const string input = """
                             var value =
                             #if DEBUG
                                 "test";
                             #endif
                             """;

        AssertRefusedAsUnsupported(input, "a comment or directive behind an assignment operator or the = of a declaration");
    }

    /// <summary>
    /// Verifies that a property initializer operator is not collapsed across a directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    public void PropertyInitializerOperatorIsNotCollapsedAcrossDirective()
    {
        const string input = """
                             class C
                             {
                                 string Value { get; set; }
                             #if DEBUG
                                     = "test";
                             #endif
                             }
                             """;

        AssertUnchanged(input);
    }

    /// <summary>
    /// Verifies that a directive in front of a method's parameter-list opener is refused as unsupported before the line-break
    /// phase runs, so the join of the opener onto the declaration line never meets it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void ParameterListOpenerBehindADirectiveIsRefusedBeforeTheJoin()
    {
        const string input = """
                             class C
                             {
                                 void M
                             #if DEBUG
                                     (int a)
                             #endif
                                 {
                                 }
                             }
                             """;

        AssertRefusedAsUnsupported(input, "a comment or directive in front of the ( of a parameter list");
    }

    #endregion // Tests
}
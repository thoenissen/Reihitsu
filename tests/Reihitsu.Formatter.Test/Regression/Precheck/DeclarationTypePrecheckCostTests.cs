using System.Diagnostics;
using System.Text;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Precheck;

/// <summary>
/// Regression tests for the cost of the precheck of a comment, a directive, or disabled text inside a declaration's type
/// (FMT-UNSUP-024): deciding whether such trivia stands inside a type must not take time that grows with the square of the size
/// of the type, of a parameter list, or of the code nested in a declaration. Each test checks one large input, with and without
/// the shape, through whole-document formatting or the node-level check a code fix asks when it registers, asserts the answer
/// the precheck gives for a small input, and asserts a time budget that a walk linear in the input's size meets by orders of
/// magnitude
/// </summary>
[TestClass]
public class DeclarationTypePrecheckCostTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The number of elements of a long tuple type
    /// </summary>
    private const int ElementCount = 20000;

    /// <summary>
    /// The number of parameters of a long parameter list. Each parameter holds a nested generic type of about twenty nodes and
    /// tokens, so the list is kept shorter than the tuple type: a walk linear in its size stays far within the budget also on a
    /// loaded machine, while a walk of the whole list from each parameter takes several hundred million steps
    /// </summary>
    private const int ParameterCount = 5000;

    /// <summary>
    /// The number of nested lambdas, each in the body of the one before. The depth is kept small because the checks of the other
    /// shapes already take time that grows with the depth times the size of the nested code
    /// </summary>
    private const int LambdaDepth = 60;

    /// <summary>
    /// The number of statements in the body of each nested lambda, in front of the lambda it nests
    /// </summary>
    private const int StatementsPerLambda = 50;

    /// <summary>
    /// The number of type argument lists nested inside a property's type
    /// </summary>
    private const int GenericDepth = 400;

    /// <summary>
    /// The comment that forms the shape inside a type
    /// </summary>
    private const string ShapeComment = "/* c */";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The time one precheck of a large input may take. A walk linear in the input's size takes milliseconds; a walk of each
    /// type's or each lambda's subtree from each of them takes far longer, so the budget leaves a wide margin on both sides
    /// </summary>
    private static readonly TimeSpan _budget = TimeSpan.FromSeconds(3);

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Verifies that a method with a long tuple return type is refused for a comment in front of the type's last <c>)</c>, that
    /// the comment is reported, and that the check stays within the budget; the same method without the comment is not refused
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    public void LongTupleReturnTypeIsCheckedWithinBudget()
    {
        var elements = string.Join(", ", Enumerable.Repeat("int", ElementCount));

        AssertCheckedWithinBudget($"({elements}) M() => default;", $"({elements} {ShapeComment}) M() => default;", "a long tuple return type");
    }

    /// <summary>
    /// Verifies that a method with a long parameter list whose types are nested generic types is refused for a comment inside
    /// the last parameter's type, that the comment is reported, and that the check stays within the budget; the same method
    /// without the comment is not refused
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    public void LongParameterListOfGenericTypesIsCheckedWithinBudget()
    {
        var parameters = string.Join(", ", Enumerable.Range(0, ParameterCount).Select(index => $"List<List<Dictionary<int, string>>> p{index}"));

        AssertCheckedWithinBudget($"void M({parameters}, List<int> last)\n    {{\n    }}",
                                  $"void M({parameters}, List<int {ShapeComment}> last)\n    {{\n    }}",
                                  "a long parameter list of generic types");
    }

    /// <summary>
    /// Verifies that a property whose type nests type argument lists deeply is refused for a comment inside the innermost list,
    /// that the comment is reported, and that the check stays within the budget; the same property without the comment is not
    /// refused
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    public void DeeplyNestedGenericPropertyTypeIsCheckedWithinBudget()
    {
        var open = string.Concat(Enumerable.Repeat("List<", GenericDepth));
        var close = new string('>', GenericDepth);

        AssertCheckedWithinBudget($"public {open}int{close} P {{ get; set; }}",
                                  $"public {open}int {ShapeComment}{close} P {{ get; set; }}",
                                  "a deeply nested generic property type");
    }

    /// <summary>
    /// Verifies that a field initialized with lambdas with typed parameters, each nested in the body of the one before behind many
    /// statements, is refused for a comment inside the innermost lambda's parameter type, that the comment is reported, and that
    /// the check stays within the budget; the same field without the comment is not refused
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    public void DeeplyNestedLambdasWithTypedParametersAreCheckedWithinBudget()
    {
        AssertCheckedWithinBudget(CreateNestedLambdas(false), CreateNestedLambdas(true), "deeply nested lambdas with typed parameters");
    }

    /// <summary>
    /// Creates a field whose initializer nests <see cref="LambdaDepth"/> lambdas with a typed parameter, each in the block body
    /// of the one before, behind <see cref="StatementsPerLambda"/> statements
    /// </summary>
    /// <param name="withShape">Whether a comment stands inside the innermost lambda's parameter type</param>
    /// <returns>The member's text</returns>
    private static string CreateNestedLambdas(bool withShape)
    {
        var builder = new StringBuilder();

        builder.Append("private Func<List<int>, int> _f = ");

        for (var depth = 0; depth < LambdaDepth; depth++)
        {
            builder.Append("(List<int> a").Append(depth).Append(") =>\n{\n");

            for (var statement = 0; statement < StatementsPerLambda; statement++)
            {
                builder.Append("    var v").Append(depth).Append('_').Append(statement).Append(" = ").Append(statement).Append(";\n");
            }

            builder.Append("    Func<List<int>, int> f").Append(depth).Append(" = ");
        }

        builder.Append("(List<int").Append(withShape ? " " + ShapeComment : string.Empty).Append("> last) => 0;\n");

        for (var depth = LambdaDepth - 1; depth >= 0; depth--)
        {
            builder.Append("    return f").Append(depth).Append("(a").Append(depth).Append(");\n};\n");
        }

        builder.Length -= 1;

        return builder.ToString();
    }

    /// <summary>
    /// Creates a document whose class holds the member
    /// </summary>
    /// <param name="member">The member's text</param>
    /// <returns>The source text, with LF line endings</returns>
    private static string CreateDocument(string member)
    {
        return $"using System;\nusing System.Collections.Generic;\n\nnamespace N;\n\ninternal class C\n{{\n    {member}\n}}\n";
    }

    /// <summary>
    /// Asserts that the elapsed time is within the budget
    /// </summary>
    /// <param name="elapsed">The elapsed time</param>
    /// <param name="what">What was measured, for the message</param>
    private static void AssertWithinBudget(TimeSpan elapsed, string what)
    {
        Assert.IsLessThanOrEqualTo(_budget,
                                   elapsed,
                                   $"The time of {what} must stay within {_budget.TotalSeconds} s; it took {elapsed.TotalSeconds:F2} s.");
    }

    /// <summary>
    /// Asserts, under LF and CRLF line endings, that the node-level check of the member without the shape answers that it is not
    /// refused, that whole-document formatting refuses the document with the shape, reports the comment, and returns the
    /// document unchanged, and that each check stays within the budget
    /// </summary>
    /// <param name="memberWithoutShape">The member without the comment</param>
    /// <param name="memberWithShape">The member with the comment inside a type</param>
    /// <param name="what">What the member holds, for the messages</param>
    private void AssertCheckedWithinBudget(string memberWithoutShape, string memberWithShape, string what)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var endingName = DescribeLineEnding(endOfLine);
            var withoutShape = CSharpSyntaxTree.ParseText(NormalizeLineEndings(CreateDocument(memberWithoutShape), endOfLine),
                                                          cancellationToken: TestContext.CancellationToken);
            var member = withoutShape.GetRoot(TestContext.CancellationToken)
                                     .DescendantNodes()
                                     .OfType<ClassDeclarationSyntax>()
                                     .Single()
                                     .Members
                                     .Single();

            var stopwatch = Stopwatch.StartNew();
            var unsupported = ReihitsuFormatter.FindUnsupportedSyntax(member);

            stopwatch.Stop();

            Assert.IsNull(unsupported, $"The member with {what} must not be refused under {endingName} line endings: {unsupported?.Reason}");
            AssertWithinBudget(stopwatch.Elapsed, $"the node-level check of {what} under {endingName} line endings");

            var text = NormalizeLineEndings(CreateDocument(memberWithShape), endOfLine);
            var withShape = CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken);

            stopwatch.Restart();

            var result = ReihitsuFormatter.FormatSyntaxTree(withShape, cancellationToken: TestContext.CancellationToken);

            stopwatch.Stop();

            Assert.IsNotNull(result.Unsupported, $"The document with {what} must be refused under {endingName} line endings.");
            Assert.AreEqual(DeclarationTypeCommentReason, result.Unsupported.Reason);
            AssertLocationIsShape(result.Unsupported.Location, text, ShapeComment, 0, endingName);
            Assert.AreEqual(text,
                            result.Output.GetText(TestContext.CancellationToken).ToString(),
                            $"The refused document must be returned unchanged under {endingName} line endings.");
            AssertWithinBudget(stopwatch.Elapsed, $"whole-document formatting of {what} under {endingName} line endings");
        }
    }

    #endregion // Methods
}
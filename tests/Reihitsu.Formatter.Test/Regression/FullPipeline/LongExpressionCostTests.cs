using System.Diagnostics;
using System.Runtime.CompilerServices;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.FullPipeline;

/// <summary>
/// Regression tests for the cost of whole-document formatting, as the CLI runs it, on a long chain of directly nested conditional
/// expressions and on a parent with many children: the cost must grow about in proportion to the length of the input, not with
/// its square. Each test formats one input of a base size and one eight times as large, and compares the memory the formatting
/// thread allocates and the time it takes. The comparison is a ratio, never an absolute budget. The allocated memory is exact
/// for a given input and does not depend on the machine, so its ratio is the same in every run. The time is the cheapest of
/// several alternating samples of about equal length, measured both as processor time and as wall-clock time; even so, a
/// machine loaded by other processes slows the two sizes unequally and raises the time ratio, by up to about twice its value on
/// an idle machine. A cost in proportion to the length gives a ratio of about eight and a cost with the square of the length
/// about sixty-four. The bound on the memory is twice the expected ratio, and the bound on the time twice the bound on the
/// memory, so that load does not reach it and a cost with the square of the length still exceeds it twice over. Where the cost
/// of an input already grows faster than its length, a test compares it instead with a control input of the same size whose
/// output has the same lines, so the cost of one judgment is held to the cost of another, with the same distance between the
/// bound on the memory and the bound on the time. Further tests feed the two assertions work of a known cost instead of the
/// formatter, to show that each bound still rejects the cost it guards against
/// </summary>
[TestClass]
[DoNotParallelize]
[TestCategory("Cost")]
public class LongExpressionCostTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The factor between the length of the large input and the length of the base input
    /// </summary>
    private const int GrowthFactor = 8;

    /// <summary>
    /// The largest accepted ratio between the memory allocated for the large input and for the base input. A cost in proportion
    /// to the length gives about <see cref="GrowthFactor"/>, a cost with the square of the length about the square of it. The
    /// allocated memory does not depend on the load of the machine, so the bound lies close above the expected ratio
    /// </summary>
    private const double MaximumAllocationRatio = 16;

    /// <summary>
    /// The largest accepted ratio between the time taken for the large input and for the base input. It lies twice as far above
    /// <see cref="MaximumAllocationRatio"/> because a loaded machine raises a time ratio by up to about twice its value on an
    /// idle machine, while a cost with the square of the length, about the square of <see cref="GrowthFactor"/>, still exceeds it
    /// twice over
    /// </summary>
    private const double MaximumTimeRatio = 32;

    /// <summary>
    /// The number of rounds that always run; a round takes one sample of each size, the base input formatted
    /// <see cref="GrowthFactor"/> times in a row and then the large input once, and the cheapest sample of each size counts
    /// </summary>
    private const int MinimumRounds = 3;

    /// <summary>
    /// The largest number of rounds; after <see cref="MinimumRounds"/>, the rounds stop once the memory and the time are within the bound
    /// </summary>
    private const int MaximumRounds = 9;

    /// <summary>
    /// The depth of the base input of a conditional chain
    /// </summary>
    private const int BaseConditionalDepth = 100;

    /// <summary>
    /// The number of children of the base input of a long list
    /// </summary>
    private const int BaseListLength = 500;

    /// <summary>
    /// The number of calls of the base input of a chain
    /// </summary>
    private const int BaseChainLength = 125;

    /// <summary>
    /// The number of operands of the base input of an operator chain, whose binary expressions are nested as deep as the chain is long
    /// </summary>
    private const int BaseOperatorChainLength = 250;

    /// <summary>
    /// The nesting depth of argument lists around a lambda, deep enough that a judgment whose cost grows with the square of the
    /// depth costs many times as much as one in proportion to it
    /// </summary>
    private const int LambdaNestingDepth = 200;

    /// <summary>
    /// The number of elements of a long wrapped list that the line-break phase joins onto one line
    /// </summary>
    private const int JoinedListLength = 1000;

    /// <summary>
    /// The nesting depth of wrapped type argument lists. The memory their join allocates grows with the square of the depth, while
    /// the cost of the same lists on one line grows with the depth. At this depth the join leaves the lists below
    /// <see cref="MaximumControlAllocationRatio"/> times the memory of the control, and a judgment that lays out every element once
    /// more per list exceeds it; at twice the depth the join alone exceeds it
    /// </summary>
    private const int TypeArgumentNestingDepth = 100;

    /// <summary>
    /// The nesting depth of index lists around a lambda, deep enough that a judgment whose cost grows with the square of the
    /// depth costs many times as much as one in proportion to it
    /// </summary>
    private const int IndexNestingDepth = 200;

    /// <summary>
    /// The nesting depth of queries in a clause, deep enough that a judgment whose cost grows with the square of the depth costs
    /// many times as much as one in proportion to it
    /// </summary>
    private const int QueryNestingDepth = 200;

    /// <summary>
    /// The nesting depth of statements in the unbraced body of each other, deep enough that a judgment that walks to the outermost
    /// statement and back for every body costs many times as much as one that does not
    /// </summary>
    private const int StatementNestingDepth = 200;

    /// <summary>
    /// The largest accepted ratio between the memory allocated for an input and for its control input of the same size
    /// </summary>
    private const double MaximumControlAllocationRatio = 4;

    /// <summary>
    /// The largest accepted ratio between the time taken for an input and for its control input of the same size. It lies twice
    /// as far above <see cref="MaximumControlAllocationRatio"/> because a loaded machine raises a time ratio by up to about twice
    /// its value on an idle machine
    /// </summary>
    private const double MaximumControlTimeRatio = 8;

    /// <summary>
    /// The number of iterations of <see cref="Spin"/> per unit of work of the known-cost work, about ten microseconds on a
    /// current machine
    /// </summary>
    private const int SpinIterationsPerUnit = 10_000;

    /// <summary>
    /// The number of switch expressions behind each other, low enough that the parser
    /// reads the document <see cref="GrowthFactor"/> times as long
    /// </summary>
    private const int SwitchExpressionCount = 25;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies that a <c>return</c> statement with a chain of conditionals nested in the false branch, one branch per line, is
    /// formatted at a cost in proportion to the chain's depth
    /// </summary>
    [TestMethod]
    public void ConditionalChainInFalseBranchOneBranchPerLineGrowsLinearly()
    {
        AssertCostGrowsLinearly("a chain of conditionals in the false branch, one branch per line",
                                CreateFalseBranchChainOnePerLine,
                                BaseConditionalDepth);
    }

    /// <summary>
    /// Verifies that a <c>return</c> statement with a chain of conditionals nested in the false branch, all on one line, is
    /// formatted at a cost in proportion to the chain's depth
    /// </summary>
    [TestMethod]
    public void ConditionalChainInFalseBranchOnOneLineGrowsLinearly()
    {
        AssertCostGrowsLinearly("a chain of conditionals in the false branch on one line",
                                depth => CreateMethodReturning(CreateFalseBranchChain(depth)),
                                BaseConditionalDepth);
    }

    /// <summary>
    /// Verifies that a <c>return</c> statement with a chain of conditionals nested in the true branch is formatted at a cost in
    /// proportion to the chain's depth
    /// </summary>
    [TestMethod]
    public void ConditionalChainInTrueBranchGrowsLinearly()
    {
        AssertCostGrowsLinearly("a chain of conditionals in the true branch",
                                depth => CreateMethodReturning(CreateTrueBranchChain(depth)),
                                BaseConditionalDepth);
    }

    /// <summary>
    /// Verifies that a field initializer with a chain of conditionals nested in the false branch is formatted at a cost in
    /// proportion to the chain's depth
    /// </summary>
    [TestMethod]
    public void ConditionalChainInFieldInitializerGrowsLinearly()
    {
        AssertCostGrowsLinearly("a chain of conditionals in a field initializer",
                                depth => CreateClass($"    private static readonly int _value = {CreateFalseBranchChain(depth)};\n"),
                                BaseConditionalDepth);
    }

    /// <summary>
    /// Verifies that a chain of conditionals each nested in parentheses in the false branch of the one before is formatted at a
    /// cost in proportion to the chain's depth
    /// </summary>
    [TestMethod]
    public void ParenthesizedConditionalChainGrowsLinearly()
    {
        AssertCostGrowsLinearly("a chain of parenthesized conditionals", CreateParenthesizedChain, BaseConditionalDepth);
    }

    /// <summary>
    /// Verifies that an array initializer with many elements on one line that is kept there is formatted at a cost in proportion to its length
    /// </summary>
    [TestMethod]
    public void ArrayInitializerOnOneLineGrowsLinearly()
    {
        AssertCostGrowsLinearly("an array initializer on one line",
                                count => CreateMethodBody($"var values = new[] {{ {CreateNumbers(count, ", ")} }};\n\n        return values.Length;"),
                                BaseListLength,
                                int.MaxValue);
    }

    /// <summary>
    /// Verifies that an array initializer with many elements, sixteen on each line, is formatted at a cost in proportion to its
    /// length
    /// </summary>
    [TestMethod]
    public void ArrayInitializerWithSeveralElementsPerLineGrowsLinearly()
    {
        AssertCostGrowsLinearly("an array initializer with sixteen elements per line", CreateWrappedArrayInitializer, BaseListLength);
    }

    /// <summary>
    /// Verifies that a collection expression with many elements on one line that is kept there is formatted at a cost in proportion to its
    /// length
    /// </summary>
    [TestMethod]
    public void CollectionExpressionGrowsLinearly()
    {
        AssertCostGrowsLinearly("a collection expression",
                                count => CreateMethodBody($"int[] values = [{CreateNumbers(count, ", ")}];\n\n        return values.Length;"),
                                BaseListLength,
                                int.MaxValue);
    }

    /// <summary>
    /// Verifies that an argument list with many arguments on one line that is kept there is formatted at a cost in proportion to
    /// its length
    /// </summary>
    [TestMethod]
    public void ArgumentListGrowsLinearly()
    {
        AssertCostGrowsLinearly("an argument list", CreateArgumentList, BaseListLength, int.MaxValue);
    }

    /// <summary>
    /// Verifies that an argument list on a line over the maximum line length is wrapped at a cost in proportion to its length
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-083")]
    public void ArgumentListWrappedByWidthGrowsLinearly()
    {
        AssertWrapGrowsLinearly("an argument list wrapped by width", CreateArgumentList, BaseListLength, BaseListLength - 1);
    }

    /// <summary>
    /// Verifies that a chain of calls on a line over the maximum line length is wrapped at a cost in proportion to its length
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-082")]
    public void ChainWrappedByWidthGrowsLinearly()
    {
        AssertWrapGrowsLinearly("a chain wrapped by width",
                                count => CreateClass($"    internal C M()\n    {{\n        return this{string.Concat(Enumerable.Repeat(".M()", count))};\n    }}\n"),
                                BaseChainLength,
                                BaseChainLength - 1);
    }

    /// <summary>
    /// Verifies that an <c>orderby</c> clause on a line over the maximum line length is wrapped at a cost in proportion to the number
    /// of its orderings
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-088")]
    public void OrderByClauseWrappedByWidthGrowsLinearly()
    {
        AssertWrapGrowsLinearly("an orderby clause wrapped by width",
                                count => CreateMethodReturning($"from y in xs orderby {CreateNumbers(count, ", ")} select y"),
                                BaseListLength,
                                BaseListLength - 1);
    }

    /// <summary>
    /// Verifies that an operator chain on a line over the maximum line length is wrapped at a cost in proportion to the number of its
    /// operands
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-089")]
    public void OperatorChainWrappedByWidthGrowsLinearly()
    {
        AssertWrapGrowsLinearly("an operator chain wrapped by width",
                                count => CreateMethodReturning(CreateNumbers(count, " + ")),
                                BaseOperatorChainLength,
                                BaseOperatorChainLength - 1);
    }

    /// <summary>
    /// Verifies that a collection expression on a line over the maximum line length is wrapped at a cost in proportion to its length
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-093")]
    public void CollectionExpressionWrappedByWidthGrowsLinearly()
    {
        AssertWrapGrowsLinearly("a collection expression wrapped by width",
                                count => CreateMethodReturning($"[{CreateNumbers(count, ", ")}]"),
                                BaseListLength,
                                BaseListLength + 1);
    }

    /// <summary>
    /// Verifies that an enum with many members, one per line, is formatted at a cost in proportion to the number of members
    /// </summary>
    [TestMethod]
    public void EnumMembersGrowLinearly()
    {
        AssertCostGrowsLinearly("an enum with one member per line",
                                count => $"namespace N;\n\ninternal enum E\n{{\n{string.Join(",\n", Enumerable.Range(0, count).Select(index => $"    V{index}"))}\n}}\n",
                                BaseListLength);
    }

    /// <summary>
    /// Verifies that an enum with many members written on one line, each of which the formatter puts on a line of its own, is
    /// formatted at a cost in proportion to the number of members, and that every member starts its own line
    /// </summary>
    [TestMethod]
    public void EnumMembersOnOneLineGrowLinearly()
    {
        Func<int, string> createDocument = count => $"namespace N;\n\ninternal enum E\n{{\n    {string.Join(", ", Enumerable.Range(0, count).Select(index => $"V{index}"))}\n}}\n";

        foreach (var endOfLine in _lineEndings)
        {
            var endingName = DescribeLineEnding(endOfLine);
            var tree = CSharpSyntaxTree.ParseText(NormalizeLineEndings(createDocument(BaseListLength), endOfLine),
                                                  cancellationToken: TestContext.CancellationToken);
            var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken);

            Assert.IsNull(result.Unsupported,
                          $"Formatting an enum with every member on one line under {endingName} line endings must not be refused: {result.Unsupported?.Reason}");

            var output = result.Output.GetText(TestContext.CancellationToken).ToString();
            var linesStartingWithMember = output.Split(endOfLine).Count(line => line.TrimStart().StartsWith('V'));

            Assert.AreEqual(BaseListLength,
                            linesStartingWithMember,
                            $"Formatting an enum with every member on one line under {endingName} line endings must start every member on its own line.");
        }

        AssertCostGrowsLinearly("an enum with every member on one line", createDocument, BaseListLength);
    }

    /// <summary>
    /// Verifies that an enum with many members, the comma in front of each one but the first at the start of its line, is
    /// formatted at a cost in proportion to the number of members, and that every comma moves behind the member in front of it
    /// </summary>
    [TestMethod]
    public void EnumMembersWithLeadingCommasGrowLinearly()
    {
        AssertLeadingCommasMoveAtLinearCost("an enum whose commas start their lines",
                                            count => $"namespace N;\n\ninternal enum E\n{{\n    {CreateLeadingCommaList(count, "V", "    ")}\n}}\n");
    }

    /// <summary>
    /// Verifies that a class with many fields, a blank line between each two, is formatted at a cost in proportion to the
    /// number of fields
    /// </summary>
    [TestMethod]
    public void ClassMembersGrowLinearly()
    {
        AssertCostGrowsLinearly("a class with one field per line",
                                count => CreateClass(string.Concat(Enumerable.Range(0, count)
                                                                             .Select(index => $"    private int _field{index};\n\n"))),
                                BaseListLength);
    }

    /// <summary>
    /// Verifies that a class with many methods, no blank line between any two, is formatted at a cost in proportion to the
    /// number of methods
    /// </summary>
    [TestMethod]
    public void ClassMethodsWithoutBlankLinesGrowLinearly()
    {
        AssertCostGrowsLinearly("a class with methods and no blank lines",
                                count => CreateClass(string.Concat(Enumerable.Range(0, count)
                                                                             .Select(index => $"    internal void M{index}()\n    {{\n    }}\n"))),
                                BaseListLength);
    }

    /// <summary>
    /// Verifies that a switch statement with many braced sections, no blank line between any two, is formatted at a cost in
    /// proportion to the number of sections
    /// </summary>
    [TestMethod]
    public void BracedSwitchSectionsWithoutBlankLinesGrowLinearly()
    {
        AssertCostGrowsLinearly("a switch with braced sections and no blank lines",
                                count => CreateMethodBody($"switch (k)\n        {{\n{string.Concat(Enumerable.Range(0, count).Select(index => $"            case {index}:\n                {{\n                    return {index};\n                }}\n"))}        }}\n\n        return 0;"),
                                BaseListLength);
    }

    /// <summary>
    /// Verifies that a block with many statements is formatted at a cost in proportion to the number of statements
    /// </summary>
    [TestMethod]
    public void BlockStatementsGrowLinearly()
    {
        AssertCostGrowsLinearly("a block with one statement per line",
                                count => CreateClass($"    internal void M()\n    {{\n{string.Concat(Enumerable.Range(0, count).Select(_ => "        M();\n"))}    }}\n"),
                                BaseListLength);
    }

    /// <summary>
    /// Verifies that a block with a documentation comment behind each statement, which documents nothing and stays there, is
    /// formatted at a cost in proportion to the number of comments
    /// </summary>
    /// <param name="comment">The comment behind each statement</param>
    [TestMethod]
    [DataRow("/// x", DisplayName = "Single-line")]
    [DataRow("/** x */", DisplayName = "Delimited")]
    public void DocumentationCommentsBehindStatementsGrowLinearly(string comment)
    {
        Func<int, string> createDocument = count => CreateClass($"    internal void M()\n    {{\n{string.Concat(Enumerable.Repeat($"        M(); {comment}\n", count))}    }}\n");

        AssertRuleResult(createDocument(BaseListLength).TrimEnd());

        AssertCostGrowsLinearly($"a block with '{comment}' behind each statement", createDocument, BaseListLength);
    }

    /// <summary>
    /// Verifies that a parameter list with many parameters, the comma in front of each one but the first at the start of its
    /// line, is formatted at a cost in proportion to its length, and that every comma moves behind the parameter in front of it
    /// </summary>
    [TestMethod]
    public void ParameterListWithLeadingCommasGrowsLinearly()
    {
        AssertLeadingCommasMoveAtLinearCost("a parameter list whose commas start their lines",
                                            count => CreateClass($"    internal void M({CreateLeadingCommaList(count, "int p", "                    ")})\n    {{\n    }}\n"));
    }

    /// <summary>
    /// Verifies that an argument list with many arguments, the comma in front of each one but the first at the start of its line,
    /// is formatted at a cost in proportion to its length, and that every comma moves behind the argument in front of it
    /// </summary>
    [TestMethod]
    public void ArgumentListWithLeadingCommasGrowsLinearly()
    {
        AssertLeadingCommasMoveAtLinearCost("an argument list whose commas start their lines",
                                            count => CreateClass($"    internal void M(params int[] values)\n    {{\n        M({CreateLeadingCommaList(count, string.Empty, "          ")});\n    }}\n"));
    }

    /// <summary>
    /// Verifies that an array initializer with many elements, the comma in front of each one but the first at the start of its
    /// line, is formatted at a cost in proportion to its length, and that every comma moves behind the element in front of it
    /// </summary>
    [TestMethod]
    public void ArrayInitializerWithLeadingCommasGrowsLinearly()
    {
        AssertLeadingCommasMoveAtLinearCost("an array initializer whose commas start their lines",
                                            count => CreateMethodBody($"var values = new[]\n                     {{\n                         {CreateLeadingCommaList(count, string.Empty, "                       ")}\n                     }};\n\n        return values.Length;"));
    }

    /// <summary>
    /// Verifies that argument lists nested in lambda bodies around a lambda whose parameter list's only line break stands behind
    /// a parameter's attribute list cost at most a few times as much as the same lists around a lambda whose only line break
    /// stands between a parameter's type and its name, which the line-break phase also joins inside the element
    /// </summary>
    [TestMethod]
    public void ArgumentListsNestedAroundAnAttributedLambdaCostAboutAsMuchAsAroundAJoinedParameter()
    {
        AssertCostComparableToControl("argument lists nested around a lambda with a parameter attribute list ending a line",
                                      CreateArgumentListsNestedAroundLambda(LambdaNestingDepth, "[A]\n            int a"),
                                      CreateArgumentListsNestedAroundLambda(LambdaNestingDepth, "int\n            a"));
    }

    /// <summary>
    /// Verifies that a wrapped type parameter list whose every element holds an attribute argument with a member access split in
    /// front of its dot costs at most a few times as much as the same list whose member accesses are written on one line, which
    /// the line-break phase lays out alike
    /// </summary>
    [TestMethod]
    public void TypeParameterListWithSplitAttributeArgumentChainsCostsAboutAsMuchAsWithJoinedChains()
    {
        AssertCostComparableToControl("a wrapped type parameter list whose attribute arguments hold split member accesses",
                                      CreateTypeParameterListWithAttributeArguments(JoinedListLength, "int\n    .MaxValue"),
                                      CreateTypeParameterListWithAttributeArguments(JoinedListLength, "int.MaxValue"));
    }

    /// <summary>
    /// Verifies that a wrapped index list whose every element is a member access split in front of its dot costs at most a few
    /// times as much as the same list whose member accesses are written on one line, which the line-break phase lays out alike
    /// </summary>
    [TestMethod]
    public void IndexListWithSplitChainElementsCostsAboutAsMuchAsWithJoinedChains()
    {
        AssertCostComparableToControl("a wrapped index list whose elements are split member accesses",
                                      CreateIndexListOfMemberAccesses(JoinedListLength, "int\n            .MaxValue"),
                                      CreateIndexListOfMemberAccesses(JoinedListLength, "int.MaxValue"));
    }

    /// <summary>
    /// Verifies that type argument lists nested in their last element, each wrapped between its elements, cost at most a few times
    /// as much as the same lists written on one line
    /// </summary>
    [TestMethod]
    public void NestedWrappedTypeArgumentListsCostAboutAsMuchAsOnOneLine()
    {
        AssertCostComparableToControl("type argument lists nested in their last element, each wrapped",
                                      CreateNestedTypeArgumentLists(TypeArgumentNestingDepth, "\n            "),
                                      CreateNestedTypeArgumentLists(TypeArgumentNestingDepth, " "));
    }

    /// <summary>
    /// Verifies that wrapped index lists nested in their first element around a lambda with an attribute list of its own, which
    /// stays on the lambda's line, cost at most a few times as much as the same lists around a lambda whose only line break stands
    /// between a parameter's type and its name, which the line-break phase joins inside the element
    /// </summary>
    [TestMethod]
    public void IndexListsNestedAroundAnAttributedLambdaCostAboutAsMuchAsAroundAJoinedParameter()
    {
        AssertCostComparableToControl("wrapped index lists nested around a lambda with an attribute list",
                                      CreateIndexListsNestedAroundLambda(IndexNestingDepth, "[A] (int x) => x"),
                                      CreateIndexListsNestedAroundLambda(IndexNestingDepth, "(int\n            x) => x"));
    }

    /// <summary>
    /// Verifies that an <c>orderby</c> clause with one ordering per line, which the line-break phase joins onto one line, is formatted
    /// at a cost in proportion to the number of its orderings
    /// </summary>
    [TestMethod]
    public void OrderByClauseWithOneOrderingPerLineGrowsLinearly()
    {
        AssertCostGrowsLinearly("an orderby clause with one ordering per line",
                                count => CreateMethodReturning($"from y in xs orderby {CreateNumbers(count, ",\n            ")} select y"),
                                BaseListLength);
    }

    /// <summary>
    /// Verifies that queries nested in the first ordering of an <c>orderby</c> clause, each clause wrapped behind its comma, cost at
    /// most a few times as much as the same queries nested in a <c>where</c> clause wrapped behind its keyword, which the line-break
    /// phase joins onto one line as well
    /// </summary>
    [TestMethod]
    public void NestedOrderByClausesCostAboutAsMuchAsNestedWhereClauses()
    {
        AssertCostComparableToControl("queries nested in the first ordering of a wrapped orderby clause",
                                      CreateNestedQueries(QueryNestingDepth, "orderby ", ",\n            y"),
                                      CreateNestedQueries(QueryNestingDepth, "where\n            ", " > y"));
    }

    /// <summary>
    /// Verifies that queries on one line, each nested in the first clause of the one around it, cost at most a few times as much as the
    /// same queries with every clause on its own line already
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    public void NestedQueriesOnOneLineCostAboutAsMuchAsNestedQueriesOverSeveralLines()
    {
        AssertCostComparableToControl("queries on one line nested in the first clause of a query",
                                      CreateQueriesNestedInFromClauses(QueryNestingDepth, " "),
                                      CreateQueriesNestedInFromClauses(QueryNestingDepth, "\n            "));
    }

    /// <summary>
    /// Verifies that the growth assertion rejects work whose time grows with the square of the length while it allocates nothing,
    /// so the time guard still catches a cost the memory guard cannot see
    /// </summary>
    [TestMethod]
    public void GrowthAssertionRejectsTimeGrowingWithTheSquareOfTheLength()
    {
        const int baseLength = 100;
        const int largeLength = baseLength * GrowthFactor;

        // About two milliseconds for the base length, and sixty-four times as much for eight times the length
        var exception = Assert.ThrowsExactly<AssertFailedException>(() => AssertGrowthWithinBounds("Work whose time grows with the square of the length",
                                                                                                   () => () => Spin(baseLength * baseLength / 50),
                                                                                                   () => () => Spin(largeLength * largeLength / 50)));

        Assert.Contains("must take time in proportion to the length", exception.Message);
    }

    /// <summary>
    /// Verifies that the growth assertion rejects work whose allocated memory grows above <see cref="MaximumAllocationRatio"/> but
    /// below <see cref="MaximumTimeRatio"/>, so the memory guard keeps its own, closer bound
    /// </summary>
    [TestMethod]
    public void GrowthAssertionRejectsAllocationGrowingFasterThanItsBound()
    {
        const int baseLength = 100;
        const int largeLength = baseLength * GrowthFactor;

        // The length to the power of one and a half: about twenty-two times as much memory for eight times the length
        var exception = Assert.ThrowsExactly<AssertFailedException>(() => AssertGrowthWithinBounds("Work whose memory grows with the length to the power of one and a half",
                                                                                                   () => () => Allocate(baseLength
                                                                                                                        * (int)Math.Sqrt(baseLength)),
                                                                                                   () => () => Allocate(largeLength
                                                                                                                        * (int)Math.Sqrt(largeLength))));

        Assert.Contains("must allocate memory in proportion to the length", exception.Message);
    }

    /// <summary>
    /// Verifies that the control assertion rejects work that takes twice <see cref="MaximumControlTimeRatio"/> times the time of
    /// its control while it allocates nothing
    /// </summary>
    [TestMethod]
    public void ControlAssertionRejectsTimeManyTimesTheControls()
    {
        var exception = Assert.ThrowsExactly<AssertFailedException>(() => AssertCostWithinControlBounds("Work that takes sixteen times as long as its control",
                                                                                                        () => () => Spin(16 * 500),
                                                                                                        () => () => Spin(500)));

        Assert.Contains("must take about as much time as its control", exception.Message);
    }

    /// <summary>
    /// Verifies that the control assertion rejects work whose allocated memory exceeds its control's by more than
    /// <see cref="MaximumControlAllocationRatio"/> but less than <see cref="MaximumControlTimeRatio"/>, so the memory guard keeps
    /// its own, closer bound
    /// </summary>
    [TestMethod]
    public void ControlAssertionRejectsAllocationAboveItsBound()
    {
        var exception = Assert.ThrowsExactly<AssertFailedException>(() => AssertCostWithinControlBounds("Work that allocates six times as much memory as its control",
                                                                                                        () => () => Allocate(6 * 10_000),
                                                                                                        () => () => Allocate(10_000)));

        Assert.Contains("must allocate about as much memory as its control", exception.Message);
    }

    /// <summary>
    /// Verifies that array creations nested in the arguments of each other, each with a line break in front of its opening
    /// brace that is joined, cost at most a few times as much as the same array creations written on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-046")]
    public void ArrayCreationsNestedInArgumentsCostAboutAsMuchAsOnOneLine()
    {
        AssertCostComparableToControl("array creations nested in arguments, each with its brace on a line of its own",
                                      CreateNestedArrayCreations(TypeArgumentNestingDepth, "\n"),
                                      CreateNestedArrayCreations(TypeArgumentNestingDepth, " "));
    }

    /// <summary>
    /// Verifies that switch expressions that each switch on the one in front of them, each with a line break in front of its
    /// <c>switch</c> that is joined, are formatted at a cost in proportion to their number
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    public void SwitchExpressionsBehindEachOtherGrowLinearly()
    {
        AssertCostGrowsLinearly("switch expressions behind each other",
                                static count => CreateMethodReturning($"N(k{string.Concat(Enumerable.Repeat("\nswitch\n{\n_ => 1\n}", count))})"),
                                SwitchExpressionCount);
    }

    /// <summary>
    /// Verifies that loops nested in the unbraced bodies of each other, whose bodies all get braces, cost at most a few times as much
    /// as <c>if</c> statements nested in the same way, whose output has the same lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-001")]
    public void LoopsNestedInUnbracedBodiesCostAboutAsMuchAsNestedIfStatements()
    {
        AssertCostComparableToControl("loops nested in unbraced bodies",
                                      CreateNestedUnbracedBodies("while"),
                                      CreateNestedUnbracedBodies("if"));
    }

    /// <summary>
    /// Creates a document whose method holds statements nested in the unbraced body of each other, on one line
    /// </summary>
    /// <param name="keyword">The keyword of the statements</param>
    /// <returns>The source text, with LF line endings</returns>
    private static string CreateNestedUnbracedBodies(string keyword)
    {
        return CreateMethodBody($"{string.Concat(Enumerable.Repeat($"{keyword} (k > 0) ", StatementNestingDepth))}k--;\n\n        return k;");
    }

    /// <summary>
    /// Creates a document whose method calls itself with an argument list on one line
    /// </summary>
    /// <param name="count">The number of arguments</param>
    /// <returns>The source text, with LF line endings</returns>
    private static string CreateArgumentList(int count)
    {
        return CreateClass($"    internal void M(params int[] values)\n    {{\n        M({CreateNumbers(count, ", ")});\n    }}\n");
    }

    /// <summary>
    /// Creates a document whose class has a wrapped type parameter list, one element per line, every element of which holds an
    /// attribute with the given argument
    /// </summary>
    /// <param name="count">The number of type parameters</param>
    /// <param name="argument">The text of the attribute argument</param>
    /// <returns>The source text, with LF line endings</returns>
    private static string CreateTypeParameterListWithAttributeArguments(int count, string argument)
    {
        var parameters = string.Join(",\n    ", Enumerable.Range(0, count).Select(index => $"[A({argument})] T{index}"));

        return $"namespace N;\n\ninternal class A : System.Attribute\n{{\n    public A(int x)\n    {{\n    }}\n}}\n\ninternal class C<{parameters}>;\n";
    }

    /// <summary>
    /// Creates a document whose method reads a wrapped index list, one element per line, every element of which is the given member
    /// access
    /// </summary>
    /// <param name="count">The number of elements</param>
    /// <param name="element">The text of every element</param>
    /// <returns>The source text, with LF line endings</returns>
    private static string CreateIndexListOfMemberAccesses(int count, string element)
    {
        var elements = string.Join(",\n            ", Enumerable.Repeat(element, count));

        return CreateClass($"    internal int this[params int[] values] => values.Length;\n\n    internal int M()\n    {{\n        return this[{elements}];\n    }}\n");
    }

    /// <summary>
    /// Creates a document whose method declares a variable whose type holds type argument lists nested in their last element, each
    /// with the given text between its two elements
    /// </summary>
    /// <param name="depth">The number of nested type argument lists</param>
    /// <param name="separator">The text behind the comma of each list</param>
    /// <returns>The source text, with LF line endings</returns>
    private static string CreateNestedTypeArgumentLists(int depth, string separator)
    {
        var opening = string.Concat(Enumerable.Repeat($"System.Func<int,{separator}", depth));
        var closing = new string('>', depth);

        return CreateMethodBody($"{opening}int{closing} f = null;\n\n        return f == null ? 0 : 1;");
    }

    /// <summary>
    /// Creates a method that returns array creations nested in the arguments of each other
    /// </summary>
    /// <param name="depth">The nesting depth</param>
    /// <param name="separator">The text between the <c>new[]</c> and its opening brace</param>
    /// <returns>The source text, with LF line endings</returns>
    private static string CreateNestedArrayCreations(int depth, string separator)
    {
        return CreateMethodReturning($"{string.Concat(Enumerable.Repeat($"N(new[]{separator}{{ ", depth))}k{string.Concat(Enumerable.Repeat(" })", depth))}");
    }

    /// <summary>
    /// Creates a method that returns queries nested in a clause of each other
    /// </summary>
    /// <param name="depth">The nesting depth</param>
    /// <param name="front">The text of the clause in front of the nested query</param>
    /// <param name="behind">The text of the clause behind the nested query</param>
    /// <returns>The source text</returns>
    private static string CreateNestedQueries(int depth, string front, string behind)
    {
        return CreateMethodReturning($"{string.Concat(Enumerable.Repeat($"(from y in xs {front}", depth))}y{string.Concat(Enumerable.Repeat($"{behind} select y).First()", depth))}");
    }

    /// <summary>
    /// Creates a document whose method returns queries nested in the <c>from</c> clause of the one around each
    /// </summary>
    /// <param name="depth">The number of queries around the innermost sequence</param>
    /// <param name="gap">The text between two clauses</param>
    /// <returns>The source text, with LF line endings</returns>
    private static string CreateQueriesNestedInFromClauses(int depth, string gap)
    {
        return CreateMethodReturning($"{string.Concat(Enumerable.Repeat("from y in (", depth))}xs{string.Concat(Enumerable.Repeat($"){gap}where y > 0{gap}select y", depth))}");
    }

    /// <summary>
    /// Creates a document whose method reads index lists nested in their first element, each wrapped between its two elements, the
    /// innermost holding the given lambda
    /// </summary>
    /// <param name="depth">The number of index lists around the innermost one</param>
    /// <param name="lambda">The text of the lambda</param>
    /// <returns>The source text, with LF line endings</returns>
    private static string CreateIndexListsNestedAroundLambda(int depth, string lambda)
    {
        var opening = string.Concat(Enumerable.Repeat("this[", depth + 1));
        var closing = string.Concat(Enumerable.Repeat(",\n            1]", depth));
        var members = $"    internal int this[System.Func<int, int> f, int i] => i;\n\n    internal int this[int k, int i] => i;\n\n    internal int M()\n    {{\n        return {opening}{lambda}, 1]{closing};\n    }}\n";

        return CreateClass($"    internal class A : System.Attribute\n    {{\n    }}\n\n{members}");
    }

    /// <summary>
    /// Creates a document whose method holds argument lists nested in lambda bodies, the innermost holding a lambda with two
    /// parameters
    /// </summary>
    /// <param name="depth">The number of argument lists around the innermost one</param>
    /// <param name="firstParameter">The text of the lambda's first parameter</param>
    /// <returns>The source text, with LF line endings</returns>
    private static string CreateArgumentListsNestedAroundLambda(int depth, string firstParameter)
    {
        var opening = string.Concat(Enumerable.Range(0, depth).Select(index => $"M(x{index} => "));
        var closing = string.Concat(Enumerable.Repeat(", 1)", depth));

        return CreateMethodBody($"M({opening}N(({firstParameter}, int b) => a, 1){closing}, 1);\n\n        return k;");
    }

    /// <summary>
    /// Creates a list of the numbers from zero, each behind the given prefix and on a line of its own, with the comma in front of
    /// each element but the first at the start of the element's line
    /// </summary>
    /// <param name="count">The number of elements</param>
    /// <param name="prefix">The text in front of the number of each element</param>
    /// <param name="indentation">The whitespace in front of the comma on each later line</param>
    /// <returns>The list, with LF line endings</returns>
    private static string CreateLeadingCommaList(int count, string prefix, string indentation)
    {
        return string.Join($"\n{indentation}, ", Enumerable.Range(0, count).Select(index => $"{prefix}{index}"));
    }

    /// <summary>
    /// Creates a document whose class holds the given members
    /// </summary>
    /// <param name="members">The members, each line ended with a line feed and indented by four spaces</param>
    /// <returns>The source text, with LF line endings</returns>
    private static string CreateClass(string members)
    {
        return $"namespace N;\n\ninternal class C\n{{\n{members}}}\n";
    }

    /// <summary>
    /// Creates a document whose class holds one method returning an <see langword="int"/> with the given body
    /// </summary>
    /// <param name="statements">The statements of the method, the first one without indentation</param>
    /// <returns>The source text, with LF line endings</returns>
    private static string CreateMethodBody(string statements)
    {
        return CreateClass($"    internal int M(int k)\n    {{\n        {statements}\n    }}\n");
    }

    /// <summary>
    /// Creates a document whose class holds one method that returns the given expression
    /// </summary>
    /// <param name="expression">The expression</param>
    /// <returns>The source text, with LF line endings</returns>
    private static string CreateMethodReturning(string expression)
    {
        return CreateMethodBody($"return {expression};");
    }

    /// <summary>
    /// Creates the numbers from zero, separated by the given text
    /// </summary>
    /// <param name="count">The number of numbers</param>
    /// <param name="separator">The text between two numbers</param>
    /// <returns>The numbers</returns>
    private static string CreateNumbers(int count, string separator)
    {
        return string.Join(separator, Enumerable.Range(0, count));
    }

    /// <summary>
    /// Creates a chain of conditionals, each nested directly in the false branch of the one before, on one line
    /// </summary>
    /// <param name="depth">The number of conditionals</param>
    /// <returns>The expression</returns>
    private static string CreateFalseBranchChain(int depth)
    {
        return $"{string.Join(" : ", Enumerable.Range(0, depth).Select(index => $"k == {index} ? {index}"))} : -1";
    }

    /// <summary>
    /// Creates a chain of conditionals, each nested directly in the true branch of the one before, on one line
    /// </summary>
    /// <param name="depth">The number of conditionals</param>
    /// <returns>The expression</returns>
    private static string CreateTrueBranchChain(int depth)
    {
        return $"{string.Concat(Enumerable.Range(0, depth).Select(index => $"k > {index} ? "))}0{string.Concat(Enumerable.Range(0, depth).Select(index => $" : {index}"))}";
    }

    /// <summary>
    /// Creates a document with a method that returns a chain of conditionals, each nested directly in the false branch of the one
    /// before, with one false branch per line
    /// </summary>
    /// <param name="depth">The number of conditionals</param>
    /// <returns>The source text, with LF line endings</returns>
    private static string CreateFalseBranchChainOnePerLine(int depth)
    {
        var branches = string.Concat(Enumerable.Range(1, depth - 1).Select(index => $"\n               : k == {index} ? {index}"));

        return CreateMethodReturning($"k == 0 ? 0{branches}\n               : -1");
    }

    /// <summary>
    /// Creates a document with a method that returns a chain of conditionals, each nested in parentheses in the false branch of
    /// the one before
    /// </summary>
    /// <param name="depth">The number of conditionals</param>
    /// <returns>The source text, with LF line endings</returns>
    private static string CreateParenthesizedChain(int depth)
    {
        return CreateMethodReturning($"{string.Concat(Enumerable.Range(0, depth).Select(index => $"k == {index} ? {index} : ("))}-1{new string(')', depth)}");
    }

    /// <summary>
    /// Creates a document with a method that holds an array initializer with sixteen elements per line
    /// </summary>
    /// <param name="count">The number of elements</param>
    /// <returns>The source text, with LF line endings</returns>
    private static string CreateWrappedArrayInitializer(int count)
    {
        var lines = Enumerable.Range(0, (count + 15) / 16)
                              .Select(line => $"                {string.Join(", ", Enumerable.Range(line * 16, Math.Min(16, count - (line * 16))))}");
        var elements = string.Join(",\n", lines);

        return CreateMethodBody($"var values = new[]\n                     {{\n{elements}\n                     }};\n\n        return values.Length;");
    }

    /// <summary>
    /// Gets the shorter of two time spans
    /// </summary>
    /// <param name="first">The first time span</param>
    /// <param name="second">The second time span</param>
    /// <returns>The shorter time span</returns>
    private static TimeSpan Min(TimeSpan first, TimeSpan second)
    {
        return first < second ? first : second;
    }

    /// <summary>
    /// Spins the processor for the given number of units of work without allocating memory
    /// </summary>
    /// <param name="units">The number of units of <see cref="SpinIterationsPerUnit"/> iterations each</param>
    /// <returns>The value computed, returned from a method that is never inlined so the compiler cannot drop the work</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static long Spin(int units)
    {
        var value = 0L;
        var iterations = (long)units * SpinIterationsPerUnit;

        for (var iteration = 0L; iteration < iterations; iteration++)
        {
            value = (value * 31) + iteration;
        }

        return value;
    }

    /// <summary>
    /// Allocates an array of the given number of bytes
    /// </summary>
    /// <param name="length">The number of bytes</param>
    private static void Allocate(int length)
    {
        GC.KeepAlive(new byte[length]);
    }

    /// <summary>
    /// Prepares the work and runs it the given number of times in a row, and returns, per run, the memory the running thread
    /// allocated, the processor time the process used, and the wall-clock time that passed. The formatter recurses once per
    /// nesting level, so <see cref="LargeStackThread"/> runs the work, together with the reading of its cost: the allocated
    /// memory is counted per thread
    /// </summary>
    /// <param name="prepare">Prepares the work outside the measurement and returns it</param>
    /// <param name="repetitions">How often the work runs</param>
    /// <returns>The cost of one run</returns>
    private static (long AllocatedBytes, TimeSpan ProcessorTime, TimeSpan Elapsed) Measure(Func<Action> prepare, int repetitions)
    {
        return LargeStackThread.Run(() =>
                                    {
                                        var work = prepare();
                                        var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
                                        var processorTimeBefore = Environment.CpuUsage.TotalTime;
                                        var stopwatch = Stopwatch.StartNew();

                                        for (var repetition = 0; repetition < repetitions; repetition++)
                                        {
                                            work();
                                        }

                                        stopwatch.Stop();

                                        var processorTime = Environment.CpuUsage.TotalTime - processorTimeBefore;
                                        var allocated = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;

                                        return (allocated / repetitions, processorTime / repetitions, stopwatch.Elapsed / repetitions);
                                    });
    }

    /// <summary>
    /// Creates the preparation of a formatting of the document: it parses the document outside the measurement and returns the
    /// formatting of the parsed tree
    /// </summary>
    /// <param name="text">The source text</param>
    /// <param name="maximumLineLength">The maximum line length</param>
    /// <returns>The preparation</returns>
    private Func<Action> PrepareFormatting(string text, int maximumLineLength = FormatterPass.DefaultMaximumLineLength)
    {
        return () =>
               {
                   var tree = CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken);

                   tree.GetRoot(TestContext.CancellationToken);

                   return () =>
                          {
                              var result = ReihitsuFormatter.FormatSyntaxTree(tree,
                                                                              maximumLineLength,
                                                                              cancellationToken: TestContext.CancellationToken);

                              Assert.IsNull(result.Unsupported, $"The input must not be refused: {result.Unsupported?.Reason}");
                          };
               };
    }

    /// <summary>
    /// Formats the document of the base size once under LF and CRLF line endings and asserts that no line of the output starts
    /// with a comma, so the input reaches the move of every comma behind the element in front of it, then asserts with
    /// <see cref="AssertCostGrowsLinearly"/> that the cost grows in proportion to the length
    /// </summary>
    /// <param name="description">What the input holds, for the message</param>
    /// <param name="createDocument">Creates the document, with LF line endings, for a given number of elements</param>
    private void AssertLeadingCommasMoveAtLinearCost(string description, Func<int, string> createDocument)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var endingName = DescribeLineEnding(endOfLine);
            var tree = CSharpSyntaxTree.ParseText(NormalizeLineEndings(createDocument(BaseListLength), endOfLine),
                                                  cancellationToken: TestContext.CancellationToken);
            var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken);

            Assert.IsNull(result.Unsupported,
                          $"Formatting {description} under {endingName} line endings must not be refused: {result.Unsupported?.Reason}");

            var output = result.Output.GetText(TestContext.CancellationToken).ToString();
            var linesStartingWithComma = output.Split(endOfLine).Count(line => line.TrimStart().StartsWith(','));

            Assert.AreEqual(0,
                            linesStartingWithComma,
                            $"Formatting {description} under {endingName} line endings must move every comma behind the element in front of it.");
        }

        AssertCostGrowsLinearly(description, createDocument, BaseListLength);
    }

    /// <summary>
    /// Formats the document of the base size once under LF and CRLF line endings and asserts that the wrap by width adds the
    /// expected number of lines, then asserts with <see cref="AssertCostGrowsLinearly"/> that the cost grows in proportion to the
    /// length
    /// </summary>
    /// <param name="description">What the input holds, for the message</param>
    /// <param name="createDocument">Creates the document, with LF line endings, for a given number of elements</param>
    /// <param name="baseLength">The length of the base input</param>
    /// <param name="addedLines">The number of lines the wrap adds to the base input</param>
    private void AssertWrapGrowsLinearly(string description, Func<int, string> createDocument, int baseLength, int addedLines)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var tree = CSharpSyntaxTree.ParseText(NormalizeLineEndings(createDocument(baseLength), endOfLine),
                                                  cancellationToken: TestContext.CancellationToken);
            var kept = ReihitsuFormatter.FormatSyntaxTree(tree, int.MaxValue, cancellationToken: TestContext.CancellationToken)
                                        .Output
                                        .GetText(TestContext.CancellationToken);
            var wrapped = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken)
                                           .Output
                                           .GetText(TestContext.CancellationToken);

            Assert.AreEqual(kept.Lines.Count + addedLines,
                            wrapped.Lines.Count,
                            $"Formatting {description} under {DescribeLineEnding(endOfLine)} line endings must put every element on its own line.");
        }

        AssertCostGrowsLinearly(description, createDocument, baseLength);
    }

    /// <summary>
    /// Formats the document of the base size and the document <see cref="GrowthFactor"/> times as large, under LF and CRLF line
    /// endings, and asserts their cost with <see cref="AssertGrowthWithinBounds"/>
    /// </summary>
    /// <param name="description">What the input holds, for the message</param>
    /// <param name="createDocument">Creates the document, with LF line endings, for a given length</param>
    /// <param name="baseLength">The length of the base input</param>
    /// <param name="maximumLineLength">The maximum line length</param>
    private void AssertCostGrowsLinearly(string description,
                                         Func<int, string> createDocument,
                                         int baseLength,
                                         int maximumLineLength = FormatterPass.DefaultMaximumLineLength)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var baseText = NormalizeLineEndings(createDocument(baseLength), endOfLine);
            var largeText = NormalizeLineEndings(createDocument(baseLength * GrowthFactor), endOfLine);

            AssertGrowthWithinBounds($"Formatting {description} of lengths {baseLength} and {baseLength * GrowthFactor} under {DescribeLineEnding(endOfLine)} line endings",
                                     PrepareFormatting(baseText, maximumLineLength),
                                     PrepareFormatting(largeText, maximumLineLength));
        }
    }

    /// <summary>
    /// Measures the work of the base size and the work <see cref="GrowthFactor"/> times as large, and asserts that the allocated
    /// memory grows by no more than <see cref="MaximumAllocationRatio"/> and the time by no more than
    /// <see cref="MaximumTimeRatio"/>. Each sample of the base size runs its work <see cref="GrowthFactor"/> times in a row, so a
    /// sample of either size lasts about as long when the cost is in proportion to the length, and a pause of the machine weighs
    /// on both alike. The samples of the two sizes alternate, and the cheapest of each size counts. The time counts as grown only
    /// when both the processor time and the wall-clock time have grown: the processor time ignores the time other processes take
    /// from the machine, the wall-clock time ignores work the runtime does on other threads, and a cost with the square of the
    /// length raises both. Neither shields the ratio from load entirely, which is why the bound on the time lies above the bound
    /// on the memory
    /// </summary>
    /// <param name="subject">What is measured, for the message</param>
    /// <param name="prepareBase">Prepares the work of the base size</param>
    /// <param name="prepareLarge">Prepares the work <see cref="GrowthFactor"/> times as large</param>
    private void AssertGrowthWithinBounds(string subject, Func<Action> prepareBase, Func<Action> prepareLarge)
    {
        Measure(prepareBase, GrowthFactor);

        var baseBytes = long.MaxValue;
        var largeBytes = long.MaxValue;
        var baseProcessorTime = TimeSpan.MaxValue;
        var largeProcessorTime = TimeSpan.MaxValue;
        var baseElapsed = TimeSpan.MaxValue;
        var largeElapsed = TimeSpan.MaxValue;
        var byteRatio = double.MaxValue;
        var processorTimeRatio = double.MaxValue;
        var elapsedRatio = double.MaxValue;

        for (var round = 1; round <= MaximumRounds; round++)
        {
            var baseCost = Measure(prepareBase, GrowthFactor);
            var largeCost = Measure(prepareLarge, 1);

            baseBytes = Math.Min(baseBytes, baseCost.AllocatedBytes);
            largeBytes = Math.Min(largeBytes, largeCost.AllocatedBytes);
            baseProcessorTime = Min(baseProcessorTime, baseCost.ProcessorTime);
            largeProcessorTime = Min(largeProcessorTime, largeCost.ProcessorTime);
            baseElapsed = Min(baseElapsed, baseCost.Elapsed);
            largeElapsed = Min(largeElapsed, largeCost.Elapsed);
            byteRatio = (double)largeBytes / Math.Max(1, baseBytes);
            processorTimeRatio = (double)largeProcessorTime.Ticks / Math.Max(1, baseProcessorTime.Ticks);
            elapsedRatio = (double)largeElapsed.Ticks / Math.Max(1, baseElapsed.Ticks);

            if (round >= MinimumRounds
                && byteRatio <= MaximumAllocationRatio
                && Math.Min(processorTimeRatio, elapsedRatio) <= MaximumTimeRatio)
            {
                break;
            }
        }

        var times = $"processor time {baseProcessorTime.TotalMilliseconds:F1} ms and {largeProcessorTime.TotalMilliseconds:F1} ms (ratio {processorTimeRatio:F1}), wall-clock time {baseElapsed.TotalMilliseconds:F1} ms and {largeElapsed.TotalMilliseconds:F1} ms (ratio {elapsedRatio:F1})";

        TestContext.WriteLine($"{subject}: allocated {baseBytes / 1e6:F1} MB and {largeBytes / 1e6:F1} MB (ratio {byteRatio:F1}), {times}");

        Assert.IsLessThanOrEqualTo(MaximumAllocationRatio,
                                   byteRatio,
                                   $"{subject} must allocate memory in proportion to the length: {baseBytes / 1e6:F1} MB and {largeBytes / 1e6:F1} MB, a ratio of {byteRatio:F1}.");
        Assert.IsLessThanOrEqualTo(MaximumTimeRatio,
                                   Math.Min(processorTimeRatio, elapsedRatio),
                                   $"{subject} must take time in proportion to the length: {times}.");
    }

    /// <summary>
    /// Formats the document and its control document, under LF and CRLF line endings, and asserts their cost with
    /// <see cref="AssertCostWithinControlBounds"/>. Both are formatted without a maximum line length: the wrap by width lays a
    /// document out again after each repetition (FMT-PIPE-042), and these inputs are about the cost of one layout
    /// </summary>
    /// <param name="description">What the input holds, for the message</param>
    /// <param name="text">The document, with LF line endings</param>
    /// <param name="controlText">The control document of the same size, with LF line endings</param>
    private void AssertCostComparableToControl(string description, string text, string controlText)
    {
        foreach (var endOfLine in _lineEndings)
        {
            AssertCostWithinControlBounds($"Formatting {description} under {DescribeLineEnding(endOfLine)} line endings",
                                          PrepareFormatting(NormalizeLineEndings(text, endOfLine), int.MaxValue),
                                          PrepareFormatting(NormalizeLineEndings(controlText, endOfLine), int.MaxValue));
        }
    }

    /// <summary>
    /// Measures the work and its control work, and asserts that the allocated memory of the work exceeds the control's by no
    /// more than <see cref="MaximumControlAllocationRatio"/> and its time by no more than <see cref="MaximumControlTimeRatio"/>.
    /// The samples of the two alternate, and the cheapest of each counts; the time counts as exceeded only when both the
    /// processor time and the wall-clock time are
    /// </summary>
    /// <param name="subject">What is measured, for the message</param>
    /// <param name="prepare">Prepares the work</param>
    /// <param name="prepareControl">Prepares the control work</param>
    private void AssertCostWithinControlBounds(string subject, Func<Action> prepare, Func<Action> prepareControl)
    {
        Measure(prepare, 1);
        Measure(prepareControl, 1);

        var bytes = long.MaxValue;
        var controlBytes = long.MaxValue;
        var processorTime = TimeSpan.MaxValue;
        var controlProcessorTime = TimeSpan.MaxValue;
        var elapsed = TimeSpan.MaxValue;
        var controlElapsed = TimeSpan.MaxValue;
        var byteRatio = double.MaxValue;
        var processorTimeRatio = double.MaxValue;
        var elapsedRatio = double.MaxValue;

        for (var round = 1; round <= MaximumRounds; round++)
        {
            var cost = Measure(prepare, 1);
            var controlCost = Measure(prepareControl, 1);

            bytes = Math.Min(bytes, cost.AllocatedBytes);
            controlBytes = Math.Min(controlBytes, controlCost.AllocatedBytes);
            processorTime = Min(processorTime, cost.ProcessorTime);
            controlProcessorTime = Min(controlProcessorTime, controlCost.ProcessorTime);
            elapsed = Min(elapsed, cost.Elapsed);
            controlElapsed = Min(controlElapsed, controlCost.Elapsed);
            byteRatio = (double)bytes / Math.Max(1, controlBytes);
            processorTimeRatio = (double)processorTime.Ticks / Math.Max(1, controlProcessorTime.Ticks);
            elapsedRatio = (double)elapsed.Ticks / Math.Max(1, controlElapsed.Ticks);

            if (round >= MinimumRounds
                && byteRatio <= MaximumControlAllocationRatio
                && Math.Min(processorTimeRatio, elapsedRatio) <= MaximumControlTimeRatio)
            {
                break;
            }
        }

        var times = $"processor time {processorTime.TotalMilliseconds:F1} ms against {controlProcessorTime.TotalMilliseconds:F1} ms (ratio {processorTimeRatio:F1}), wall-clock time {elapsed.TotalMilliseconds:F1} ms against {controlElapsed.TotalMilliseconds:F1} ms (ratio {elapsedRatio:F1})";

        TestContext.WriteLine($"{subject}: allocated {bytes / 1e6:F1} MB against {controlBytes / 1e6:F1} MB (ratio {byteRatio:F1}), {times}");

        Assert.IsLessThanOrEqualTo(MaximumControlAllocationRatio,
                                   byteRatio,
                                   $"{subject} must allocate about as much memory as its control: {bytes / 1e6:F1} MB against {controlBytes / 1e6:F1} MB, a ratio of {byteRatio:F1}.");
        Assert.IsLessThanOrEqualTo(MaximumControlTimeRatio,
                                   Math.Min(processorTimeRatio, elapsedRatio),
                                   $"{subject} must take about as much time as its control: {times}.");
    }

    #endregion // Methods
}
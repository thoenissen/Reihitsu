using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Structural;

/// <summary>
/// Tests the final output of the formatter for attribute lists that the structural transforms split (FMT-STRUCT-028) or
/// merge (FMT-STRUCT-029), and for accessor attribute lists whose shape follows their accessor list (FMT-BREAK-032), under LF
/// and CRLF line endings and for a second pass
/// </summary>
[TestClass]
public class AttributeListStructuralFinalOutputTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the first example of FMT-STRUCT-028: lists of the compilation unit, a method, and a property are split, and
    /// created lists keep their specifier
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-028")]
    public void SplitExampleOfTheRequirement()
    {
        const string input = """
                             [assembly: A, B]

                             class C
                             {
                                 [method: A, B] [C] void M() { }

                                 [A, B] int P { get; set; }
                             }
                             """;
        const string expected = """
                                [assembly: A]
                                [assembly: B]

                                class C
                                {
                                    [method: A]
                                    [method: B]
                                    [C]
                                    void M()
                                    {
                                    }

                                    [A]
                                    [B]
                                    int P { get; set; }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the second example of FMT-STRUCT-028 and the first visible output change of the change: a line break behind
    /// the comma or behind the original <c>[</c> settles in one pass, and a line break in front of the comma or a blank line
    /// behind it is dropped
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-028")]
    public void LineBreaksBetweenTwoAttributesAreDroppedWithTheComma()
    {
        const string input = """
                             class C
                             {
                                 [A,
                                  B] void M() { }

                                 [A
                                  , B] void N() { }

                                 [A,

                                  B] void O() { }

                                 [
                                     A, B] void P() { }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    [A]
                                    [B]
                                    void M()
                                    {
                                    }

                                    [A]
                                    [B]
                                    void N()
                                    {
                                    }

                                    [A]
                                    [B]
                                    void O()
                                    {
                                    }

                                    [A]
                                    [B]
                                    void P()
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break behind the comma settles in one pass for a list behind a comment line, a type, and a local
    /// function as well
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-028")]
    public void LineBreakBehindTheCommaSettlesInOnePassOnEveryOwner()
    {
        const string input = """
                             [A,
                              B] class C
                             {
                                 // about M
                                 [A,
                                     B] void M()
                                 {
                                     [A,
                                      B] void L() { }
                                 }
                             }
                             """;
        const string expected = """
                                [A]
                                [B]
                                class C
                                {
                                    // about M
                                    [A]
                                    [B]
                                    void M()
                                    {
                                        [A]
                                        [B]
                                        void L()
                                        {
                                        }
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that whitespace on either side of the comma and inside an attribute's arguments does not stay inside a created
    /// list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-028")]
    public void WhitespaceAroundTheCommaIsDropped()
    {
        const string input = """
                             class C
                             {
                                 [A , B] void M() { }

                                 [Obsolete( "x" ) , B( 1 )] void N() { }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    [A]
                                    [B]
                                    void M()
                                    {
                                    }

                                    [Obsolete("x")]
                                    [B(1)]
                                    void N()
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a list with a comment between its brackets stays one list, also a single-line and a documentation
    /// comment, because no created list could take the comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-028")]
    public void ListWithACommentBetweenItsBracketsIsNotSplit()
    {
        const string input = """
                             class C
                             {
                                 [A /* c */, B]
                                 void M()
                                 {
                                 }

                                 [A, // c
                                  B]
                                 void N()
                                 {
                                 }
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a list with a preprocessor directive between its brackets stays one list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-028")]
    public void ListWithADirectiveBetweenItsBracketsIsNotSplit()
    {
        const string input = """
                             class C
                             {
                                 [A,
                             #if DEBUG
                                  B,
                             #endif
                                  C]
                                 void M()
                                 {
                                 }
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a list whose specifier names no target the compiler knows stays one list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-028")]
    public void ListWithAnUnknownSpecifierIsNotSplit()
    {
        const string input = """
                             class C
                             {
                                 [unknown: A, B]
                                 void M()
                                 {
                                 }
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a list with a comment in front of it, a documentation comment in front of it, or a comment behind it is
    /// split, and the comments keep their place
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-028")]
    public void ListWithACommentAroundItIsSplit()
    {
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// M
                                 /// </summary>
                                 [A, B] void M() { }

                                 // about N
                                 [A, B] // tail
                                 void N() { }

                                 /* lead */ [A, B] void O() { }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// M
                                    /// </summary>
                                    [A]
                                    [B]
                                    void M()
                                    {
                                    }

                                    // about N
                                    [A]
                                    [B] // tail
                                    void N()
                                    {
                                    }

                                    /* lead */ [A]
                                    [B]
                                    void O()
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a list led by a <c>#region</c> or an active <c>#if</c> directive, a list inside an active <c>#if</c>
    /// block, and a list in front of an active <c>#if</c> directive are split, because no directive lies between the list's
    /// brackets
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-028")]
    public void ListNextToADirectiveOutsideItsBracketsIsSplit()
    {
        const string input = """
                             class C
                             {
                                 #region R

                                 [A, B]
                                 void O()
                                 {
                                 }

                                 #endregion // R

                             #if true
                                 [A, B]
                             #endif
                                 void M()
                                 {
                                 }

                             #if true
                                 [A, B]
                                 void N()
                                 {
                                 }
                             #endif

                                 [A, B]
                             #if true
                                 void P()
                                 {
                                 }
                             #endif
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    #region R

                                    [A]
                                    [B]
                                    void O()
                                    {
                                    }

                                    #endregion // R

                                #if true
                                    [A]
                                    [B]
                                #endif
                                    void M()
                                    {
                                    }

                                #if true
                                    [A]
                                    [B]
                                    void N()
                                    {
                                    }
                                #endif

                                    [A]
                                    [B]
                                #if true
                                    void P()
                                    {
                                    }
                                #endif
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the split of a field's list and the split of the field into one declaration per declarator give every
    /// declaration its own lists
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-028")]
    public void SplitListOfAFieldWithSeveralDeclarators()
    {
        const string input = """
                             class C
                             {
                                 [A, B] int a, b;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    [A]
                                    [B]
                                    int a;
                                    [A]
                                    [B]
                                    int b;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break in front of the original <c>]</c>, which does not separate two attributes and stays in the
    /// last created list, is joined there (FMT-BREAK-068)
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-028")]
    [Requirement("FMT-BREAK-068")]
    public void LineBreakInFrontOfTheClosingBracketIsJoinedInTheLastCreatedList()
    {
        const string input = """
                             class C
                             {
                                 [A, B
                                 ] void M() { }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    [A]
                                    [B]
                                    void M()
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that whitespace in front of the original <c>]</c>, with and without a target specifier and next to whitespace
    /// behind <c>[</c> and around the comma, keeps the output of the formatter; FMT-STRUCT-028 leaves the whitespace in front
    /// of the original <c>]</c> outside its requirement, so this pins today's output and decides no layout
    /// </summary>
    [TestMethod]
    public void WhitespaceInFrontOfTheClosingBracketKeepsItsOutput()
    {
        const string input = """
                             class C
                             {
                                 [A, B ] void M() { }

                                 [ A , B ] void N() { }

                                 [method: A, B ] void O() { }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    [A]
                                    [B]
                                    void M()
                                    {
                                    }

                                    [A]
                                    [B]
                                    void N()
                                    {
                                    }

                                    [method: A]
                                    [method: B]
                                    void O()
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that whitespace and a line break in front of the original <c>]</c> of an accessor's list, in an accessor list
    /// laid out over several lines, are removed from the last created list: the whitespace by the split, the line break by the
    /// join of FMT-BREAK-068
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-032")]
    [Requirement("FMT-BREAK-068")]
    public void AccessorTriviaInFrontOfTheClosingBracketIsRemoved()
    {
        const string input = """
                             class C
                             {
                                 int G
                                 {
                                     [C, D ] get;
                                     [E, F
                                     ] set;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int G
                                    {
                                        [C]
                                        [D]
                                        get;
                                        [E]
                                        [F]
                                        set;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a list with a comment behind its <c>[</c> or in front of its <c>]</c>, or a directive behind its
    /// <c>[</c>, stays one list, because no created list could take the comment or the directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-028")]
    public void ListWithACommentOrDirectiveNextToABracketIsNotSplit()
    {
        const string input = """
                             class C
                             {
                                 [/* c */ A, B]
                                 void M()
                                 {
                                 }

                                 [A, B /* c */]
                                 void N()
                                 {
                                 }

                                 [
                             #pragma warning disable CS0001
                                     A, B]
                                 void O()
                                 {
                                 }
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that an attribute written three times in one list, twice with the same text, becomes three lists in the
    /// written order
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-028")]
    public void SameAttributeWrittenThreeTimesIsSplitInItsOrder()
    {
        const string input = """
                             class C
                             {
                                 [R(1), R(2), R(1)] void M() { }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    [R(1)]
                                    [R(2)]
                                    [R(1)]
                                    void M()
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the first example of FMT-STRUCT-029: the lists of each target of a parameter and a type parameter are merged,
    /// a comment between the lists blocks the merge, and a <c>type:</c> list is not merged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    public void MergeExampleOfTheRequirement()
    {
        const string input = """
                             record R([A] [property: B] [C] [property: D] int Id);

                             class C<[A] [B] T>
                             {
                                 void M([A] [B] int a, [A] /* c */ [B] int b, [param: A] [B] int c, [type: A] [B] int d) { }
                             }
                             """;
        const string expected = """
                                record R([A, C] [property: B, D] int Id);

                                class C<[A, B] T>
                                {
                                    void M([A, B] int a, [A] /* c */ [B] int b, [param: A, B] int c, [type: A] [B] int d)
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the second example of FMT-STRUCT-029: the line break the merge keeps in the stretch it rewrites, also one
    /// between two attributes of the first list, is joined by the line-break phase and leaves the parameter list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    [Requirement("FMT-BREAK-062")]
    public void LineBreakBetweenMergedListsLeavesTheParameterListOnOneLine()
    {
        const string input = """
                             class C
                             {
                                 void P([A]
                                        [B] int x, int y) { }

                                 void Q([A] [B]
                                        int x, int y) { }

                                 void S([A,
                                         C] [B] int x, int y) { }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void P([A, B] int x, int y)
                                    {
                                    }

                                    void Q([A, B] int x, int y)
                                    {
                                    }

                                    void S([A, C, B] int x, int y)
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break between the merged lists of a record parameter, also one behind a list of another target,
    /// leaves the record's parameter list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    [Requirement("FMT-BREAK-062")]
    public void LineBreakBetweenMergedListsLeavesARecordParameterListOnOneLine()
    {
        const string input = """
                             record R([A]
                                      [B] int X, int Y);

                             record R2([A]
                                       [property: B] [C] int X, int Y);
                             """;
        const string expected = """
                                record R([A, B] int X, int Y);

                                record R2([A, C] [property: B] int X, int Y);
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break between the merged lists of a local function parameter leaves its parameter list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    [Requirement("FMT-BREAK-062")]
    public void LineBreakBetweenMergedListsLeavesALocalFunctionParameterListOnOneLine()
    {
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     void L([A]
                                            [B] int x, int y) { }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        void L([A, B] int x, int y)
                                        {
                                        }
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break between the merged lists of a lambda parameter inside an argument list leaves the lambda's
    /// parameter list and the argument list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    [Requirement("FMT-BREAK-062")]
    public void LineBreakBetweenMergedListsLeavesALambdaParameterListOnOneLine()
    {
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     Use(([A]
                                          [B] int x, int y) => x, 1);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        Use(([A, B] int x, int y) => x, 1);
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the attribute list of a lambda with several attributes is not split and stays on the lambda's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    [Requirement("FMT-BREAK-027")]
    public void LambdaAttributeListWithSeveralAttributesIsNotSplit()
    {
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var f = [A, B] (int x) => x;
                                 }
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a line break between the merged lists of a type parameter is joined with the rest of its list, and that
    /// the same line break in an indexer parameter, which the phase joins, does not keep the indexer's parameter list from
    /// being joined onto one line in one pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    [Requirement("FMT-BREAK-058")]
    public void LineBreakBetweenMergedListsOfBracketedListsIsJoined()
    {
        const string input = """
                             class G<[A]
                                     [B] T, U>
                             {
                                 int this[[A]
                                          [B] int i, int j] => i;
                             }
                             """;
        const string expected = """
                                class G<[A, B] T, U>
                                {
                                    int this[[A, B] int i, int j] => i;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the lists of a single parameter written over several lines, a blank line included, are merged onto the
    /// parameter's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    public void MergedListsOfASingleParameterAreJoinedOntoItsLine()
    {
        const string input = """
                             class C
                             {
                                 void Q([A]
                                        [B] int x) { }

                                 void S([First]
                                        [Second]

                                        int id) { }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void Q([A, B] int x)
                                    {
                                    }

                                    void S([First, Second] int id)
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment in front of the first list of a parameter does not block the merge
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    public void CommentInFrontOfTheFirstListDoesNotBlockTheMerge()
    {
        const string input = """
                             class C
                             {
                                 void M(/* c */ [A] [B] int a)
                                 {
                                 }
                             }
                             """;

        AssertSecondPassIsStable(input);

        foreach (var endOfLine in _lineEndings)
        {
            var output = FormatOnce(input, endOfLine);

            Assert.Contains("[A, B] int a", output, $"Under {DescribeLineEnding(endOfLine)} line endings:{Environment.NewLine}{output}");
            Assert.Contains("/* c */", output, $"Under {DescribeLineEnding(endOfLine)} line endings:{Environment.NewLine}{output}");
        }
    }

    /// <summary>
    /// Verifies that a comment that leads the parameter's type behind its lists blocks the merge
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    public void CommentLeadingTheTokenBehindTheListsBlocksTheMerge()
    {
        const string input = """
                             class C
                             {
                                 void M([A] [B] /* c */ int a)
                                 {
                                 }
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a directive that leads the first list of a parameter blocks the merge, so the directive keeps its own line
    /// in front of both lists
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    public void DirectiveLeadingTheFirstListBlocksTheMerge()
    {
        const string input = """
                             class C
                             {
                                 void M(int x,
                             #pragma warning disable CS0618
                                        [A] [B] int a)
                                 {
                                 }
                             }
                             """;

        AssertSecondPassIsStable(input);

        foreach (var endOfLine in _lineEndings)
        {
            var output = FormatOnce(input, endOfLine);
            var description = $"Under {DescribeLineEnding(endOfLine)} line endings:{Environment.NewLine}{output}";

            AssertInOrder(output, description, $"void M(int x,{endOfLine}", $"#pragma warning disable CS0618{endOfLine}", "[A] [B] int a)");
        }
    }

    /// <summary>
    /// Verifies that a documentation comment between the lists of a parameter blocks the merge, so both lists and the comment
    /// between them survive. The comment's own layout is not asserted: the documentation-comment phase normalizes its XML and
    /// the blank-line phase separates it from the first list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    public void DocumentationCommentBetweenTheListsBlocksTheMerge()
    {
        const string input = """
                             class C
                             {
                                 void M([A]
                                        /// <summary>x</summary>
                                        [B] int p)
                                 {
                                 }
                             }
                             """;

        AssertSecondPassIsStable(input);

        foreach (var endOfLine in _lineEndings)
        {
            var output = FormatOnce(input, endOfLine);
            var description = $"Under {DescribeLineEnding(endOfLine)} line endings:{Environment.NewLine}{output}";

            Assert.DoesNotContain("[A, B]", output, description);
            AssertInOrder(output, description, "void M([A]", "/// <summary>", "/// x", "/// </summary>", "[B] int p)");
        }
    }

    /// <summary>
    /// Verifies the example of FMT-BREAK-032: accessor lists on the declaration's line are merged and not split, accessor
    /// lists laid out over several lines are split, also when the layout differs from the one the author wrote
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-032")]
    public void AccessorExampleOfTheRequirement()
    {
        const string input = """
                             class C
                             {
                                 int P { [A] [B] get; [C, D] set; }

                                 int Q
                                 {
                                     [A, B] get;
                                     [C] [D] set;
                                 }

                                 int R { [A, B] get => 1; }

                                 int S { [A] [B] get; set; } =
                                     1;

                                 X T { [A] [B] get; set; } = new X { A = 1 };
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int P { [A, B] get; [C, D] set; }

                                    int Q
                                    {
                                        [A]
                                        [B]
                                        get;
                                        [C]
                                        [D]
                                        set;
                                    }

                                    int R
                                    {
                                        [A]
                                        [B]
                                        get => 1;
                                    }

                                    int S { [A, B] get; set; } = 1;

                                    X T { [A, B] get; set; } = new X
                                                               {
                                                                   A = 1
                                                               };
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the visible output changes for an accessor: the lists created for an accessor in an accessor list laid out over
    /// several lines hold none of the line breaks that separated two attributes, and settle in one pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-032")]
    public void AccessorSplitDropsTheLineBreaksBetweenTwoAttributes()
    {
        const string input = """
                             class C
                             {
                                 int G
                                 {
                                     [C,
                                      D] get;
                                     set;
                                 }

                                 int H
                                 {
                                     [C
                                      , D] get => 1;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int G
                                    {
                                        [C]
                                        [D]
                                        get;
                                        set;
                                    }

                                    int H
                                    {
                                        [C]
                                        [D]
                                        get => 1;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the accessor lists of an indexer follow its accessor list's layout
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-032")]
    public void IndexerAccessorListsFollowTheAccessorListLayout()
    {
        const string input = """
                             class C
                             {
                                 int this[int i] { [A] [B] get; set; }

                                 int this[long i] { [A, B] get => 0; }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int this[int i] { [A, B] get; set; }

                                    int this[long i]
                                    {
                                        [A]
                                        [B]
                                        get => 0;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break behind the original <c>[</c> of an accessor's list, in an accessor list laid out over
    /// several lines, settles in one pass with nothing between the first created <c>[</c> and its attribute
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-032")]
    public void AccessorSplitDropsTheLineBreakBehindTheOpeningBracket()
    {
        const string input = """
                             class C
                             {
                                 int G
                                 {
                                     [
                                      C, D] get;
                                     set;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int G
                                    {
                                        [C]
                                        [D]
                                        get;
                                        set;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break behind the original <c>[</c> of an accessor's list with a target specifier, in an accessor
    /// list laid out over several lines, settles in one pass with nothing between the first created <c>[</c> and its specifier
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-032")]
    public void AccessorSplitDropsTheLineBreakBehindTheOpeningBracketInFrontOfTheSpecifier()
    {
        const string input = """
                             class C
                             {
                                 int G
                                 {
                                     [
                                      method: C, D] get;
                                     set;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int G
                                    {
                                        [method: C]
                                        [method: D]
                                        get;
                                        set;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the attribute list of a lambda with a line break behind its <c>[</c> is not split, and that the line break
    /// is joined, so the list stays on the lambda's line in one pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-068")]
    [Requirement("FMT-BREAK-027")]
    public void LambdaAttributeListWithALineBreakBehindTheOpeningBracketSettlesInOnePass()
    {
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var f = [
                                         A, B] (int x) => x;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var f = [A, B] (int x) => x;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break between two attributes of the first merged list of a parameter, in front of or behind the
    /// comma, leaves the parameter list of a method, a record, and a local function on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    [Requirement("FMT-BREAK-062")]
    public void LineBreakInsideTheFirstMergedListLeavesTheParameterListOnOneLine()
    {
        const string input = """
                             record R([A,
                                       C] [B] int X, int Y);

                             class K
                             {
                                 void T([A
                                         , C] [B] int x, int y) { }

                                 void M()
                                 {
                                     void L([A,
                                             C] [B] int x, int y) { }
                                 }
                             }
                             """;
        const string expected = """
                                record R([A, C, B] int X, int Y);

                                class K
                                {
                                    void T([A, C, B] int x, int y)
                                    {
                                    }

                                    void M()
                                    {
                                        void L([A, C, B] int x, int y)
                                        {
                                        }
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break in front of the <c>]</c> of the first merged list of a parameter leaves the parameter list on
    /// one line, and that the whitespace written in front of that <c>]</c> leaves the merged list in the first pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    [Requirement("FMT-BREAK-062")]
    [Requirement("FMT-SPACE-004")]
    public void LineBreakInFrontOfTheClosingBracketOfTheFirstMergedListLeavesTheParameterListOnOneLine()
    {
        const string input = """
                             class C
                             {
                                 void U([A
                                        ] [B] int x, int y) { }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void U([A, B] int x, int y)
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break with indentation in front of the <c>]</c> of the first merged list of a parameter leaves the
    /// parameter list on one line in the first pass for every shape of that list and every owner of the parameter list: an
    /// attribute with arguments, several attributes, a <c>param:</c> list, a later parameter, a local function, a lambda, a
    /// delegate, a record, and the primary constructor of a class
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    [Requirement("FMT-BREAK-062")]
    [Requirement("FMT-SPACE-004")]
    public void LineBreakInFrontOfTheClosingBracketOfTheFirstMergedListLeavesEveryParameterListKindOnOneLine()
    {
        const string input = """
                             delegate void D([A
                                             ] [B] int x, int y);

                             record R([property: A
                                      ] [property: B] int X, int Y);

                             class K([A
                                     ] [B] int x, int y);

                             class C
                             {
                                 void P([A(1)
                                        ] [B] int x, int y) { }

                                 void Q([A, C
                                        ] [B] int x, int y) { }

                                 void S([param: A
                                        ] [B] int x, int y) { }

                                 void T(int y, [A
                                               ] [B] int x) { }

                                 void M()
                                 {
                                     void L([A
                                            ] [B] int x, int y) { }

                                     var f = ([A
                                              ] [B] int x, int y) => x;
                                 }
                             }
                             """;
        const string expected = """
                                delegate void D([A, B] int x, int y);

                                record R([property: A, B] int X, int Y);

                                class K([A, B] int x, int y);

                                class C
                                {
                                    void P([A(1), B] int x, int y)
                                    {
                                    }

                                    void Q([A, C, B] int x, int y)
                                    {
                                    }

                                    void S([param: A, B] int x, int y)
                                    {
                                    }

                                    void T(int y, [A, B] int x)
                                    {
                                    }

                                    void M()
                                    {
                                        void L([A, B] int x, int y)
                                        {
                                        }

                                        var f = ([A, B] int x, int y) => x;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break in front of the <c>]</c> of the first merged list of a parameter that is written at the start
    /// of its line, or in front of the <c>]</c> of a removed list, leaves the parameter list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    [Requirement("FMT-BREAK-062")]
    public void LineBreakWithoutIndentationOrInFrontOfALaterClosingBracketLeavesTheParameterListOnOneLine()
    {
        const string input = """
                             class C
                             {
                                 void P([A
                             ] [B] int x, int y) { }

                                 void Q([A] [B
                                        ] int x, int y) { }

                                 void R([A] [B
                                        ] [C] int x, int y) { }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void P([A, B] int x, int y)
                                    {
                                    }

                                    void Q([A, B] int x, int y)
                                    {
                                    }

                                    void R([A, B, C] int x, int y)
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that whitespace without a line break in front of the <c>]</c> of a parameter's attribute list is removed in
    /// the first pass, for a single list, for the first and the last of merged lists, and for a list of one target merged
    /// across a list of another target
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    [Requirement("FMT-SPACE-004")]
    public void WhitespaceInFrontOfTheClosingBracketOfAParameterAttributeListIsRemovedInOnePass()
    {
        const string input = """
                             class C
                             {
                                 void P([A    ] int x, int y) { }

                                 void Q([A    ] [B] int x, int y) { }

                                 void R([A] [B    ] int x, int y) { }

                                 void S([A    ] [property: P] [B] int x, int y) { }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void P([A] int x, int y)
                                    {
                                    }

                                    void Q([A, B] int x, int y)
                                    {
                                    }

                                    void R([A, B] int x, int y)
                                    {
                                    }

                                    void S([A, B] [property: P] int x, int y)
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break with indentation in front of the <c>]</c> of the first merged list of an indexer parameter
    /// and of a type parameter is joined in the first pass, and that the whitespace written in front of that <c>]</c> leaves
    /// the merged list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    [Requirement("FMT-SPACE-004")]
    public void LineBreakInFrontOfTheClosingBracketOfTheFirstMergedListOfAnIndexerParameterOrTypeParameterIsJoined()
    {
        const string input = """
                             class C<[A
                                      ] [B] T, U>
                             {
                                 int this[[A
                                           ] [B] int i, int j] => 0;
                             }
                             """;
        const string expected = """
                                class C<[A, B] T, U>
                                {
                                    int this[[A, B] int i, int j] => 0;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that in an accessor list laid out over several lines the <c>param:</c> lists of a setter are not merged, and
    /// each starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-032")]
    public void ParamListsOfASetterInAnAccessorListOverSeveralLinesAreNotMerged()
    {
        const string input = """
                             class C
                             {
                                 int _v;

                                 int T
                                 {
                                     get => _v;
                                     [param: A] [param: B] set => _v = value;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int _v;

                                    int T
                                    {
                                        get => _v;
                                        [param: A]
                                        [param: B]
                                        set => _v = value;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that in an accessor list laid out over several lines the <c>param:</c> lists of an <c>init</c> accessor, an
    /// indexer setter, and an event's <c>remove</c> accessor, and the <c>typevar:</c> lists of a setter, are not merged, that a
    /// getter's <c>param:</c> list with several attributes is split, and that each list and each accessor start their own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-032")]
    [Requirement("FMT-BREAK-027")]
    public void ParamAndTypevarListsOfEveryAccessorInAnAccessorListOverSeveralLinesAreSplitAndNotMerged()
    {
        const string input = """
                             class C
                             {
                                 int _v;

                                 int I
                                 {
                                     get => _v;
                                     [param: A] [param: B] init => _v = value;
                                 }

                                 int this[int i]
                                 {
                                     get => _v;
                                     [param: A] [param: B] set => _v = value;
                                 }

                                 event System.Action E
                                 {
                                     add { }
                                     [param: A] [param: B] remove { }
                                 }

                                 int Q
                                 {
                                     get => 1;
                                     [typevar: A] [typevar: B] set { }
                                 }

                                 int S
                                 {
                                     [param: A, B] get => 1;
                                     set { }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int _v;

                                    int I
                                    {
                                        get => _v;
                                        [param: A]
                                        [param: B]
                                        init => _v = value;
                                    }

                                    int this[int i]
                                    {
                                        get => _v;
                                        [param: A]
                                        [param: B]
                                        set => _v = value;
                                    }

                                    event System.Action E
                                    {
                                        add
                                        {
                                        }
                                        [param: A]
                                        [param: B]
                                        remove
                                        {
                                        }
                                    }

                                    int Q
                                    {
                                        get => 1;
                                        [typevar: A]
                                        [typevar: B]
                                        set
                                        {
                                        }
                                    }

                                    int S
                                    {
                                        [param: A]
                                        [param: B]
                                        get => 1;
                                        set
                                        {
                                        }
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the <c>param:</c> lists of a setter in an accessor list on the declaration's line are merged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-032")]
    public void ParamListsOfASetterInAnAccessorListOnTheDeclarationsLineAreMerged()
    {
        const string input = """
                             class C
                             {
                                 int R { get; [param: A] [param: B] set; }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int R { get; [param: A, B] set; }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that <c>param:</c> and <c>typevar:</c> lists on a delegate, a type, a method, a property, and a local function
    /// are laid out like the other lists of the owner: their lists of one target are not merged, a list with several
    /// attributes is split, and each list starts its own line; the shape it shows is asserted on the structural-transform
    /// phase by <c>AttributeListStructuralTransformTests</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-STRUCT-028")]
    [Requirement("FMT-STRUCT-029")]
    public void ParamAndTypevarListsOnOtherOwnersAreSplitAndNotMerged()
    {
        const string input = """
                             [param: A] [param: B] delegate void D();

                             [typevar: A] [typevar: B] class K
                             {
                                 [param: A] [param: B] [typevar: C, D] [E, F] void M() { }

                                 [param: A] [param: B] int P { get; set; }

                                 [param: A, B] void O() { }

                                 void N()
                                 {
                                     [param: A] [param: B] void L() { }
                                 }
                             }
                             """;
        const string expected = """
                                [param: A]
                                [param: B]
                                delegate void D();

                                [typevar: A]
                                [typevar: B]
                                class K
                                {
                                    [param: A]
                                    [param: B]
                                    [typevar: C]
                                    [typevar: D]
                                    [E]
                                    [F]
                                    void M()
                                    {
                                    }

                                    [param: A]
                                    [param: B]
                                    int P { get; set; }

                                    [param: A]
                                    [param: B]
                                    void O()
                                    {
                                    }

                                    void N()
                                    {
                                        [param: A]
                                        [param: B]
                                        void L()
                                        {
                                        }
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the <c>param:</c> lists of a lambda are merged into one list on the lambda's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    [Requirement("FMT-BREAK-027")]
    public void ParamListsOfALambdaAreMerged()
    {
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var f = [param: A] [param: B] (int x) => x;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var f = [param: A, B] (int x) => x;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/>, which a code fix calls on the member it
    /// rewrites, splits the member's attribute list and merges its parameter's lists
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-016")]
    public async Task FormatNodeInDocumentAsyncSplitsAndMergesAttributeLists()
    {
        const string input = """
                             class C
                             {
                                 [A, B] void M([A] [B] int x) { }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    [A]
                                    [B]
                                    void M([A, B] int x)
                                    {
                                    }
                                }
                                """;

        foreach (var endOfLine in _lineEndings)
        {
            using (var workspace = new AdhocWorkspace())
            {
                var document = workspace.AddProject("TestProject", LanguageNames.CSharp)
                                        .AddDocument("Test.cs", SourceText.From(NormalizeLineEndings(input, endOfLine)));
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var method = root?.DescendantNodes().OfType<MethodDeclarationSyntax>().Single();

                Assert.IsNotNull(method);

                var result = (await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                method,
                                                                                cancellationToken: TestContext.CancellationToken)).Output;
                var text = (await result.GetTextAsync(TestContext.CancellationToken)).ToString();

                Assert.AreEqual(NormalizeLineEndings(expected, endOfLine), text, $"Under {DescribeLineEnding(endOfLine)} line endings.");
            }
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/>, which a code fix calls on the member it
    /// rewrites, splits and places the method's <c>param:</c> and <c>typevar:</c> lists like its other lists, without merging
    /// them, and merges its parameter's <c>param:</c> lists
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-STRUCT-028")]
    [Requirement("FMT-STRUCT-029")]
    public async Task FormatNodeInDocumentAsyncSplitsAndPlacesParamAndTypevarListsOfAMethod()
    {
        const string input = """
                             class C
                             {
                                 [param: A, B] [typevar: F] [typevar: A] void M<T>([param: A] [param: B] int x) { }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    [param: A]
                                    [param: B]
                                    [typevar: F]
                                    [typevar: A]
                                    void M<T>([param: A, B] int x)
                                    {
                                    }
                                }
                                """;

        foreach (var endOfLine in _lineEndings)
        {
            using (var workspace = new AdhocWorkspace())
            {
                var document = workspace.AddProject("TestProject", LanguageNames.CSharp)
                                        .AddDocument("Test.cs", SourceText.From(NormalizeLineEndings(input, endOfLine)));
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var method = root?.DescendantNodes().OfType<MethodDeclarationSyntax>().Single();

                Assert.IsNotNull(method);

                var result = (await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                method,
                                                                                cancellationToken: TestContext.CancellationToken)).Output;
                var text = (await result.GetTextAsync(TestContext.CancellationToken)).ToString();

                Assert.AreEqual(NormalizeLineEndings(expected, endOfLine), text, $"Under {DescribeLineEnding(endOfLine)} line endings.");
            }
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNode"/>, given a method parsed from text, splits and places its
    /// <c>param:</c> and <c>typevar:</c> lists as the document-scoped entry point does
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-STRUCT-028")]
    [Requirement("FMT-STRUCT-029")]
    public void FormatNodeSplitsAndPlacesParamAndTypevarListsOfAMethod()
    {
        const string input = """
                             class C
                             {
                                 [param: A, B] [typevar: F] [typevar: A] void M<T>([param: A] [param: B] int x) { }
                             }
                             """;

        foreach (var endOfLine in _lineEndings)
        {
            var root = CSharpSyntaxTree.ParseText(NormalizeLineEndings(input, endOfLine), cancellationToken: TestContext.CancellationToken)
                                       .GetRoot(TestContext.CancellationToken);
            var method = root.DescendantNodes().OfType<MethodDeclarationSyntax>().Single();
            var text = ReihitsuFormatter.FormatNode(method, cancellationToken: TestContext.CancellationToken).Output.ToFullString();
            var expected = string.Join(endOfLine,
                                       "[param: A]",
                                       "    [param: B]",
                                       "    [typevar: F]",
                                       "    [typevar: A]",
                                       "    void M<T>([param: A, B] int x)",
                                       "    {",
                                       "    }");

            Assert.Contains(expected, text, $"Under {DescribeLineEnding(endOfLine)} line endings:{Environment.NewLine}{text}");
        }
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Asserts that the output holds each of the parts once, in the given order
    /// </summary>
    /// <param name="output">The formatted text</param>
    /// <param name="description">The description of the case</param>
    /// <param name="parts">The parts in their expected order</param>
    private static void AssertInOrder(string output, string description, params string[] parts)
    {
        var position = 0;

        foreach (var part in parts)
        {
            var index = output.IndexOf(part, position, StringComparison.Ordinal);

            Assert.IsGreaterThanOrEqualTo(0, index, $"Missing '{part}' behind position {position}. {description}");
            Assert.AreEqual(index, output.LastIndexOf(part, StringComparison.Ordinal), $"'{part}' occurs more than once. {description}");

            position = index + part.Length;
        }
    }

    /// <summary>
    /// Formats the input once with the given line endings
    /// </summary>
    /// <param name="input">The input with LF line endings</param>
    /// <param name="endOfLine">The line ending to format with</param>
    /// <returns>The formatted text</returns>
    private string FormatOnce(string input, string endOfLine)
    {
        var tree = CSharpSyntaxTree.ParseText(NormalizeLineEndings(input, endOfLine), cancellationToken: TestContext.CancellationToken);

        return ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken)
                                .Output
                                .GetRoot(TestContext.CancellationToken)
                                .ToFullString();
    }

    #endregion // Methods
}
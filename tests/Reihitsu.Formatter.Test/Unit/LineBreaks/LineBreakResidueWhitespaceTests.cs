using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.LineBreaks;

/// <summary>
/// Tests that the line-break phase leaves the whitespace in front of every line break a gap holds after the phase to the
/// cleanup phase, whether the phase wrote the line break into the moved token's leading trivia, wrote it while rewriting the
/// trailing trivia of the token in front, or kept it (FMT-BREAK-029)
/// </summary>
[TestClass]
public class LineBreakResidueWhitespaceTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The example of FMT-BREAK-029: a method body brace and an <c>if</c> body brace on the lines of their headers
    /// </summary>
    private const string Input = """
                                 class C
                                 {
                                     void M() {
                                         if (true) {
                                             M();
                                         }
                                     }
                                 }
                                 """;

    /// <summary>
    /// The second example of FMT-BREAK-029: a <c>}</c> behind <c>M();</c> and an object initializer on one line
    /// </summary>
    private const string RewrittenTrailingTriviaInput = """
                                                        class C
                                                        {
                                                            int X;

                                                            void M()
                                                            {
                                                                if (true)
                                                                {
                                                                    M();   }

                                                                var c = new C { X = 1 };
                                                            }
                                                        }
                                                        """;

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Verifies that the line-break phase's output keeps the space behind <c>void M()</c> and the space behind
    /// <c>if (true)</c>, in front of the line breaks it writes in front of the two moved braces
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-029")]
    public void LineBreakPhaseKeepsTheSpacesInFrontOfTheLineBreaksItInserts()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = ObservedPipeline.GetPhaseOutput(NormalizeLineEndings(Input, endOfLine), endOfLine, "LineBreakPhase").ToFullString();
            var description = $"Under {DescribeLineEnding(endOfLine)} line endings:{Environment.NewLine}{text}";

            Assert.Contains("void M() " + endOfLine, text, description);
            Assert.Contains("if (true) " + endOfLine, text, description);
        }
    }

    /// <summary>
    /// Verifies that the final output of the example of FMT-BREAK-029 holds neither space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-029")]
    public void FinalOutputHoldsNoWhitespaceInFrontOfTheInsertedLineBreaks()
    {
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        if (true)
                                        {
                                            M();
                                        }
                                    }
                                }
                                """;

        AssertRuleResult(Input, expected);
    }

    /// <summary>
    /// Verifies that the final output holds no whitespace in front of the line break the phase writes in front of a <c>}</c>
    /// it places behind <c>M();</c>; the line-break phase keeps that whitespace, and the cleanup phase removes it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-029")]
    public void FinalOutputHoldsNoWhitespaceInFrontOfANormalizedBraceGap()
    {
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     if (true)
                                     {
                                         M();   }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        if (true)
                                        {
                                            M();
                                        }
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the second example of FMT-BREAK-029: where the phase rewrites the trailing trivia of the token in front of a
    /// line break it writes — the <c>}</c> behind <c>M();</c>, the braces and content of an object initializer — its output
    /// keeps the whitespace in front of each of these line breaks
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-029")]
    public void LineBreakPhaseKeepsTheWhitespaceWhereItRewritesTheTrailingTriviaOfThePreviousToken()
    {
        AssertLineBreakPhaseOutputEndsLinesWith(RewrittenTrailingTriviaInput, "M();   ", "new C ", "{ ", "X = 1 ");
    }

    /// <summary>
    /// Verifies that the final output of the second example of FMT-BREAK-029 holds none of the whitespace the line-break
    /// phase keeps
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-029")]
    public void FinalOutputHoldsNoWhitespaceWhereThePhaseRewritesTheTrailingTriviaOfThePreviousToken()
    {
        const string expected = """
                                class C
                                {
                                    int X;

                                    void M()
                                    {
                                        if (true)
                                        {
                                            M();
                                        }

                                        var c = new C
                                                {
                                                    X = 1
                                                };
                                    }
                                }
                                """;

        AssertRuleResult(RewrittenTrailingTriviaInput, expected);
    }

    /// <summary>
    /// Verifies, for the closing bracket, brace, or parenthesis of each expression and pattern whose layout writes a line
    /// break behind whitespace that ends the trailing trivia of the token in front, that the line-break phase keeps that
    /// whitespace in front of the line break, and that the final output holds no whitespace at the end of any line
    /// </summary>
    /// <param name="snippet">The statements of the method body, or the members of the type, without indentation</param>
    /// <param name="isMember">Whether the snippet holds members instead of statements</param>
    /// <param name="lineEnd">The text that must end a line of the line-break phase's output</param>
    [TestMethod]
    [Requirement("FMT-BREAK-029")]
    [DataRow("int[] a = [1,\n           2   ];", false, "2   ", DisplayName = "Collection expression, closing bracket")]
    [DataRow("var b = xs is [1,\n               2   ];", false, "2   ", DisplayName = "List pattern, closing bracket")]
    [DataRow("var c = o is P(1,\n               2   );", false, "2   ", DisplayName = "Positional pattern, closing parenthesis")]
    [DataRow("var d = o is P { A: 1,\n                 B: 2   };", false, "2   ", DisplayName = "Property pattern, closing brace")]
    [DataRow("var e = o is (1 or\n              2   );", false, "2   ", DisplayName = "Parenthesized pattern, closing parenthesis")]
    [DataRow("int[] f = { 1,\n            2   };", false, "2   ", DisplayName = "Array initializer, closing brace")]
    [DataRow("var g = new C { X = 1,\n                Y = 2   };", false, "Y = 2   ", DisplayName = "Object initializer, closing brace")]
    [DataRow("var j = new Dictionary<int, int> { { 1,\n                                     2   } };", false, "2   ", DisplayName = "Complex element initializer, closing brace")]
    public void LineBreakPhaseKeepsTheWhitespaceInFrontOfTheClosingTokenOfAnExpressionOrAPattern(string snippet, bool isMember, string lineEnd)
    {
        AssertWhitespaceStandsOnlyInTheLineBreakPhaseOutput(snippet, isMember, lineEnd);
    }

    /// <summary>
    /// Verifies, for the opening brace of each initializer whose layout writes a line break behind whitespace that ends the
    /// trailing trivia of the token in front, that the line-break phase keeps that whitespace in front of the line break, and
    /// that the final output holds no whitespace at the end of any line
    /// </summary>
    /// <param name="snippet">The statements of the method body, or the members of the type, without indentation</param>
    /// <param name="isMember">Whether the snippet holds members instead of statements</param>
    /// <param name="lineEnd">The text that must end a line of the line-break phase's output</param>
    [TestMethod]
    [Requirement("FMT-BREAK-029")]
    [DataRow("C h = new()   { X = 1 };", false, "new()   ", DisplayName = "Implicit object creation, opening brace")]
    [DataRow("var i = r with   { A = 1 };", false, "with   ", DisplayName = "With expression, opening brace")]
    public void LineBreakPhaseKeepsTheWhitespaceInFrontOfTheOpeningBraceOfAnInitializer(string snippet, bool isMember, string lineEnd)
    {
        AssertWhitespaceStandsOnlyInTheLineBreakPhaseOutput(snippet, isMember, lineEnd);
    }

    /// <summary>
    /// Verifies, for each part of a block, a type, or an accessor list whose layout writes a line break behind whitespace
    /// that ends the trailing trivia of the token in front, that the line-break phase keeps that whitespace in front of the
    /// line break, and that the final output holds no whitespace at the end of any line
    /// </summary>
    /// <param name="snippet">The statements of the method body, or the members of the type, without indentation</param>
    /// <param name="isMember">Whether the snippet holds members instead of statements</param>
    /// <param name="lineEnd">The text that must end a line of the line-break phase's output</param>
    [TestMethod]
    [Requirement("FMT-BREAK-029")]
    [DataRow("M();   M();", false, "M();   ", DisplayName = "Two statements on one line")]
    [DataRow("if (true)\n{\n    M(); /* c */   }", false, "/* c */   ", DisplayName = "Delimited comment in front of a closing brace")]
    [DataRow("int a;   int b;", true, "int a;   ", DisplayName = "Two members on one line")]
    [DataRow("event Action E { add => _e += value;   remove => _e -= value; }", true, "add => _e += value;   ", DisplayName = "Two event accessors on one line")]
    public void LineBreakPhaseKeepsTheWhitespaceInFrontOfTheNextStatementMemberOrClosingBraceOfABlock(string snippet, bool isMember, string lineEnd)
    {
        AssertWhitespaceStandsOnlyInTheLineBreakPhaseOutput(snippet, isMember, lineEnd);
    }

    /// <summary>
    /// Verifies that the line-break phase keeps the whitespace in front of a line break it keeps: the line break in front of
    /// an object initializer's opening brace that already stands on a line of its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-029")]
    public void LineBreakPhaseKeepsTheWhitespaceInFrontOfALineBreakItKeeps()
    {
        var input = CreateFixture("var k = new C   \n{\n    X = 1\n};", false);

        AssertLineBreakPhaseOutputEndsLinesWith(input, "new C   ");
        AssertFinalOutputEndsNoLineWithWhitespace(input);
    }

    /// <summary>
    /// Verifies the other side of FMT-BREAK-029's condition: where the phase joins the value of an assignment onto the line of
    /// its <c>=</c>, the gap holds no line break afterwards, the whitespace in front of the removed line break goes with the
    /// join, and the final output separates the two tokens with one space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-029")]
    [Requirement("FMT-BREAK-031")]
    public void JoinedGapLosesTheWhitespaceInFrontOfTheRemovedLineBreak()
    {
        var input = CreateFixture("var x =   \n    Foo();", false);

        foreach (var endOfLine in _lineEndings)
        {
            var text = ObservedPipeline.GetPhaseOutput(NormalizeLineEndings(input, endOfLine), endOfLine, "LineBreakPhase").ToFullString();

            Assert.Contains("var x =Foo();", text, $"Under {DescribeLineEnding(endOfLine)} line endings:{Environment.NewLine}{text}");

            var formatted = FormatterPass.Format(NormalizeLineEndings(input, endOfLine), endOfLine, null);

            Assert.Contains("var x = Foo();", formatted, $"Under {DescribeLineEnding(endOfLine)} line endings:{Environment.NewLine}{formatted}");
        }
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Places the snippet into a type that declares every name the snippets use, indented as statements of a method body or
    /// as members of the type
    /// </summary>
    /// <param name="snippet">The statements or members, without indentation, lines separated by <c>\n</c></param>
    /// <param name="isMember">Whether the snippet holds members instead of statements</param>
    /// <returns>The fixture's text, with <c>\n</c> line endings</returns>
    private static string CreateFixture(string snippet, bool isMember)
    {
        var indentation = isMember ? "    " : "        ";
        var indented = string.Join("\n", snippet.Split('\n').Select(line => indentation + line));

        var members = isMember ? $"{indented}\n\n" : string.Empty;
        var body = isMember ? "        M(o, xs, r);" : indented;

        return $"using System;\nusing System.Collections.Generic;\n\nrecord P(int A, int B);\n\nclass C\n{{\n    int X;\n\n    int Y;\n\n    Action _e;\n\n{members}    void M(object o, int[] xs, P r)\n    {{\n{body}\n    }}\n\n    int Foo() => 1;\n}}\n";
    }

    /// <summary>
    /// Asserts, under every line ending, that each given text ends a line of the line-break phase's output, directly in front
    /// of that line's line break
    /// </summary>
    /// <param name="input">The input source text, with <c>\n</c> line endings</param>
    /// <param name="lineEnds">The texts that must each end a line</param>
    private static void AssertLineBreakPhaseOutputEndsLinesWith(string input, params string[] lineEnds)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = ObservedPipeline.GetPhaseOutput(NormalizeLineEndings(input, endOfLine), endOfLine, "LineBreakPhase").ToFullString();
            var description = $"Under {DescribeLineEnding(endOfLine)} line endings:{Environment.NewLine}{text}";

            foreach (var lineEnd in lineEnds)
            {
                Assert.Contains(lineEnd + endOfLine, text, description);
            }
        }
    }

    /// <summary>
    /// Asserts, under every line ending, that the formatter's output ends no line with whitespace and that a second pass
    /// leaves it unchanged
    /// </summary>
    /// <param name="input">The input source text, with <c>\n</c> line endings</param>
    private static void AssertFinalOutputEndsNoLineWithWhitespace(string input)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var formatted = FormatterPass.Format(NormalizeLineEndings(input, endOfLine), endOfLine, null);
            var description = $"Under {DescribeLineEnding(endOfLine)} line endings:{Environment.NewLine}{formatted}";

            Assert.DoesNotContain(" " + endOfLine, formatted, description);
            Assert.IsFalse(formatted.EndsWith(' '), description);
        }

        AssertSecondPassIsStable(input);
    }

    /// <summary>
    /// Verifies that the line-break phase keeps the whitespace in front of the line break it writes, and that the final output holds no
    /// whitespace at the end of any line
    /// </summary>
    /// <param name="snippet">The statements of the method body, or the members of the type, without indentation</param>
    /// <param name="isMember">Whether the snippet holds members instead of statements</param>
    /// <param name="lineEnd">The text that must end a line of the line-break phase's output</param>
    private static void AssertWhitespaceStandsOnlyInTheLineBreakPhaseOutput(string snippet, bool isMember, string lineEnd)
    {
        var input = CreateFixture(snippet, isMember);

        AssertLineBreakPhaseOutputEndsLinesWith(input, lineEnd);
        AssertFinalOutputEndsNoLineWithWhitespace(input);
    }

    #endregion // Methods
}
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests for the space behind the <c>case</c> keyword of a <c>case</c> label and of a <c>goto case</c> statement:
/// one space, whatever token follows, while a gap with a line break keeps its line break and a comment in the gap keeps its place
/// </summary>
[TestClass]
public class CaseKeywordSpacingTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: a string or character literal of any form, a parenthesis, a prefix operator, a
    /// relational pattern's operator, and the bracket of a list pattern behind the <c>case</c> of a label and of a
    /// <c>goto case</c> statement each get one space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-033")]
    public void SpecExampleEveryTokenBehindCaseGetsOneSpace()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(string s, char c, int i, int[] a)
                                 {
                                     switch (s)
                                     {
                                         case"x":
                                             return 1;
                                         case@"y":
                                             return 2;
                                         case$"z":
                                             return 3;
                                         case"""r""":
                                             goto case"x";
                                     }

                                     switch (c)
                                     {
                                         case'c':
                                             return 4;
                                     }

                                     switch (i)
                                     {
                                         case(1):
                                             return 5;
                                         case-2:
                                             return 6;
                                         case>9:
                                             return 7;
                                         case~7:
                                             goto case-2;
                                     }

                                     switch (a)
                                     {
                                         case[1]:
                                             return 8;
                                     }

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(string s, char c, int i, int[] a)
                                    {
                                        switch (s)
                                        {
                                            case "x":
                                                return 1;
                                            case @"y":
                                                return 2;
                                            case $"z":
                                                return 3;
                                            case """r""":
                                                goto case "x";
                                        }

                                        switch (c)
                                        {
                                            case 'c':
                                                return 4;
                                        }

                                        switch (i)
                                        {
                                            case (1):
                                                return 5;
                                            case -2:
                                                return 6;
                                            case > 9:
                                                return 7;
                                            case ~7:
                                                goto case -2;
                                        }

                                        switch (a)
                                        {
                                            case [1]:
                                                return 8;
                                        }

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of the comment and the line break: a comment in the gap behind <c>case</c> keeps
    /// its place, with one space between the <c>case</c> and a comment that touches it, and the space is written between the
    /// comment and the literal of a label, while a gap with a line break is kept
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-033")]
    [Requirement("FMT-SPACE-046")]
    public void SpecExampleCommentInTheGapKeepsItsPlaceAndALineBreakIsKept()
    {
        // Arrange
        const string input = """
                             class D
                             {
                                 int M(string s)
                                 {
                                     switch (s)
                                     {
                                         case/*a*/"x":
                                             return 1;
                                         case /*b*/"y":
                                             return 2;
                                         case
                                             "z":
                                             return 3;
                                     }

                                     return 0;
                                 }
                             }
                             """;
        const string expected = """
                                class D
                                {
                                    int M(string s)
                                    {
                                        switch (s)
                                        {
                                            case /*a*/ "x":
                                                return 1;
                                            case /*b*/ "y":
                                                return 2;
                                            case
                                                "z":
                                                return 3;
                                        }

                                        return 0;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that every relational operator behind <c>case</c> gets the space in front of it from the <c>case</c> rule and the
    /// one behind it from the relational pattern rule, so no relational pattern is spaced on one side only
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-033")]
    public void RelationalOperatorsBehindCaseGetOneSpaceOnBothSides()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int i)
                                 {
                                     switch (i)
                                     {
                                         case<5:
                                             return 1;
                                         case<=6:
                                             return 2;
                                         case>=7 and<9:
                                             return 3;
                                     }

                                     return 0;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int i)
                                    {
                                        switch (i)
                                        {
                                            case < 5:
                                                return 1;
                                            case <= 6:
                                                return 2;
                                            case >= 7 and < 9:
                                                return 3;
                                        }

                                        return 0;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the prefix operators <c>+</c> and <c>!</c>, the parenthesis of a cast and of a positional pattern, and the
    /// bracket of an empty list pattern and of a list pattern with a slice behind <c>case</c> each get one space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-033")]
    public void PrefixOperatorsCastsAndPatternsBehindCaseGetOneSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int i, bool b, (int, int) t, int[] a)
                                 {
                                     switch (i)
                                     {
                                         case+10:
                                             return 1;
                                         case(int)11L:
                                             return 2;
                                     }

                                     switch (b)
                                     {
                                         case!true:
                                             return 3;
                                     }

                                     switch (t)
                                     {
                                         case(1, 2):
                                             return 4;
                                     }

                                     switch (a)
                                     {
                                         case[]:
                                             return 5;
                                         case[_, ..]:
                                             return 6;
                                     }

                                     return 0;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int i, bool b, (int, int) t, int[] a)
                                    {
                                        switch (i)
                                        {
                                            case +10:
                                                return 1;
                                            case (int)11L:
                                                return 2;
                                        }

                                        switch (b)
                                        {
                                            case !true:
                                                return 3;
                                        }

                                        switch (t)
                                        {
                                            case (1, 2):
                                                return 4;
                                        }

                                        switch (a)
                                        {
                                            case []:
                                                return 5;
                                            case [_, ..]:
                                                return 6;
                                        }

                                        return 0;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the remaining literal forms behind <c>case</c> — an escaped character literal, a verbatim interpolated
    /// string in both prefix orders, and an interpolated raw string — each get one space, and the literals keep their text
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-033")]
    public void OtherLiteralFormsBehindCaseGetOneSpace()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 int M(string s, char c)
                                 {
                                     switch (c)
                                     {
                                         case'\'':
                                             return 1;
                                     }

                                     switch (s)
                                     {
                                         case$@"a":
                                             return 2;
                                         case@$"b":
                                             return 3;
                                         case$"""c""":
                                             return 4;
                                     }

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    int M(string s, char c)
                                    {
                                        switch (c)
                                        {
                                            case '\'':
                                                return 1;
                                        }

                                        switch (s)
                                        {
                                            case $@"a":
                                                return 2;
                                            case @$"b":
                                                return 3;
                                            case $"""c""":
                                                return 4;
                                        }

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a parenthesis, a verbatim string literal, and a character literal behind the <c>case</c> of a
    /// <c>goto case</c> statement each get one space, as behind the <c>case</c> of a label
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-033")]
    public void TokensBehindGotoCaseGetOneSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(string s, char c)
                                 {
                                     switch (s)
                                     {
                                         case "a":
                                             return 1;
                                         case "x":
                                             goto case(@"a");
                                         case "y":
                                             goto case@"x";
                                     }

                                     switch (c)
                                     {
                                         case 'c':
                                             return 2;
                                         case 'd':
                                             goto case'c';
                                     }

                                     return 0;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(string s, char c)
                                    {
                                        switch (s)
                                        {
                                            case "a":
                                                return 1;
                                            case "x":
                                                goto case (@"a");
                                            case "y":
                                                goto case @"x";
                                        }

                                        switch (c)
                                        {
                                            case 'c':
                                                return 2;
                                            case 'd':
                                                goto case 'c';
                                        }

                                        return 0;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the brace of a property pattern behind <c>case</c>, a pair the single-space rule also decides, gets one
    /// space, so which of the two rules decides changes nothing
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-033")]
    public void BraceOfAPropertyPatternBehindCaseGetsOneSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(object o)
                                 {
                                     switch (o)
                                     {
                                         case{ }:
                                             return 1;
                                     }

                                     return 0;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(object o)
                                    {
                                        switch (o)
                                        {
                                            case { }:
                                                return 1;
                                        }

                                        return 0;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a run of whitespace behind <c>case</c> becomes one space in front of a word, a literal, a parenthesis, and an
    /// operator, in a label and behind <c>goto case</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-033")]
    public void RunOfWhitespaceBehindCaseBecomesOneSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(object o, int i)
                                 {
                                     switch (o)
                                     {
                                         case  null:
                                             return 1;
                                         case  int n:
                                             return n;
                                         case  "x":
                                             return 2;
                                     }

                                     switch (i)
                                     {
                                         case  (1):
                                             return 3;
                                         case  >9:
                                             return 4;
                                         case  -2:
                                             goto case  (1);
                                     }

                                     return 0;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(object o, int i)
                                    {
                                        switch (o)
                                        {
                                            case null:
                                                return 1;
                                            case int n:
                                                return n;
                                            case "x":
                                                return 2;
                                        }

                                        switch (i)
                                        {
                                            case (1):
                                                return 3;
                                            case > 9:
                                                return 4;
                                            case -2:
                                                goto case (1);
                                        }

                                        return 0;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the stable side and the other side of the keyword condition: spaced <c>case</c> labels and a spaced
    /// <c>goto case</c> are left unchanged, and so are a <c>default</c> label and a <c>goto default</c> statement, whose
    /// <c>default</c> is no <c>case</c> keyword
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-033")]
    public void SpacedCaseAndDefaultLabelsStayUnchanged()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(string s, int i)
                                 {
                                     switch (s)
                                     {
                                         case "x":
                                             return 1;
                                         case "c" when i > 0:
                                             return 2;
                                         case null:
                                             goto default;
                                         default:
                                             goto case "x";
                                     }
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the line side of the one-line condition: a line break between <c>case</c> and the token behind it is kept, and the
    /// trivia in the gap with it — only a comment that touches code gets its missing space —, whether an end-of-line comment, a block comment in front of the line break, a block comment behind it, a
    /// <c>#pragma</c> directive, or an <c>#if</c> directive with disabled text stands in it
    /// </summary>
    /// <param name="gap">The gap between <c>case</c> and the literal, with a line break</param>
    /// <param name="front">The text that ends the line of <c>case</c></param>
    /// <param name="behind">The text that starts the next line</param>
    [TestMethod]
    [Requirement("FMT-SPACE-033")]
    [Requirement("FMT-SPACE-046")]
    [DataRow(" // e\n                \"y\"", "case // e", "\"y\":", DisplayName = "End-of-line comment")]
    [DataRow("/*f*/\n                \"z\"", "case /*f*/", "\"z\":", DisplayName = "Block comment in front of the line break")]
    [DataRow("\n                /*g*/\"w\"", "case", "/*g*/ \"w\":", DisplayName = "Block comment behind the line break")]
    [DataRow("\n#pragma warning disable CS0162\n                \"v\"", "case", "#pragma warning disable CS0162", DisplayName = "Pragma directive")]
    [DataRow("\n#if DEBUG\n                \"u\"\n#else\n                \"t\"\n#endif\n                ", "case", "#if DEBUG", DisplayName = "If directive with disabled text")]
    public void LineBreakBehindCaseIsKeptWithTheTriviaInTheGap(string gap, string front, string behind)
    {
        // Arrange
        var input = $"class C\n{{\n    int M(string s)\n    {{\n        switch (s)\n        {{\n            case{gap}:\n                return 1;\n        }}\n\n        return 0;\n    }}\n}}\n";

        // Act & Assert
        AssertLineBreakIsKept(input, front, behind);
    }

    /// <summary>
    /// Verifies that lines aligned to the token behind <c>case</c> move one column to the right with it: the content and closing
    /// quotes of a multi-line raw string behind a label's <c>case</c> and behind <c>goto case</c>, the wrapped combinator of a
    /// relational pattern, and the content of a multi-line parenthesized pattern, in one pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-033")]
    public void LinesAlignedToTheTokenBehindCaseFollowTheSpace()
    {
        // Arrange
        const string input = """"
                             class R
                             {
                                 int M(string s, int i)
                                 {
                                     switch (s)
                                     {
                                         case"""
                                             r
                                             """:
                                             return 1;
                                         case$"""
                                             t
                                             """:
                                             goto case"""
                                                 r
                                                 """;
                                     }

                                     switch (i)
                                     {
                                         case>9 and
                                              <20:
                                             return 2;
                                         case(1 or
                                              2):
                                             return 3;
                                     }

                                     return 0;
                                 }
                             }
                             """";
        const string expected = """"
                                class R
                                {
                                    int M(string s, int i)
                                    {
                                        switch (s)
                                        {
                                            case """
                                                 r
                                                 """:
                                                {
                                                    return 1;
                                                }

                                            case $"""
                                                  t
                                                  """:
                                                {
                                                    goto case """
                                                              r
                                                              """;
                                                }
                                        }

                                        switch (i)
                                        {
                                            case > 9
                                                 and < 20:
                                                {
                                                    return 2;
                                                }

                                            case (
                                                     1
                                                     or 2
                                                 ):
                                                {
                                                    return 3;
                                                }
                                        }

                                        return 0;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the space is written behind <c>case</c> in a switch statement inside a statement lambda, inside a local
    /// function, and nested in a section of another switch statement
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-033")]
    public void CaseInsideALambdaALocalFunctionAndANestedSwitchGetsOneSpace()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 int M(string s, int i)
                                 {
                                     Action<string> a = t =>
                                                        {
                                                            switch (t)
                                                            {
                                                                case"x":
                                                                    break;
                                                            }
                                                        };

                                     int Local(int j)
                                     {
                                         switch (j)
                                         {
                                             case(1):
                                                 return 1;
                                         }

                                         return 0;
                                     }

                                     switch (s)
                                     {
                                         case"y":
                                             {
                                                 switch (i)
                                                 {
                                                     case-2:
                                                         return 2;
                                                 }
                                             }
                                             break;
                                     }

                                     return Local(i);
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    int M(string s, int i)
                                    {
                                        Action<string> a = t =>
                                                           {
                                                               switch (t)
                                                               {
                                                                   case "x":
                                                                       break;
                                                               }
                                                           };

                                        int Local(int j)
                                        {
                                            switch (j)
                                            {
                                                case (1):
                                                    return 1;
                                            }

                                            return 0;
                                        }

                                        switch (s)
                                        {
                                            case "y":
                                                {
                                                    switch (i)
                                                    {
                                                        case -2:
                                                            return 2;
                                                    }
                                                }
                                                break;
                                        }

                                        return Local(i);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNode"/> on a detached <c>case</c> label, a detached pattern label, and a
    /// detached <c>goto case</c> statement writes the space behind <c>case</c>, as whole-document formatting does
    /// </summary>
    /// <param name="nodeKind">The kind of the node the test formats</param>
    /// <param name="expected">The formatted node's text</param>
    [TestMethod]
    [Requirement("FMT-SPACE-033")]
    [DataRow(SyntaxKind.CaseSwitchLabel, "case \"x\":", DisplayName = "case label")]
    [DataRow(SyntaxKind.CasePatternSwitchLabel, "case > 9:", DisplayName = "Pattern label")]
    [DataRow(SyntaxKind.GotoCaseStatement, "goto case \"x\";", DisplayName = "goto case statement")]
    public void FormatNodeOnADetachedNodeWritesTheSpace(SyntaxKind nodeKind, string expected)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var source = NormalizeLineEndings("class C\n{\n    int M(string s, int i)\n    {\n        switch (s)\n        {\n            case\"x\":\n                return 1;\n            case\"y\":\n                goto case\"x\";\n        }\n\n        switch (i)\n        {\n            case>9:\n                return 2;\n        }\n\n        return 0;\n    }\n}",
                                              endOfLine);
            var tree = CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.CancellationToken);
            var target = tree.GetRoot(TestContext.CancellationToken).DescendantNodes().First(node => node.IsKind(nodeKind));

            var result = ReihitsuFormatter.FormatNode(target, cancellationToken: TestContext.CancellationToken).Output;

            Assert.AreEqual(expected, result.ToString().Trim(), $"Under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    #endregion // Tests
}
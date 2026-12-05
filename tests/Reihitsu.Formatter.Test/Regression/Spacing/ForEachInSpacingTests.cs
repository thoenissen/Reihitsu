using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests for the space in front of a <c>foreach</c> statement's <c>in</c>: one space, whichever token stands in
/// front of it, whether the author wrote the pair on one line or the line-break phase joined it
/// </summary>
[TestClass]
public class ForEachInSpacingTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: a loop variable's name, a parenthesized designation, a tuple of declarations, and the
    /// designation of an <c>await foreach</c> each get exactly one space in front of the <c>in</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-029")]
    public void SpecExampleEveryLoopHeaderGetsOneSpaceInFrontOfIn()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;
                             using System.Threading.Tasks;

                             class C
                             {
                                 async Task M(int[] xs, (int, int)[] ps, IAsyncEnumerable<(int, int)> s)
                                 {
                                     foreach (var x   in xs)
                                     {
                                     }

                                     foreach (var (a, b)in ps)
                                     {
                                     }

                                     foreach ((int c, int d)  in ps)
                                     {
                                     }

                                     await foreach (var (e, f)in s)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;
                                using System.Threading.Tasks;

                                class C
                                {
                                    async Task M(int[] xs, (int, int)[] ps, IAsyncEnumerable<(int, int)> s)
                                    {
                                        foreach (var x in xs)
                                        {
                                        }

                                        foreach (var (a, b) in ps)
                                        {
                                        }

                                        foreach ((int c, int d) in ps)
                                        {
                                        }

                                        await foreach (var (e, f) in s)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of the join: the <c>in</c> a join brings onto the line of a deconstruction gets the
    /// space as well
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-029")]
    [Requirement("FMT-BREAK-041")]
    public void SpecExampleJoinedInBehindADeconstructionGetsTheSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M((int, int)[] ps)
                                 {
                                     foreach (var (a, b)
                                         in ps)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M((int, int)[] ps)
                                    {
                                        foreach (var (a, b) in ps)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the rule: loop headers that already have one space in front of their <c>in</c> stay as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-029")]
    public void HeadersWithOneSpaceInFrontOfInStayUnchanged()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;
                             using System.Threading.Tasks;

                             class C
                             {
                                 async Task M(int[] xs, (int, int)[] ps, IAsyncEnumerable<(int, int)> s)
                                 {
                                     foreach (var x in xs)
                                     {
                                     }

                                     foreach (int y in xs)
                                     {
                                     }

                                     foreach (var (a, b) in ps)
                                     {
                                     }

                                     foreach ((int c, int d) in ps)
                                     {
                                     }

                                     await foreach (var (e, f) in s)
                                     {
                                     }
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a tab, alone or next to spaces, in front of the <c>in</c> becomes one space, behind a name as behind a
    /// deconstruction
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-029")]
    public void TabInFrontOfInBecomesOneSpace()
    {
        // Arrange
        const string input = "class C\n{\n    void M(int[] xs, (int, int)[] ps)\n    {\n        foreach (var x\tin xs)\n        {\n        }\n\n        foreach (var (a, b)\tin ps)\n        {\n        }\n\n        foreach ((int c, int d) \t in ps)\n        {\n        }\n    }\n}";
        const string expected = "class C\n{\n    void M(int[] xs, (int, int)[] ps)\n    {\n        foreach (var x in xs)\n        {\n        }\n\n        foreach (var (a, b) in ps)\n        {\n        }\n\n        foreach ((int c, int d) in ps)\n        {\n        }\n    }\n}";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other forms that end in a <c>)</c> in front of the <c>in</c>: a nested parenthesized designation, a
    /// designation with a discard, a tuple of declarations with <c>var</c>, and a tuple of existing variables
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-029")]
    public void EveryParenthesizedLoopVariableFormGetsTheSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(((int, int), int)[] qs, (int, int)[] ps)
                                 {
                                     var x = 0;
                                     var y = 0;

                                     foreach (var ((a, b), c)in qs)
                                     {
                                     }

                                     foreach (var (_, d)in ps)
                                     {
                                     }

                                     foreach ((var e, var f)in ps)
                                     {
                                     }

                                     foreach ((x, y)in ps)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(((int, int), int)[] qs, (int, int)[] ps)
                                    {
                                        var x = 0;
                                        var y = 0;

                                        foreach (var ((a, b), c) in qs)
                                        {
                                        }

                                        foreach (var (_, d) in ps)
                                        {
                                        }

                                        foreach ((var e, var f) in ps)
                                        {
                                        }

                                        foreach ((x, y) in ps)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a loop nested inside another loop, inside a lambda body, and inside a local function gets the space in front
    /// of its <c>in</c> like a loop at the top of a method body
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-029")]
    public void NestedLoopsGetTheSpace()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 void M((int, int)[] ps)
                                 {
                                     foreach (var (a, b)in ps)
                                     {
                                         foreach (var (c, d)in ps)
                                         {
                                         }
                                     }

                                     Action f = () =>
                                                {
                                                    foreach (var (e, g)in ps)
                                                    {
                                                    }
                                                };

                                     void L()
                                     {
                                         foreach (var (h, i)in ps)
                                         {
                                         }
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    void M((int, int)[] ps)
                                    {
                                        foreach (var (a, b) in ps)
                                        {
                                            foreach (var (c, d) in ps)
                                            {
                                            }
                                        }

                                        Action f = () =>
                                                   {
                                                       foreach (var (e, g) in ps)
                                                       {
                                                       }
                                                   };

                                        void L()
                                        {
                                            foreach (var (h, i) in ps)
                                            {
                                            }
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment between a deconstruction and the <c>in</c> refuses the input, with or without whitespace
    /// around it, so the space is never written next to a comment
    /// </summary>
    /// <param name="header">The loop header that holds the comment</param>
    [TestMethod]
    [Requirement("FMT-SPACE-029")]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("foreach (var (a, b) /* c */in ps)", DisplayName = "Comment behind a space")]
    [DataRow("foreach (var (a, b)/* c */in ps)", DisplayName = "Comment without whitespace")]
    [DataRow("foreach ((int a, int b)/* c */ in ps)", DisplayName = "Comment behind a tuple of declarations")]
    public void CommentInFrontOfInBehindADeconstructionIsUnsupported(string header)
    {
        var input = $"class C\n{{\n    void M((int, int)[] ps)\n    {{\n        {header}\n        {{\n        }}\n    }}\n}}";

        AssertUnsupportedFor(ForEachInCommentReason, input, "/* c */");
    }

    /// <summary>
    /// Verifies that a conditional group with disabled text between a deconstruction and the <c>in</c> refuses the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-029")]
    [Requirement("FMT-UNSUP-017")]
    public void DirectiveInFrontOfInBehindADeconstructionIsUnsupported()
    {
        const string input = "class C\n{\n    void M((int, int)[] ps)\n    {\n        foreach (var (a, b)\n#if false\n            junk\n#endif\n            in ps)\n        {\n        }\n    }\n}";

        AssertUnsupportedFor(ForEachInCommentReason, input, "#if false");
    }

    #endregion // Tests
}
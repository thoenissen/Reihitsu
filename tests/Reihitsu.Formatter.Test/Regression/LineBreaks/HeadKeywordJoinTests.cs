using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the keywords of a <c>yield</c> or a <c>goto</c> statement and of a directive's head, and for what such a
/// head works on (FMT-BREAK-070): the line breaks and the blank lines of each gap are removed wherever the statement or the
/// directive stands, a switch section that was multi-line only through a split <c>goto</c> gets no braces, and the <c>if</c>
/// behind an <c>else</c> keeps its line break, each under LF and CRLF line endings and on a second pass
/// </summary>
[TestClass]
public class HeadKeywordJoinTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: the <c>case</c> and the <c>default</c> of a <c>goto</c> join it, also across a blank
    /// line, the <c>return</c> and the <c>break</c> of a <c>yield</c> join it, and the switch sections get no braces
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-070")]
    public void SpecExampleYieldAndGotoKeywordsJoin()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 IEnumerable<int> M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1:
                                             goto
                                                 case 2;
                                         case 2:
                                             goto

                                                 default;
                                         default:
                                             break;
                                     }

                                     yield
                                         return 1;
                                     yield
                                         break;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    IEnumerable<int> M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                goto case 2;
                                            case 2:
                                                goto default;
                                            default:
                                                break;
                                        }

                                        yield return 1;
                                        yield break;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: the value of a <c>goto case</c> joins its <c>case</c>, the label of a <c>goto</c> joins
    /// the <c>goto</c>, and the switch sections get no braces
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-070")]
    public void SpecExampleGotoLabelAndValueJoin()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1:
                                             goto case
                                                 2;
                                         case 2:
                                             goto
                                                 L;
                                         default:
                                             break;
                                     }

                                 L:
                                     return;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                goto case 2;
                                            case 2:
                                                goto L;
                                            default:
                                                break;
                                        }

                                        L:
                                        return;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: the keywords of an extern alias directive and of a using directive join each other, and
    /// the name of the alias, of a using alias, and of an imported namespace or type joins the head's last keyword
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-070")]
    public void SpecExampleDirectiveHeadKeywordsAndNamesJoin()
    {
        // Arrange
        const string input = """
                             extern
                                 alias Foo;
                             global
                                 using System;
                             using
                                 static System.Math;
                             using
                                 X = System.Text;
                             using static
                                 System.Console;
                             using
                                 System.Text;

                             class C
                             {
                                 double _a = Abs(Math.PI);

                                 X.StringBuilder _b = new X.StringBuilder();
                             }
                             """;
        const string expected = """
                                extern alias Foo;

                                global using System;

                                using System.Text;

                                using static System.Console;
                                using static System.Math;

                                using X = System.Text;

                                class C
                                {
                                    double _a = Abs(Math.PI);
                                    X.StringBuilder _b = new X.StringBuilder();
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of the other side: the <c>if</c> behind an <c>else</c> is a statement of its own and
    /// keeps its line break
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-070")]
    public void SpecExampleIfBehindElseKeepsItsLineBreak()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(bool b)
                                 {
                                     if (b)
                                     {
                                         return 1;
                                     }
                                     else
                                         if (!b)
                                     {
                                         return 2;
                                     }

                                     return 3;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(bool b)
                                    {
                                        if (b)
                                        {
                                            return 1;
                                        }
                                        else
                                        if (!b)
                                        {
                                            return 2;
                                        }

                                        return 3;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the condition on where the statement stands: a <c>yield</c> joins alike in an accessor's body, an operator's body,
    /// and a local function, also across a blank line, and a <c>goto case</c> and a <c>goto default</c> join alike in a section of
    /// a switch nested in another switch's section
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-070")]
    public void StatementHeadJoinsWhereverTheStatementStands()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 IEnumerable<int> P
                                 {
                                     get
                                     {
                                         yield
                                             return 1;
                                         yield

                                             break;
                                     }
                                 }

                                 public static IEnumerable<int> operator +(C a, C b)
                                 {
                                     yield
                                         return 1;
                                     yield
                                         break;
                                 }

                                 void M(int x, int y)
                                 {
                                     IEnumerable<int> L()
                                     {
                                         yield
                                             return 1;
                                         yield
                                             break;
                                     }

                                     switch (x)
                                     {
                                         case 1:
                                             {
                                                 switch (y)
                                                 {
                                                     case 1:
                                                         goto
                                                             case 2;
                                                     case 2:
                                                         goto
                                                             default;
                                                     default:
                                                         break;
                                                 }
                                             }
                                             break;

                                         default:
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    IEnumerable<int> P
                                    {
                                        get
                                        {
                                            yield return 1;
                                            yield break;
                                        }
                                    }

                                    public static IEnumerable<int> operator +(C a, C b)
                                    {
                                        yield return 1;
                                        yield break;
                                    }

                                    void M(int x, int y)
                                    {
                                        IEnumerable<int> L()
                                        {
                                            yield return 1;
                                            yield break;
                                        }

                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    switch (y)
                                                    {
                                                        case 1:
                                                            goto case 2;
                                                        case 2:
                                                            goto default;
                                                        default:
                                                            break;
                                                    }
                                                }
                                                break;

                                            default:
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the condition on where the directive stands: the head of a using directive, a using static directive, and a using
    /// alias joins alike inside a block-scoped namespace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-070")]
    public void DirectiveHeadJoinsInsideABlockScopedNamespace()
    {
        // Arrange
        const string input = """
                             namespace N
                             {
                                 using
                                     System.Text;
                                 using
                                     static System.Math;
                                 using
                                     X = System.IO;

                                 class C;
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    using System.Text;

                                    using static System.Math;

                                    using X = System.IO;

                                    class C;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the gaps of an <c>unsafe</c> using alias, behind <c>global using</c> as well, of a <c>global using static</c>
    /// directive, and of a using directive whose name starts with the <c>global</c> of an alias-qualified name, which is no
    /// keyword of the head: each gap of the head and the name behind it joins, also across a blank line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-070")]
    public void UnsafeAliasGlobalUsingAndAliasQualifiedNameJoin()
    {
        // Arrange
        const string input = """
                             global using static
                                 System.Math;

                             global
                                 using
                                 unsafe Q = int*;

                             using

                                 global::System;

                             using
                                 unsafe
                                 P = int*;

                             class C;
                             """;
        const string expected = """
                                global using static System.Math;

                                global using unsafe Q = int*;

                                using global::System;

                                using unsafe P = int*;

                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the switch-case brace boundary: a section that holds another statement over several lines gets
    /// its braces, while the <c>goto case</c> in it still joins
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-070")]
    public void SectionWithAnotherMultiLineStatementKeepsItsBracesWhileTheGotoJoins()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1:
                                             if (x > 0)
                                             {
                                                 x++;
                                             }

                                             goto
                                                 case 2;
                                         case 2:
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    if (x > 0)
                                                    {
                                                        x++;
                                                    }

                                                    goto case 2;
                                                }

                                            case 2:
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}
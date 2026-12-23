using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests for the spaces next to <c>when</c>: one space in front of and one behind the <c>when</c> of a <c>case</c>
/// guard, a switch-expression arm, and a <c>catch</c> filter
/// </summary>
[TestClass]
public class WhenSpacingTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies that a <c>case</c> guard gets one space in front of <c>when</c> behind a pattern that ends in a parenthesis, a
    /// brace, a bracket, or a literal
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-020")]
    public void CaseGuardBehindATokenThatIsNotAWordGetsOneSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object o, bool b)
                                 {
                                     switch (o)
                                     {
                                         case (1, 2)when b:
                                             break;

                                         case { }when b:
                                             break;

                                         case [1]when b:
                                             break;

                                         case "x"when b:
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(object o, bool b)
                                    {
                                        switch (o)
                                        {
                                            case (1, 2) when b:
                                                break;

                                            case { } when b:
                                                break;

                                            case [1] when b:
                                                break;

                                            case "x" when b:
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a run of whitespace in front of the <c>when</c> of a <c>case</c> guard behind an identifier becomes one space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-020")]
    public void CaseGuardBehindAnIdentifierGetsOneSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object o, bool b)
                                 {
                                     switch (o)
                                     {
                                         case int i   when b:
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(object o, bool b)
                                    {
                                        switch (o)
                                        {
                                            case int i when b:
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the guard of a switch-expression arm gets one space in front of <c>when</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-020")]
    public void SwitchExpressionArmGuardGetsOneSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(object o, bool b)
                                 {
                                     return o switch
                                            {
                                                "x"when b => 1,
                                                (1, 2)when b => 2,
                                                _ => 0
                                            };
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(object o, bool b)
                                    {
                                        return o switch
                                               {
                                                   "x" when b => 1,
                                                   (1, 2) when b => 2,
                                                   _ => 0
                                               };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the filter of a <c>catch</c> clause gets one space in front of <c>when</c>, with and without a declared
    /// variable
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-020")]
    public void CatchFilterGetsOneSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool b)
                                 {
                                     try
                                     {
                                     }
                                     catch (System.ArgumentException e)when (e != null)
                                     {
                                     }
                                     catch (System.Exception)  when (b)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool b)
                                    {
                                        try
                                        {
                                        }
                                        catch (System.ArgumentException e) when (e != null)
                                        {
                                        }
                                        catch (System.Exception) when (b)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the space behind <c>when</c> is one space: a <c>when</c> directly in front of its parenthesized condition
    /// gets the space, and a spaced one keeps it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-041")]
    public void SpaceBehindWhenIsOneSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object o)
                                 {
                                     switch (o)
                                     {
                                         case int i when(i > 0):
                                             break;

                                         case int j when (j < 0):
                                             break;
                                     }

                                     try
                                     {
                                     }
                                     catch (System.Exception e) when(e != null)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(object o)
                                    {
                                        switch (o)
                                        {
                                            case int i when (i > 0):
                                                break;

                                            case int j when (j < 0):
                                                break;
                                        }

                                        try
                                        {
                                        }
                                        catch (System.Exception e) when (e != null)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of the space behind <c>when</c>: a prefix operator and a parenthesis behind the
    /// <c>when</c> of a <c>case</c> guard, a <c>catch</c> filter, and a switch-expression arm get one space in front of them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-041")]
    public void SpecExampleEveryWhenGetsOneSpaceBehindIt()
    {
        // Arrange
        const string input = """
                             class W
                             {
                                 int M(int i, bool b)
                                 {
                                     switch (i)
                                     {
                                         case 2 when!b:
                                             return 8;
                                         case 3 when-i > 0:
                                             return 9;
                                     }

                                     try
                                     {
                                     }
                                     catch (System.Exception) when(b)
                                     {
                                     }

                                     return i switch
                                            {
                                                int when(b) => 10,
                                                _ => 0,
                                            };
                                 }
                             }
                             """;
        const string expected = """
                                class W
                                {
                                    int M(int i, bool b)
                                    {
                                        switch (i)
                                        {
                                            case 2 when !b:
                                                return 8;
                                            case 3 when -i > 0:
                                                return 9;
                                        }

                                        try
                                        {
                                        }
                                        catch (System.Exception) when (b)
                                        {
                                        }

                                        return i switch
                                               {
                                                   int when (b) => 10,
                                                   _ => 0,
                                               };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the tokens behind <c>when</c> that the specification example does not show: a literal, a bitwise complement, a
    /// prefix increment, and a run of spaces in front of a word get one space, in a <c>case</c> guard, in a switch-expression arm,
    /// and in a <c>catch</c> filter without a declaration
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-041")]
    public void TokenBehindWhenGetsOneSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(string s, int i, bool b)
                                 {
                                     switch (s)
                                     {
                                         case { } when"a" == s:
                                             return 1;
                                         case { } when~i > 0:
                                             return 2;
                                         case { } when   b:
                                             return 3;
                                     }

                                     try
                                     {
                                     }
                                     catch when(b)
                                     {
                                     }

                                     return i switch
                                            {
                                                > 0 when++i > 2 => 4,
                                                _ => 0
                                            };
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(string s, int i, bool b)
                                    {
                                        switch (s)
                                        {
                                            case { } when "a" == s:
                                                return 1;
                                            case { } when ~i > 0:
                                                return 2;
                                            case { } when b:
                                                return 3;
                                        }

                                        try
                                        {
                                        }
                                        catch when (b)
                                        {
                                        }

                                        return i switch
                                               {
                                                   > 0 when ++i > 2 => 4,
                                                   _ => 0
                                               };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the rule: an identifier named <c>when</c> is no <c>when</c> keyword, so its invocation's argument
    /// list stays tight
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-041")]
    [Requirement("FMT-SPACE-034")]
    public void InvokedIdentifierNamedWhenStaysTight()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M()
                                 {
                                     return when (1) + when(2);
                                 }

                                 int when(int x)
                                 {
                                     return x;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M()
                                    {
                                        return when(1) + when(2);
                                    }

                                    int when(int x)
                                    {
                                        return x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment <c>when</c> carries keeps its place and the condition follows it after one space, and that a
    /// delimited documentation comment the condition carries keeps the whitespace in front of it and gets one space behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-041")]
    [Requirement("FMT-SPACE-013")]
    [Requirement("FMT-SPACE-014")]
    [Requirement("FMT-SPACE-046")]
    public void CommentBehindWhenKeepsItsPlace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object o, bool b)
                                 {
                                     switch (o)
                                     {
                                         case int i when/* a */(i > 0):
                                             break;
                                     }

                                     try
                                     {
                                     }
                                     catch (System.Exception) when /** b */(b)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(object o, bool b)
                                    {
                                        switch (o)
                                        {
                                            case int i when /* a */ (i > 0):
                                                break;
                                        }

                                        try
                                        {
                                        }
                                        catch (System.Exception) when /** b */ (b)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break behind <c>when</c>, alone or with a directive in the gap, is kept: the rule decides only a gap on
    /// one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-001")]
    public void LineBreakBehindWhenIsKept()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool b)
                                 {
                                     try
                                     {
                                     }
                                     catch (System.Exception) when
                                         (b)
                                     {
                                     }

                                     try
                                     {
                                     }
                                     catch (System.Exception) when
                             #if DEBUG
                             #endif
                                         (!b)
                                     {
                                     }
                                 }
                             }
                             """;

        // Act & Assert
        AssertLineBreakIsKept(input, "when", "(b)");
        AssertLineBreakIsKept(input, "#endif", "(!b)");
    }

    /// <summary>
    /// Verifies that a <c>case</c> guard wrapped in front of <c>when</c> is joined and spaced like the same guard written on one
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-020")]
    [Requirement("FMT-BREAK-031")]
    public void JoinedCaseGuardIsSpacedLikeTheSameGuardOnOneLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object o, bool b)
                                 {
                                     switch (o)
                                     {
                                         case (1, 2)
                                             when b:
                                             break;

                                         case "x"
                                             when b:
                                             break;

                                         case int i
                                             when b:
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(object o, bool b)
                                    {
                                        switch (o)
                                        {
                                            case (1, 2) when b:
                                                break;

                                            case "x" when b:
                                                break;

                                            case int i when b:
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment the pattern carries in front of <c>when</c> keeps its place, and <c>when</c> follows it after one
    /// space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-020")]
    [Requirement("FMT-SPACE-013")]
    [Requirement("FMT-SPACE-046")]
    public void CommentInFrontOfWhenKeepsItsPlace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(object o, bool b)
                                 {
                                     switch (o)
                                     {
                                         case (1, 2)/* a */when b:
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(object o, bool b)
                                    {
                                        switch (o)
                                        {
                                            case (1, 2) /* a */ when b:
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}
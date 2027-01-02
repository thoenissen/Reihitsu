using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.SwitchCaseBraces;

/// <summary>
/// Tests that a switch section stays unbraced where the code of another build next to a conditional directive could break its
/// braces, and that the other sections of the switch get them (FMT-SWITCH-010)
/// </summary>
[TestClass]
public class SwitchSectionConditionalDirectiveTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the example of a conditional directive in the block of an <c>if</c> and in an argument list: both sections stay
    /// unbraced, and a <c>#pragma</c> in the block of an <c>if</c> does not count
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    public void ConditionalDirectiveInsideAStatementKeepsTheSectionUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             if (b)
                                             {
                             #if DEBUG
                                                 N(1);
                             #endif
                                                 N(2);
                                             }
                                             break;
                                         case 2:
                                             N(
                             #if X
                                               1
                             #else
                                               2
                             #endif
                                               );
                                             break;
                                         case 3:
                                             if (b)
                                             {
                             #pragma warning disable CS0618
                                                 N(4);
                             #pragma warning restore CS0618
                                             }
                                             break;
                                     }
                                 }

                                 void N(int i)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                if (b)
                                                {
                                #if DEBUG
                                                    N(1);
                                #endif
                                                    N(2);
                                                }
                                                break;

                                            case 2:
                                                N(
                                #if X
                                                  1
                                #else
                                                  2
                                #endif
                                                  );
                                                break;

                                            case 3:
                                                {
                                                    if (b)
                                                    {
                                #pragma warning disable CS0618
                                                        N(4);
                                #pragma warning restore CS0618
                                                    }
                                                }
                                                break;
                                        }
                                    }

                                    void N(int i)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of a conditional group that starts inside a section and ends in the next one: neither section is braced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    public void GroupThatHoldsTheEndOfASectionKeepsTheSectionUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             if (b)
                             #if !X
                                                 N(1);
                                                 break;
                                         case 2:
                             #endif
                                                 N(2);
                                             N(3);
                                             break;
                                         case 3:
                                             N(4);
                                             N(5);
                                             break;
                                     }
                                 }

                                 void N(int i)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                if (b)
                                #if !X
                                                    N(1);
                                                break;

                                            case 2:
                                #endif
                                                N(2);
                                                N(3);
                                                break;

                                            case 3:
                                                {
                                                    N(4);
                                                    N(5);
                                                }
                                                break;
                                        }
                                    }

                                    void N(int i)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of a conditional directive inside a label, whose section stays unbraced, next to a <c>#pragma</c> inside a
    /// label, which does not count, and one in front of a <c>break</c>, which does
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    public void ConditionalDirectiveInsideALabelKeepsTheSectionUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1
                             #if X
                                             when b: a = b ? 3
                             #endif
                                             : N(1);
                                             N(2);
                                             break;
                                         case 2
                             #pragma warning disable CS0618
                                             : N(3);
                             #pragma warning restore CS0618
                                             break;
                                         case 3 when a
                             #pragma warning disable CS0618
                                             > 2:
                                             N(4);
                                             break;
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1
                                #if X
                                                when b: a = b ? 3
                                #endif
                                                :
                                                N(1);
                                                N(2);
                                                break;

                                            case 2
                                #pragma warning disable CS0618
                                                :
                                                N(3);
                                #pragma warning restore CS0618
                                                break;

                                            case 3 when a
                                #pragma warning disable CS0618
                                                        > 2:
                                                {
                                                    N(4);
                                                }
                                                break;
                                        }
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of an <c>#if</c> directly behind a section that ends in a <c>try</c> and behind one whose loop ends in an
    /// <c>if</c> without <c>else</c>: both sections stay unbraced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    public void IfDirectiveBehindASectionThatEndsInATryOrAnIfKeepsTheSectionUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             try
                                             {
                                                 return N(1);
                                             }
                                             catch
                                             {
                                                 return 0;
                                             }
                             #if X
                                             finally
                                             {
                                                 N(2);
                                             }
                             #endif
                                         case 2:
                                             return N(3);
                                         case 3:
                                             while (true)
                                                 if (b)
                                                     return N(4);
                             #if X
                                                 else
                                                     return N(5);
                             #endif
                                         case 4:
                                             return N(6);
                                         case 5:
                                             N(7);
                                             return N(8);
                                     }

                                     return 0;
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                try
                                                {
                                                    return N(1);
                                                }
                                                catch
                                                {
                                                    return 0;
                                                }

                                #if X
                                                finally
                                                {
                                                    N(2);
                                                }
                                #endif

                                            case 2:
                                                return N(3);
                                            case 3:
                                                while (true)
                                                    if (b)
                                                    {
                                                        return N(4);
                                                    }

                                #if X
                                                    else
                                                        return N(5);
                                #endif

                                            case 4:
                                                return N(6);
                                            case 5:
                                                {
                                                    N(7);

                                                    return N(8);
                                                }
                                        }

                                        return 0;
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of an <c>#if</c> behind a section that ends in an <c>if</c> with an <c>else</c> and behind a terminal
    /// <c>break</c>: both sections are braced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    public void IfDirectiveBehindASectionThatEndsInNeitherStatementDoesNotCount()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             if (b)
                                                 return N(1);
                                             else
                                                 return N(2);
                             #if X
                                         case 2:
                                             return N(3);
                             #endif
                                         case 3:
                                             return N(4);
                                         case 4:
                                             try
                                             {
                                                 N(5);
                                             }
                                             catch
                                             {
                                             }
                                             break;
                             #if X
                                         case 5:
                                             return N(6);
                             #endif
                                     }

                                     return 0;
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                {
                                                    if (b)
                                                    {
                                                        return N(1);
                                                    }
                                                    else
                                                    {
                                                        return N(2);
                                                    }
                                                }

                                #if X
                                            case 2:
                                                return N(3);
                                #endif

                                            case 3:
                                                return N(4);
                                            case 4:
                                                {
                                                    try
                                                    {
                                                        N(5);
                                                    }
                                                    catch
                                                    {
                                                    }
                                                }
                                                break;
                                #if X
                                            case 5:
                                                return N(6);
                                #endif
                                        }

                                        return 0;
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of a group that starts in front of the switch's first section: its <c>#else</c> behind the second section
    /// does not keep that section unbraced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    public void ElseDirectiveOfAGroupInFrontOfTheSectionDoesNotCount()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                             #if !X
                                         case 1:
                                             return N(1);
                                         case 2:
                                             while (true)
                                                 if (b)
                                                     return N(2);
                             #else
                                         case 1:
                                             return N(3);
                             #endif
                                     }

                                     return 0;
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                #if !X
                                            case 1:
                                                return N(1);
                                            case 2:
                                                {
                                                    while (true)
                                                    {
                                                        if (b)
                                                        {
                                                            return N(2);
                                                        }
                                                    }
                                                }
                                #else
                                            case 1:
                                                return N(3);
                                #endif
                                        }

                                        return 0;
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of code of another build in a later section: the sections that declare a local or a label stay unbraced,
    /// and the section whose local stands in a nested block is braced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    public void SectionWithALocalOrALabelStaysUnbracedNextToAConditionalDirectiveInTheSwitch()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             int y = 1;
                                             N(y);
                                             break;
                                         case 2:
                                             again:
                                             N(2);
                                             break;
                                         case 3:
                                             if (b)
                                             {
                                                 int z = 3;
                                                 N(z);
                                             }
                                             break;
                             #if X
                                         case 4:
                                             y = 4;
                                             N(y);
                                             goto again;
                             #endif
                                         case 5:
                                             N(5);
                                             break;
                                     }
                                 }

                                 void N(int i)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                int y = 1;

                                                N(y);
                                                break;

                                            case 2:
                                                again:
                                                N(2);
                                                break;

                                            case 3:
                                                {
                                                    if (b)
                                                    {
                                                        int z = 3;

                                                        N(z);
                                                    }
                                                }
                                                break;
                                #if X
                                            case 4:
                                                y = 4;
                                                N(y);
                                                goto again;
                                #endif
                                            case 5:
                                                N(5);
                                                break;
                                        }
                                    }

                                    void N(int i)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of code of another build directly behind a section that declares an <c>out</c> variable: the section stays
    /// unbraced, and one that declares nothing is braced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    public void SectionWithALocalStaysUnbracedInFrontOfAConditionalGroupThatContinuesIt()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int a)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             if (T(out var z))
                                                 N(1);
                                             return N(2);
                             #if X
                                             again:
                                             return N(z);
                             #endif
                                         case 2:
                                             return N(3);
                                         case 3:
                                             N(4);
                                             return N(5);
                                     }

                                     return 0;
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }

                                 bool T(out int i)
                                 {
                                     i = 0;

                                     return true;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                if (T(out var z))
                                                {
                                                    N(1);
                                                }

                                                return N(2);
                                #if X
                                                again:
                                                return N(z);
                                #endif
                                            case 2:
                                                return N(3);
                                            case 3:
                                                {
                                                    N(4);

                                                    return N(5);
                                                }
                                        }

                                        return 0;
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }

                                    bool T(out int i)
                                    {
                                        i = 0;

                                        return true;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of a <c>#pragma</c> in the switch and conditional directives only in front of and behind it: the section
    /// that declares a local is braced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    public void PragmaInTheSwitchAndConditionalDirectivesAroundItDoNotKeepALocalUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a)
                                 {
                             #if X
                                     a++;
                             #endif
                                     switch (a)
                                     {
                                         case 1:
                                             int y = 1;
                                             N(y);
                                             break;
                             #pragma warning disable CS0618
                                         case 2:
                                             N(2);
                                             break;
                             #pragma warning restore CS0618
                                     }
                             #if X
                                     N(3);
                             #endif
                                 }

                                 void N(int i)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a)
                                    {
                                #if X
                                        a++;
                                #endif
                                        switch (a)
                                        {
                                            case 1:
                                                {
                                                    int y = 1;

                                                    N(y);
                                                }
                                                break;
                                #pragma warning disable CS0618
                                            case 2:
                                                N(2);
                                                break;
                                #pragma warning restore CS0618
                                        }
                                #if X
                                        N(3);
                                #endif
                                    }

                                    void N(int i)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional directive in the block of a lambda, between two elements of an array initializer, or in a
    /// <c>when</c> clause keeps its section unbraced, and that a section without one between them is braced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    public void ConditionalDirectiveInALambdaAnInitializerOrAWhenClauseKeepsTheSectionUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             R(() =>
                                             {
                             #if X
                                                 N(1);
                             #elif Y
                                                 N(2);
                             #endif
                                             });
                                             break;
                                         case 2:
                                             N(3);
                                             N(4);
                                             break;
                                         case 3:
                                             S(new[]
                                             {
                                                 5,
                             #if X
                                                 6,
                             #endif
                                                 7
                                             });
                                             break;
                                         case 4 when b
                             #if X
                                             && a > 3
                             #endif
                                             :
                                             N(8);
                                             N(9);
                                             break;
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }

                                 void R(System.Action f)
                                 {
                                 }

                                 void S(System.Collections.Generic.IEnumerable<int> i)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                R(() =>
                                                  {
                                #if X
                                                    N(1);
                                #elif Y
                                                    N(2);
                                #endif
                                                  });
                                                break;

                                            case 2:
                                                {
                                                    N(3);
                                                    N(4);
                                                }
                                                break;

                                            case 3:
                                                S(new[]
                                                  {
                                                      5,
                                #if X
                                                    6,
                                #endif
                                                      7
                                                  });
                                                break;

                                            case 4 when b
                                #if X
                                                && a > 3
                                #endif
                                                :
                                                N(8);
                                                N(9);
                                                break;
                                        }
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }

                                    void R(System.Action f)
                                    {
                                    }

                                    void S(System.Collections.Generic.IEnumerable<int> i)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional directive in one section of a nested switch keeps that section and the outer section around it
    /// unbraced, while the other sections of both switches are braced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    public void NestedSwitchWithAConditionalDirectiveInOneSectionIsDecidedSectionBySection()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             switch (a + 1)
                                             {
                                                 case 1:
                                                     N(1);
                                                     N(2);
                                                     break;
                                                 case 2:
                                                     if (b)
                                                     {
                             #if X
                                                         N(3);
                             #endif
                                                         N(4);
                                                     }
                                                     break;
                                                 case 3:
                                                     N(5);
                                                     break;
                                             }
                                             break;
                                         case 2:
                                             N(6);
                                             N(7);
                                             break;
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                switch (a + 1)
                                                {
                                                    case 1:
                                                        {
                                                            N(1);
                                                            N(2);
                                                        }
                                                        break;

                                                    case 2:
                                                        if (b)
                                                        {
                                #if X
                                                            N(3);
                                #endif
                                                            N(4);
                                                        }
                                                        break;

                                                    case 3:
                                                        {
                                                            N(5);
                                                        }
                                                        break;
                                                }
                                                break;

                                            case 2:
                                                {
                                                    N(6);
                                                    N(7);
                                                }
                                                break;
                                        }
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional directive in a switch nested in another section counts for a section that declares a local
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    public void LocalStaysUnbracedNextToAConditionalDirectiveInANestedSwitchOfAnotherSection()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             int y = 1;
                                             N(y);
                                             break;
                                         case 2:
                                             switch (a + 1)
                                             {
                                                 case 1:
                                                     N(2);
                                                     N(3);
                                                     break;
                             #if X
                                                 case 2:
                                                     N(y = 4);
                                                     break;
                             #endif
                                             }
                                             break;
                                         case 3:
                                             N(5);
                                             N(6);
                                             break;
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                int y = 1;

                                                N(y);
                                                break;

                                            case 2:
                                                switch (a + 1)
                                                {
                                                    case 1:
                                                        {
                                                            N(2);
                                                            N(3);
                                                        }
                                                        break;
                                #if X
                                                    case 2:
                                                        N(y = 4);
                                                        break;
                                #endif
                                                }
                                                break;

                                            case 3:
                                                {
                                                    N(5);
                                                    N(6);
                                                }
                                                break;
                                        }
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a section of a nested switch that declares a local is braced when the conditional directives stand only in the
    /// outer switch, and that this local does not count for the outer section
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    public void LocalOfANestedSwitchIsBracedNextToAConditionalDirectiveInTheOuterSwitchOnly()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             switch (a + 1)
                                             {
                                                 case 1:
                                                     int y = 1;
                                                     N(y);
                                                     break;
                                                 case 2:
                                                     N(2);
                                                     break;
                                             }
                                             break;
                             #if X
                                         case 2:
                                             N(3);
                                             break;
                             #endif
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                {
                                                    switch (a + 1)
                                                    {
                                                        case 1:
                                                            {
                                                                int y = 1;

                                                                N(y);
                                                            }
                                                            break;

                                                        case 2:
                                                            {
                                                                N(2);
                                                            }
                                                            break;
                                                    }
                                                }
                                                break;
                                #if X
                                            case 2:
                                                N(3);
                                                break;
                                #endif
                                        }
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an <c>#if</c> behind a section that ends in a <c>try</c> with a <c>finally</c>, or in an <c>if</c> without
    /// <c>else</c> with a comment in front of the <c>#if</c>, keeps the section unbraced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    public void IfDirectiveBehindATryWithAFinallyOrBehindACommentKeepsTheSectionUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             try
                                             {
                                                 return;
                                             }
                                             finally
                                             {
                                                 N(1);
                                             }
                             #if X
                                         case 2:
                                             N(2);
                                             break;
                             #endif
                                         case 3:
                                             N(3);
                                             N(4);
                                             break;
                                         case 4:
                                             while (true)
                                                 if (b)
                                                     return;
                                             // Comment
                             #if X
                                                 else
                                                     return;
                             #endif
                                         case 5:
                                             N(5);
                                             break;
                                         case 6:
                                             N(6);
                                             N(7);
                                             break;
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                try
                                                {
                                                    return;
                                                }
                                                finally
                                                {
                                                    N(1);
                                                }

                                #if X
                                            case 2:
                                                N(2);
                                                break;
                                #endif

                                            case 3:
                                                N(3);
                                                N(4);
                                                break;

                                            case 4:
                                                while (true)
                                                    if (b)
                                                    {
                                                        return;
                                                    }

                                            // Comment
                                #if X
                                                    else
                                                        return;
                                #endif

                                            case 5:
                                                N(5);
                                                break;

                                            case 6:
                                                {
                                                    N(6);
                                                    N(7);
                                                }
                                                break;
                                        }
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an <c>#if</c> between the last section of the switch and its closing brace keeps that section unbraced when it
    /// ends in an <c>else</c> that ends in an <c>if</c> without <c>else</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    public void IfDirectiveInFrontOfTheClosingBraceOfTheSwitchKeepsTheSectionUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             N(6);
                                             N(7);
                                             break;
                                         case 2:
                                             if (b)
                                                 return;
                                             else
                                                 while (true)
                                                     if (a > 7)
                                                         return;
                             #if X
                                                     else
                                                         return;
                             #endif
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                {
                                                    N(6);
                                                    N(7);
                                                }
                                                break;

                                            case 2:
                                                if (b)
                                                {
                                                    return;
                                                }
                                                else
                                                    while (true)
                                                        if (a > 7)
                                                        {
                                                            return;
                                                        }
                                #if X
                                                        else
                                                            return;
                                #endif
                                        }
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an <c>#else</c> of the group a section stands in, and an <c>#if</c> nested in that later branch, do not keep the
    /// section unbraced, while an <c>#if</c> directly behind the <c>#endif</c> of such a group does
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    public void OnlyAnIfDirectiveOfAGroupBehindTheSectionKeepsItUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                             #if !X
                                         case 1:
                                             return;
                                         case 2:
                                             while (true)
                                                 if (b)
                                                     return;
                             #else
                             #if Y
                                         case 1:
                                             return;
                             #endif
                             #endif
                                         case 3:
                                             N(3);
                                             break;
                             #if !X
                                         case 4:
                                             return;
                                         case 5:
                                             while (true)
                                                 if (b)
                                                     return;
                             #endif
                             #if Y && !X
                                                 else
                                                     return;
                             #endif
                                         case 6:
                                             N(6);
                                             break;
                                         case 7:
                                             N(7);
                                             N(8);
                                             break;
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                #if !X
                                            case 1:
                                                return;
                                            case 2:
                                                {
                                                    while (true)
                                                    {
                                                        if (b)
                                                        {
                                                            return;
                                                        }
                                                    }
                                                }
                                #else
                                #if Y
                                            case 1:
                                                return;
                                #endif
                                #endif

                                            case 3:
                                                N(3);
                                                break;
                                #if !X
                                            case 4:
                                                return;
                                            case 5:
                                                while (true)
                                                    if (b)
                                                    {
                                                        return;
                                                    }
                                #endif

                                #if Y && !X
                                                    else
                                                        return;
                                #endif

                                            case 6:
                                                N(6);
                                                break;

                                            case 7:
                                                {
                                                    N(7);
                                                    N(8);
                                                }
                                                break;
                                        }
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>#pragma</c> directly behind a section that ends in a <c>try</c> does not keep it unbraced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    public void PragmaBehindATryDoesNotKeepTheSectionUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             try
                                             {
                                                 return;
                                             }
                                             catch
                                             {
                                                 return;
                                             }
                             #pragma warning disable CS0618
                                         case 2:
                                             N(2);
                                             break;
                             #pragma warning restore CS0618
                                         case 3:
                                             N(3);
                                             break;
                                         case 4:
                                             N(4);
                                             N(5);
                                             break;
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                {
                                                    try
                                                    {
                                                        return;
                                                    }
                                                    catch
                                                    {
                                                        return;
                                                    }
                                                }

                                #pragma warning disable CS0618
                                            case 2:
                                                N(2);
                                                break;
                                #pragma warning restore CS0618
                                            case 3:
                                                N(3);
                                                break;

                                            case 4:
                                                {
                                                    N(4);
                                                    N(5);
                                                }
                                                break;
                                        }
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a constant, a deconstruction, and a local function keep their section unbraced next to a conditional directive in
    /// the switch
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    [Requirement("FMT-SWITCH-014")]
    public void SectionWithALocalDeclarationStaysUnbracedNextToAConditionalDirective()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             const int c = 1;
                                             N(c);
                                             break;
                                         case 2:
                                             var (d, e) = (1, 2);
                                             N(d + e);
                                             break;
                                         case 3:
                                             (var f, var g) = (1, 2);
                                             N(f + g);
                                             break;
                                         case 4:
                                             N(4);
                                             void H()
                                             {
                                                 N(4);
                                             }
                                             break;
                                         case 5:
                                             N(11);
                                             N(12);
                                             break;
                             #if X
                                         case 6:
                                             N(3);
                                             break;
                             #endif
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                const int c = 1;

                                                N(c);
                                                break;

                                            case 2:
                                                var (d, e) = (1, 2);

                                                N(d + e);
                                                break;

                                            case 3:
                                                (var f, var g) = (1, 2);

                                                N(f + g);
                                                break;

                                            case 4:
                                                N(4);
                                                void H()
                                                {
                                                    N(4);
                                                }
                                                break;

                                            case 5:
                                                {
                                                    N(11);
                                                    N(12);
                                                }
                                                break;
                                #if X
                                            case 6:
                                                N(3);
                                                break;
                                #endif
                                        }
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a variable that the expression of an expression statement or of a <c>throw</c> declares keeps its section unbraced
    /// next to a conditional directive in the switch
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    [Requirement("FMT-SWITCH-014")]
    public void SectionWithAVariableDeclaredInAStatementExpressionStaysUnbracedNextToAConditionalDirective()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             T(out var i);
                                             N(i);
                                             break;
                                         case 2:
                                             N(9);
                                             throw new System.Exception(T(out var m) ? "a" : "b");
                                         case 3:
                                             N(10);
                                             N(T(out var n) ? n : 0);
                                             return;
                                         case 4:
                                             N(11);
                                             N(12);
                                             break;
                             #if X
                                         case 5:
                                             N(3);
                                             break;
                             #endif
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }

                                 bool T(out int i)
                                 {
                                     i = 0;

                                     return true;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                T(out var i);
                                                N(i);
                                                break;

                                            case 2:
                                                N(9);

                                                throw new System.Exception(T(out var m) ? "a" : "b");
                                            case 3:
                                                N(10);
                                                N(T(out var n) ? n : 0);

                                                return;
                                            case 4:
                                                {
                                                    N(11);
                                                    N(12);
                                                }
                                                break;
                                #if X
                                            case 5:
                                                N(3);
                                                break;
                                #endif
                                        }
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }

                                    bool T(out int i)
                                    {
                                        i = 0;

                                        return true;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a variable that the condition of an <c>if</c>, the governing expression of a nested <c>switch</c>, or the
    /// expression of a <c>lock</c> declares keeps its section unbraced next to a conditional directive in the switch
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    [Requirement("FMT-SWITCH-014")]
    public void SectionWithAVariableDeclaredInAStatementHeaderStaysUnbracedNextToAConditionalDirective()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b, object o)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             if (o is int j)
                                             {
                                                 N(j);
                                             }
                                             break;
                                         case 2:
                                             switch (T(out var k))
                                             {
                                                 case true:
                                                     N(k);
                                                     break;
                                             }
                                             break;
                                         case 3:
                                             lock (T(out var l) ? this : new C())
                                             {
                                                 N(l);
                                             }
                                             break;
                                         case 4:
                                             N(11);
                                             N(12);
                                             break;
                             #if X
                                         case 5:
                                             N(3);
                                             break;
                             #endif
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }

                                 bool T(out int i)
                                 {
                                     i = 0;

                                     return true;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b, object o)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                if (o is int j)
                                                {
                                                    N(j);
                                                }
                                                break;

                                            case 2:
                                                switch (T(out var k))
                                                {
                                                    case true:
                                                        N(k);
                                                        break;
                                                }
                                                break;

                                            case 3:
                                                lock (T(out var l) ? this : new C())
                                                {
                                                    N(l);
                                                }
                                                break;

                                            case 4:
                                                {
                                                    N(11);
                                                    N(12);
                                                }
                                                break;
                                #if X
                                            case 5:
                                                N(3);
                                                break;
                                #endif
                                        }
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }

                                    bool T(out int i)
                                    {
                                        i = 0;

                                        return true;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a variable that C# scopes to a <c>for</c>, a <c>while</c>, or a <c>using</c> statement does not keep its section
    /// unbraced next to a conditional directive in the switch
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    [Requirement("FMT-SWITCH-014")]
    public void SectionWithAVariableOfALoopOrAUsingIsBracedNextToAConditionalDirective()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             for (var c = 0; c < 2; c++)
                                             {
                                                 N(c);
                                             }
                                             break;
                                         case 2:
                                             while (T(out var d))
                                             {
                                                 N(d);
                                             }
                                             break;
                                         case 3:
                                             using (var e = new System.IO.MemoryStream())
                                             {
                                                 N(3);
                                             }
                                             break;
                             #if X
                                         case 4:
                                             N(8);
                                             break;
                             #endif
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }

                                 bool T(out int i)
                                 {
                                     i = 0;

                                     return true;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                {
                                                    for (var c = 0; c < 2; c++)
                                                    {
                                                        N(c);
                                                    }
                                                }
                                                break;

                                            case 2:
                                                {
                                                    while (T(out var d))
                                                    {
                                                        N(d);
                                                    }
                                                }
                                                break;

                                            case 3:
                                                {
                                                    using (var e = new System.IO.MemoryStream())
                                                    {
                                                        N(3);
                                                    }
                                                }
                                                break;
                                #if X
                                            case 4:
                                                N(8);
                                                break;
                                #endif
                                        }
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }

                                    bool T(out int i)
                                    {
                                        i = 0;

                                        return true;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a variable of an <c>else if</c>, a lambda, or a query clause does not keep its section unbraced next to a
    /// conditional directive in the switch
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    [Requirement("FMT-SWITCH-014")]
    public void SectionWithADeclarationInAnInnerScopeIsBracedNextToAConditionalDirective()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int a, bool b, object o)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             if (b)
                                             {
                                                 N(4);
                                             }
                                             else if (o is int f)
                                             {
                                                 N(f);
                                             }
                                             break;
                                         case 2:
                                             R(() =>
                                             {
                                                 var g = 5;
                                                 N(g);
                                             });
                                             break;
                                         case 3:
                                             S(from h in new[] { o } where h is int i && i > 5 select 5);
                                             N(6);
                                             break;
                             #if X
                                         case 4:
                                             N(8);
                                             break;
                             #endif
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }

                                 void R(System.Action f)
                                 {
                                 }

                                 void S(System.Collections.Generic.IEnumerable<int> i)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                class C
                                {
                                    void M(int a, bool b, object o)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                {
                                                    if (b)
                                                    {
                                                        N(4);
                                                    }
                                                    else if (o is int f)
                                                    {
                                                        N(f);
                                                    }
                                                }
                                                break;

                                            case 2:
                                                {
                                                    R(() =>
                                                      {
                                                          var g = 5;

                                                          N(g);
                                                      });
                                                }
                                                break;

                                            case 3:
                                                {
                                                    S(from h in new[] { o }
                                                      where h is int i && i > 5
                                                      select 5);
                                                    N(6);
                                                }
                                                break;
                                #if X
                                            case 4:
                                                N(8);
                                                break;
                                #endif
                                        }
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }

                                    void R(System.Action f)
                                    {
                                    }

                                    void S(System.Collections.Generic.IEnumerable<int> i)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional directive in a section in front of the declaring one counts for a section that declares a local
    /// function
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    public void LocalFunctionStaysUnbracedNextToAConditionalDirectiveInASectionInFrontOfIt()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             if (b)
                                             {
                             #if X
                                                 H();
                             #endif
                                                 N(1);
                                             }
                                             break;
                                         case 2:
                                             H();
                                             void H()
                                             {
                                                 N(2);
                                             }
                                             break;
                                         case 3:
                                             N(3);
                                             N(4);
                                             break;
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                if (b)
                                                {
                                #if X
                                                    H();
                                #endif
                                                    N(1);
                                                }
                                                break;

                                            case 2:
                                                H();
                                                void H()
                                                {
                                                    N(2);
                                                }
                                                break;

                                            case 3:
                                                {
                                                    N(3);
                                                    N(4);
                                                }
                                                break;
                                        }
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional directive in the block of an <c>if</c> in a later section counts for a section whose <c>if</c>
    /// condition declares a variable
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    public void OutVariableStaysUnbracedNextToAConditionalDirectiveInABlockOfALaterSection()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             if (T(out var z))
                                             {
                                                 N(z);
                                             }
                                             break;
                                         case 2:
                                             if (b)
                                             {
                             #if X
                                                 N(T(out z) ? z : 0);
                             #endif
                                                 N(2);
                                             }
                                             break;
                                         case 3:
                                             N(3);
                                             N(4);
                                             break;
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }

                                 bool T(out int i)
                                 {
                                     i = 0;

                                     return true;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                if (T(out var z))
                                                {
                                                    N(z);
                                                }
                                                break;

                                            case 2:
                                                if (b)
                                                {
                                #if X
                                                    N(T(out z) ? z : 0);
                                #endif
                                                    N(2);
                                                }
                                                break;

                                            case 3:
                                                {
                                                    N(3);
                                                    N(4);
                                                }
                                                break;
                                        }
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }

                                    bool T(out int i)
                                    {
                                        i = 0;

                                        return true;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional group in front of the closing brace of the switch counts for a section that declares a local
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    public void LocalStaysUnbracedNextToAConditionalDirectiveInFrontOfTheClosingBraceOfTheSwitch()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             int y = 1;
                                             N(y);
                                             break;
                                         case 2:
                                             N(2);
                                             N(3);
                                             break;
                             #if X
                                         case 3:
                                             N(y = 4);
                                             break;
                             #endif
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                int y = 1;

                                                N(y);
                                                break;

                                            case 2:
                                                {
                                                    N(2);
                                                    N(3);
                                                }
                                                break;
                                #if X
                                            case 3:
                                                N(y = 4);
                                                break;
                                #endif
                                        }
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional directive between the <c>switch</c> keyword and the opening brace does not keep a section that
    /// declares a local unbraced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    public void ConditionalDirectiveInTheHeaderOfTheSwitchDoesNotKeepALocalUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     switch (a
                             #if X
                                             + 1
                             #endif
                                            )
                             #if Y
                             #endif
                                     {
                                         case 1:
                                             int y = 1;
                                             N(y);
                                             break;
                                         case 2:
                                             N(2);
                                             N(3);
                                             break;
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        switch (a
                                #if X
                                                + 1
                                #endif
                                            )
                                #if Y
                                #endif
                                        {
                                            case 1:
                                                {
                                                    int y = 1;

                                                    N(y);
                                                }
                                                break;

                                            case 2:
                                                {
                                                    N(2);
                                                    N(3);
                                                }
                                                break;
                                        }
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a section that already has braces keeps them with a conditional directive inside or behind it and with a local, as
    /// brace insertion never removes braces
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    [Requirement("FMT-SWITCH-009")]
    public void BracedSectionKeepsItsBracesNextToAConditionalDirective()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             {
                                                 int y = 1;

                                                 if (b)
                                                 {
                             #if X
                                                     N(y);
                             #endif
                                                     N(1);
                                                 }
                                             }
                                             break;

                                         case 2:
                                             {
                                                 while (true)
                                                 {
                                                     if (b)
                                                     {
                                                         return;
                                                     }
                                                 }
                                             }

                             #if X
                                         case 3:
                                             N(3);
                                             break;
                             #endif
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the outcome does not depend on the build: with the symbols of the groups defined, a section with a compiled group
    /// in a block or in an argument list stays unbraced, and the only section with a single simple statement is braced, because the
    /// unbraced sections still count for whether the switch is multi-line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    [Requirement("FMT-SWITCH-003")]
    public void CompiledConditionalDirectivesInsideASectionKeepItUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             if (b)
                                             {
                             #if DEBUG
                                                 N(1);
                             #endif
                                                 N(2);
                                             }
                                             break;
                                         case 2:
                                             N(
                             #if X
                                               1
                             #else
                                               2
                             #endif
                                               );
                                             break;
                                         case 3:
                                             N(3);
                                             break;
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                if (b)
                                                {
                                #if DEBUG
                                                    N(1);
                                #endif
                                                    N(2);
                                                }
                                                break;

                                            case 2:
                                                N(
                                #if X
                                                  1
                                #else
                                                  2
                                #endif
                                                  );
                                                break;

                                            case 3:
                                                {
                                                    N(3);
                                                }
                                                break;
                                        }
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, new CSharpParseOptions(preprocessorSymbols: ["DEBUG", "X"]));
    }

    /// <summary>
    /// Verifies that with the symbol of the group defined, a <c>finally</c> or an <c>else</c> in the group belongs to the last
    /// statement of the section, which stays unbraced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    public void FinallyThatIsCompiledFromAGroupKeepsItsSectionUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             try
                                             {
                                                 return;
                                             }
                                             catch
                                             {
                                                 return;
                                             }
                             #if X
                                             finally
                                             {
                                                 N(1);
                                             }
                             #endif
                                         case 2:
                                             N(2);
                                             break;
                                         case 3:
                                             while (true)
                                                 if (b)
                                                     return;
                             #if X
                                                 else
                                                     return;
                             #endif
                                         case 4:
                                             N(4);
                                             break;
                                         case 5:
                                             N(5);
                                             N(6);
                                             break;
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                try
                                                {
                                                    return;
                                                }
                                                catch
                                                {
                                                    return;
                                                }
                                #if X
                                                finally
                                                {
                                                    N(1);
                                                }
                                #endif

                                            case 2:
                                                N(2);
                                                break;

                                            case 3:
                                                while (true)
                                                    if (b)
                                                    {
                                                        return;
                                                    }
                                #if X
                                                    else
                                                    {
                                                        return;
                                                    }
                                #endif

                                            case 4:
                                                N(4);
                                                break;

                                            case 5:
                                                {
                                                    N(5);
                                                    N(6);
                                                }
                                                break;
                                        }
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, new CSharpParseOptions(preprocessorSymbols: ["X"]));
    }

    /// <summary>
    /// Verifies that with the symbol of the group defined, the use of a local and the <c>goto</c> in the group are compiled, so no
    /// section of the switch is braced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    [Requirement("FMT-SWITCH-011")]
    [Requirement("FMT-SWITCH-014")]
    public void CompiledUsesOfALocalAndALabelInAGroupLeaveTheWholeSwitchUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             int y = 1;
                                             N(y);
                                             break;
                                         case 2:
                                             again:
                                             N(2);
                                             break;
                                         case 3:
                                             N(3);
                                             N(4);
                                             break;
                             #if X
                                         case 4:
                                             y = 4;
                                             N(y);
                                             goto again;
                             #endif
                                         case 5:
                                             N(5);
                                             break;
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                int y = 1;

                                                N(y);
                                                break;

                                            case 2:
                                                again:
                                                N(2);
                                                break;

                                            case 3:
                                                N(3);
                                                N(4);
                                                break;
                                #if X
                                            case 4:
                                                y = 4;
                                                N(y);

                                                goto again;
                                #endif
                                            case 5:
                                                N(5);
                                                break;
                                        }
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, new CSharpParseOptions(preprocessorSymbols: ["X"]));
    }

    /// <summary>
    /// Verifies that a variable that a <c>yield return</c> declares keeps its section unbraced next to a conditional directive in the
    /// switch
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    [Requirement("FMT-SWITCH-014")]
    public void SectionThatDeclaresALocalInAYieldReturnStaysUnbracedNextToAConditionalDirective()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 System.Collections.Generic.IEnumerable<int> M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             yield return T(out var c) ? 1 : 2;
                                             N(c);
                                             break;
                                         case 2:
                                             N(2);
                                             yield return 3;
                                             break;
                             #if X
                                         case 3:
                                             N(c = 4);
                                             break;
                             #endif
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }

                                 bool T(out int i)
                                 {
                                     i = 0;

                                     return true;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    System.Collections.Generic.IEnumerable<int> M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                yield return T(out var c) ? 1 : 2;
                                                N(c);
                                                break;

                                            case 2:
                                                {
                                                    N(2);

                                                    yield return 3;
                                                }
                                                break;
                                #if X
                                            case 3:
                                                N(c = 4);
                                                break;
                                #endif
                                        }
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }

                                    bool T(out int i)
                                    {
                                        i = 0;

                                        return true;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a variable that the expression of a <c>return</c> declares keeps its section unbraced next to a conditional
    /// directive in the switch
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SWITCH-010")]
    [Requirement("FMT-SWITCH-014")]
    public void SectionThatDeclaresALocalInAReturnStaysUnbracedNextToAConditionalDirective()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int a, bool b)
                                 {
                                     switch (a)
                                     {
                                         case 1:
                                             N(1);
                                             return T(out var c) ? c : 0;
                                         case 2:
                                             N(2);
                                             return N(3);
                             #if X
                                         case 3:
                                             return N(c = 4);
                             #endif
                                         default:
                                             return 5;
                                     }
                                 }

                                 int N(int i)
                                 {
                                     return i;
                                 }

                                 bool T(out int i)
                                 {
                                     i = 0;

                                     return true;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int a, bool b)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                N(1);

                                                return T(out var c) ? c : 0;
                                            case 2:
                                                {
                                                    N(2);

                                                    return N(3);
                                                }

                                #if X
                                            case 3:
                                                return N(c = 4);
                                #endif

                                            default:
                                                return 5;
                                        }
                                    }

                                    int N(int i)
                                    {
                                        return i;
                                    }

                                    bool T(out int i)
                                    {
                                        i = 0;

                                        return true;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}
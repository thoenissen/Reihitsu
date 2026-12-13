using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the gaps behind the delegate, event, implicit, explicit, operator, and checked
/// keywords of a declaration head: the line breaks and the blank lines of each gap are removed, while a
/// comment, a directive, or disabled text in the gap refuses the input (FMT-UNSUP-017), each under LF and CRLF
/// line endings and on a second pass
/// </summary>
[TestClass]
public class DeclarationHeadKeywordJoinTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: the <c>delegate</c> keyword joins the return type, the <c>event</c>
    /// keyword joins the type, the <c>operator</c> keyword joins the operator token, and <c>implicit</c> and
    /// <c>operator</c> join the tokens behind them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-057")]
    public void SpecExampleDelegateEventAndOperatorKeywordsJoinTheTokenBehindThem()
    {
        // Arrange
        const string input = """
                             using System;

                             delegate
                                 int D();

                             class C
                             {
                                 public event
                                     Action E;

                                 public static C operator
                                     -(C a, C b)
                                 {
                                     return a;
                                 }

                                 public static implicit
                                     operator
                                     int(C c)
                                 {
                                     return 0;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                delegate int D();

                                class C
                                {
                                    public event Action E;

                                    public static C operator -(C a, C b)
                                    {
                                        return a;
                                    }

                                    public static implicit operator int(C c)
                                    {
                                        return 0;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the <c>event</c> keyword of an event declared with an accessor list joins the first token of
    /// its type
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-057")]
    public void EventKeywordOfAnEventWithAccessorsJoinsTheType()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 public event
                                     Action E
                                 {
                                     add
                                     {
                                     }
                                     remove
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    public event Action E
                                    {
                                        add
                                        {
                                        }
                                        remove
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the <c>delegate</c> keyword of a delegate declared inside a class joins a generic return type
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-057")]
    public void DelegateKeywordOfANestedDelegateJoinsAGenericReturnType()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 public delegate
                                     List<int> D();
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    public delegate List<int> D();
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that <c>explicit</c> joins <c>operator</c>, <c>operator</c> joins the conversion's type, and
    /// <c>operator</c> joins <c>true</c> and <c>false</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-057")]
    public void ExplicitConversionAndBooleanOperatorKeywordsJoinTheTokensBehindThem()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public static explicit
                                     operator
                                     long(C c)
                                 {
                                     return 0;
                                 }

                                 public static bool operator
                                     true(C c)
                                 {
                                     return true;
                                 }

                                 public static bool operator
                                     false(C c)
                                 {
                                     return false;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public static explicit operator long(C c)
                                    {
                                        return 0;
                                    }

                                    public static bool operator true(C c)
                                    {
                                        return true;
                                    }

                                    public static bool operator false(C c)
                                    {
                                        return false;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that <c>operator</c> joins <c>checked</c>, and that <c>checked</c> joins the operator token, which
    /// the join writes without whitespace and the spacing phase then separates by one space, and the type of a checked
    /// conversion
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-057")]
    [Requirement("FMT-BREAK-031")]
    [Requirement("FMT-SPACE-032")]
    public void CheckedOperatorKeywordsJoinTheTokensBehindThem()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public static C operator -(C a, C b)
                                 {
                                     return a;
                                 }

                                 public static C operator
                                     checked
                                     -(C a, C b)
                                 {
                                     return a;
                                 }

                                 public static explicit operator int(C c)
                                 {
                                     return 0;
                                 }

                                 public static explicit operator
                                     checked
                                     int(C c)
                                 {
                                     return 0;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public static C operator -(C a, C b)
                                    {
                                        return a;
                                    }

                                    public static C operator checked -(C a, C b)
                                    {
                                        return a;
                                    }

                                    public static explicit operator int(C c)
                                    {
                                        return 0;
                                    }

                                    public static explicit operator checked int(C c)
                                    {
                                        return 0;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the <c>operator</c> keyword of an instance compound assignment operator joins the operator
    /// token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-057")]
    public void OperatorKeywordJoinsACompoundAssignmentOperatorToken()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public void operator
                                     +=(int x)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public void operator +=(int x)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the <c>explicit</c> keyword of a conversion operator that implements an interface member
    /// explicitly joins the first token of the explicit interface specifier
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-057")]
    public void ExplicitKeywordJoinsTheExplicitInterfaceSpecifierOfAConversion()
    {
        // Arrange
        const string input = """
                             interface I<T>
                                 where T : I<T>
                             {
                                 static abstract explicit operator int(T t);
                             }

                             class C : I<C>
                             {
                                 static explicit
                                     I<C>.operator int(C c)
                                 {
                                     return 0;
                                 }
                             }
                             """;
        const string expected = """
                                interface I<T>
                                    where T : I<T>
                                {
                                    static abstract explicit operator int(T t);
                                }

                                class C : I<C>
                                {
                                    static explicit I<C>.operator int(C c)
                                    {
                                        return 0;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a blank line behind the <c>delegate</c> keyword goes with the join
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-057")]
    public void BlankLineBehindTheDelegateKeywordGoesWithTheJoin()
    {
        // Arrange
        const string input = """
                             delegate

                                 int D();
                             """;
        const string expected = """
                                delegate int D();
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies both sides of the trivia condition: a keyword gap without trivia is joined, and a keyword gap with a line comment
    /// refuses the input instead of keeping its line break
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-057")]
    [Requirement("FMT-UNSUP-017")]
    public void BareKeywordGapIsJoinedAndAKeywordGapWithACommentIsUnsupported()
    {
        // Arrange
        const string bareInput = """
                                 class C
                                 {
                                     public static C operator
                                         +(C a, C b)
                                     {
                                         return a;
                                     }
                                 }
                                 """;
        const string bareExpected = """
                                    class C
                                    {
                                        public static C operator +(C a, C b)
                                        {
                                            return a;
                                        }
                                    }
                                    """;
        const string commentInput = """
                                    class C
                                    {
                                        public static C operator // c
                                            -(C a, C b)
                                        {
                                            return a;
                                        }
                                    }
                                    """;

        // Act & Assert
        AssertRuleResult(bareInput, bareExpected);
        AssertUnsupportedFor(DeclarationHeadKeywordCommentReason, commentInput, "// c");
    }

    /// <summary>
    /// Verifies that a block comment on a line of its own behind the <c>delegate</c> keyword refuses the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-057")]
    [Requirement("FMT-UNSUP-017")]
    public void BlockCommentOnItsOwnLineBehindTheDelegateKeywordIsUnsupported()
    {
        // Arrange
        const string input = """
                             delegate
                                 /* c */
                                 int D();
                             """;

        // Act & Assert
        AssertUnsupportedFor(DeclarationHeadKeywordCommentReason, input, "/* c */");
    }

    /// <summary>
    /// Verifies that an <c>#if</c> group behind the <c>implicit</c> keyword refuses the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-057")]
    [Requirement("FMT-UNSUP-017")]
    public void ConditionalGroupBehindTheImplicitKeywordIsUnsupported()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public static implicit
                             #if X
                             #endif
                                     operator int(C c)
                                 {
                                     return 0;
                                 }
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(DeclarationHeadKeywordCommentReason, input, "#if X");
    }

    /// <summary>
    /// Verifies that a <c>#pragma</c> directive behind the <c>event</c> keyword of an event declared with an accessor list refuses
    /// the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-057")]
    [Requirement("FMT-UNSUP-017")]
    public void PragmaDirectiveBehindTheEventKeywordOfAnEventWithAccessorsIsUnsupported()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 public event
                             #pragma warning disable CS0067
                                     Action E
                                 {
                                     add
                                     {
                                     }
                                     remove
                                     {
                                     }
                                 }
                             #pragma warning restore CS0067
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(DeclarationHeadKeywordCommentReason, input, "#pragma warning disable CS0067");
    }

    /// <summary>
    /// Verifies that a block comment behind the <c>event</c> keyword of an event field refuses the input, as every
    /// comment inside an event field
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-057")]
    [Requirement("FMT-UNSUP-004")]
    public void BlockCommentBehindTheEventKeywordOfAnEventFieldIsRefused()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 public event /* c */
                                     Action E;
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(VariableDeclarationCommentReason, input, "/* c */");
    }

    /// <summary>
    /// Verifies that an <c>#if</c> group whose disabled text stands behind the <c>operator</c> keyword refuses the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-057")]
    [Requirement("FMT-UNSUP-017")]
    public void ConditionalGroupWithDisabledTextBehindTheOperatorKeywordIsUnsupported()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public static C operator
                             #if false
                                     disabled
                             #endif
                                     +(C a, C b)
                                 {
                                     return a;
                                 }
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(DeclarationHeadKeywordCommentReason, input, "#if false");
    }

    /// <summary>
    /// Verifies that a delimited documentation comment behind the <c>delegate</c> keyword on its line refuses the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-057")]
    [Requirement("FMT-UNSUP-017")]
    public void DelimitedDocumentationCommentBehindTheDelegateKeywordIsUnsupported()
    {
        // Arrange
        const string input = """
                             delegate /** c */
                                 int D();
                             """;

        // Act & Assert
        AssertUnsupportedFor(DeclarationHeadKeywordCommentReason, input, "/** c */");
    }

    #endregion // Methods
}
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests for the space behind the <c>checked</c> keyword of an operator or a conversion operator declaration: one
/// space, whatever token follows and whether the author wrote the gap on one line or the line-break phase joined it, while the
/// <c>checked</c> of a checked expression or statement keeps its gap
/// </summary>
[TestClass]
public class CheckedOperatorSpacingTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: the <c>checked</c> of a binary, a unary, a compound assignment, and a conversion
    /// operator gets one space in front of the operator token and in front of a tuple type, while a checked expression stays tight
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-032")]
    public void SpecExampleCheckedOfEveryOperatorHeadGetsOneSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public static C operator +(C a, C b)
                                 {
                                     return a;
                                 }

                                 public static C operator checked+(C a, C b)
                                 {
                                     return a;
                                 }

                                 public static C operator -(C a)
                                 {
                                     return a;
                                 }

                                 public static C operator checked-(C a)
                                 {
                                     return a;
                                 }

                                 public void operator +=(C b)
                                 {
                                 }

                                 public void operator checked+=(C b)
                                 {
                                 }

                                 public static explicit operator (int, int)(C c)
                                 {
                                     return default;
                                 }

                                 public static explicit operator checked(int, int)(C c)
                                 {
                                     return default;
                                 }

                                 int M(int a)
                                 {
                                     return checked(a + 1);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public static C operator +(C a, C b)
                                    {
                                        return a;
                                    }

                                    public static C operator checked +(C a, C b)
                                    {
                                        return a;
                                    }

                                    public static C operator -(C a)
                                    {
                                        return a;
                                    }

                                    public static C operator checked -(C a)
                                    {
                                        return a;
                                    }

                                    public void operator +=(C b)
                                    {
                                    }

                                    public void operator checked +=(C b)
                                    {
                                    }

                                    public static explicit operator (int, int)(C c)
                                    {
                                        return default;
                                    }

                                    public static explicit operator checked (int, int)(C c)
                                    {
                                        return default;
                                    }

                                    int M(int a)
                                    {
                                        return checked(a + 1);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of the joined gap: the <c>checked</c> that the line-break phase joins with the operator
    /// token gets the space, as the same pair written on one line does
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-032")]
    [Requirement("FMT-BREAK-057")]
    public void SpecExampleJoinedCheckedGetsTheSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public static C operator +(C a, C b)
                                 {
                                     return a;
                                 }

                                 public static C operator checked
                                     +(C a, C b)
                                 {
                                     return a;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public static C operator +(C a, C b)
                                    {
                                        return a;
                                    }

                                    public static C operator checked +(C a, C b)
                                    {
                                        return a;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the operator tokens the specification example does not show: the <c>checked</c> of a multiplication, a division,
    /// a static and an instance increment and decrement, and a subtraction assignment gets one space in front of the operator
    /// token
    /// </summary>
    /// <param name="head">The operator head behind <c>public</c>, written without the space</param>
    /// <param name="spaced">The head with the space</param>
    [TestMethod]
    [Requirement("FMT-SPACE-032")]
    [DataRow("static C operator checked*(C a, C b)", "static C operator checked *(C a, C b)", DisplayName = "Multiplication")]
    [DataRow("static C operator checked/(C a, C b)", "static C operator checked /(C a, C b)", DisplayName = "Division")]
    [DataRow("static C operator checked++(C a)", "static C operator checked ++(C a)", DisplayName = "Static increment")]
    [DataRow("static C operator checked--(C a)", "static C operator checked --(C a)", DisplayName = "Static decrement")]
    [DataRow("void operator checked++()", "void operator checked ++()", DisplayName = "Instance increment")]
    [DataRow("void operator checked--()", "void operator checked --()", DisplayName = "Instance decrement")]
    [DataRow("void operator checked-=(C b)", "void operator checked -=(C b)", DisplayName = "Subtraction assignment")]
    public void CheckedInFrontOfAnOperatorTokenGetsOneSpace(string head, string spaced)
    {
        AssertRuleResult(WrapOperator(head), WrapOperator(spaced));
    }

    /// <summary>
    /// Verifies the word behind the <c>checked</c> of a conversion: a run of whitespace in front of a keyword type becomes one
    /// space, and a type written with <c>@</c> gets one space, which an earlier rule decides first
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-032")]
    [Requirement("FMT-SPACE-031")]
    public void CheckedOfAConversionInFrontOfAWordGetsOneSpace()
    {
        // Arrange
        const string input = """
                             class @Q;

                             class C
                             {
                                 public static explicit operator int(C c)
                                 {
                                     return 0;
                                 }

                                 public static explicit operator checked   int(C c)
                                 {
                                     return 0;
                                 }

                                 public static explicit operator @Q(C c)
                                 {
                                     return null;
                                 }

                                 public static explicit operator checked@Q(C c)
                                 {
                                     return null;
                                 }
                             }
                             """;
        const string expected = """
                                class @Q;

                                class C
                                {
                                    public static explicit operator int(C c)
                                    {
                                        return 0;
                                    }

                                    public static explicit operator checked int(C c)
                                    {
                                        return 0;
                                    }

                                    public static explicit operator @Q(C c)
                                    {
                                        return null;
                                    }

                                    public static explicit operator checked @Q(C c)
                                    {
                                        return null;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the parents of an operator head besides a class: the <c>checked</c> of a static abstract interface operator
    /// without a body, of an explicit interface implementation, of a struct's operator, and of an operator inside an extension
    /// block gets one space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-032")]
    public void CheckedOfAnOperatorHeadInEveryParentGetsOneSpace()
    {
        // Arrange
        const string input = """
                             interface I<TSelf>
                                 where TSelf : I<TSelf>
                             {
                                 static abstract TSelf operator +(TSelf a, TSelf b);

                                 static abstract TSelf operator checked+(TSelf a, TSelf b);
                             }

                             class C : I<C>
                             {
                                 public static C operator +(C a, C b)
                                 {
                                     return a;
                                 }

                                 static C I<C>.operator checked+(C a, C b)
                                 {
                                     return a;
                                 }
                             }

                             struct S
                             {
                                 public static S operator -(S a)
                                 {
                                     return a;
                                 }

                                 public static S operator checked-(S a)
                                 {
                                     return a;
                                 }
                             }

                             class D;

                             static class E
                             {
                                 extension(D)
                                 {
                                     public static D operator +(D a, D b)
                                     {
                                         return a;
                                     }

                                     public static D operator checked+(D a, D b)
                                     {
                                         return a;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                interface I<TSelf>
                                    where TSelf : I<TSelf>
                                {
                                    static abstract TSelf operator +(TSelf a, TSelf b);

                                    static abstract TSelf operator checked +(TSelf a, TSelf b);
                                }

                                class C : I<C>
                                {
                                    public static C operator +(C a, C b)
                                    {
                                        return a;
                                    }

                                    static C I<C>.operator checked +(C a, C b)
                                    {
                                        return a;
                                    }
                                }

                                struct S
                                {
                                    public static S operator -(S a)
                                    {
                                        return a;
                                    }

                                    public static S operator checked -(S a)
                                    {
                                        return a;
                                    }
                                }

                                class D;

                                static class E
                                {
                                    extension(D)
                                    {
                                        public static D operator +(D a, D b)
                                        {
                                            return a;
                                        }

                                        public static D operator checked +(D a, D b)
                                        {
                                            return a;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the operator-head condition: the <c>checked</c> and <c>unchecked</c> of an expression and of a
    /// statement belong to no operator head and keep their gaps, and so does the <c>checked</c> of an operator named in a
    /// documentation comment's <c>cref</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-032")]
    public void CheckedOutsideAnOperatorHeadKeepsItsGap()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Uses <see cref="operator checked+(C, C)"/>
                                 /// </summary>
                                 /// <param name="a">The value</param>
                                 /// <returns>The result</returns>
                                 int M(int a)
                                 {
                                     var b = checked(a + 1);
                                     var c = unchecked(a - 1);

                                     checked
                                     {
                                         b++;
                                     }

                                     return b + c;
                                 }

                                 public static C operator +(C a, C b)
                                 {
                                     return a;
                                 }

                                 public static C operator checked +(C a, C b)
                                 {
                                     return a;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the comment cases: a block comment behind <c>checked</c>, also between runs of spaces, and a delimited
    /// documentation comment in front of the operator token refuse the input, as every comment behind the <c>checked</c> of an
    /// operator head
    /// </summary>
    /// <param name="head">The operator head behind <c>public static C</c>, with the comment in the gap</param>
    /// <param name="comment">The comment that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("operator checked/* c */*(C a, C b)", "/* c */", DisplayName = "Block comment directly behind checked")]
    [DataRow("operator checked  /* c */  /(C a, C b)", "/* c */", DisplayName = "Block comment between runs of spaces")]
    [DataRow("operator checked/** d */+(C a, C b)", "/** d */", DisplayName = "Delimited documentation comment in front of the operator token")]
    public void CommentBehindCheckedIsUnsupported(string head, string comment)
    {
        AssertUnsupportedFor(DeclarationHeadKeywordCommentReason, WrapOperator($"static C {head}"), comment);
    }

    /// <summary>
    /// Verifies that an end-of-line comment behind <c>checked</c> refuses the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void EndOfLineCommentBehindCheckedIsUnsupported()
    {
        AssertUnsupportedFor(DeclarationHeadKeywordCommentReason, WrapOperator("static C operator checked // c\n        --(C a)"), "// c");
    }

    /// <summary>
    /// Verifies that a conditional group behind <c>checked</c> refuses the input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void DirectiveBehindCheckedIsUnsupported()
    {
        AssertUnsupportedFor(DeclarationHeadKeywordCommentReason,
                             WrapOperator("static C operator checked\n#if DEBUG\n#endif\n        --(C a)"),
                             "#if DEBUG");
    }

    /// <summary>
    /// Verifies that a parameter aligned under the first parameter of an operator whose <c>checked</c> gets the space follows the
    /// first parameter to its new column in one pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-032")]
    [Requirement("FMT-INDENT-012")]
    public void WrappedParameterFollowsTheSpacedFirstParameter()
    {
        // Arrange
        const string input = """
                             class D<@T, @U>
                             {
                                 public static D<@T, @U> operator +(D<@T, @U> a,
                                                                    D<@T, @U> b)
                                 {
                                     return a;
                                 }

                                 public static D<@T, @U> operator checked+(D<@T, @U> a,
                                                                           D<@T, @U> b)
                                 {
                                     return a;
                                 }
                             }
                             """;
        const string expected = """
                                class D<@T, @U>
                                {
                                    public static D<@T, @U> operator +(D<@T, @U> a,
                                                                       D<@T, @U> b)
                                    {
                                        return a;
                                    }

                                    public static D<@T, @U> operator checked +(D<@T, @U> a,
                                                                               D<@T, @U> b)
                                    {
                                        return a;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNode"/> on a detached operator and a detached conversion operator writes
    /// the space behind <c>checked</c>, as whole-document formatting does
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-032")]
    public void FormatNodeOnADetachedOperatorHeadWritesTheSpace()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var source = NormalizeLineEndings("class C\n{\n    public static C operator checked+(C a, C b)\n    {\n        return a;\n    }\n\n    public static explicit operator checked(int, int)(C c)\n    {\n        return default;\n    }\n}",
                                              endOfLine);
            var tree = CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.CancellationToken);
            var root = tree.GetRoot(TestContext.CancellationToken);
            var operatorDeclaration = root.DescendantNodes().OfType<OperatorDeclarationSyntax>().Single();
            var conversionDeclaration = root.DescendantNodes().OfType<ConversionOperatorDeclarationSyntax>().Single();

            var operatorResult = ReihitsuFormatter.FormatNode(operatorDeclaration, cancellationToken: TestContext.CancellationToken)
                                                  .Output
                                                  .ToString();
            var conversionResult = ReihitsuFormatter.FormatNode(conversionDeclaration, cancellationToken: TestContext.CancellationToken)
                                                    .Output
                                                    .ToString();

            Assert.AreEqual(NormalizeLineEndings("public static C operator checked +(C a, C b)\n    {\n        return a;\n    }", endOfLine),
                            operatorResult,
                            $"Under {DescribeLineEnding(endOfLine)} line endings.");
            Assert.AreEqual(NormalizeLineEndings("public static explicit operator checked (int, int)(C c)\n    {\n        return default;\n    }",
                                                 endOfLine),
                            conversionResult,
                            $"Under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Wraps an operator head in a class, behind <c>public</c>, with a body that returns its first operand or nothing
    /// </summary>
    /// <param name="head">The operator head, without the access modifier</param>
    /// <returns>The source text</returns>
    private static string WrapOperator(string head)
    {
        var body = head.StartsWith("void", System.StringComparison.Ordinal) ? "    {\n    }" : "    {\n        return a;\n    }";

        return $"class C\n{{\n    public {head}\n{body}\n}}";
    }

    #endregion // Tests
}
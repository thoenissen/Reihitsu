using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests for the space between a keyword and an identifier written with <c>@</c> directly behind it: one space,
/// whichever keyword it is and whether the author wrote the pair on one line or the line-break phase joined it, while a keyword
/// followed by its own parenthesis, a word that is an identifier token, and a literal behind a keyword keep their gaps
/// </summary>
[TestClass]
public class VerbatimIdentifierKeywordSpacingTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: <c>namespace</c>, <c>class</c>, the <c>where</c> of a constraint clause, <c>case</c>,
    /// <c>goto</c>, and <c>return</c> each get one space in front of the verbatim identifier behind them, while the angle bracket
    /// and the parenthesis in front of a verbatim identifier stay tight
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-031")]
    public void SpecExampleKeywordsInFrontOfAVerbatimIdentifierGetOneSpace()
    {
        // Arrange
        const string input = """
                             namespace@N
                             {
                                 class@C<@T>
                                     where@T : class
                                 {
                                     int M(int @x)
                                     {
                                         switch (x)
                                         {
                                             case@N.K.V:
                                                 goto@L;
                                         }

                                         @L:
                                         return@x;
                                     }
                                 }

                                 static class K
                                 {
                                     public const int V = 1;
                                 }
                             }
                             """;
        const string expected = """
                                namespace @N
                                {
                                    class @C<@T>
                                        where @T : class
                                    {
                                        int M(int @x)
                                        {
                                            switch (x)
                                            {
                                                case @N.K.V:
                                                    goto @L;
                                            }

                                            @L:
                                            return @x;
                                        }
                                    }

                                    static class K
                                    {
                                        public const int V = 1;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of the joined gap: the <c>where</c> of a constraint clause that the line-break phase
    /// joins with a verbatim type parameter gets the space, as the same pair written on one line does
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-031")]
    [Requirement("FMT-BREAK-037")]
    public void SpecExampleJoinedWhereGetsTheSpace()
    {
        // Arrange
        const string input = """
                             class C<@T>
                                 where
                                     @T : class
                             {
                                 T _x;
                             }
                             """;
        const string expected = """
                                class C<@T>
                                    where @T : class
                                {
                                    T _x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of the <c>var</c> pattern: the <c>var</c> of a pattern behind <c>is</c>, inside a
    /// property pattern, in a switch-expression arm, and behind <c>case</c> gets one space in front of a verbatim designation,
    /// written on one line or joined, and the <c>var</c> of a declaration gets its space as well
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-031")]
    public void SpecExampleVarPatternGetsTheSpace()
    {
        // Arrange
        const string input = """
                             class @A
                             {
                                 public int P { get; set; }
                             }

                             class C
                             {
                                 void M(object o)
                                 {
                                     var@z = 1;
                                     var c = o is var@v;
                                     var d = o is @A { P: var@w };
                                     var e = o switch
                                             {
                                                 var@u => 1
                                             };
                                     var f = o is var
                                         @j;

                                     switch (o)
                                     {
                                         case var@t:
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class @A
                                {
                                    public int P { get; set; }
                                }

                                class C
                                {
                                    void M(object o)
                                    {
                                        var @z = 1;
                                        var c = o is var @v;
                                        var d = o is @A { P: var @w };
                                        var e = o switch
                                                {
                                                    var @u => 1
                                                };
                                        var f = o is var @j;

                                        switch (o)
                                        {
                                            case var @t:
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of the other side of the directness condition: <c>typeof</c>, <c>checked</c>, and
    /// <c>default</c> are followed by their own parenthesis, not by the verbatim identifier, and keep their gaps
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-031")]
    public void SpecExampleKeywordFollowedByItsOwnParenthesisKeepsItsGap()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M<@T>(int @x)
                                 {
                                     var a = typeof(@T);
                                     var c = checked(@x + 1);
                                     var d = default(@T);
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the keywords of type declarations and of a file-scoped namespace: each gets one space in front of the verbatim
    /// name behind it, the variance keywords <c>in</c> and <c>out</c> in front of a verbatim type parameter as well
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-031")]
    public void TypeDeclarationKeywordsGetOneSpace()
    {
        // Arrange
        const string input = """
                             namespace@N;

                             struct@S;

                             interface@I<in@T, out@U>;

                             enum@E
                             {
                                 A
                             }

                             record@R1;

                             record struct@R2;

                             record class@R3;

                             delegate@R D<@R>();
                             """;
        const string expected = """
                                namespace @N;

                                struct @S;

                                interface @I<in @T, out @U>;

                                enum @E
                                {
                                    A
                                }

                                record @R1;

                                record struct @R2;

                                record class @R3;

                                delegate @R D<@R>();
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the keywords in front of the type or the name of a member declaration: a modifier, <c>const</c>, and <c>event</c> each get one
    /// space in front of the verbatim identifier behind them
    /// </summary>
    /// <param name="member">The member, written without the space</param>
    /// <param name="spaced">The member with the space</param>
    [TestMethod]
    [Requirement("FMT-SPACE-031")]
    [DataRow("public@T G;", "public @T G;", DisplayName = "public in front of a field type")]
    [DataRow("public static@T H;", "public static @T H;", DisplayName = "static in front of a field type")]
    [DataRow("public readonly@T J;", "public readonly @T J;", DisplayName = "readonly in front of a field type")]
    [DataRow("public const@Int32 Q = 1;", "public const @Int32 Q = 1;", DisplayName = "const in front of a field type")]
    [DataRow("public event@Action E;", "public event @Action E;", DisplayName = "event in front of an event type")]
    [DataRow("public required@T P { get; init; }", "public required @T P { get; init; }", DisplayName = "required in front of a property type")]
    [DataRow("public@int K;", "public @int K;", DisplayName = "public in front of a verbatim keyword name")]
    [DataRow("public@T M<@V>()\n    {\n        return default;\n    }", "public @T M<@V>()\n    {\n        return default;\n    }", DisplayName = "public in front of a return type")]
    [DataRow("public async@Task W()\n    {\n        await Task.Yield();\n    }", "public async @Task W()\n    {\n        await Task.Yield();\n    }", DisplayName = "async in front of a return type")]
    public void ModifierInFrontOfAVerbatimIdentifierGetsOneSpace(string member, string spaced)
    {
        AssertRuleResult(WrapInClass(member), WrapInClass(spaced));
    }

    /// <summary>
    /// Verifies that the <c>where</c> of a method's and a delegate's constraint clause gets one space in front of the verbatim type parameter
    /// behind it
    /// </summary>
    /// <param name="member">The member, written without the space</param>
    /// <param name="spaced">The member with the space</param>
    [TestMethod]
    [Requirement("FMT-SPACE-031")]
    [DataRow("void N<@V>()\n        where@V : class\n    {\n    }", "void N<@V>()\n        where @V : class\n    {\n    }", DisplayName = "where of a method's constraint clause")]
    [DataRow("delegate void D<@V>()\n        where@V : struct;", "delegate void D<@V>()\n        where @V : struct;", DisplayName = "where of a delegate's constraint clause")]
    public void ConstraintClauseKeywordInFrontOfAVerbatimIdentifierGetsOneSpace(string member, string spaced)
    {
        AssertRuleResult(WrapInClass(member), WrapInClass(spaced));
    }

    /// <summary>
    /// Verifies the keywords of statements: <c>const</c>, <c>ref</c>, <c>ref readonly</c>, and <c>scoped</c> of a local,
    /// <c>goto</c>, <c>goto case</c>, and the <c>when</c> of a case guard and of a switch-expression arm each get one space in
    /// front of the verbatim identifier behind them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-031")]
    public void StatementKeywordsGetOneSpace()
    {
        // Arrange
        const string input = """
                             using System;

                             ref struct @S;

                             static class K
                             {
                                 public const int V = 1;
                             }

                             class C
                             {
                                 int M<@T>(ref @T t, int x, bool @b)
                                 {
                                     const@Int32 q = 1;
                                     ref@T r = ref t;
                                     ref readonly@T s = ref t;
                                     scoped@S u = default;

                                     switch (x)
                                     {
                                         case 2 when@b:
                                             goto case@K.V;

                                         case K.V:
                                             goto@L;
                                     }

                                     var e = x switch
                                             {
                                                 1 when@b => 1,
                                                 _ => 0
                                             };

                                     @L:
                                     return e;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                ref struct @S;

                                static class K
                                {
                                    public const int V = 1;
                                }

                                class C
                                {
                                    int M<@T>(ref @T t, int x, bool @b)
                                    {
                                        const @Int32 q = 1;
                                        ref @T r = ref t;
                                        ref readonly @T s = ref t;
                                        scoped @S u = default;

                                        switch (x)
                                        {
                                            case 2 when @b:
                                                goto case @K.V;

                                            case K.V:
                                                goto @L;
                                        }

                                        var e = x switch
                                                {
                                                    1 when @b => 1,
                                                    _ => 0
                                                };

                                        @L:
                                        return e;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the keywords of an extern alias and a using directive: <c>alias</c> and the <c>static</c> of a using directive
    /// get one space in front of the verbatim name behind them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-031")]
    public void ExternAliasAndUsingStaticGetOneSpace()
    {
        // Arrange
        const string input = """
                             extern alias@A;

                             using static@N.K;

                             namespace N
                             {
                                 static class K;
                             }
                             """;
        const string expected = """
                                extern alias @A;

                                using static @N.K;

                                namespace N
                                {
                                    static class K;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the <c>where</c> of an extension block's constraint clause: it gets one space in front of the verbatim type
    /// parameter
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-031")]
    public void WhereOfAnExtensionBlockGetsOneSpace()
    {
        // Arrange
        const string input = """
                             static class E
                             {
                                 extension<@T>(@T t)
                                     where@T : class
                                 {
                                     public bool IsSet => t != null;
                                 }
                             }
                             """;
        const string expected = """
                                static class E
                                {
                                    extension<@T>(@T t)
                                        where @T : class
                                    {
                                        public bool IsSet => t != null;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the pattern keywords and the <c>as</c> operator, which an earlier spacing rule already spaces in front of a
    /// verbatim identifier: each keeps one space, as the earlier rule decides first
    /// </summary>
    /// <param name="statement">The statement, written without the space</param>
    /// <param name="spaced">The statement with the space</param>
    [TestMethod]
    [Requirement("FMT-SPACE-031")]
    [DataRow("        var a = o is@A;", "        var a = o is @A;", DisplayName = "is")]
    [DataRow("        var b = o as@A;", "        var b = o as @A;", DisplayName = "as")]
    [DataRow("        var c = o is not@A;", "        var c = o is not @A;", DisplayName = "not")]
    [DataRow("        var d = o is @A and@B;", "        var d = o is @A and @B;", DisplayName = "and")]
    [DataRow("        var e = o is @A or@B;", "        var e = o is @A or @B;", DisplayName = "or")]
    public void KeywordAnEarlierRuleSpacesKeepsOneSpace(string statement, string spaced)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(spaced));
    }

    /// <summary>
    /// Verifies the using directives whose keyword an earlier spacing rule already spaces in front of a verbatim name: each keeps
    /// one space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-031")]
    public void UsingDirectiveKeywordsAnEarlierRuleSpacesKeepOneSpace()
    {
        // Arrange
        const string input = """
                             global using@System.Text;

                             using@System;

                             class C;
                             """;
        const string expected = """
                                global using @System.Text;

                                using @System;

                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the keyword condition: a word that is an identifier token in the syntax tree, such as
    /// <c>nameof</c>, followed by its parenthesis, and punctuation in front of a verbatim identifier keep their gaps
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-031")]
    public void IdentifierTokenAndPunctuationInFrontOfAVerbatimIdentifierKeepTheirGaps()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M<@T>(int @x)
                                 {
                                     var a = (@x);
                                     var b = new @T[0];
                                     var c = nameof(@x);
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the other side of the identifier condition: a verbatim string literal directly behind the <c>when</c> of a
    /// <c>case</c> guard is a literal token, not an identifier, so the gap is not the verbatim-identifier rule's; it is the gap
    /// behind <c>when</c>, which gets one space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-031")]
    [Requirement("FMT-SPACE-041")]
    public void VerbatimStringLiteralBehindWhenGetsOneSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(string s)
                                 {
                                     switch (s)
                                     {
                                         case string t when@"y" == t:
                                             return 2;
                                     }

                                     return 0;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(string s)
                                    {
                                        switch (s)
                                        {
                                            case string t when @"y" == t:
                                                return 2;
                                        }

                                        return 0;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the joined gaps behind a modifier and behind the <c>event</c> and <c>delegate</c> keywords of a declaration head:
    /// each gets one space in front of the verbatim type the join brings behind the keyword
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-031")]
    [Requirement("FMT-BREAK-041")]
    [Requirement("FMT-BREAK-057")]
    public void JoinedModifierAndDeclarationHeadKeywordsGetTheSpace()
    {
        // Arrange
        const string input = """
                             using System;

                             class C<@T>
                             {
                                 public
                                     @T G;

                                 public event
                                     @Action E;

                                 public delegate
                                     @T D();
                             }
                             """;
        const string expected = """
                                using System;

                                class C<@T>
                                {
                                    public @T G;

                                    public event @Action E;

                                    public delegate @T D();
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the comment case: a block comment the keyword carries keeps its place, one space behind the keyword, and the space is written between the
    /// comment and the verbatim identifier
    /// </summary>
    /// <param name="clause">The constraint clause, with the comment in the gap</param>
    /// <param name="spaced">The clause with the space</param>
    [TestMethod]
    [Requirement("FMT-SPACE-031")]
    [Requirement("FMT-SPACE-013")]
    [Requirement("FMT-SPACE-046")]
    [DataRow("where/* a */@T : class", "where /* a */ @T : class", DisplayName = "Comment directly behind the keyword")]
    [DataRow("where  /* a */@T : class", "where /* a */ @T : class", DisplayName = "Comment behind a run of spaces")]
    public void BlockCommentBehindTheKeywordKeepsItsPlaceAndTheIdentifierGetsTheSpace(string clause, string spaced)
    {
        AssertRuleResult($"class C<@T>\n    {clause};", $"class C<@T>\n    {spaced};");
    }

    /// <summary>
    /// Verifies the other side of the one-line condition: an end-of-line comment behind <c>where</c> keeps the line break in front
    /// of the verbatim type parameter
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-031")]
    public void EndOfLineCommentBehindTheKeywordKeepsTheLineBreak()
    {
        AssertLineBreakIsKept("class C<@T>\n    where // e\n        @T : class\n{\n}", "where // e", "@T : class");
    }

    /// <summary>
    /// Verifies the other side of the one-line condition with a directive in the gap: a conditional group behind <c>where</c>
    /// keeps the line break in front of the verbatim type parameter
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-031")]
    public void DirectiveBehindTheKeywordKeepsTheLineBreak()
    {
        AssertLineBreakIsKept("class C<@T>\n    where\n#if DEBUG\n#endif\n        @T : class\n{\n}", "#endif", "@T : class");
    }

    /// <summary>
    /// Verifies that the constraints wrapped behind a constraint clause whose <c>where</c> gets the space follow the first
    /// constraint to its new column in one pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-031")]
    [Requirement("FMT-INDENT-032")]
    public void WrappedConstraintsFollowTheSpacedFirstConstraint()
    {
        // Arrange
        const string input = """
                             using System;

                             class C<@T>
                                 where@T : class,
                                           IDisposable,
                                           new()
                             {
                                 T _x;
                             }
                             """;
        const string expected = """
                                using System;

                                class C<@T>
                                    where @T : class,
                                               IDisposable,
                                               new()
                                {
                                    T _x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNode"/> on a detached constraint clause, a <c>goto</c> statement, and an
    /// <c>is</c> expression with a <c>var</c> pattern writes the space, as whole-document formatting does
    /// </summary>
    /// <param name="nodeKind">The kind of the node the test formats</param>
    /// <param name="expected">The formatted node's text</param>
    [TestMethod]
    [Requirement("FMT-SPACE-031")]
    [DataRow(SyntaxKind.TypeParameterConstraintClause, "where @T : class", DisplayName = "Constraint clause")]
    [DataRow(SyntaxKind.GotoStatement, "goto @L;", DisplayName = "goto statement")]
    [DataRow(SyntaxKind.IsPatternExpression, "o is var @v", DisplayName = "var pattern")]
    public void FormatNodeOnADetachedNodeWritesTheSpace(SyntaxKind nodeKind, string expected)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var source = NormalizeLineEndings("class C<@T>\n    where@T : class\n{\n    bool M(object o)\n    {\n        goto@L;\n    @L:\n        return o is var@v;\n    }\n}",
                                              endOfLine);
            var tree = CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.CancellationToken);
            var target = tree.GetRoot(TestContext.CancellationToken).DescendantNodes().First(node => node.IsKind(nodeKind));

            var result = ReihitsuFormatter.FormatNode(target, cancellationToken: TestContext.CancellationToken).Output;

            Assert.AreEqual(expected, result.ToString().Trim(), $"Under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Wraps members in a generic class whose type parameter is written with <c>@</c>, with the using directives the members use
    /// </summary>
    /// <param name="members">The members, indented by four spaces on every line but the first</param>
    /// <returns>The source text</returns>
    private static string WrapInClass(string members)
    {
        return $"using System;\nusing System.Threading.Tasks;\n\nclass C<@T>\n{{\n    {members}\n}}";
    }

    /// <summary>
    /// Wraps statements in a method of a class, with the types and the parameter the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return $"class @A;\n\nclass @B;\n\nclass C\n{{\n    void M(object o)\n    {{\n{statements}\n    }}\n}}";
    }

    #endregion // Tests
}
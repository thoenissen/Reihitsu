using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for a constraint clause wrapped between its <c>where</c> keyword and its type parameter: the type parameter
/// joins the keyword's line, with the blank lines in the gap, for every owner of a clause, unless a comment, a directive, or
/// disabled text stands in the gap; a type parameter kept below <c>where</c> does not wrap the clause. Each case runs under LF
/// and CRLF line endings and on a second pass
/// </summary>
[TestClass]
public class ConstraintClauseWhereJoinTests : FormatterTestsBase
{
    #region Fields

    /// <summary>
    /// Parse options for the fixtures that declare a union
    /// </summary>
    private static readonly CSharpParseOptions _cSharp15 = CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp15);

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Verifies the reported input: a type parameter written below <c>where</c>, at the keyword's column, joins the keyword's
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-037")]
    public void ReportedTypeParameterBelowWhereJoinsTheKeywordsLine()
    {
        const string input = """
                             class C
                             {
                                 void O<T>()
                                     where
                                     T : class, new()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void O<T>()
                                        where T : class, new()
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a type parameter wrapped below <c>where</c> joins the keyword's line, also across a
    /// blank line and in the clause of a type or a delegate, and a clause wrapped between its constraints is then laid out one
    /// constraint per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-037")]
    public void SpecExampleTypeParameterWrappedBelowWhereJoinsTheKeywordsLine()
    {
        const string input = """
                             class C
                             {
                                 void M<T>()
                                     where
                                         T : class, new()
                                 {
                                 }

                                 void N<T>()
                                     where

                                     T : class,
                                         new()
                                 {
                                 }
                             }

                             class D<T> where
                                 T : class
                             {
                                 int _a;
                             }

                             delegate void E<T>()
                                 where
                                 T : struct;
                             """;
        const string expected = """
                                class C
                                {
                                    void M<T>()
                                        where T : class, new()
                                    {
                                    }

                                    void N<T>()
                                        where T : class,
                                                  new()
                                    {
                                    }
                                }

                                class D<T>
                                    where T : class
                                {
                                    int _a;
                                }

                                delegate void E<T>()
                                    where T : struct;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a line comment behind <c>where</c> keeps the type parameter on its own line at the
    /// continuation indent without wrapping the clause
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-037")]
    public void SpecExampleCommentBehindWhereKeepsTheTypeParameterOnItsOwnLine()
    {
        const string input = """
                             class C
                             {
                                 void M<T>()
                                     where // c
                                         T : class, new()
                                 {
                                 }
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the type parameter joins the <c>where</c> line in the clause of every owner: an interface, a struct, a
    /// record, a record struct, an extension block, a local function, and an override method with a <c>default</c> constraint
    /// </summary>
    /// <param name="input">The declaration with the wrapped clause</param>
    /// <param name="expected">The formatted declaration</param>
    [TestMethod]
    [Requirement("FMT-BREAK-037")]
    [DataRow("interface I<T> where\n    T : class\n{\n}", "interface I<T>\n    where T : class;", DisplayName = "Interface")]
    [DataRow("struct S<T> where\n    T : struct\n{\n}", "struct S<T>\n    where T : struct;", DisplayName = "Struct")]
    [DataRow("record R<T> where\n    T : new();", "record R<T>\n    where T : new();", DisplayName = "Record")]
    [DataRow("record struct RS<T>\n    where\n    T : unmanaged;", "record struct RS<T>\n    where T : unmanaged;", DisplayName = "Record struct")]
    [DataRow("static class X\n{\n    extension<T>(T t)\n        where\n        T : class\n    {\n        public void Y()\n        {\n        }\n    }\n}", "static class X\n{\n    extension<T>(T t)\n        where T : class\n    {\n        public void Y()\n        {\n        }\n    }\n}", DisplayName = "Extension block")]
    [DataRow("class C\n{\n    void M()\n    {\n        void L<W>()\n            where\n            W : class\n        {\n        }\n    }\n}", "class C\n{\n    void M()\n    {\n        void L<W>()\n            where W : class\n        {\n        }\n    }\n}", DisplayName = "Local function")]
    [DataRow("class Base\n{\n    public virtual void M<T>()\n    {\n    }\n}\n\nclass Derived : Base\n{\n    public override void M<T>()\n        where\n        T : default\n    {\n    }\n}", "class Base\n{\n    public virtual void M<T>()\n    {\n    }\n}\n\nclass Derived : Base\n{\n    public override void M<T>()\n        where T : default\n    {\n    }\n}", DisplayName = "Override method")]
    public void TypeParameterJoinsTheWhereLineForEveryOwner(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the type parameter of a union's clause joins the <c>where</c> line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-037")]
    public void TypeParameterOfAUnionsClauseJoinsTheWhereLine()
    {
        const string input = """
                             union U<T>(T, int) where
                                 T : class;
                             """;
        const string expected = """
                                union U<T>(T, int)
                                    where T : class;
                                """;

        AssertRuleResult(input, expected, _cSharp15);
    }

    /// <summary>
    /// Verifies that the second clause of a declaration joins its type parameter, while the first clause stays as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-037")]
    public void SecondClauseOfADeclarationJoinsItsTypeParameter()
    {
        const string input = """
                             class C<T, U>
                                 where T : class
                                 where
                                 U : struct
                             {
                                 int _a;
                             }
                             """;
        const string expected = """
                                class C<T, U>
                                    where T : class
                                    where U : struct
                                {
                                    int _a;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a verbatim type parameter and a type parameter with an <c>allows ref struct</c> constraint join the
    /// <c>where</c> line; the join writes no space in front of the verbatim type parameter because <c>where@V</c> reads
    /// back as the same two tokens, and the spacing phase then puts one space between <c>where</c> and the verbatim type
    /// parameter
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-037")]
    [Requirement("FMT-BREAK-031")]
    [Requirement("FMT-SPACE-031")]
    public void VerbatimTypeParameterAndAllowsRefStructConstraintJoinTheWhereLine()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 void M<V>()
                                     where
                                     @V : IDisposable
                                 {
                                 }

                                 void N<V>()
                                     where
                                     V : allows ref struct
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    void M<V>()
                                        where @V : IDisposable
                                    {
                                    }

                                    void N<V>()
                                        where V : allows ref struct
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that two blank lines behind <c>where</c> go with the join
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-037")]
    public void SeveralBlankLinesBehindWhereGoWithTheJoin()
    {
        const string input = """
                             class C
                             {
                                 void M<V>()
                                     where


                                     V : class
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M<V>()
                                        where V : class
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a type parameter wrapped below <c>where</c> and a colon wrapped below the type parameter are both joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-037")]
    public void WrapsInFrontOfAndBehindTheTypeParameterAreBothJoined()
    {
        const string input = """
                             class C
                             {
                                 void M<V>()
                                     where
                                     V
                                     : class
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M<V>()
                                        where V : class
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a type parameter wrapped below <c>where</c> joins it in a clause wrapped behind its colon and between its
    /// constraints, which then becomes one constraint per line aligned under the first
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-037")]
    public void TypeParameterJoinsTheWhereLineInAWrappedClause()
    {
        const string input = """
                             class C
                             {
                                 void M<V>()
                                     where
                                     V :
                                     class,
                                     new()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M<V>()
                                        where V : class,
                                                  new()
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a type parameter wrapped below <c>where</c> joins it where a line comment behind the colon keeps the first
    /// constraint on the next line, which aligns under the column of the first constraint
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-037")]
    public void TypeParameterJoinsTheWhereLineWhereACommentBehindTheColonWrapsTheClause()
    {
        const string input = """
                             class C
                             {
                                 void M<V>() where
                                     V : // c
                                     class
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M<V>()
                                        where V : // c
                                                  class
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the clause judgment: a type parameter that a line comment keeps below <c>where</c> does not
    /// wrap the clause by itself, but a clause wrapped between its constraints is still laid out one constraint per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-037")]
    public void TypeParameterKeptBelowWhereByACommentInAClauseWrappedBetweenItsConstraints()
    {
        const string input = """
                             class C
                             {
                                 void M<V>()
                                     where // c
                                     V : class,
                                     new()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M<V>()
                                        where // c
                                            V : class,
                                                new()
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line comment on its own line between <c>where</c> and the type parameter blocks the join; the comment and
    /// the type parameter keep their lines at the continuation indent, and the comment gets its blank line above
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-037")]
    public void LineCommentOnItsOwnLineBehindWhereBlocksTheJoin()
    {
        const string input = """
                             class C
                             {
                                 void M<V>()
                                     where
                                     // c
                                     V : class
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M<V>()
                                        where

                                            // c
                                            V : class
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment on the <c>where</c> line, in front of the line break, blocks the join
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-037")]
    public void BlockCommentOnTheWhereLineBlocksTheJoin()
    {
        const string input = """
                             class C
                             {
                                 void M<V>() where /* c */
                                     V : class
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M<V>()
                                        where /* c */
                                            V : class
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment on the type parameter's line, behind the line break, blocks the join
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-037")]
    public void BlockCommentOnTheTypeParametersLineBlocksTheJoin()
    {
        const string input = """
                             class C
                             {
                                 void M<V>()
                                     where
                                     /* c */ V : class
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M<V>()
                                        where
                                            /* c */ V : class
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a stray single-line documentation comment behind <c>where</c> blocks the join; it stays behind
    /// <c>where</c>, and the type parameter keeps its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-037")]
    public void StrayDocumentationCommentBehindWhereBlocksTheJoin()
    {
        const string input = """
                             class C
                             {
                                 void M<V>()
                                     where /// x
                                     V : class
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M<V>()
                                        where /// x
                                            V : class
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional group between <c>where</c> and the type parameter blocks the join: the active clause takes
    /// the continuation indent, and the disabled text keeps its column
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-037")]
    public void ConditionalGroupBehindWhereBlocksTheJoin()
    {
        const string input = """
                             class C
                             {
                                 void M<V>()
                                     where
                             #if DEBUG
                                     V : class
                             #else
                                     V : struct
                             #endif
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M<V>()
                                        where
                                #if DEBUG
                                        V : class
                                #else
                                            V : struct
                                #endif
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a pragma directive between <c>where</c> and the type parameter blocks the join
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-037")]
    public void PragmaDirectiveBehindWhereBlocksTheJoin()
    {
        const string input = """
                             class C
                             {
                                 void M<V>()
                                     where
                             #pragma warning disable CS0168
                                     V : class
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M<V>()
                                        where
                                #pragma warning disable CS0168
                                            V : class
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the join applies in a node-level root: <see cref="ReihitsuFormatter.FormatNode"/> of a method joins its
    /// clause's type parameter onto the <c>where</c> line, under LF and CRLF line endings
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-037")]
    public void JoinAppliesInANodeLevelRoot()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings("class C\n{\n    void M<T>()\n        where\n\n        T : class\n    {\n    }\n}", endOfLine);
            var root = CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken).GetRoot(TestContext.CancellationToken);
            var method = root.DescendantNodes().OfType<MethodDeclarationSyntax>().Single();

            var result = ReihitsuFormatter.FormatNode(method, cancellationToken: TestContext.CancellationToken);
            var lines = result.Output.ToFullString().Split(endOfLine).Select(line => line.Trim()).ToArray();

            Assert.IsNull(result.Unsupported);
            Assert.Contains("where T : class",
                            lines,
                            $"The type parameter must join the where line under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies the specification example: a constraint behind a comment on one line stays behind it in a
    /// list on one line, and starts its line below the comment in a wrapped list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-037")]
    public void SpecExampleConstraintBehindACommentOnOneLine()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 void P<T>()
                                     where T : class, /* a */ IDisposable, new()
                                 {
                                 }

                                 void S<T>()
                                     where T : class, /* a */ IDisposable,
                                         new()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    void P<T>()
                                        where T : class, /* a */ IDisposable, new()
                                    {
                                    }

                                    void S<T>()
                                        where T : class, /* a */
                                                  IDisposable,
                                                  new()
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}
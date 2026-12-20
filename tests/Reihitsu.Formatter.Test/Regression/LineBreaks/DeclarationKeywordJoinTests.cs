using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the gaps behind the keyword of a type declaration, a namespace, and a using declaration, and behind the
/// keywords of a <c>ref</c> or <c>scoped</c> type: the line breaks and the blank lines of each gap are removed, while the gaps next
/// to them keep their line breaks, each under LF and CRLF line endings and on a second pass
/// </summary>
[TestClass]
public class DeclarationKeywordJoinTests : FormatterTestsBase
{
    #region Fields

    /// <summary>
    /// The parse options of C# 15, the version that introduces union declarations
    /// </summary>
    private static readonly CSharpParseOptions _cSharp15 = CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp15);

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Verifies the specification example: the <c>namespace</c> keyword joins its name, the <c>class</c> keyword joins the type's
    /// name, the <c>using</c> of a using declaration joins its type, and the <c>ref</c> of a <c>ref</c> local joins its type
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void SpecExampleNamespaceTypeUsingAndRefKeywordsJoinTheTokenBehindThem()
    {
        // Arrange
        const string input = """
                             namespace
                                 N
                             {
                                 class
                                     C
                                 {
                                     ref int R()
                                     {
                                         using
                                             var w = new System.IO.MemoryStream();
                                         ref
                                             int q = ref s_f;

                                         return ref q;
                                     }

                                     static int s_f;
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    class C
                                    {
                                        ref int R()
                                        {
                                            using var w = new System.IO.MemoryStream();
                                            ref int q = ref s_f;

                                            return ref q;
                                        }

                                        static int s_f;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: every type declaration keyword, a file-scoped namespace, both gaps of a record's
    /// keywords, the gaps of a <c>ref</c> field's, a delegate's, and a method's <c>ref</c> type, of a <c>scoped</c> local, of a
    /// lambda's <c>ref</c> return type, and behind the <c>using</c> of an <c>await using</c> declaration are joined alike
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void SpecExampleEveryKeywordOfTheRequirementJoinsTheTokenBehindIt()
    {
        // Arrange
        const string input = """
                             namespace
                                 N;

                             record
                                 class R1;

                             record class
                                 R2;

                             record
                                 struct R3;

                             struct
                                 S;

                             interface
                                 I;

                             enum
                                 E
                             {
                                 A
                             }

                             union
                                 U(int, string);

                             ref struct T
                             {
                                 ref
                                     readonly int F;
                             }

                             class
                                 C
                             {
                                 static int s_f;

                                 delegate ref
                                     int D();

                                 ref readonly
                                     int M()
                                 {
                                     return ref s_f;
                                 }

                                 void N()
                                 {
                                     scoped
                                         ref int b = ref s_f;
                                     var f = ref
                                         int () => ref s_f;
                                 }

                                 async System.Threading.Tasks.Task O()
                                 {
                                     await using
                                         var w = new System.IO.MemoryStream();
                                 }
                             }
                             """;
        const string expected = """
                                namespace N;

                                record class R1;

                                record class R2;

                                record struct R3;

                                struct S;

                                interface I;

                                enum E
                                {
                                    A
                                }

                                union U(int, string);

                                ref struct T
                                {
                                    ref readonly int F;
                                }

                                class C
                                {
                                    static int s_f;

                                    delegate ref int D();

                                    ref readonly int M()
                                    {
                                        return ref s_f;
                                    }

                                    void N()
                                    {
                                        scoped ref int b = ref s_f;
                                        var f = ref int () => ref s_f;
                                    }

                                    async System.Threading.Tasks.Task O()
                                    {
                                        await using var w = new System.IO.MemoryStream();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, _cSharp15);
    }

    /// <summary>
    /// Verifies the specification example of the other side: the type's keyword joins its name, while the gap in front of a type
    /// parameter list and the gap behind the <c>using</c> of a using statement keep their line breaks
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void SpecExampleTypeParameterListAndUsingStatementKeepTheirLineBreaks()
    {
        // Arrange
        const string input = """
                             class
                                 C
                                 <T>
                             {
                                 void M()
                                 {
                                     using
                                         (var w = new System.IO.MemoryStream())
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                    <T>
                                {
                                    void M()
                                    {
                                        using
                                            (var w = new System.IO.MemoryStream())
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the neighbours the specification examples do not show: a qualified namespace name, a type keyword behind an
    /// attribute list and joined modifiers, a primary constructor, an enum with a base type, a positional record, the <c>ref</c>
    /// and <c>scoped ref</c> loop variables of <c>foreach</c>, a <c>scoped</c> local whose type is no <c>ref</c> type, and a
    /// <c>ref readonly</c> return type that holds a tuple type
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void KeywordGapsJoinBehindModifiersInLoopVariablesAndInFrontOfATupleType()
    {
        // Arrange
        const string input = """
                             namespace
                                 A.B
                             {
                                 [System.Obsolete]
                                 public
                                     partial
                                         class
                                             C(int x)
                                 {
                                     enum
                                         E : byte
                                     {
                                         V
                                     }

                                     record
                                         R(int X);

                                     static int s_f;

                                     void N(System.Span<int> s)
                                     {
                                         foreach (ref
                                                      int i in s)
                                         {
                                         }

                                         foreach (scoped
                                                      ref int j in s)
                                         {
                                         }

                                         scoped
                                             System.Span<int> q = s;
                                     }

                                     ref readonly
                                         (int, int) M()
                                     {
                                         return ref s_t;
                                     }

                                     static (int, int) s_t;
                                 }
                             }
                             """;
        const string expected = """
                                namespace A.B
                                {
                                    [System.Obsolete]
                                    public partial class C(int x)
                                    {
                                        enum E : byte
                                        {
                                            V
                                        }

                                        record R(int X);

                                        static int s_f;

                                        void N(System.Span<int> s)
                                        {
                                            foreach (ref int i in s)
                                            {
                                            }

                                            foreach (scoped ref int j in s)
                                            {
                                            }

                                            scoped System.Span<int> q = s;
                                        }

                                        ref readonly (int, int) M()
                                        {
                                            return ref s_t;
                                        }

                                        static (int, int) s_t;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the <c>ref</c> of a <c>ref</c> local joins a tuple type behind it, and the joined gap gets one space, as for
    /// the same tokens written on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    [Requirement("FMT-SPACE-024")]
    public void RefKeywordJoinsATupleTypeWithOneSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 static (int, int) s_t;

                                 void M()
                                 {
                                     ref
                                         (int, int) r = ref s_t;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    static (int, int) s_t;

                                    void M()
                                    {
                                        ref (int, int) r = ref s_t;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the blank lines behind a type's keyword, a namespace's keyword, and the <c>using</c> of a using declaration go
    /// with the join
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void BlankLinesBehindTheKeywordsGoWithTheJoin()
    {
        // Arrange
        const string input = """
                             namespace

                                 N
                             {
                                 class

                                     C
                                 {
                                     void M()
                                     {
                                         using

                                             var w = new System.IO.MemoryStream();
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    class C
                                    {
                                        void M()
                                        {
                                            using var w = new System.IO.MemoryStream();
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the keyword gaps are joined inside a nested type and inside a lambda passed as an argument, where the
    /// requirement is the one owner of the gap
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void KeywordGapsJoinInsideANestedTypeAndInsideAnArgument()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 static int s_f;

                                 delegate ref int D();

                                 struct
                                     S;

                                 void M()
                                 {
                                     Use(ref
                                             int () => ref s_f);
                                 }

                                 static void Use(D d)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    static int s_f;

                                    delegate ref int D();

                                    struct S;

                                    void M()
                                    {
                                        Use(ref int () => ref s_f);
                                    }

                                    static void Use(D d)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a documentation comment in front of a type declaration without modifiers, which the type's keyword owns,
    /// keeps documenting the type when the line break behind the keyword is joined, for a single-line and a delimited
    /// documentation comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void DocumentationCommentInFrontOfTheKeywordStaysWithTheJoinedDeclaration()
    {
        // Arrange
        const string input = """
                             /// <summary>
                             /// D
                             /// </summary>
                             class
                                 D;

                             /** <summary>E</summary> */
                             struct
                                 E;
                             """;
        const string expected = """
                                /// <summary>
                                /// D
                                /// </summary>
                                class D;

                                /** <summary>E</summary> */
                                struct E;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the keyword condition: the gap between a finalizer's <c>~</c> and its name is no keyword gap of
    /// the requirement and keeps its line break
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void FinalizerTildeKeepsItsLineBreak()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 ~
                                     C()
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertLineBreakIsKept(input, "~", "C()");
    }

    /// <summary>
    /// Verifies the other side of the keyword condition: the head of an extension block has no name, so the gap behind its
    /// <c>extension</c> keyword in front of a type parameter list is not the requirement's and keeps its line break
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void ExtensionKeywordInFrontOfATypeParameterListKeepsItsLineBreak()
    {
        // Arrange
        const string input = """
                             static class X
                             {
                                 extension
                                     <TA>(TA a)
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertLineBreakIsKept(input, "extension", "<TA>(TA a)");
    }

    /// <summary>
    /// Verifies the other side of the condition on a <c>ref</c> type: the <c>ref</c> of a ref expression is not the requirement's,
    /// and the code behind it is laid out as on its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void RefExpressionIsNotARefType()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 static int s_f;

                                 ref int M()
                                 {
                                     return ref
                                         s_f;
                                 }
                             }
                             """;

        // Act & Assert
        AssertLineBreakIsKept(input, "return ref", "s_f;");
    }

    /// <summary>
    /// Verifies that the keywords of a <c>ref</c> type that is no declaration's type, which only code the compiler rejects but
    /// parses holds, join the token behind them as anywhere else: the type of a using alias, of a <c>typeof</c> and a
    /// <c>default</c> expression, and a type argument, behind <c>ref</c> and behind <c>readonly</c>, also across a blank line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void KeywordsOfARefTypeOutsideADeclarationsTypeJoinTheTokenBehindThem()
    {
        // Arrange
        const string input = """
                             using R = ref
                                 int;

                             class C
                             {
                                 static void M<T>()
                                 {
                                     _ = typeof(ref
                                         int);
                                     _ = typeof(ref readonly
                                         int);
                                     _ = default(ref

                                         int);
                                     M<ref
                                         int>();
                                 }
                             }
                             """;
        const string expected = """
                                using R = ref int;

                                class C
                                {
                                    static void M<T>()
                                    {
                                        _ = typeof(ref int);
                                        _ = typeof(ref readonly int);
                                        _ = default(ref int);
                                        M<ref int>();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}
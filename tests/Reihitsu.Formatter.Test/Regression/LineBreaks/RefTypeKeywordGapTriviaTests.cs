using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the gaps behind the <c>ref</c> and the <c>readonly</c> of a <c>ref</c> type that is no declaration's
/// type, which only code the compiler rejects but parses holds: without a comment, a directive, or disabled text in the gap, the
/// gap is joined; with one, the gap keeps its line breaks as written, in every position such a type parses in, each under LF and
/// CRLF line endings and on a second pass
/// </summary>
[TestClass]
public class RefTypeKeywordGapTriviaTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: in a <c>ref</c> type that is no declaration's type, a comment, a directive, or disabled
    /// text behind the type's <c>ref</c> or <c>readonly</c> keeps the gap's line break, and the gap without one is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void SpecExampleRefTypeOutsideADeclarationsTypeKeepsTheGapBehindTriviaAndJoinsItWithout()
    {
        // Arrange
        const string input = """
                             using R = ref // c
                                 int;

                             class C
                             {
                                 void M()
                                 {
                                     var a = typeof(ref // c
                                         int);
                                     var b = typeof(ref readonly
                             #if X
                                         bogus
                             #endif
                                         int);
                                     N<ref // c
                                         int>();
                                     var d = typeof(ref
                                         int);
                                 }

                                 void N<T>()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using R = ref // c
                                    int;

                                class C
                                {
                                    void M()
                                    {
                                        var a = typeof(ref // c
                                            int);
                                        var b = typeof(ref readonly
                                #if X
                                            bogus
                                #endif
                                            int);

                                        N<ref // c
                                          int>();

                                        var d = typeof(ref int);
                                    }

                                    void N<T>()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the trivia condition: without a comment, a directive, or disabled text in the gap, the keywords of
    /// a <c>ref</c> type that is no declaration's type join the token behind them, and a <c>/* */</c> comment on the line of both
    /// tokens stays where it is written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void KeywordsOfARefTypeOutsideADeclarationsTypeJoinWithoutTriviaInTheGap()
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
                                     _ = typeof(ref /* c */ int);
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
                                        _ = typeof(ref /* c */ int);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text behind the <c>ref</c> or the <c>readonly</c> of a <c>ref</c> type that
    /// is the type of a using alias keeps the gap as written: each line break, comment, directive, and disabled text keeps its line, and the type
    /// behind the gap stays on its own line — an end-of-line <c>//</c> and <c>/* */</c> comment, an <c>#if</c> with and without
    /// disabled text, and a <c>#pragma</c>, behind <c>ref</c> and behind <c>ref readonly</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void TriviaBehindTheKeywordsOfARefTypeInUsingAliasKeepsTheGapAsWritten()
    {
        // Arrange
        const string input = """
                             using R0 = ref // c
                                 int;
                             using R1 = ref /* c */
                                 int;
                             using R2 = ref
                             #if X
                             bogus
                             #endif
                                 int;
                             using R3 = ref
                             #if X
                             #endif
                                 int;
                             using R4 = ref
                             #pragma warning disable CS0168
                                 int;
                             using R5 = ref readonly // c
                                 int;
                             using R6 = ref readonly /* c */
                                 int;
                             using R7 = ref readonly
                             #if X
                             bogus
                             #endif
                                 int;
                             using R8 = ref readonly
                             #if X
                             #endif
                                 int;
                             using R9 = ref readonly
                             #pragma warning disable CS0168
                                 int;

                             class C;
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text behind the <c>ref</c> or the <c>readonly</c> of a <c>ref</c> type that
    /// is the type of a global using alias keeps the gap as written: each line break, comment, directive, and disabled text keeps its line, and the type
    /// behind the gap stays on its own line — an end-of-line <c>//</c> and <c>/* */</c> comment, an <c>#if</c> with and without
    /// disabled text, and a <c>#pragma</c>, behind <c>ref</c> and behind <c>ref readonly</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void TriviaBehindTheKeywordsOfARefTypeInGlobalUsingAliasKeepsTheGapAsWritten()
    {
        // Arrange
        const string input = """
                             global using R0 = ref // c
                                 int;
                             global using R1 = ref /* c */
                                 int;
                             global using R2 = ref
                             #if X
                             bogus
                             #endif
                                 int;
                             global using R3 = ref
                             #if X
                             #endif
                                 int;
                             global using R4 = ref
                             #pragma warning disable CS0168
                                 int;
                             global using R5 = ref readonly // c
                                 int;
                             global using R6 = ref readonly /* c */
                                 int;
                             global using R7 = ref readonly
                             #if X
                             bogus
                             #endif
                                 int;
                             global using R8 = ref readonly
                             #if X
                             #endif
                                 int;
                             global using R9 = ref readonly
                             #pragma warning disable CS0168
                                 int;

                             class C;
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text behind the <c>ref</c> or the <c>readonly</c> of a <c>ref</c> type that
    /// is a type argument keeps the gap as written: each line break, comment, directive, and disabled text keeps its line, and the type
    /// behind the gap stays on its own line — an end-of-line <c>//</c> and <c>/* */</c> comment, an <c>#if</c> with and without
    /// disabled text, and a <c>#pragma</c>, behind <c>ref</c> and behind <c>ref readonly</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void TriviaBehindTheKeywordsOfARefTypeInTypeArgumentKeepsTheGapAsWritten()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 static void M<T>()
                                 {
                                     object o = null;

                                     M<ref // c
                                       int>();
                                     M<ref /* c */
                                       int>();
                                     M<ref
                             #if X
                                     bogus
                             #endif
                                       int>();
                                     M<ref
                             #if X
                             #endif
                                       int>();
                                     M<ref
                             #pragma warning disable CS0168
                                       int>();
                                     M<ref readonly // c
                                       int>();
                                     M<ref readonly /* c */
                                       int>();
                                     M<ref readonly
                             #if X
                                     bogus
                             #endif
                                       int>();
                                     M<ref readonly
                             #if X
                             #endif
                                       int>();
                                     M<ref readonly
                             #pragma warning disable CS0168
                                       int>();
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text behind the <c>ref</c> or the <c>readonly</c> of a <c>ref</c> type that
    /// is the type of a <c>typeof</c> expression keeps the gap as written: each line break, comment, directive, and disabled text keeps its line, and the type
    /// behind the gap stays on its own line — an end-of-line <c>//</c> and <c>/* */</c> comment, an <c>#if</c> with and without
    /// disabled text, and a <c>#pragma</c>, behind <c>ref</c> and behind <c>ref readonly</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void TriviaBehindTheKeywordsOfARefTypeInTypeofExpressionKeepsTheGapAsWritten()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 static void M<T>()
                                 {
                                     object o = null;

                                     _ = typeof(ref // c
                                         int);
                                     _ = typeof(ref /* c */
                                         int);
                                     _ = typeof(ref
                             #if X
                                     bogus
                             #endif
                                         int);
                                     _ = typeof(ref
                             #if X
                             #endif
                                         int);
                                     _ = typeof(ref
                             #pragma warning disable CS0168
                                         int);
                                     _ = typeof(ref readonly // c
                                         int);
                                     _ = typeof(ref readonly /* c */
                                         int);
                                     _ = typeof(ref readonly
                             #if X
                                     bogus
                             #endif
                                         int);
                                     _ = typeof(ref readonly
                             #if X
                             #endif
                                         int);
                                     _ = typeof(ref readonly
                             #pragma warning disable CS0168
                                         int);
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text behind the <c>ref</c> or the <c>readonly</c> of a <c>ref</c> type that
    /// is the type of a <c>default</c> expression keeps the gap as written: each line break, comment, directive, and disabled text keeps its line, and the type
    /// behind the gap stays on its own line — an end-of-line <c>//</c> and <c>/* */</c> comment, an <c>#if</c> with and without
    /// disabled text, and a <c>#pragma</c>, behind <c>ref</c> and behind <c>ref readonly</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void TriviaBehindTheKeywordsOfARefTypeInDefaultExpressionKeepsTheGapAsWritten()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 static void M<T>()
                                 {
                                     object o = null;

                                     _ = default(ref // c
                                         int);
                                     _ = default(ref /* c */
                                         int);
                                     _ = default(ref
                             #if X
                                     bogus
                             #endif
                                         int);
                                     _ = default(ref
                             #if X
                             #endif
                                         int);
                                     _ = default(ref
                             #pragma warning disable CS0168
                                         int);
                                     _ = default(ref readonly // c
                                         int);
                                     _ = default(ref readonly /* c */
                                         int);
                                     _ = default(ref readonly
                             #if X
                                     bogus
                             #endif
                                         int);
                                     _ = default(ref readonly
                             #if X
                             #endif
                                         int);
                                     _ = default(ref readonly
                             #pragma warning disable CS0168
                                         int);
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text behind the <c>ref</c> or the <c>readonly</c> of a <c>ref</c> type that
    /// is the type of a <c>sizeof</c> expression keeps the gap as written: each line break, comment, directive, and disabled text keeps its line, and the type
    /// behind the gap stays on its own line — an end-of-line <c>//</c> and <c>/* */</c> comment, an <c>#if</c> with and without
    /// disabled text, and a <c>#pragma</c>, behind <c>ref</c> and behind <c>ref readonly</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void TriviaBehindTheKeywordsOfARefTypeInSizeofExpressionKeepsTheGapAsWritten()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 static void M<T>()
                                 {
                                     object o = null;

                                     _ = sizeof(ref // c
                                         int);
                                     _ = sizeof(ref /* c */
                                         int);
                                     _ = sizeof(ref
                             #if X
                                     bogus
                             #endif
                                         int);
                                     _ = sizeof(ref
                             #if X
                             #endif
                                         int);
                                     _ = sizeof(ref
                             #pragma warning disable CS0168
                                         int);
                                     _ = sizeof(ref readonly // c
                                         int);
                                     _ = sizeof(ref readonly /* c */
                                         int);
                                     _ = sizeof(ref readonly
                             #if X
                                     bogus
                             #endif
                                         int);
                                     _ = sizeof(ref readonly
                             #if X
                             #endif
                                         int);
                                     _ = sizeof(ref readonly
                             #pragma warning disable CS0168
                                         int);
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text behind the <c>ref</c> or the <c>readonly</c> of a <c>ref</c> type that
    /// is the type of a cast keeps the gap as written: each line break, comment, directive, and disabled text keeps its line, and the type
    /// behind the gap stays on its own line — an end-of-line <c>//</c> and <c>/* */</c> comment, an <c>#if</c> with and without
    /// disabled text, and a <c>#pragma</c>, behind <c>ref</c> and behind <c>ref readonly</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void TriviaBehindTheKeywordsOfARefTypeInCastExpressionKeepsTheGapAsWritten()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 static void M<T>()
                                 {
                                     object o = null;

                                     _ = (ref // c
                                         int)o;
                                     _ = (ref /* c */
                                         int)o;
                                     _ = (ref
                             #if X
                                     bogus
                             #endif
                                         int)o;
                                     _ = (ref
                             #if X
                             #endif
                                         int)o;
                                     _ = (ref
                             #pragma warning disable CS0168
                                         int)o;
                                     _ = (ref readonly // c
                                         int)o;
                                     _ = (ref readonly /* c */
                                         int)o;
                                     _ = (ref readonly
                             #if X
                                     bogus
                             #endif
                                         int)o;
                                     _ = (ref readonly
                             #if X
                             #endif
                                         int)o;
                                     _ = (ref readonly
                             #pragma warning disable CS0168
                                         int)o;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text behind the <c>ref</c> or the <c>readonly</c> of a <c>ref</c> type that
    /// is the type behind <c>as</c> keeps the gap as written: each line break, comment, directive, and disabled text keeps its line, and the type
    /// behind the gap stays on its own line — an end-of-line <c>//</c> and <c>/* */</c> comment, an <c>#if</c> with and without
    /// disabled text, and a <c>#pragma</c>, behind <c>ref</c> and behind <c>ref readonly</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void TriviaBehindTheKeywordsOfARefTypeInAsExpressionKeepsTheGapAsWritten()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 static void M<T>()
                                 {
                                     object o = null;

                                     _ = o as ref // c
                                         int;
                                     _ = o as ref /* c */
                                         int;
                                     _ = o as ref
                             #if X
                                     bogus
                             #endif
                                         int;
                                     _ = o as ref
                             #if X
                             #endif
                                         int;
                                     _ = o as ref
                             #pragma warning disable CS0168
                                         int;
                                     _ = o as ref readonly // c
                                         int;
                                     _ = o as ref readonly /* c */
                                         int;
                                     _ = o as ref readonly
                             #if X
                                     bogus
                             #endif
                                         int;
                                     _ = o as ref readonly
                             #if X
                             #endif
                                         int;
                                     _ = o as ref readonly
                             #pragma warning disable CS0168
                                         int;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text behind the <c>ref</c> or the <c>readonly</c> of a <c>ref</c> type that
    /// is the element type of a <c>stackalloc</c> array creation keeps the gap as written: each line break, comment, directive, and disabled text keeps its line, and the type
    /// behind the gap stays on its own line — an end-of-line <c>//</c> and <c>/* */</c> comment, an <c>#if</c> with and without
    /// disabled text, and a <c>#pragma</c>, behind <c>ref</c> and behind <c>ref readonly</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void TriviaBehindTheKeywordsOfARefTypeInStackallocArrayCreationKeepsTheGapAsWritten()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 static void M<T>()
                                 {
                                     object o = null;

                                     _ = stackalloc ref // c
                                         int[1];
                                     _ = stackalloc ref /* c */
                                         int[1];
                                     _ = stackalloc ref
                             #if X
                                     bogus
                             #endif
                                         int[1];
                                     _ = stackalloc ref
                             #if X
                             #endif
                                         int[1];
                                     _ = stackalloc ref
                             #pragma warning disable CS0168
                                         int[1];
                                     _ = stackalloc ref readonly // c
                                         int[1];
                                     _ = stackalloc ref readonly /* c */
                                         int[1];
                                     _ = stackalloc ref readonly
                             #if X
                                     bogus
                             #endif
                                         int[1];
                                     _ = stackalloc ref readonly
                             #if X
                             #endif
                                         int[1];
                                     _ = stackalloc ref readonly
                             #pragma warning disable CS0168
                                         int[1];
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text behind the <c>ref</c> or the <c>readonly</c> of a <c>ref</c> type that
    /// is a tuple element of an array creation's type keeps the gap as written: each line break, comment, directive, and disabled text keeps its line, and the type
    /// behind the gap stays on its own line — an end-of-line <c>//</c> and <c>/* */</c> comment, an <c>#if</c> with and without
    /// disabled text, and a <c>#pragma</c>, behind <c>ref</c> and behind <c>ref readonly</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void TriviaBehindTheKeywordsOfARefTypeInTupleElementOfAnArrayCreationKeepsTheGapAsWritten()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 static void M<T>()
                                 {
                                     object o = null;

                                     _ = new (ref // c
                                              int, int)[1];
                                     _ = new (ref /* c */
                                              int, int)[1];
                                     _ = new (ref
                             #if X
                                     bogus
                             #endif
                                              int, int)[1];
                                     _ = new (ref
                             #if X
                             #endif
                                              int, int)[1];
                                     _ = new (ref
                             #pragma warning disable CS0168
                                              int, int)[1];
                                     _ = new (ref readonly // c
                                              int, int)[1];
                                     _ = new (ref readonly /* c */
                                              int, int)[1];
                                     _ = new (ref readonly
                             #if X
                                     bogus
                             #endif
                                              int, int)[1];
                                     _ = new (ref readonly
                             #if X
                             #endif
                                              int, int)[1];
                                     _ = new (ref readonly
                             #pragma warning disable CS0168
                                              int, int)[1];
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text behind the <c>ref</c> or the <c>readonly</c> of a <c>ref</c> type that
    /// is the type of a <c>catch</c> declaration without a name keeps the gap as written: each line break, comment, directive, and disabled text keeps its line, and the type
    /// behind the gap stays on its own line — an end-of-line <c>//</c> and <c>/* */</c> comment, an <c>#if</c> with and without
    /// disabled text, and a <c>#pragma</c>, behind <c>ref</c> and behind <c>ref readonly</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void TriviaBehindTheKeywordsOfARefTypeInCatchDeclarationWithoutANameKeepsTheGapAsWritten()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 static void M<T>()
                                 {
                                     object o = null;

                                     try
                                     {
                                     }
                                     catch (ref // c
                                         int)
                                     {
                                     }
                                     catch (ref /* c */
                                         int)
                                     {
                                     }
                                     catch (ref
                             #if X
                                     bogus
                             #endif
                                         int)
                                     {
                                     }
                                     catch (ref
                             #if X
                             #endif
                                         int)
                                     {
                                     }
                                     catch (ref
                             #pragma warning disable CS0168
                                         int)
                                     {
                                     }
                                     catch (ref readonly // c
                                         int)
                                     {
                                     }
                                     catch (ref readonly /* c */
                                         int)
                                     {
                                     }
                                     catch (ref readonly
                             #if X
                                     bogus
                             #endif
                                         int)
                                     {
                                     }
                                     catch (ref readonly
                             #if X
                             #endif
                                         int)
                                     {
                                     }
                                     catch (ref readonly
                             #pragma warning disable CS0168
                                         int)
                                     {
                                     }
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text behind the <c>ref</c> or the <c>readonly</c> of a <c>ref</c> type that
    /// is a base type keeps the gap as written: each line break, comment, directive, and disabled text keeps its line, and the type
    /// behind the gap stays on its own line — an end-of-line <c>//</c> and <c>/* */</c> comment, an <c>#if</c> with and without
    /// disabled text, and a <c>#pragma</c>, behind <c>ref</c> and behind <c>ref readonly</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void TriviaBehindTheKeywordsOfARefTypeInBaseTypeKeepsTheGapAsWritten()
    {
        // Arrange
        const string input = """
                             class B0 : ref // c
                                        int;

                             class B1 : ref /* c */
                                        int;

                             class B2 : ref
                             #if X
                             bogus
                             #endif
                                        int;

                             class B3 : ref
                             #if X
                             #endif
                                        int;

                             class B4 : ref
                             #pragma warning disable CS0168
                                        int;

                             class B5 : ref readonly // c
                                        int;

                             class B6 : ref readonly /* c */
                                        int;

                             class B7 : ref readonly
                             #if X
                             bogus
                             #endif
                                        int;

                             class B8 : ref readonly
                             #if X
                             #endif
                                        int;

                             class B9 : ref readonly
                             #pragma warning disable CS0168
                                        int;
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text behind the <c>ref</c> or the <c>readonly</c> of a <c>ref</c> type that
    /// is a constraint's type keeps the gap as written: each line break, comment, directive, and disabled text keeps its line, and the type
    /// behind the gap stays on its own line — an end-of-line <c>//</c> and <c>/* */</c> comment, an <c>#if</c> with and without
    /// disabled text, and a <c>#pragma</c>, behind <c>ref</c> and behind <c>ref readonly</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void TriviaBehindTheKeywordsOfARefTypeInTypeConstraintKeepsTheGapAsWritten()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M0<T>()
                                     where T : ref // c
                                         int
                                 {
                                 }

                                 void M1<T>()
                                     where T : ref /* c */
                                         int
                                 {
                                 }

                                 void M2<T>()
                                     where T : ref
                             #if X
                                     bogus
                             #endif
                                         int
                                 {
                                 }

                                 void M3<T>()
                                     where T : ref
                             #if X
                             #endif
                                         int
                                 {
                                 }

                                 void M4<T>()
                                     where T : ref
                             #pragma warning disable CS0168
                                         int
                                 {
                                 }

                                 void M5<T>()
                                     where T : ref readonly // c
                                         int
                                 {
                                 }

                                 void M6<T>()
                                     where T : ref readonly /* c */
                                         int
                                 {
                                 }

                                 void M7<T>()
                                     where T : ref readonly
                             #if X
                                     bogus
                             #endif
                                         int
                                 {
                                 }

                                 void M8<T>()
                                     where T : ref readonly
                             #if X
                             #endif
                                         int
                                 {
                                 }

                                 void M9<T>()
                                     where T : ref readonly
                             #pragma warning disable CS0168
                                         int
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text behind the <c>ref</c> or the <c>readonly</c> of a <c>ref</c> type that
    /// is the type of a <c>typeof</c> expression in an attribute argument keeps the gap as written: each line break, comment, directive, and disabled text keeps its line, and the type
    /// behind the gap stays on its own line — an end-of-line <c>//</c> and <c>/* */</c> comment, an <c>#if</c> with and without
    /// disabled text, and a <c>#pragma</c>, behind <c>ref</c> and behind <c>ref readonly</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-066")]
    public void TriviaBehindTheKeywordsOfARefTypeInTypeofInAnAttributeArgumentKeepsTheGapAsWritten()
    {
        // Arrange
        const string input = """
                             [A(typeof(ref // c
                                int))]
                             class B0;

                             [A(typeof(ref /* c */
                                int))]
                             class B1;

                             [A(typeof(ref
                             #if X
                             bogus
                             #endif
                                int))]
                             class B2;

                             [A(typeof(ref
                             #if X
                             #endif
                                int))]
                             class B3;

                             [A(typeof(ref
                             #pragma warning disable CS0168
                                int))]
                             class B4;

                             [A(typeof(ref readonly // c
                                int))]
                             class B5;

                             [A(typeof(ref readonly /* c */
                                int))]
                             class B6;

                             [A(typeof(ref readonly
                             #if X
                             bogus
                             #endif
                                int))]
                             class B7;

                             [A(typeof(ref readonly
                             #if X
                             #endif
                                int))]
                             class B8;

                             [A(typeof(ref readonly
                             #pragma warning disable CS0168
                                int))]
                             class B9;
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    #endregion // Methods
}
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// The unbraced embedded statement of a <c>while</c>, <c>for</c>, <c>foreach</c>, <c>using</c>, <c>lock</c>, <c>fixed</c>, or
/// <c>do</c> statement that stands on the line on which its owner's header ends starts its own line, one level deeper than its
/// owner, and the <c>while</c> of a <c>do</c> whose body is not a block starts its own line in the column of its <c>do</c>
/// </summary>
[TestClass]
public class EmbeddedStatementLineBreakTests : FormatterTestsBase
{
    #region Fields

    /// <summary>
    /// Parse options of the documentation mode <c>None</c>, which no known caller passes: under them a <c>/** */</c> comment is
    /// an ordinary comment
    /// </summary>
    private static readonly CSharpParseOptions _documentationModeNone = CSharpParseOptions.Default.WithDocumentationMode(DocumentationMode.None);

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Verifies the first FMT-BREAK-073 example: the embedded statement of each loop, <c>lock</c>, <c>using</c>, and <c>fixed</c>
    /// starts its own line one level deeper, also without a space behind the header, and a nested <c>using</c> or <c>fixed</c>
    /// is indented, not stacked
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    public void EmbeddedStatementOfEachOwnerStartsItsOwnLineOneLevelDeeper()
    {
        // Arrange
        const string input = """
                             using System.IO;

                             class C
                             {
                                 unsafe void M(bool x, string s, int[] xs)
                                 {
                                     while (x)x = false;
                                     foreach (var c in s) x = false;
                                     lock (this) x = false;
                                     using (var m = new MemoryStream()) using (var n = new MemoryStream()) { }
                                     fixed (int* p = xs) fixed (int* q = xs) { }
                                     for (;;) x = false;
                                 }
                             }
                             """;
        const string expected = """
                                using System.IO;

                                class C
                                {
                                    unsafe void M(bool x, string s, int[] xs)
                                    {
                                        while (x)
                                            x = false;

                                        foreach (var c in s)
                                            x = false;

                                        lock (this)
                                            x = false;

                                        using (var m = new MemoryStream())
                                            using (var n = new MemoryStream())
                                            {
                                            }

                                        fixed (int* p = xs)
                                            fixed (int* q = xs)
                                            {
                                            }

                                        for (;;)
                                            x = false;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the second FMT-BREAK-073 example: an embedded <c>if</c> with its <c>else if</c>, a nested loop, an empty
    /// statement, and a comment behind the header, which stays there
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    public void EmbeddedIfLoopEmptyStatementAndCommentedStatementStartTheirOwnLines()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, bool x, bool y, string s)
                                 {
                                     while (b) if (x) { } else if (y) { M(a, b, x, y, s); }
                                     while (a) while (b) x = false;
                                     while (a) ;
                                     foreach (var c in s) /* c */ x = false;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, bool x, bool y, string s)
                                    {
                                        while (b)
                                            if (x)
                                            {
                                            }
                                            else if (y)
                                            {
                                                M(a, b, x, y, s);
                                            }

                                        while (a)
                                            while (b)
                                                x = false;

                                        while (a)
                                            ;

                                        foreach (var c in s) /* c */
                                            x = false;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-BREAK-073 switch example: the line break makes the section multi-line, so every section of the switch
    /// is braced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    [Requirement("FMT-SWITCH-003")]
    public void EmbeddedStatementSplitInASwitchSectionBracesTheSwitch()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, int c)
                                 {
                                     switch (c)
                                     {
                                         case 1: while (a) a = false; break;
                                         case 2: a = true; break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, int c)
                                    {
                                        switch (c)
                                        {
                                            case 1:
                                                {
                                                    while (a)
                                                        a = false;
                                                }
                                                break;

                                            case 2:
                                                {
                                                    a = true;
                                                }
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-BREAK-073 label example: behind a label, the statement keeps the label's line and its embedded statement
    /// stands one level deeper than the label, while an empty statement behind a label is the label's statement and stays
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    public void EmbeddedStatementBehindALabelStandsOneLevelDeeperThanTheLabel()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a)
                                 {
                                 W: while (a) a = false;
                                 end: ;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a)
                                    {
                                        W: while (a)
                                            a = false;
                                        end: ;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-BREAK-073 example of the other side: a header that spans lines ends on its closing parenthesis, an
    /// embedded statement below its header keeps its line, a statement behind the closing line of a multi-line comment stays
    /// behind it, and a block body is FMT-BREAK-002's
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    public void EmbeddedStatementOnlyMovesWhenItSharesTheLineOnWhichTheHeaderEnds()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a, bool b)
                                 {
                                     while (a > 0 &&
                                         b) a--;
                                     while (a > 1)
                                     a--;
                                     while (a > 2) /* p
                                     q */ a--;
                                     while (a > 3) { a--; }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a, bool b)
                                    {
                                        while (a > 0
                                               && b)
                                            a--;

                                        while (a > 1)
                                            a--;

                                        while (a > 2) /* p
                                        q */ a--;

                                        while (a > 3)
                                        {
                                            a--;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the first FMT-BREAK-074 example: the <c>while</c> of a <c>do</c> whose body is not a block starts its own line in
    /// the column of its <c>do</c>, a comment behind the body stays on the body's line, and behind a label the <c>while</c>
    /// stands in the label's column
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    [Requirement("FMT-BREAK-074")]
    public void WhileOfADoWithAnUnbracedBodyStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool x)
                                 {
                                     do x = false; while (x);
                                     do x = false; /* d */ while (x);
                                 D: do a = false; while (a);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool x)
                                    {
                                        do
                                            x = false;
                                        while (x);

                                        do
                                            x = false; /* d */
                                        while (x);
                                        D: do
                                            a = false;
                                        while (a);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-BREAK-074 example of the other side: a <c>while</c> that already starts its line, and a <c>while</c>
    /// behind the closing line of a multi-line comment, keep their lines, while the embedded statement still moves off the
    /// <c>do</c>'s line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    [Requirement("FMT-BREAK-074")]
    public void WhileOfADoThatDoesNotShareTheBodysLastLineKeepsItsLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a)
                                 {
                                     do a++;
                                     while (a < 4);
                                     do a++; /* x
                                     */ while (a < 5);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        do
                                            a++;
                                        while (a < 4);

                                        do
                                            a++; /* x
                                        */ while (a < 5);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-INDENT-004 example: a nested <c>using</c> stands one level deeper than its owner with its block, the
    /// <c>while</c> of a <c>do</c> stays at the level of its <c>do</c>, and behind a label the embedded statement stands one level
    /// deeper than the label
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-004")]
    public void EmbeddedStatementsOnTheirOwnLinesAreIndentedOneLevelDeeperThanTheirOwner()
    {
        // Arrange
        const string input = """
                             using System.IO;

                             class C
                             {
                                 void M(bool a)
                                 {
                                     using (var m = new MemoryStream())
                                     using (var n = new MemoryStream())
                                     {
                                     }

                                     do
                                     a = false;
                                     while (a);
                                 W: while (a)
                                 a = false;
                                 }
                             }
                             """;
        const string expected = """
                                using System.IO;

                                class C
                                {
                                    void M(bool a)
                                    {
                                        using (var m = new MemoryStream())
                                            using (var n = new MemoryStream())
                                            {
                                            }

                                        do
                                            a = false;
                                        while (a);
                                        W: while (a)
                                            a = false;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the requirement holds for every owner kind beyond the examples — the deconstructing <c>foreach</c>,
    /// <c>await foreach</c>, <c>await using</c>, a <c>using</c> and a <c>fixed</c> with an expression statement as body — and for
    /// owners nested in an owner of the same kind
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    [Requirement("FMT-BREAK-074")]
    public void EmbeddedStatementOfEveryOwnerKindAndOfNestedOwnersStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.Collections.Generic;
                             using System.Threading.Tasks;

                             class C
                             {
                                 async Task M(bool a, bool x, (int, int)[] xs, IAsyncEnumerable<int> ys, IAsyncDisposable d, object o, IDisposable s)
                                 {
                                     foreach (var (p, q) in xs) x = false;
                                     await foreach (var y in ys) x = false;
                                     await using (d) x = false;
                                     using (s) x = false;
                                     for (var i = 0; i < 3; i++) for (var j = 0; j < 3; j++) x = i == j;
                                     do do x = false; while (a); while (x);
                                     lock (o) lock (s) x = false;
                                 }

                                 unsafe void N(bool x, int[] zs)
                                 {
                                     fixed (int* p = zs) x = false;
                                 }
                             }
                             """;
        const string expected = """
                                using System;
                                using System.Collections.Generic;
                                using System.Threading.Tasks;

                                class C
                                {
                                    async Task M(bool a, bool x, (int, int)[] xs, IAsyncEnumerable<int> ys, IAsyncDisposable d, object o, IDisposable s)
                                    {
                                        foreach (var (p, q) in xs)
                                            x = false;

                                        await foreach (var y in ys)
                                            x = false;

                                        await using (d)
                                            x = false;

                                        using (s)
                                            x = false;

                                        for (var i = 0; i < 3; i++)
                                            for (var j = 0; j < 3; j++)
                                                x = i == j;

                                        do
                                            do
                                                x = false;
                                            while (a);
                                        while (x);

                                        lock (o)
                                            lock (s)
                                                x = false;
                                    }

                                    unsafe void N(bool x, int[] zs)
                                    {
                                        fixed (int* p = zs)
                                            x = false;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the condition "not a block" on the side of statements that take a block themselves: a braced loop as the body
    /// of a <c>do</c>, and a <c>checked</c>, <c>unchecked</c>, <c>unsafe</c>, <c>try</c>, or <c>switch</c> statement as the
    /// body of a loop start their own lines, with their braces under their keyword
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    [Requirement("FMT-BREAK-074")]
    public void EmbeddedStatementThatTakesABlockStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool x, object o)
                                 {
                                     do while (a) { a = false; } while (x);
                                     while (a) checked { x = false; }
                                     while (a) unchecked { x = false; }
                                     while (a) try { x = false; } finally { a = false; }
                                     while (a) switch (o) { case 1: x = false; break; }
                                 }

                                 unsafe void N(bool x)
                                 {
                                     while (x) unsafe { x = false; }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool x, object o)
                                    {
                                        do
                                            while (a)
                                            {
                                                a = false;
                                            }
                                        while (x);

                                        while (a)
                                            checked
                                            {
                                                x = false;
                                            }

                                        while (a)
                                            unchecked
                                            {
                                                x = false;
                                            }

                                        while (a)
                                            try
                                            {
                                                x = false;
                                            }
                                            finally
                                            {
                                                a = false;
                                            }

                                        while (a)
                                            switch (o)
                                            {
                                                case 1:
                                                    x = false;
                                                    break;
                                            }
                                    }

                                    unsafe void N(bool x)
                                    {
                                        while (x)
                                            unsafe
                                            {
                                                x = false;
                                            }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an empty statement as the body of a <c>for</c> and of a <c>do</c> starts its own line, and that the
    /// <c>while</c> of the <c>do</c> follows on a line of its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    [Requirement("FMT-BREAK-074")]
    public void EmptyStatementAsTheBodyOfAForAndADoStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool x)
                                 {
                                     for (; a;) ;
                                     do ; while (x);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool x)
                                    {
                                        for (; a;)
                                            ;

                                        do
                                            ;
                                        while (x);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an embedded statement that spans several lines moves as a whole, its wrapped arguments aligned under the
    /// first argument, and that the <c>while</c> of a <c>do</c> breaks behind the statement's last line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    [Requirement("FMT-BREAK-074")]
    public void EmbeddedStatementThatSpansLinesStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, bool x)
                                 {
                                     while (a) M(a,
                                         b, x);
                                     do M(a,
                                         b, x); while (x);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, bool x)
                                    {
                                        while (a)
                                            M(a,
                                              b,
                                              x);

                                        do
                                            M(a,
                                              b,
                                              x);
                                        while (x);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that behind several labels on one line, and behind a label in front of a nested <c>using</c>, the embedded
    /// statement stands one level deeper than the first label
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    public void EmbeddedStatementBehindSeveralLabelsAndANestedUsingBehindALabelStandOneLevelDeeper()
    {
        // Arrange
        const string input = """
                             using System.IO;

                             class C
                             {
                                 void M(bool a)
                                 {
                                 A: B: while (a) a = false;
                                 L: using (var m = new MemoryStream()) using (var n = new MemoryStream()) { }
                                 }
                             }
                             """;
        const string expected = """
                                using System.IO;

                                class C
                                {
                                    void M(bool a)
                                    {
                                        A: B: while (a)
                                            a = false;
                                        L: using (var m = new MemoryStream())
                                            using (var n = new MemoryStream())
                                            {
                                            }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the parents of the owner beyond a method block: a lambda block, an anonymous-method block, and top-level
    /// statements
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    public void EmbeddedStatementInALambdaAndAnAnonymousMethodBlockStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.Collections.Generic;

                             class C
                             {
                                 void M(bool a, List<int> xs)
                                 {
                                     xs.ForEach(x => { while (a) a = false; });
                                     Action f = delegate { while (a) a = false; };
                                 }
                             }
                             """;
        const string expected = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    void M(bool a, List<int> xs)
                                    {
                                        xs.ForEach(x =>
                                                   {
                                                       while (a)
                                                           a = false;
                                                   });

                                        Action f = delegate
                                                   {
                                                       while (a)
                                                           a = false;
                                                   };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the embedded statements of top-level statements start their own lines, one level deeper
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    [Requirement("FMT-BREAK-074")]
    public void EmbeddedStatementOfATopLevelStatementStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             while (x) x = false;
                             do x = false; while (x);
                             """;
        const string expected = """
                                while (x)
                                    x = false;
                                do
                                    x = false;
                                while (x);
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a lambda block inside a non-verbatim interpolation, which may hold line breaks from C# 11 on, splits the
    /// loop in it too
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    public void EmbeddedStatementInALambdaBlockInsideAnInterpolationStartsItsOwnLineFromCSharp11()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 string M(bool a)
                                 {
                                     return $"a {F(() => { while (a) a = false; return 1; })} b";
                                 }

                                 int F(Func<int> f)
                                 {
                                     return f();
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    string M(bool a)
                                    {
                                        return $"a {F(() =>
                                                      {
                                                          while (a)
                                                              a = false;

                                                          return 1;
                                                      })} b";
                                    }

                                    int F(Func<int> f)
                                    {
                                        return f();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp11));
    }

    /// <summary>
    /// Verifies the FMT-BREAK-073 sentence on a documentation comment in the gap, with documentation comments parsed: the
    /// documentation-comment phase has already moved the <c>/** */</c> comment onto a line of its own in front of the embedded
    /// statement, so the gap holds a line break and the requirement adds none
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    public void DocumentationCommentInTheGapIsMovedByTheDocumentationPhaseWhenParsed()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool x)
                                 {
                                     while (a) /** d */ x = false;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool x)
                                    {
                                        while (a)

                                            /** d */ x = false;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Characterizes the documentation mode <c>None</c>, which no known caller passes: a <c>/** */</c> comment in the gap is a
    /// comment like any other and stays behind the header
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    public void DocumentationCommentInTheGapStaysBehindTheHeaderWhenNotParsed()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool x)
                                 {
                                     while (a) /** d */ x = false;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool x)
                                    {
                                        while (a) /** d */
                                            x = false;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, _documentationModeNone);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment between the body of a <c>do</c> and its <c>while</c> stays on the body's line, with
    /// documentation comments parsed and not parsed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-074")]
    public void DocumentationCommentInFrontOfTheWhileOfADoStaysBehindTheBody()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool x)
                                 {
                                     do x = false; /** e */ while (x);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool x)
                                    {
                                        do
                                            x = false; /** e */
                                        while (x);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
        AssertRuleResult(input, expected, _documentationModeNone);
    }

    /// <summary>
    /// Verifies the gaps that already hold a line break: an end-of-line comment behind the header, a <c>#pragma</c>, and an
    /// <c>#if</c> group with disabled text in front of the embedded statement keep their lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    public void EmbeddedStatementBehindALineCommentOrADirectiveKeepsItsLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool x)
                                 {
                                     while (a) // c
                                     x = false;
                                     while (a)
                             #pragma warning disable CS0168
                                     x = false;
                             #pragma warning restore CS0168
                                     while (a)
                             #if DEBUG
                                         x = true;
                             #else
                                     x = false;
                             #endif
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool x)
                                    {
                                        while (a) // c
                                            x = false;

                                        while (a)
                                #pragma warning disable CS0168
                                            x = false;
                                #pragma warning restore CS0168
                                        while (a)
                                #if DEBUG
                                            x = true;
                                #else
                                            x = false;
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the gaps in front of the <c>while</c> of a <c>do</c>: behind an end-of-line comment and behind a <c>#pragma</c>,
    /// the <c>while</c> already starts its line and keeps it, while the body moves off the <c>do</c>'s line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    [Requirement("FMT-BREAK-074")]
    public void WhileOfADoBehindALineCommentOrADirectiveKeepsItsLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool x)
                                 {
                                     do x = false; // d
                                     while (x);
                                     do x = false;
                             #pragma warning disable CS0168
                                     while (x);
                             #pragma warning restore CS0168
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool x)
                                    {
                                        do
                                            x = false; // d
                                        while (x);

                                        do
                                            x = false;
                                #pragma warning disable CS0168
                                        while (x);
                                #pragma warning restore CS0168
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}
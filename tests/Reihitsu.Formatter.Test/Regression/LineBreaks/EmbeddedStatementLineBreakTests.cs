using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// The embedded statement of a <c>while</c>, <c>for</c>, <c>foreach</c>, <c>using</c>, <c>lock</c>, <c>fixed</c>, or <c>do</c>
/// statement that gets no braces and stands on the line on which its owner's header ends starts its own line, one level deeper than its
/// owner, and the <c>while</c> of a <c>do</c> whose body gets no braces starts its own line in the column of its <c>do</c>
/// </summary>
[TestClass]
public class EmbeddedStatementLineBreakTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the first FMT-BREAK-073 example: a body with a conditional group that ends behind it starts its own line one
    /// level deeper than its owner, that of a loop, of a <c>using</c> whose body is another <c>using</c>, and behind a <c>/*
    /// */</c> and a <c>/** */</c> comment that stay behind the header
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    public void BodyWithAGroupThatEndsBehindItStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             using System.IO;

                             class C
                             {
                                 void M(bool a, int b)
                                 {
                                     while (a) M(a,
                             #if !X
                                           b);
                             #else
                                           0);
                             #endif

                                     using (var m = new MemoryStream()) using (var n = new MemoryStream()) M(a,
                             #if !X
                                               b);
                             #else
                                               0);
                             #endif

                                     foreach (var c in "s") /* c */ M(a,
                             #if !X
                                           b);
                             #else
                                           0);
                             #endif

                                     while (a) /** d */ M(a,
                             #if !X
                                           b);
                             #else
                                           0);
                             #endif
                                 }
                             }
                             """;
        const string expected = """
                                using System.IO;

                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                        while (a)
                                            M(a,
                                #if !X
                                              b);
                                #else
                                              0);
                                #endif

                                        using (var m = new MemoryStream())
                                            using (var n = new MemoryStream())
                                                M(a,
                                #if !X
                                                  b);
                                #else
                                                  0);
                                #endif

                                        foreach (var c in "s") /* c */
                                            M(a,
                                #if !X
                                              b);
                                #else
                                              0);
                                #endif

                                        while (a) /** d */
                                            M(a,
                                #if !X
                                              b);
                                #else
                                              0);
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-BREAK-073 example of a body with a conditional group that starts in the header and ends inside the body
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    public void BodyInWhichAGroupOfTheHeaderEndsStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, int b)
                                 {
                                     while (b > (1
                             #if !X
                                         + 1)) M(a,
                             #else
                                         + 2)) M(!a,
                             #endif
                                         b);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                        while (b > (1
                                #if !X
                                                    + 1))
                                            M(a,
                                #else
                                            + 2)) M(!a,
                                #endif
                                              b);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-BREAK-073 label example: behind a label, the statement keeps the label's line and its body stands one
    /// level deeper than the label, while an empty statement behind a label is the label's statement and stays
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    public void UnbracedBodyBehindALabelStandsOneLevelDeeperThanTheLabel()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, int b)
                                 {
                                 W: while (a) M(a,
                             #if !X
                                           b);
                             #else
                                           0);
                             #endif
                                 end: ;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                        W: while (a)
                                            M(a,
                                #if !X
                                              b);
                                #else
                                              0);
                                #endif
                                        end: ;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-BREAK-073 example of the other side: a header that spans lines ends on its closing parenthesis, a body
    /// below its header keeps its line, and a body that gets braces is FMT-BREAK-002's
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    public void UnbracedBodyOnlyMovesWhenItSharesTheLineOnWhichTheHeaderEnds()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, int b)
                                 {
                                     while (a &&
                                         b > 0) M(a,
                             #if !X
                                           b);
                             #else
                                           0);
                             #endif

                                     while (a)
                                     M(a,
                             #if !X
                                           b);
                             #else
                                           0);
                             #endif

                                     while (a) b--;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                        while (a
                                               && b > 0)
                                            M(a,
                                #if !X
                                              b);
                                #else
                                              0);
                                #endif

                                        while (a)
                                            M(a,
                                #if !X
                                              b);
                                #else
                                              0);
                                #endif

                                        while (a)
                                        {
                                            b--;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the owners the examples do not show: the body of a <c>for</c>, a deconstructing <c>foreach</c>, a <c>lock</c>,
    /// and a <c>fixed</c> that holds a conditional group which ends behind it starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    public void UnbracedBodyOfEveryOtherOwnerStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 unsafe void M(bool a, int b, (int, int)[] xs, int[] ys, object o)
                                 {
                                     for (;;) M(a,
                             #if !X
                                           b);
                             #else
                                           0);
                             #endif

                                     foreach (var (p, q) in xs) M(a,
                             #if !X
                                           b);
                             #else
                                           0);
                             #endif

                                     lock (o) M(a,
                             #if !X
                                           b);
                             #else
                                           0);
                             #endif

                                     fixed (int* r = ys) M(a,
                             #if !X
                                           b);
                             #else
                                           0);
                             #endif
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    unsafe void M(bool a, int b, (int, int)[] xs, int[] ys, object o)
                                    {
                                        for (;;)
                                            M(a,
                                #if !X
                                              b);
                                #else
                                              0);
                                #endif

                                        foreach (var (p, q) in xs)
                                            M(a,
                                #if !X
                                              b);
                                #else
                                              0);
                                #endif

                                        lock (o)
                                            M(a,
                                #if !X
                                              b);
                                #else
                                              0);
                                #endif

                                        fixed (int* r = ys)
                                            M(a,
                                #if !X
                                              b);
                                #else
                                              0);
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the first FMT-BREAK-074 example: the <c>while</c> of a <c>do</c> whose body gets no braces starts its own line in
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
                                 void M(bool a, int b)
                                 {
                                     do M(a,
                             #if !X
                                           b); while (a);
                             #else
                                           0); while (a);
                             #endif

                                     do
                             #pragma warning disable CS0618
                                         a = b > 3; /* d */ while (a);
                             #pragma warning restore CS0618
                                 D: do
                             #pragma warning disable CS0618
                                         a = b > 4; while (a);
                             #pragma warning restore CS0618
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                        do
                                            M(a,
                                #if !X
                                              b);
                                        while (a);
                                #else
                                              0); while (a);
                                #endif

                                        do
                                #pragma warning disable CS0618
                                            a = b > 3; /* d */
                                        while (a);
                                #pragma warning restore CS0618
                                        D: do
                                #pragma warning disable CS0618
                                            a = b > 4;
                                        while (a);
                                #pragma warning restore CS0618
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-BREAK-074 example of a body with a conditional group that starts in front of the <c>do</c> and ends
    /// inside the body
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    [Requirement("FMT-BREAK-074")]
    public void WhileOfADoWhoseBodyEndsAGroupInFrontOfTheDoStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, int b)
                                 {
                             #if !X
                                     do M(a,
                             #else
                                     do M(!a,
                             #endif
                                         b); while (a);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                #if !X
                                        do
                                            M(a,
                                #else
                                        do M(!a,
                                #endif
                                              b);
                                        while (a);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-BREAK-074 example of the other side: a <c>while</c> that already starts its line keeps it, and the
    /// <c>while</c> behind a body that gets braces is FMT-BREAK-004's
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-074")]
    public void WhileOfADoThatStartsItsLineKeepsItsLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a)
                                 {
                                     do
                             #pragma warning disable CS0618
                                         a++;
                             #pragma warning restore CS0618
                                     while (a < 4);

                                     do a++; while (a < 5);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        do
                                #pragma warning disable CS0618
                                            a++;
                                #pragma warning restore CS0618
                                        while (a < 4);

                                        do
                                        {
                                            a++;
                                        }
                                        while (a < 5);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the second FMT-INDENT-004 example: a nested <c>using</c> stands one level deeper than its owner with its block,
    /// the <c>while</c> of a <c>do</c> stays at the level of its <c>do</c>, and behind a label the body stands one level deeper
    /// than the label; a directive in front of each body keeps it unbraced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-004")]
    public void UnbracedBodiesOnTheirOwnLinesAreIndentedOneLevelDeeperThanTheirOwner()
    {
        // Arrange
        const string input = """
                             using System.IO;

                             class C
                             {
                                 void M(bool a)
                                 {
                                     using (var m = new MemoryStream())
                             #pragma warning disable CS0618
                                     using (var n = new MemoryStream())
                             #pragma warning restore CS0618
                                     {
                                     }

                                     do
                             #pragma warning disable CS0618
                                     a = false;
                             #pragma warning restore CS0618
                                     while (a);
                                 W: while (a)
                             #pragma warning disable CS0618
                                 a = false;
                             #pragma warning restore CS0618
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
                                #pragma warning disable CS0618
                                            using (var n = new MemoryStream())
                                #pragma warning restore CS0618
                                            {
                                            }

                                        do
                                #pragma warning disable CS0618
                                            a = false;
                                #pragma warning restore CS0618
                                        while (a);
                                        W: while (a)
                                #pragma warning disable CS0618
                                            a = false;
                                #pragma warning restore CS0618
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the gaps that already hold a line break: a <c>#pragma</c> and an <c>#if</c> group with disabled text in front of
    /// the body keep it unbraced on its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    public void UnbracedBodyBehindADirectiveKeepsItsLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool x)
                                 {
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
    /// Verifies the FMT-BREAK-073 example of a body that holds disabled text with a <c>;</c> and of a body that ends in an <c>if</c>
    /// with disabled text behind it: both stay unbraced and start their own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    public void BodyNextToDisabledTextStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, int b)
                                 {
                                     while (a) lock (this)
                             #if X
                                             M(a, 1);
                             #endif
                                             M(a, 2);

                                     foreach (var c in "s") if (a) M(a, b);
                             #if X
                                         else M(a, 1);
                             #endif
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                        while (a)
                                            lock (this)
                                #if X
                                                M(a, 1);
                                #endif
                                                M(a, 2);

                                        foreach (var c in "s")
                                            if (a)
                                            {
                                                M(a, b);
                                            }
                                #if X
                                            else M(a, 1);
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the body of a <c>do</c> that disabled text with a <c>;</c> inside it keeps unbraced starts its own line, and that the
    /// <c>while</c> behind it does as well
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
    [Requirement("FMT-BREAK-074")]
    public void WhileOfADoWhoseBodyHoldsDisabledTextStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, int b)
                                 {
                                     do lock (this)
                             #if X
                                             M(a, 1);
                             #endif
                                             M(a, 2); while (a);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                        do
                                            lock (this)
                                #if X
                                                M(a, 1);
                                #endif
                                                M(a, 2);
                                        while (a);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}
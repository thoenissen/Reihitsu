using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Structural;

/// <summary>
/// Tests that the unbraced body of an <c>if</c>, an <c>else</c>, or one of the seven other statements that own one stays unbraced
/// where a directive, or the code of another build next to a conditional directive, could break its braces, and gets them next to
/// any other directive (FMT-STRUCT-003)
/// </summary>
[TestClass]
public class EmbeddedStatementConditionalDirectiveTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the FMT-STRUCT-003 example of a directive in front of the body: the body of an <c>if</c> and of a loop stays
    /// unbraced, and the body of a <c>do</c> with a directive behind it is braced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyBehindADirectiveStaysUnbracedAndBodyInFrontOfOneIsBraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, int b)
                                 {
                                     if (a)
                             #if DEBUG
                                         M(a, 1);
                             #else
                                         M(a, 2);
                             #endif

                                     while (a)
                             #pragma warning disable CS0618
                                         a = b > 2;
                             #pragma warning restore CS0618

                                     do
                                         a = b > 5;
                             #pragma warning disable CS0618
                                     while (a);
                             #pragma warning restore CS0618
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                        if (a)
                                #if DEBUG
                                            M(a, 1);
                                #else
                                            M(a, 2);
                                #endif

                                        while (a)
                                #pragma warning disable CS0618
                                            a = b > 2;
                                #pragma warning restore CS0618

                                        do
                                        {
                                            a = b > 5;
                                        }
                                #pragma warning disable CS0618
                                        while (a);
                                #pragma warning restore CS0618
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-STRUCT-003 example of a conditional directive in the header: the body of a loop and of an <c>if</c>
    /// stays unbraced, wherever the group ends, while the <c>else</c>, the <c>do</c>, and the header with only a <c>#pragma</c>
    /// get their braces
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    [Requirement("FMT-BREAK-073")]
    public void BodyBehindAHeaderWithAConditionalDirectiveStaysUnbraced()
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

                                     while (b > (3
                             #if !X
                                         + 1
                             #else
                                         + 2
                             #endif
                                         )) M(a, b);

                                     if (a
                             #if X
                                         && b > 4
                             #endif
                                         ) M(a, b);
                                     else M(!a, b);

                                     do M(a, b); while (a
                             #if X
                                         && b > 5
                             #endif
                                         );

                                     while (a
                             #pragma warning disable CS0618
                                         && b > 6
                             #pragma warning restore CS0618
                                         ) M(a, b);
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

                                        while (b > (3
                                #if !X
                                                    + 1
                                #else
                                            + 2
                                #endif
                                            ))
                                            M(a, b);

                                        if (a
                                #if X
                                            && b > 4
                                #endif
                                            ) M(a, b);
                                        else
                                        {
                                            M(!a, b);
                                        }

                                        do
                                        {
                                            M(a, b);
                                        }
                                        while (a
                                #if X
                                            && b > 5
                                #endif
                                            );

                                        while (a
                                #pragma warning disable CS0618
                                               && b > 6
                                #pragma warning restore CS0618
                                            )
                                        {
                                            M(a, b);
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-STRUCT-003 example of a header whose <c>)</c> closes a call in the other build: the <c>;</c> behind it
    /// ends that call's statement and stays unbraced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void EmptyBodyWhoseHeaderIsPartOfACallInAnotherBuildStaysUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 bool Next()
                                 {
                                     return false;
                                 }

                                 bool Log(int a)
                                 {
                                     return a > 0;
                                 }

                                 void M(int a)
                                 {
                                     while (Next()
                             #if X
                                         ) Log(a
                             #endif
                                         );
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    bool Next()
                                    {
                                        return false;
                                    }

                                    bool Log(int a)
                                    {
                                        return a > 0;
                                    }

                                    void M(int a)
                                    {
                                        while (Next()
                                #if X
                                            ) Log(a
                                #endif
                                            )
                                            ;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the same condition for the header of a <c>for</c>, <c>foreach</c>, <c>using</c>, <c>lock</c>, and <c>fixed</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyOfEveryOtherOwnerBehindAHeaderWithAConditionalDirectiveStaysUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 unsafe void M(bool a, bool b, int n)
                                 {
                                     for (;
                                          H(
                             #if !X
                                            1
                             #else
                                            2
                             #endif
                                            );
                                          n++) M(a, b, 1);

                                     foreach (var c in F(
                             #if !X
                                                         1
                             #else
                                                         2
                             #endif
                                                         )) M(a, b, 2);

                                     using (G(
                             #if !X
                                              1
                             #else
                                              2
                             #endif
                                              )) M(a, b, 3);

                                     lock (F(
                             #if !X
                                             1
                             #else
                                             2
                             #endif
                                             )) M(a, b, 4);

                                     fixed (char* p = F(
                             #if !X
                                                        1
                             #else
                                                        2
                             #endif
                                                        )) M(a, b, 5);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    unsafe void M(bool a, bool b, int n)
                                    {
                                        for (;
                                             H(
                                #if !X
                                               1
                                #else
                                               2
                                #endif
                                               );
                                             n++)
                                            M(a, b, 1);

                                        foreach (var c in F(
                                #if !X
                                                            1
                                #else
                                                            2
                                #endif
                                                            ))
                                            M(a, b, 2);

                                        using (G(
                                #if !X
                                                 1
                                #else
                                                 2
                                #endif
                                                 ))
                                            M(a, b, 3);

                                        lock (F(
                                #if !X
                                                1
                                #else
                                                2
                                #endif
                                                ))
                                            M(a, b, 4);

                                        fixed (char* p = F(
                                #if !X
                                                           1
                                #else
                                                           2
                                #endif
                                                           ))
                                            M(a, b, 5);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the group of a directive in the header may start in front of the statement: in the first statement, only
    /// the <c>#else</c> and the <c>#endif</c> stand behind the keyword <c>lock</c>, and with <c>X</c> its body is the operand
    /// of a cast; in the second one, they stand inside the condition of the loop
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void ConditionalDirectiveBehindTheFirstTokenOfTheHeaderCountsWithoutTheIfOfItsGroup()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int n)
                                 {
                             #if !X
                                     lock
                             #else
                                     b =
                             #endif
                                         (T) F();

                             #if !X
                                     while (H(1
                             #else
                                     while (H(2
                             #endif
                                              )) F();
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int n)
                                    {
                                #if !X
                                        lock
                                #else
                                        b =
                                #endif
                                            (T)
                                            F();

                                #if !X
                                        while (H(1
                                #else
                                        while (H(2
                                #endif
                                                 ))
                                            F();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional directive in a header keeps only the body of that header and the bodies around it unbraced:
    /// the body inside it and the other bodies of an <c>else if</c> chain are braced, and a comment behind the outer header
    /// stays there
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodiesNextToABodyBehindSuchAHeaderAreDecidedOnTheirOwn()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int n)
                                 {
                                     while (H(
                             #if !X
                                              1
                             #else
                                              2
                             #endif
                                              ))
                                         if (b)
                                             M(a, b, 1);

                                     if (a)
                                         M(a, b, 2);
                                     else if (H(
                             #if !X
                                                1
                             #else
                                                2
                             #endif
                                                ))
                                         M(a, b, 3);
                                     else
                                         M(a, b, 4);

                                     while (a) // outer
                                         if (b)
                                             while (H(
                             #if !X
                                                      1
                             #else
                                                      2
                             #endif
                                                      ))
                                                 M(a, b, 5);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int n)
                                    {
                                        while (H(
                                #if !X
                                                 1
                                #else
                                                 2
                                #endif
                                                 ))
                                            if (b)
                                            {
                                                M(a, b, 1);
                                            }

                                        if (a)
                                        {
                                            M(a, b, 2);
                                        }
                                        else if (H(
                                #if !X
                                                   1
                                #else
                                                   2
                                #endif
                                                   ))
                                            M(a, b, 3);
                                        else
                                        {
                                            M(a, b, 4);
                                        }

                                        while (a) // outer
                                            if (b)
                                                while (H(
                                #if !X
                                                         1
                                #else
                                                         2
                                #endif
                                                         ))
                                                    M(a, b, 5);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-STRUCT-003 example of a conditional directive inside the body, in an argument list, in front of an
    /// <c>else</c>, and inside a block: the body of an <c>if</c> and of a loop stays unbraced, the bodies inside it are braced,
    /// and a <c>#pragma</c> does not count
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyWithAConditionalDirectiveInsideStaysUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, int b)
                                 {
                                     if (a)
                                         M(a,
                             #if !X
                                           b
                             #else
                                           0
                             #endif
                                           );

                                     while (a)
                                         if (b > 1)
                                             M(a, 1);
                             #if !X
                                         else
                             #endif
                                             M(a, 2);

                                     while (a)
                                         lock (this)
                                         {
                             #if X
                                             M(a, 3);
                             #endif
                                             if (b > 2) M(a, 4);
                                         }

                                     while (a)
                                         lock (this)
                                         {
                             #pragma warning disable CS0618
                                             M(a, 5);
                             #pragma warning restore CS0618
                                         }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                        if (a)
                                            M(a,
                                #if !X
                                              b
                                #else
                                              0
                                #endif
                                              );

                                        while (a)
                                            if (b > 1)
                                            {
                                                M(a, 1);
                                            }
                                #if !X
                                            else
                                #endif
                                                M(a, 2);

                                        while (a)
                                            lock (this)
                                            {
                                #if X
                                                M(a, 3);
                                #endif
                                                if (b > 2)
                                                {
                                                    M(a, 4);
                                                }
                                            }

                                        while (a)
                                        {
                                            lock (this)
                                            {
                                #pragma warning disable CS0618
                                                M(a, 5);
                                #pragma warning restore CS0618
                                            }
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the same condition for the body of an <c>else</c> and of a <c>do</c>, whose own header holds no directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyOfAnElseAndOfADoWithAConditionalDirectiveInsideStaysUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int n)
                                 {
                                     if (a)
                                         M(a, b, 1);
                                     else
                                         H(
                             #if !X
                                           1
                             #else
                                           2
                             #endif
                                           );

                                     do
                                         H(
                             #if !X
                                           1
                             #else
                                           2
                             #endif
                                           );
                                     while (a);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int n)
                                    {
                                        if (a)
                                        {
                                            M(a, b, 1);
                                        }
                                        else
                                            H(
                                #if !X
                                              1
                                #else
                                              2
                                #endif
                                              );

                                        do
                                            H(
                                #if !X
                                              1
                                #else
                                              2
                                #endif
                                              );
                                        while (a);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional directive counts at any depth of the body: inside the braces of a lambda and of an
    /// initializer, for an <c>if</c> and for a loop
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void ConditionalDirectiveInsideTheBracesOfAnExpressionInTheBodyKeepsItUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int n)
                                 {
                                     if (a)
                                         System.Array.ForEach(new int[1],
                                                              i =>
                                                              {
                             #if X
                                                                  M(b, a, 1);
                             #endif
                                                                  M(a, b, i);
                                                              });

                                     while (a)
                                         System.Array.Reverse(new[]
                                                              {
                             #if X
                                                                  new[] { 2 },
                             #endif
                                                                  new[] { 3 }
                                                              });
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input, null);
    }

    /// <summary>
    /// Verifies bodies that end elsewhere in the other build because one branch holds an <c>if</c> header or an <c>else</c>: an
    /// <c>else if</c> that is an <c>if</c> of its own with <c>X</c>, an <c>if</c> with its <c>else</c> that only the build with
    /// <c>X</c> has, and an <c>if</c> whose <c>else</c> belongs to the outer <c>if</c> with <c>X</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyWhoseEndMovesWithAConditionalHeaderOrElseStaysUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int n)
                                 {
                                     lock (this)
                                         if (a)
                                             M(a, b, 1);
                             #if !X
                                         else if (b)
                             #else
                                         if (b)
                             #endif
                                             M(a, b, 2);

                                     while (a)
                                         lock (this)
                             #if X
                                             if (b)
                             #endif
                                                 M(a, b, 3);
                             #if X
                                             else
                                                 M(a, b, 4);
                             #endif

                                     if (a)
                                         lock (this)
                             #if !X
                                             if (b)
                             #endif
                                                 M(a, b, 5);
                                             else
                                                 M(a, b, 6);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int n)
                                    {
                                        lock (this)
                                            if (a)
                                            {
                                                M(a, b, 1);
                                            }
                                #if !X
                                            else if (b)
                                #else
                                            if (b)
                                #endif
                                                M(a, b, 2);

                                        while (a)
                                            lock (this)
                                #if X
                                                if (b)
                                #endif
                                                M(a, b, 3);
                                #if X
                                                else
                                                    M(a, b, 4);
                                #endif

                                        if (a)
                                            lock (this)
                                #if !X
                                                if (b)
                                #endif
                                                    M(a, b, 5);
                                                else
                                                {
                                                    M(a, b, 6);
                                                }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a group inside the braces of the body's last statement keeps the body unbraced: with <c>X</c>, the
    /// <c>}</c> in the group ends the loop, and in the second statement the <c>if</c>, in front of the code behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyWhoseBracesCloseInAnotherBuildStaysUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int n)
                                 {
                                     while (a)
                                         if (b)
                                         {
                                             M(a, b, 1);
                             #if X
                                         }
                                         if (b)
                                         {
                             #endif
                                             M(a, b, 2);
                                         }

                                     if (a)
                                         lock (this)
                                         {
                                             M(a, b, 3);
                             #if X
                                         }
                                         M(a, b, 4);
                                         {
                             #endif
                                             M(a, b, 5);
                                         }
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input, null);
    }

    /// <summary>
    /// Verifies the FMT-STRUCT-003 example of an <c>#if</c> directly behind a body that ends in an <c>if</c> without
    /// <c>else</c>, or in a <c>try</c>: that body stays unbraced, whatever the group contains, and the body of the inner
    /// <c>if</c> is braced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyThatEndsInAnIfOrATryStaysUnbracedInFrontOfAnIfDirective()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] xs, bool a)
                                 {
                                     foreach (var x in xs)
                                         if (x > 0)
                                             M(xs, a);
                             #if X
                                         else
                                             a = false;
                             #endif

                                     if (a)
                                         if (xs.Length > 1)
                                             M(xs, a);
                             #if !X
                                     a = false;
                             #endif

                                     while (a)
                                         try
                                         {
                                             M(xs, a);
                                         }
                                         catch (System.IO.IOException)
                                         {
                                         }
                             #if X
                                         finally
                                         {
                                             a = false;
                                         }
                             #endif
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int[] xs, bool a)
                                    {
                                        foreach (var x in xs)
                                            if (x > 0)
                                            {
                                                M(xs, a);
                                            }
                                #if X
                                            else
                                                a = false;
                                #endif

                                        if (a)
                                            if (xs.Length > 1)
                                            {
                                                M(xs, a);
                                            }
                                #if !X

                                        a = false;
                                #endif

                                        while (a)
                                            try
                                            {
                                                M(xs, a);
                                            }
                                            catch (System.IO.IOException)
                                            {
                                            }
                                #if X
                                            finally
                                            {
                                                a = false;
                                            }
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-STRUCT-003 example of the other side: an <c>#if</c> behind a body that ends in neither statement, an
    /// <c>if</c> with an <c>else</c> included, does not block bracing
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyThatEndsInNeitherStatementIsBracedInFrontOfAnIfDirective()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] xs, bool a)
                                 {
                                     foreach (var x in xs)
                                         M(xs, a);
                             #if X
                                     a = false;
                             #endif

                                     while (a)
                                         if (xs.Length > 1)
                                             M(xs, a);
                                         else
                                             a = false;
                             #if X
                                     M(xs, a);
                             #endif
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int[] xs, bool a)
                                    {
                                        foreach (var x in xs)
                                        {
                                            M(xs, a);
                                        }
                                #if X
                                        a = false;
                                #endif

                                        while (a)
                                        {
                                            if (xs.Length > 1)
                                            {
                                                M(xs, a);
                                            }
                                            else
                                            {
                                                a = false;
                                            }
                                        }
                                #if X
                                        M(xs, a);
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the same condition for the body of a <c>for</c>, <c>using</c>, <c>do</c>, and <c>else</c>; behind the body of
    /// the <c>do</c>, the group stands in front of the <c>while</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyOfEveryOtherOwnerThatEndsInAnIfOrATryStaysUnbracedInFrontOfAnIfDirective()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int n)
                                 {
                                     for (; b; n++)
                                         if (a)
                                             M(a, b, n);
                             #if X
                                         else
                                             M(b, a, n);
                             #endif

                                     using (new System.IO.MemoryStream())
                                         if (a)
                                             M(a, b, n);
                             #if X
                                         else
                                             M(b, a, n);
                             #endif

                                     do
                                         if (a)
                                             M(a, b, n);
                             #if X
                                         else
                                             M(b, a, n);
                             #endif
                                     while (b);

                                     if (a)
                                         M(a, b, n);
                                     else
                                         try
                                         {
                                             M(a, b, n);
                                         }
                                         finally
                                         {
                                             n++;
                                         }
                             #if X
                                     M(b, a, n);
                             #endif
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int n)
                                    {
                                        for (; b; n++)
                                            if (a)
                                            {
                                                M(a, b, n);
                                            }
                                #if X
                                            else
                                                M(b, a, n);
                                #endif

                                        using (new System.IO.MemoryStream())
                                            if (a)
                                            {
                                                M(a, b, n);
                                            }
                                #if X
                                            else
                                                M(b, a, n);
                                #endif

                                        do
                                            if (a)
                                            {
                                                M(a, b, n);
                                            }
                                #if X
                                            else
                                                M(b, a, n);
                                #endif
                                        while (b);

                                        if (a)
                                        {
                                            M(a, b, n);
                                        }
                                        else
                                            try
                                            {
                                                M(a, b, n);
                                            }
                                            finally
                                            {
                                                n++;
                                            }
                                #if X
                                        M(b, a, n);
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the change doc example of an <c>if</c> on the line of an <c>if</c>: the outer body stays unbraced and on its line,
    /// and the braces of the inner body stand one level deeper
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void IfOnTheLineOfAnIfInFrontOfAnUncompiledElseKeepsItsLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b)
                                 {
                                     if (a) if (b) b = false;
                             #if X
                                     else a = b;
                             #endif
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        if (a) if (b)
                                            {
                                                b = false;
                                            }
                                #if X
                                        else a = b;
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a body ends in an <c>if</c> without <c>else</c> below a further unbraced body, when that <c>if</c> has a
    /// block of its own, and as the last <c>if</c> of an <c>else if</c> chain
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyCountsAsEndingInAnIfBelowOtherStatements()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int n)
                                 {
                                     while (a)
                                         using (new System.IO.MemoryStream())
                                             if (b)
                                                 M(a, b, 1);
                             #if X
                                             else
                                                 M(b, a, 2);
                             #endif

                                     while (a)
                                         if (b)
                                         {
                                             M(a, b, 3);
                                         }
                             #if X
                                         else
                                             M(b, a, 4);
                             #endif

                                     while (a)
                                         if (b)
                                             M(a, b, 5);
                                         else if (a)
                                             M(a, b, 6);
                             #if X
                                         else
                                             M(b, a, 7);
                             #endif
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int n)
                                    {
                                        while (a)
                                            using (new System.IO.MemoryStream())
                                                if (b)
                                                {
                                                    M(a, b, 1);
                                                }
                                #if X
                                                else
                                                    M(b, a, 2);
                                #endif

                                        while (a)
                                            if (b)
                                            {
                                                M(a, b, 3);
                                            }
                                #if X
                                            else
                                                M(b, a, 4);
                                #endif

                                        while (a)
                                            if (b)
                                            {
                                                M(a, b, 5);
                                            }
                                            else if (a)
                                            {
                                                M(a, b, 6);
                                            }
                                #if X
                                            else
                                                M(b, a, 7);
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of a body that ends in such a statement: an <c>if</c> whose last token is not the body's last token
    /// does not block bracing, inside the body of a <c>do</c>, a lambda, and a block
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyThatHoldsAnIfInFrontOfItsLastTokenIsBraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int n)
                                 {
                                     while (a)
                                         do
                                             if (b)
                                                 M(a, b, 1);
                                         while (a);
                             #if X
                                     M(b, a, 2);
                             #endif

                                     while (a)
                                         System.Array.ForEach(new int[1],
                                                              i =>
                                                              {
                                                                  if (b)
                                                                      M(a, b, 3);
                                                              });
                             #if X
                                     M(b, a, 4);
                             #endif

                                     while (a)
                                         lock (this)
                                         {
                                             if (b)
                                                 M(a, b, 5);
                                         }
                             #if X
                                     M(b, a, 6);
                             #endif
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int n)
                                    {
                                        while (a)
                                        {
                                            do
                                            {
                                                if (b)
                                                {
                                                    M(a, b, 1);
                                                }
                                            }
                                            while (a);
                                        }
                                #if X
                                        M(b, a, 2);
                                #endif

                                        while (a)
                                        {
                                            System.Array.ForEach(new int[1],
                                                                 i =>
                                                                 {
                                                                     if (b)
                                                                     {
                                                                         M(a, b, 3);
                                                                     }
                                                                 });
                                        }
                                #if X
                                        M(b, a, 4);
                                #endif

                                        while (a)
                                        {
                                            lock (this)
                                            {
                                                if (b)
                                                {
                                                    M(a, b, 5);
                                                }
                                            }
                                        }
                                #if X
                                        M(b, a, 6);
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies what stands directly behind a body that ends in an <c>if</c>: an <c>#if</c> behind a <c>#pragma</c> and one of
    /// an empty group keep the body unbraced, and a <c>#pragma</c> alone and an <c>#if</c> behind a further statement do not
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void OnlyAnIfDirectiveDirectlyBehindTheBodyKeepsItUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int n)
                                 {
                                     while (a)
                                         if (b)
                                             M(a, b, 1);
                             #pragma warning disable CS0618
                             #if X
                                         else
                                             M(b, a, 2);
                             #endif

                                     while (a)
                                         if (b)
                                             M(a, b, 3);
                             #if X
                             #endif

                                     M(a, b, 4);

                                     while (a)
                                         if (b)
                                             M(a, b, 5);
                             #pragma warning restore CS0618
                                     M(a, b, 6);

                                     while (a)
                                         if (b)
                                             M(a, b, 7);

                                     M(a, b, 8);
                             #if X
                                     M(b, a, 9);
                             #endif
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int n)
                                    {
                                        while (a)
                                            if (b)
                                            {
                                                M(a, b, 1);
                                            }
                                #pragma warning disable CS0618
                                #if X
                                            else
                                                M(b, a, 2);
                                #endif

                                        while (a)
                                            if (b)
                                            {
                                                M(a, b, 3);
                                            }
                                #if X
                                #endif

                                        M(a, b, 4);

                                        while (a)
                                        {
                                            if (b)
                                            {
                                                M(a, b, 5);
                                            }
                                        }
                                #pragma warning restore CS0618

                                        M(a, b, 6);

                                        while (a)
                                        {
                                            if (b)
                                            {
                                                M(a, b, 7);
                                            }
                                        }

                                        M(a, b, 8);
                                #if X
                                        M(b, a, 9);
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies a compiled group behind a body, whose last statement takes the <c>else</c> behind the <c>#endif</c>; with
    /// <c>X</c>, that <c>else</c> belongs to the <c>if</c> the body ends in
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void CompiledGroupBehindABodyWithAnElseBehindItKeepsTheBodyUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int n)
                                 {
                                     while (a)
                                         if (b)
                                             M(a, b, 1);
                             #if !X
                                     M(a, b, 2);

                                     if (b)
                                         M(a, b, 3);
                             #endif
                                     else
                                         M(a, b, 4);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int n)
                                    {
                                        while (a)
                                            if (b)
                                            {
                                                M(a, b, 1);
                                            }
                                #if !X

                                        M(a, b, 2);

                                        if (b)
                                        {
                                            M(a, b, 3);
                                        }
                                #endif
                                        else
                                        {
                                            M(a, b, 4);
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-STRUCT-003 example of a group that starts in front of the loop: its <c>#else</c> behind the body does
    /// not count, and the <c>#if</c> behind its <c>#endif</c> does
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyInAGroupThatStartsInFrontOfItsOwnerCountsOnlyAFurtherGroup()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, int[] xs)
                                 {
                             #if !X
                                     foreach (var x in xs)
                                         if (x > 0)
                                             M(a, xs);
                             #else
                                     M(a, xs);
                             #endif

                                     a = xs.Length > 0;

                             #if !X
                                     while (a)
                                         if (xs.Length > 1)
                                             M(a, xs);
                             #endif
                             #if Y
                                         else
                                             a = false;
                             #endif
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, int[] xs)
                                    {
                                #if !X
                                        foreach (var x in xs)
                                        {
                                            if (x > 0)
                                            {
                                                M(a, xs);
                                            }
                                        }
                                #else
                                        M(a, xs);
                                #endif

                                        a = xs.Length > 0;

                                #if !X
                                        while (a)
                                            if (xs.Length > 1)
                                            {
                                                M(a, xs);
                                            }
                                #endif
                                #if Y
                                            else
                                                a = false;
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that no later branch of the group that holds the body counts, an <c>#elif</c> branch, a group nested in the later
    /// branch, and the body of an <c>else</c> included, while a group between the body and that branch does
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void LaterBranchesOfTheGroupThatHoldsTheBodyDoNotCount()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int n)
                                 {
                             #if !X
                                     while (a)
                                         if (b)
                                             M(a, b, 1);
                             #elif Y
                                     M(b, a, 2);
                             #else
                             #if Z
                                     M(b, a, 3);
                             #endif
                                     M(b, a, 4);
                             #endif

                                     n++;

                             #if !X
                                     if (a)
                                         M(a, b, 5);
                                     else
                                         try
                                         {
                                             M(a, b, 6);
                                         }
                                         finally
                                         {
                                             M(a, b, 7);
                                         }
                             #else
                                     M(b, a, 8);
                             #endif

                                     n++;

                             #if !X
                                     while (a)
                                         if (b)
                                             M(a, b, 9);
                             #if Y
                                         else
                                             M(b, a, 10);
                             #endif
                             #else
                                     M(b, a, 11);
                             #endif
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int n)
                                    {
                                #if !X
                                        while (a)
                                        {
                                            if (b)
                                            {
                                                M(a, b, 1);
                                            }
                                        }
                                #elif Y
                                        M(b, a, 2);
                                #else
                                #if Z
                                        M(b, a, 3);
                                #endif
                                        M(b, a, 4);
                                #endif

                                        n++;

                                #if !X
                                        if (a)
                                        {
                                            M(a, b, 5);
                                        }
                                        else
                                        {
                                            try
                                            {
                                                M(a, b, 6);
                                            }
                                            finally
                                            {
                                                M(a, b, 7);
                                            }
                                        }
                                #else
                                        M(b, a, 8);
                                #endif

                                        n++;

                                #if !X
                                        while (a)
                                            if (b)
                                            {
                                                M(a, b, 9);
                                            }
                                #if Y
                                            else
                                                M(b, a, 10);
                                #endif
                                #else
                                        M(b, a, 11);
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an <c>#if</c> in front of the end of the file counts behind the body of a top-level statement
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyOfATopLevelStatementStaysUnbracedInFrontOfAnIfDirectiveAtTheEndOfTheFile()
    {
        // Arrange
        const string input = """
                             var a = args.Length > 0;

                             while (a)
                                 if (args.Length > 1)
                                     a = false;
                             #if X
                                 else
                                     a = true;
                             #endif
                             """;
        const string expected = """
                                var a = args.Length > 0;

                                while (a)
                                    if (args.Length > 1)
                                    {
                                        a = false;
                                    }
                                #if X
                                    else
                                        a = true;
                                #endif
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-STRUCT-003 example of the <c>;</c> of a <c>while</c> behind a statement with a conditional directive in
    /// front of it: it stays unbraced, and the <c>;</c> of a <c>for</c> behind a directive and that of a <c>while</c> without
    /// one are braced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void SemicolonOfAWhileThatCanBeTheFooterOfADoStaysUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 bool Next()
                                 {
                                     return false;
                                 }

                                 void M()
                                 {
                             #if X
                                     do
                             #endif
                                         Next();
                                     while (Next());

                             #if X
                                     Next();
                             #endif
                                     for (; Next();) ;
                                     Next();
                                     while (Next()) ;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    bool Next()
                                    {
                                        return false;
                                    }

                                    void M()
                                    {
                                #if X
                                        do
                                #endif
                                        Next();

                                        while (Next())
                                            ;

                                #if X
                                        Next();
                                #endif
                                        for (; Next();)
                                        {
                                            ;
                                        }

                                        Next();

                                        while (Next())
                                        {
                                            ;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-STRUCT-003 example of two <c>while</c> with a <c>;</c> in a row, which are the footers of a nested
    /// <c>do</c> with <c>X</c>: neither <c>;</c> is braced, and behind a statement without a directive both are
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void SemicolonOfEveryWhileInARowOfFootersStaysUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 bool Next()
                                 {
                                     return false;
                                 }

                                 void Step()
                                 {
                                 }

                                 void M()
                                 {
                             #if X
                                     do
                                         do
                             #endif
                                             Step();
                                     while (Next());
                                     while (Next());

                                     Step();
                                     while (Next()) ;
                                     while (Next()) ;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    bool Next()
                                    {
                                        return false;
                                    }

                                    void Step()
                                    {
                                    }

                                    void M()
                                    {
                                #if X
                                        do
                                            do
                                #endif
                                        Step();

                                        while (Next())
                                            ;

                                        while (Next())
                                            ;

                                        Step();

                                        while (Next())
                                        {
                                            ;
                                        }

                                        while (Next())
                                        {
                                            ;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies a conditional directive between two tokens of the statement in front of the <c>while</c>, one in front of a
    /// statement that ends in another one, and one directly in front of the <c>while</c>, which does not reach the <c>while</c>
    /// in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void ConditionalDirectiveAnywhereInTheStatementInFrontOfTheWhileCounts()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int n)
                                 {
                                     H(
                             #if !X
                                       1
                             #else
                                       2
                             #endif
                                       );
                                     while (a) ;

                                     M(a, b, 3);
                             #if X
                                     do
                             #endif
                                     if (b)
                                         M(a, b, 4);
                                     while (a) ;

                                     M(a, b, 5);
                                     while (a) ;
                             #if X
                                     M(b, a, 6);
                             #endif
                                     while (b) ;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int n)
                                    {
                                        H(
                                #if !X
                                          1
                                #else
                                          2
                                #endif
                                          );

                                        while (a)
                                            ;

                                        M(a, b, 3);
                                #if X
                                        do
                                #endif
                                        if (b)
                                        {
                                            M(a, b, 4);
                                        }

                                        while (a)
                                            ;

                                        M(a, b, 5);

                                        while (a)
                                        {
                                            ;
                                        }
                                #if X
                                        M(b, a, 6);
                                #endif

                                        while (b)
                                            ;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side, each behind an earlier statement with a conditional directive in front of it: a further
    /// statement, a <c>while</c> with another body, and a <c>do</c> stand in front of the <c>while</c>, and a <c>#pragma</c>
    /// does not count
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void SemicolonOfAWhileIsBracedWhereTheStatementInFrontHasNoConditionalDirective()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int n)
                                 {
                             #if X
                                     M(b, a, 1);
                             #endif
                                     M(a, b, 1);
                                     M(a, b, n);
                                     while (a) ;
                             #if X
                                     M(b, a, 2);
                             #endif
                                     M(a, b, 2);
                                     while (a) M(a, b, n);
                                     while (b) ;
                             #if X
                                     M(b, a, 3);
                             #endif
                                     M(a, b, 3);
                                     do M(a, b, n); while (a);
                                     while (b) ;

                                     M(a, b, 4);
                             #pragma warning disable CS0618
                                     while (a) ;
                             #pragma warning restore CS0618
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int n)
                                    {
                                #if X
                                        M(b, a, 1);
                                #endif
                                        M(a, b, 1);
                                        M(a, b, n);

                                        while (a)
                                        {
                                            ;
                                        }
                                #if X
                                        M(b, a, 2);
                                #endif

                                        M(a, b, 2);

                                        while (a)
                                        {
                                            M(a, b, n);
                                        }

                                        while (b)
                                        {
                                            ;
                                        }
                                #if X
                                        M(b, a, 3);
                                #endif

                                        M(a, b, 3);

                                        do
                                        {
                                            M(a, b, n);
                                        }
                                        while (a);

                                        while (b)
                                        {
                                            ;
                                        }

                                        M(a, b, 4);
                                #pragma warning disable CS0618
                                        while (a)
                                        {
                                            ;
                                        }
                                #pragma warning restore CS0618
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that no statement ends directly in front of a <c>while</c> at the start of a block or behind a header, so an
    /// earlier conditional directive does not count
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void SemicolonOfAWhileIsBracedWhereNoStatementEndsDirectlyInFront()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int n)
                                 {
                             #if X
                                     M(b, a, 1);
                             #endif
                                     M(a, b, 1);
                                     {
                                         while (a) ;
                                     }
                             #if X
                                     M(b, a, 2);
                             #endif
                                     M(a, b, 2);
                                     if (b)
                                         while (a) ;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int n)
                                    {
                                #if X
                                        M(b, a, 1);
                                #endif
                                        M(a, b, 1);
                                        {
                                            while (a)
                                            {
                                                ;
                                            }
                                        }
                                #if X
                                        M(b, a, 2);
                                #endif

                                        M(a, b, 2);

                                        if (b)
                                        {
                                            while (a)
                                            {
                                                ;
                                            }
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the same condition between top-level statements
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void SemicolonOfATopLevelWhileThatCanBeTheFooterOfADoStaysUnbraced()
    {
        // Arrange
        const string input = """
                             var a = args.Length > 0;

                             #if X
                             do
                             #endif
                                 System.Console.WriteLine();

                             while (a);
                             """;
        const string expected = """
                                var a = args.Length > 0;

                                #if X
                                do
                                #endif
                                System.Console.WriteLine();

                                while (a)
                                    ;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>using</c> directive with a conditional directive in front of it is no statement in front of the
    /// <c>while</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void SemicolonOfTheFirstTopLevelStatementIsBracedBehindAUsingDirective()
    {
        // Arrange
        const string input = """
                             #if X
                             using System;
                             #endif
                             using System.IO;

                             while (args.Length > 1) ;
                             """;
        const string expected = """
                                #if X
                                using System;
                                #endif
                                using System.IO;

                                while (args.Length > 1)
                                {
                                    ;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}
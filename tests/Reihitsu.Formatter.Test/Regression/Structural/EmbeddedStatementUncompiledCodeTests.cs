using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Structural;

/// <summary>
/// Tests that the unbraced body of an <c>if</c>, an <c>else</c>, or one of the seven other statements that own one stays unbraced
/// where code of a build that is not compiled can end the body earlier or continue it, and gets its braces next to any other such
/// code
/// </summary>
[TestClass]
public class EmbeddedStatementUncompiledCodeTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the FMT-STRUCT-003 example of disabled text behind a body that ends in an <c>if</c> without <c>else</c>, or in a
    /// <c>try</c>: that body stays unbraced, that of an <c>if</c> included, and the body of the inner <c>if</c> is braced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyThatEndsInAnIfOrATryStaysUnbracedInFrontOfDisabledText()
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
                             #if X
                                         else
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
                                #if X
                                            else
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
    /// Verifies the FMT-STRUCT-003 example of the other side: disabled text behind a body that ends in neither statement, an
    /// <c>if</c> with an <c>else</c> included, does not block bracing
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyThatEndsInNeitherStatementIsBracedInFrontOfDisabledText()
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
    /// Verifies that the body of a <c>while</c>, <c>for</c>, <c>foreach</c>, and <c>do</c> stays unbraced when it ends in an
    /// <c>if</c> and an <c>else</c> in a branch that is not compiled stands behind it; behind the body of a <c>do</c>, it stands in
    /// front of the <c>while</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyOfEveryLoopThatEndsInAnIfStaysUnbracedInFrontOfAnUncompiledElse()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int n, string s = "")
                                 {
                                     while (b)
                                         if (a)
                                             M(a, b, n);
                             #if X
                                         else
                                             M(b, a, n);
                             #endif

                                     for (; b; n++)
                                         if (a)
                                             M(a, b, n);
                             #if X
                                         else
                                             M(b, a, n);
                             #endif

                                     foreach (var c in s)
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
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int n, string s = "")
                                    {
                                        while (b)
                                            if (a)
                                            {
                                                M(a, b, n);
                                            }
                                #if X
                                            else
                                                M(b, a, n);
                                #endif

                                        for (; b; n++)
                                            if (a)
                                            {
                                                M(a, b, n);
                                            }
                                #if X
                                            else
                                                M(b, a, n);
                                #endif

                                        foreach (var c in s)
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
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the same of the body of a <c>foreach</c> that deconstructs its element, a <c>using</c>, a <c>lock</c>, and a
    /// <c>fixed</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyOfEveryOtherOwnerThatEndsInAnIfStaysUnbracedInFrontOfAnUncompiledElse()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 unsafe void M(bool a, bool b, int n, string s = "", (int, int)[] p = null)
                                 {
                                     foreach (var (k, v) in p)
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

                                     lock (this)
                                         if (a)
                                             M(a, b, n);
                             #if X
                                         else
                                             M(b, a, n);
                             #endif

                                     fixed (char* q = s)
                                         if (a)
                                             M(a, b, n);
                             #if X
                                         else
                                             M(b, a, n);
                             #endif
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    unsafe void M(bool a, bool b, int n, string s = "", (int, int)[] p = null)
                                    {
                                        foreach (var (k, v) in p)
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

                                        lock (this)
                                            if (a)
                                            {
                                                M(a, b, n);
                                            }
                                #if X
                                            else
                                                M(b, a, n);
                                #endif

                                        fixed (char* q = s)
                                            if (a)
                                            {
                                                M(a, b, n);
                                            }
                                #if X
                                            else
                                                M(b, a, n);
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the body of an <c>else</c> stays unbraced when it ends in an <c>if</c> or in a <c>try</c> and disabled text
    /// stands behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyOfAnElseStaysUnbracedInFrontOfDisabledText()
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
                                         while (b)
                                             if (a)
                                                 M(a, b, 2);
                             #if X
                                             else
                                                 M(b, a, 3);
                             #endif

                                     if (a)
                                         M(a, b, 4);
                                     else
                                         try
                                         {
                                             M(a, b, 5);
                                         }
                                         catch (System.IO.IOException)
                                         {
                                         }
                             #if X
                                         finally
                                         {
                                             M(b, a, 6);
                                         }
                             #endif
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
                                            while (b)
                                                if (a)
                                                {
                                                    M(a, b, 2);
                                                }
                                #if X
                                                else
                                                    M(b, a, 3);
                                #endif

                                        if (a)
                                        {
                                            M(a, b, 4);
                                        }
                                        else
                                            try
                                            {
                                                M(a, b, 5);
                                            }
                                            catch (System.IO.IOException)
                                            {
                                            }
                                #if X
                                            finally
                                            {
                                                M(b, a, 6);
                                            }
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the body of an <c>if</c> stays unbraced when it is a <c>try</c> and disabled text stands behind it, whatever
    /// clauses the <c>try</c> has: a further <c>catch</c>, and code behind a <c>finally</c>, which no clause can follow
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyOfAnIfThatIsATryStaysUnbracedInFrontOfDisabledText()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int n)
                                 {
                                     if (a)
                                         try
                                         {
                                             M(a, b, 1);
                                         }
                                         catch (System.IO.IOException)
                                         {
                                         }
                             #if X
                                         catch (System.ArgumentException)
                                         {
                                         }
                             #endif

                                     if (a)
                                         try
                                         {
                                             M(a, b, 2);
                                         }
                                         finally
                                         {
                                             M(a, b, 3);
                                         }
                             #if X
                                     M(b, a, 4);
                             #endif
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input, null);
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
    /// Verifies that a body that ends in an <c>if</c> stays unbraced in front of an uncompiled <c>else if</c>, the word <c>else</c>
    /// alone, an <c>else</c> in an <c>#elif</c> branch, one behind a <c>#pragma</c>, and disabled text that is no <c>else</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyStaysUnbracedWhateverFormTheUncompiledElseHas()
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
                             #if X
                                         else if (a)
                                             M(b, a, 2);
                             #endif

                                     while (a)
                                         if (b)
                                             M(a, b, 3);
                             #if X
                                         else
                             #endif

                                     M(a, b, 4);

                                     while (a)
                                         if (b)
                                             M(a, b, 5);
                             #if X
                             #elif Y
                                         else
                                             M(b, a, 6);
                             #endif

                                     while (a)
                                         if (b)
                                             M(a, b, 7);
                             #pragma warning disable CS0618
                             #if X
                                         else
                                             M(b, a, 8);
                             #endif

                                     while (a)
                                         if (b)
                                             M(a, b, 9);
                             #if X
                                     M(b, a, 10);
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
                                #if X
                                            else if (a)
                                                M(b, a, 2);
                                #endif

                                        while (a)
                                            if (b)
                                            {
                                                M(a, b, 3);
                                            }
                                #if X
                                            else
                                #endif

                                        M(a, b, 4);

                                        while (a)
                                            if (b)
                                            {
                                                M(a, b, 5);
                                            }
                                #if X
                                #elif Y
                                            else
                                                M(b, a, 6);
                                #endif

                                        while (a)
                                            if (b)
                                            {
                                                M(a, b, 7);
                                            }
                                #pragma warning disable CS0618
                                #if X
                                            else
                                                M(b, a, 8);
                                #endif

                                        while (a)
                                            if (b)
                                            {
                                                M(a, b, 9);
                                            }
                                #if X
                                        M(b, a, 10);
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a body counts as ending in an <c>if</c> without <c>else</c> below further unbraced bodies, and when the body of
    /// the <c>if</c> is a block
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyThatEndsInAnIfBelowOtherStatementsStaysUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int n)
                                 {
                                     while (a)
                                         while (b)
                                             if (a)
                                                 M(a, b, 1);
                             #if X
                                             else
                                                 M(b, a, 2);
                             #endif

                                     while (a)
                                         using (new System.IO.MemoryStream())
                                             if (b)
                                                 M(a, b, 3);
                             #if X
                                             else
                                                 M(b, a, 4);
                             #endif

                                     while (a)
                                         if (b)
                                         {
                                             M(a, b, 11);
                                         }
                             #if X
                                         else
                                         {
                                             M(b, a, 12);
                                         }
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
                                            while (b)
                                                if (a)
                                                {
                                                    M(a, b, 1);
                                                }
                                #if X
                                                else
                                                    M(b, a, 2);
                                #endif

                                        while (a)
                                            using (new System.IO.MemoryStream())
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
                                                M(a, b, 11);
                                            }
                                #if X
                                            else
                                            {
                                                M(b, a, 12);
                                            }
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a body counts as ending in an <c>if</c> without <c>else</c> as the last <c>if</c> of an <c>else if</c> chain,
    /// and in the unbraced body of an <c>else</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyThatEndsInAnIfBehindAnElseStaysUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int n)
                                 {
                                     while (a)
                                         if (b)
                                             M(a, b, 5);
                                         else if (a)
                                             M(a, b, 6);
                             #if X
                                         else
                                             M(b, a, 7);
                             #endif

                                     while (a)
                                         if (b)
                                             M(a, b, 8);
                                         else
                                             while (b)
                                                 if (a)
                                                     M(a, b, 9);
                             #if X
                                                 else
                                                     M(b, a, 10);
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

                                        while (a)
                                            if (b)
                                            {
                                                M(a, b, 8);
                                            }
                                            else
                                                while (b)
                                                    if (a)
                                                    {
                                                        M(a, b, 9);
                                                    }
                                #if X
                                                    else
                                                        M(b, a, 10);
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
    /// Verifies that a block that ends with a <c>try</c> stays the block it is in front of disabled text, and that the body of an
    /// <c>if</c> that no other statement owns is braced in front of an uncompiled <c>else</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void WrittenBlockStaysAndTheBodyOfASingleIfIsBracedInFrontOfDisabledText()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int n)
                                 {
                                     while (a)
                                     {
                                         try
                                         {
                                             M(a, b, 7);
                                         }
                                         finally
                                         {
                                             M(a, b, 8);
                                         }
                                     }
                             #if X
                                     M(b, a, 9);
                             #endif

                                     if (b)
                                         M(a, b, 10);
                             #if X
                                     else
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
                                        while (a)
                                        {
                                            try
                                            {
                                                M(a, b, 7);
                                            }
                                            finally
                                            {
                                                M(a, b, 8);
                                            }
                                        }
                                #if X
                                        M(b, a, 9);
                                #endif

                                        if (b)
                                        {
                                            M(a, b, 10);
                                        }
                                #if X
                                        else
                                            M(b, a, 11);
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a body that ends in an <c>if</c> or a <c>try</c> is braced in front of a <c>#pragma</c>, in front of a group
    /// whose one branch is compiled, and in front of disabled text that only follows another statement
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyThatEndsInAnIfOrATryIsBracedWithoutDisabledTextBehindIt()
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
                                     M(a, b, 2);
                             #pragma warning restore CS0618

                                     while (a)
                                         try
                                         {
                                             M(a, b, 3);
                                         }
                                         finally
                                         {
                                             M(a, b, 4);
                                         }
                             #if !X
                                     M(a, b, 5);
                             #endif

                                     while (a)
                                         if (b)
                                             M(a, b, 6);

                                     M(a, b, 7);
                             #if X
                                     M(b, a, 8);
                             #endif

                                     while (a)
                                         if (b)
                                             M(a, b, 9);
                             #if !X
                                     M(a, b, 10);
                             #endif
                                     M(a, b, 11);
                             #if X
                                     M(b, a, 12);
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
                                            if (b)
                                            {
                                                M(a, b, 1);
                                            }
                                        }
                                #pragma warning disable CS0618

                                        M(a, b, 2);
                                #pragma warning restore CS0618

                                        while (a)
                                        {
                                            try
                                            {
                                                M(a, b, 3);
                                            }
                                            finally
                                            {
                                                M(a, b, 4);
                                            }
                                        }
                                #if !X

                                        M(a, b, 5);
                                #endif

                                        while (a)
                                        {
                                            if (b)
                                            {
                                                M(a, b, 6);
                                            }
                                        }

                                        M(a, b, 7);
                                #if X
                                        M(b, a, 8);
                                #endif

                                        while (a)
                                        {
                                            if (b)
                                            {
                                                M(a, b, 9);
                                            }
                                        }
                                #if !X

                                        M(a, b, 10);
                                #endif
                                        M(a, b, 11);
                                #if X
                                        M(b, a, 12);
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-STRUCT-003 example of a group whose compiled branch stands right behind the body: disabled text in its other
    /// branch keeps the body unbraced, and a group without disabled text does not
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void GroupWhoseCompiledBranchStandsBehindTheBodyCountsByItsOtherBranch()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b)
                                 {
                                     while (a)
                                         if (b)
                                             b = false;
                             #if !X
                                     a = b;
                             #else
                                         else
                                             a = b;
                             #endif

                                     while (a)
                                         if (b)
                                             b = false;
                             #if !X
                                     a = b;
                             #endif
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        while (a)
                                            if (b)
                                            {
                                                b = false;
                                            }
                                #if !X

                                        a = b;
                                #else
                                            else
                                                a = b;
                                #endif

                                        while (a)
                                        {
                                            if (b)
                                            {
                                                b = false;
                                            }
                                        }
                                #if !X

                                        a = b;
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that disabled text counts in a further group when only a conditional group that starts behind the body stands between
    /// the two, and in a group nested in a compiled branch behind the body
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void DisabledTextOfAFurtherGroupBehindTheBodyKeepsTheBodyUnbraced()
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
                             #endif
                             #if Y
                                     M(b, a, 3);
                             #endif

                                     while (a)
                                         if (b)
                                             M(a, b, 4);
                             #if !X
                                     M(a, b, 5);
                             #if Y
                                     M(b, a, 6);
                             #endif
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
                                #if !X

                                        M(a, b, 2);
                                #endif
                                #if Y
                                        M(b, a, 3);
                                #endif

                                        while (a)
                                            if (b)
                                            {
                                                M(a, b, 4);
                                            }
                                #if !X

                                        M(a, b, 5);
                                #if Y
                                        M(b, a, 6);
                                #endif
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-STRUCT-003 example of a body in one branch of a group whose <c>#if</c> stands in front of the statement that
    /// owns it: the other branch does not count, for a loop and for an <c>if</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyInOneBranchOfAGroupInFrontOfItsOwnerIsBraced()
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
                                     if (a)
                                         if (xs.Length > 1)
                                             M(a, xs);
                             #else
                                     M(a, xs);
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
                                        if (a)
                                        {
                                            if (xs.Length > 1)
                                            {
                                                M(a, xs);
                                            }
                                        }
                                #else
                                        M(a, xs);
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-STRUCT-003 example of a further group behind the <c>#endif</c> of the group that holds the body: its
    /// <c>#if</c> stands behind the body, so its disabled text counts
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void FurtherGroupBehindTheGroupThatHoldsTheBodyKeepsTheBodyUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, int[] xs)
                                 {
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
    /// Verifies that the later branch of a group whose <c>#if</c> stands in the header, in front of the body, does not count either,
    /// for a loop and for an <c>if</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyBehindAGroupThatStartsInTheHeaderIsBraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int n)
                                 {
                                     while (n > (1
                             #if !X
                                         + 1)) if (a) M(a, b, 1);
                             #else
                                         + 2)) M(b, a, 2);
                             #endif

                                     if (n > (3
                             #if !X
                                         + 1)) if (a) M(a, b, 3);
                             #else
                                         + 2)) M(b, a, 4);
                             #endif
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int n)
                                    {
                                        while (n > (1
                                #if !X
                                                    + 1))
                                        {
                                            if (a)
                                            {
                                                M(a, b, 1);
                                            }
                                        }
                                #else
                                            + 2)) M(b, a, 2);
                                #endif

                                        if (n > (3
                                #if !X
                                                 + 1))
                                        {
                                            if (a)
                                            {
                                                M(a, b, 3);
                                            }
                                        }
                                #else
                                            + 2)) M(b, a, 4);
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that disabled text in front of the end of the file counts behind the body of a top-level statement
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void BodyOfATopLevelStatementStaysUnbracedInFrontOfDisabledTextAtTheEndOfTheFile()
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
    /// Verifies the FMT-STRUCT-003 example of disabled text with a <c>;</c> inside a body, outside any braces inside it: the body of
    /// a loop and of an <c>if</c> stays unbraced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void DisabledTextWithASemicolonInsideABodyKeepsItUnbraced()
    {
        // Arrange
        const string input = """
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

                                     if (a)
                                         lock (this)
                             #if X
                                             M(a, 1);
                             #endif
                                             M(a, 2);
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

                                        if (a)
                                            lock (this)
                                #if X
                                                M(a, 1);
                                #endif
                                                M(a, 2);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-STRUCT-003 example of a branch between the parts of a <c>try</c>: the body that is the <c>try</c> stays
    /// unbraced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void UncompiledCatchBetweenThePartsOfATryKeepsTheBodyUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, int b)
                                 {
                                     while (a)
                                         try
                                         {
                                             M(a, 1);
                                         }
                             #if X
                                         catch (System.IO.IOException)
                                         {
                                             M(a, 2);
                                         }
                             #endif
                                         finally
                                         {
                                             M(a, 3);
                                         }
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input, null);
    }

    /// <summary>
    /// Verifies the FMT-STRUCT-003 example of an uncompiled empty block inside a body: its <c>}</c> keeps the body unbraced without a
    /// <c>;</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void DisabledTextWithAClosingBraceInsideABodyKeepsItUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, int b)
                                 {
                                     while (a)
                                         lock (this)
                             #if X
                                         {
                                         }
                             #endif
                                         M(a, 1);

                                     if (a)
                                         lock (this)
                             #if X
                                         {
                                         }
                             #endif
                                         M(a, 2);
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
                                            {
                                            }
                                #endif
                                                M(a, 1);

                                        if (a)
                                            lock (this)
                                #if X
                                            {
                                            }
                                #endif
                                                M(a, 2);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-STRUCT-003 example of a <c>}</c> that ends no statement: an uncompiled initializer in an argument keeps the
    /// body unbraced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void DisabledInitializerInAnArgumentKeepsTheBodyUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] v, bool a = true)
                                 {
                                     while (a)
                                         M(
                             #if X
                                           new[] { 1 }
                             #else
                                           v
                             #endif
                                           );

                                     if (a)
                                         M(
                             #if X
                                           new[] { 1 }
                             #else
                                           v
                             #endif
                                           );
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input, null);
    }

    /// <summary>
    /// Verifies the FMT-STRUCT-003 example of the other side: disabled text with neither a <c>;</c> nor a <c>}</c>, and disabled text
    /// inside the braces of a block inside the body
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void DisabledTextWithoutEitherCharacterOrInsideABlockOfTheBodyDoesNotBlockBracing()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, int b)
                                 {
                                     while (a)
                                         M(a,
                             #if X
                                           1
                             #else
                                           0
                             #endif
                                           );

                                     while (a)
                                         lock (this)
                                         {
                             #if X
                                             M(a, 1);
                             #endif
                                             M(a, 2);
                                         }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                        while (a)
                                        {
                                            M(a,
                                #if X
                                              1
                                #else
                                              0
                                #endif
                                              );
                                        }

                                        while (a)
                                        {
                                            lock (this)
                                            {
                                #if X
                                                M(a, 1);
                                #endif
                                                M(a, 2);
                                            }
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that disabled text with a <c>;</c> or a <c>}</c> inside the body of an <c>else</c> and of a <c>do</c> keeps it
    /// unbraced as well, also when the disabled text is the <c>else</c> in front of an <c>else</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void DisabledTextInsideTheBodyOfAnElseAndOfADoKeepsItUnbraced()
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
                                         lock (this)
                             #if X
                                             M(b, a, 2);
                             #endif
                                             M(a, b, 3);

                                     do
                                         Equals(
                             #if X
                                                new[] { 4 }
                             #else
                                                n
                             #endif
                                                );
                                     while (a);

                                     while (a)
                                         if (b)
                                             M(a, b, 5);
                             #if X
                                         else if (a)
                                             M(b, a, 6);
                             #endif
                                         else
                                             M(a, b, 7);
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
                                            lock (this)
                                #if X
                                                M(b, a, 2);
                                #endif
                                                M(a, b, 3);

                                        do
                                            Equals(
                                #if X
                                                   new[] { 4 }
                                #else
                                                   n
                                #endif
                                                   );
                                        while (a);

                                        while (a)
                                            if (b)
                                            {
                                                M(a, b, 5);
                                            }
                                #if X
                                            else if (a)
                                                M(b, a, 6);
                                #endif
                                            else
                                            {
                                                M(a, b, 7);
                                            }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the <c>;</c> and the <c>}</c> are read as characters: one in a comment or in a literal of the disabled text
    /// keeps the body unbraced, and one in the compiled branch of the group does not
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void CharacterInACommentOrALiteralOfTheDisabledTextCounts()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, int n)
                                 {
                                     while (a)
                                         M(a,
                             #if X
                                           1 // one;
                             #else
                                           2
                             #endif
                                           );

                                     if (a)
                                         M(a,
                             #if X
                                           '}'
                             #else
                                           3
                             #endif
                                           );

                                     while (a)
                                         M(a,
                             #if !X
                                           ';' // }
                             #else
                                           4
                             #endif
                                           );
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, int n)
                                    {
                                        while (a)
                                            M(a,
                                #if X
                                              1 // one;
                                #else
                                              2
                                #endif
                                              );

                                        if (a)
                                            M(a,
                                #if X
                                              '}'
                                #else
                                              3
                                #endif
                                              );

                                        while (a)
                                        {
                                            M(a,
                                #if !X
                                              ';' // }
                                #else
                                              4
                                #endif
                                              );
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that disabled text with a <c>;</c> or a <c>}</c> does not block bracing inside the braces of a <c>switch</c>
    /// statement, a lambda, an initializer, and the block of a <c>try</c>, for a loop and for an <c>if</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void DisabledTextInsideAnyPairOfBracesInsideABodyDoesNotBlockBracing()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b, int n)
                                 {
                                     while (a)
                                         switch (n)
                                         {
                             #if X
                                             case 1:
                                                 M(b, a, 1);
                                                 break;
                             #endif
                                             default:
                                                 break;
                                         }

                                     if (a)
                                         System.Array.ForEach(new int[1],
                                                              i =>
                                                              {
                             #if X
                                                                  M(b, a, 2);
                             #endif
                                                                  M(a, b, i);
                                                              });

                                     while (a)
                                         System.Array.Reverse(new[]
                                                              {
                             #if X
                                                                  new[] { 3 },
                             #endif
                                                                  new[] { 4 }
                                                              });

                                     if (a)
                                         try
                                         {
                             #if X
                                             M(b, a, 5);
                             #endif
                                             M(a, b, 6);
                                         }
                                         finally
                                         {
                                             M(a, b, 7);
                                         }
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
                                            switch (n)
                                            {
                                #if X
                                                case 1:
                                                    M(b, a, 1);
                                                    break;
                                #endif
                                                default:
                                                    break;
                                            }
                                        }

                                        if (a)
                                        {
                                            System.Array.ForEach(new int[1],
                                                                 i =>
                                                                 {
                                #if X
                                                                     M(b, a, 2);
                                #endif
                                                                     M(a, b, i);
                                                                 });
                                        }

                                        while (a)
                                        {
                                            System.Array.Reverse(new[]
                                                                 {
                                #if X
                                                                     new[] { 3 },
                                #endif
                                                                     new[] { 4 }
                                                                 });
                                        }

                                        if (a)
                                        {
                                            try
                                            {
                                #if X
                                                M(b, a, 5);
                                #endif
                                                M(a, b, 6);
                                            }
                                            finally
                                            {
                                                M(a, b, 7);
                                            }
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that each body is decided on its own: disabled text in the header of an inner statement keeps the bodies around that
    /// statement unbraced, and its own body, which does not hold the disabled text, is braced; a comment behind the outer header
    /// stays there
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void EachBodyIsDecidedByTheDisabledTextInsideIt()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] v, bool a = true)
                                 {
                                     while (a) // outer
                                         if (a)
                                             while (Equals(
                             #if X
                                                           new[] { 1 }
                             #else
                                                           v
                             #endif
                                                           ))
                                                 M(v, a);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int[] v, bool a = true)
                                    {
                                        while (a) // outer
                                            if (a)
                                                while (Equals(
                                #if X
                                                              new[] { 1 }
                                #else
                                                              v
                                #endif
                                                              ))
                                                {
                                                    M(v, a);
                                                }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}
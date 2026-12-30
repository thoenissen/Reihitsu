using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Structural;

/// <summary>
/// Tests that the unbraced body of a <c>while</c>, <c>for</c>, <c>foreach</c>, <c>using</c>, <c>lock</c>, <c>fixed</c>, or <c>do</c>
/// statement gets braces, that the comments around it keep their place, and which directives keep it unbraced
/// </summary>
[TestClass]
public class EmbeddedStatementBraceTests : FormatterTestsBase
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
    /// Verifies the FMT-STRUCT-001 example of the other statements: the body of each loop, <c>lock</c>, <c>using</c>, and
    /// <c>fixed</c> is braced, also without a space behind the header, and a nested <c>using</c> or <c>fixed</c> is a body like
    /// any other
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-001")]
    public void BodyOfEachStatementIsBraced()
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
                                        {
                                            x = false;
                                        }

                                        foreach (var c in s)
                                        {
                                            x = false;
                                        }

                                        lock (this)
                                        {
                                            x = false;
                                        }

                                        using (var m = new MemoryStream())
                                        {
                                            using (var n = new MemoryStream())
                                            {
                                            }
                                        }

                                        fixed (int* p = xs)
                                        {
                                            fixed (int* q = xs)
                                            {
                                            }
                                        }

                                        for (;;)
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
    /// Verifies the FMT-STRUCT-001 example of a body that is an <c>if</c> with its <c>else if</c>, another loop, or an empty
    /// statement, and of the body of a <c>do</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-001")]
    public void BodyThatIsAnIfALoopOrAnEmptyStatementIsBraced()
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
                                     do x = false; while (x);
                                     do ; while (x);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, bool x, bool y, string s)
                                    {
                                        while (b)
                                        {
                                            if (x)
                                            {
                                            }
                                            else if (y)
                                            {
                                                M(a, b, x, y, s);
                                            }
                                        }

                                        while (a)
                                        {
                                            while (b)
                                            {
                                                x = false;
                                            }
                                        }

                                        while (a)
                                        {
                                            ;
                                        }

                                        do
                                        {
                                            x = false;
                                        }
                                        while (x);

                                        do
                                        {
                                            ;
                                        }
                                        while (x);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-STRUCT-001 example of a loop that is the body of an <c>else</c> and of an <c>if</c> with an <c>else</c>
    /// that is the body of a loop
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-001")]
    public void LoopInAnElseAndIfWithAnElseInALoopAreBraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b)
                                 {
                                     if (a) b = a; else while (b) b = false;
                                     while (a) if (b) b = false; else a = false;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        if (a)
                                        {
                                            b = a;
                                        }
                                        else
                                        {
                                            while (b)
                                            {
                                                b = false;
                                            }
                                        }

                                        while (a)
                                        {
                                            if (b)
                                            {
                                                b = false;
                                            }
                                            else
                                            {
                                                a = false;
                                            }
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-STRUCT-001 example of labels: the body of a loop behind a label is braced, while the empty statement
    /// behind a label is the statement of the label, not a body, and stays
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-001")]
    public void BodyOfALoopBehindALabelIsBraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a)
                                 {
                                 W: while (a) a = false;
                                 D: do a = false; while (a);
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
                                        {
                                            a = false;
                                        }

                                        D: do
                                        {
                                            a = false;
                                        }
                                        while (a);
                                        end: ;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the owners beyond the examples, a deconstructing <c>foreach</c>, <c>await foreach</c>, <c>await using</c>, and a
    /// <c>using</c> and a <c>fixed</c> with an expression statement as body, and owners nested in an owner of the same kind
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-001")]
    public void BodyOfEveryOwnerKindAndOfNestedOwnersIsBraced()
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
                                        {
                                            x = false;
                                        }

                                        await foreach (var y in ys)
                                        {
                                            x = false;
                                        }

                                        await using (d)
                                        {
                                            x = false;
                                        }

                                        using (s)
                                        {
                                            x = false;
                                        }

                                        for (var i = 0; i < 3; i++)
                                        {
                                            for (var j = 0; j < 3; j++)
                                            {
                                                x = i == j;
                                            }
                                        }

                                        do
                                        {
                                            do
                                            {
                                                x = false;
                                            }
                                            while (a);
                                        }
                                        while (x);

                                        lock (o)
                                        {
                                            lock (s)
                                            {
                                                x = false;
                                            }
                                        }
                                    }

                                    unsafe void N(bool x, int[] zs)
                                    {
                                        fixed (int* p = zs)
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
    /// Verifies that a body that is no block but holds one, such as a braced loop, a <c>checked</c>, <c>unchecked</c>,
    /// <c>unsafe</c>, <c>try</c>, or <c>switch</c> statement, is braced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-001")]
    public void BodyThatTakesABlockItselfIsBraced()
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
                                        {
                                            while (a)
                                            {
                                                a = false;
                                            }
                                        }
                                        while (x);

                                        while (a)
                                        {
                                            checked
                                            {
                                                x = false;
                                            }
                                        }

                                        while (a)
                                        {
                                            unchecked
                                            {
                                                x = false;
                                            }
                                        }

                                        while (a)
                                        {
                                            try
                                            {
                                                x = false;
                                            }
                                            finally
                                            {
                                                a = false;
                                            }
                                        }

                                        while (a)
                                        {
                                            switch (o)
                                            {
                                                case 1:
                                                    x = false;
                                                    break;
                                            }
                                        }
                                    }

                                    unsafe void N(bool x)
                                    {
                                        while (x)
                                        {
                                            unsafe
                                            {
                                                x = false;
                                            }
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an empty statement as the body of a <c>for</c>, a <c>do</c>, a <c>foreach</c>, and a <c>lock</c> gets braces
    /// and keeps its <c>;</c>, on the line of the header and on a line of its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-001")]
    public void EmptyStatementAsABodyIsBracedAndKeepsItsSemicolon()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool x, int[] xs, object o)
                                 {
                                     for (; a;) ;
                                     do ; while (x);
                                     foreach (var y in xs)
                                         ;
                                     lock (o)
                                         ;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool x, int[] xs, object o)
                                    {
                                        for (; a;)
                                        {
                                            ;
                                        }

                                        do
                                        {
                                            ;
                                        }
                                        while (x);

                                        foreach (var y in xs)
                                        {
                                            ;
                                        }

                                        lock (o)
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
    /// Verifies that a body that spans several lines is braced as a whole, its wrapped arguments aligned under the first argument
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-001")]
    public void BodyThatSpansLinesIsBraced()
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
                                        {
                                            M(a,
                                              b,
                                              x);
                                        }

                                        do
                                        {
                                            M(a,
                                              b,
                                              x);
                                        }
                                        while (x);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the line the body stands on does not matter: a body behind a header that spans lines, a body below its
    /// header, and the body of a <c>do</c> whose <c>while</c> starts its own line are braced, and a body that is a block already
    /// stays that block
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-001")]
    public void BodyBelowItsHeaderIsBracedAndAWrittenBlockStays()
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
                                     while (a > 2) { a--; }
                                     do a++;
                                     while (a < 4);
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
                                        {
                                            a--;
                                        }

                                        while (a > 1)
                                        {
                                            a--;
                                        }

                                        while (a > 2)
                                        {
                                            a--;
                                        }

                                        do
                                        {
                                            a++;
                                        }
                                        while (a < 4);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the statement behind the new closing brace gets the blank line it gets behind every closing brace, while
    /// none is put behind the <c>while</c> of a <c>do</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-001")]
    public void StatementBehindTheBracesOfALoopIsSeparatedByABlankLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b)
                                 {
                                     while (b) b = false;
                                     a = b;
                                     do b = false; while (b);
                                     a = b;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        while (b)
                                        {
                                            b = false;
                                        }

                                        a = b;

                                        do
                                        {
                                            b = false;
                                        }
                                        while (b);
                                        a = b;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that behind several labels on one line, and behind a label in front of a nested <c>using</c>, the inserted braces
    /// stand under the first label
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-001")]
    public void BodyBehindSeveralLabelsAndANestedUsingBehindALabelAreBraced()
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
                                        {
                                            a = false;
                                        }

                                        L: using (var m = new MemoryStream())
                                        {
                                            using (var n = new MemoryStream())
                                            {
                                            }
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the body of a loop in the block of a lambda and of an anonymous method
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-001")]
    public void BodyInALambdaAndAnAnonymousMethodBlockIsBraced()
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
                                                       {
                                                           a = false;
                                                       }
                                                   });

                                        Action f = delegate
                                                   {
                                                       while (a)
                                                       {
                                                           a = false;
                                                       }
                                                   };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the bodies of loops that are top-level statements
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-001")]
    public void BodyOfATopLevelStatementIsBraced()
    {
        // Arrange
        const string input = """
                             while (x) x = false;
                             do x = false; while (x);
                             """;
        const string expected = """
                                while (x)
                                {
                                    x = false;
                                }
                                do
                                {
                                    x = false;
                                }
                                while (x);
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the body of a loop in a lambda block inside a non-verbatim interpolation, which may hold line breaks from C#
    /// 11 on, is braced on lines of its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-001")]
    public void BodyInALambdaBlockInsideAnInterpolationIsBracedFromCSharp11()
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
                                                          {
                                                              a = false;
                                                          }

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
    /// Verifies the FMT-SWITCH-003 example of a loop on one line: the braces around its body make the section multi-line, so
    /// every section of the switch is braced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-001")]
    [Requirement("FMT-SWITCH-003")]
    public void LoopInASwitchSectionBracesTheSwitch()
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
                                                    {
                                                        a = false;
                                                    }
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
    /// Verifies the FMT-STRUCT-002 example of a <c>foreach</c> and a <c>do</c>: the comment behind the header stays there, the
    /// comments above and behind the body go into the block, and the comment above the <c>while</c> stays above it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-002")]
    public void CommentsOfAForeachAndADoBodyStayWithTheirStatements()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] xs, bool a)
                                 {
                                     foreach (var x in xs) // head
                                         // leading
                                         M(xs, a); // trailing
                                     do
                                         M(xs, a); /* block */
                                     // footer
                                     while (a);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int[] xs, bool a)
                                    {
                                        foreach (var x in xs) // head
                                        {
                                            // leading
                                            M(xs, a); // trailing
                                        }

                                        do
                                        {
                                            M(xs, a); /* block */
                                        }

                                        // footer
                                        while (a);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-STRUCT-002 example of a <c>/** */</c> comment behind the body of a <c>do</c>, which stays behind the
    /// body, with documentation comments parsed and not parsed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-002")]
    public void DocumentationCommentBehindTheBodyOfADoStaysBehindTheBody()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a)
                                 {
                                     do a = false; /** d */ while (a);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a)
                                    {
                                        do
                                        {
                                            a = false; /** d */
                                        }
                                        while (a);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
        AssertRuleResult(input, expected, _documentationModeNone);
    }

    /// <summary>
    /// Verifies that a <c>/* */</c>, a <c>/** */</c>, a <c>//</c>, and a <c>///</c> comment behind a header and a comment behind
    /// <c>do</c> stay there, with the inserted brace on the line below
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-002")]
    [Requirement("FMT-BREAK-036")]
    public void CommentBehindAHeaderStaysBehindTheHeader()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool x)
                                 {
                                     while (a) /* b */ x = false;
                                     while (a) /** d */ x = false;
                                     while (a) // c
                                     x = false;
                                     while (a) /// e
                                     x = false;
                                     do // f
                                     x = false; while (a);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool x)
                                    {
                                        while (a) /* b */
                                        {
                                            x = false;
                                        }

                                        while (a) /** d */
                                        {
                                            x = false;
                                        }

                                        while (a) // c
                                        {
                                            x = false;
                                        }

                                        while (a) /// e
                                        {
                                            x = false;
                                        }

                                        do // f
                                        {
                                            x = false;
                                        }
                                        while (a);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Characterizes the documentation mode <c>None</c>, which no known caller passes: a <c>/** */</c> comment behind a header is
    /// a comment like any other and stays there
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-002")]
    public void DocumentationCommentBehindAHeaderStaysThereWhenNotParsed()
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
                                        {
                                            x = false;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, _documentationModeNone);
    }

    /// <summary>
    /// Verifies that the comments between a header and its body go into the block: two on lines of their own keep the blank line
    /// between them and lose the one above them, a <c>/* */</c> comment on a line of its own keeps that line, and one on the line
    /// of the body stays there
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-002")]
    public void CommentsAboveABodyMoveIntoTheBlock()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] xs, bool a)
                                 {
                                     while (a)

                                         // first

                                         // second
                                         a = false;
                                     foreach (var x in xs)
                                         /* above */
                                         a = false;
                                     do
                                         /* on the line */ a = false; while (a);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int[] xs, bool a)
                                    {
                                        while (a)
                                        {
                                            // first

                                            // second
                                            a = false;
                                        }

                                        foreach (var x in xs)
                                        {
                                            /* above */
                                            a = false;
                                        }

                                        do
                                        {
                                            /* on the line */ a = false;
                                        }
                                        while (a);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>//</c>, a <c>///</c>, and a <c>/** */</c> comment behind a body stay on its line inside the block, in
    /// front of the next statement and in front of the <c>while</c> of a <c>do</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-002")]
    public void CommentBehindABodyStaysBehindTheBody()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool x)
                                 {
                                     while (a) x = false; // c
                                     while (a) x = false; /// d
                                     while (a) x = false; /** e */ x = a;
                                     do x = false; // f
                                     while (a);
                                     do x = false; /// g
                                     while (a);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool x)
                                    {
                                        while (a)
                                        {
                                            x = false; // c
                                        }

                                        while (a)
                                        {
                                            x = false; /// d
                                        }

                                        while (a)
                                        {
                                            x = false; /** e */
                                        }

                                        x = a;

                                        do
                                        {
                                            x = false; // f
                                        }
                                        while (a);

                                        do
                                        {
                                            x = false; /// g
                                        }
                                        while (a);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment on the line of the <c>while</c> of a <c>do</c> and two comments above it stay in front of the
    /// <c>while</c>, outside the block
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-002")]
    public void CommentAboveTheWhileOfADoStaysOutsideTheBlock()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool x)
                                 {
                                     do
                                         x = false;
                                     /* c */ while (a);
                                     do
                                         x = false;

                                     // first
                                     // second
                                     while (a);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool x)
                                    {
                                        do
                                        {
                                            x = false;
                                        }
                                        /* c */ while (a);

                                        do
                                        {
                                            x = false;
                                        }

                                        // first
                                        // second
                                        while (a);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies inserted braces of loops and <c>if</c> statements that nest in each other in front of an <c>else</c>, a comment,
    /// the <c>while</c> of a <c>do</c>, and the closing brace of the method
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-001")]
    [Requirement("FMT-STRUCT-026")]
    public void NestedInsertedBracesOfDifferentKindsAreLaidOut()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b)
                                 {
                                     if (a)
                                         while (b)
                                             b = false;
                                     else
                                         for (;;)
                                             if (b)
                                                 b = false;
                                     // about the do
                                     do
                                         if (a)
                                             while (b)
                                                 b = false;
                                     while (a);
                                     while (a)
                                         foreach (var c in "s")
                                             lock (this)
                                                 b = false;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        if (a)
                                        {
                                            while (b)
                                            {
                                                b = false;
                                            }
                                        }
                                        else
                                        {
                                            for (;;)
                                            {
                                                if (b)
                                                {
                                                    b = false;
                                                }
                                            }
                                        }

                                        // about the do
                                        do
                                        {
                                            if (a)
                                            {
                                                while (b)
                                                {
                                                    b = false;
                                                }
                                            }
                                        }
                                        while (a);

                                        while (a)
                                        {
                                            foreach (var c in "s")
                                            {
                                                lock (this)
                                                {
                                                    b = false;
                                                }
                                            }
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies nested inserted braces at the end of the file, with a comment behind the body of the inner <c>do</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-001")]
    [Requirement("FMT-STRUCT-026")]
    public void NestedInsertedBracesAtTheEndOfTheFileAreLaidOut()
    {
        // Arrange
        const string input = """
                             while (a)
                                 do
                                     b = false; // c
                                 while (b);
                             """;
        const string expected = """
                                while (a)
                                {
                                    do
                                    {
                                        b = false; // c
                                    }
                                    while (b);
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a directive behind a body does not block bracing and stays behind the inserted closing brace: a
    /// <c>#pragma</c> in front of the <c>while</c> of a <c>do</c>, and an <c>#if</c> behind two nested bodies
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    [Requirement("FMT-STRUCT-026")]
    public void DirectiveBehindABodyStaysBehindTheInsertedBrace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool x)
                                 {
                                     do x = false;
                             #pragma warning disable CS0168
                                     while (a);
                             #pragma warning restore CS0168
                                     while (a) while (x) x = false;
                             #if DEBUG
                                     x = true;
                             #endif
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool x)
                                    {
                                        do
                                        {
                                            x = false;
                                        }
                                #pragma warning disable CS0168
                                        while (a);
                                #pragma warning restore CS0168
                                        while (a)
                                        {
                                            while (x)
                                            {
                                                x = false;
                                            }
                                        }
                                #if DEBUG
                                        x = true;
                                #endif
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-STRUCT-003 example of loops: a directive in front of the body and a conditional group that ends behind it
    /// keep the body unbraced, and a directive behind the body of a <c>do</c> and a group wholly inside a body do not
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void LoopBodiesNextToDirectivesAreBracedOnlyWhereTheGroupAllowsIt()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, int b)
                                 {
                                     while (a)
                             #pragma warning disable CS0618
                                         a = b > 2;
                             #pragma warning restore CS0618

                                     while (a)
                                         M(a,
                             #if !X
                                           b);
                             #else
                                           0);
                             #endif

                                     do
                                         a = b > 5;
                             #pragma warning disable CS0618
                                     while (a);
                             #pragma warning restore CS0618

                                     while (a)
                                         M(a,
                             #if !X
                                           b
                             #else
                                           0
                             #endif
                                           );
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                        while (a)
                                #pragma warning disable CS0618
                                            a = b > 2;
                                #pragma warning restore CS0618

                                        while (a)
                                            M(a,
                                #if !X
                                              b);
                                #else
                                              0);
                                #endif

                                        do
                                        {
                                            a = b > 5;
                                        }
                                #pragma warning disable CS0618
                                        while (a);
                                #pragma warning restore CS0618

                                        while (a)
                                        {
                                            M(a,
                                #if !X
                                              b
                                #else
                                              0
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
    /// Verifies the FMT-STRUCT-003 example of a conditional group that starts in the header: the body in which it ends is not
    /// braced, and the body behind a group that ends in the header is
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void LoopBodyInWhichAGroupOfTheHeaderEndsIsNotBraced()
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
    /// Verifies the sentence of FMT-STRUCT-003 on an <c>if</c> with the header of that example: its body stays unbraced as well
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void IfBodyInWhichAGroupOfTheConditionEndsIsNotBraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, int b)
                                 {
                                     if (b > (1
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
                                        if (b > (1
                                #if !X
                                                 + 1)) M(a,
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
    /// Verifies that each body is decided on its own: the inner of two nested bodies stands behind a <c>#pragma</c> and stays
    /// unbraced, the outer one is braced, and the inserted closing brace stands in front of the <c>#pragma</c> behind the body
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    [Requirement("FMT-STRUCT-026")]
    public void InnerBodyBehindADirectiveStaysUnbracedInsideABracedOne()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b)
                                 {
                                     while (a)
                                         while (b)
                             #pragma warning disable CS0168
                                             b = false;
                             #pragma warning restore CS0168
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        while (a)
                                        {
                                            while (b)
                                #pragma warning disable CS0168
                                                b = false;
                                        }
                                #pragma warning restore CS0168
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the <c>#endif</c> of a group that starts in front of the statement or in its header and ends in front of the
    /// body keeps the body unbraced, and so does a <c>#pragma</c> between a comment behind the header and a comment above the
    /// body
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    public void GroupThatEndsBetweenTheHeaderAndTheBodyKeepsTheBodyUnbraced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, bool b)
                                 {
                             #if !X
                                     while (a)
                             #endif
                                     b = false;

                                     while (a
                             #if !X
                                         && b)
                             #else
                                         && !b)
                             #endif
                                     b = false;

                                     while (a) // head
                             #pragma warning disable CS0168
                                     // above
                                     b = false;
                             #pragma warning restore CS0168
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                #if !X
                                        while (a)
                                #endif
                                            b = false;

                                        while (a
                                #if !X
                                               && b)
                                #else
                                            && !b)
                                #endif
                                            b = false;

                                        while (a) // head
                                #pragma warning disable CS0168
                                            // above
                                            b = false;
                                #pragma warning restore CS0168
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional group around the <c>do</c> and its body, whose directives stand in front of the <c>do</c> and
    /// behind the body, does not block bracing: both braces stand in the active branch
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-003")]
    [Requirement("FMT-STRUCT-026")]
    public void GroupThatHoldsTheHeadOfADoDoesNotBlockItsBraces()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(bool a, int b)
                                 {
                             #if !X
                                     do M(a, b);
                             #else
                                     do M(!a, b);
                             #endif
                                     while (a);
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
                                        {
                                            M(a, b);
                                        }
                                #else
                                        do M(!a, b);
                                #endif
                                        while (a);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}
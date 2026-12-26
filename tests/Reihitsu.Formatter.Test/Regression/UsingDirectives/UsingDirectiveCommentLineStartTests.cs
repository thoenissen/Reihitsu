using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.UsingDirectives;

/// <summary>
/// Full-pipeline tests for a comment that starts its line in front of a using directive which sorting moves to the top of its block, behind
/// text that does not end its line
/// </summary>
[TestClass]
public class UsingDirectiveCommentLineStartTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies that a comment of every kind still starts its line behind the opening brace of a namespace
    /// </summary>
    /// <param name="comment">Comment above the directive that moves to the top</param>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    [Requirement("FMT-USING-008")]
    [DataRow("// v")]
    [DataRow("/* v */")]
    [DataRow("/// v")]
    [DataRow("/** v */")]
    public void CommentStartsItsLineBehindAnOpeningBrace(string comment)
    {
        var input = $$"""
                      namespace N
                      { using Microsoft.Win32;
                          {{comment}}
                          using System;

                          class C
                          {
                              int x;
                          }
                      }
                      """;
        var expected = $$"""
                         namespace N
                         {
                             {{comment}}
                             using System;

                             using Microsoft.Win32;

                             class C
                             {
                                 int x;
                             }
                         }
                         """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment of every kind starts its line behind the <c>;</c> of a file-scoped namespace
    /// </summary>
    /// <param name="comment">Comment above the directive that moves to the top</param>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    [DataRow("// v")]
    [DataRow("/* v */")]
    [DataRow("/// v")]
    [DataRow("/** v */")]
    public void CommentStartsItsLineBehindAFileScopedNamespace(string comment)
    {
        var input = $$"""
                      namespace N; using Microsoft.Win32;
                      {{comment}}
                      using System;

                      class C
                      {
                          int x;
                      }
                      """;
        var expected = $$"""
                         namespace N;

                         {{comment}}
                         using System;

                         using Microsoft.Win32;

                         class C
                         {
                             int x;
                         }
                         """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment of every kind starts its line behind the <c>;</c> of an extern alias directive
    /// </summary>
    /// <param name="comment">Comment above the directive that moves to the top</param>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    [DataRow("// v")]
    [DataRow("/* v */")]
    [DataRow("/// v")]
    [DataRow("/** v */")]
    public void CommentStartsItsLineBehindAnExternAlias(string comment)
    {
        var input = $$"""
                      extern alias X; using Microsoft.Win32;
                      {{comment}}
                      using System;

                      class C
                      {
                          int x;
                      }
                      """;
        var expected = $$"""
                         extern alias X;

                         {{comment}}
                         using System;

                         using Microsoft.Win32;

                         class C
                         {
                             int x;
                         }
                         """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the same behind an extern alias directive that shares the line of a namespace's opening brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    public void CommentStartsItsLineBehindAnExternAliasInsideANamespace()
    {
        const string input = """
                             namespace N
                             { extern alias X; using Microsoft.Win32;
                                 /// v
                                 using System;

                                 class C
                                 {
                                     int x;
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    extern alias X;

                                    /// v
                                    using System;

                                    using Microsoft.Win32;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment of every kind starts its line behind a header that ends on the line of the original first directive
    /// </summary>
    /// <param name="header">Header in front of the original first directive</param>
    /// <param name="comment">Comment above the directive that moves to the top</param>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    [Requirement("FMT-USING-009")]
    [DataRow("/* h */", "// v")]
    [DataRow("/* h */", "/* v */")]
    [DataRow("/* h */", "/// v")]
    [DataRow("/* h */", "/** v */")]
    [DataRow("/** h */", "// v")]
    [DataRow("/** h */", "/// v")]
    [DataRow("/* h1\n   h2 */", "// v")]
    [DataRow("// Header\n/* h */", "// v")]
    public void CommentStartsItsLineBehindAHeaderOnTheLineOfTheFirstDirective(string header, string comment)
    {
        var input = $$"""
                      {{header}} using Microsoft.Win32;
                      {{comment}}
                      using System;

                      class C
                      {
                          int x;
                      }
                      """;
        var expected = $$"""
                         {{header}}
                         {{comment}}
                         using System;

                         using Microsoft.Win32;

                         class C
                         {
                             int x;
                         }
                         """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the same where a preprocessor directive stands above the header, so all of the trivia in front of the block stays at the top
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    [Requirement("FMT-USING-012")]
    public void CommentStartsItsLineBehindAHeaderBelowANullableDirective()
    {
        const string input = """
                             #nullable enable
                             /* h */ using Microsoft.Win32;
                             // v
                             using System;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                #nullable enable
                                /* h */
                                // v
                                using System;

                                using Microsoft.Win32;

                                class C
                                {
                                    int x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment of every kind starts its line behind a comment that trails a <c>;</c>, which stays on its line
    /// </summary>
    /// <param name="front">Code and comment in front of the original first directive</param>
    /// <param name="comment">Comment above the directive that moves to the top</param>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    [DataRow("namespace N; /* h */", "// v")]
    [DataRow("namespace N; /* h */", "/* v */")]
    [DataRow("namespace N; /* h */", "/// v")]
    [DataRow("namespace N; /* h */", "/** v */")]
    [DataRow("extern alias X; /* h */", "/// v")]
    [DataRow("extern alias X; /** h */", "/// v")]
    public void CommentStartsItsLineBehindACommentThatTrailsASemicolon(string front, string comment)
    {
        var input = $$"""
                      {{front}} using Microsoft.Win32;
                      {{comment}}
                      using System;

                      class C
                      {
                          int x;
                      }
                      """;
        var expected = $$"""
                         {{front}}

                         {{comment}}
                         using System;

                         using Microsoft.Win32;

                         class C
                         {
                             int x;
                         }
                         """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment of every kind starts its line behind a comment that trails an opening brace, which stays on its line, and that
    /// no blank line is written there, whether or not the source has one
    /// </summary>
    /// <param name="blankLines">Blank lines above the comment in the source</param>
    /// <param name="comment">Comment above the directive that moves to the top</param>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    [DataRow("", "// v")]
    [DataRow("", "/* v */")]
    [DataRow("", "/// v")]
    [DataRow("", "/** v */")]
    [DataRow("\n", "// v")]
    public void CommentStartsItsLineBehindACommentThatTrailsAnOpeningBrace(string blankLines, string comment)
    {
        var input = $$"""
                      namespace N
                      { /* h */ using Microsoft.Win32;
                      {{blankLines}}    {{comment}}
                          using System;

                          class C
                          {
                              int x;
                          }
                      }
                      """;
        var expected = $$"""
                         namespace N
                         { /* h */
                             {{comment}}
                             using System;

                             using Microsoft.Win32;

                             class C
                             {
                                 int x;
                             }
                         }
                         """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that one blank line stays above the comment behind a header on the line of the first directive, however many the source has
    /// </summary>
    /// <param name="blankLines">Blank lines above the comment in the source</param>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    [DataRow("\n")]
    [DataRow("\n\n")]
    [DataRow("    \n")]
    public void OneBlankLineStaysAboveTheCommentBehindAHeader(string blankLines)
    {
        var input = $$"""
                      /* h */ using Microsoft.Win32;
                      {{blankLines}}// v
                      using System;

                      class C
                      {
                          int x;
                      }
                      """;
        const string expected = """
                                /* h */

                                // v
                                using System;

                                using Microsoft.Win32;

                                class C
                                {
                                    int x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that no blank line is written directly below an opening brace, although the source has one above the comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    public void NoBlankLineStaysBelowAnOpeningBrace()
    {
        const string input = """
                             namespace N
                             { using Microsoft.Win32;

                                 // v
                                 using System;

                                 class C
                                 {
                                     int x;
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    // v
                                    using System;

                                    using Microsoft.Win32;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the blank line stays below a header on a line of its own, although an opening brace stands above that header
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    public void BlankLineStaysBelowAHeaderOnTheLineBelowAnOpeningBrace()
    {
        const string input = """
                             namespace N
                             {
                                 /* h */ using Microsoft.Win32;

                                 // v
                                 using System;

                                 class C
                                 {
                                     int x;
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    /* h */

                                    // v
                                    using System;

                                    using Microsoft.Win32;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment that ends on the directive's line starts its line behind an opening brace, with the directive behind it
    /// </summary>
    /// <param name="comment">Comment that ends on the line of the directive that moves to the top</param>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    [DataRow("/* v */")]
    [DataRow("/** v */")]
    [DataRow("/* v1\n       v2 */")]
    [DataRow("/** v1\n        v2 */")]
    public void CommentThatEndsOnTheDirectivesLineStartsItBehindAnOpeningBrace(string comment)
    {
        var input = $$"""
                      namespace N
                      { using Microsoft.Win32;
                          {{comment}} using System;

                          class C
                          {
                              int x;
                          }
                      }
                      """;
        var expected = $$"""
                         namespace N
                         {
                             {{comment}} using System;

                             using Microsoft.Win32;

                             class C
                             {
                                 int x;
                             }
                         }
                         """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the same behind a <c>;</c> and behind a header, where only a file-scoped namespace gets a blank line below it
    /// </summary>
    /// <param name="front">Text in front of the original first directive</param>
    /// <param name="separator">Blank line the formatter writes below that text</param>
    /// <param name="comment">Comment that ends on the line of the directive that moves to the top</param>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    [DataRow("namespace N;", "\n", "/* v */")]
    [DataRow("namespace N;", "\n", "/** v */")]
    [DataRow("namespace N;", "\n", "/** v1\n    v2 */")]
    [DataRow("extern alias X;", "", "/* v */")]
    [DataRow("extern alias X;", "", "/** v */")]
    [DataRow("extern alias X;", "", "/** v1\n    v2 */")]
    [DataRow("/* h */", "", "/* v */")]
    [DataRow("/* h */", "", "/** v */")]
    [DataRow("/* h */", "", "/* v1\n   v2 */")]
    [DataRow("/* h */", "", "/** v1\n    v2 */")]
    public void CommentThatEndsOnTheDirectivesLineStartsItBehindASemicolonOrAHeader(string front, string separator, string comment)
    {
        var input = $$"""
                      {{front}} using Microsoft.Win32;
                      {{comment}} using System;

                      class C
                      {
                          int x;
                      }
                      """;
        var expected = $$"""
                         {{front}}
                         {{separator}}{{comment}} using System;

                         using Microsoft.Win32;

                         class C
                         {
                             int x;
                         }
                         """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the author's blank line stays above a comment that ends on the directive's line
    /// </summary>
    /// <param name="front">Text in front of the original first directive</param>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    [DataRow("extern alias X;")]
    [DataRow("/* h */")]
    public void BlankLineStaysAboveACommentThatEndsOnTheDirectivesLine(string front)
    {
        var input = $$"""
                      {{front}} using Microsoft.Win32;

                      /* v */ using System;

                      class C
                      {
                          int x;
                      }
                      """;
        var expected = $$"""
                         {{front}}

                         /* v */ using System;

                         using Microsoft.Win32;

                         class C
                         {
                             int x;
                         }
                         """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that several comments above the directive keep their lines and the blank line between them, and that the comment behind the
    /// original first directive moves with it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    [Requirement("FMT-USING-008")]
    public void SeveralCommentsKeepTheirLinesBehindAnOpeningBrace()
    {
        const string input = """
                             namespace N
                             { using Microsoft.Win32; // w
                                 // v1

                                 // v2
                                 using System;

                                 class C
                                 {
                                     int x;
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    // v1

                                    // v2
                                    using System;

                                    using Microsoft.Win32; // w

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the blocks of a namespace and of the namespace nested in it each keep their comment at the start of a line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    public void CommentStartsItsLineInNestedNamespaces()
    {
        const string input = """
                             namespace N
                             { using Microsoft.Win32;
                                 // v
                                 using System;

                                 namespace M
                                 { using Microsoft.Win32;
                                     // w
                                     using System.IO;

                                     class C
                                     {
                                         int x;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    // v
                                    using System;

                                    using Microsoft.Win32;

                                    namespace M
                                    {
                                        // w
                                        using System.IO;

                                        using Microsoft.Win32;

                                        class C
                                        {
                                            int x;
                                        }
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment behind the directive in front trails that directive and moves with it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    public void CommentBehindTheDirectiveInFrontTrailsThatDirective()
    {
        const string input = """
                             namespace N; using Microsoft.Win32; /* v */ using System;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                namespace N;

                                using System;

                                using Microsoft.Win32; /* v */

                                class C
                                {
                                    int x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a directive that no comment leads stays behind the header's comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    public void DirectiveWithoutACommentStaysBehindTheHeader()
    {
        const string input = """
                             /* h */ using Microsoft.Win32;
                             using System;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                /* h */ using System;

                                using Microsoft.Win32;

                                class C
                                {
                                    int x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that no further line break is written where a comment behind the opening brace already ends its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    public void CommentBehindTheOpeningBraceThatEndsItsLineStays()
    {
        const string input = """
                             namespace N
                             { // h
                                 using Microsoft.Win32;
                                 // v
                                 using System;

                                 class C
                                 {
                                     int x;
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                { // h
                                    // v
                                    using System;

                                    using Microsoft.Win32;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment on the line of the first directive moves with it when a blank line separates it from the header, which ends its
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-009")]
    [Requirement("FMT-USING-013")]
    public void CommentBelowTheHeadersBlankLineMovesWithTheFirstDirective()
    {
        const string input = """
                             // Header

                             /* h */ using Microsoft.Win32;
                             // v
                             using System;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                // Header

                                // v
                                using System;

                                /* h */ using Microsoft.Win32;

                                class C
                                {
                                    int x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}
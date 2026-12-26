using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH7207UsingDirectivesShouldBeOrganizedIntoGroupsCodeFixProvider"/> on a comment that starts its line in front of
/// a directive which sorting moves to the top of its block, behind text that does not end its line
/// </summary>
[TestClass]
public class RH7207UsingDirectivesShouldBeOrganizedIntoGroupsCommentLineStartTests : BatchCodeFixTestsBase<RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer, RH7207UsingDirectivesShouldBeOrganizedIntoGroupsCodeFixProvider>
{
    #region Methods

    /// <summary>
    /// Verifies the diagnostic marked in the source and the exact result of its code fix under LF and CRLF. Compiler diagnostics are not
    /// compared, because no reference provides the extern alias some fixtures declare
    /// </summary>
    /// <param name="source">The source text with markup for the expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text, without markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyUnderBothLineEndings(string source, string fixedSource)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var sourceWithEndOfLine = ConvertEndOfLine(source, endOfLine);
            var fixedSourceWithEndOfLine = ConvertEndOfLine(fixedSource, endOfLine);

            await Verify(sourceWithEndOfLine,
                         fixedSourceWithEndOfLine,
                         test => test.CompilerDiagnostics = CompilerDiagnostics.None);

            Assert.AreEqual(fixedSourceWithEndOfLine, await ApplyCodeFixAsync(RemoveMarkup(sourceWithEndOfLine)));
        }
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies that a comment of every kind starts its line behind an opening brace, that the directive that shared the brace's line takes the
    /// comment's column, and that formatting the result changes nothing
    /// </summary>
    /// <param name="comment">Comment above the directive that moves to the top</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    [Requirement("FMT-USING-011")]
    [Requirement("RH7207-004")]
    [DataRow("// v")]
    [DataRow("/* v */")]
    [DataRow("/// v")]
    [DataRow("/** v */")]
    public async Task FixStartsTheLineOfTheCommentBehindAnOpeningBrace(string comment)
    {
        var testData = $$"""
                         namespace N
                         { using {|RH7207:Microsoft.Win32|};
                             {{comment}}
                             using System;

                             class C
                             {
                                 int x;
                             }
                         }
                         """;
        var fixedData = $$"""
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

        await VerifyUnderBothLineEndings(testData, fixedData);

        AssertFormattingChangesNothing(fixedData);
    }

    /// <summary>
    /// Verifies that a comment of every kind starts its line behind a <c>;</c>, without a blank line above it
    /// </summary>
    /// <param name="front">Code in front of the original first directive</param>
    /// <param name="comment">Comment above the directive that moves to the top</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    [Requirement("RH7207-004")]
    [DataRow("namespace N;", "// v")]
    [DataRow("namespace N;", "/* v */")]
    [DataRow("namespace N;", "/// v")]
    [DataRow("namespace N;", "/** v */")]
    [DataRow("extern alias X;", "// v")]
    [DataRow("extern alias X;", "/* v */")]
    [DataRow("extern alias X;", "/// v")]
    [DataRow("extern alias X;", "/** v */")]
    public async Task FixStartsTheLineOfTheCommentBehindASemicolon(string front, string comment)
    {
        var testData = $$"""
                         {{front}} using {|RH7207:Microsoft.Win32|};
                         {{comment}}
                         using System;

                         class C
                         {
                             int x;
                         }
                         """;
        var fixedData = $$"""
                          {{front}}
                          {{comment}}
                          using System;

                          using Microsoft.Win32;

                          class C
                          {
                              int x;
                          }
                          """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that no whitespace stays behind the token in front of the block, whatever stood between it and the first directive
    /// </summary>
    /// <param name="front">Token in front of the block</param>
    /// <param name="gap">Whitespace between that token and the original first directive</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    [Requirement("FMT-PIPE-030")]
    [Requirement("FMT-CLEAN-010")]
    [DataRow("namespace N;", "")]
    [DataRow("namespace N;", "   ")]
    [DataRow("extern alias X;", "   ")]
    public async Task FixLeavesNoWhitespaceBehindTheTokenInFrontOfTheBlock(string front, string gap)
    {
        var testData = $$"""
                         {{front}}{{gap}}using {|RH7207:Microsoft.Win32|};
                         // v
                         using System;

                         class C
                         {
                             int x;
                         }
                         """;
        var fixedData = $$"""
                          {{front}}
                          // v
                          using System;

                          using Microsoft.Win32;

                          class C
                          {
                              int x;
                          }
                          """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies the same behind an opening brace, also one that ends the line of its namespace's name
    /// </summary>
    /// <param name="front">Code up to the original first directive</param>
    /// <param name="fixedFront">The same code in the result, up to the end of its line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    [Requirement("FMT-PIPE-030")]
    [Requirement("FMT-CLEAN-010")]
    [DataRow("namespace N\n{", "namespace N\n{")]
    [DataRow("namespace N\n{   ", "namespace N\n{")]
    [DataRow("namespace N { ", "namespace N {")]
    public async Task FixLeavesNoWhitespaceBehindAnOpeningBrace(string front, string fixedFront)
    {
        var testData = $$"""
                         {{front}}using {|RH7207:Microsoft.Win32|};
                             // v
                             using System;

                             class C
                             {
                                 int x;
                             }
                         }
                         """;
        var fixedData = $$"""
                          {{fixedFront}}
                              // v
                              using System;

                              using Microsoft.Win32;

                              class C
                              {
                                  int x;
                              }
                          }
                          """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the column of the comment decides that of the directive that shared the brace's line, and that the directive below the
    /// comment keeps its own
    /// </summary>
    /// <param name="indentation">Whitespace in front of the comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    [DataRow("")]
    [DataRow("  ")]
    [DataRow("        ")]
    public async Task FixPlacesTheDirectiveOfTheBracesLineInTheColumnOfTheComment(string indentation)
    {
        var testData = $$"""
                         namespace N
                         { using {|RH7207:Microsoft.Win32|};
                         {{indentation}}// v
                             using System;

                             class C
                             {
                                 int x;
                             }
                         }
                         """;
        var fixedData = $$"""
                          namespace N
                          {
                          {{indentation}}// v
                              using System;

                          {{indentation}}using Microsoft.Win32;

                              class C
                              {
                                  int x;
                              }
                          }
                          """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that a directive that shared the line of the one that moves to the top takes the comment's column as well
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    [Requirement("SHARED-USING-010")]
    public async Task FixPlacesTheDirectiveThatSharedTheLineOfTheMovedOneInTheColumnOfTheComment()
    {
        const string testData = """
                                namespace N
                                { using {|RH7207:Microsoft.Win32|};
                                    // v
                                    using System; using System.IO;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     // v
                                     using System;
                                     using System.IO;

                                     using Microsoft.Win32;

                                     class C
                                     {
                                         int x;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that every one of several directives on the line of the brace takes the comment's column, in the canonical order of their groups
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    [Requirement("SHARED-USING-010")]
    public async Task FixPlacesSeveralDirectivesOfTheBracesLineInTheColumnOfTheComment()
    {
        const string testData = """
                                namespace N
                                { using Reader = {|RH7207:System.IO.TextReader|}; using static System.Math; using Microsoft.Win32;
                                    // v
                                    using System;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     // v
                                     using System;

                                     using Microsoft.Win32;

                                     using static System.Math;

                                     using Reader = System.IO.TextReader;

                                     class C
                                     {
                                         int x;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the comment's column decides behind the unindented <c>;</c> of a file-scoped namespace too
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task FixPlacesTheDirectiveOfAFileScopedNamespacesLineInTheColumnOfTheComment()
    {
        const string testData = """
                                namespace N; using {|RH7207:Microsoft.Win32|};
                                    // v
                                    using System;

                                class C
                                {
                                    int x;
                                }
                                """;
        const string fixedData = """
                                 namespace N;
                                     // v
                                     using System;

                                     using Microsoft.Win32;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies the same behind the <c>;</c> of an extern alias directive on the line of a brace, which keeps its place
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    public async Task FixPlacesTheDirectiveOfAnExternAliasLineInTheColumnOfTheComment()
    {
        const string testData = """
                                namespace N
                                { extern alias X; using {|RH7207:Microsoft.Win32|};
                                    // v
                                    using System;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 { extern alias X;
                                     // v
                                     using System;

                                     using Microsoft.Win32;

                                     class C
                                     {
                                         int x;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the first of several comments in different columns decides the column, and that the blank lines below it stay
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    [Requirement("FMT-USING-013")]
    public async Task FixTakesTheColumnOfTheFirstOfSeveralComments()
    {
        const string testData = """
                                namespace N
                                { using {|RH7207:Microsoft.Win32|};
                                  // v1

                                    // v2

                                    using System;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                   // v1

                                     // v2

                                     using System;

                                   using Microsoft.Win32;

                                     class C
                                     {
                                         int x;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that exactly one blank line stays above the comment behind a <c>;</c>, however many the source has
    /// </summary>
    /// <param name="front">Code in front of the original first directive</param>
    /// <param name="blankLines">Blank lines above the comment in the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    [Requirement("FMT-PIPE-030")]
    [DataRow("namespace N;", "\n")]
    [DataRow("namespace N;", "\n\n")]
    [DataRow("namespace N;", "    \n")]
    [DataRow("extern alias X;", "\n")]
    [DataRow("extern alias X;", "\n\n")]
    public async Task FixKeepsOneBlankLineAboveTheCommentBehindASemicolon(string front, string blankLines)
    {
        var testData = $$"""
                         {{front}} using {|RH7207:Microsoft.Win32|};
                         {{blankLines}}// v
                         using System;

                         class C
                         {
                             int x;
                         }
                         """;
        var fixedData = $$"""
                          {{front}}

                          // v
                          using System;

                          using Microsoft.Win32;

                          class C
                          {
                              int x;
                          }
                          """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that no blank line stays above the comment directly below an opening brace
    /// </summary>
    /// <param name="blankLines">Blank lines above the comment in the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    [DataRow("\n")]
    [DataRow("\n\n")]
    public async Task FixKeepsNoBlankLineAboveTheCommentBelowAnOpeningBrace(string blankLines)
    {
        var testData = $$"""
                         namespace N
                         { using {|RH7207:Microsoft.Win32|};
                         {{blankLines}}    // v
                             using System;

                             class C
                             {
                                 int x;
                             }
                         }
                         """;
        const string fixedData = """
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

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fix is offered behind an opening brace for a comment that ends on the directive's line, and that this comment starts
    /// its line
    /// </summary>
    /// <param name="comment">Comment that ends on the line of the directive that moves to the top</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    [Requirement("RH7207-004")]
    [DataRow("/* v */")]
    [DataRow("/** v */")]
    [DataRow("/* v1\n       v2 */")]
    [DataRow("/** v1\n        v2 */")]
    [DataRow("// v\n    /* w */")]
    public async Task FixIsOfferedForACommentThatEndsOnTheDirectivesLineBehindAnOpeningBrace(string comment)
    {
        var testData = $$"""
                         namespace N
                         { using {|RH7207:Microsoft.Win32|};
                             {{comment}} using System;

                             class C
                             {
                                 int x;
                             }
                         }
                         """;
        var fixedData = $$"""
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

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies the same behind a <c>;</c>
    /// </summary>
    /// <param name="front">Code in front of the original first directive</param>
    /// <param name="comment">Comment that ends on the line of the directive that moves to the top</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    [Requirement("RH7207-004")]
    [DataRow("namespace N;", "/* v */")]
    [DataRow("namespace N;", "/** v */")]
    [DataRow("namespace N;", "/* v1\n   v2 */")]
    [DataRow("extern alias X;", "/* v */")]
    [DataRow("extern alias X;", "/** v */")]
    [DataRow("extern alias X;", "/* v1\n   v2 */")]
    public async Task FixIsOfferedForACommentThatEndsOnTheDirectivesLineBehindASemicolon(string front, string comment)
    {
        var testData = $$"""
                         {{front}} using {|RH7207:Microsoft.Win32|};
                         {{comment}} using System;

                         class C
                         {
                             int x;
                         }
                         """;
        var fixedData = $$"""
                          {{front}}
                          {{comment}} using System;

                          using Microsoft.Win32;

                          class C
                          {
                              int x;
                          }
                          """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that a comment on the line of the original first directive still withholds the fix, which would split that line
    /// </summary>
    /// <param name="firstLine">Line of the original first directive</param>
    /// <param name="comment">Text in front of the directive that would move to the top</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    [DataRow("/* h */ using {|RH7207:Microsoft.Win32|};", "// v\n")]
    [DataRow("/* h */ using {|RH7207:Microsoft.Win32|};", "/* v */ ")]
    [DataRow("namespace N; /* h */ using {|RH7207:Microsoft.Win32|};", "/// v\n")]
    [DataRow("namespace N; using {|RH7207:Microsoft.Win32|}; // w", "// v\n")]
    public async Task CommentOnTheLineOfTheFirstDirectiveWithholdsTheFix(string firstLine, string comment)
    {
        var source = $$"""
                       {{firstLine}}
                       {{comment}}using System;

                       class C
                       {
                           int x;
                       }
                       """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\r\n"));
    }

    /// <summary>
    /// Verifies that a directive that no comment leads stays behind the opening brace, with the other directive in the column of the brace's
    /// line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-011")]
    [Requirement("FMT-USING-013")]
    public async Task FixKeepsADirectiveWithoutACommentBehindTheOpeningBrace()
    {
        const string testData = """
                                namespace N
                                { using {|RH7207:Microsoft.Win32|};
                                    using System;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 { using System;

                                 using Microsoft.Win32;

                                     class C
                                     {
                                         int x;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the first directive stays behind the opening brace when it keeps the first position, although a comment leads the second one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    public async Task FixKeepsADirectiveThatStaysFirstBehindTheOpeningBrace()
    {
        const string testData = """
                                namespace N
                                { using {|RH7207:System|};
                                    // v
                                    using Microsoft.Win32;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 { using System;

                                     // v
                                     using Microsoft.Win32;

                                     class C
                                     {
                                         int x;
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the fixes of a namespace and of the namespace nested in it each change only their own block, one after another and as Fix All
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-013")]
    [Requirement("FMT-PIPE-030")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixesOfNestedNamespacesChangeOnlyTheirOwnBlock(string endOfLine)
    {
        const string testData = """
                                namespace N
                                { using {|RH7207:Microsoft.Win32|};
                                    // v
                                    using System;

                                    namespace M
                                    { using {|RH7207:Microsoft.Win32|};
                                        // w
                                        using System.IO;

                                        class C
                                        {
                                            int x;
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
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

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                namespace N1
                                { using {|#0:Microsoft.Win32|};
                                    // v
                                    using System;

                                    class C
                                    {
                                    }
                                }

                                namespace N2
                                { using {|#1:Microsoft.Win32|};
                                    /** v */ using System;

                                    class C
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 namespace N1
                                 {
                                     // v
                                     using System;

                                     using Microsoft.Win32;

                                     class C
                                     {
                                     }
                                 }

                                 namespace N2
                                 {
                                     /** v */ using System;

                                     using Microsoft.Win32;

                                     class C
                                     {
                                     }
                                 }
                                 """;

        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
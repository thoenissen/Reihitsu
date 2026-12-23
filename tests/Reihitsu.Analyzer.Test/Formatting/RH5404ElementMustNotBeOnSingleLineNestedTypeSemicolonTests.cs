using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5404ElementMustNotBeOnSingleLineAnalyzer"/> and <see cref="RH5404ElementMustNotBeOnSingleLineCodeFixProvider"/>
/// where a type nested in the reported declaration has a semicolon behind its closing brace: a nested type that keeps its code
/// keeps its semicolon, and a nested type that is laid out as formatting the document lays it out loses or keeps it as
/// formatting does
/// </summary>
[TestClass]
public class RH5404ElementMustNotBeOnSingleLineNestedTypeSemicolonTests : BatchCodeFixTestsBase<RH5404ElementMustNotBeOnSingleLineAnalyzer, RH5404ElementMustNotBeOnSingleLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that a nested type whose later lines would start left of the reported declaration's line is laid out, and that
    /// the semicolon on a line of its own behind its closing brace is removed
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixRemovesTheSemicolonOnALineOfItsOwnBehindALaidOutNestedType(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { class I
                                    {
                                        int _x;
                                    }
                                    ;
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     class I
                                     {
                                         int _x;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a nested type that is laid out and loses its semicolon next to a nested type that
    /// keeps its code and its semicolon
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfNestedTypesThatLoseAndKeepTheirSemicolonIsFixed(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { class I
                                    {
                                        int _x;
                                    }
                                    ;
                                }

                                class {|RH5404:J|} { class K
                                          {
                                              int _x;
                                          }
                                          ;
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     class I
                                     {
                                         int _x;
                                     }
                                 }

                                 class J
                                 {
                                     class K
                                     {
                                         int _x;
                                     }
                                     ;
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a nested type whose later lines move to the right of the reported declaration's line keeps its code and its
    /// semicolon on a line of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixKeepsTheSemicolonOfANestedTypeThatKeepsItsCode(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:J|} { class K
                                          {
                                              int _x;
                                          }
                                          ;
                                }
                                """;
        const string fixedData = """
                                 class J
                                 {
                                     class K
                                     {
                                         int _x;
                                     }
                                     ;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a nested type on a line of its own, which the fix does not move, keeps its code and its semicolon while a
    /// field on the line of the opening brace gets a line of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixKeepsTheSemicolonOfANestedTypeThatItDoesNotMove(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { int _y;
                                    class I
                                    {
                                        int _x;
                                    }
                                    ;
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     int _y;
                                     class I
                                     {
                                         int _x;
                                     }
                                     ;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a semicolon directly behind the closing brace of a nested type that is laid out is removed
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixRemovesTheSemicolonOnTheClosingBraceLineOfALaidOutNestedType(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { class I
                                    {
                                        int _x;
                                    };
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     class I
                                     {
                                         int _x;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the boundary of the column trigger: a nested type whose later lines start exactly in the column of the reported
    /// declaration's line keeps its code, its semicolon included
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixKeepsTheSemicolonOfANestedTypeWhoseLaterLinesStartInTheColumnOfTheDeclarationsLine(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { class I
                                      {
                                          int _x;
                                      }
                                      ;
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     class I
                                 {
                                     int _x;
                                 }
                                 ;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the other side of the column trigger: a nested type whose later lines would start one column left of the
    /// reported declaration's line is laid out, and its semicolon is removed
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixRemovesTheSemicolonOfANestedTypeWhoseLaterLinesWouldStartOneColumnLeftOfTheDeclarationsLine(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { class I
                                     {
                                         int _x;
                                     }
                                     ;
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     class I
                                     {
                                         int _x;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the join trigger: a nested type whose later lines all stay right of the reported declaration's line, and which
    /// holds a line break behind a conditional access operator that the chain layout writes two tokens away, is laid out, and
    /// its semicolon is removed
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixRemovesTheSemicolonOfANestedTypeWithALineBreakBehindAConditionalAccessOperator(string endOfLine)
    {
        const string testData = """
                                using System.Linq;

                                class {|RH5404:H|} { class I
                                          {
                                              object M(string[] l)
                                              {
                                                  return l.Where(x => x != null)
                                                          .FirstOrDefault()?.
                                                          ToString();
                                              }
                                          }
                                          ;
                                }
                                """;
        const string fixedData = """
                                 using System.Linq;

                                 class H
                                 {
                                     class I
                                     {
                                         object M(string[] l)
                                         {
                                             return l.Where(x => x != null)
                                                     .FirstOrDefault()
                                                     ?.ToString();
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the other side of the join trigger: a nested type that holds a line break behind a member access dot, which the
    /// chain layout moves across that one token, keeps its code and its semicolon
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixKeepsTheSemicolonOfANestedTypeWithALineBreakBehindAMemberAccessDot(string endOfLine)
    {
        const string testData = """
                                using System.Linq;

                                class {|RH5404:H|} { class I
                                          {
                                              object M(string[] l)
                                              {
                                                  return l.Where(x => x != null)
                                                          .FirstOrDefault().
                                                          ToString();
                                              }
                                          }
                                          ;
                                }
                                """;
        const string fixedData = """
                                 using System.Linq;

                                 class H
                                 {
                                     class I
                                     {
                                         object M(string[] l)
                                         {
                                             return l.Where(x => x != null)
                                                     .FirstOrDefault().
                                                     ToString();
                                         }
                                     }
                                     ;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a nested type that is laid out keeps its semicolon where a conditional directive stands inside it, so that
    /// another build can read the semicolon differently, parsed without a symbol <c>DEBUG</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixKeepsTheSemicolonOfALaidOutNestedTypeWithAConditionalDirectiveInside(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { class I
                                    {
                                #if DEBUG
                                        int _x;
                                #endif
                                    }
                                    ;
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     class I
                                     {
                                 #if DEBUG
                                         int _x;
                                 #endif
                                     }
                                     ;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an end-of-line comment behind the closing brace of a laid-out nested type, in front of its semicolon on the
    /// next line, does not withhold the fix, stays behind the brace, and the semicolon is removed
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-004")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixRemovesTheSemicolonBehindAnEndOfLineCommentBehindTheBraceOfALaidOutNestedType(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { class I
                                    {
                                        int _x;
                                    } // c
                                    ;
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     class I
                                     {
                                         int _x;
                                     } // c
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a block comment behind the closing brace of a laid-out nested type, in front of its semicolon on the next
    /// line, does not withhold the fix, stays behind the brace, and the semicolon is removed
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-004")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixRemovesTheSemicolonBehindABlockCommentBehindTheBraceOfALaidOutNestedType(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { class I
                                    {
                                        int _x;
                                    } /* c */
                                    ;
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     class I
                                     {
                                         int _x;
                                     } /* c */
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a block comment in front of the semicolon of a laid-out nested type, on the semicolon's line, does not
    /// withhold the fix, stays as formatting the document lays it out, and the semicolon is removed
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-004")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixRemovesTheSemicolonBehindABlockCommentOnItsLineBehindALaidOutNestedType(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { class I
                                    {
                                        int _x;
                                    }
                                    /* c */ ;
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     class I
                                     {
                                         int _x;
                                     }

                                     /* c */
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a block comment on a line of its own in front of the semicolon of a laid-out nested type does not withhold
    /// the fix, stays as formatting the document lays it out, and the semicolon is removed
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-004")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixRemovesTheSemicolonBehindABlockCommentOnALineOfItsOwnBehindALaidOutNestedType(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { class I
                                    {
                                        int _x;
                                    }
                                    /* c */
                                    ;
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     class I
                                     {
                                         int _x;
                                     }

                                     /* c */
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a documentation block comment on a line of its own in front of the semicolon of a laid-out nested type does
    /// not withhold the fix, stays as formatting the document lays it out, and the semicolon is removed
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-004")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixRemovesTheSemicolonBehindADocumentationBlockCommentBehindALaidOutNestedType(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { class I
                                    {
                                        int _x;
                                    }
                                    /** d */
                                    ;
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     class I
                                     {
                                         int _x;
                                     }

                                     /** d */
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a pragma directive in front of the semicolon of a laid-out nested type does not withhold the fix, keeps its
    /// line, and the semicolon is removed
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-004")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixRemovesTheSemicolonBehindAPragmaDirectiveBehindALaidOutNestedType(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { class I
                                    {
                                        int _x;
                                    }
                                #pragma warning disable CS0169
                                    ;
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     class I
                                     {
                                         int _x;
                                     }
                                 #pragma warning disable CS0169
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a conditional group of one branch that holds only the semicolon of a laid-out nested type does not withhold
    /// the fix, stays empty, and the semicolon is removed, parsed without a symbol <c>X</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-004")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixRemovesTheSemicolonInAConditionalGroupBehindALaidOutNestedType(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { class I
                                    {
                                        int _x;
                                    }
                                #if !X
                                    ;
                                #endif
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     class I
                                     {
                                         int _x;
                                     }
                                 #if !X
                                 #endif
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an end-of-line comment behind the semicolon of a laid-out nested type follows the closing brace once the
    /// semicolon is removed
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-004")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixRemovesTheSemicolonInFrontOfAnEndOfLineCommentBehindALaidOutNestedType(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { class I
                                    {
                                        int _x;
                                    }
                                    ; // c
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     class I
                                     {
                                         int _x;
                                     } // c
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a block comment behind a semicolon on the closing brace line of a laid-out nested type follows the brace
    /// once the semicolon is removed
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-004")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixRemovesTheSemicolonInFrontOfABlockCommentOnTheBraceLineOfALaidOutNestedType(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { class I
                                    {
                                        int _x;
                                    }; /* t */
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     class I
                                     {
                                         int _x;
                                     } /* t */
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a blank line in front of the semicolon of a laid-out nested type goes with the semicolon
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixRemovesTheSemicolonAndTheBlankLineInFrontOfItBehindALaidOutNestedType(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { class I
                                    {
                                        int _x;
                                    }

                                    ;
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     class I
                                     {
                                         int _x;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the member behind the removed semicolon of a laid-out nested type keeps its code, and that the gap between
    /// the nested type and that member gets the blank line formatting the document gives between two members
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixRemovesTheSemicolonOfALaidOutNestedTypeInFrontOfAnotherMember(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { class I
                                    {
                                        int _x;
                                    }
                                    ;
                                    int  _y;
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     class I
                                     {
                                         int _x;
                                     }

                                     int  _y;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a member behind a nested type: behind a laid-out nested type that loses its
    /// semicolon, the member gets the blank line formatting the document gives; behind a nested type that keeps its code, the
    /// gap stays as written and no blank line is inserted
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfAMemberBehindNestedTypesThatLoseAndKeepTheirCodeIsFixed(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { class I
                                    {
                                        int _x;
                                    }
                                    ;
                                    int  _y;
                                }

                                class {|RH5404:J|} { class K
                                          {
                                              int _x;
                                          }
                                          ;
                                          int  _y;
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     class I
                                     {
                                         int _x;
                                     }

                                     int  _y;
                                 }

                                 class J
                                 {
                                     class K
                                     {
                                         int _x;
                                     }
                                     ;
                                     int  _y;
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a nested struct, interface, record, and record struct that are laid out each lose the semicolon behind
    /// their closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixRemovesTheSemicolonOfEveryLaidOutNestedTypeKind(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H1|} { struct S
                                    {
                                        int _x;
                                    }
                                    ;
                                }

                                class {|RH5404:H2|} { interface I
                                    {
                                        void M();
                                    }
                                    ;
                                }

                                class {|RH5404:H3|} { record R
                                    {
                                        int _x;
                                    }
                                    ;
                                }

                                class {|RH5404:H4|} { record struct T
                                    {
                                        int _x;
                                    }
                                    ;
                                }
                                """;
        const string fixedData = """
                                 class H1
                                 {
                                     struct S
                                     {
                                         int _x;
                                     }
                                 }

                                 class H2
                                 {
                                     interface I
                                     {
                                         void M();
                                     }
                                 }

                                 class H3
                                 {
                                     record R
                                     {
                                         int _x;
                                     }
                                 }

                                 class H4
                                 {
                                     record struct T
                                     {
                                         int _x;
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a nested enum that is laid out loses the semicolon behind its closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixRemovesTheSemicolonOfALaidOutNestedEnum(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { enum E
                                    {
                                        A,
                                        B
                                    }
                                    ;
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     enum E
                                     {
                                         A,
                                         B
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a nested union that is laid out loses the semicolon behind its closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixRemovesTheSemicolonOfALaidOutNestedUnion(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { union U(int, string)
                                    {
                                        public int M()
                                        {
                                            return 1;
                                        }
                                    }
                                    ;
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     union U(int, string)
                                     {
                                         public int M()
                                         {
                                             return 1;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an extension block that is laid out loses the semicolon behind its closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixRemovesTheSemicolonOfALaidOutExtensionBlock(string endOfLine)
    {
        const string testData = """
                                static class {|RH5404:X|} { extension(int v)
                                    {
                                        public int D()
                                        {
                                            return v;
                                        }
                                    }
                                    ;
                                }
                                """;
        const string fixedData = """
                                 static class X
                                 {
                                     extension(int v)
                                     {
                                         public int D()
                                         {
                                             return v;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an empty nested class with its braces on two lines that is laid out loses its semicolon and becomes a
    /// semicolon declaration with exactly one semicolon
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("FMT-STRUCT-017")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixGivesALaidOutEmptyNestedClassWithASemicolonTheSemicolonDeclaration(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { class I
                                    {
                                    }
                                    ;
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     class I;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a laid-out nested type and the type nested in it both lose the semicolon behind their closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixRemovesTheSemicolonsOfALaidOutNestedTypeAndOfTheTypeNestedInIt(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { class I
                                    {
                                        class J
                                        {
                                            int _x;
                                        }
                                        ;
                                    }
                                    ;
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     class I
                                     {
                                         class J
                                         {
                                             int _x;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a nested type of a reported declaration inside a namespace, whose later lines would start left of the
    /// declaration's line, is laid out and loses its semicolon
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixRemovesTheSemicolonOfALaidOutNestedTypeInsideANamespace(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class {|RH5404:H|} { class I
                                        {
                                            int _x;
                                        }
                                        ;
                                    }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class H
                                     {
                                         class I
                                         {
                                             int _x;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class {|#0:A|} { class B
                                    {
                                        int _x;
                                    }
                                    ;
                                }

                                class {|#1:C|} { class D
                                    {
                                        int _y;
                                    }
                                    ;
                                }
                                """;
        const string fixedCode = """
                                 class A
                                 {
                                     class B
                                     {
                                         int _x;
                                     }
                                 }

                                 class C
                                 {
                                     class D
                                     {
                                         int _y;
                                     }
                                 }
                                 """;

        // Each reported class holds a nested class whose later lines would start left of the reported class's line, so each
        // fix lays the nested class out and removes its semicolon
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
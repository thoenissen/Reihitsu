using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for <see cref="RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider"/> where the comment stands between two tokens that
/// may touch without it: the fix is withheld where the code would then read differently, and offered where it would not
/// </summary>
[TestClass]
public class RH5104CommentsMustBeOnTheirOwnLineTouchingTokensTests : BatchCodeFixTestsBase<RH5104CommentsMustBeOnTheirOwnLineAnalyzer, RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that no fix is offered for a comment that alone keeps <c>return</c> and a name apart
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5104-012")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedForACommentThatAloneSeparatesReturnFromAName()
    {
        const string source = """
                              class C
                              {
                                  int M(int a)
                                  {
                                      return{|RH5104:/* c */|} a;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(source);
    }

    /// <summary>
    /// Verifies the example of comments between tokens that read as other tokens once they touch: no fix is offered for any of
    /// them, whether or not documentation comments are parsed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5104-012")]
    [Requirement("SHARED-FIX-003")]
    public async Task SpecExampleNoFixIsOfferedWhereTheTokensWouldReadDifferently()
    {
        const string source = """
                              class C
                              {
                                  int M(int a)
                                  {
                                      return{|RH5104:/* c */|} a;
                                  }

                                  int N(int a)
                                  {
                                      return{|RH5104:/** c */|}a;
                                  }

                                  void O(int a, int b)
                                  {
                                      int{|RH5104:/* c */|} x = 1;
                                      a = a -{|RH5104:/* c */|} -b;
                                      a = a +{|RH5104:/* c */|} ++b;
                                      a = a -{|RH5104:/* c */|}--b;
                                      goto{|RH5104:/* c */|} y;

                                      y:
                                      x++;
                                  }

                                  bool P(string s, string t)
                                  {
                                      return s!{|RH5104:/* c */|} == t;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(source);
    }

    /// <summary>
    /// Verifies that no fix is offered for each further kind of pair of keywords, numbers, and names that reads as something else
    /// once it touches
    /// </summary>
    /// <param name="statement">Statement with the comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("""switch (a) { case{|RH5104:/* c */|} 1: break; }""", DisplayName = "Keyword and number")]
    [DataRow("""var q = from x in l group 0{|RH5104:/* c */|} by x;""", DisplayName = "Number and keyword that starts a binary literal")]
    [DataRow("""var q = from x in l where x > 1{|RH5104:/* c */|} let y = x select y;""", DisplayName = "Number and keyword that starts with a literal suffix")]
    [DataRow("""int{|RH5104:/* c */|} \u0061b = 1;""", DisplayName = "Keyword and name that starts with a Unicode escape")]
    [Requirement("RH5104-012")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhereKeywordsNumbersOrNamesWouldReadDifferently(string statement)
    {
        await VerifyNoFixIsOfferedInAStatement(statement);
    }

    /// <summary>
    /// Verifies that no fix is offered for each further kind of token pair with an operator that reads as something else once it
    /// touches
    /// </summary>
    /// <param name="statement">Statement with the comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("""a = a +{|RH5104:/* c */|} +b;""", DisplayName = "Plus and plus")]
    [DataRow("""a = -{|RH5104:/* c */|} -b;""", DisplayName = "Prefix minus and prefix minus")]
    [DataRow("""f = o as List<int>{|RH5104:/* c */|} == null;""", DisplayName = "End of a type argument list and equals")]
    [DataRow("""o = o switch { List<int>{|RH5104:/* c */|} => 1, _ => 2 };""", DisplayName = "End of a type argument list and arrow")]
    [DataRow("""a = o is int?{|RH5104:/* c */|} ? 1 : 2;""", DisplayName = "Nullable type and conditional")]
    [DataRow("""o = o as int?{|RH5104:/* c */|} ?? 1;""", DisplayName = "Nullable type and coalesce")]
    [Requirement("RH5104-012")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhereOperatorsWouldReadDifferently(string statement)
    {
        await VerifyNoFixIsOfferedInAStatement(statement);
    }

    /// <summary>
    /// Verifies that no fix is offered for each further kind of token pair in an interpolation hole that reads as something else
    /// once it touches
    /// </summary>
    /// <param name="statement">Statement with the comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("""var s = $"{a -{|RH5104:/* c */|} -b}";""", DisplayName = "Operators in a hole")]
    [DataRow("""var s = $"{o is{|RH5104:/* c */|} K}";""", DisplayName = "Names in a hole")]
    [Requirement("RH5104-012")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhereTokensInAHoleWouldReadDifferently(string statement)
    {
        await VerifyNoFixIsOfferedInAStatement(statement);
    }

    /// <summary>
    /// Verifies that the comment is moved where a keyword or a number and the token behind it touch afterwards but read the same
    /// </summary>
    /// <param name="statement">Statement with the comment</param>
    /// <param name="fixedStatement">Statement without the comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("""return{|RH5104:/* c */|} @a;""", """return@a;""", DisplayName = "Keyword and verbatim name")]
    [DataRow("""return{|RH5104:/* c */|} $"{a}";""", """return$"{a}";""", DisplayName = "Keyword and interpolated string")]
    [DataRow("""a = a switch { 1{|RH5104:/* c */|} when f => 1, _ => 2 };""", """a = a switch { 1when f => 1, _ => 2 };""", DisplayName = "Number and keyword that is no literal suffix")]
    [DataRow("""var s = 1{|RH5104:/* c */|} .ToString();""", """var s = 1.ToString();""", DisplayName = "Number and dot")]
    [Requirement("RH5104-004")]
    [Requirement("RH5104-012")]
    public async Task ACommentBehindAKeywordOrANumberThatReadsTheSameIsMoved(string statement, string fixedStatement)
    {
        await VerifyCommentInAStatementIsMoved(statement, fixedStatement);
    }

    /// <summary>
    /// Verifies that the comment is moved where operators or angle brackets touch afterwards but read the same
    /// </summary>
    /// <param name="statement">Statement with the comment</param>
    /// <param name="fixedStatement">Statement without the comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("""List<List<int>{|RH5104:/* c */|} > z = null;""", """List<List<int>> z = null;""", DisplayName = "Ends of nested type argument lists")]
    [DataRow("""a = a++{|RH5104:/* c */|} +b;""", """a = a+++b;""", DisplayName = "Increment and plus")]
    [DataRow("""f = !{|RH5104:/* c */|} !f;""", """f = !!f;""", DisplayName = "Not and not")]
    [DataRow("""var r = f ?{|RH5104:/* c */|} ..1 : 2..;""", """var r = f ?..1 : 2..;""", DisplayName = "Conditional and range")]
    [Requirement("RH5104-004")]
    [Requirement("RH5104-012")]
    public async Task ACommentBetweenOperatorsOrBracketsThatReadTheSameSideBySideIsMoved(string statement, string fixedStatement)
    {
        await VerifyCommentInAStatementIsMoved(statement, fixedStatement);
    }

    /// <summary>
    /// Verifies that the comment is moved where the tokens around it in an interpolation hole touch afterwards but read the same
    /// </summary>
    /// <param name="statement">Statement with the comment</param>
    /// <param name="fixedStatement">Statement without the comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("""var s = $"{a{|RH5104:/* c */|}:X}";""", """var s = $"{a:X}";""", DisplayName = "Name and format of a hole")]
    [DataRow("""var s = $"{new int[] { 1 }{|RH5104:/* c */|} }";""", """var s = $"{new int[] { 1 }}";""", DisplayName = "Closing braces of an initializer and a hole")]
    [DataRow(""""var s = $"""{new int[] { 1 }{|RH5104:/* c */|} }""";"""", """"var s = $"""{new int[] { 1 }}""";"""", DisplayName = "Closing braces of an initializer and a raw string hole")]
    [Requirement("RH5104-004")]
    [Requirement("RH5104-012")]
    public async Task ACommentInAHoleBetweenTokensThatReadTheSameSideBySideIsMoved(string statement, string fixedStatement)
    {
        await VerifyCommentInAStatementIsMoved(statement, fixedStatement);
    }

    /// <summary>
    /// Verifies the example of comments whose removal keeps the tokens around them apart or leaves tokens that read the same:
    /// each comment is moved, by the single fix and by Fix All
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-004")]
    [Requirement("RH5104-012")]
    public async Task SpecExampleCommentsBetweenTokensThatStillReadTheSameAreMoved(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int M(int a)
                                  {
                                      return {|RH5104:/* c */|}a;
                                  }

                                  int N(int a)
                                  {
                                      return{|RH5104:/* c
                                      */|} a;
                                  }

                                  int O(int a, int b)
                                  {
                                      a = a - {|RH5104:/* c */|}-b;

                                      return a{|RH5104:/* c */|} /b;
                                  }

                                  int P(int a)
                                  {
                                      return{|RH5104:/* c */|} (a);
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(int a)
                                       {
                                           /* c */
                                           return a;
                                       }

                                       int N(int a)
                                       {
                                           /* c
                                           */
                                           return
                                           a;
                                       }

                                       int O(int a, int b)
                                       {
                                           /* c */
                                           a = a - -b;

                                           /* c */
                                           return a/b;
                                       }

                                       int P(int a)
                                       {
                                           /* c */
                                           return(a);
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the example of two comments between <c>return</c> and a name: the first one is moved and the second one, which then
    /// alone keeps the tokens apart, stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-012")]
    public async Task SpecExampleTheLastCommentBetweenTheTokensStays(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int M(int a)
                                  {
                                      return{|RH5104:/* one */|}{|RH5104:/* two */|} a;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(int a)
                                       {
                                           /* one */
                                           return{|RH5104:/* two */|} a;
                                       }
                                   }
                                   """;

        await VerifyEachFixAllApplicationWithEndOfLine([source, fixedSource], endOfLine);
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(fixedSource);
    }

    /// <summary>
    /// Verifies that the second of two comments stays when whitespace stands only between the two, because that whitespace leaves
    /// with the first comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-012")]
    public async Task WhitespaceBetweenTwoCommentsDoesNotKeepTheTokensApart(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      a = a -{|RH5104:/* one */|} {|RH5104:/* two */|}-b;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a, int b)
                                       {
                                           /* one */
                                           a = a -{|RH5104:/* two */|}-b;
                                       }
                                   }
                                   """;

        await VerifyEachFixAllApplicationWithEndOfLine([source, fixedSource], endOfLine);
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(fixedSource);
    }

    /// <summary>
    /// Verifies that only the last of three comments between the tokens stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-012")]
    public async Task OnlyTheLastOfThreeCommentsBetweenTheTokensStays(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      a = a -{|RH5104:/* one */|}{|RH5104:/* two */|} {|RH5104:/* three */|} -b;
                                  }
                              }
                              """;
        const string firstResult = """
                                   class C
                                   {
                                       void M(int a, int b)
                                       {
                                           /* one */
                                           a = a -{|RH5104:/* two */|} {|RH5104:/* three */|} -b;
                                       }
                                   }
                                   """;
        const string secondResult = """
                                    class C
                                    {
                                        void M(int a, int b)
                                        {
                                            /* one */
                                            /* two */
                                            a = a -{|RH5104:/* three */|} -b;
                                        }
                                    }
                                    """;

        await VerifyEachFixAllApplicationWithEndOfLine([source, firstResult, secondResult], endOfLine);
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(secondResult);
    }

    /// <summary>
    /// Verifies that on a line with a comment between tokens that read the same and one between tokens that do not, only the first
    /// one is moved
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-012")]
    public async Task OnlyTheCommentBetweenTokensThatReadTheSameLeavesASharedLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      a = a -{|RH5104:/* one */|} b -{|RH5104:/* two */|} -a;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a, int b)
                                       {
                                           /* one */
                                           a = a -b -{|RH5104:/* two */|} -a;
                                       }
                                   }
                                   """;

        await VerifyEachFixAllApplicationWithEndOfLine([source, fixedSource], endOfLine);
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(fixedSource);
    }

    /// <summary>
    /// Verifies that the single fixes and one Fix All application move the comments above and below a comment whose fix is withheld,
    /// and leave that one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-012")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllLeavesACommentWhoseFixIsWithheldBetweenTheOthers(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      a = a -{|RH5104:/* one */|} b;
                                      a = a -{|RH5104:/* two */|} -b;
                                      a = a{|RH5104:/* three */|} /b;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a, int b)
                                       {
                                           /* one */
                                           a = a -b;
                                           a = a -{|RH5104:/* two */|} -b;
                                           /* three */
                                           a = a/b;
                                       }
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test =>
                     {
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 2;
                         test.NumberOfFixAllIterations = 1;
                     });
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(fixedSource);
    }

    /// <summary>
    /// Verifies that no fix is offered for either of two comments on one line that each alone keep two operators apart
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5104-012")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedForTwoCommentsOnOneLineThatEachSeparateOperators()
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      a = a -{|RH5104:/* one */|} -b +{|RH5104:/* two */|} +a;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(source);
    }

    /// <summary>
    /// Verifies that both of two comments are moved when whitespace stands in front of the first one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-004")]
    [Requirement("RH5104-012")]
    public async Task WhitespaceInFrontOfTwoCommentsKeepsTheTokensApart(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      a = a - {|RH5104:/* one */|}{|RH5104:/* two */|}-b;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a, int b)
                                       {
                                           /* one */
                                           /* two */
                                           a = a - -b;
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine, test => test.NumberOfFixAllIterations = 2);
    }

    /// <summary>
    /// Verifies that both of two comments are moved when the tokens around them read the same side by side
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-004")]
    [Requirement("RH5104-012")]
    public async Task TwoCommentsBetweenTokensThatReadTheSameAreMoved(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      a = a{|RH5104:/* one */|}{|RH5104:/* two */|}/ b;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a, int b)
                                       {
                                           /* one */
                                           /* two */
                                           a = a/ b;
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine, test => test.NumberOfFixAllIterations = 2);
    }

    /// <summary>
    /// Verifies that both of two comments are moved when the second one spans lines, because its line break stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-004")]
    [Requirement("RH5104-012")]
    public async Task ACommentThatSpansLinesBehindAnotherCommentIsMoved(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      a = a -{|RH5104:/* one */|} {|RH5104:/* two
                                      */|} -b;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a, int b)
                                       {
                                           /* one */
                                           /* two
                                           */
                                           a = a -
                                           -b;
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine, test => test.NumberOfFixAllIterations = 2);
    }

    /// <summary>
    /// Verifies that both of two comments are moved when the first one spans lines, because its line break stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-004")]
    [Requirement("RH5104-012")]
    public async Task ACommentBehindOneThatSpansLinesIsMoved(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      a = a -{|RH5104:/* one
                                      */|} {|RH5104:/* two */|} -b;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a, int b)
                                       {
                                           /* one
                                           */
                                           a = a -
                                           /* two */
                                           -b;
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine, test => test.NumberOfFixAllIterations = 2);
    }

    /// <summary>
    /// Verifies that the comment is moved when the token behind it stands on the next line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-004")]
    [Requirement("RH5104-012")]
    public async Task ACommentWithTheNextTokenOnALaterLineIsMoved(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      a = a -{|RH5104:/* c */|}
                                          -b;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a, int b)
                                       {
                                           /* c */
                                           a = a -
                                               -b;
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the comment is moved when a directive and the token behind it stand on later lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-004")]
    [Requirement("RH5104-012")]
    public async Task ACommentWithADirectiveInFrontOfTheNextTokenIsMoved(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      a = a -{|RH5104:/* c */|}
                                      #pragma warning disable CS0618
                                          -b;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a, int b)
                                       {
                                           /* c */
                                           a = a -
                                           #pragma warning disable CS0618
                                               -b;
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the comment is moved when the token in front of it stands on the line above
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-004")]
    [Requirement("RH5104-012")]
    public async Task ACommentWithThePreviousTokenOnAnEarlierLineIsMoved(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      a = a -
                                          {|RH5104:/* c */|} -b;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a, int b)
                                       {
                                           a = a -
                                               /* c */
                                               -b;
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the comment is moved when a form feed stands behind it, because only spaces and tabs leave with the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-004")]
    [Requirement("RH5104-012")]
    public async Task AFormFeedBehindTheCommentKeepsTheTokensApart(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      a = a -{|RH5104:/* c */|}¤-b;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a, int b)
                                       {
                                           /* c */
                                           a = a -¤-b;
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source.Replace('¤', '\f'), fixedSource.Replace('¤', '\f'), endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that no fix is offered for the comment in the given statement
    /// </summary>
    /// <param name="statement">Statement with the comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyNoFixIsOfferedInAStatement(string statement)
    {
        var source = $$"""
                       using System.Collections.Generic;
                       using System.Linq;

                       class C
                       {
                           const int K = 1;

                           object M(int a, int b, bool f, object o, List<int> l)
                           {
                               {{statement}}

                               return a;
                           }
                       }
                       """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(source);
    }

    /// <summary>
    /// Verifies that the comment in the given statement is moved to a line of its own, under LF and CRLF
    /// </summary>
    /// <param name="statement">Statement with the comment</param>
    /// <param name="fixedStatement">Statement without the comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyCommentInAStatementIsMoved(string statement, string fixedStatement)
    {
        var source = $$"""
                       using System.Collections.Generic;
                       using System.Linq;

                       class C
                       {
                           const int K = 1;

                           object M(int a, int b, bool f, object o, List<int> l)
                           {
                               {{statement}}

                               return a;
                           }
                       }
                       """;
        var fixedSource = $$"""
                            using System.Collections.Generic;
                            using System.Linq;

                            class C
                            {
                                const int K = 1;

                                object M(int a, int b, bool f, object o, List<int> l)
                                {
                                    {{"/* c */\n        " + fixedStatement}}

                                    return a;
                                }
                            }
                            """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\n");
        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\r\n");
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                        a = a{|#0:/* x */|} /b;
                                        a = a -{|#1:/* y */|} b;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, int b)
                                     {
                                         /* x */
                                         a = a/b;
                                         /* y */
                                         a = a -b;
                                     }
                                 }
                                 """;

        return new FixAllScenario(testCode, fixedCode, Diagnostics(RH5104CommentsMustBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
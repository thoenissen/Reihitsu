using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for <see cref="RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider"/> where a preprocessor directive stands behind the
/// comment: the fix is withheld where the directive would end up behind code on its line, and offered where it would not.
/// Code with a directive on the line on which the comment ends compiles only where documentation comments are parsed.
/// No test uses the documentation mode <see cref="DocumentationMode.None"/>
/// </summary>
[TestClass]
public class RH5104CommentsMustBeOnTheirOwnLineDirectiveTests : BatchCodeFixTestsBase<RH5104CommentsMustBeOnTheirOwnLineAnalyzer, RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that no fix is offered for a <c>/** */</c> comment that alone separates a statement from a <c>#pragma</c> on its line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5104-011")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedForACommentInFrontOfAPragmaOnItsLine()
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++; {|RH5104:/** x */|} #pragma warning disable CS0618
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(source);
    }

    /// <summary>
    /// Verifies that no fix is offered for comments with and without text in front of several directives
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5104-011")]
    public async Task SpecExampleNoFixIsOfferedInFrontOfADirectiveOnTheLineOfTheComment()
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++; {|RH5104:/** one */|} #pragma warning disable CS0618
                                      a++; {|RH5104:/** */|} #pragma warning restore CS0618
                                      a =
                                          1; {|RH5104:/** two */|} #region R
                                      #endregion
                              #if !X
                                      a--; {|RH5104:/** three */|} #endif
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(source);
    }

    /// <summary>
    /// Verifies that neither the text of the comment nor the whitespace around it decides
    /// </summary>
    /// <param name="line">Line with the comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("a++; {|RH5104:/** */|} #pragma warning disable CS0618", DisplayName = "No text")]
    [DataRow("a++;{|RH5104:/** x */|}#pragma warning disable CS0618", DisplayName = "No whitespace around the comment")]
    [DataRow("a++;{|RH5104:/** */|} #pragma warning disable CS0618", DisplayName = "No whitespace in front of the comment")]
    [DataRow("a++; {|RH5104:/** */|}#pragma warning disable CS0618", DisplayName = "No whitespace behind the comment")]
    [Requirement("RH5104-011")]
    public async Task NoFixIsOfferedWhateverTheCommentAndItsSpacesAre(string line)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed($"class C\n{{\nvoid M(int a)\n{{\n{line}\n}}\n}}");
    }

    /// <summary>
    /// Verifies that no fix is offered whichever conditional directive stands behind the comment on its line
    /// </summary>
    /// <param name="statements">Statements of the method, with the comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("a++; {|RH5104:/** x */|} #if NEVER\na--;\n#endif", DisplayName = "If with disabled text")]
    [DataRow("a++; {|RH5104:/** x */|} #if !NEVER\na--;\n#endif", DisplayName = "If with active code")]
    [DataRow("#if !NEVER\na++; {|RH5104:/** x */|} #elif X\na--;\n#endif", DisplayName = "Elif")]
    [DataRow("#if !NEVER\na++; {|RH5104:/** x */|} #else\na--;\n#endif", DisplayName = "Else")]
    [DataRow("#if !NEVER\na++; {|RH5104:/** x */|} #endif", DisplayName = "Endif")]
    [Requirement("RH5104-011")]
    public async Task NoFixIsOfferedInFrontOfAConditionalDirectiveOnTheLineOfTheComment(string statements)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed($"class C\n{{\nvoid M(int a)\n{{\n{statements}\n}}\n}}");
    }

    /// <summary>
    /// Verifies that no fix is offered whichever directive other than a conditional one stands behind the comment on its line
    /// </summary>
    /// <param name="statements">Statements of the method, with the comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("a++; {|RH5104:/** x */|} # pragma warning disable CS0618", DisplayName = "Pragma with a space behind the hash")]
    [DataRow("a++; {|RH5104:/** x */|} #pragma checksum \"a.cs\" \"{406EA660-64CF-4C82-B6F0-42D48172A799}\" \"00\"", DisplayName = "Pragma checksum")]
    [DataRow("a++; {|RH5104:/** x */|} #region R\n#endregion", DisplayName = "Region")]
    [DataRow("#region R\na++; {|RH5104:/** x */|} #endregion", DisplayName = "End of a region")]
    [DataRow("a++; {|RH5104:/** x */|} #nullable enable", DisplayName = "Nullable")]
    [DataRow("a++; {|RH5104:/** x */|} #line 5", DisplayName = "Line with a number")]
    [DataRow("a++; {|RH5104:/** x */|} #line default", DisplayName = "Line default")]
    [DataRow("a++; {|RH5104:/** x */|} #warning W", DisplayName = "Warning")]
    [Requirement("RH5104-011")]
    public async Task NoFixIsOfferedInFrontOfAnotherDirectiveOnTheLineOfTheComment(string statements)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed($"class C\n{{\nvoid M(int a)\n{{\n{statements}\n}}\n}}");
    }

    /// <summary>
    /// Verifies that no fix is offered whatever code stands in front of the comment
    /// </summary>
    /// <param name="members">Members of the type, with the comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("void M(int a)\n{ {|RH5104:/** x */|} #pragma warning disable CS0618\na++;\n}", DisplayName = "Opening brace of a block")]
    [DataRow("void M(int a)\n{\nif (a > 0)\n{\na++;\n} {|RH5104:/** x */|} #pragma warning disable CS0618\n}", DisplayName = "Closing brace of a block")]
    [DataRow("void M(int a)\n{\na =\n1; {|RH5104:/** x */|} #pragma warning disable CS0618\n}", DisplayName = "Statement that spans lines")]
    [DataRow("#region R\nvoid M()\n{\n} {|RH5104:/** x */|} #endregion", DisplayName = "Closing brace of a member")]
    [DataRow("void M(int a,\nint b) {|RH5104:/** x */|} #pragma warning disable CS0618\n{\n}", DisplayName = "Closing parenthesis of a wrapped parameter list")]
    [DataRow("int M(int a, int b)\n{\nreturn M(a, {|RH5104:/** x */|} #pragma warning disable CS0618\nb);\n}", DisplayName = "Comma of an argument")]
    [DataRow("int M(int a)\n{\nreturn a switch\n{\n1 => 2, {|RH5104:/** x */|} #pragma warning disable CS0618\n_ => 3\n};\n}", DisplayName = "Comma of a switch arm")]
    [Requirement("RH5104-011")]
    public async Task NoFixIsOfferedBehindAnyCodeInFrontOfADirective(string members)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed($"class C\n{{\n{members}\n}}");
    }

    /// <summary>
    /// Verifies that no fix is offered behind a multi-line raw string that ends on the line of the comment and the directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5104-011")]
    public async Task NoFixIsOfferedBehindARawStringThatEndsOnTheLineOfTheComment()
    {
        const string source = """"
                              class C
                              {
                                  void M(int a)
                                  {
                                      a = """
                                          text
                                          """.Length; {|RH5104:/** x */|} #pragma warning disable CS0618
                                  }
                              }
                              """";

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(source);
    }

    /// <summary>
    /// Verifies that no fix is offered behind code outside a type, also when the directive ends the file
    /// </summary>
    /// <param name="source">Source text with the comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C\n{ {|RH5104:/** x */|} #pragma warning disable CS0618\n}", DisplayName = "Opening brace of a type")]
    [DataRow("#region R\nclass C\n{\n} {|RH5104:/** x */|} #endregion", DisplayName = "Closing brace of a type in front of the end of a region at the end of the file")]
    [DataRow("#if !NEVER\nclass C\n{\n} {|RH5104:/** x */|} #endif", DisplayName = "Closing brace of a type in front of an endif at the end of the file")]
    [DataRow("using System; {|RH5104:/** x */|} #pragma warning disable CS0618\nusing System.Text;", DisplayName = "Using directive")]
    [Requirement("RH5104-011")]
    public async Task NoFixIsOfferedBehindATypeOrAUsingDirectiveInFrontOfADirective(string source)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(source);
    }

    /// <summary>
    /// Verifies that no fix is offered behind a top-level statement
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-011")]
    public async Task NoFixIsOfferedBehindATopLevelStatementInFrontOfADirective(string endOfLine)
    {
        const string source = """
                              System.Console.WriteLine(); {|RH5104:/** x */|} #pragma warning disable CS0618
                              System.Console.WriteLine();
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine),
                                       test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies that Fix All moves the comments in front of a directive one after another, and the last one, which alone
    /// separates the code from the directive, stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-011")]
    public async Task OnlyTheLastOfThreeCommentsInFrontOfADirectiveStays(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++; {|RH5104:/** x */|} {|RH5104:/** y */|} {|RH5104:/** z */|} #pragma warning disable CS0618
                                  }
                              }
                              """;
        const string firstResult = """
                                   class C
                                   {
                                       void M(int a)
                                       {
                                           /** x */
                                           a++; {|RH5104:/** y */|} {|RH5104:/** z */|} #pragma warning disable CS0618
                                       }
                                   }
                                   """;
        const string secondResult = """
                                    class C
                                    {
                                        void M(int a)
                                        {
                                            /** x */
                                            /** y */
                                            a++; {|RH5104:/** z */|} #pragma warning disable CS0618
                                        }
                                    }
                                    """;

        await VerifyEachFixAllApplicationWithEndOfLine([source, firstResult, secondResult], endOfLine);
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(secondResult);
    }

    /// <summary>
    /// Verifies that a <c>/* */</c> comment is moved, and the <c>/** */</c> comment between it and the directive stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-011")]
    public async Task AnOrdinaryCommentInFrontOfTheLastCommentBeforeADirectiveIsMoved(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++; {|RH5104:/* x */|} {|RH5104:/** y */|} #pragma warning disable CS0618
                                  }
                              }
                              """;
        const string firstResult = """
                                   class C
                                   {
                                       void M(int a)
                                       {
                                           /* x */
                                           a++; {|RH5104:/** y */|} #pragma warning disable CS0618
                                       }
                                   }
                                   """;

        await VerifyEachFixAllApplicationWithEndOfLine([source, firstResult], endOfLine);
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(firstResult);
    }

    /// <summary>
    /// Verifies that a comment in front of the code is moved, and the one between the code and the directive stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-011")]
    public async Task ACommentInFrontOfTheCodeIsMovedAndTheOneInFrontOfTheDirectiveStays(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      {|RH5104:/** x */|} a++; {|RH5104:/** y */|} #pragma warning disable CS0618
                                  }
                              }
                              """;
        const string firstResult = """
                                   class C
                                   {
                                       void M(int a)
                                       {
                                           /** x */
                                           a++; {|RH5104:/** y */|} #pragma warning disable CS0618
                                       }
                                   }
                                   """;

        await VerifyEachFixAllApplicationWithEndOfLine([source, firstResult], endOfLine);
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(firstResult);
    }

    /// <summary>
    /// Verifies that a comment on two lines that ends in front of the code is moved, and the one between the code and the
    /// directive stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-007")]
    [Requirement("RH5104-011")]
    public async Task ACommentThatEndsInFrontOfTheCodeIsMovedAndTheOneInFrontOfTheDirectiveStays(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      {|RH5104:/* p
                                         q */|} a++; {|RH5104:/** x */|} #pragma warning disable CS0618
                                  }
                              }
                              """;
        const string firstResult = """
                                   class C
                                   {
                                       void M(int a)
                                       {
                                           /* p
                                              q */
                                           a++; {|RH5104:/** x */|} #pragma warning disable CS0618
                                       }
                                   }
                                   """;

        await VerifyEachFixAllApplicationWithEndOfLine([source, firstResult], endOfLine);
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(firstResult);
    }

    /// <summary>
    /// Verifies that one Fix All application moves every comment whose removal leaves no directive behind code, and the comment
    /// that then stands alone between the code and a directive stays reported without a fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-004")]
    [Requirement("RH5104-011")]
    public async Task SpecExampleCommentsThatLeaveTheDirectiveBehindNoCodeAreMoved(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++; {|RH5104:/** one
                                          two */|} #pragma warning disable CS0618
                                      a++; {|RH5104:/** three */|}
                              #pragma warning restore CS0618
                                      a++; {|RH5104:/** four */|} {|RH5104:/** five */|} #region R
                                      #endregion
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a)
                                       {
                                           /** one
                                               two */
                                           a++;
                                           #pragma warning disable CS0618
                                           /** three */
                                           a++;
                                   #pragma warning restore CS0618
                                           /** four */
                                           a++; {|RH5104:/** five */|} #region R
                                           #endregion
                                       }
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test =>
                     {
                         // The comment that stays is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 3;
                         test.NumberOfFixAllIterations = 1;
                     });
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(fixedSource);
    }

    /// <summary>
    /// Verifies that a comment that spans lines is moved, because its line break keeps the directive on a line of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-004")]
    [Requirement("RH5104-011")]
    public async Task ACommentThatSpansLinesInFrontOfADirectiveIsMoved(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++; {|RH5104:/** x
                                          y */|} #pragma warning disable CS0618
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a)
                                       {
                                           /** x
                                               y */
                                           a++;
                                           #pragma warning disable CS0618
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment on one line is moved when the directive stands on the next line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-004")]
    [Requirement("RH5104-011")]
    public async Task ACommentWithTheDirectiveOnTheNextLineIsMoved(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++; {|RH5104:/** x */|}
                              #pragma warning disable CS0618
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a)
                                       {
                                           /** x */
                                           a++;
                                   #pragma warning disable CS0618
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that both comments are moved when the last one in front of the directive spans lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-004")]
    [Requirement("RH5104-011")]
    public async Task ACommentInFrontOfOneThatSpansLinesAndADirectiveIsMovedToo(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++; {|RH5104:/** x */|} {|RH5104:/** y
                                          z */|} #pragma warning disable CS0618
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a)
                                       {
                                           /** x */
                                           /** y
                                               z */
                                           a++;
                                           #pragma warning disable CS0618
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine, test => test.NumberOfFixAllIterations = 2);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment that spans lines is moved when another comment stands behind it on the line of the
    /// directive, which then shares its line with no code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-004")]
    [Requirement("RH5104-011")]
    public async Task ADocumentationCommentThatSpansLinesIsMovedFromTheCommentOnTheLineOfTheDirective(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++; {|RH5104:/** x
                                          y */|} /** z */ #pragma warning disable CS0618
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a)
                                       {
                                           /** x
                                               y */
                                           a++;
                                           /** z */ #pragma warning disable CS0618
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a <c>/* */</c> comment that spans lines is moved when another comment stands behind it on the line of the
    /// directive, which then shares its line with no code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-004")]
    [Requirement("RH5104-011")]
    public async Task AnOrdinaryCommentThatSpansLinesIsMovedFromTheCommentOnTheLineOfTheDirective(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++; {|RH5104:/* x
                                          y */|} /** z */ #pragma warning disable CS0618
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a)
                                       {
                                           /* x
                                               y */
                                           a++;
                                           /** z */ #pragma warning disable CS0618
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that three comments of different kinds are moved when the directive stands on a later line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5104-004")]
    [Requirement("RH5104-011")]
    public async Task CommentsWithTheDirectiveBehindABlankLineAreMoved(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++; {|RH5104:/** x */|} {|RH5104:/* y */|} {|RH5104:/// z|}

                              #pragma warning disable CS0618
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a)
                                       {
                                           /** x */
                                           /* y */
                                           /// z
                                           a++;

                                   #pragma warning disable CS0618
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine, test => test.NumberOfFixAllIterations = 3);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++; {|#0:/** x */|}
                                #pragma warning disable CS0618
                                        a++; {|#1:/** y */|}
                                #pragma warning restore CS0618
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         /** x */
                                         a++;
                                 #pragma warning disable CS0618
                                         /** y */
                                         a++;
                                 #pragma warning restore CS0618
                                     }
                                 }
                                 """;

        return new FixAllScenario(testCode, fixedCode, Diagnostics(RH5104CommentsMustBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
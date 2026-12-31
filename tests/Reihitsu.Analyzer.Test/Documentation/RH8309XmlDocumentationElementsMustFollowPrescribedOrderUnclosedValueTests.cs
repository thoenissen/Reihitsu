using System;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Documentation;
using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Test methods for <see cref="RH8309XmlDocumentationElementsMustFollowPrescribedOrderCodeFixProvider"/> on comments with an attribute value whose quote is not closed, or whose
/// tag the parser completes in another way
/// </summary>
[TestClass]
public class RH8309XmlDocumentationElementsMustFollowPrescribedOrderUnclosedValueTests : BatchCodeFixTestsBase<RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer, RH8309XmlDocumentationElementsMustFollowPrescribedOrderCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: no code fix is offered when it would move an attribute value of a <c>///</c>
    /// comment that runs to the end of the comment, in the reported element, in a custom element behind it, or in a
    /// <c>cref</c> value with a prefix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-010")]
    public async Task VerifySpecificationExampleWithholdsFixThatWouldMoveAnUnclosedValue(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <returns>R</returns>
                                  /// {|RH8309:<summary x="1 the text
                              |}    int Run()
                                  {
                                      return 1;
                                  }

                                  /// <returns>R</returns>
                                  /// {|RH8309:<summary>S</summary>|}
                                  /// <custom x='1 the text
                                  int Stop()
                                  {
                                      return 1;
                                  }

                                  /// <remarks>R</remarks>
                                  /// {|RH8309:<exception cref="T:System.Exception the text
                              |}    int Wait()
                                  {
                                      return 1;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: no code fix is offered when it would move an attribute value of a <c>/** */</c>
    /// comment that runs to the end of the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-010")]
    public async Task VerifySpecificationExampleWithholdsFixThatWouldMoveAnUnclosedValueOfADelimitedComment(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /** <returns>R</returns> {|RH8309:<summary x="1 the text |}*/
                                  int Run()
                                  {
                                      return 1;
                                  }

                                  /**
                                   * <returns>R</returns>
                                   * {|RH8309:<summary x="1 the text
                              |}     */
                                  int Stop()
                                  {
                                      return 1;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: no code fix is offered when it would move an attribute value that a typographic
    /// quote opens, because a typographic quote does not close it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-010")]
    public async Task VerifySpecificationExampleWithholdsFixThatWouldMoveAValueWithTypographicQuotes(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <returns>R</returns>
                                  /// {|RH8309:<summary x=“1”>S</summary>
                              |}    int Run()
                                  {
                                      return 1;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: the fix sorts the elements in front of an element whose unclosed attribute value
    /// runs to the end of the comment, when that element keeps its position
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-004")]
    [Requirement("RH8309-010")]
    public async Task VerifySpecificationExampleSortsElementsInFrontOfAnUnclosedValueThatKeepsItsPosition(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <returns>R</returns>
                                  /// {|RH8309:<summary>S</summary>|}
                                  /// <remarks x="1 the text
                                  int Run()
                                  {
                                      return 1;
                                  }

                                  /** <returns>R</returns> {|RH8309:<summary>S</summary>|} <remarks x="1 the text */
                                  int Stop()
                                  {
                                      return 1;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>S</summary>
                                       /// <returns>R</returns>
                                       /// <remarks x="1 the text
                                       int Run()
                                       {
                                           return 1;
                                       }

                                       /** <summary>S</summary> <returns>R</returns> <remarks x="1 the text */
                                       int Stop()
                                       {
                                           return 1;
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: the fix moves an unclosed <c>name</c> and <c>cref</c> value that ends on its own
    /// line, a value without an opening quote, and a closed value with a <c>&lt;</c> and a <c>&gt;</c> in it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-004")]
    [Requirement("RH8309-010")]
    public async Task VerifySpecificationExampleMovesValuesThatDoNotRunToTheEndOfTheComment(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <returns>R</returns>
                                  /// {|RH8309:<param name="a the text|}
                                  int Run(int a)
                                  {
                                      return a;
                                  }

                                  /// <remarks>R</remarks>
                                  /// {|RH8309:<exception cref="C the text|}
                                  int Stop()
                                  {
                                      return 1;
                                  }

                                  /// <returns>R</returns>
                                  /// {|RH8309:<summary x=1 the text|}
                                  int Wait()
                                  {
                                      return 1;
                                  }

                                  /// <returns>R</returns>
                                  /// {|RH8309:<summary x="a<b>c">S</summary>|}
                                  int Read()
                                  {
                                      return 1;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <param name="a the text
                                       /// <returns>R</returns>
                                       int Run(int a)
                                       {
                                           return a;
                                       }

                                       /// <exception cref="C the text
                                       /// <remarks>R</remarks>
                                       int Stop()
                                       {
                                           return 1;
                                       }

                                       /// <summary x=1 the text
                                       /// <returns>R</returns>
                                       int Wait()
                                       {
                                           return 1;
                                       }

                                       /// <summary x="a<b>c">S</summary>
                                       /// <returns>R</returns>
                                       int Read()
                                       {
                                           return 1;
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that no code fix is offered for a reported last element whose attribute value has an opening quote
    /// without a closing one, whatever the value holds and whichever attributes stand in front of it
    /// </summary>
    /// <param name="element">The reported element, up to the end of the comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<summary x='1 the text")]
    [DataRow("<summary x=\"1>S</summary>")]
    [DataRow("<summary x=\"1/>")]
    [DataRow("<summary x=\"")]
    [DataRow("<summary x=\"1 <b")]
    [DataRow("<summary name=\"a the text")]
    [DataRow("<summary cref=\"T:System.Exception the text")]
    [DataRow("<include file=\"a.xml path='x'/>")]
    [DataRow("<param name=\"a\" x=\"1 the text")]
    [Requirement("RH8309-010")]
    public async Task VerifyNoCodeFixForReportedElementWithAnUnclosedValue(string element)
    {
        await VerifyNoCodeFixForReportedElement(element);
    }

    /// <summary>
    /// Verifies that no code fix is offered for a reported last element whose attribute value has an opening quote
    /// without a closing one, when the comment goes on behind the line of the value
    /// </summary>
    /// <param name="element">The reported element, up to the end of the comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<summary x=\"1 the text\n    /// goes on\n    /// <remarks>Z</remarks>")]
    [DataRow("<summary x=\"1 the text\n    ///")]
    [Requirement("RH8309-010")]
    public async Task VerifyNoCodeFixForReportedElementWithAnUnclosedValueInFrontOfFurtherLines(string element)
    {
        await VerifyNoCodeFixForReportedElement(element);
    }

    /// <summary>
    /// Verifies that no code fix is offered for a reported last element whose attribute value has a typographic opening
    /// or closing quote, which does not close the value
    /// </summary>
    /// <param name="element">The reported element, up to the end of the comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<summary x=“1 the text")]
    [DataRow("<summary x=”1 the text")]
    [DataRow("<summary x=‘1’>S</summary>")]
    [DataRow("<summary x=’1’>S</summary>")]
    [DataRow("<summary x= “1”>S</summary>")]
    [DataRow("<summary x=“")]
    [DataRow("<include file=“a.xml” path=“x”/>")]
    [DataRow("<summary x=\"1”>S</summary>")]
    [Requirement("RH8309-010")]
    public async Task VerifyNoCodeFixForReportedElementWithAnUnclosedTypographicValue(string element)
    {
        await VerifyNoCodeFixForReportedElement(element);
    }

    /// <summary>
    /// Verifies that no code fix is offered when the unclosed value stands in an element that is not the reported one but
    /// moves as well: another element of the order, one of the same kind included, or a custom element, in both comment forms
    /// </summary>
    /// <param name="lines">The comment lines, with markup for the reported element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// <remarks>R</remarks>\n    /// {|RH8309:<summary>S</summary>|}\n    /// <returns x=\"1 the text")]
    [DataRow("/// <remarks>R</remarks>\n    /// {|RH8309:<summary>S</summary>|}\n    /// <summary x=\"1 the text")]
    [DataRow("/// <remarks>R</remarks>\n    /// {|RH8309:<summary>S</summary>|}\n    /// <returns>R</returns>\n    /// <first/>\n    /// <custom x=\"1 the text")]
    [DataRow("/** <remarks>R</remarks> {|RH8309:<summary>S</summary>|} <custom x=\"1 the text */")]
    [DataRow("/**\n       <remarks>R</remarks>\n       {|RH8309:<summary>S</summary>|}\n       <returns x='1 the text\n    */")]
    [DataRow("/// <remarks>R</remarks>\n    /// {|RH8309:<summary>S</summary>|}\n    /// <custom x=“1”/>")]
    [DataRow("/** <remarks>R</remarks> {|RH8309:<summary>S</summary>|} <returns x=“1”>R</returns> */")]
    [DataRow("/**\n     * <remarks>R</remarks>\n     * {|RH8309:<summary>S</summary>|}\n     * <returns x=“1 the text\n     */")]
    [Requirement("RH8309-010")]
    public async Task VerifyNoCodeFixWhenAnotherElementThatMovesHasAnUnclosedValue(string lines)
    {
        const string source = """
                              class C
                              {
                                  Comment
                                  int Run(int a) => a;
                              }
                              """;

        var sourceWithComment = source.Replace("Comment", lines, StringComparison.Ordinal);

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(sourceWithComment, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(sourceWithComment, "\r\n"));
    }

    /// <summary>
    /// Verifies that no code fix is offered when a quote is closed by the first quote of a later element, whose own value then
    /// stays unclosed
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-010")]
    public async Task VerifyNoCodeFixWhenALaterQuoteClosesTheFirstOne(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>Q</remarks>
                                  /// {|RH8309:<returns x="1>R</returns>
                                  /// <param name="a">P</param>
                              |}    int Run(int a) => a;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no code fix is offered in front of a declaration on one line, where a moved unclosed value would turn the
    /// declaration into comment text without a compiler error
    /// </summary>
    /// <param name="start">The code in front of the comment</param>
    /// <param name="end">The declaration on its line, and the code behind it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C\n{\n", "int A;\n\n    int B;\n}")]
    [DataRow("", "public class D { }")]
    [DataRow("enum E\n{\n", "A,\n\n    B\n}")]
    [Requirement("RH8309-010")]
    [Requirement("SHARED-FIX-003")]
    public async Task VerifyNoCodeFixThatWouldTurnTheDeclarationIntoCommentText(string start, string end)
    {
        var source = $$"""
                       {{start}}    /// <remarks>R</remarks>
                           /// {|RH8309:<summary x="1 the text
                       |}    {{end}}
                       """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\r\n"));
    }

    /// <summary>
    /// Verifies that no code fix is offered when a comment or a directive stands between the unclosed value and the
    /// declaration, which moving the value would turn into comment text
    /// </summary>
    /// <param name="lines">The lines between the documentation comment and the declaration</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    // ordinary")]
    [DataRow("    /* ordinary */")]
    [DataRow("#pragma warning disable CS0168")]
    [DataRow("#if DEBUG\n    [System.Obsolete]\n#endif")]
    [Requirement("RH8309-010")]
    [Requirement("SHARED-FIX-003")]
    public async Task VerifyNoCodeFixThatWouldTurnACommentOrDirectiveIntoCommentText(string lines)
    {
        var source = $$"""
                       class C
                       {
                           /// <returns>R</returns>
                           /// {|RH8309:<summary x="1 the text
                       |}{{lines}}
                           int Run() => 0;
                       }
                       """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\r\n"));
    }

    /// <summary>
    /// Verifies that no code fix is offered for a first comment with an unclosed value that would move, when another
    /// documentation comment follows it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-010")]
    public async Task VerifyNoCodeFixForAnUnclosedValueInFrontOfALaterDocumentationComment(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <returns>R</returns>
                                  /// {|RH8309:<summary x="1 the text
                              |}
                                  /// <remarks>R</remarks>
                                  int Run() => 0;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix sorts the elements in front of an unclosed value in a custom element whose block keeps its
    /// position, and in an element of the same kind as the one that moves behind the reported one
    /// </summary>
    /// <param name="lastLines">The comment lines that keep their position</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// <remarks>Z</remarks>\n    /// <custom x=\"1 the text")]
    [DataRow("/// <returns x=\"1 the text")]
    [DataRow("/// <remarks x=“1”>K</remarks>")]
    [Requirement("RH8309-004")]
    [Requirement("RH8309-010")]
    public async Task VerifyFixSortsElementsInFrontOfABlockWithAnUnclosedValue(string lastLines)
    {
        var source = $$"""
                       class C
                       {
                           /// <returns>R</returns>
                           /// {|RH8309:<param name="a">A</param>|}
                           {{lastLines}}
                           int Run(int a) => a;
                       }
                       """;
        var fixedSource = $$"""
                            class C
                            {
                                /// <param name="a">A</param>
                                /// <returns>R</returns>
                                {{lastLines}}
                                int Run(int a) => a;
                            }
                            """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\n");
        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\r\n");
    }

    /// <summary>
    /// Verifies that the fix moves an element whose tag the parser completes, or whose attribute value starts with a
    /// typographic quote, when no attribute value with a quote in front of it runs to the end of the comment
    /// </summary>
    /// <param name="element">The reported element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<summary / the file")]
    [DataRow("<summary the text")]
    [DataRow("<summary x=")]
    [DataRow("<summary x=1\" the text")]
    [DataRow("<returns>R</returns")]
    [DataRow("<returns>R</returns x=\"1")]
    [DataRow("<summary x= 1 the text")]
    [DataRow("<summary x=“1\">S</summary>")]
    [DataRow("<param name=“a the text")]
    [DataRow("<exception cref=“T:System.Exception the text")]
    [Requirement("RH8309-004")]
    [Requirement("RH8309-010")]
    public async Task VerifyFixMovesATagTheParserCompletesWithoutAnUnclosedValue(string element)
    {
        var source = $$"""
                       class C
                       {
                           /// <remarks>X</remarks>
                           /// {|RH8309:{{element}}|}
                           int Run() => 0;
                       }
                       """;
        var fixedSource = $$"""
                            class C
                            {
                                /// {{element}}
                                /// <remarks>X</remarks>
                                int Run() => 0;
                            }
                            """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\n");
        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\r\n");
    }

    /// <summary>
    /// Verifies that fixing every diagnostic of a document sorts the comments around one with an unclosed value that would
    /// move, and leaves that comment and its declaration unchanged and reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8309-004")]
    [Requirement("RH8309-010")]
    public async Task VerifyFixAllSortsTheCommentsAroundAnUnclosedValue(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <returns>R</returns>
                                  /// {|RH8309:<summary>S</summary>|}
                                  int Run() => 0;

                                  /// <returns>R</returns>
                                  /// {|RH8309:<summary x="1 the text
                              |}    int Stop() => 0;

                                  /// <returns>R</returns>
                                  /// {|RH8309:<summary>S</summary>|}
                                  int Wait() => 0;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>S</summary>
                                       /// <returns>R</returns>
                                       int Run() => 0;

                                       /// <returns>R</returns>
                                       /// {|RH8309:<summary x="1 the text
                                   |}    int Stop() => 0;

                                       /// <summary>S</summary>
                                       /// <returns>R</returns>
                                       int Wait() => 0;
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that no code fix is offered for a reported last element, under LF and CRLF
    /// </summary>
    /// <param name="element">The reported element, up to the end of the comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyNoCodeFixForReportedElement(string element)
    {
        const string source = """
                              class C
                              {
                                  /// <returns>R</returns>
                                  /// {|RH8309:Element
                              |}    int Run(int a) => a;
                              }
                              """;

        var sourceWithElement = source.Replace("Element", element, StringComparison.Ordinal);

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(sourceWithElement, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(sourceWithElement, "\r\n"));
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string source = """
                              class C
                              {
                                  /// <returns>R</returns>
                                  /// {|#0:<summary>S</summary>|}
                                  /// <remarks x="1 the text
                                  int Run() => 0;

                                  /// <returns>R</returns>
                                  /// {|#1:<summary x=1 the text|}
                                  int Stop() => 0;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>S</summary>
                                       /// <returns>R</returns>
                                       /// <remarks x="1 the text
                                       int Run() => 0;

                                       /// <summary x=1 the text
                                       /// <returns>R</returns>
                                       int Stop() => 0;
                                   }
                                   """;

        return new FixAllScenario(source,
                                  fixedSource,
                                  Diagnostics(RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
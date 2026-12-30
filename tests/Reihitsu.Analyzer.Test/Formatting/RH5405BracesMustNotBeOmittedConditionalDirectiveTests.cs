using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5405BracesMustNotBeOmittedAnalyzer"/> and <see cref="RH5405BracesMustNotBeOmittedCodeFixProvider"/>
/// where a conditional directive stands in the header of the <c>if</c> or <c>else</c>, inside its body, or behind it
/// </summary>
[TestClass]
public class RH5405BracesMustNotBeOmittedConditionalDirectiveTests : BatchCodeFixTestsBase<RH5405BracesMustNotBeOmittedAnalyzer, RH5405BracesMustNotBeOmittedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: in front of an <c>#if</c>, the body that ends in an <c>if</c> gets no fix, and the body
    /// of that <c>if</c> keeps its fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task FixIsOfferedOnlyForTheInnerBodyInFrontOfAnIfDirective(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5405:if (b) {|RH5405:M(a, b);|}|}
                              #if X
                                          else M(b, a);
                              #endif
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(bool a, bool b)
                                       {
                                           if (a)
                                               if (b)
                                               {
                                                   M(a, b);
                                               }
                                   #if X
                                               else M(b, a);
                                   #endif
                                       }
                                   }
                                   """;

        await VerifyRemainingDiagnostics(ConvertEndOfLine(source, endOfLine), ConvertEndOfLine(fixedSource, endOfLine));
    }

    /// <summary>
    /// Verifies that the body of an <c>if</c> at the end of a loop keeps its fix in front of an <c>#if</c>, since the body itself
    /// ends in no <c>if</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task FixIsOfferedForTheInnerBodyOfALoopInFrontOfAnIfDirective(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          while (b)
                                              if (b)
                                                  {|RH5405:M(a, b);|}
                              #if X
                                              else
                                                  M(b, a);
                              #endif
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(bool a, bool b)
                                       {
                                           if (a)
                                               while (b)
                                                   if (b)
                                                   {
                                                       M(a, b);
                                                   }
                                   #if X
                                                   else
                                                       M(b, a);
                                   #endif
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that neither body of two nested <c>if</c> statements on one line gets a fix in front of an <c>#if</c>: the outer
    /// body ends in an <c>if</c>, and the inner <c>if</c> stands behind the header of the outer one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-003")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForNestedIfsOnOneLineInFrontOfAnIfDirective(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a) {|RH5405:if (b) {|RH5405:M(a, b);|}|}
                              #if X
                                      else M(b, a);
                              #endif
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a group in the header that ends the header in another build withholds the fix for the
    /// empty statement that is the body in this one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForAnEmptyStatementThatEndsACallInAnotherBuild(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool Log(bool a)
                                  {
                                      return a;
                                  }

                                  void M(bool a, bool b)
                                  {
                                      if (a
                              #if X
                                          ) Log(b
                              #endif
                                          ){|RH5405:;|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a conditional group in the header withholds the fix for the body of that <c>if</c> only;
    /// the body of its <c>else</c> and the body behind a header with a <c>#pragma</c> pair keep theirs
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task FixIsOfferedForTheElseBehindAHeaderWithAConditionalGroupAndForAHeaderWithAPragmaPair(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a
                              #if X
                                          && b
                              #endif
                                          )
                                          {|RH5405:M(a, b);|}
                                      else
                                          {|RH5405:M(b, a);|}

                                      if (a
                              #pragma warning disable CS0618
                                          && b
                              #pragma warning restore CS0618
                                          )
                                          {|RH5405:M(a, a);|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(bool a, bool b)
                                       {
                                           if (a
                                   #if X
                                               && b
                                   #endif
                                               )
                                               {|RH5405:M(a, b);|}
                                           else
                                           {
                                               M(b, a);
                                           }

                                           if (a
                                   #pragma warning disable CS0618
                                               && b
                                   #pragma warning restore CS0618
                                               )
                                           {
                                               M(a, a);
                                           }
                                       }
                                   }
                                   """;

        await VerifyRemainingDiagnostics(ConvertEndOfLine(source, endOfLine), ConvertEndOfLine(fixedSource, endOfLine));
    }

    /// <summary>
    /// Verifies that a conditional group in the header withholds the fix for a body on the last line of the header
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForABodyOnTheLastLineOfAHeaderWithAConditionalGroup(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a
                              #if X
                                          && b
                              #endif
                                          ) {|RH5405:M(a, b);|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a conditional group directly behind the <c>if</c> keyword stands in the header and withholds the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForAConditionalGroupDirectlyBehindTheIfKeyword(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if
                              #if X
                                          (b) M(b, b); if
                              #endif
                                          (a)
                                          {|RH5405:M(a, b);|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a conditional group in the condition of an <c>else if</c> withholds the fix for its body
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForAnElseIfWithAConditionalGroupInItsCondition(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (b)
                                      {
                                          M(a, a);
                                      }
                                      else if (a
                              #if X
                                               && b
                              #endif
                                               )
                                          {|RH5405:M(a, b);|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a conditional group in front of the <c>if</c>, which stands outside its header, keeps the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task FixIsOfferedForAnIfBehindAConditionalGroup(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                              #if X
                                      M(b, b);
                              #endif
                                      if (a)
                                          {|RH5405:M(a, b);|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(bool a, bool b)
                                       {
                                   #if X
                                           M(b, b);
                                   #endif
                                           if (a)
                                           {
                                               M(a, b);
                                           }
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a group that holds the <c>else</c> between two <c>if</c> statements keeps the fix for both bodies: neither ends
    /// in an <c>if</c>, and the group stands outside both headers
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task FixIsOfferedForBothIfsAroundAnElseInAConditionalGroup(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5405:M(a, b);|}
                              #if X
                                      else
                              #endif
                                      if (b)
                                          {|RH5405:M(b, a);|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(bool a, bool b)
                                       {
                                           if (a)
                                           {
                                               M(a, b);
                                           }
                                   #if X
                                           else
                                   #endif
                                           if (b)
                                           {
                                               M(b, a);
                                           }
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the body of the last <c>else if</c>, which ends in no <c>if</c> itself, keeps the fix in front of an <c>#if</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task FixIsOfferedForTheLastElseIfInFrontOfAnIfDirective(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                      {
                                          M(a, b);
                                      }
                                      else if (b)
                                          {|RH5405:M(b, a);|}
                              #if X
                                      else
                                          M(b, b);
                              #endif
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(bool a, bool b)
                                       {
                                           if (a)
                                           {
                                               M(a, b);
                                           }
                                           else if (b)
                                           {
                                               M(b, a);
                                           }
                                   #if X
                                           else
                                               M(b, b);
                                   #endif
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the body of an <c>else</c> that ends in no <c>if</c> keeps the fix in front of an <c>#if</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task FixIsOfferedForTheLastElseInFrontOfAnIfDirective(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                      {
                                          M(a, b);
                                      }
                                      else
                                          {|RH5405:M(b, a);|}
                              #if X
                                      M(b, b);
                              #endif
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(bool a, bool b)
                                       {
                                           if (a)
                                           {
                                               M(a, b);
                                           }
                                           else
                                           {
                                               M(b, a);
                                           }
                                   #if X
                                           M(b, b);
                                   #endif
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the single fixes and Fix All leave the body in front of the <c>#if</c> without braces, and brace the body
    /// inside it and the bodies beside it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task FixAllBracesTheBodiesInsideAndBesideABodyInFrontOfAnIfDirective(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5405:if (b) {|RH5405:M(a, b);|}|}
                              #if X
                                          else M(b, a);
                              #endif

                                      if (b)
                                          {|RH5405:M(b, a);|}

                                      if (a)
                                          {|RH5405:M(b, b);|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(bool a, bool b)
                                       {
                                           if (a)
                                               if (b)
                                               {
                                                   M(a, b);
                                               }
                                   #if X
                                               else M(b, a);
                                   #endif

                                           if (b)
                                           {
                                               M(b, a);
                                           }

                                           if (a)
                                           {
                                               M(b, b);
                                           }
                                       }
                                   }
                                   """;

        await VerifyRemainingDiagnostics(ConvertEndOfLine(source, endOfLine), ConvertEndOfLine(fixedSource, endOfLine));
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies the diagnostics marked in the source, and that the single fixes, applied one after another, and Fix All give the
    /// expected text, in which the diagnostics whose fix is withheld are marked
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text, with markup for every remaining diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyRemainingDiagnostics(string source, string fixedSource)
    {
        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        if (a)
                                            {|#0:M(a, b);|}
                                #if X
                                        M(b, b);
                                #endif

                                        if (b)
                                            {|#1:M(b, a);|}
                                #if X
                                        M(a, a);
                                #endif
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, bool b)
                                     {
                                         if (a)
                                         {
                                             M(a, b);
                                         }
                                 #if X
                                         M(b, b);
                                 #endif

                                         if (b)
                                         {
                                             M(b, a);
                                         }
                                 #if X
                                         M(a, a);
                                 #endif
                                     }
                                 }
                                 """;

        // An #if stands behind each body, and the bodies end in statements it cannot continue, so both fixes stay available
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5405BracesMustNotBeOmittedAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5407UseBracesConsistentlyAnalyzer"/> and <see cref="RH5407UseBracesConsistentlyCodeFixProvider"/>
/// where a conditional directive stands in the header of the <c>if</c> or <c>else</c>, inside its body, or behind it
/// </summary>
[TestClass]
public class RH5407UseBracesConsistentlyConditionalDirectiveTests : BatchCodeFixTestsBase<RH5407UseBracesConsistentlyAnalyzer, RH5407UseBracesConsistentlyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: a <c>try</c> as the body of an <c>if</c> gets no fix where an <c>#if</c> stands between
    /// it and the <c>else</c> of the same statement
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForATryInFrontOfAnIfDirectiveAndTheElse(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5407:try
                                          {
                                              M(a, b);
                                          }
                                          catch (System.IO.IOException)
                                          {
                                          }|}
                              #if X
                                          finally
                                          {
                                              M(b, b);
                                          }
                              #endif
                                      else
                                      {
                                          M(b, a);
                                      }
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the body of an <c>else</c> that ends in an <c>if</c> without <c>else</c> gets no fix in front of an <c>#if</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForAnElseBodyThatEndsInAnIfInFrontOfAnIfDirective(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                      {
                                          M(b, a);
                                      }
                                      else
                                          {|RH5407:while (a)
                                              if (b)
                                              {
                                                  M(a, b);
                                              }|}
                              #if X
                                              else
                                              {
                                                  M(b, b);
                                              }
                              #endif
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a <c>try</c> as the body of an <c>else</c> gets no fix in front of an <c>#if</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForATryAsTheBodyOfAnElseInFrontOfAnIfDirective(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                      {
                                          M(b, a);
                                      }
                                      else
                                          {|RH5407:try
                                          {
                                              M(a, b);
                                          }
                                          catch (System.IO.IOException)
                                          {
                                          }|}
                              #if X
                                          finally
                                          {
                                              M(b, b);
                                          }
                              #endif
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a conditional group inside the body of an <c>else</c> withholds the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForAnElseBodyWithAConditionalGroupInside(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                      {
                                          M(b, a);
                                      }
                                      else
                                          {|RH5407:M(a,
                              #if !X
                                            b
                              #else
                                            a
                              #endif
                                            );|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the body of an <c>else</c> that ends in neither an <c>if</c> nor a <c>try</c> keeps the fix in front of an
    /// <c>#if</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task FixIsOfferedForAnElseBodyInFrontOfAnIfDirective(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                      {
                                          M(b, a);
                                      }
                                      else
                                          {|RH5407:M(a, b);|}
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
                                               M(b, a);
                                           }
                                           else
                                           {
                                               M(a, b);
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
    /// Verifies that conditional groups in the condition and in the body of the <c>if</c> stand outside the header of its
    /// <c>else</c> and keep the fix for the body of the <c>else</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task FixIsOfferedForAnElseBodyBehindAnIfWithConditionalGroupsInItsHeaderAndItsBody(string endOfLine)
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
                                      {
                              #if X
                                          M(b, b);
                              #endif
                                          M(b, a);
                                      }
                                      else
                                          {|RH5407:M(a, b);|}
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
                                           {
                                   #if X
                                               M(b, b);
                                   #endif
                                               M(b, a);
                                           }
                                           else
                                           {
                                               M(a, b);
                                           }
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a conditional group in the body of the <c>else</c> keeps the fix for the body of the <c>if</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task FixIsOfferedForAnIfBodyInFrontOfAnElseWithAConditionalGroupInItsBody(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5407:M(a, b);|}
                                      else
                                      {
                              #if X
                                          M(b, b);
                              #endif
                                          M(b, a);
                                      }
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
                                   #if X
                                               M(b, b);
                                   #endif
                                               M(b, a);
                                           }
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the single fixes and Fix All leave the body in front of the <c>#if</c> as written and reported, and brace the
    /// bodies beside it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task FixAllBracesTheElseBodiesBesideOneInFrontOfAnIfDirective(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                      {
                                          M(b, a);
                                      }
                                      else
                                          {|RH5407:try
                                          {
                                              M(a, b);
                                          }
                                          catch (System.IO.IOException)
                                          {
                                          }|}
                              #if X
                                          finally
                                          {
                                              M(b, b);
                                          }
                              #endif

                                      if (b)
                                      {
                                          M(b, a);
                                      }
                                      else
                                          {|RH5407:M(a, b);|}

                                      if (a == b)
                                      {
                                          M(b, a);
                                      }
                                      else
                                          {|RH5407:M(b, b);|}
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
                                               M(b, a);
                                           }
                                           else
                                               {|RH5407:try
                                               {
                                                   M(a, b);
                                               }
                                               catch (System.IO.IOException)
                                               {
                                               }|}
                                   #if X
                                               finally
                                               {
                                                   M(b, b);
                                               }
                                   #endif

                                           if (b)
                                           {
                                               M(b, a);
                                           }
                                           else
                                           {
                                               M(a, b);
                                           }

                                           if (a == b)
                                           {
                                               M(b, a);
                                           }
                                           else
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
                                        {
                                            M(b, b);
                                        }
                                        else
                                            {|#0:M(a, b);|}
                                #if X
                                        M(b, b);
                                #endif

                                        if (b)
                                        {
                                            M(b, b);
                                        }
                                        else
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
                                             M(b, b);
                                         }
                                         else
                                         {
                                             M(a, b);
                                         }
                                 #if X
                                         M(b, b);
                                 #endif

                                         if (b)
                                         {
                                             M(b, b);
                                         }
                                         else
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
                                  Diagnostics(RH5407UseBracesConsistentlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
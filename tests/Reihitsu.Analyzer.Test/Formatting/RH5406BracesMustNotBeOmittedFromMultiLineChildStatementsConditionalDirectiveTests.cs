using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzer"/> and <see cref="RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsCodeFixProvider"/>
/// where a conditional directive stands in the header of the <c>if</c> or <c>else</c>, inside its body, or behind it
/// </summary>
[TestClass]
public class RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests : BatchCodeFixTestsBase<RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzer, RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that a body that ends in an <c>if</c> without <c>else</c> gets no fix in front of an <c>#if</c>, whose <c>else</c>
    /// the closing brace would give to the outer <c>if</c> in another build
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForABodyThatEndsInAnIfInFrontOfAnIfDirective(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5406:if (b)
                                          {
                                              M(a, b);
                                          }|}
                              #if X
                                          else
                                          {
                                              M(b, a);
                                          }
                              #endif
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: an <c>#if</c> directly behind a body that ends in an <c>if</c> without <c>else</c>, or in
    /// a <c>try</c>, withholds the fix, whatever the group contains
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForBodiesThatEndInAnIfOrATryInFrontOfAnIfDirective(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5406:if (b)
                                          {
                                              M(a, b);
                                          }|}
                              #if X
                                          else
                                          {
                                              M(b, a);
                                          }
                              #endif

                                      if (b)
                                          {|RH5406:while (a)
                                              try
                                              {
                                                  M(a, b);
                                              }
                                              catch (System.IO.IOException)
                                              {
                                              }|}
                              #if X
                                              finally
                                              {
                                                  M(b, a);
                                              }
                              #endif

                                      if (b)
                                          {|RH5406:if (a)
                                          {
                                              M(b, b);
                                          }|}
                              #if X
                                      M(a, a);
                              #endif
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that an <c>#if</c> whose code the build compiles withholds the fix as one whose code it leaves out does
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedInFrontOfAGroupTheBuildCompiles(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5406:if (b)
                                          {
                                              M(a, b);
                                          }|}
                              #if !X
                                      M(a, a);
                              #endif
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that an empty conditional group behind a body that ends in an <c>if</c> withholds the fix, since its contents are
    /// not read
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedInFrontOfAnEmptyGroup(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5406:if (b)
                                          {
                                              M(a, b);
                                          }|}
                              #if X
                              #endif
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment, a <c>#pragma</c>, a <c>#region</c>, or a blank line between the body and the <c>#if</c> does not
    /// hide the <c>#if</c>
    /// </summary>
    /// <param name="trivia">Trivia between the last token of the body and the line break in front of the <c>#if</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" // c")]
    [DataRow(" /* c */")]
    [DataRow(" /** c */")]
    [DataRow("\n            // c")]
    [DataRow("\n            /* c */")]
    [DataRow("\n            /** c */")]
    [DataRow("\n            /// c")]
    [DataRow("\n#pragma warning disable CS0618")]
    [DataRow("\n#region R\n#endregion")]
    [DataRow("\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedWhereTriviaStandsInFrontOfTheIfDirective(string trivia)
    {
        var source = $$"""
                       class C
                       {
                           void M(bool a, bool b)
                           {
                               if (a)
                                   {|RH5406:if (b)
                                   {
                                       M(a, b);
                                   }|}{{trivia}}
                       #if X
                                   else
                                   {
                                       M(b, a);
                                   }
                       #endif
                           }
                       }
                       """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
        }
    }

    /// <summary>
    /// Verifies that a body whose <c>else if</c> has no <c>else</c> gets no fix in front of an <c>#if</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForAnElseIfLadderThatEndsInAnIfWithoutElse(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5406:if (b)
                                          {
                                              M(a, b);
                                          }
                                          else if (a == b)
                                          {
                                              M(b, b);
                                          }|}
                              #if X
                                          else
                                          {
                                              M(b, a);
                                          }
                              #endif
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a body of every kind that ends with an embedded statement counts as ending in the <c>if</c> it holds, so it
    /// gets no fix in front of an <c>#if</c>
    /// </summary>
    /// <param name="header">Header of the statement around the inner <c>if</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("while (a)")]
    [DataRow("for (var i = 0; i < 3; i++)")]
    [DataRow("foreach (var x in new[] { a, b })")]
    [DataRow("foreach (var (x, y) in new[] { (a, b) })")]
    [DataRow("using (new System.IO.MemoryStream())")]
    [DataRow("lock (this)")]
    [DataRow("fixed (char* p = \"a\")")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForAStatementWhoseOwnBodyEndsInAnIf(string header)
    {
        var source = $$"""
                       class C
                       {
                           unsafe void M(bool a, bool b)
                           {
                               if (a)
                                   {|RH5406:{{header}}
                                       if (b)
                                           M(a, b);|}
                       #if X
                                       else
                                           M(b, a);
                       #endif
                           }
                       }
                       """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine), test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject));
        }
    }

    /// <summary>
    /// Verifies that a body that is an <c>if</c> with an <c>else</c> gets no fix in front of an <c>#if</c> where that <c>else</c>
    /// ends in an <c>if</c> without one, and neither does the body of that <c>else</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForAnIfWhoseElseEndsInAnIf(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5406:if (a == b)
                                              M(b, b);
                                          else
                                              {|RH5406:while (b)
                                                  if (b)
                                                      M(a, b);|}|}
                              #if X
                                                  else
                                                      M(b, a);
                              #endif
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a <c>try</c> with a <c>catch</c> gets no fix in front of an <c>#if</c> that holds its <c>finally</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForATryInFrontOfAnUncompiledFinally(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5406:try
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
    /// Verifies that a <c>try</c> with a <c>catch</c> gets no fix in front of an <c>#if</c> that holds a further <c>catch</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForATryInFrontOfAnUncompiledCatch(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5406:try
                                          {
                                              M(a, b);
                                          }
                                          catch (System.IO.IOException)
                                          {
                                          }|}
                              #if X
                                          catch (System.ArgumentException)
                                          {
                                          }
                              #endif
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a <c>try</c> with a <c>finally</c>, which no code can continue, gets no fix in front of an <c>#if</c> either
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForATryWithAFinallyInFrontOfAnIfDirective(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5406:try
                                          {
                                              M(a, b);
                                          }
                                          finally
                                          {
                                              M(b, a);
                                          }|}
                              #if X
                                      M(b, b);
                              #endif
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a <c>try</c> that is the body of an <c>else</c> gets no fix in front of an <c>#if</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForATryAsTheBodyOfAnElse(string endOfLine)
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
                                          {|RH5406:try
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
    /// Verifies the specification example: an <c>#if</c> behind a body that ends in an <c>if</c> with an <c>else</c>, and an
    /// <c>#else</c> behind a body whose group starts in front of it, keep the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task FixIsOfferedInFrontOfAnIfDirectiveBehindAnElseAndInFrontOfTheElseDirectiveOfTheOwnGroup(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5406:if (b)
                                              M(a, b);
                                          else
                                              M(b, a);|}
                              #if X
                                      M(b, b);
                              #endif

                              #if !X
                                      if (b)
                                          {|RH5406:while (a)
                                              if (b)
                                                  M(a, a);|}
                              #else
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
                                               if (b)
                                                   M(a, b);
                                               else
                                                   M(b, a);
                                           }
                                   #if X
                                           M(b, b);
                                   #endif

                                   #if !X
                                           if (b)
                                           {
                                               while (a)
                                                   if (b)
                                                       M(a, a);
                                           }
                                   #else
                                           M(b, b);
                                   #endif
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that an <c>#if</c> nested in a later branch of the group that starts in front of the body does not withhold the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task FixIsOfferedWhereALaterBranchOfTheOwnGroupHoldsANestedIfDirective(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                              #if !X
                                      if (b)
                                          {|RH5406:while (a)
                                              if (b)
                                                  M(a, a);|}
                              #else
                              #if Y
                                      M(b, b);
                              #endif
                              #endif
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(bool a, bool b)
                                       {
                                   #if !X
                                           if (b)
                                           {
                                               while (a)
                                                   if (b)
                                                       M(a, a);
                                           }
                                   #else
                                   #if Y
                                           M(b, b);
                                   #endif
                                   #endif
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the <c>#elif</c> and the <c>#endif</c> of a group that starts in front of the body do not withhold the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task FixIsOfferedInFrontOfTheElifAndTheEndIfDirectiveOfTheOwnGroup(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                              #if !X
                                      if (b)
                                          {|RH5406:while (a)
                                              if (b)
                                                  M(a, a);|}
                              #elif Y
                                      M(b, b);
                              #endif

                                      M(a, b);

                              #if !X
                                      if (b)
                                          {|RH5406:while (a)
                                              if (b)
                                                  M(a, a);|}
                              #endif
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(bool a, bool b)
                                       {
                                   #if !X
                                           if (b)
                                           {
                                               while (a)
                                                   if (b)
                                                       M(a, a);
                                           }
                                   #elif Y
                                           M(b, b);
                                   #endif

                                           M(a, b);

                                   #if !X
                                           if (b)
                                           {
                                               while (a)
                                                   if (b)
                                                       M(a, a);
                                           }
                                   #endif
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a further <c>#if</c> behind the <c>#endif</c> of the group that starts in front of the body withholds the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedWhereAFurtherGroupStartsBehindTheOwnGroup(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                              #if !X
                                      if (b)
                                          {|RH5406:while (a)
                                              if (b)
                                                  M(a, a);|}
                              #endif
                              #if Y
                                              else M(a, b);
                              #endif
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that an <c>#if</c> nested in the branch that holds the body, directly behind the body, withholds the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedWhereANestedGroupStartsDirectlyBehindTheBody(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                              #if !X
                                      if (b)
                                          {|RH5406:while (a)
                                              if (b)
                                                  M(a, a);|}
                              #if Y
                                              else M(a, b);
                              #endif
                              #else
                                      M(b, b);
                              #endif
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a directive that is not conditional behind a body that ends in an <c>if</c> keeps the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task FixIsOfferedForABodyThatEndsInAnIfInFrontOfAPragmaDirective(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5406:if (b)
                                          {
                                              M(a, b);
                                          }|}
                              #pragma warning disable CS0618
                                      M(b, a);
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
                                               if (b)
                                               {
                                                   M(a, b);
                                               }
                                           }
                                   #pragma warning disable CS0618
                                           M(b, a);
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a body that ends in the last token of a block that holds an <c>if</c> keeps the fix in front of an <c>#if</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task FixIsOfferedInFrontOfAnIfDirectiveForABodyThatEndsWithTheBlockOfALoop(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5406:while (b)
                                          {
                                              if (a)
                                              {
                                                  M(a, b);
                                              }
                                          }|}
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
                                               while (b)
                                               {
                                                   if (a)
                                                   {
                                                       M(a, b);
                                                   }
                                               }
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
    /// Verifies that a body that ends in the last token of a <c>switch</c> whose section holds an <c>if</c> keeps the fix in front
    /// of an <c>#if</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task FixIsOfferedInFrontOfAnIfDirectiveForABodyThatEndsWithTheSwitch(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5406:switch (b)
                                          {
                                              case true:
                                                  break;
                                              default:
                                                  if (a)
                                                  {
                                                      M(a, b);
                                                  }

                                                  break;
                                          }|}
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
                                               switch (b)
                                               {
                                                   case true:
                                                       break;
                                                   default:
                                                       if (a)
                                                       {
                                                           M(a, b);
                                                       }

                                                       break;
                                               }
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
    /// Verifies that a body that ends in the last token of a <c>do</c> around an <c>if</c> keeps the fix in front of an <c>#if</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task FixIsOfferedInFrontOfAnIfDirectiveForABodyThatEndsWithTheDoStatement(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5406:do
                                              if (b)
                                                  M(a, b);
                                          while (a);|}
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
                                               do
                                                   if (b)
                                                       M(a, b);
                                               while (a);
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
    /// Verifies that a body that ends in the last token of a call whose lambda holds a <c>try</c> keeps the fix in front of an
    /// <c>#if</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task FixIsOfferedInFrontOfAnIfDirectiveForABodyThatEndsWithTheCallWithALambda(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5406:System.Threading.Tasks.Task.Run(() =>
                                          {
                                              try
                                              {
                                                  M(a, b);
                                              }
                                              finally
                                              {
                                                  M(b, a);
                                              }
                                          });|}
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
                                               System.Threading.Tasks.Task.Run(() =>
                                               {
                                                   try
                                                   {
                                                       M(a, b);
                                                   }
                                                   finally
                                                   {
                                                       M(b, a);
                                                   }
                                               });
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
    /// Verifies that an <c>#if</c> between a body of top-level statements that ends in an <c>if</c> and the end of the file
    /// withholds the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForATopLevelBodyInFrontOfAnIfDirectiveAtTheEndOfTheFile(string endOfLine)
    {
        const string source = """
                              using System;

                              var a = args.Length > 0;
                              var b = args.Length > 1;

                              if (a)
                                  {|RH5406:if (b)
                                  {
                                      Console.WriteLine();
                                  }|}
                              #if X
                                  else
                                  {
                                  }
                              #endif
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine), test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies that a body of top-level statements that ends in the block of a loop keeps the fix in front of an <c>#if</c> at the
    /// end of the file
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task FixIsOfferedForATopLevelLoopInFrontOfAnIfDirectiveAtTheEndOfTheFile(string endOfLine)
    {
        const string source = """
                              using System;

                              var a = args.Length > 0;
                              var b = args.Length > 1;

                              if (a)
                                  {|RH5406:while (b)
                                  {
                                      Console.WriteLine();
                                  }|}
                              #if X
                              Console.WriteLine();
                              #endif
                              """;
        const string fixedSource = """
                                   using System;

                                   var a = args.Length > 0;
                                   var b = args.Length > 1;

                                   if (a)
                                   {
                                       while (b)
                                       {
                                           Console.WriteLine();
                                       }
                                   }
                                   #if X
                                   Console.WriteLine();
                                   #endif
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies the specification example: a conditional directive inside the body withholds the fix, in front of an <c>else</c> as
    /// in an argument list, where the braces would do no harm
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForAConditionalGroupInFrontOfAnElseOrInAnArgumentListOfTheBody(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5406:if (b)
                                              M(a, b);
                              #if !X
                                          else
                              #endif
                                              M(b, a);|}

                                      if (b)
                                          {|RH5406:M(a,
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
    /// Verifies that a conditional group between an <c>else</c> inside the body and the statement it owns withholds the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForAConditionalGroupBehindTheElseInsideTheBody(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5406:if (b)
                                              M(a, b);
                                          else
                              #if X
                                              M(b, b);
                              #endif
                                              M(b, a);|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a conditional group in the block of a lambda in an argument of the body withholds the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForAConditionalGroupInTheBlockOfALambdaInTheBody(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5406:System.Threading.Tasks.Task.Run(() =>
                                          {
                              #if X
                                              M(a, a);
                              #endif
                                              M(a, b);
                                          });|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a conditional group with an <c>#elif</c> in the block of a <c>lock</c> withholds the fix, also where its last
    /// directive stands in front of the closing brace of that block
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForAConditionalGroupInTheBlockOfTheBody(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b)
                                  {
                                      if (a)
                                          {|RH5406:lock (this)
                                          {
                              #if X
                                              M(a, a);
                              #elif !Y
                                              M(a, b);
                              #endif
                                          }|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a conditional group in the header withholds the fix for a body that spans several lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-BRACE-004")]
    public async Task NoFixIsOfferedForAMultiLineBodyBehindAHeaderWithAConditionalGroup(string endOfLine)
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
                                          {|RH5406:M(a,
                                            b);|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that each body is decided on its own: the single fixes and Fix All leave the body in front of the <c>#if</c> as
    /// written and reported, and brace the body inside it and the bodies beside it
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
                                          {|RH5406:if (b)
                                              {|RH5406:M(a,
                                                b);|}|}
                              #if X
                                          else
                                              M(b, a);
                              #endif

                                      if (b)
                                          {|RH5406:M(b,
                                            a);|}

                                      if (a)
                                          {|RH5406:M(b,
                                            b);|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(bool a, bool b)
                                       {
                                           if (a)
                                               {|RH5406:if (b)
                                               {
                                                   M(a,
                                                     b);
                                               }|}
                                   #if X
                                               else
                                                   M(b, a);
                                   #endif

                                           if (b)
                                           {
                                               M(b,
                                                 a);
                                           }

                                           if (a)
                                           {
                                               M(b,
                                                 b);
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
                                            {|#0:M(a,
                                              b);|}
                                #if X
                                        M(b, b);
                                #endif

                                        if (b)
                                            {|#1:M(b,
                                              a);|}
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
                                             M(a,
                                               b);
                                         }
                                 #if X
                                         M(b, b);
                                 #endif

                                         if (b)
                                         {
                                             M(b,
                                               a);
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
                                  Diagnostics(RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
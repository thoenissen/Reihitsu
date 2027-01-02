using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Shared;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider"/> on a using declaration in code with text the parser skips
/// </summary>
[TestClass]
public class RH7004UsingDeclarationsShouldNotBeUsedSkippedTextTests : BatchCodeFixTestsBase<RH7004UsingDeclarationsShouldNotBeUsedAnalyzer, RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that no fix is offered when text the parser skips stands behind the declaration, in front of the next statement
    /// </summary>
    /// <param name="token">Token the parser skips</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-009")]
    [Requirement("SHARED-FIX-003")]
    [DataRow(")")]
    [DataRow("]")]
    public async Task SkippedTextBehindTheDeclarationWithholdsTheFix(string token)
    {
        var source = $$"""
                       class C
                       {
                           void M(System.IDisposable resource)
                           {
                               {|withheld:using|} var other = resource;
                       #pragma foo
                               {{token}}
                               other.Dispose();
                           }
                       }
                       """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH7004UsingDeclarationsShouldNotBeUsedAnalyzer, RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that Fix All changes nothing when text the parser skips stands behind the only declaration
    /// </summary>
    /// <param name="token">Token the parser skips</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-009")]
    [Requirement("SHARED-FIX-003")]
    [DataRow(")")]
    [DataRow("]")]
    public async Task FixAllLeavesADeclarationWithSkippedTextBehindItAsWritten(string token)
    {
        var source = $$"""
                       class C
                       {
                           void M(System.IDisposable resource)
                           {
                               {|withheld:using|} var other = resource;
                       #pragma foo
                               {{token}}
                               other.Dispose();
                           }
                       }
                       """;

        await SkippedTextCodeFixVerifier.VerifyFixAllAsync<RH7004UsingDeclarationsShouldNotBeUsedAnalyzer, RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that no fix is offered when the text stands behind a declaration that is the last statement of its block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task SkippedTextBehindTheLastStatementDeclarationWithholdsTheFix()
    {
        const string source = """
                              class C
                              {
                                  void M(System.IDisposable a)
                                  {
                                      {|withheld:using|} var o = a;
                              #pragma foo
                                      )
                                  }
                              }
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH7004UsingDeclarationsShouldNotBeUsedAnalyzer, RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that no fix is offered when the closing brace of the block stands on the line of the text behind the declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-009")]
    public async Task SkippedTextOnTheLineOfTheClosingBraceWithholdsTheFix()
    {
        const string source = """
                              class C
                              {
                                  void M(System.IDisposable a)
                                  {
                                      {|withheld:using|} var o = a;
                              #pragma foo
                                      ) }
                              }
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH7004UsingDeclarationsShouldNotBeUsedAnalyzer, RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that no fix is offered when the text stands on a line of its own in front of the semicolon
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task SkippedTextInFrontOfTheSemicolonWithholdsTheFix()
    {
        const string source = """
                              class C
                              {
                                  void M(System.IDisposable a)
                                  {
                                      {|withheld:using|} var o = a
                              #pragma foo
                                      )
                                      ;
                                      o.Dispose();
                                  }
                              }
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH7004UsingDeclarationsShouldNotBeUsedAnalyzer, RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that no fix is offered when the text stands on the line of the semicolon, in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task SkippedTextOnTheLineOfTheSemicolonWithholdsTheFix()
    {
        const string source = """
                              class C
                              {
                                  void M(System.IDisposable a)
                                  {
                                      {|withheld:using|} var o = a
                              #pragma foo
                                      );
                                      o.Dispose();
                                  }
                              }
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH7004UsingDeclarationsShouldNotBeUsedAnalyzer, RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that no fix is offered when the text stands in front of a comma of the declaration, whether its result would compile or not
    /// </summary>
    /// <param name="token">Token the parser skips</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-009")]
    [Requirement("SHARED-FIX-003")]
    [DataRow(")")]
    [DataRow("]")]
    public async Task SkippedTextInFrontOfACommaOfTheDeclarationWithholdsTheFix(string token)
    {
        var source = $$"""
                       class C
                       {
                           void M(System.IDisposable a)
                           {
                               {|withheld:using|} System.IDisposable o = a
                       #pragma foo
                               {{token}}
                               , p = a;
                               p.Dispose();
                           }
                       }
                       """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH7004UsingDeclarationsShouldNotBeUsedAnalyzer, RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that no fix is offered when the text stands behind an <c>await using</c> declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task SkippedTextBehindAnAwaitUsingDeclarationWithholdsTheFix()
    {
        const string source = """
                              class C
                              {
                                  async System.Threading.Tasks.Task M(System.IAsyncDisposable a)
                                  {
                                      await {|withheld:using|} var o = a;
                              #pragma foo
                                      )
                                      o.ToString();
                                  }
                              }
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH7004UsingDeclarationsShouldNotBeUsedAnalyzer, RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that no fix is offered when the compiler reports an error about the text behind the declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task SkippedTextWithACompilerErrorWithholdsTheFix()
    {
        const string source = """
                              class C
                              {
                                  void M(System.IDisposable a)
                                  {
                                      {|withheld:using|} var o = a;
                                      )
                                      o.Dispose();
                                  }
                              }
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH7004UsingDeclarationsShouldNotBeUsedAnalyzer, RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider>(source,
                                                                                                                                                                        compiles: false);
    }

    /// <summary>
    /// Verifies that no fix is offered when the text stands behind the semicolon on its line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task SkippedTextOnTheLineOfTheDeclarationWithholdsTheFix()
    {
        const string source = """
                              class C
                              {
                                  void M(System.IDisposable a)
                                  {
                                      {|withheld:using|} var o = a; )
                                      o.Dispose();
                                  }
                              }
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH7004UsingDeclarationsShouldNotBeUsedAnalyzer, RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider>(source,
                                                                                                                                                                        compiles: false);
    }

    /// <summary>
    /// Verifies that no fix is offered when the text stands in the block of a lambda of the initializer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-009")]
    public async Task SkippedTextInsideALambdaOfTheInitializerWithholdsTheFix()
    {
        const string source = """
                              class C
                              {
                                  void M(System.IDisposable a)
                                  {
                                      {|withheld:using|} var o = Create(() =>
                                                                 {
                                                                     a.ToString();
                              #pragma foo
                                                                     ,
                                                                     a.ToString();
                                                                 });
                                      o.Dispose();
                                  }

                                  static System.IDisposable Create(System.Action action)
                                  {
                                      action();

                                      return null;
                                  }
                              }
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH7004UsingDeclarationsShouldNotBeUsedAnalyzer, RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that text in the block of a lambda of the initializer withholds the fix of the outer declaration and not that of a declaration in front of the text in the lambda
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-009")]
    public async Task SkippedTextBehindAMovedStatementOfANestedDeclarationWithholdsOnlyTheFixOfTheOuterOne()
    {
        const string source = """
                              class C
                              {
                                  void M(System.IDisposable a)
                                  {
                                      {|withheld:using|} var o = Create(() =>
                                                                 {
                                                                     {|offered:using|} var p = a;
                                                                     p.ToString();
                              #pragma foo
                                                                     ,
                                                                     p.ToString();
                                                                 });
                                      o.Dispose();
                                  }

                                  static System.IDisposable Create(System.Action action)
                                  {
                                      action();

                                      return null;
                                  }
                              }
                              """;

        await SkippedTextCodeFixVerifier.VerifyOfferedFixesAsync<RH7004UsingDeclarationsShouldNotBeUsedAnalyzer, RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider>(source);
    }

    /// <summary>
    /// Verifies that the fix is offered when the text stands behind the statement in front of the declaration
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SkippedTextInFrontOfTheDeclarationKeepsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(System.IDisposable a)
                                  {
                                      a.ToString();
                              #pragma foo
                                      )
                                      {|RH7004:using|} var o = a;
                                      o.Dispose();
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(System.IDisposable a)
                                       {
                                           a.ToString();
                                   #pragma foo
                                           )
                                           using (var o = a)
                                           {
                                               o.Dispose();
                                           }
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is offered when the text stands between the opening brace of the block and the declaration
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SkippedTextInFrontOfTheFirstStatementDeclarationKeepsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(System.IDisposable a)
                                  {
                              #pragma foo
                                      )
                                      {|RH7004:using|} var o = a;
                                      o.Dispose();
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(System.IDisposable a)
                                       {
                                   #pragma foo
                                           )
                                           using (var o = a)
                                           {
                                               o.Dispose();
                                           }
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is offered when the text stands between two moved statements, and that the text moves with its line
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SkippedTextBetweenTwoMovedStatementsMovesWithItsLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(System.IDisposable a)
                                  {
                                      {|RH7004:using|} var o = a;
                                      o.ToString();
                              #pragma foo
                                      )
                                      o.Dispose();
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(System.IDisposable a)
                                       {
                                           using (var o = a)
                                           {
                                               o.ToString();
                                   #pragma foo
                                               )
                                               o.Dispose();
                                           }
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is offered when the text stands inside a moved statement, and that the text moves with its line
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SkippedTextInsideAMovedStatementMovesWithItsLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(System.IDisposable a)
                                  {
                                      {|RH7004:using|} var o = a;
                                      {
                                          o.ToString();
                              #pragma foo
                                          )
                                          o.Dispose();
                                      }
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(System.IDisposable a)
                                       {
                                           using (var o = a)
                                           {
                                               {
                                                   o.ToString();
                                   #pragma foo
                                                   )
                                                   o.Dispose();
                                               }
                                           }
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is offered when the text stands behind the last moved statement, and that the text moves with its line
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SkippedTextBehindTheLastMovedStatementMovesWithItsLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(System.IDisposable a)
                                  {
                                      {|RH7004:using|} var o = a;
                                      o.Dispose();
                              #pragma foo
                                      )
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(System.IDisposable a)
                                       {
                                           using (var o = a)
                                           {
                                               o.Dispose();
                                   #pragma foo
                                               )
                                           }
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that neither a word on the line of a directive nor a malformed reference in a documentation comment in front of the declaration withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-009")]
    public async Task DirectiveWordsAndAMalformedReferenceInFrontOfTheDeclarationKeepTheFix()
    {
        const string source = """
                              class C
                              {
                                  void M(System.IDisposable a)
                                  {
                              #pragma foo )
                                      /// <see cref="A B"/>
                                      {|RH7004:using|} var o = a;
                                      o.Dispose();
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(System.IDisposable a)
                                       {
                                   #pragma foo )
                                           /// <see cref="A B"/>
                                           using (var o = a)
                                           {
                                               o.Dispose();
                                           }
                                       }
                                   }
                                   """;

        await VerifyCodeFixInEveryDocumentationMode(source, fixedSource);
    }

    /// <summary>
    /// Verifies that neither a word on the line of a directive nor a malformed reference in a documentation comment inside the initializer withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-009")]
    public async Task DirectiveWordsAndAMalformedReferenceInsideTheInitializerKeepTheFix()
    {
        const string source = """
                              class C
                              {
                                  void M(System.IDisposable a)
                                  {
                                      {|RH7004:using|} var o = Create(() =>
                                                                 {
                              #pragma foo )
                                                                     /// <see cref="A B"/>
                                                                     a.ToString();
                                                                 });
                                      o.Dispose();
                                  }

                                  static System.IDisposable Create(System.Action action)
                                  {
                                      action();

                                      return null;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(System.IDisposable a)
                                       {
                                           using (var o = Create(() =>
                                                                      {
                                   #pragma foo )
                                                                          /// <see cref="A B"/>
                                                                          a.ToString();
                                                                      }))
                                           {
                                               o.Dispose();
                                           }
                                       }

                                       static System.IDisposable Create(System.Action action)
                                       {
                                           action();

                                           return null;
                                       }
                                   }
                                   """;

        await VerifyCodeFixInEveryDocumentationMode(source, fixedSource);
    }

    /// <summary>
    /// Verifies that Fix All leaves a declaration with the text behind it as written and corrects the declaration below the text
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-009")]
    [Requirement("SHARED-FIX-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixAllCorrectsOnlyTheDeclarationBehindTheSkippedText(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(System.IDisposable a)
                                  {
                                      {|RH7004:using|} var o = a;
                              #pragma foo
                                      )
                                      {|RH7004:using|} var p = a;
                                      p.Dispose();
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(System.IDisposable a)
                                       {
                                           {|RH7004:using|} var o = a;
                                   #pragma foo
                                           )
                                           using (var p = a)
                                           {
                                               p.Dispose();
                                           }
                                       }
                                   }
                                   """;

        var sourceWithEndOfLine = ConvertEndOfLine(source, endOfLine);
        var fixedSourceWithEndOfLine = ConvertEndOfLine(fixedSource, endOfLine);

        // The single fix and one Fix All in the document, the project, and the solution give the expected text
        await Verify(sourceWithEndOfLine,
                     fixedSourceWithEndOfLine,
                     static test =>
                            {
                                test.FixedState.MarkupHandling = MarkupMode.Allow;
                                test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                                test.NumberOfIncrementalIterations = 1;
                                test.NumberOfFixAllIterations = 1;
                            });

        var plainSource = RemoveMarkup(sourceWithEndOfLine);

        Assert.IsNull(await TryApplyCodeFixAsync(plainSource), "No fix may be offered for the first declaration.");

        var result = await TryApplyCodeFixAtAsync(plainSource,
                                                  RH7004UsingDeclarationsShouldNotBeUsedAnalyzer.DiagnosticId,
                                                  static root => root.DescendantNodes()
                                                                     .OfType<LocalDeclarationStatementSyntax>()
                                                                     .Last()
                                                                     .UsingKeyword
                                                                     .GetLocation());

        Assert.AreEqual(RemoveMarkup(fixedSourceWithEndOfLine), result);

        await VerifyNoCodeFixIsOffered(fixedSourceWithEndOfLine);
    }

    /// <summary>
    /// Verifies that Fix All corrects the first declaration and leaves the second one, which has the text behind it, as written in the new block
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-009")]
    [Requirement("SHARED-FIX-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixAllCorrectsOnlyTheDeclarationInFrontOfTheOneWithTheSkippedText(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(System.IDisposable a)
                                  {
                                      {|RH7004:using|} var o = a;
                                      {|RH7004:using|} var p = a;
                              #pragma foo
                                      )
                                      p.Dispose();
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(System.IDisposable a)
                                       {
                                           using (var o = a)
                                           {
                                               {|RH7004:using|} var p = a;
                                   #pragma foo
                                               )
                                               p.Dispose();
                                           }
                                       }
                                   }
                                   """;

        await VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine(source, fixedSource, endOfLine, 1);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    void M(System.IDisposable a)
                                    {
                                        a.ToString();
                                #pragma foo
                                        )
                                        {|#0:using|} var o = a;
                                        {|#1:using|} var p = a;
                                        p.Dispose();
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(System.IDisposable a)
                                     {
                                         a.ToString();
                                 #pragma foo
                                         )
                                         using (var o = a)
                                         {
                                             using (var p = a)
                                             {
                                                 p.Dispose();
                                             }
                                         }
                                     }
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH7004UsingDeclarationsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 2),
                                  Configure: config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer"/> and <see cref="RH5103CodeMustNotContainMultipleStatementsOnOneLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzerTests : BatchCodeFixTestsBase<RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer, RH5103CodeMustNotContainMultipleStatementsOnOneLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that separate-line statements do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-001")]
    public async Task VerifyNoDiagnosticsWhenStatementsAreOnSeparateLines()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int first = 1;
                                        int second = 2;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that multiple statements on one line are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-001")]
    [Requirement("RH5103-002")]
    [Requirement("RH5103-003")]
    public async Task VerifyMultipleStatementsOnOneLineAreDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int first = 1; {|#0:int second = 2;|}
                                    }
                                }
                                """;

        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         int first = 1;
                                         int second = 2;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix is not offered when a comment sits between the joined statements
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-004")]
    public async Task VerifyFixIsNotOfferedWhenCommentIsBetweenStatements()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int a = 1; /* note */ int b = 2;
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testData,
                                                   RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<LocalDeclarationStatementSyntax>()
                                                               .Last()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that the inserted line break matches the document's detected CRLF end-of-line sequence instead of
    /// <see cref="System.Environment.NewLine"/>, so the fix does not introduce mixed line endings.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-003")]
    public async Task VerifyInsertedLineBreakUsesDetectedCarriageReturnLineFeedEndOfLine()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int first = 1; int second = 2;
                                    }
                                }
                                """;

        var fixedSource = await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(testData));

        Assert.Contains("int first = 1;\r\n", fixedSource);
        Assert.DoesNotContain("\n", fixedSource.Replace("\r\n", string.Empty));
    }

    /// <summary>
    /// Verifies a three-statement same-line chain is rewritten with block indentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-002")]
    [Requirement("RH5103-003")]
    public async Task ThreeStatementChainFixAllKeepsBlockIndentation()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int first = 1; {|#0:int second = 2;|} {|#1:int third = 3;|}
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         int first = 1;
                                         int second = 2;
                                         int third = 3;
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     static config => config.NumberOfFixAllIterations = 1,
                     Diagnostics(RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that a switch-section statement chain sharing its case label's line inside an object initializer moves each
    /// statement one level below that label's line as written, where the label stands off its depth, under Fix All in one
    /// iteration as under the single fixes
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-003")]
    [Requirement("SHARED-STMT-007")]
    public async Task SwitchSectionChainInsideObjectInitializerFixAllKeepsLabelRelativeIndentation()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                                          case 0: Method(1); {|#0:Method(2);|} {|#1:break;|}
                                            }
                                        }
                                    };

                                    private static void Method(int value)
                                    {
                                    }
                                }
                                internal sealed class Config
                                {
                                    public System.Action<int> Handler { get; set; }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                                           case 0: Method(1);
                                                                               Method(2);
                                                                               break;
                                             }
                                         }
                                     };

                                     private static void Method(int value)
                                     {
                                     }
                                 }
                                 internal sealed class Config
                                 {
                                     public System.Action<int> Handler { get; set; }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     static config => config.NumberOfFixAllIterations = 1,
                     Diagnostics(RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that a switch-section statement chain sharing a case label's line that stands off its depth moves each statement
    /// one level below that label's line as written, also outside an object initializer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-003")]
    [Requirement("SHARED-STMT-007")]
    public async Task SwitchSectionChainFollowsMisindentedLabelLineOutsideObjectInitializer()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int value)
                                    {
                                        switch (value)
                                        {
                                                    case 0: Method(1); {|#0:Method(2);|} {|#1:break;|}
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int value)
                                     {
                                         switch (value)
                                         {
                                                     case 0: Method(1);
                                                         Method(2);
                                                         break;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     static config => config.NumberOfFixAllIterations = 1,
                     Diagnostics(RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that a statement split off a line that starts with a comment takes the column one level below the line of the
    /// section's label, not one level below the comment-led line it leaves, in an interpolated string that spans lines, where
    /// RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-003")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifySplitStatementKeepsSiblingColumnWhenPrecedingLineStartsWithComment()
    {
        const string source = """"
                              internal class TestClass
                              {
                                  private readonly Config _config = new Config
                                  {
                                      Handler = value => $"""
                                          {N(() =>
                                          {
                                              switch (value)
                                              {
                                                  case 0:
                                                      /* note */ Method(1); {|RH5103:Method(2);|}
                                                      break;
                                              }

                                              return 0;
                                          })}
                                          """
                                  };

                                  private static int N(System.Func<int> f) => f();

                                  private static void Method(int value)
                                  {
                                  }
                              }
                              internal sealed class Config
                              {
                                  public System.Func<int, string> Handler { get; set; }
                              }
                              """";
        const string fixedSource = """"
                                   internal class TestClass
                                   {
                                       private readonly Config _config = new Config
                                       {
                                           Handler = value => $"""
                                               {N(() =>
                                               {
                                                   switch (value)
                                                   {
                                                       case 0:
                                                           /* note */ Method(1);
                                                           Method(2);
                                                           break;
                                                   }

                                                   return 0;
                                               })}
                                               """
                                       };

                                       private static int N(System.Func<int> f) => f();

                                       private static void Method(int value)
                                       {
                                       }
                                   }
                                   internal sealed class Config
                                   {
                                       public System.Func<int, string> Handler { get; set; }
                                   }
                                   """";

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies the same column under Fix All in one iteration: every statement split off the comment-led line takes the column
    /// one level below the line of the section's label, in an interpolated string that spans lines, where RH5104 does not
    /// report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-003")]
    [Requirement("SHARED-STMT-007")]
    public async Task FixAllKeepsSiblingColumnWhenPrecedingLineStartsWithComment()
    {
        const string source = """"
                              internal class TestClass
                              {
                                  private readonly Config _config = new Config
                                  {
                                      Handler = value => $"""
                                          {N(() =>
                                          {
                                              switch (value)
                                              {
                                                  case 0:
                                                      /* note */ Method(1); {|RH5103:Method(2);|} {|RH5103:Method(3);|}
                                                      break;
                                              }

                                              return 0;
                                          })}
                                          """
                                  };

                                  private static int N(System.Func<int> f) => f();

                                  private static void Method(int value)
                                  {
                                  }
                              }
                              internal sealed class Config
                              {
                                  public System.Func<int, string> Handler { get; set; }
                              }
                              """";
        const string fixedSource = """"
                                   internal class TestClass
                                   {
                                       private readonly Config _config = new Config
                                       {
                                           Handler = value => $"""
                                               {N(() =>
                                               {
                                                   switch (value)
                                                   {
                                                       case 0:
                                                           /* note */ Method(1);
                                                           Method(2);
                                                           Method(3);
                                                           break;
                                                   }

                                                   return 0;
                                               })}
                                               """
                                       };

                                       private static int N(System.Func<int> f) => f();

                                       private static void Method(int value)
                                       {
                                       }
                                   }
                                   internal sealed class Config
                                   {
                                       public System.Func<int, string> Handler { get; set; }
                                   }
                                   """";

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that, when the switch-section label is not first on its line - the switch statement's opening brace stands
    /// in front of it - the split statement takes the column one level below that line, which the <c>switch</c> keyword starts
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-003")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifySplitStatementTakesColumnBelowSwitchLineWhenSwitchLabelIsNotFirstOnItsLine()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value) { case 0: Method(1); {|#0:Method(2);|}
                                                break; }
                                        }
                                    };

                                    private static void Method(int value)
                                    {
                                    }
                                }
                                internal sealed class Config
                                {
                                    public System.Action<int> Handler { get; set; }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value) { case 0: Method(1);
                                                 Method(2);
                                                 break; }
                                         }
                                     };

                                     private static void Method(int value)
                                     {
                                     }
                                 }
                                 internal sealed class Config
                                 {
                                     public System.Action<int> Handler { get; set; }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that, when the line on which the section's label starts begins with the label of an earlier section, the
    /// split statement takes the column one level below that line, whatever starts it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-003")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifySplitStatementTakesColumnBelowLabelLineThatStartsWithAnotherSectionsLabel()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                case 1: break; case 0: Method(1); {|#0:Method(2);|}
                                                    break;
                                            }
                                        }
                                    };

                                    private static void Method(int value)
                                    {
                                    }
                                }
                                internal sealed class Config
                                {
                                    public System.Action<int> Handler { get; set; }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                 case 1: break; case 0: Method(1);
                                                     Method(2);
                                                     break;
                                             }
                                         }
                                     };

                                     private static void Method(int value)
                                     {
                                     }
                                 }
                                 internal sealed class Config
                                 {
                                     public System.Action<int> Handler { get; set; }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that, when a comment precedes the section's label on the line on which the label starts, the split statement
    /// takes the column one level below that line, whose first character is the comment's, in an interpolated string that spans
    /// lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-003")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifySplitStatementTakesColumnBelowLabelLineThatStartsWithAComment()
    {
        const string source = """"
                              internal class TestClass
                              {
                                  private readonly Config _config = new Config
                                  {
                                      Handler = value => $"""
                                          {N(() =>
                                          {
                                              switch (value)
                                              {
                                                  /* note */ case 0: Method(1); {|RH5103:Method(2);|}
                                                      break;
                                              }

                                              return 0;
                                          })}
                                          """
                                  };

                                  private static int N(System.Func<int> f) => f();

                                  private static void Method(int value)
                                  {
                                  }
                              }
                              internal sealed class Config
                              {
                                  public System.Func<int, string> Handler { get; set; }
                              }
                              """";
        const string fixedSource = """"
                                   internal class TestClass
                                   {
                                       private readonly Config _config = new Config
                                       {
                                           Handler = value => $"""
                                               {N(() =>
                                               {
                                                   switch (value)
                                                   {
                                                       /* note */ case 0: Method(1);
                                                           Method(2);
                                                           break;
                                                   }

                                                   return 0;
                                               })}
                                               """
                                       };

                                       private static int N(System.Func<int> f) => f();

                                       private static void Method(int value)
                                       {
                                       }
                                   }
                                   internal sealed class Config
                                   {
                                       public System.Func<int, string> Handler { get; set; }
                                   }
                                   """";

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that, when the line on which the section's label starts begins with a statement of an earlier section, the
    /// split statement takes the column one level below that line, whatever starts it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-003")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifySplitStatementTakesColumnBelowLabelLineThatStartsWithAnEarlierSiblingSectionsStatement()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                case 1:
                                                    break; case 0: Method(1); {|#0:Method(2);|}
                                                    break;
                                            }
                                        }
                                    };

                                    private static void Method(int value)
                                    {
                                    }
                                }
                                internal sealed class Config
                                {
                                    public System.Action<int> Handler { get; set; }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                 case 1:
                                                     break; case 0: Method(1);
                                                         Method(2);
                                                     break;
                                             }
                                         }
                                     };

                                     private static void Method(int value)
                                     {
                                     }
                                 }
                                 internal sealed class Config
                                 {
                                     public System.Action<int> Handler { get; set; }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that, for a switch label that spans several lines, such as a <c>case</c> pattern with a <c>when</c> clause, a
    /// statement split off the label's continuation line takes the column one level below the line on which the label starts,
    /// not one level below the continuation line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-003")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifySplitStatementOnLabelContinuationLineTakesColumnBelowLabelLine()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                case 1 when
                                                    Check(value): Method(1); {|#0:Method(2);|}
                                                    break;
                                            }
                                        }
                                    };

                                    private static bool Check(int value)
                                    {
                                        return true;
                                    }

                                    private static void Method(int value)
                                    {
                                    }
                                }
                                internal sealed class Config
                                {
                                    public System.Action<int> Handler { get; set; }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                 case 1 when
                                                     Check(value): Method(1);
                                                     Method(2);
                                                     break;
                                             }
                                         }
                                     };

                                     private static bool Check(int value)
                                     {
                                         return true;
                                     }

                                     private static void Method(int value)
                                     {
                                     }
                                 }
                                 internal sealed class Config
                                 {
                                     public System.Action<int> Handler { get; set; }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a fix is withheld when an empty statement lies between the analyzed non-empty siblings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-004")]
    public async Task FixIsNotOfferedAcrossEmptyStatementSyntax()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Method(); ; Method();
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testData,
                                                   RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ExpressionStatementSyntax>()
                                                               .Last()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies a fix is withheld when a directive and skipped syntax occupy the selected statement's leading gap
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task FixIsNotOfferedAcrossDirectiveAndSkippedSyntax()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Method(); #if FEATURE
                                        Method();
                                        #endif
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testData,
                                                   RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ExpressionStatementSyntax>()
                                                               .Last()
                                                               .GetLocation(),
                                                   "FEATURE");

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that a stale diagnostic targeting the first statement does not offer a fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task FixIsNotOfferedWhenDiagnosticTargetsFirstStatement()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Method();
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testData,
                                                   RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ExpressionStatementSyntax>()
                                                               .Single()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that a statement behind an empty statement is reported, because the empty statement is skipped as its
    /// predecessor, and that no code fix is offered for it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-001")]
    [Requirement("RH5103-004")]
    public async Task VerifyStatementBehindEmptyStatementIsReportedWithoutCodeFix()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Method(); ; {|#0:Method();|}
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(testData.Replace("{|#0:", string.Empty).Replace("|}", string.Empty),
                                                   RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ExpressionStatementSyntax>()
                                                               .Last()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that a statement behind an empty statement that starts the line is not reported, because the empty
    /// statement is skipped and no other statement ends on that line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-001")]
    public async Task VerifyStatementBehindLeadingEmptyStatementIsNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        ; Method();
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the first statement of a switch section is not reported for sharing the line of its case label
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-001")]
    public async Task VerifyFirstStatementOnCaseLabelLineIsNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int value)
                                    {
                                        switch (value)
                                        {
                                            case 1: Method(value);
                                                break;
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a statement behind a block comment is reported and no code fix is offered for it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-004")]
    public async Task VerifyStatementBehindBlockCommentIsReportedWithoutCodeFix()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Method(); /* next */ {|#0:Method();|}
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(testData.Replace("{|#0:", string.Empty).Replace("|}", string.Empty),
                                                   RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ExpressionStatementSyntax>()
                                                               .Last()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that a statement behind the first statement of a switch section is reported and moved to the
    /// section's statement indentation, one level deeper than the case label
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-001")]
    [Requirement("RH5103-003")]
    public async Task VerifyStatementBehindStatementOnCaseLabelLineIsFixedToSectionIndentation()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int value)
                                    {
                                        switch (value)
                                        {
                                            case 1: Method(value); {|#0:break;|}
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int value)
                                     {
                                         switch (value)
                                         {
                                             case 1: Method(value);
                                                 break;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that statements split off a line in a switch section take the column one level below the line on which the
    /// section's first label starts, whether the preceding statement starts its line, shares the line of its own label, or
    /// shares a line that starts with another section's label; where that line starts with another section's statement, the
    /// column follows that line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-001")]
    [Requirement("RH5103-003")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyStatementsInSwitchSectionsAreFixedOneLevelBelowTheLineOnWhichTheirLabelStarts()
    {
        const string source = """
                              internal class TestClass
                              {
                                  void Method(int value)
                                  {
                                      Method(value); {|RH5103:Method(value);|}
                                      switch (value)
                                      {
                                          case 1: Method(value); {|RH5103:break;|}
                                          case 2:
                                              Method(value); {|RH5103:break;|}
                                          case 3: Method(value); {|RH5103:break;|}
                                          case 4: break; case 5: Method(value); {|RH5103:break;|}
                                          case 6:
                                              break; case 7: Method(value); {|RH5103:break;|}
                                      }
                                  }
                              }
                              """;
        const string fixedSource = """
                                   internal class TestClass
                                   {
                                       void Method(int value)
                                       {
                                           Method(value);
                                           Method(value);
                                           switch (value)
                                           {
                                               case 1: Method(value);
                                                   break;
                                               case 2:
                                                   Method(value);
                                                   break;
                                               case 3: Method(value);
                                                   break;
                                               case 4: break; case 5: Method(value);
                                                   break;
                                               case 6:
                                                   break; case 7: Method(value);
                                                       break;
                                           }
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a statement behind an if statement whose embedded statement is on its line on the same line is moved onto its own line in the column of the
    /// preceding statement, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-003")]
    public async Task FixMovesAStatementBehindAnIfStatementWithAnEmbeddedStatement()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void N(int x, IDisposable d)
                                    {
                                        if (x > 0) M(); {|RH5103:M();|}
                                    }

                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void N(int x, IDisposable d)
                                     {
                                         if (x > 0) M();
                                         M();
                                     }

                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a statement behind an if statement with an else clause whose embedded statement is on its line on the same line is moved onto its own line in the column of the
    /// preceding statement, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-003")]
    public async Task FixMovesAStatementBehindAnIfElseStatement()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void N(int x, IDisposable d)
                                    {
                                        if (x > 0) M(); else M(); {|RH5103:M();|}
                                    }

                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void N(int x, IDisposable d)
                                     {
                                         if (x > 0) M(); else M();
                                         M();
                                     }

                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a statement behind an if statement with an empty block on the same line is moved onto its own line in the column of the
    /// preceding statement, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-003")]
    public async Task FixMovesAStatementBehindAnIfStatementWithABlock()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void N(int x, IDisposable d)
                                    {
                                        if (x > 0) { } {|RH5103:M();|}
                                    }

                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void N(int x, IDisposable d)
                                     {
                                         if (x > 0) { }
                                         M();
                                     }

                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a statement behind a while loop whose embedded statement is on its line on the same line is moved onto its own line in the column of the
    /// preceding statement, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-003")]
    public async Task FixMovesAStatementBehindAWhileLoop()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void N(int x, IDisposable d)
                                    {
                                        while (x > 0) M(); {|RH5103:M();|}
                                    }

                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void N(int x, IDisposable d)
                                     {
                                         while (x > 0) M();
                                         M();
                                     }

                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a statement behind a for loop with an empty block on the same line is moved onto its own line in the column of the
    /// preceding statement, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-003")]
    public async Task FixMovesAStatementBehindAForLoop()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void N(int x, IDisposable d)
                                    {
                                        for (;;) { } {|RH5103:M();|}
                                    }

                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void N(int x, IDisposable d)
                                     {
                                         for (;;) { }
                                         M();
                                     }

                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a statement behind a foreach loop with an empty block on the same line is moved onto its own line in the column of the
    /// preceding statement, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-003")]
    public async Task FixMovesAStatementBehindAForEachLoop()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void N(int x, IDisposable d)
                                    {
                                        foreach (var c in "ab") { } {|RH5103:M();|}
                                    }

                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void N(int x, IDisposable d)
                                     {
                                         foreach (var c in "ab") { }
                                         M();
                                     }

                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a statement behind a using statement with an empty block on the same line is moved onto its own line in the column of the
    /// preceding statement, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-003")]
    public async Task FixMovesAStatementBehindAUsingStatement()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void N(int x, IDisposable d)
                                    {
                                        using (d) { } {|RH5103:M();|}
                                    }

                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void N(int x, IDisposable d)
                                     {
                                         using (d) { }
                                         M();
                                     }

                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a statement behind a lock statement with an empty block on the same line is moved onto its own line in the column of the
    /// preceding statement, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-003")]
    public async Task FixMovesAStatementBehindALockStatement()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void N(int x, IDisposable d)
                                    {
                                        lock (d) { } {|RH5103:M();|}
                                    }

                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void N(int x, IDisposable d)
                                     {
                                         lock (d) { }
                                         M();
                                     }

                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a statement behind a try statement with a finally block on the same line is moved onto its own line in the column of the
    /// preceding statement, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-003")]
    public async Task FixMovesAStatementBehindATryStatement()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void N(int x, IDisposable d)
                                    {
                                        try { } finally { } {|RH5103:M();|}
                                    }

                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void N(int x, IDisposable d)
                                     {
                                         try { } finally { }
                                         M();
                                     }

                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a statement behind a checked statement on the same line is moved onto its own line in the column of the
    /// preceding statement, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-003")]
    public async Task FixMovesAStatementBehindACheckedStatement()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void N(int x, IDisposable d)
                                    {
                                        checked { } {|RH5103:M();|}
                                    }

                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void N(int x, IDisposable d)
                                     {
                                         checked { }
                                         M();
                                     }

                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a statement behind a labeled statement on the same line is moved onto its own line in the column of the
    /// preceding statement, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-003")]
    public async Task FixMovesAStatementBehindALabeledStatement()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void N(int x, IDisposable d)
                                    {
                                        L: M(); {|RH5103:M();|}
                                    }

                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void N(int x, IDisposable d)
                                     {
                                         L: M();
                                         M();
                                     }

                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a statement behind a local function on the same line is moved onto its own line in the column of the
    /// preceding statement, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-003")]
    public async Task FixMovesAStatementBehindALocalFunction()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void N(int x, IDisposable d)
                                    {
                                        void F() { } {|RH5103:M();|}
                                    }

                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void N(int x, IDisposable d)
                                     {
                                         void F() { }
                                         M();
                                     }

                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example: in a block whose opening brace stands on the line of the preceding statement,
    /// the statement is reported and no code fix is offered, in a lambda block and in a method body
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-005")]
    public async Task NoFixIsOfferedInABlockWhoseOpeningBraceIsOnTheLineOfThePrecedingStatement()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void N()
                                    {
                                        Action a = () => { M(); {|RH5103:M();|} };
                                    }

                                    void O() { M(); {|RH5103:M();|} }

                                    void M()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that in a block whose opening brace stands on an earlier line, at the end of the line of its owner, the fix
    /// is offered and moves the statement one level below the line on which the list opens, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-005")]
    public async Task FixIsOfferedInABlockWhoseOpeningBraceIsOnAnEarlierLine()
    {
        const string testCode = """
                                class C
                                {
                                    void N() {
                                        M(); {|RH5103:M();|}
                                    }

                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void N() {
                                         M();
                                         M();
                                     }

                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyUnderBothLineEndings(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a statement that shares its line with the statement before it inside an interpolation of a non-verbatim interpolated string, also behind a verbatim one, is not
    /// reported when the code is compiled with C# 10, while a statement that shares its line with the statement before it that only contains an interpolated string is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-006")]
    public async Task StatementInsideANonVerbatimInterpolationIsNotReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"a {F(() => { var a = 1; return a; })} b";

                                    string Q() => $@"x {$"a {F(() => { var a = 1; return a; })} b"} y";

                                    string N() => $"a {F(() => { var a = 1; return a; }),10} b";

                                    int O()
                                    {
                                        var a = 1; {|RH5103:return $"{a}".Length;|}
                                    }
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies a statement that shares its line with the statement before it inside an interpolation of a non-verbatim interpolated string, also behind a verbatim one, is
    /// reported when the code is compiled with C# 11
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-006")]
    public async Task StatementInsideANonVerbatimInterpolationIsReportedFromCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"a {F(() => { var a = 1; {|RH5103:return a;|} })} b";

                                    string Q() => $@"x {$"a {F(() => { var a = 1; {|RH5103:return a;|} })} b"} y";

                                    string N() => $"a {F(() => { var a = 1; {|RH5103:return a;|} }),10} b";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies a statement that shares its line with the statement before it inside an interpolation of a verbatim interpolated string, written <c>$@</c> or <c>@$</c>, is
    /// reported when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-006")]
    public async Task StatementInsideAVerbatimInterpolationIsReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $@"a {F(() => { var a = 1; {|RH5103:return a;|} })} b";

                                    string P() => @$"a {F(() => { var a = 1; {|RH5103:return a;|} })} b";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies the RH5103-003 example: every moved statement takes the column one level below the line on which its list
    /// opens, also behind the embedded statement of an unbraced if statement, behind a statement of another section, and
    /// next to a statement that stands off the list's column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-003")]
    [Requirement("SHARED-STMT-007")]
    public async Task SpecExampleMovedStatementsTakeColumnBelowTheLineOnWhichTheirListOpens()
    {
        const string testData = """
                                class C
                                {
                                    void N(int x)
                                    {
                                        M(); {|RH5103:M();|}
                                        M(); {|RH5103:M();|} {|RH5103:M();|}
                                        if (x > 0) M(); {|RH5103:M();|}
                                        if (x > 1)
                                            M(); {|RH5103:M();|} {|RH5103:M();|}
                                        foreach (var c in "ab") { } {|RH5103:M();|}
                                        L: M(); {|RH5103:M();|}
                                        switch (x)
                                        {
                                            case 1: M(); {|RH5103:break;|}
                                            case 2:
                                                M(); {|RH5103:break;|}
                                            case 3: M(); {|RH5103:break;|}
                                            case 4: break; case 5: M(); {|RH5103:break;|}
                                            case 6:
                                                break; case 7: M(); {|RH5103:break;|}
                                        }
                                    }

                                    void O()
                                    {
                                          M(); {|RH5103:M();|}
                                    }

                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N(int x)
                                     {
                                         M();
                                         M();
                                         M();
                                         M();
                                         M();
                                         if (x > 0) M();
                                         M();
                                         if (x > 1)
                                             M();
                                         M();
                                         M();
                                         foreach (var c in "ab") { }
                                         M();
                                         L: M();
                                         M();
                                         switch (x)
                                         {
                                             case 1: M();
                                                 break;
                                             case 2:
                                                 M();
                                                 break;
                                             case 3: M();
                                                 break;
                                             case 4: break; case 5: M();
                                                 break;
                                             case 6:
                                                 break; case 7: M();
                                                     break;
                                         }
                                     }

                                     void O()
                                     {
                                           M();
                                         M();
                                     }

                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that in a switch statement written on one line outside an object initializer, the moved statement takes
    /// the column one level below that line, which the <c>switch</c> keyword starts, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-003")]
    [Requirement("SHARED-STMT-007")]
    public async Task MovedStatementTakesColumnBelowTheLineOfASwitchWrittenOnOneLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        switch (a) { case 1: a++; {|RH5103:break;|} }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         switch (a) { case 1: a++;
                                             break; }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All gives the result of the single fixes applied one after another in document order when the
    /// first fix moves the line on which the second statement's block opens: the second statement takes the column one level
    /// below that line where the first fix left it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-STMT-007")]
    public async Task FixAllFollowsOpeningLineThatAnEarlierFixOfTheSameApplicationMoves()
    {
        const string testData = """
                                class C
                                {
                                    void M(int a)
                                    {
                                      a++; {|RH5103:if (a > 0) {
                                            a--; {|RH5103:a -= 2;|}
                                        }|}
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                       a++;
                                         if (a > 0) {
                                             a--;
                                             a -= 2;
                                         }
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, "\n");
    }

    /// <summary>
    /// Verifies the spec example: the line breaks of the directive lines in a string of another build do not count, so the fix
    /// writes the line ending of the other lines and leaves those directive lines as written
    /// </summary>
    /// <param name="endOfLine">Line break of the lines without a marker</param>
    /// <param name="markedEndOfLine">Line break of the lines that end in <c>¶</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", "\r\n")]
    [Requirement("FMT-PIPE-007")]
    [Requirement("SHARED-FIX-008")]
    public async Task FixWritesTheLineEndingOfTheLinesOutsideAStringOfAnotherBuild(string endOfLine, string markedEndOfLine)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                                  string _s = @"¶
                              #pragma warning disable X¶
                              #pragma warning restore X¶
                              #nullable enable¶
                              #nullable disable¶
                              #region A¶
                              #endregion // A¶
                              #region B¶
                              #endregion // B¶
                              ";
                              #endif
                                  void M(int a, int b)
                                  {
                                      a++; {|RH5103:b++;|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                   #if NEVER
                                       string _s = @"¶
                                   #pragma warning disable X¶
                                   #pragma warning restore X¶
                                   #nullable enable¶
                                   #nullable disable¶
                                   #region A¶
                                   #endregion // A¶
                                   #region B¶
                                   #endregion // B¶
                                   ";
                                   #endif
                                       void M(int a, int b)
                                       {
                                           a++;
                                           b++;
                                       }
                                   }
                                   """;

        await VerifyExactCodeFix(WriteMarkedEndOfLines(source, endOfLine, markedEndOfLine),
                                 WriteMarkedEndOfLines(fixedSource, endOfLine, markedEndOfLine));
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source and the fix result under LF and under CRLF
    /// </summary>
    /// <param name="testCode">The source with markup and LF line endings</param>
    /// <param name="fixedCode">The fixed source with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyUnderBothLineEndings(string testCode, string fixedCode)
    {
        await Verify(testCode, fixedCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode), NormalizeToCarriageReturnLineFeed(fixedCode));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int value)
                                    {
                                        switch (value)
                                        {
                                            case 0: Method(1); {|#0:Method(2);|} {|#1:break;|}
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int value)
                                     {
                                         switch (value)
                                         {
                                             case 0: Method(1);
                                                 Method(2);
                                                 break;
                                         }
                                     }
                                 }
                                 """;

        // Verifies a switch-section statement chain is rewritten with the section statement indentation
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}
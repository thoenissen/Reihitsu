using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer"/> and <see cref="RH5029LocalDeclarationsShouldBePrecededByABlankLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzerTests : BatchCodeFixTestsBase<RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer, RH5029LocalDeclarationsShouldBePrecededByABlankLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies diagnostics are reported when a local declaration directly follows an expression statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5029-001")]
    [Requirement("RH5029-002")]
    public async Task VerifyDiagnosticWhenLocalDeclarationIsNotPrecededByBlankLine()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    public void Execute()
                                    {
                                        Consume();
                                        {|#0:var|} value = GetValue();
                                    }

                                    private string GetValue()
                                    {
                                        return string.Empty;
                                    }

                                    private void Consume()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     public void Execute()
                                     {
                                         Consume();

                                         var value = GetValue();
                                     }

                                     private string GetValue()
                                     {
                                         return string.Empty;
                                     }

                                     private void Consume()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that inside an object initializer the moved declaration takes the column one level below the line of its
    /// block's opening brace, not the column of the preceding statement, which stands far right of the list's column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyDiagnosticWhenLocalDeclarationInsideObjectInitializerIsNotPrecededByBlankLine()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = () =>
                                        {
                                                                          Consume(); {|#0:var|} value = GetValue();
                                        }
                                    };

                                    private static string GetValue()
                                    {
                                        return string.Empty;
                                    }

                                    private static void Consume()
                                    {
                                    }
                                }
                                internal sealed class Config
                                {
                                    public System.Action Handler { get; set; }
                                }
                                """;

        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = () =>
                                         {
                                                                           Consume();

                                             var value = GetValue();
                                         }
                                     };

                                     private static string GetValue()
                                     {
                                         return string.Empty;
                                     }

                                     private static void Consume()
                                     {
                                     }
                                 }
                                 internal sealed class Config
                                 {
                                     public System.Action Handler { get; set; }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that inside an object initializer, the moved declaration takes the column one level below the line of its
    /// block's opening brace, neither the column of the multi-line preceding statement's first line nor that of its last
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyMovedStatementTakesColumnBelowOpeningBraceWhenPrecedingStatementSpansMultipleLines()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = () =>
                                        {
                                                                          Baz(
                                                                              1,
                                                                              2); {|#0:var|} y = 1;
                                        }
                                    };

                                    private static void Baz(int a, int b)
                                    {
                                    }
                                }
                                internal sealed class Config
                                {
                                    public System.Action Handler { get; set; }
                                }
                                """;

        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = () =>
                                         {
                                                                           Baz(
                                                                               1,
                                                                               2);

                                             var y = 1;
                                         }
                                     };

                                     private static void Baz(int a, int b)
                                     {
                                     }
                                 }
                                 internal sealed class Config
                                 {
                                     public System.Action Handler { get; set; }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that inside an object initializer, a declaration behind the unbraced embedded statement of the preceding
    /// <c>if</c> statement takes the column one level below the line of its block's opening brace, not the column of the
    /// embedded statement or of the <c>if</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyMovedStatementTakesColumnBelowOpeningBraceBehindUnbracedEmbeddedStatement()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = () =>
                                        {
                                                                          if (Check())
                                                                              Baz(1, 2); {|#0:var|} y = 1;
                                        }
                                    };

                                    private static bool Check()
                                    {
                                        return true;
                                    }

                                    private static void Baz(int a, int b)
                                    {
                                    }
                                }
                                internal sealed class Config
                                {
                                    public System.Action Handler { get; set; }
                                }
                                """;

        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = () =>
                                         {
                                                                           if (Check())
                                                                               Baz(1, 2);

                                             var y = 1;
                                         }
                                     };

                                     private static bool Check()
                                     {
                                         return true;
                                     }

                                     private static void Baz(int a, int b)
                                     {
                                     }
                                 }
                                 internal sealed class Config
                                 {
                                     public System.Action Handler { get; set; }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that, inside an object initializer, a declaration moved off the line of its section's <c>case</c> label,
    /// which a preceding statement shares, takes the column one level below that label's line as written, where the
    /// label stands off its depth, rather than the label's own column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyMovedStatementTakesColumnBelowLabelLineWhenPrecedingStatementSharesIt()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                                          case 0: Method(1); {|#0:var|} y = 1;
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

        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                                           case 0: Method(1);

                                                                               var y = 1;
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

        await Verify(testCode, fixedCode, Diagnostics(RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a declaration moved off a line that starts with an earlier statement of its section takes the column
    /// one level below the line of the section's label, which is that statement's column, not one level below the line
    /// it leaves
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyDiagnosticKeepsSiblingColumnWhenPrecedingLineStartsWithEarlierSibling()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                case 0:
                                                    Method(1); Method(2); {|#0:var|} y = 1;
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

        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                 case 0:
                                                     Method(1); Method(2);

                                                     var y = 1;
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

        await Verify(testCode, fixedCode, Diagnostics(RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a declaration moved off a line that starts with a comment takes the column one level below the line of the
    /// section's label, not one level below the comment-led line it leaves, in an interpolated string that spans lines, where
    /// RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyDiagnosticKeepsSiblingColumnWhenPrecedingLineStartsWithComment()
    {
        const string source = """"
                              internal class RH5029
                              {
                                  private readonly Config _config = new Config
                                  {
                                      Handler = value => $"""
                                          {N(() =>
                                          {
                                              switch (value)
                                              {
                                                  case 0:
                                                      /* note */ Method(1); {|RH5029:var|} y = 1;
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
                                   internal class RH5029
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

                                                           var y = 1;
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
    /// Verifies that an explicitly braced switch section is unaffected: the target's direct parent is the block,
    /// not the section itself, so no label relationship applies.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyDiagnosticUsesBlockIndentationForExplicitlyBracedSwitchSection()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                case 0:
                                                {
                                                    Method(1); {|#0:var|} y = 1;
                                                    break;
                                                }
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

        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                 case 0:
                                                 {
                                                     Method(1);

                                                     var y = 1;
                                                     break;
                                                 }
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

        await Verify(testCode, fixedCode, Diagnostics(RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that outside an object initializer, a declaration moved off the line of a switch label that stands off its
    /// depth takes the column one level below that label's line as written, not the column of the switch statement's depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyMovedStatementFollowsMisindentedLabelLineOutsideObjectInitializer()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    public void Execute(int value)
                                    {
                                        switch (value)
                                        {
                                                          case 0: Method(1); {|#0:var|} y = 1;
                                                              break;
                                        }
                                    }

                                    private void Method(int value)
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     public void Execute(int value)
                                     {
                                         switch (value)
                                         {
                                                           case 0: Method(1);

                                                               var y = 1;
                                                               break;
                                         }
                                     }

                                     private void Method(int value)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that inside an object initializer, a local declaration on the line of a whole <c>switch</c> statement written
    /// on one physical line is moved one level below that line, which the <c>switch</c> keyword starts
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyMovedStatementTakesColumnBelowSwitchLineWhenWholeSwitchStatementStandsOnOneLineInsideInitializer()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value) { case 0: Method(1); {|RH5029:var|} y = 1; break; }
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

        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value) { case 0: Method(1);

                                                 var y = 1; break; }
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

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that, when the line on which the section's label starts begins with the label of an earlier section, the
    /// moved declaration takes the column one level below that line, whatever starts it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyMovedStatementTakesColumnBelowLabelLineThatStartsWithAnotherSectionsLabel()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                case 1: break; case 0: Method(1); {|#0:var|} y = 1;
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

        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                 case 1: break; case 0: Method(1);

                                                     var y = 1;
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

        await Verify(testCode, fixedCode, Diagnostics(RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that, when a comment precedes the section's label on the line on which the label starts, the moved declaration
    /// takes the column one level below that line, whose first character is the comment's, in an interpolated string that spans
    /// lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyMovedStatementTakesColumnBelowLabelLineThatStartsWithAComment()
    {
        const string source = """"
                              internal class RH5029
                              {
                                  private readonly Config _config = new Config
                                  {
                                      Handler = value => $"""
                                          {N(() =>
                                          {
                                              switch (value)
                                              {
                                                  /* note */ case 0: Method(1); {|RH5029:var|} y = 1;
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
                                   internal class RH5029
                                   {
                                       private readonly Config _config = new Config
                                       {
                                           Handler = value => $"""
                                               {N(() =>
                                               {
                                                   switch (value)
                                                   {
                                                       /* note */ case 0: Method(1);

                                                           var y = 1;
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
    /// moved declaration takes the column one level below that line, whatever starts it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyMovedStatementTakesColumnBelowLabelLineThatStartsWithAnEarlierSiblingSectionsStatement()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                case 1:
                                                    break; case 0: Method(1); {|#0:var|} y = 1;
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

        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                 case 1:
                                                     break; case 0: Method(1);

                                                         var y = 1;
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

        await Verify(testCode, fixedCode, Diagnostics(RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that Fix All moves both declarations that share the line of their section's label to the column one level
    /// below that line, as the single fixes applied in document order give: the first fix does not move the label's line, so
    /// the second declaration takes the same column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyFixAllMovesBothStatementsOnSharedLabelLineOneLevelBelowThatLine()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                case 0: Method(1); {|#0:var|} y = 1; Method(2); {|#1:var|} z = 2;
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

        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                 case 0: Method(1);

                                                     var y = 1; Method(2);

                                                     var z = 2;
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

        await Verify(testCode,
                     fixedCode,
                     static config => config.NumberOfFixAllIterations = 1,
                     Diagnostics(RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that inside an object initializer, a statement moved out from behind a statement that stands on the
    /// continuation line of a <c>case</c> label spanning two lines takes the column of the section's statements as
    /// written, the column of <c>break;</c>, not a column read from the label's continuation line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyMovedStatementTakesSectionColumnWhenLabelSpansMultipleLinesAndPrecedingStatementSharesItsContinuationLine()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                case 1 when
                                                    Check(value): Method(1); {|#0:var|} y = 1;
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

        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                 case 1 when
                                                     Check(value): Method(1);

                                                     var y = 1;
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

        await Verify(testCode, fixedCode, Diagnostics(RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies diagnostics are reported when a local declaration in a switch section directly follows a statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5029-001")]
    [Requirement("RH5029-002")]
    public async Task VerifyDiagnosticWhenLocalDeclarationInSwitchSectionIsNotPrecededByBlankLine()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    public void Execute(int value)
                                    {
                                        switch (value)
                                        {
                                            case 1:
                                                Consume();
                                                {|#0:var|} text = GetValue();
                                                break;
                                        }
                                    }

                                    private string GetValue()
                                    {
                                        return string.Empty;
                                    }

                                    private void Consume()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     public void Execute(int value)
                                     {
                                         switch (value)
                                         {
                                             case 1:
                                                 Consume();

                                                 var text = GetValue();
                                                 break;
                                         }
                                     }

                                     private string GetValue()
                                     {
                                         return string.Empty;
                                     }

                                     private void Consume()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies no diagnostics are reported when a local declaration is the first statement in a block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5029-001")]
    public async Task VerifyNoDiagnosticWhenLocalDeclarationIsFirstStatementInBlock()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    public void Execute()
                                    {
                                        var value = GetValue();
                                        Consume(value);
                                    }

                                    private string GetValue()
                                    {
                                        return string.Empty;
                                    }

                                    private void Consume(string value)
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies no diagnostics are reported when a local declaration is the first statement in a switch section
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5029-001")]
    public async Task VerifyNoDiagnosticWhenLocalDeclarationIsFirstStatementInSwitchSection()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    public void Execute(int value)
                                    {
                                        switch (value)
                                        {
                                            case 1:
                                                var text = GetValue();
                                                Consume(text);
                                                break;
                                        }
                                    }

                                    private string GetValue()
                                    {
                                        return string.Empty;
                                    }

                                    private void Consume(string value)
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies no diagnostics are reported for consecutive local declarations
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5029-001")]
    public async Task VerifyNoDiagnosticForConsecutiveLocalDeclarations()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    public void Execute()
                                    {
                                        Consume();

                                        var first = GetValue();
                                        var second = GetValue();
                                        Consume(first + second);
                                    }

                                    private string GetValue()
                                    {
                                        return string.Empty;
                                    }

                                    private void Consume()
                                    {
                                    }

                                    private void Consume(string value)
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies no diagnostics are reported when a local declaration already has a preceding blank line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5029-001")]
    public async Task VerifyNoDiagnosticWhenLocalDeclarationAlreadyHasPrecedingBlankLine()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    public void Execute()
                                    {
                                        Consume();

                                        var value = GetValue();
                                    }

                                    private string GetValue()
                                    {
                                        return string.Empty;
                                    }

                                    private void Consume()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies no diagnostics are reported when the line immediately preceding the local declaration is a
    /// preprocessor directive, which acts as a transparent boundary rather than ordinary preceding content
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-003")]
    public async Task VerifyNoDiagnosticWhenLocalDeclarationDirectlyFollowsPreprocessorDirective()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    public void Execute()
                                    {
                                        Consume();
                                #pragma warning disable CS0219
                                        var value = GetValue();
                                    }

                                    private string GetValue()
                                    {
                                        return string.Empty;
                                    }

                                    private void Consume()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies no diagnostics are reported when the local declaration directly follows an <c>#endif</c> directive.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-003")]
    public async Task VerifyNoDiagnosticWhenLocalDeclarationDirectlyFollowsEndIfDirective()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    public void Execute()
                                    {
                                        Consume();
                                #if true
                                        Consume();
                                #endif
                                        var value = GetValue();
                                    }

                                    private string GetValue()
                                    {
                                        return string.Empty;
                                    }

                                    private void Consume()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a local, const, or using declaration after another kind of statement is reported on its first token while a declaration after a declaration is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5029-001")]
    [Requirement("RH5029-002")]
    public async Task VerifyDiagnosticForFirstDeclarationOfEachRunIncludingConstAndUsingDeclarations()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, System.IDisposable resource)
                                    {
                                        var b = a;
                                        var c = b;
                                        a++;
                                        {|#0:var|} d = c;
                                        const int e = 1;

                                        M(d + e, resource);
                                        {|#1:const|} int f = 2;

                                        M(f, resource);
                                        {|#2:using|} var other = resource;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, System.IDisposable resource)
                                     {
                                         var b = a;
                                         var c = b;
                                         a++;

                                         var d = c;
                                         const int e = 1;

                                         M(d + e, resource);

                                         const int f = 2;

                                         M(f, resource);

                                         using var other = resource;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies a diagnostic is reported on the const keyword of a const declaration that directly follows another kind of statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5029-001")]
    [Requirement("RH5029-002")]
    public async Task VerifyDiagnosticForConstDeclarationAfterStatement()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        a++;
                                        {|#0:const|} int f = 2;

                                        return a + f;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int M(int a)
                                     {
                                         a++;

                                         const int f = 2;

                                         return a + f;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a diagnostic is reported on the using keyword of a using declaration that directly follows another kind of statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5029-001")]
    [Requirement("RH5029-002")]
    public async Task VerifyDiagnosticForUsingDeclarationAfterStatement()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, System.IDisposable resource)
                                    {
                                        a++;
                                        {|#0:using|} var other = resource;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, System.IDisposable resource)
                                     {
                                         a++;

                                         using var other = resource;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies no diagnostics are reported for a const declaration that directly follows a local declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5029-001")]
    public async Task VerifyNoDiagnosticForConstDeclarationAfterLocalDeclaration()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        var d = a;
                                        const int e = 1;

                                        return d + e;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies one application of the fix inserts exactly one blank line above a block comment that starts the reported
    /// local declaration's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyFixInsertsOneBlankLineAboveBlockCommentStartingDeclarationLine()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                        /* block */ {|RH5029:var|} b = a;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;

                                         /* block */ var b = a;
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies the spec example: inside an object initializer, the statement that follows a statement behind a case label
    /// spanning two lines takes the column of break, the section's statements as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyMovedStatementTakesSectionColumnForSpecExampleInsideObjectInitializer()
    {
        const string testCode = """
                                class Holder
                                {
                                    public System.Action<int> A { get; set; }
                                }

                                class C
                                {
                                    Holder Create()
                                    {
                                        return new Holder
                                        {
                                            A = value =>
                                            {
                                                switch (value)
                                                {
                                                    case 1 when
                                                        Check(value): Method(1); {|RH5029:var|} y = 1;
                                                        break;
                                                }
                                            },
                                        };
                                    }

                                    static bool Check(int value)
                                    {
                                        return value > 0;
                                    }

                                    static void Method(int value)
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class Holder
                                 {
                                     public System.Action<int> A { get; set; }
                                 }

                                 class C
                                 {
                                     Holder Create()
                                     {
                                         return new Holder
                                         {
                                             A = value =>
                                             {
                                                 switch (value)
                                                 {
                                                     case 1 when
                                                         Check(value): Method(1);

                                                         var y = 1;
                                                         break;
                                                 }
                                             },
                                         };
                                     }

                                     static bool Check(int value)
                                     {
                                         return value > 0;
                                     }

                                     static void Method(int value)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that inside an object initializer, the statement that follows a statement behind a case label spanning two
    /// lines takes the column of break under CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyMovedStatementTakesSectionColumnWhenLabelSpansMultipleLinesWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                case 1 when
                                                    Check(value): Method(1); {|RH5029:var|} y = 1;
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
        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                 case 1 when
                                                     Check(value): Method(1);

                                                     var y = 1;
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

        await Verify(NormalizeToCarriageReturnLineFeed(testCode),
                     NormalizeToCarriageReturnLineFeed(fixedCode),
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that inside an object initializer, the statement that follows a statement behind a case label whose when
    /// clause starts the continuation line takes the column of break
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyMovedStatementTakesSectionColumnWhenWhenClauseStartsContinuationLine()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                case 1
                                                    when Check(value): Method(1); {|RH5029:var|} y = 1;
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
        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                 case 1
                                                     when Check(value): Method(1);

                                                     var y = 1;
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

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that inside an object initializer, the statement that follows a statement behind the second of two case
    /// labels, which spans two lines, takes the column of break
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyMovedStatementTakesSectionColumnWhenSecondOfTwoLabelsSpansMultipleLines()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                case 0:
                                                case 1 when
                                                    Check(value): Method(1); {|RH5029:var|} y = 1;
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
        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                 case 0:
                                                 case 1 when
                                                     Check(value): Method(1);

                                                     var y = 1;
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

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that inside an object initializer, the statement that follows a statement behind a case label whose guard
    /// spans three lines takes the column of break
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyMovedStatementTakesSectionColumnWhenGuardSpansThreeLines()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                case 1 when
                                                    Check(value) &&
                                                    Check(value + 1): Method(1); {|RH5029:var|} y = 1;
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
        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                 case 1 when
                                                     Check(value) &&
                                                     Check(value + 1): Method(1);

                                                     var y = 1;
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

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that inside an anonymous object, the statement that follows a statement behind a case label spanning two
    /// lines takes the column of break
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyMovedStatementTakesSectionColumnWhenLabelSpansMultipleLinesInsideAnonymousObject()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    public object Create()
                                    {
                                        return new
                                        {
                                            Handler = (System.Action<int>)(value =>
                                            {
                                                switch (value)
                                                {
                                                    case 1 when
                                                        Check(value): Method(1); {|RH5029:var|} y = 1;
                                                        break;
                                                }
                                            }),
                                        };
                                    }

                                    private static bool Check(int value)
                                    {
                                        return true;
                                    }

                                    private static void Method(int value)
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     public object Create()
                                     {
                                         return new
                                         {
                                             Handler = (System.Action<int>)(value =>
                                             {
                                                 switch (value)
                                                 {
                                                     case 1 when
                                                         Check(value): Method(1);

                                                         var y = 1;
                                                         break;
                                                 }
                                             }),
                                         };
                                     }

                                     private static bool Check(int value)
                                     {
                                         return true;
                                     }

                                     private static void Method(int value)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that inside an object initializer, the statement that follows a statement starting its own line below a
    /// case label spanning two lines takes the column of break
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyMovedStatementKeepsSectionColumnWhenPrecedingStatementStartsItsOwnLineBelowMultiLineLabel()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                case 1 when
                                                    Check(value):
                                                    Method(1); {|RH5029:var|} y = 1;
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
        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                 case 1 when
                                                     Check(value):
                                                     Method(1);

                                                     var y = 1;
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

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that in a method body, outside any initializer, the statement that follows a statement behind a case label
    /// spanning two lines takes the column one level below the line on which the label starts, the column of break
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyMovedStatementTakesNestingColumnWhenLabelSpansMultipleLinesInMethodBody()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    public void Execute(int value)
                                    {
                                        switch (value)
                                        {
                                            case 1 when
                                                Check(value): Method(1); {|RH5029:var|} y = 1;
                                                break;
                                        }
                                    }

                                    private static bool Check(int value)
                                    {
                                        return true;
                                    }

                                    private static void Method(int value)
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     public void Execute(int value)
                                     {
                                         switch (value)
                                         {
                                             case 1 when
                                                 Check(value): Method(1);

                                                 var y = 1;
                                                 break;
                                         }
                                     }

                                     private static bool Check(int value)
                                     {
                                         return true;
                                     }

                                     private static void Method(int value)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that inside an object initializer, the local declaration that follows a statement on the continuation line
    /// of a multi-line case label, indented deeper than the label, is moved one level below the line on which the label
    /// starts, although no statement of the section starts its own line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyMovedStatementTakesColumnBelowLabelLineWhenOnlyStatementsOfSectionShareLabelContinuationLineDeeperThanLabel()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                case 1 when
                                                    Check(value): Method(1); {|RH5029:var|} y = 1; return;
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

        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                 case 1 when
                                                     Check(value): Method(1);

                                                     var y = 1; return;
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

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that inside an object initializer, the local declaration that follows a statement on the continuation line
    /// of a multi-line case label, in the column of the label, is moved one level below the line on which the label starts,
    /// although no statement of the section starts its own line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyMovedStatementTakesColumnBelowLabelLineWhenOnlyStatementsOfSectionShareLabelContinuationLineAtLabelColumn()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                case 1 when
                                                Check(value): Method(1); {|RH5029:var|} y = 1; return;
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

        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                 case 1 when
                                                 Check(value): Method(1);

                                                     var y = 1; return;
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

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that inside an object initializer, a local declaration that shares its line with the statement in front of it,
    /// which starts on the last line of a multi-line comment, is moved one level below the line of its block's opening brace,
    /// in an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyMovedStatementTakesColumnBelowOpeningBraceWhenPrecedingStatementStartsOnLastLineOfMultiLineCommentInsideObjectInitializer()
    {
        const string testCode = """"
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value => $"""
                                            {N(() =>
                                            {
                                                Method(0); /* x
                                                        y */ Method(1); {|RH5029:var|} y = 1;

                                                return 0;
                                            })}
                                            """
                                    };

                                    private static int N(System.Func<int> f) => f();

                                    private static void Method(int value)
                                    {
                                    }

                                    private static void Add(int left, int right)
                                    {
                                    }
                                }
                                internal sealed class Config
                                {
                                    public System.Func<int, string> Handler { get; set; }
                                }
                                """";

        const string fixedCode = """"
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value => $"""
                                             {N(() =>
                                             {
                                                 Method(0); /* x
                                                         y */ Method(1);

                                                 var y = 1;

                                                 return 0;
                                             })}
                                             """
                                     };

                                     private static int N(System.Func<int> f) => f();

                                     private static void Method(int value)
                                     {
                                     }

                                     private static void Add(int left, int right)
                                     {
                                     }
                                 }
                                 internal sealed class Config
                                 {
                                     public System.Func<int, string> Handler { get; set; }
                                 }
                                 """";

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that inside an object initializer, a local declaration that shares its line with the statement in front of
    /// it, which starts on the line of an earlier statement's wrapped argument, is moved one level below the line of its
    /// block's opening brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyMovedStatementTakesColumnBelowOpeningBraceWhenPrecedingStatementStartsOnWrappedArgumentLineInsideObjectInitializer()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            Add(value,
                                                1); Method(1); {|RH5029:var|} y = 1;
                                        }
                                    };

                                    private static void Method(int value)
                                    {
                                    }

                                    private static void Add(int left, int right)
                                    {
                                    }
                                }
                                internal sealed class Config
                                {
                                    public System.Action<int> Handler { get; set; }
                                }
                                """;

        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             Add(value,
                                                 1); Method(1);

                                             var y = 1;
                                         }
                                     };

                                     private static void Method(int value)
                                     {
                                     }

                                     private static void Add(int left, int right)
                                     {
                                     }
                                 }
                                 internal sealed class Config
                                 {
                                     public System.Action<int> Handler { get; set; }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that inside an object initializer, a local declaration that shares its line with the statement in front of
    /// it, which starts on the line of an earlier if statement's unbraced embedded statement, is moved one level below the
    /// line of its block's opening brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyMovedStatementTakesColumnBelowOpeningBraceWhenPrecedingStatementStartsOnLineOfNestedUnbracedStatementInsideObjectInitializer()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            if (value > 2)
                                                Method(0); Method(1); {|RH5029:var|} y = 1;
                                        }
                                    };

                                    private static void Method(int value)
                                    {
                                    }

                                    private static void Add(int left, int right)
                                    {
                                    }
                                }
                                internal sealed class Config
                                {
                                    public System.Action<int> Handler { get; set; }
                                }
                                """;

        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             if (value > 2)
                                                 Method(0); Method(1);

                                             var y = 1;
                                         }
                                     };

                                     private static void Method(int value)
                                     {
                                     }

                                     private static void Add(int left, int right)
                                     {
                                     }
                                 }
                                 internal sealed class Config
                                 {
                                     public System.Action<int> Handler { get; set; }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that inside an object initializer, a local declaration that shares its line with the statement in front of it,
    /// which starts on the last line of a multi-line comment behind the case label, is moved one level below the line on which
    /// the label starts, in an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyMovedStatementTakesColumnBelowLabelLineWhenPrecedingStatementStartsOnLastLineOfMultiLineCommentInSwitchSectionInsideObjectInitializer()
    {
        const string testCode = """"
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value => $"""
                                            {N(() =>
                                            {
                                                switch (value)
                                                {
                                                    case 1: /* x
                                                            y */ Method(1); {|RH5029:var|} y = 1; return 0;
                                                }

                                                return 0;
                                            })}
                                            """
                                    };

                                    private static int N(System.Func<int> f) => f();

                                    private static void Method(int value)
                                    {
                                    }

                                    private static void Add(int left, int right)
                                    {
                                    }
                                }
                                internal sealed class Config
                                {
                                    public System.Func<int, string> Handler { get; set; }
                                }
                                """";

        const string fixedCode = """"
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value => $"""
                                             {N(() =>
                                             {
                                                 switch (value)
                                                 {
                                                     case 1: /* x
                                                             y */ Method(1);

                                                         var y = 1; return 0;
                                                 }

                                                 return 0;
                                             })}
                                             """
                                     };

                                     private static int N(System.Func<int> f) => f();

                                     private static void Method(int value)
                                     {
                                     }

                                     private static void Add(int left, int right)
                                     {
                                     }
                                 }
                                 internal sealed class Config
                                 {
                                     public System.Func<int, string> Handler { get; set; }
                                 }
                                 """";

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that inside an object initializer, a local declaration that shares its line with the statement in front of
    /// it, which starts on the line of an earlier block statement's closing brace, is moved one level below the line of its
    /// block's opening brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyMovedStatementTakesColumnBelowOpeningBraceWhenPrecedingStatementStartsOnLineOfClosingBraceOfEarlierBlockInsideObjectInitializer()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            if (value > 2)
                                            {
                                                Method(0);
                                            } Method(1); {|RH5029:var|} y = 1;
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

        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             if (value > 2)
                                             {
                                                 Method(0);
                                             } Method(1);

                                             var y = 1;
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

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that inside an object initializer, the local declarations behind the continuation lines of multi-line case
    /// labels are each moved one level below the line on which their section's label starts, whether the continuation is
    /// deeper than the label or in its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyMovedStatementsTakeColumnBelowTheirLabelLinesWhenOnlyAnotherSectionsStatementStartsItsOwnLine()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                case 1 when
                                                    value > 0: Method(1); {|RH5029:var|} y = 1; return;
                                                case 2 when
                                                value > 1: Method(2); {|RH5029:var|} z = 2; return;
                                                default:
                                                    return;
                                            }
                                        }
                                    };

                                    private static void Method(int value)
                                    {
                                    }

                                    private static void Add(int left, int right)
                                    {
                                    }
                                }
                                internal sealed class Config
                                {
                                    public System.Action<int> Handler { get; set; }
                                }
                                """;

        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                 case 1 when
                                                     value > 0: Method(1);

                                                     var y = 1; return;
                                                 case 2 when
                                                 value > 1: Method(2);

                                                     var z = 2; return;
                                                 default:
                                                     return;
                                             }
                                         }
                                     };

                                     private static void Method(int value)
                                     {
                                     }

                                     private static void Add(int left, int right)
                                     {
                                     }
                                 }
                                 internal sealed class Config
                                 {
                                     public System.Action<int> Handler { get; set; }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that inside an object initializer, a local declaration that shares its line with the statement in front of it,
    /// which starts on the last line of a multi-line comment that starts its own line above, is moved one level below the line
    /// of its block's opening brace, in an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyMovedStatementTakesColumnBelowOpeningBraceWhenPrecedingStatementStartsOnLastLineOfMultiLineCommentStartingItsOwnLineInsideObjectInitializer()
    {
        const string testCode = """"
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value => $"""
                                            {N(() =>
                                            {
                                                Method(0);
                                                /* x
                                                        y */ Method(1); {|RH5029:var|} y = 1;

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

        const string fixedCode = """"
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value => $"""
                                             {N(() =>
                                             {
                                                 Method(0);
                                                 /* x
                                                         y */ Method(1);

                                                 var y = 1;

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

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that inside an object initializer, the local declaration that follows a statement on the continuation line
    /// of a multi-line case label takes the column one level below the line on which the label starts, although another
    /// statement of its section starts behind a comment on a line of its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyMovedStatementTakesColumnOfSectionStatementLineStartingWithCommentWhenLabelSpansMultipleLines()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                case 1 when
                                                    value > 0: Method(1); {|RH5029:var|} y = 1;
                                                    /* c */ break;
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
        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                 case 1 when
                                                     value > 0: Method(1);

                                                     var y = 1;
                                                     /* c */ break;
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

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that inside an object initializer, the local declaration that follows a statement on the continuation line of a
    /// multi-line case label is moved one level below the line on which the label starts, also when the only other statement of
    /// its section stands behind the last line of a multi-line comment that starts on an earlier line, in an interpolated
    /// string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyMovedStatementTakesColumnBelowLabelLineWhenOnlySectionStatementBelowLabelContinuationStandsBehindTailOfMultiLineComment()
    {
        const string testCode = """"
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value => $"""
                                            {N(() =>
                                            {
                                                switch (value)
                                                {
                                                    case 1 when
                                                        value > 0: Method(1); {|RH5029:var|} y = 1; /* c
                                                        d */ break;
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

        const string fixedCode = """"
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value => $"""
                                             {N(() =>
                                             {
                                                 switch (value)
                                                 {
                                                     case 1 when
                                                         value > 0: Method(1);

                                                         var y = 1; /* c
                                                         d */ break;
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

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that inside an object initializer, the local declaration that follows a statement on the continuation line
    /// of a multi-line case label takes the column one level below the line on which the label starts, not the column of
    /// another statement of its section that stands two columns right of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyMovedStatementTakesColumnBelowLabelLineRatherThanColumnOfSectionStatementWhenLabelSpansMultipleLines()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                case 1 when
                                                    value > 0: Method(1); {|RH5029:var|} y = 1;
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
        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                 case 1 when
                                                     value > 0: Method(1);

                                                     var y = 1;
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

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that inside an object initializer, the local declaration that follows a statement on the continuation line
    /// of a multi-line case label is moved one level below the line on which the label starts, also when the only other
    /// statement of its section stands behind the last line of a multi-line comment that starts its own line below the
    /// continuation line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyMovedStatementTakesColumnBelowLabelLineWhenOnlySectionStatementBelowLabelContinuationStandsBehindTailOfMultiLineCommentStartingItsOwnLine()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                case 1 when
                                                    value > 0: Method(1); {|RH5029:var|} y = 1;
                                                    /* c
                                                            d */ break;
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

        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                 case 1 when
                                                     value > 0: Method(1);

                                                     var y = 1;
                                                     /* c
                                                             d */ break;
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

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the empty line directly below an endif directive is blank, so the local declaration below the comment line
    /// under it is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLANK-001")]
    public async Task VerifyNoDiagnosticWhenEmptyLineFollowsEndIfDirective()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                #if DEBUG
                                        a--;
                                #endif

                                        // note
                                        var b = a;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a local declaration that follows another kind of statement inside an interpolation of a non-verbatim interpolated string, also behind a verbatim one, is not
    /// reported when the code is compiled with C# 10, while a local declaration that follows another kind of statement that only contains an interpolated string is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-005")]
    public async Task LocalDeclarationAfterStatementInsideANonVerbatimInterpolationIsNotReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"a {F(() => { var a = 1; a++; var b = a; return b; })} b";

                                    string N() => $@"x {$"a {F(() => { var a = 1; a++; var b = a; return b; })} b"} y";

                                    int O()
                                    {
                                        var a = 1;

                                        a++;
                                        {|RH5029:var|} b = $"{a}".Length;

                                        return b;
                                    }
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies a local declaration that follows another kind of statement inside an interpolation of a non-verbatim interpolated string, also behind a verbatim one, is
    /// reported when the code is compiled with C# 11
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-005")]
    public async Task LocalDeclarationAfterStatementInsideANonVerbatimInterpolationIsReportedFromCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"a {F(() => { var a = 1; a++; {|RH5029:var|} b = a; return b; })} b";

                                    string N() => $@"x {$"a {F(() => { var a = 1; a++; {|RH5029:var|} b = a; return b; })} b"} y";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies a local declaration that follows another kind of statement inside an interpolation of a verbatim interpolated string, written <c>$@</c> or <c>@$</c>, is
    /// reported when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-005")]
    public async Task LocalDeclarationAfterStatementInsideAVerbatimInterpolationIsReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $@"a {F(() => { var a = 1; a++; {|RH5029:var|} b = a; return b; })} b";

                                    string P() => @$"a {F(() => { var a = 1; a++; {|RH5029:var|} b = a; return b; })} b";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies the SHARED-STMT-007 example inside an object initializer: statements behind a <c>case</c> label that
    /// continues on a second line, with the continuation one level deeper than the label in the first section and in the
    /// label's column in the second, take the column one level below the line on which each label starts
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-007")]
    public async Task SpecExampleMovedStatementsBehindLabelContinuationsTakeColumnBelowTheLineOnWhichEachLabelStarts()
    {
        const string testCode = """
                                class Holder
                                {
                                    public System.Func<int, int> F { get; set; }
                                }

                                class C
                                {
                                    Holder Create()
                                    {
                                        return new Holder
                                        {
                                            F = value =>
                                            {
                                                switch (value)
                                                {
                                                    case 1 when
                                                        Check(value): Method(1); {|RH5029:var|} y = 1; return y;
                                                    case 2 when
                                                    Check(value): Method(2); {|RH5029:var|} z = 2; return z;
                                                    default:
                                                        return 0;
                                                }
                                            },
                                        };
                                    }

                                    static bool Check(int value)
                                    {
                                        return value > 0;
                                    }

                                    static void Method(int value)
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class Holder
                                 {
                                     public System.Func<int, int> F { get; set; }
                                 }

                                 class C
                                 {
                                     Holder Create()
                                     {
                                         return new Holder
                                         {
                                             F = value =>
                                             {
                                                 switch (value)
                                                 {
                                                     case 1 when
                                                         Check(value): Method(1);

                                                         var y = 1; return y;
                                                     case 2 when
                                                     Check(value): Method(2);

                                                         var z = 2; return z;
                                                     default:
                                                         return 0;
                                                 }
                                             },
                                         };
                                     }

                                     static bool Check(int value)
                                     {
                                         return value > 0;
                                     }

                                     static void Method(int value)
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, "\n");
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    public void Execute()
                                    {
                                        Consume();
                                        {|#0:var|} first = GetValue();
                                        Consume(first);
                                        {|#1:var|} second = GetValue();
                                        Consume(second);
                                    }

                                    private string GetValue()
                                    {
                                        return string.Empty;
                                    }

                                    private void Consume()
                                    {
                                    }

                                    private void Consume(string value)
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     public void Execute()
                                     {
                                         Consume();

                                         var first = GetValue();
                                         Consume(first);

                                         var second = GetValue();
                                         Consume(second);
                                     }

                                     private string GetValue()
                                     {
                                         return string.Empty;
                                     }

                                     private void Consume()
                                     {
                                     }

                                     private void Consume(string value)
                                     {
                                     }
                                 }
                                 """;

        // Two independent consumption/declaration pairs, each missing its separating blank line, so the second
        // fix's insertion point is unaffected by the first occurrence's own blank-line insertion
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
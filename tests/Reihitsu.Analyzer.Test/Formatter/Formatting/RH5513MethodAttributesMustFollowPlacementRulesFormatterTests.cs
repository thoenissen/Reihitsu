using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5513MethodAttributesMustFollowPlacementRulesAnalyzer"/>
/// </summary>
[TestClass]
public class RH5513MethodAttributesMustFollowPlacementRulesFormatterTests : FormatterTestsBase<RH5513MethodAttributesMustFollowPlacementRulesAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter fixes the rule violation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesRuleViolation()
    {
        const string input = """
                                internal class Example
                                {
                                    {|#0:[First]|} internal void M() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     [First]
                                     internal void M()
                                     {
                                     }
                                 }

                                 sealed class FirstAttribute : System.Attribute;

                                 sealed class SecondAttribute : System.Attribute;
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5513MethodAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter keeps the own attribute lists of lambdas on the lambdas' lines and the rule leaves them
    /// unreported, so formatter and rule agree
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("SHARED-ATTR-027")]
    public async Task VerifyFormatterKeepsTheListsOfLambdasOnTheirLinesAndTheRuleIsClean()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> a = [A] (int x) => x;
                                        Func<int, int> m = [method: A] static (int x) => x;
                                        Func<int, int> r = [return: A] (int x) => x;
                                    }
                                }

                                sealed class A : Attribute;
                                """;

        await VerifyFormatter(testData);
    }

    /// <summary>
    /// Verifies that the formatter moves a lambda written below its own attribute list onto the list's line and the rule,
    /// which does not report that list, stays clean before and after formatting
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("SHARED-ATTR-027")]
    public async Task VerifyFormatterJoinsALambdaBelowItsListAndTheRuleIsClean()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> a = [A]
                                            (int x) => x;
                                    }
                                }

                                sealed class A : Attribute;
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int> a = [A] (int x) => x;
                                     }
                                 }

                                 sealed class A : Attribute;
                                 """;

        await VerifyFormatter(testData, fixedData);
    }

    /// <summary>
    /// Verifies that a <c>param:</c> list on its own line in front of a list of another target, with the method on the line
    /// behind that list, is the shape the formatter leaves unchanged and the rule leaves unreported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("SHARED-ATTR-028")]
    public async Task VerifyFormatterKeepsAParamListOnItsOwnLineInFrontOfAListOfAnotherTargetAndTheRuleIsClean()
    {
        const string testData = """
                                using System;

                                internal sealed class A : Attribute;

                                internal sealed class B : Attribute;

                                internal class C
                                {
                                    [param: A]
                                    [B]
                                    internal void U()
                                    {
                                    }
                                }
                                """;

        await VerifyFormatter(testData);
    }

    /// <summary>
    /// Verifies that the formatter places a method's attribute list with a comment, a line comment, or a directive between its
    /// brackets on a line of its own, and that the analyzer reports nothing on the result
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-069")]
    public async Task VerifyFormatterPlacesAListWithACommentOrDirectiveBetweenItsBracketsOnALineOfItsOwn()
    {
        const string input = """
                             sealed class A : System.Attribute;

                             sealed class B : System.Attribute;

                             class C
                             {
                                 {|#0:[A /* c */]|} void M()
                                 {
                                 }

                                 {|#1:[A // c
                                  ]|} void N()
                                 {
                                 }

                                 {|#2:[A
                             #if DEBUG
                                 , B
                             #endif
                                  ]|} void O()
                                 {
                                 }
                             }
                             """;
        const string fixedData = """
                                 sealed class A : System.Attribute;

                                 sealed class B : System.Attribute;

                                 class C
                                 {
                                     [A /* c */]
                                     void M()
                                     {
                                     }

                                     [A // c
                                      ]
                                     void N()
                                     {
                                     }

                                     [A
                                 #if DEBUG
                                     , B
                                 #endif
                                      ]
                                     void O()
                                     {
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5513MethodAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies that the formatter places the <c>typevar:</c> and <c>param:</c> lists of methods on lines of their own, and
    /// that the analyzer reports nothing on the result
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-001")]
    [Requirement("SHARED-ATTR-028")]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyFormatterClearsTheDiagnosticOfParamAndTypevarListsOnMethods()
    {
        const string input = """
                             sealed class A : System.Attribute;

                             sealed class B : System.Attribute;

                             class C
                             {
                                 {|RH5513:[typevar: A]|} void N<T>()
                                 {
                                 }

                                 {|RH5513:[param: A]|} {|RH5513:[B]|} void M()
                                 {
                                 }
                             }
                             """;
        const string fixedData = """
                                 sealed class A : System.Attribute;

                                 sealed class B : System.Attribute;

                                 class C
                                 {
                                     [typevar: A]
                                     void N<T>()
                                     {
                                     }

                                     [param: A]
                                     [B]
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter starts the list of a local function behind a statement, an empty statement, and a switch label on its own line,
    /// which clears the diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-010")]
    [Requirement("FMT-BREAK-006")]
    [Requirement("FMT-BREAK-027")]
    public async Task FormatterStartsAListBehindAStatementOnItsOwnLineAndClearsTheDiagnostic()
    {
        const string input = """
                             class C
                             {
                                 void M(int i)
                                 {
                                     i++; {|RH5513:[A]|}
                                     void K()
                                     {
                                     }

                                     ; {|RH5513:[A]|}
                                     void L()
                                     {
                                     }

                                     i++; ; {|RH5513:[A]|}
                                     void N()
                                     {
                                     }

                                     switch (i)
                                     {
                                         case 1: {|RH5513:[A]|}
                                             void O()
                                             {
                                             }

                                             break;
                                         case 2: ; {|RH5513:[A]|}
                                             void P()
                                             {
                                             }

                                             break;
                                     }
                                 }
                             }

                             sealed class A : System.Attribute;
                             """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int i)
                                     {
                                         i++;
                                         [A]
                                         void K()
                                         {
                                         }

                                         ;
                                         [A]
                                         void L()
                                         {
                                         }

                                         i++;;
                                         [A]
                                         void N()
                                         {
                                         }

                                         switch (i)
                                         {
                                             case 1:
                                                 {
                                                     [A]
                                                     void O()
                                                     {
                                                     }
                                                 }
                                                 break;

                                             case 2:
                                                 {
                                                     ;
                                                     [A]
                                                     void P()
                                                     {
                                                     }
                                                 }
                                                 break;
                                         }
                                     }
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter keeps the list of a local function on the line of the <c>goto</c> label in front of it, where the rule does not
    /// report it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-010")]
    [Requirement("SHARED-ATTR-031")]
    public async Task FormatterKeepsAListBehindALabelThatTheRuleDoesNotReport()
    {
        const string input = """
                             class C
                             {
                                 void M(int i)
                                 {
                                     goto x;
                                     x: [A]
                                     void N()
                                     {
                                     }
                                 }
                             }

                             sealed class A : System.Attribute;
                             """;

        await VerifyFormatter(input);
    }

    #endregion // Tests
}
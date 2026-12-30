using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5514MethodAttributeListsMustFollowShapeRulesAnalyzer"/> and <see cref="RH5514MethodAttributeListsMustFollowShapeRulesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5514MethodAttributeListsMustFollowShapeRulesAnalyzerTests : BatchCodeFixTestsBase<RH5514MethodAttributeListsMustFollowShapeRulesAnalyzer, RH5514MethodAttributeListsMustFollowShapeRulesCodeFixProvider>
{
    #region Constants

    /// <summary>
    /// Declarations of the attributes the split examples use, appended to each example
    /// </summary>
    private const string AttributeDeclarations = """

                                                 sealed class A : System.Attribute
                                                 {
                                                 }
                                                 sealed class B : System.Attribute
                                                 {
                                                 }
                                                 sealed class D2 : System.Attribute
                                                 {
                                                 }
                                                 """;

    /// <summary>
    /// Declarations of the attributes the examples with attribute arguments use, appended to each example
    /// </summary>
    private const string ArgumentAttributeDeclarations = """

                                                         sealed class A : System.Attribute
                                                         {
                                                             public A(int x, int y)
                                                             {
                                                             }
                                                         }
                                                         sealed class B : System.Attribute
                                                         {
                                                         }
                                                         sealed class S : System.Attribute
                                                         {
                                                             public S(string s)
                                                             {
                                                             }
                                                         }
                                                         """;

    /// <summary>
    /// Declarations of the attributes with one argument that the example of what each new list holds uses, appended to it
    /// </summary>
    private const string SingleArgumentAttributeDeclarations = """

                                                               sealed class A : System.Attribute
                                                               {
                                                                   public A(int x)
                                                                   {
                                                                   }
                                                               }
                                                               sealed class B : System.Attribute
                                                               {
                                                                   public B(int x)
                                                                   {
                                                                   }
                                                               }
                                                               """;

    /// <summary>
    /// Declaration of an attribute that one declaration may carry several times, appended to each example that uses it
    /// </summary>
    private const string RepeatableAttributeDeclaration = """

                                                          [System.AttributeUsage(System.AttributeTargets.Method, AllowMultiple = true)]
                                                          sealed class R : System.Attribute
                                                          {
                                                              public R(int x)
                                                              {
                                                              }
                                                          }
                                                          """;

    /// <summary>
    /// Declarations of the four attributes the examples with two lists of one method use, appended to each example
    /// </summary>
    private const string OrdinalAttributeDeclarations = """

                                                        sealed class FirstAttribute : System.Attribute
                                                        {
                                                        }
                                                        sealed class SecondAttribute : System.Attribute
                                                        {
                                                        }
                                                        sealed class ThirdAttribute : System.Attribute
                                                        {
                                                        }
                                                        sealed class FourthAttribute : System.Attribute
                                                        {
                                                        }
                                                        """;

    /// <summary>
    /// Declarations of the attributes whose argument is optional that the examples with a syntax error use, appended to each
    /// example
    /// </summary>
    private const string OptionalArgumentAttributeDeclarations = """

                                                                 sealed class A : System.Attribute
                                                                 {
                                                                     public A(int x = 0)
                                                                     {
                                                                     }
                                                                 }
                                                                 sealed class B : System.Attribute
                                                                 {
                                                                     public B(int x = 0)
                                                                     {
                                                                     }
                                                                 }
                                                                 """;

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Verifies the example of SHARED-ATTR-027: no own attribute list of a lambda is reported, whatever its target, whether it
    /// shares its line with the lambda or starts a line of its own, and however many attributes it holds
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-027")]
    public async Task VerifyNoDiagnosticForTheOwnAttributeListsOfALambda()
    {
        await Verify(LambdaOwnAttributeListSources.EveryTarget);
    }

    /// <summary>
    /// Verifies that policy violations are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5514-001")]
    [Requirement("RH5514-003")]
    [Requirement("RH5514-004")]
    [Requirement("SHARED-ATTR-013")]
    [Requirement("SHARED-ATTR-016")]
    [Requirement("SHARED-ATTR-017")]
    public async Task VerifyDiagnosticAndCodeFixForPolicyViolation()
    {
        const string testData = """
                                internal class Example
                                {
                                    {|#0:[First, Second]|}
                                    internal void M() { }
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
                                     [Second]
                                     internal void M() { }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5514MethodAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that compliant code is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5514-001")]
    [Requirement("SHARED-ATTR-013")]
    public async Task VerifyNoDiagnosticForCompliantCode()
    {
        const string testData = """
                                internal class Example
                                {
                                    [First]
                                    [Second]
                                    internal void M() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that commented violations are still reported without offering an unsafe code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5514-005")]
    [Requirement("SHARED-ATTR-019")]
    public async Task VerifyDiagnosticWithoutCodeFixWhenCommentsArePresent()
    {
        const string testData = """
                                internal class Example
                                {
                                    {|#0:[First, /* keep */ Second]|}
                                    internal void M() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;
        const string codeFixData = """
                                   internal class Example
                                   {
                                       [First, /* keep */ Second]
                                       internal void M() { }
                                   }
                                   sealed class FirstAttribute : System.Attribute
                                   {
                                   }
                                   sealed class SecondAttribute : System.Attribute
                                   {
                                   }
                                   """;

        await Verify(testData,
                     Diagnostics(RH5514MethodAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5514MethodAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<AttributeListSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that the multi-attribute lists of a method, a local function, an operator, a destructor, and a <c>method:</c> list are reported, while the list of a lambda is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5514-001")]
    [Requirement("RH5514-003")]
    [Requirement("SHARED-ATTR-013")]
    [Requirement("SHARED-ATTR-016")]
    [Requirement("SHARED-ATTR-027")]
    public async Task VerifyDiagnosticForMultiAttributeListsOfEveryMethodKind()
    {
        const string testData = """
                                class C
                                {
                                    {|#0:[A, B]|}
                                    void M()
                                    {
                                        {|#1:[A, B]|}
                                        void L()
                                        {
                                        }

                                        System.Action a = [A, B] () => { };
                                    }

                                    {|#2:[A, B]|}
                                    public static C operator +(C a, C b) => a;

                                    {|#3:[A, B]|}
                                    ~C()
                                    {
                                    }

                                    {|#4:[method: A, B]|}
                                    void N()
                                    {
                                    }
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH5514MethodAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat, 5));
    }

    /// <summary>
    /// Verifies that a multi-attribute list of an accessor is left to the accessor rule, although it resolves to the method target
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5514-002")]
    public async Task VerifyNoDiagnosticForMultiAttributeAccessorList()
    {
        const string testData = """
                                class C
                                {
                                    int P
                                    {
                                        [A, B]
                                        get;
                                        set;
                                    }
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a multi-attribute list is reported both on its own line and on the line of its method, while single-attribute lists are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5514-001")]
    [Requirement("SHARED-ATTR-013")]
    public async Task VerifyDiagnosticForMultiAttributeListWhetherOnItsOwnLineOrSharingIt()
    {
        const string testData = """
                                class C
                                {
                                    {|#0:[A, B]|}
                                    void M()
                                    {
                                    }

                                    {|#1:[A, B]|} void N()
                                    {
                                    }

                                    [A]
                                    [B]
                                    void O()
                                    {
                                    }
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH5514MethodAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that the code fix replaces the method attribute list by one list per attribute, each on its own line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5514-004")]
    [Requirement("SHARED-ATTR-017")]
    public async Task VerifyCodeFixGivesEachMethodAttributeAListOfItsOwn()
    {
        const string testData = """
                                class C
                                {
                                    {|#0:[A, B]|}
                                    void M()
                                    {
                                    }
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A]
                                     [B]
                                     void M()
                                     {
                                     }
                                 }
                                 sealed class A : System.Attribute
                                 {
                                 }
                                 sealed class B : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5514MethodAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix keeps a documentation comment in front of the first new list inside a namespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5514-004")]
    [Requirement("SHARED-ATTR-017")]
    public async Task VerifyCodeFixKeepsDocumentationCommentAroundTheSplitLists()
    {
        const string source = """
                              namespace N
                              {
                                  class C
                                  {
                                      /// <summary>M</summary>
                                      {|RH5514:[A, B]|}
                                      void M()
                                      {
                                      }

                                      {|RH5514:[method: A, B]|}
                                      void O()
                                      {
                                      }
                                  }
                              }
                              sealed class A : System.Attribute
                              {
                              }
                              sealed class B : System.Attribute
                              {
                              }
                              """;
        const string fixedSource = """
                                   namespace N
                                   {
                                       class C
                                       {
                                           /// <summary>M</summary>
                                           [A]
                                           [B]
                                           void M()
                                           {
                                           }

                                           [method: A]
                                           [method: B]
                                           void O()
                                           {
                                           }
                                       }
                                   }
                                   sealed class A : System.Attribute
                                   {
                                   }
                                   sealed class B : System.Attribute
                                   {
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the code fix splits the list of a local function in a switch section at the indentation of the section's statements
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5514-004")]
    [Requirement("SHARED-ATTR-017")]
    public async Task VerifyCodeFixSplitsLocalFunctionListInsideSwitchSection()
    {
        const string testData = """
                                class C
                                {
                                    void M(int i)
                                    {
                                        switch (i)
                                        {
                                            case 1:
                                                {|#0:[A, B]|}
                                                void L()
                                                {
                                                }
                                                break;
                                        }
                                    }
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int i)
                                     {
                                         switch (i)
                                         {
                                             case 1:
                                                 [A]
                                                 [B]
                                                 void L()
                                                 {
                                                 }
                                                 break;
                                         }
                                     }
                                 }
                                 sealed class A : System.Attribute
                                 {
                                 }
                                 sealed class B : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5514MethodAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix replaces the method attribute list by one list per attribute, each on its own line, under CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5514-004")]
    [Requirement("SHARED-ATTR-017")]
    [Requirement("SHARED-FIX-008")]
    public async Task VerifyCodeFixGivesEachMethodAttributeAListOfItsOwnWithCarriageReturnLineFeed()
    {
        const string testData = """
                                class C
                                {
                                    {|#0:[A, B]|}
                                    void M()
                                    {
                                    }
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A]
                                     [B]
                                     void M()
                                     {
                                     }
                                 }
                                 sealed class A : System.Attribute
                                 {
                                 }
                                 sealed class B : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(fixedData),
                     Diagnostics(RH5514MethodAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));

        Assert.AreEqual(NormalizeToCarriageReturnLineFeed(fixedData),
                        await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(RemoveMarkup(testData))),
                        "Every line break the fix inserts must be CRLF.");
    }

    /// <summary>
    /// Verifies that the code fix keeps a documentation comment in front of the first new list inside a namespace, under CRLF
    /// line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5514-004")]
    [Requirement("SHARED-ATTR-017")]
    public async Task VerifyCodeFixKeepsDocumentationCommentAroundTheSplitListsWithCarriageReturnLineFeed()
    {
        const string source = """
                              namespace N
                              {
                                  class C
                                  {
                                      /// <summary>M</summary>
                                      {|RH5514:[A, B]|}
                                      void M()
                                      {
                                      }

                                      {|RH5514:[method: A, B]|}
                                      void O()
                                      {
                                      }
                                  }
                              }
                              sealed class A : System.Attribute
                              {
                              }
                              sealed class B : System.Attribute
                              {
                              }
                              """;
        const string fixedSource = """
                                   namespace N
                                   {
                                       class C
                                       {
                                           /// <summary>M</summary>
                                           [A]
                                           [B]
                                           void M()
                                           {
                                           }

                                           [method: A]
                                           [method: B]
                                           void O()
                                           {
                                           }
                                       }
                                   }
                                   sealed class A : System.Attribute
                                   {
                                   }
                                   sealed class B : System.Attribute
                                   {
                                   }
                                   """;

        await Verify(NormalizeToCarriageReturnLineFeed(source), NormalizeToCarriageReturnLineFeed(fixedSource));
    }

    /// <summary>
    /// Verifies that the code fix splits the list of a local function in a switch section at the indentation of the section's statements, under CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5514-004")]
    [Requirement("SHARED-ATTR-017")]
    public async Task VerifyCodeFixSplitsLocalFunctionListInsideSwitchSectionWithCarriageReturnLineFeed()
    {
        const string testData = """
                                class C
                                {
                                    void M(int i)
                                    {
                                        switch (i)
                                        {
                                            case 1:
                                                {|#0:[A, B]|}
                                                void L()
                                                {
                                                }
                                                break;
                                        }
                                    }
                                }
                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int i)
                                     {
                                         switch (i)
                                         {
                                             case 1:
                                                 [A]
                                                 [B]
                                                 void L()
                                                 {
                                                 }
                                                 break;
                                         }
                                     }
                                 }
                                 sealed class A : System.Attribute
                                 {
                                 }
                                 sealed class B : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(fixedData),
                     Diagnostics(RH5514MethodAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the spec example: each further list starts a new line in the column of the reported list, behind a
    /// documentation comment, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5514-004")]
    [Requirement("SHARED-ATTR-017")]
    public async Task SplitFixStartsEachFurtherListOnANewLine(string endOfLine)
    {
        const string source = """
                              namespace N
                              {
                                  class C
                                  {
                                      /// <summary>M</summary>
                                      {|RH5514:[A, B]|}
                                      void M()
                                      {
                                      }

                                      {|RH5514:[method: A, B]|}
                                      void O()
                                      {
                                      }
                                  }
                              }

                              sealed class A : System.Attribute;

                              sealed class B : System.Attribute;
                              """;
        const string fixedSource = """
                                   namespace N
                                   {
                                       class C
                                       {
                                           /// <summary>M</summary>
                                           [A]
                                           [B]
                                           void M()
                                           {
                                           }

                                           [method: A]
                                           [method: B]
                                           void O()
                                           {
                                           }
                                       }
                                   }

                                   sealed class A : System.Attribute;

                                   sealed class B : System.Attribute;
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: braces indented differently from the list, a directive and comments above and below the
    /// list keep their columns, and the new list starts in the column of the reported one, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5514-004")]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixKeepsTheCodeAroundTheListAsWritten(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                class C
                                {
                                #pragma warning disable CS0001
                                // c
                                    {|RH5514:[A, B]|}
                                        // d
                                    void M()
                                    {
                                    }
                                }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                 class C
                                 {
                                 #pragma warning disable CS0001
                                 // c
                                     [A]
                                     [B]
                                         // d
                                     void M()
                                     {
                                     }
                                 }
                                 }
                                 """;

        await VerifySplitFix(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: whitespace at the end of the line above the list, on a line that holds only whitespace,
    /// and behind the reported list stays, the last behind the last new list, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5514-004")]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixKeepsTheWhitespaceAtTheEndOfTheLinesAroundTheList(string endOfLine)
    {
        var testData = ExpandWhitespaceMarkers("""
                                               class C
                                               {
                                                   int _f;···
                                               ····
                                                   {|RH5514:[A, B]|}···
                                                   void M()
                                                   {
                                                   }
                                               }
                                               """);
        var fixedData = ExpandWhitespaceMarkers("""
                                                class C
                                                {
                                                    int _f;···
                                                ····
                                                    [A]
                                                    [B]···
                                                    void M()
                                                    {
                                                    }
                                                }
                                                """);

        await VerifySplitFix(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: only the reported list behind another list on its line is split, and the declaration
    /// behind it stays on the line of the last new list, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5514-004")]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixKeepsAListInFrontOfTheReportedListOnItsLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    [A] {|RH5514:[B, D2]|} void M()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A] [B]
                                     [D2] void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifySplitFix(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: a list behind the reported list on its line stays behind the last new list, under LF and
    /// CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5514-004")]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixKeepsAListBehindTheReportedListOnItsLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5514:[A, B]|} [D2] void N()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A]
                                     [B] [D2] void N()
                                     {
                                     }
                                 }
                                 """;

        await VerifySplitFix(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: a documentation comment in front of the reported list stays in front of the first new list,
    /// under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5514-004")]
    [Requirement("SHARED-ATTR-017")]
    public async Task SplitFixKeepsACommentInFrontOfTheReportedListOnItsLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /** c */ {|RH5514:[A, B]|}
                                  void O()
                                  {
                                  }
                              }

                              sealed class A : System.Attribute;

                              sealed class B : System.Attribute;
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /** c */ [A]
                                       [B]
                                       void O()
                                       {
                                       }
                                   }

                                   sealed class A : System.Attribute;

                                   sealed class B : System.Attribute;
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: a return-value list in front of the reported list stays where it is, and the expression
    /// body stays behind the last new list, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5514-004")]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixKeepsAReturnValueListInFrontOfTheReportedListOnItsLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    [return: A] {|RH5514:[A, B]|} int R() => 0;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [return: A] [A]
                                     [B] int R() => 0;
                                 }
                                 """;

        await VerifySplitFix(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the list of a local function behind another statement on its line is split behind the whitespace at the
    /// start of its line, and the local function stays behind the last new list, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5514-004")]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixStartsTheFurtherListOfALocalFunctionBehindTheWhitespaceOfItsLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        int i = 0; {|RH5514:[A, B]|} void L() { }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         int i = 0; [A]
                                         [B] void L() { }
                                     }
                                 }
                                 """;

        await VerifySplitFix(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered for a tab-indented list, because RH5601 reports the tab, under LF and CRLF line
    /// endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-015")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task NoSplitFixIsOfferedForATabIndentedList(string endOfLine)
    {
        var testData = ExpandWhitespaceMarkers("""
                                               class C
                                               {
                                               →{|RH5514:[A, B]|}
                                               →void M()
                                               →{
                                               →}
                                               }

                                               class AAttribute : System.Attribute
                                               {
                                               }

                                               class BAttribute : System.Attribute
                                               {
                                               }
                                               """);

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the spec example: in a document whose line breaks are all a lone carriage return, the line break the fix
    /// inserts is LF, and every other line break stays a lone carriage return
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [Requirement("SHARED-FIX-008")]
    public async Task SplitFixInsertsLineFeedInADocumentWhoseLineBreaksAreLoneCarriageReturns()
    {
        const string testData = """
                                class C
                                {
                                    [A, B]
                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A]LF
                                     [B]
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        var expected = ConvertEndOfLine(fixedData + AttributeDeclarations, "\r").Replace("LF\r", "\n", System.StringComparison.Ordinal);

        Assert.AreEqual(expected, await ApplyCodeFixAsync(ConvertEndOfLine(testData + AttributeDeclarations, "\r")));
    }

    /// <summary>
    /// Verifies that in a document whose line breaks are CRLF, except the line break of the list's line, which is LF, the
    /// line break the fix inserts is CRLF, the detected line ending, and the LF stays behind the last new list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [Requirement("SHARED-ATTR-023")]
    [Requirement("SHARED-FIX-008")]
    public async Task SplitFixInsertsTheDetectedLineEndingWhenTheListLineEndsInAnotherOne()
    {
        const string testData = """
                                class C
                                {
                                    [A, B]LF
                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A]
                                     [B]LF
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        var expected = NormalizeToCarriageReturnLineFeed(fixedData + AttributeDeclarations).Replace("LF\r\n", "\n", System.StringComparison.Ordinal);

        Assert.AreEqual(expected,
                        await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(testData + AttributeDeclarations).Replace("LF\r\n",
                                                                                                                            "\n",
                                                                                                                            System.StringComparison.Ordinal)));
    }

    /// <summary>
    /// Verifies the spec example: a list on the line of the <c>{</c> of the class that holds the method is reported, and no
    /// code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5514-005")]
    [Requirement("SHARED-ATTR-022")]
    public async Task SplitFixIsWithheldOnTheLineOfTheBraceOfTheClassThatHoldsTheMethod()
    {
        const string testData = """
                                class C { {|RH5514:[A, B]|} void M() { } }
                                """;

        await VerifyNoCodeFixIsOffered(testData + AttributeDeclarations);
    }

    /// <summary>
    /// Verifies that a list on the line of the <c>{</c> of the interface that holds the method is reported, and no code fix
    /// is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-022")]
    public async Task SplitFixIsWithheldOnTheLineOfTheBraceOfTheInterfaceThatHoldsTheMethod()
    {
        const string testData = """
                                interface I { {|RH5514:[A, B]|} void M(); }
                                """;

        await VerifyNoCodeFixIsOffered(testData + AttributeDeclarations);
    }

    /// <summary>
    /// Verifies the spec example: a list on the line of the <c>{</c> of the block that holds the local function is reported,
    /// and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5514-005")]
    [Requirement("SHARED-ATTR-022")]
    public async Task SplitFixIsWithheldOnTheLineOfTheBraceOfTheBlockThatHoldsTheLocalFunction()
    {
        const string testData = """
                                class D
                                {
                                    void N() { {|RH5514:[A, B]|} void L() { } }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData + AttributeDeclarations);
    }

    /// <summary>
    /// Verifies that a list on the line of the <c>{</c> of the block that holds the local function is reported, and no
    /// code fix is offered, also where a statement stands between that <c>{</c> and the list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-022")]
    public async Task SplitFixIsWithheldOnTheLineOfTheBraceOfTheBlockThatHoldsTheLocalFunctionBehindAStatement()
    {
        const string testData = """
                                class D
                                {
                                    void N() { int x = 0; {|RH5514:[A, B]|} void L() { } }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData + AttributeDeclarations);
    }

    /// <summary>
    /// Verifies the spec example: a <c>{</c> on the line of the reported list that opens the body of another method does
    /// not withhold the fix, and the further list starts a new line, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-022")]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixIsOfferedBehindTheBraceOfAnotherBodyOnTheLineOfTheList(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M() { } {|RH5514:[A, B]|} void N() { }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M() { } [A]
                                     [B] void N() { }
                                 }
                                 """;

        await VerifySplitFix(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: a list of a local function in the block of a lambda in a field initializer, on the line of
    /// the <c>{</c> of the class that holds the field, is reported, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-022")]
    public async Task SplitFixIsWithheldForALocalFunctionInALambdaInAFieldInitializerOnTheLineOfTheBraceOfTheClass()
    {
        const string testData = """
                                class C2 { System.Func<int> f = () => { {|RH5514:[A, B]|} int L() => 1; return L(); }; }
                                """;

        await VerifyNoCodeFixIsOffered(testData + AttributeDeclarations);
    }

    /// <summary>
    /// Verifies the spec example: a <c>{</c> that is closed in front of the list on its line does not cancel a <c>{</c> that
    /// is still open there, so the list is reported, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-022")]
    public async Task SplitFixIsWithheldBehindAClosedBodyWhileTheBraceOfTheClassIsStillOpenOnTheLineOfTheList()
    {
        const string testData = """
                                class C3 { void M() { } {|RH5514:[A, B]|} void N() { } }
                                """;

        await VerifyNoCodeFixIsOffered(testData + AttributeDeclarations);
    }

    /// <summary>
    /// Verifies that each <c>{</c> pairs with the <c>}</c> that closes it: a body that holds a nested closed block, all in
    /// front of the reported list on its line, leaves no <c>{</c> open there, so the fix is offered and the further list
    /// starts a new line, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-022")]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixIsOfferedBehindANestedClosedBodyOnTheLineOfTheList(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M() { if (true) { } } {|RH5514:[A, B]|} void N() { }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M() { if (true) { } } [A]
                                     [B] void N() { }
                                 }
                                 """;

        await VerifySplitFix(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a body that holds a nested closed block in front of the list on its line does not cancel the <c>{</c>
    /// of the class that is still open there, so the list is reported, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-022")]
    public async Task SplitFixIsWithheldBehindANestedClosedBodyWhileTheBraceOfTheClassIsStillOpenOnTheLineOfTheList()
    {
        const string testData = """
                                class C3 { void M() { if (true) { } } {|RH5514:[A, B]|} void N() { } }
                                """;

        await VerifyNoCodeFixIsOffered(testData + AttributeDeclarations);
    }

    /// <summary>
    /// Verifies the spec example: a list of a local function in the block of a lambda in a statement, on the line of the
    /// <c>{</c> of the block that holds the statement, is reported, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-022")]
    public async Task SplitFixIsWithheldForALocalFunctionInALambdaOnTheLineOfTheBraceOfTheBlock()
    {
        const string testData = """
                                class D
                                {
                                    void O() { System.Func<int> f = () => { {|RH5514:[A, B]|} int L() => 1; return L(); }; }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData + AttributeDeclarations);
    }

    /// <summary>
    /// Verifies the spec example: a list of a local function in a switch section, on the line of the <c>{</c> of the switch
    /// statement, is reported, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-022")]
    public async Task SplitFixIsWithheldForALocalFunctionInASwitchSectionOnTheLineOfTheBraceOfTheSwitchStatement()
    {
        const string testData = """
                                class D
                                {
                                    void P(int x)
                                    {
                                        switch (x) { case 1: {|RH5514:[A, B]|} void L() { } break; }
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData + AttributeDeclarations);
    }

    /// <summary>
    /// Verifies the spec example: a list of a local function in a block whose <c>{</c> stands on a line above the list is split,
    /// and the further list starts a new line, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-022")]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixIsOfferedForALocalFunctionBelowTheLineOfTheBraceOfTheBlock(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        {|RH5514:[A, B]|} int L() => 1;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         [A]
                                         [B] int L() => 1;
                                     }
                                 }
                                 """;

        await VerifySplitFix(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: a <c>{</c> inside a string literal in front of the list on its line is not a token and does
    /// not withhold the fix, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-022")]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixIsOfferedBehindABraceInsideAStringLiteralOnTheLineOfTheList(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    string s = "{"; {|RH5514:[A, B]|} void N() { }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     string s = "{"; [A]
                                     [B] void N() { }
                                 }
                                 """;

        await VerifySplitFix(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a <c>{</c> inside a documentation comment in front of the list on its line is not a token and does not
    /// withhold the fix, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-ATTR-022")]
    [Requirement("SHARED-ATTR-017")]
    public async Task SplitFixIsOfferedBehindABraceInsideACommentOnTheLineOfTheList(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /** { */ {|RH5514:[A, B]|} void N() { }
                              }

                              sealed class A : System.Attribute;

                              sealed class B : System.Attribute;
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /** { */ [A]
                                       [B] void N() { }
                                   }

                                   sealed class A : System.Attribute;

                                   sealed class B : System.Attribute;
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the <c>{</c> of an interpolation in front of the list on its line is closed there and does not
    /// withhold the fix, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-022")]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixIsOfferedBehindAClosedInterpolationOnTheLineOfTheList(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    string s = $"{1}"; {|RH5514:[A, B]|} void N() { }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     string s = $"{1}"; [A]
                                     [B] void N() { }
                                 }
                                 """;

        await VerifySplitFix(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: in a CRLF document, an LF inside the argument list of an attribute withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5514-005")]
    [Requirement("SHARED-ATTR-023")]
    public async Task SplitFixIsWithheldForALineFeedInsideAnAttributeInACarriageReturnLineFeedDocument()
    {
        const string testData = """
                                class C
                                {
                                    {|RH5514:[A(1,LF
                                      2), B]|}
                                    void M()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(WithLineFeedMarkers(testData + ArgumentAttributeDeclarations));
    }

    /// <summary>
    /// Verifies that in a CRLF document an LF inside a verbatim string argument of an attribute withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-023")]
    public async Task SplitFixIsWithheldForALineFeedInsideAStringArgumentInACarriageReturnLineFeedDocument()
    {
        const string testData = """
                                class C
                                {
                                    {|RH5514:[S(@"oneLF
                                two"), B]|}
                                    void M()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(WithLineFeedMarkers(testData + ArgumentAttributeDeclarations));
    }

    /// <summary>
    /// Verifies that in a CRLF document an LF between two attributes withholds the fix, although the fix would not keep it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-023")]
    public async Task SplitFixIsWithheldForALineFeedBetweenTwoAttributesInACarriageReturnLineFeedDocument()
    {
        const string testData = """
                                class C
                                {
                                    {|RH5514:[A,LF
                                        B]|}
                                    void M()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(WithLineFeedMarkers(testData + AttributeDeclarations));
    }

    /// <summary>
    /// Verifies the spec example: in a document whose line breaks are all a lone carriage return, a list that holds a line
    /// break is reported, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-023")]
    [Requirement("SHARED-FIX-008")]
    public async Task SplitFixIsWithheldForALineBreakInsideTheListInADocumentWhoseLineBreaksAreLoneCarriageReturns()
    {
        const string testData = """
                                class C
                                {
                                    {|RH5514:[A(1,
                                      2), B]|}
                                    void M()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData + ArgumentAttributeDeclarations, "\r"));
    }

    /// <summary>
    /// Verifies the spec example: in a document whose line breaks are all one line ending, a list with a line break inside
    /// the argument list of an attribute gets the fix, and that line break stays as written, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-023")]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixKeepsALineBreakInsideAnAttributeWhenEveryLineBreakIsTheDetectedOne(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5514:[A(1,
                                      2), B]|}
                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A(1,
                                       2)]
                                     [B]
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData + ArgumentAttributeDeclarations, fixedData + ArgumentAttributeDeclarations, endOfLine);
    }

    /// <summary>
    /// Verifies that in a document whose line breaks are all one line ending, a list with a line break between two
    /// attributes gets the fix, and the further list starts a new line in the column of the reported list, under LF and
    /// CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-023")]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixIsOfferedForALineBreakBetweenTwoAttributesWhenEveryLineBreakIsTheDetectedOne(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5514:[A,
                                        B]|}
                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A]
                                     [B]
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifySplitFix(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a list whose second attribute stands on the next line behind a single space is split in one
    /// application of the fix, without whitespace between a created bracket and its attribute, under LF and CRLF line
    /// endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixSettlesInOnePassWhenTheSecondAttributeStandsOnTheNextLineBehindOneSpace(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5514:[A,
                                 B]|}
                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A]
                                     [B]
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifySplitFix(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind the <c>]</c> of a list withholds the split of the list, on one line and over several,
    /// under LF and CRLF line endings: a comment that RH5104 reports stands on a line that the fix would change, so the
    /// diagnostic is reported and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task ACommentBehindTheReportedListWithholdsTheSplitFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5514:[A, B]|} // c
                                  void M()
                                  {
                                  }

                                  {|RH5514:[A,
                                   B]|} // c
                                  void N()
                                  {
                                  }
                              }

                              sealed class A : System.Attribute;

                              sealed class B : System.Attribute;
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a list of a local function one nesting level deeper, with three attributes on three lines, is split
    /// in one application of the fix, each further list at the column of the reported list, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixSettlesInOnePassForALocalFunctionListWithThreeAttributesOnThreeLines(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class C
                                    {
                                        void M()
                                        {
                                            {|RH5514:[A,
                                             B,
                                             D2]|}
                                            void L()
                                            {
                                            }
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class C
                                     {
                                         void M()
                                         {
                                             [A]
                                             [B]
                                             [D2]
                                             void L()
                                             {
                                             }
                                         }
                                     }
                                 }
                                 """;

        await VerifySplitFix(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that two lists in one document whose second attribute stands on the next line, one with a target
    /// specifier, are each split in one application of the fix and by Fix All, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixSettlesInOnePassForEachOfTwoListsWithALineBreakBetweenTheirAttributes(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5514:[A,
                                 B]|}
                                    void M()
                                    {
                                    }

                                    {|RH5514:[method: A,
                                 B]|}
                                    void O()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A]
                                     [B]
                                     void M()
                                     {
                                     }

                                     [method: A]
                                     [method: B]
                                     void O()
                                     {
                                     }
                                 }
                                 """;

        await VerifySplitFix(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the example of SHARED-ATTR-017 on what each list holds between its brackets: whitespace behind <c>[</c>,
    /// around a comma, and in front of <c>]</c>, and the line breaks and indentation in front of an attribute and in front
    /// of <c>]</c>, belong to no new list, while the whitespace inside an attribute and inside the specifier stays in every
    /// list, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixExampleOfWhatEachListHoldsBetweenItsBrackets(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5514:[ A(1) ,B( 2 ) ]|}
                                    void M()
                                    {
                                    }

                                    {|RH5514:[method :  A(3),
                                        B(4)
                                    ]|}
                                    void O()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A(1)]
                                     [B( 2 )]
                                     void M()
                                     {
                                     }

                                     [method :  A(3)]
                                     [method :  B(4)]
                                     void O()
                                     {
                                     }
                                 }
                                 """;

        await VerifySplitFix(testData, fixedData, endOfLine, SingleArgumentAttributeDeclarations);
    }

    /// <summary>
    /// Verifies that a blank line between two attributes belongs to no new list, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixDropsABlankLineBetweenTwoAttributes(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5514:[A,

                                     B]|}
                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A]
                                     [B]
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifySplitFix(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a line break and indentation in front of a comma belong to no new list, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixDropsALineBreakInFrontOfTheComma(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5514:[A
                                     , B]|}
                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A]
                                     [B]
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifySplitFix(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a line break and indentation in front of the <c>]</c> of a list without a target specifier belong to
    /// no new list, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixDropsALineBreakInFrontOfTheClosingBracketOfAListWithoutSpecifier(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5514:[A, B
                                    ]|}
                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A]
                                     [B]
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifySplitFix(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a specifier written without whitespace behind its colon, in a list without whitespace behind its comma,
    /// is copied as written, so no whitespace is added between the specifier and the attribute of a new list, under LF and
    /// CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixCopiesASpecifierWithoutWhitespaceBehindItsColon(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5514:[method:A,B]|}
                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [method:A]
                                     [method:B]
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifySplitFix(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that three attributes on one line, with whitespace behind <c>[</c>, around the commas, and in front of
    /// <c>]</c>, become three lists in their written order, the first, the middle, and the last attribute alike, under LF
    /// and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixGivesEachOfThreeAttributesOnOneLineAListInTheirOrder(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5514:[ A ,B , D2 ]|}
                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A]
                                     [B]
                                     [D2]
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifySplitFix(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an attribute written three times in one list, twice with the same text, becomes three lists in the
    /// written order, so no attribute is taken for another one with the same text, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixKeepsTheOrderOfTheSameAttributeWrittenThreeTimes(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5514:[R(1), R(2), R(1)]|}
                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [R(1)]
                                     [R(2)]
                                     [R(1)]
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifySplitFix(testData, fixedData, endOfLine, RepeatableAttributeDeclaration);
    }

    /// <summary>
    /// Verifies that the fix of one of two multi-attribute lists of a method, each on its own line, splits only the reported
    /// list and leaves the other one as written, for either list, and that both fixes and Fix All split both lists, under LF
    /// and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixOfOneOfTwoListsOfAMethodOnTheirOwnLinesLeavesTheOtherList(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5514:[First, Second]|}
                                    {|RH5514:[Third, Fourth]|}
                                    void M()
                                    {
                                    }
                                }
                                """;
        const string firstFixedData = """
                                      class C
                                      {
                                          [First]
                                          [Second]
                                          [Third, Fourth]
                                          void M()
                                          {
                                          }
                                      }
                                      """;
        const string secondFixedData = """
                                       class C
                                       {
                                           [First, Second]
                                           [Third]
                                           [Fourth]
                                           void M()
                                           {
                                           }
                                       }
                                       """;
        const string fixedData = """
                                 class C
                                 {
                                     [First]
                                     [Second]
                                     [Third]
                                     [Fourth]
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifySingleSplitFixOfEachList(testData, endOfLine, firstFixedData, secondFixedData);
        await VerifySplitFix(testData, fixedData, endOfLine, OrdinalAttributeDeclarations);
    }

    /// <summary>
    /// Verifies that the fix of one of two multi-attribute lists of a method on one line splits only the reported list and
    /// leaves the other one where it stands, for either list, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixOfOneOfTwoListsOfAMethodOnOneLineLeavesTheOtherList(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5514:[First, Second]|} {|RH5514:[Third, Fourth]|}
                                    void M()
                                    {
                                    }
                                }
                                """;
        const string firstFixedData = """
                                      class C
                                      {
                                          [First]
                                          [Second] [Third, Fourth]
                                          void M()
                                          {
                                          }
                                      }
                                      """;
        const string secondFixedData = """
                                       class C
                                       {
                                           [First, Second] [Third]
                                           [Fourth]
                                           void M()
                                           {
                                           }
                                       }
                                       """;

        await VerifySingleSplitFixOfEachList(testData, endOfLine, firstFixedData, secondFixedData);
    }

    /// <summary>
    /// Verifies that the list of a method and the list of a local function inside it are both split, by one fix each and by
    /// Fix All, each at the indentation of its own line, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SplitFixSplitsTheListsOfAMethodAndOfALocalFunctionInsideIt(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5514:[A, B]|}
                                    void M()
                                    {
                                        {|RH5514:[A, B ]|}
                                        void L()
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A]
                                     [B]
                                     void M()
                                     {
                                         [A]
                                         [B]
                                         void L()
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifySplitFix(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> documentation comment in front of the reported list stays in front of the first new list,
    /// so it documents the same method, in every documentation mode and under LF and CRLF line endings
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [DataRow(DocumentationMode.None, "\n")]
    [DataRow(DocumentationMode.Parse, "\n")]
    [DataRow(DocumentationMode.Diagnose, "\n")]
    [DataRow(DocumentationMode.None, "\r\n")]
    [DataRow(DocumentationMode.Parse, "\r\n")]
    [DataRow(DocumentationMode.Diagnose, "\r\n")]
    public async Task SplitFixKeepsABlockDocumentationCommentInFrontOfTheFirstList(DocumentationMode documentationMode, string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    /** <summary>M</summary> */
                                    {|RH5514:[A, B]|}
                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     /** <summary>M</summary> */
                                     [A]
                                     [B]
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifySplitFixInDocumentationMode(testData, fixedData, documentationMode, endOfLine);
    }

    /// <summary>
    /// Verifies that a <c>///</c> documentation comment between another list of the method and the reported list stays in
    /// front of the first new list, in every documentation mode and under LF and CRLF line endings
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [DataRow(DocumentationMode.None, "\n")]
    [DataRow(DocumentationMode.Parse, "\n")]
    [DataRow(DocumentationMode.Diagnose, "\n")]
    [DataRow(DocumentationMode.None, "\r\n")]
    [DataRow(DocumentationMode.Parse, "\r\n")]
    [DataRow(DocumentationMode.Diagnose, "\r\n")]
    public async Task SplitFixKeepsADocumentationCommentBehindAnotherListInFrontOfTheFirstList(DocumentationMode documentationMode, string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    [D2]
                                    /// <summary>M</summary>
                                    {|RH5514:[A, B]|}
                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [D2]
                                     /// <summary>M</summary>
                                     [A]
                                     [B]
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await VerifySplitFixInDocumentationMode(testData, fixedData, documentationMode, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment or a directive in a gap of the list that no new list keeps — behind <c>[</c>, between the
    /// specifier and the first attribute, in front of a comma, behind a comma, or in front of <c>]</c> — withholds the fix,
    /// while the diagnostic is still reported
    /// </summary>
    /// <param name="list">The reported list in front of the method, with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-019")]
    [DataRow("[/* c */ A, B]", DisplayName = "CommentBehindOpeningBracket")]
    [DataRow("[method: /* c */ A, B]", DisplayName = "CommentBehindSpecifier")]
    [DataRow("[A /* c */, B]", DisplayName = "CommentInFrontOfComma")]
    [DataRow("[A, /** c */ B]", DisplayName = "DocumentationStyleCommentBehindComma")]
    [DataRow("[A, B /* c */]", DisplayName = "CommentInFrontOfClosingBracket")]
    [DataRow("[A, B // c\n    ]", DisplayName = "EndOfLineCommentInFrontOfClosingBracket")]
    [DataRow("[\n#pragma warning disable CS0001\n    A, B]", DisplayName = "PragmaBehindOpeningBracket")]
    [DataRow("[A, B\n#pragma warning disable CS0001\n    ]", DisplayName = "PragmaInFrontOfClosingBracket")]
    [DataRow("[A, B\n#if false\n    , D2\n#endif\n    ]", DisplayName = "InactiveConditionalInFrontOfClosingBracket")]
    public async Task SplitFixIsWithheldForACommentOrDirectiveInAGapNoNewListKeeps(string list)
    {
        var testData = $$"""
                         class C
                         {
                             {|RH5514:{{list}}|}
                             void M()
                             {
                             }
                         }
                         """;

        await VerifyNoCodeFixIsOffered(testData + AttributeDeclarations);
    }

    /// <summary>
    /// Verifies that a list with a conditional directive between its attributes is reported without a code fix, with and without the symbol defined, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-019")]
    [Requirement("SHARED-DIAG-008")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyDiagnosticWithoutCodeFixWhenConditionalDirectiveIsBetweenTheAttributes(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5514:[A,
                                #if DEBUG
                                     B,
                                #endif
                                     C1]|}
                                    void M()
                                    {
                                    }
                                }

                                sealed class A : System.Attribute
                                {
                                }
                                sealed class B : System.Attribute
                                {
                                }
                                sealed class C1 : System.Attribute
                                {
                                }
                                sealed class D : System.Attribute
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine), DocumentationMode.Parse, "DEBUG");
    }

    /// <summary>
    /// Verifies that a missing <c>]</c> in front of code on the list's line or in front of a line break withholds the split fix,
    /// while the diagnostic is still reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="list">The reported list with markup and the method header it stands in front of, with LF line endings</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-025")]
    [DataRow("{|RH5514:[A, B |}void M()", "\n", DisplayName = "ClosingBracketMissingInFrontOfTheMethodOnItsLine LF")]
    [DataRow("{|RH5514:[A, B |}void M()", "\r\n", DisplayName = "ClosingBracketMissingInFrontOfTheMethodOnItsLine CRLF")]
    [DataRow("{|RH5514:[method: A, B |}void M()", "\n", DisplayName = "ClosingBracketMissingBehindASpecifiedList LF")]
    [DataRow("{|RH5514:[method: A, B |}void M()", "\r\n", DisplayName = "ClosingBracketMissingBehindASpecifiedList CRLF")]
    [DataRow("{|RH5514:[A(1), B(2) |}void M()", "\n", DisplayName = "ClosingBracketMissingBehindAnArgumentList LF")]
    [DataRow("{|RH5514:[A(1), B(2) |}void M()", "\r\n", DisplayName = "ClosingBracketMissingBehindAnArgumentList CRLF")]
    [DataRow("{|RH5514:[A, B\n|}    void M()", "\n", DisplayName = "ClosingBracketMissingInFrontOfALineBreak LF")]
    [DataRow("{|RH5514:[A, B\n|}    void M()", "\r\n", DisplayName = "ClosingBracketMissingInFrontOfALineBreak CRLF")]
    public async Task SplitFixIsWithheldForAMissingClosingBracket(string list, string endOfLine)
    {
        await VerifySplitFixIsWithheldForTheList(list, endOfLine);
    }

    /// <summary>
    /// Verifies that a syntax error between the brackets of the reported list — a missing attribute between two commas, or an error
    /// inside an attribute's argument list — withholds the split fix, as does a token the parser skipped inside the list, while the
    /// diagnostic is still reported, under LF and CRLF line endings
    /// </summary>
    /// <param name="list">The reported list with markup and the method header it stands in front of, with LF line endings</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-025")]
    [DataRow("{|RH5514:[A,, B]|}\n    void M()", "\n", DisplayName = "AttributeMissingBetweenTwoCommas LF")]
    [DataRow("{|RH5514:[A,, B]|}\n    void M()", "\r\n", DisplayName = "AttributeMissingBetweenTwoCommas CRLF")]
    [DataRow("{|RH5514:[A(1 +), B]|}\n    void M()", "\n", DisplayName = "ErrorInsideAnAttributeArgumentList LF")]
    [DataRow("{|RH5514:[A(1 +), B]|}\n    void M()", "\r\n", DisplayName = "ErrorInsideAnAttributeArgumentList CRLF")]
    [DataRow("{|RH5514:[A, B ) ]|}\n    void M()", "\n", DisplayName = "SkippedTokenInFrontOfClosingBracket LF")]
    [DataRow("{|RH5514:[A, B ) ]|}\n    void M()", "\r\n", DisplayName = "SkippedTokenInFrontOfClosingBracket CRLF")]
    public async Task SplitFixIsWithheldForASyntaxErrorBetweenTheBrackets(string list, string endOfLine)
    {
        await VerifySplitFixIsWithheldForTheList(list, endOfLine);
    }

    /// <summary>
    /// Verifies that a trailing comma in front of the list's <c>]</c>, which parses without an error, keeps the split fix on
    /// offer, and that no new list keeps the comma, with and without a target specifier, under LF and CRLF line endings
    /// </summary>
    /// <param name="list">The reported list with markup</param>
    /// <param name="fixedLists">The lists the fix writes, with LF line endings</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [DataRow("{|RH5514:[A, B, ]|}", "[A]\n    [B]", "\n", DisplayName = "TrailingCommaAndSpace LF")]
    [DataRow("{|RH5514:[A, B, ]|}", "[A]\n    [B]", "\r\n", DisplayName = "TrailingCommaAndSpace CRLF")]
    [DataRow("{|RH5514:[A, B,]|}", "[A]\n    [B]", "\n", DisplayName = "TrailingComma LF")]
    [DataRow("{|RH5514:[A, B,]|}", "[A]\n    [B]", "\r\n", DisplayName = "TrailingComma CRLF")]
    [DataRow("{|RH5514:[method: A, B, ]|}", "[method: A]\n    [method: B]", "\n", DisplayName = "TrailingCommaBehindASpecifiedList LF")]
    [DataRow("{|RH5514:[method: A, B, ]|}", "[method: A]\n    [method: B]", "\r\n", DisplayName = "TrailingCommaBehindASpecifiedList CRLF")]
    public async Task SplitFixIsOfferedForAListWithATrailingComma(string list, string fixedLists, string endOfLine)
    {
        var testData = $$"""
                         class C
                         {
                             {{list}}
                             void M()
                             {
                             }
                         }
                         """;
        var fixedData = $$"""
                          class C
                          {
                              {{fixedLists}}
                              void M()
                              {
                              }
                          }
                          """;

        await VerifySplitFix(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a syntax error outside the reported list — in the parameter list of the method the list belongs to, or
    /// in an unclosed parameter list of another method — keeps the split fix on offer, since it does not format through the
    /// formatter, and that the fix changes only the list, under LF and CRLF line endings
    /// </summary>
    /// <param name="declarations">The code behind the reported list, with LF line endings</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [Requirement("SHARED-ATTR-025")]
    [DataRow("void M(int)\n    {\n    }", "\n", DisplayName = "ErrorInTheParameterListOfTheMethod LF")]
    [DataRow("void M(int)\n    {\n    }", "\r\n", DisplayName = "ErrorInTheParameterListOfTheMethod CRLF")]
    [DataRow("void M()\n    {\n    }\n\n    void N(", "\n", DisplayName = "ErrorInAnotherMethod LF")]
    [DataRow("void M()\n    {\n    }\n\n    void N(", "\r\n", DisplayName = "ErrorInAnotherMethod CRLF")]
    public async Task SplitFixIsOfferedForAListWithoutASyntaxErrorInAFileWithOne(string declarations, string endOfLine)
    {
        var testData = $$"""
                         class C
                         {
                             [A, B]
                             {{declarations}}
                         }
                         """;
        var fixedData = $$"""
                          class C
                          {
                              [A]
                              [B]
                              {{declarations}}
                          }
                          """;

        var source = ConvertEndOfLine(testData + OptionalArgumentAttributeDeclarations, endOfLine);
        var root = SyntaxFactory.ParseCompilationUnit(source);

        Assert.IsTrue(root.ContainsDiagnostics, "The file must hold a syntax error.");
        Assert.IsFalse(root.DescendantNodes().OfType<AttributeListSyntax>().First().ContainsDiagnostics,
                       "The reported list must hold no syntax error.");

        Assert.AreEqual(ConvertEndOfLine(fixedData + OptionalArgumentAttributeDeclarations, endOfLine), await ApplyCodeFixAsync(source));
    }

    /// <summary>
    /// Verifies that a token the parser skipped behind the reported list's <c>]</c>, which stands outside the list's
    /// brackets, keeps the split fix on offer, and that it stays behind the last new list, under LF and CRLF line endings.
    /// The parser makes such a list an incomplete member of its own, so only its <c>method</c> target specifier puts it in
    /// the rule's scope
    /// </summary>
    /// <param name="list">The reported list with markup and the code behind it on its line</param>
    /// <param name="fixedLists">The lists the fix writes and the code behind them on their line, with LF line endings</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [Requirement("SHARED-ATTR-025")]
    [DataRow("{|RH5514:[method: A, B]|})", "[method: A]\n    [method: B])", "\n", DisplayName = "SkippedTokenRightBehindTheClosingBracket LF")]
    [DataRow("{|RH5514:[method: A, B]|})", "[method: A]\n    [method: B])", "\r\n", DisplayName = "SkippedTokenRightBehindTheClosingBracket CRLF")]
    [DataRow("{|RH5514:[method: A, B]|} )", "[method: A]\n    [method: B] )", "\n", DisplayName = "SkippedTokenBehindTheClosingBracketAndASpace LF")]
    [DataRow("{|RH5514:[method: A, B]|} )", "[method: A]\n    [method: B] )", "\r\n", DisplayName = "SkippedTokenBehindTheClosingBracketAndASpace CRLF")]
    [DataRow("{|RH5514:[method: A, B]|} ) ;", "[method: A]\n    [method: B] ) ;", "\n", DisplayName = "TwoSkippedTokensBehindTheClosingBracket LF")]
    [DataRow("{|RH5514:[method: A, B]|} ) ;", "[method: A]\n    [method: B] ) ;", "\r\n", DisplayName = "TwoSkippedTokensBehindTheClosingBracket CRLF")]
    public async Task SplitFixIsOfferedForAListWithATokenSkippedBehindItsClosingBracket(string list, string fixedLists, string endOfLine)
    {
        var testData = $$"""
                         class C
                         {
                             {{list}}
                             void M()
                             {
                             }
                         }
                         """;
        var fixedData = $$"""
                          class C
                          {
                              {{fixedLists}}
                              void M()
                              {
                              }
                          }
                          """;

        var source = ConvertEndOfLine(testData + OptionalArgumentAttributeDeclarations, endOfLine);
        var fixedSource = ConvertEndOfLine(fixedData + OptionalArgumentAttributeDeclarations, endOfLine);
        var reportedList = SyntaxFactory.ParseCompilationUnit(RemoveMarkup(source))
                                        .DescendantNodes()
                                        .OfType<AttributeListSyntax>()
                                        .First();

        Assert.Contains(trivia => trivia.IsKind(SyntaxKind.SkippedTokensTrivia),
                        reportedList.CloseBracketToken.TrailingTrivia,
                        "The token must be skipped behind the list's closing bracket.");
        Assert.IsTrue(reportedList.ContainsDiagnostics, "The skipped token must be reported on the trivia of the list's closing bracket.");

        await Verify(source, fixedSource, test => test.CompilerDiagnostics = CompilerDiagnostics.None);

        Assert.AreEqual(fixedSource, await ApplyCodeFixAsync(RemoveMarkup(source)));
    }

    /// <summary>
    /// Verifies that a malformed <c>///</c> or <c>/** */</c> documentation comment in front of the reported list, whose
    /// error the parser reports in the documentation mode <see cref="DocumentationMode.Diagnose"/> on the trivia in front of
    /// the list's <c>[</c>, keeps the split fix on offer, and that it stays in front of the first new list, under LF and CRLF
    /// line endings
    /// </summary>
    /// <param name="documentationComment">The malformed documentation comment</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [Requirement("SHARED-ATTR-025")]
    [DataRow("/// <summary>M</sum>", "\n", DisplayName = "SingleLineDocumentationComment LF")]
    [DataRow("/// <summary>M</sum>", "\r\n", DisplayName = "SingleLineDocumentationComment CRLF")]
    [DataRow("/** <summary>M</sum> */", "\n", DisplayName = "DelimitedDocumentationComment LF")]
    [DataRow("/** <summary>M</sum> */", "\r\n", DisplayName = "DelimitedDocumentationComment CRLF")]
    public async Task SplitFixIsOfferedForAListBehindAMalformedDocumentationComment(string documentationComment, string endOfLine)
    {
        var testData = $$"""
                         class C
                         {
                             {{documentationComment}}
                             {|RH5514:[A, B]|}
                             void M()
                             {
                             }
                         }
                         """;
        var fixedData = $$"""
                          class C
                          {
                              {{documentationComment}}
                              [A]
                              [B]
                              void M()
                              {
                              }
                          }
                          """;

        var reportedList = SyntaxFactory.ParseCompilationUnit(RemoveMarkup(ConvertEndOfLine(testData + AttributeDeclarations, endOfLine)),
                                                              options: CSharpParseOptions.Default.WithDocumentationMode(DocumentationMode.Diagnose))
                                        .DescendantNodes()
                                        .OfType<AttributeListSyntax>()
                                        .First();

        Assert.IsTrue(reportedList.ContainsDiagnostics, "The malformed documentation comment must be reported on the trivia in front of the list.");

        await VerifySplitFixInDocumentationMode(testData, fixedData, DocumentationMode.Diagnose, endOfLine);
    }

    /// <summary>
    /// Verifies that a parser warning inside the reported list, which is no syntax error, keeps the split fix on offer: a
    /// <see langword="switch"/> expression behind an <see langword="is"/> pattern in an attribute's argument list, which the
    /// parser reports as warning CS8848 on a node between the list's <c>[</c> and <c>]</c>, in the first attribute of a list
    /// and in the last attribute of a list with a target specifier, under LF and CRLF line endings. The argument is no
    /// constant, so the compiler's own errors are not checked
    /// </summary>
    /// <param name="list">The reported list with markup</param>
    /// <param name="fixedLists">The lists the fix writes, with LF line endings</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-025")]
    [DataRow("{|RH5514:[A(1 is int switch { _ => 0 }), B]|}", "[A(1 is int switch { _ => 0 })]\n    [B]", "\n", DisplayName = "WarningInTheFirstAttribute LF")]
    [DataRow("{|RH5514:[A(1 is int switch { _ => 0 }), B]|}", "[A(1 is int switch { _ => 0 })]\n    [B]", "\r\n", DisplayName = "WarningInTheFirstAttribute CRLF")]
    [DataRow("{|RH5514:[method: A, B(1 is int switch { _ => 0 })]|}", "[method: A]\n    [method: B(1 is int switch { _ => 0 })]", "\n", DisplayName = "WarningInTheLastAttributeOfASpecifiedList LF")]
    [DataRow("{|RH5514:[method: A, B(1 is int switch { _ => 0 })]|}", "[method: A]\n    [method: B(1 is int switch { _ => 0 })]", "\r\n", DisplayName = "WarningInTheLastAttributeOfASpecifiedList CRLF")]
    public async Task SplitFixIsOfferedForAListThatHoldsAParserWarningButNoSyntaxError(string list, string fixedLists, string endOfLine)
    {
        var testData = $$"""
                         class C
                         {
                             {{list}}
                             void M()
                             {
                             }
                         }
                         """;
        var fixedData = $$"""
                          class C
                          {
                              {{fixedLists}}
                              void M()
                              {
                              }
                          }
                          """;

        var source = ConvertEndOfLine(testData + OptionalArgumentAttributeDeclarations, endOfLine);
        var fixedSource = ConvertEndOfLine(fixedData + OptionalArgumentAttributeDeclarations, endOfLine);
        var reportedListDiagnostics = SyntaxFactory.ParseCompilationUnit(RemoveMarkup(source))
                                                   .DescendantNodes()
                                                   .OfType<AttributeListSyntax>()
                                                   .First()
                                                   .GetDiagnostics()
                                                   .ToList();

        Assert.Contains(diagnostic => diagnostic.Id == "CS8848" && diagnostic.Severity == DiagnosticSeverity.Warning,
                        reportedListDiagnostics,
                        "The reported list must hold the parser warning.");
        Assert.DoesNotContain(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error,
                              reportedListDiagnostics,
                              "The reported list must hold no syntax error.");

        await Verify(source, fixedSource, test => test.CompilerDiagnostics = CompilerDiagnostics.None);

        Assert.AreEqual(fixedSource, await ApplyCodeFixAsync(RemoveMarkup(source)));
    }

    /// <summary>
    /// Verifies the example of SHARED-ATTR-028: a <c>param:</c> or <c>typevar:</c> list of every method, local function,
    /// finalizer, and operator with several attributes is reported, and that no other list is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5514-001")]
    [Requirement("SHARED-ATTR-028")]
    public async Task VerifyDiagnosticForParamAndTypevarListsOnTheDeclarationsOfTheRule()
    {
        await Verify(ParamAndTypevarAttributeListSources.MarkedFor(ParamAndTypevarAttributeListSources.Shape, "RH5514"));
    }

    /// <summary>
    /// Verifies the example of SHARED-ATTR-028: Fix All splits the <c>param:</c> and <c>typevar:</c> lists of methods and
    /// writes the specifier on each list, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5514-001")]
    [Requirement("SHARED-ATTR-028")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixAllSplitsParamAndTypevarListsAndKeepsTheirSpecifiers(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5514:[param: A, B]|}
                                    void M()
                                    {
                                    }

                                    {|RH5514:[typevar: A, B]|}
                                    void N<T>()
                                    {
                                    }
                                }

                                sealed class A : System.Attribute
                                {
                                }

                                sealed class B : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [param: A]
                                     [param: B]
                                     void M()
                                     {
                                     }

                                     [typevar: A]
                                     [typevar: B]
                                     void N<T>()
                                     {
                                     }
                                 }

                                 sealed class A : System.Attribute
                                 {
                                 }

                                 sealed class B : System.Attribute
                                 {
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a <c>param:</c> list with a comment between its attributes is reported without a code fix, as a list
    /// without a specifier is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-019")]
    [Requirement("SHARED-ATTR-028")]
    public async Task VerifyDiagnosticWithoutCodeFixForAParamListWithACommentInside()
    {
        const string testData = """
                                class C
                                {
                                    {|RH5514:[param: A, /* c */ B]|}
                                    void M()
                                    {
                                    }
                                }

                                sealed class A : System.Attribute
                                {
                                }

                                sealed class B : System.Attribute
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that the fix, applied alone and with Fix All, splits the <c>method:</c> lists of statements, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixAllSplitsTheListsOfStatements(string endOfLine)
    {
        await VerifyEachCodeFixWithEndOfLine(StatementAttributeListSources.CreateReported("RH5514", "method"),
                                             StatementAttributeListSources.CreateFixed("method"),
                                             endOfLine,
                                             test =>
                                             {
                                                 // An attribute list on a statement does not compile
                                                 test.CompilerDiagnostics = CompilerDiagnostics.None;
                                                 test.NumberOfFixAllIterations = 1;
                                             });
    }

    /// <summary>
    /// Verifies that the fix of the second method's list, whose line begins inside the first one, is not offered until
    /// the first list is split, and that Fix All gives the result of the single fixes, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [Requirement("SHARED-ATTR-030")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifySplitFixWaitsForTheSplitOfTheListOfTheMethodInFrontOfIt(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5514:[A,
                                         B]|} void M() { } {|RH5514:[A, B]|} void N() { }
                                }

                                sealed class A : System.Attribute
                                {
                                }

                                sealed class B : System.Attribute
                                {
                                }
                                """;
        const string firstFixedData = """
                                      class C
                                      {
                                          [A]
                                          [B] void M() { } {|RH5514:[A, B]|} void N() { }
                                      }

                                      sealed class A : System.Attribute
                                      {
                                      }

                                      sealed class B : System.Attribute
                                      {
                                      }
                                      """;
        const string fixedData = """
                                 class C
                                 {
                                     [A]
                                     [B] void M() { } [A]
                                     [B] void N() { }
                                 }

                                 sealed class A : System.Attribute
                                 {
                                 }

                                 sealed class B : System.Attribute
                                 {
                                 }
                                 """;

        await VerifyEachFixAllApplicationWithEndOfLine([testData, firstFixedData, fixedData], endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a list whose line begins inside a list with several attributes, wherever the line break in
    /// front of that line stands in that list, is not offered until that list is split, and that Fix All, applied once, gives
    /// the result of the one fix offered at a time, under LF and CRLF
    /// </summary>
    /// <param name="lists">The lists of the method with markup, before the first and after each application, with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [Requirement("SHARED-ATTR-030")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("{|RH5514:[A,\n        B]|} {|RH5514:[D, E]|}",
             "[A]\n    [B] {|RH5514:[D, E]|}",
             "[A]\n    [B] [D]\n    [E]",
             DisplayName = "LineBreakBetweenTheAttributes")]
    [DataRow("{|RH5514:[A\n         , B]|} {|RH5514:[D, E]|}",
             "[A]\n    [B] {|RH5514:[D, E]|}",
             "[A]\n    [B] [D]\n    [E]",
             DisplayName = "LineBreakInFrontOfTheComma")]
    [DataRow("{|RH5514:[A, B\n         ]|} {|RH5514:[D, E]|}",
             "[A]\n    [B] {|RH5514:[D, E]|}",
             "[A]\n    [B] [D]\n    [E]",
             DisplayName = "LineBreakInFrontOfTheClosingBracket")]
    [DataRow("{|RH5514:[A(\n         1), B]|} {|RH5514:[D, E]|}",
             "[A(\n         1)]\n    [B] {|RH5514:[D, E]|}",
             "[A(\n         1)]\n    [B] [D]\n    [E]",
             DisplayName = "LineBreakInsideTheFirstAttribute")]
    [DataRow("{|RH5514:[A, B(\n         1)]|} {|RH5514:[D, E]|}",
             "[A]\n    [B(\n         1)] {|RH5514:[D, E]|}",
             "[A]\n    [B(\n         1)] [D]\n         [E]",
             DisplayName = "LineBreakInsideTheLastAttribute")]
    [DataRow("{|RH5514:[A,\n       B(\n         1)]|} {|RH5514:[D, E]|}",
             "[A]\n    [B(\n         1)] {|RH5514:[D, E]|}",
             "[A]\n    [B(\n         1)] [D]\n         [E]",
             DisplayName = "LineBreaksInFrontOfAndInsideTheLastAttribute")]
    [DataRow("{|RH5514:[A,\n         B]|} [F] {|RH5514:[D, E]|}",
             "[A]\n    [B] [F] {|RH5514:[D, E]|}",
             "[A]\n    [B] [F] [D]\n    [E]",
             DisplayName = "ListWithOneAttributeInBetween")]
    [DataRow("{|RH5514:[A,\n         B]|} {|RH5514:[D,\n         E]|} {|RH5514:[F, G]|}",
             "[A]\n    [B] {|RH5514:[D,\n         E]|} {|RH5514:[F, G]|}",
             "[A]\n    [B] [D]\n    [E] {|RH5514:[F, G]|}",
             "[A]\n    [B] [D]\n    [E] [F]\n    [G]",
             DisplayName = "ThreeListsOfWhichTwoBreakBetweenTheirAttributes")]
    [DataRow("{|RH5514:[A,\n       B]|} {|RH5514:[D, E(\n         1)]|} {|RH5514:[F, G]|}",
             "[A]\n    [B] {|RH5514:[D, E(\n         1)]|} {|RH5514:[F, G]|}",
             "[A]\n    [B] [D]\n    [E(\n         1)] {|RH5514:[F, G]|}",
             "[A]\n    [B] [D]\n    [E(\n         1)] [F]\n         [G]",
             DisplayName = "ThreeListsOfWhichTheSecondBreaksInsideItsLastAttribute")]
    public async Task VerifySplitFixWaitsForTheSplitOfTheListItsLineBeginsInside(params string[] lists)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyEachFixAllApplicationWithEndOfLine(lists.Select(CreateMethodWithLists).ToArray(), endOfLine);
        }
    }

    /// <summary>
    /// Verifies that one Fix All application splits a list whose line begins inside a list with one attribute, with the
    /// <c>[</c> of a list with several attributes, or behind its <c>]</c>, with the whitespace at the start of that line, under
    /// LF and CRLF
    /// </summary>
    /// <param name="lists">The lists of the method with markup, with LF line endings</param>
    /// <param name="fixedLists">The lists the fixes write, with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [Requirement("SHARED-ATTR-030")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("[A(\n         1)] {|RH5514:[B, D]|} {|RH5514:[E, F]|}",
             "[A(\n         1)] [B]\n         [D] [E]\n         [F]",
             DisplayName = "InsideTheArgumentsOfAListWithOneAttribute")]
    [DataRow("[A\n         ] {|RH5514:[D, E]|}",
             "[A\n         ] [D]\n         [E]",
             DisplayName = "InFrontOfTheClosingBracketOfAListWithOneAttribute")]
    [DataRow("[A,\n         ] {|RH5514:[D, E]|}",
             "[A,\n         ] [D]\n         [E]",
             DisplayName = "BehindTheTrailingCommaOfAListWithOneAttribute")]
    [DataRow("{|RH5514:[A, B]|} {|RH5514:[D, E]|}",
             "[A]\n    [B] [D]\n    [E]",
             DisplayName = "WithTheOpeningBracketOfAListWithSeveralAttributes")]
    public async Task VerifySplitFixIsOfferedOnALineThatBeginsInsideNoListWithSeveralAttributes(string lists, string fixedLists)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var source = CreateMethodWithLists(lists);
            var fixedSource = CreateMethodWithLists(fixedLists);

            if (lists.Split("{|").Length > 2)
            {
                await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
            }
            else
            {
                await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
            }
        }
    }

    /// <summary>
    /// Verifies that Fix All splits a list whose line begins behind a split list, inside the method that list belongs to, with
    /// the whitespace at the start of that line, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-017")]
    [Requirement("SHARED-ATTR-030")]
    [Requirement("SHARED-FIX-002")]
    public async Task VerifyFixAllSplitsAListWhoseLineBeginsBehindASplitListOverSeveralLines()
    {
        const string lists = "{|RH5514:[A,\n         B]|} void N()\n      { } {|RH5514:[A, B]|}";
        const string fixedLists = "[A]\n    [B] void N()\n      { } [A]\n      [B]";

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyFixAllInOneIterationWithEndOfLine(CreateMethodWithLists(lists), CreateMethodWithLists(fixedLists), endOfLine);
        }
    }

    /// <summary>
    /// Verifies the second example of SHARED-ATTR-030: no fix is offered for a list whose line begins inside the last
    /// attribute of a list, inside a list whose own fix is withheld, inside a list another rule checks, or inside a list of
    /// another declaration, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-019")]
    [Requirement("SHARED-ATTR-030")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyNoSplitFixOnALineThatBeginsInsideAListTheRuleDoesNotSplit(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    [return: A, B(
                                        1)] {|RH5514:[D, E]|}
                                    int M() => 0;

                                    {|RH5514:[A, // c
                                        B]|} {|RH5514:[D, E]|}
                                    void N()
                                    {
                                    }

                                    void O([A,
                                        B] int x) { } {|RH5514:[D, E]|} void P() { }
                                }

                                sealed class A : System.Attribute
                                {
                                }

                                sealed class B : System.Attribute
                                {
                                    public B(int value = 0)
                                    {
                                    }
                                }

                                sealed class D : System.Attribute
                                {
                                }

                                sealed class E : System.Attribute
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered for a list whose line begins inside a list with several attributes that holds a
    /// comment or a directive, under LF and CRLF
    /// </summary>
    /// <param name="lists">The lists of the method with markup, with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-019")]
    [Requirement("SHARED-ATTR-030")]
    [DataRow("{|RH5514:[A, /* keep */\n         B]|} {|RH5514:[D, E]|}",
             DisplayName = "CommentInFrontOfTheLineBreak")]
    [DataRow("{|RH5514:[A, /* c\n         */ B]|} {|RH5514:[D, E]|}",
             DisplayName = "LineBreakInsideAComment")]
    [DataRow("{|RH5514:[A,\n#pragma warning disable CS0001\n         B]|} {|RH5514:[D, E]|}",
             DisplayName = "Pragma")]
    [DataRow("{|RH5514:[A\n#if false\n         , F\n#endif\n         , B]|} {|RH5514:[D, E]|}",
             DisplayName = "InactiveConditional")]
    public async Task VerifyNoSplitFixOnALineThatBeginsInsideAListWithACommentOrDirective(string lists)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(CreateMethodWithLists(lists), endOfLine));
        }
    }

    /// <summary>
    /// Verifies that Fix All splits the list without a comment on its line and leaves the one with a comment behind it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task FixAllLeavesTheListsWithACommentOnTheirLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5514:[A, B]|} // c
                                  void M()
                                  {
                                  }

                                  {|RH5514:[A, B]|}
                                  void N()
                                  {
                                  }
                              }

                              sealed class A : System.Attribute;

                              sealed class B : System.Attribute;
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       {|RH5514:[A, B]|} // c
                                       void M()
                                       {
                                       }

                                       [A]
                                       [B]
                                       void N()
                                       {
                                       }
                                   }

                                   sealed class A : System.Attribute;

                                   sealed class B : System.Attribute;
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
    /// Verifies the diagnostics marked in the source and the result of applying the split fix to each of them, with the
    /// attribute declarations appended and every line break written as <paramref name="endOfLine"/>, both through the
    /// verifier and on the raw text, line endings included
    /// </summary>
    /// <param name="testData">Source with markup, without the attribute declarations</param>
    /// <param name="fixedData">Expected result, without the attribute declarations</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifySplitFix(string testData, string fixedData, string endOfLine)
    {
        await VerifySplitFix(testData, fixedData, endOfLine, AttributeDeclarations);
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source and the result of applying the split fix to each of them, with the
    /// provided attribute declarations appended and every line break written as <paramref name="endOfLine"/>, both through
    /// the verifier and on the raw text, line endings included
    /// </summary>
    /// <param name="testData">Source with markup, without the attribute declarations</param>
    /// <param name="fixedData">Expected result, without the attribute declarations</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="declarations">Declarations of the attributes the source uses</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifySplitFix(string testData, string fixedData, string endOfLine, string declarations)
    {
        var source = ConvertEndOfLine(testData + declarations, endOfLine);
        var fixedSource = ConvertEndOfLine(fixedData + declarations, endOfLine);

        await Verify(source, fixedSource);

        var actual = RemoveMarkup(source);
        var diagnosticCount = source.Split("{|RH5514:").Length - 1;

        for (var index = 0; index < diagnosticCount; index++)
        {
            actual = await ApplyCodeFixAsync(actual);
        }

        Assert.AreEqual(fixedSource, actual);
    }

    /// <summary>
    /// Applies the split fix once to each of the first two attribute lists of the source, each time to the source as written,
    /// and asserts the raw result of each application, with the attribute declarations of the two-list examples appended and
    /// every line break written as <paramref name="endOfLine"/>, line endings included
    /// </summary>
    /// <param name="testData">Source with markup, without the attribute declarations</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="firstFixedData">Expected result of the fix of the first list, without the attribute declarations</param>
    /// <param name="secondFixedData">Expected result of the fix of the second list, without the attribute declarations</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifySingleSplitFixOfEachList(string testData, string endOfLine, string firstFixedData, string secondFixedData)
    {
        var source = ConvertEndOfLine(RemoveMarkup(testData) + OrdinalAttributeDeclarations, endOfLine);
        var expectedResults = new[] { firstFixedData, secondFixedData };

        for (var listIndex = 0; listIndex < expectedResults.Length; listIndex++)
        {
            var index = listIndex;
            var actual = await TryApplyCodeFixAtAsync(source,
                                                      RH5514MethodAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId,
                                                      root => root.DescendantNodes()
                                                                  .OfType<AttributeListSyntax>()
                                                                  .ElementAt(index)
                                                                  .GetLocation());

            Assert.AreEqual(ConvertEndOfLine(expectedResults[index] + OrdinalAttributeDeclarations, endOfLine), actual, $"Fix of list {index + 1}.");
        }
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source and the result of the split fix in the provided documentation mode,
    /// with the attribute declarations appended and every line break written as <paramref name="endOfLine"/>, and asserts
    /// the raw result of the fix, line endings included
    /// </summary>
    /// <param name="testData">Source with markup for one diagnostic, without the attribute declarations</param>
    /// <param name="fixedData">Expected result, without the attribute declarations</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifySplitFixInDocumentationMode(string testData,
                                                                string fixedData,
                                                                DocumentationMode documentationMode,
                                                                string endOfLine)
    {
        var source = ConvertEndOfLine(testData + AttributeDeclarations, endOfLine);
        var fixedSource = ConvertEndOfLine(fixedData + AttributeDeclarations, endOfLine);

        await Verify(source,
                     fixedSource,
                     test => test.SolutionTransforms.Add((solution, projectId) => solution.WithProjectParseOptions(projectId,
                                                                                                                   ((CSharpParseOptions)solution.GetProject(projectId).ParseOptions).WithDocumentationMode(documentationMode))));

        Assert.AreEqual(fixedSource, await ApplyCodeFixAsync(RemoveMarkup(source)));
    }

    /// <summary>
    /// Verifies that the first attribute list of the source holds a syntax error, that the analyzer reports exactly the
    /// diagnostics marked in the source, and that the split fix registers no action for any of them, with the declarations of
    /// the attributes with an optional argument appended and every line break written as <paramref name="endOfLine"/>
    /// </summary>
    /// <param name="testData">Source with markup, without the attribute declarations</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifySplitFixIsWithheldForASyntaxErrorInTheList(string testData, string endOfLine)
    {
        var source = ConvertEndOfLine(testData + OptionalArgumentAttributeDeclarations, endOfLine);
        var reportedList = SyntaxFactory.ParseCompilationUnit(RemoveMarkup(source))
                                        .DescendantNodes()
                                        .OfType<AttributeListSyntax>()
                                        .First();

        Assert.IsTrue(reportedList.ContainsDiagnostics, "The reported list must hold a syntax error.");

        await VerifyNoCodeFixIsOffered(source, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Writes every line break of the provided text as CRLF, except a line break marked with <c>LF</c> in front of it,
    /// which is written as LF
    /// </summary>
    /// <param name="text">Text with <c>LF</c> markers</param>
    /// <returns>The text with CRLF line breaks and an LF at each marker</returns>
    private static string WithLineFeedMarkers(string text)
    {
        return NormalizeToCarriageReturnLineFeed(text).Replace("LF\r\n", "\n", System.StringComparison.Ordinal);
    }

    /// <summary>
    /// Creates a source that holds the given attribute lists in front of a method, with the attributes <c>A</c>, <c>B</c>,
    /// <c>D</c>, <c>E</c>, <c>F</c>, and <c>G</c>, which take an optional argument
    /// </summary>
    /// <param name="lists">The lists of the method, with LF line endings</param>
    /// <returns>The source</returns>
    private static string CreateMethodWithLists(string lists)
    {
        return $$"""
                 class C
                 {
                     {{lists}}
                     void M()
                     {
                     }
                 }

                 sealed class A : System.Attribute
                 {
                     public A(int value = 0)
                     {
                     }
                 }

                 sealed class B : System.Attribute
                 {
                     public B(int value = 0)
                     {
                     }
                 }

                 sealed class D : System.Attribute
                 {
                     public D(int value = 0)
                     {
                     }
                 }

                 sealed class E : System.Attribute
                 {
                     public E(int value = 0)
                     {
                     }
                 }

                 sealed class F : System.Attribute
                 {
                     public F(int value = 0)
                     {
                     }
                 }

                 sealed class G : System.Attribute
                 {
                     public G(int value = 0)
                     {
                     }
                 }
                 """;
    }

    /// <summary>
    /// Verifies that the given list is reported and that the split fix is withheld
    /// </summary>
    /// <param name="list">The reported list with markup and the method header it stands in front of, with LF line endings</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifySplitFixIsWithheldForTheList(string list, string endOfLine)
    {
        var testData = $$"""
                         class C
                         {
                             {{list}}
                             {
                             }
                         }
                         """;

        await VerifySplitFixIsWithheldForASyntaxErrorInTheList(testData, endOfLine);
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class Example
                                {
                                    {|#0:[First, Second]|} {|#1:[Third, Fourth]|}
                                    internal void M() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                sealed class ThirdAttribute : System.Attribute
                                {
                                }
                                sealed class FourthAttribute : System.Attribute
                                {
                                }
                                """;

        const string fixedCode = """
                                 internal class Example
                                 {
                                     [First]
                                     [Second] [Third]
                                     [Fourth]
                                     internal void M() { }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 sealed class ThirdAttribute : System.Attribute
                                 {
                                 }
                                 sealed class FourthAttribute : System.Attribute
                                 {
                                 }
                                 """;

        // Two multi-attribute method lists sit back to back on one line of the same declaration: each split changes
        // only its own list, so the second list's first attribute stays on the line on which the first list's last
        // attribute now stands.
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5514MethodAttributeListsMustFollowShapeRulesAnalyzer.DiagnosticId, MessageFormat, 2),
                                  Configure: config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}
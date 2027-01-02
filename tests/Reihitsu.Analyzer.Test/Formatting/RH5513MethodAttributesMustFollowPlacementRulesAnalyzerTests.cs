using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5513MethodAttributesMustFollowPlacementRulesAnalyzer"/> and <see cref="RH5513MethodAttributesMustFollowPlacementRulesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5513MethodAttributesMustFollowPlacementRulesAnalyzerTests : BatchCodeFixTestsBase<RH5513MethodAttributesMustFollowPlacementRulesAnalyzer, RH5513MethodAttributesMustFollowPlacementRulesCodeFixProvider>
{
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
    /// Verifies the second example of SHARED-ATTR-027: the exemption is decided by the list's parent, so the list of a local
    /// function and the lists of a lambda's parameter stay checked
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-027")]
    public async Task VerifyDiagnosticForTheListOfALocalFunctionBesideALambda()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        {|RH5513:[A]|} int L() => 1;
                                        Func<int, int> f = ([A] [B] int x) => x;
                                    }
                                }

                                sealed class A : Attribute
                                {
                                }

                                sealed class B : Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that policy violations are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-001")]
    [Requirement("RH5513-003")]
    [Requirement("RH5513-004")]
    public async Task VerifyDiagnosticAndCodeFixForPolicyViolation()
    {
        const string testData = """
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
                     Diagnostics(RH5513MethodAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that splitting the attribute list inside an object initializer lands the member on the attribute
    /// list's own column rather than the enclosing brace-scope nesting level, which understates an anchor-derived
    /// column by not accounting for the initializer's own alignment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-004")]
    [Requirement("SHARED-ATTR-009")]
    public async Task VerifyCodeFixAlignsToAttributeListColumnInsideObjectInitializer()
    {
        const string testData = """
                                internal class Example
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = () =>
                                        {
                                                                          {|#0:[First]|} void Local()
                                                                          {
                                                                          }
                                        }
                                    };
                                }
                                internal sealed class Config
                                {
                                    public System.Action Handler { get; set; }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = () =>
                                         {
                                                                           [First]
                                                                           void Local()
                                                                           {
                                                                           }
                                         }
                                     };
                                 }
                                 internal sealed class Config
                                 {
                                     public System.Action Handler { get; set; }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5513MethodAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the same anchor-column alignment inside an anonymous object, which is recognized by
    /// <see cref="Reihitsu.Core.SyntaxIndentationUtilities.ComputeBaseIndentLevel"/> exactly like an object
    /// initializer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-004")]
    [Requirement("SHARED-ATTR-009")]
    public async Task VerifyCodeFixAlignsToAttributeListColumnInsideAnonymousObject()
    {
        const string testData = """
                                internal class Example
                                {
                                    private readonly object _config = new
                                    {
                                        Handler = (System.Action)(() =>
                                        {
                                                                          {|#0:[First]|} void Local()
                                                                          {
                                                                          }
                                        })
                                    };
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private readonly object _config = new
                                     {
                                         Handler = (System.Action)(() =>
                                         {
                                                                           [First]
                                                                           void Local()
                                                                           {
                                                                           }
                                         })
                                     };
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5513MethodAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that compliant code is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-001")]
    public async Task VerifyNoDiagnosticForCompliantCode()
    {
        const string testData = """
                                internal class Example
                                {
                                    [First]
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
    /// Verifies that the code fix is offered for a list whose line comment keeps its <c>]</c> on the next line, moves the token
    /// behind the list onto the next line, and leaves the comment between the same two tokens, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-004")]
    [Requirement("SHARED-ATTR-029")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyCodeFixKeepsACommentBetweenTheListsBrackets(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5513:[A // c
                                    ]|} void M()
                                    {
                                    }
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     [A // c
                                     ]
                                     void M()
                                     {
                                     }
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that an attribute list of a local function is checked and the fix indents at the block's depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-001")]
    [Requirement("SHARED-ATTR-001")]
    [Requirement("SHARED-ATTR-008")]
    public async Task VerifyDiagnosticAndCodeFixForLocalFunction()
    {
        const string testData = """
                                internal class Example
                                {
                                    internal void M()
                                    {
                                        {|#0:[First]|} void Local() { }
                                    }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     internal void M()
                                     {
                                         [First]
                                         void Local() { }
                                     }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5513MethodAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an attribute list of a lambda is not reported, whether it shares its line with the lambda or starts a line
    /// of its own, so no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-001")]
    [Requirement("SHARED-ATTR-027")]
    public async Task VerifyNoDiagnosticForLambda()
    {
        const string testData = """
                                internal class Example
                                {
                                    internal void M()
                                    {
                                        System.Func<int> f = [First] () => 1;
                                        System.Func<int> g = [First]
                                            () => 1;
                                        System.Func<int> h = [method: First] static () => 1;
                                    }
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
    /// Verifies that an attribute list of an operator is checked
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-001")]
    [Requirement("SHARED-ATTR-001")]
    public async Task VerifyDiagnosticAndCodeFixForOperator()
    {
        const string testData = """
                                internal class Example
                                {
                                    {|#0:[First]|} public static Example operator +(Example left, Example right) => left;
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     [First]
                                     public static Example operator +(Example left, Example right) => left;
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5513MethodAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an attribute list of a conversion operator is checked
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-001")]
    [Requirement("SHARED-ATTR-001")]
    public async Task VerifyDiagnosticAndCodeFixForConversionOperator()
    {
        const string testData = """
                                internal class Example
                                {
                                    {|#0:[First]|} public static implicit operator int(Example value) => 0;
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     [First]
                                     public static implicit operator int(Example value) => 0;
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5513MethodAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an attribute list of a destructor is checked
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-001")]
    [Requirement("SHARED-ATTR-001")]
    public async Task VerifyDiagnosticAndCodeFixForDestructor()
    {
        const string testData = """
                                internal class Example
                                {
                                    {|#0:[First]|} ~Example() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     [First]
                                     ~Example() { }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5513MethodAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an attribute list with the type specifier on a method resolves to the method target
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-001")]
    [Requirement("SHARED-ATTR-001")]
    public async Task VerifyDiagnosticAndCodeFixForTypeSpecifier()
    {
        const string testData = """
                                internal class Example
                                {
                                    {|#0:[type: First]|} internal void M() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     [type: First]
                                     internal void M() { }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5513MethodAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an attribute list with the method specifier on a property resolves to the method target
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-001")]
    [Requirement("SHARED-ATTR-002")]
    public async Task VerifyDiagnosticAndCodeFixForMethodSpecifierOnProperty()
    {
        const string testData = """
                                internal class Example
                                {
                                    {|#0:[method: First]|} internal int Value { get; set; }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     [method: First]
                                     internal int Value { get; set; }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5513MethodAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an attribute list with a specifier that is not an attribute target is not checked
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-001")]
    [Requirement("SHARED-ATTR-002")]
    public async Task VerifyNoDiagnosticForUnknownSpecifier()
    {
        const string testData = """
                                internal class Example
                                {
                                    [unknown: First] internal void M() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an attribute list of an accessor is not checked, even though it resolves to the method target
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-002")]
    public async Task VerifyNoDiagnosticForAccessorAttributeList()
    {
        const string testData = """
                                internal class Example
                                {
                                    internal int Value
                                    {
                                        [First] get;
                                        set;
                                    }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the code fix indents at the nesting depth of a namespace and a type, and fixes every list of the declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-003")]
    [Requirement("RH5513-004")]
    [Requirement("SHARED-ATTR-004")]
    [Requirement("SHARED-ATTR-007")]
    [Requirement("SHARED-ATTR-008")]
    public async Task VerifyDiagnosticAndCodeFixForTwoListsInsideNamespace()
    {
        const string testData = """
                                namespace Sample
                                {
                                    internal class Example
                                    {
                                        {|#0:[First]|} {|#1:[Second]|} internal void M() { }
                                    }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 namespace Sample
                                 {
                                     internal class Example
                                     {
                                         [First]
                                         [Second]
                                         internal void M() { }
                                     }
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
                     Diagnostics(RH5513MethodAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that the code fix indents one level more inside the statements of a switch section
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-004")]
    [Requirement("SHARED-ATTR-008")]
    public async Task VerifyCodeFixIndentsInsideSwitchSection()
    {
        const string testData = """
                                internal class Example
                                {
                                    internal void M(int value)
                                    {
                                        switch (value)
                                        {
                                            case 1:
                                                {|#0:[First]|} void Local() { }
                                                break;
                                        }
                                    }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     internal void M(int value)
                                     {
                                         switch (value)
                                         {
                                             case 1:
                                                 [First]
                                                 void Local() { }
                                                 break;
                                         }
                                     }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5513MethodAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix indents one level more inside a block of a switch section
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-004")]
    [Requirement("SHARED-ATTR-008")]
    public async Task VerifyCodeFixIndentsInsideBlockOfSwitchSection()
    {
        const string testData = """
                                internal class Example
                                {
                                    internal void M(int value)
                                    {
                                        switch (value)
                                        {
                                            case 1:
                                                {
                                                    {|#0:[First]|} void Local() { }
                                                    break;
                                                }
                                        }
                                    }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     internal void M(int value)
                                     {
                                         switch (value)
                                         {
                                             case 1:
                                                 {
                                                     [First]
                                                     void Local() { }
                                                     break;
                                                 }
                                         }
                                     }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5513MethodAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix aligns with the declaration inside an array initializer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-004")]
    [Requirement("SHARED-ATTR-009")]
    public async Task VerifyCodeFixAlignsToDeclarationColumnInsideArrayInitializer()
    {
        const string testData = """
                                internal class Example
                                {
                                    private readonly System.Action[] _actions =
                                    {
                                        () =>
                                        {
                                                {|#0:[First]|} void Local()
                                                {
                                                }
                                        }
                                    };
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     private readonly System.Action[] _actions =
                                     {
                                         () =>
                                         {
                                                 [First]
                                                 void Local()
                                                 {
                                                 }
                                         }
                                     };
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5513MethodAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a documentation comment in front of the attribute list does not withhold the code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-004")]
    [Requirement("SHARED-ATTR-029")]
    public async Task VerifyDiagnosticAndCodeFixWithDocumentationCommentInFrontOfList()
    {
        const string testData = """
                                internal class Example
                                {
                                    /// <summary>M</summary>
                                    {|#0:[First]|} internal void M() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     /// <summary>M</summary>
                                     [First]
                                     internal void M() { }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5513MethodAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix on an attribute list that shares its line with a field in front of it gives the list and the
    /// declaration lines of their own, as the formatter lays them out, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    public async Task FixPutsTheAttributeListBehindAFieldOnALineOfItsOwn()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    int _a; {|RH5513:[Obsolete]|} void M()
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     int _a;
                                     [Obsolete]
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode), NormalizeToCarriageReturnLineFeed(fixedCode));
    }

    /// <summary>
    /// Verifies the specification example: for a local function in a lambda block whose opening brace is aligned to the
    /// lambda in a wrapped argument, off its depth column, the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-021")]
    [Requirement("RH5513-005")]
    public async Task NoFixIsOfferedWhenTheEnclosingBraceIsOffItsDepthColumn()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Run(1, () =>
                                               {
                                                   {|RH5513:[Obsolete]|} void L()
                                                   {
                                                   }
                                               });
                                    }

                                    void Run(int a, Action f)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that for a local function in a lambda block whose opening brace stands at its depth column, the fix is
    /// offered and indents the declaration by its nesting depth, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-021")]
    [Requirement("SHARED-ATTR-008")]
    public async Task FixIsOfferedWhenTheEnclosingLambdaBraceIsAtItsDepthColumn()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action f = () =>
                                        {
                                            {|RH5513:[Obsolete]|} void L()
                                            {
                                            }
                                        };
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action f = () =>
                                         {
                                             [Obsolete]
                                             void L()
                                             {
                                             }
                                         };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode), NormalizeToCarriageReturnLineFeed(fixedCode));
    }

    /// <summary>
    /// Verifies the SHARED-ATTR-021 example: the line of the enclosing brace begins inside a comment, behind three spaces and
    /// a tab, four characters, which is the column of its depth, so the fix is offered, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-ATTR-008")]
    [Requirement("SHARED-ATTR-021")]
    [Requirement("SHARED-FIX-015")]
    public async Task SpecExampleATabInACommentInFrontOfTheEnclosingBraceCountsAsOneColumn(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  /* a
                                 →*/ {
                                      {|RH5513:[A]|} void L()
                                      {
                                      }
                                  }
                              }

                              class AAttribute : Attribute
                              {
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M()
                                       /* a
                                      →*/ {
                                           [A]
                                           void L()
                                           {
                                           }
                                       }
                                   }

                                   class AAttribute : Attribute
                                   {
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies the other side of the SHARED-ATTR-021 example: the line of the enclosing brace begins behind a single tab,
    /// one character and not the four columns of its depth, so no fix is offered, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-ATTR-021")]
    public async Task SpecExampleASingleTabInACommentInFrontOfTheEnclosingBraceIsOffTheDepth(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  /* a
                              →*/ {
                                      {|RH5513:[A]|} void L()
                                      {
                                      }
                                  }
                              }

                              class AAttribute : Attribute
                              {
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered for an attribute list in a document indented with tabs, because RH5601 reports the
    /// tabs, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-015")]
    public async Task NoFixIsOfferedInCodeIndentedWithTabs(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              →void M()
                              →{
                              →→{|RH5513:[System.Obsolete]|} void L()
                              →→{
                              →→}
                              →}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine));
    }

    /// <summary>
    /// Verifies that the member behind the method, on a line indented with spaces off the depth, starts its line with
    /// spaces at the depth of the class body, as the method and its list do, under LF and CRLF
    /// </summary>
    /// <param name="indentation">Whitespace at the start of the line of the list</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("        ", "\n")]
    [DataRow("        ", "\r\n")]
    [Requirement("SHARED-ATTR-026")]
    public async Task FixIndentsTheMemberBehindTheMethodAtTheDepthOnALineIndentedOffTheDepth(string indentation, string endOfLine)
    {
        var testCode = $"using System;\n\nclass C\n{{\n{indentation}{{|RH5513:[Obsolete]|}} void M() {{ }} int _y;\n}}";
        var fixedCode = $"using System;\n\nclass C\n{{\n{indentation}[Obsolete]\n    void M() {{ }}\n    int _y;\n}}";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the attribute list and the method behind a field, on a line indented with spaces off the depth,
    /// start their lines with spaces at the depth of the class body, and the field keeps its whitespace, under LF and
    /// CRLF
    /// </summary>
    /// <param name="indentation">Whitespace at the start of the line of the field</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("        ", "\n")]
    [DataRow("        ", "\r\n")]
    [Requirement("SHARED-ATTR-026")]
    public async Task FixIndentsTheListBehindAFieldAtTheDepthOnALineIndentedOffTheDepth(string indentation, string endOfLine)
    {
        var testCode = $"using System;\n\nclass C\n{{\n{indentation}int _x; {{|RH5513:[Obsolete]|}} void M() {{ }}\n}}";
        var fixedCode = $"using System;\n\nclass C\n{{\n{indentation}int _x;\n    [Obsolete]\n    void M() {{ }}\n}}";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a method whose attribute the fix puts on its own line, and which shares its line with a field
    /// behind it, keeps its own line, and that the field behind it starts on the next line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixGivesAMethodThatSharesItsLineWithAFieldBehindItALineOfItsOwn(string endOfLine)
    {
        const string testData = """
                                internal class Example
                                {
                                    {|RH5513:[First]|} internal void M() { } int _b;
                                }

                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     [First]
                                     internal void M() { }
                                     int _b;
                                 }

                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: the attribute list of a local function in a lambda's block inside an interpolation of a
    /// non-verbatim interpolated string, also behind a verbatim one, is not reported when the code is compiled with C# 10,
    /// while the list of a local function that only contains an interpolated string is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-024")]
    public async Task SpecExampleListInsideANonVerbatimInterpolationIsNotReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class A : Attribute
                                {
                                }

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"a {F(() => { [A] int L() => 1; return L(); })} b {F(() => { [return: A] int L() => 2; return L(); })}";

                                    string N() => $@"x {$"a {F(() => { [A] int L() => 1; return L(); })} b"} y";

                                    void O()
                                    {
                                        {|RH5513:[A]|} int L() => $"{1}".Length;
                                    }
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies the spec example: the attribute list of a local function in a lambda's block inside an interpolation of a
    /// non-verbatim interpolated string, also behind a verbatim one, is reported when the code is compiled with C# 11
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-024")]
    public async Task SpecExampleListInsideANonVerbatimInterpolationIsReportedFromCSharp11()
    {
        const string testCode = """
                                using System;

                                class A : Attribute
                                {
                                }

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"a {F(() => { {|RH5513:[A]|} int L() => 1; return L(); })} b {F(() => { [return: A] int L() => 2; return L(); })}";

                                    string N() => $@"x {$"a {F(() => { {|RH5513:[A]|} int L() => 1; return L(); })} b"} y";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies the spec example: the attribute list of a local function in a lambda's block inside an interpolation of a
    /// verbatim interpolated string, written <c>$@</c> or <c>@$</c>, is reported when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-024")]
    public async Task SpecExampleListInsideAVerbatimInterpolationIsReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class A : Attribute
                                {
                                }

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $@"a {F(() => { {|RH5513:[A]|} int L() => 1; return L(); })} b";

                                    string P() => @$"a {F(() => { {|RH5513:[A]|} int L() => 1; return L(); })} b";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies the attribute list of a local function in a lambda block inside an interpolation of a non-verbatim interpolated
    /// string is not reported when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-024")]
    public async Task LocalFunctionAttributeListInsideANonVerbatimInterpolationIsNotReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class A : Attribute
                                {
                                }

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"a {F(() => { [A] int L() => 1; return L(); })} b";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies the attribute list of a local function in a lambda block inside an interpolation of a non-verbatim interpolated
    /// string is reported when the code is compiled with C# 11
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-024")]
    public async Task LocalFunctionAttributeListInsideANonVerbatimInterpolationIsReportedFromCSharp11()
    {
        const string testCode = """
                                using System;

                                class A : Attribute
                                {
                                }

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"a {F(() => { {|RH5513:[A]|} int L() => 1; return L(); })} b";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies that the diagnostic is reported and no code fix is offered when the block that encloses the local
    /// function is missing its closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-005")]
    [Requirement("SHARED-ATTR-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task NoFixIsOfferedWhenTheEnclosingBlockIsMissingItsClosingBrace(string endOfLine)
    {
        const string testCode = """
                                using System;

                                internal class C
                                {
                                    internal void M()
                                    {
                                        [Obsolete] void L()
                                        {
                                        }

                                    internal void N()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<BlockSyntax>(ConvertEndOfLine(testCode, endOfLine),
                                                                                  scope => scope.CloseBraceToken);
    }

    /// <summary>
    /// Verifies that the diagnostic is reported and no code fix is offered when the switch statement that encloses the
    /// local function is missing its opening brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-005")]
    [Requirement("SHARED-ATTR-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task NoFixIsOfferedWhenTheEnclosingSwitchStatementIsMissingItsOpeningBrace(string endOfLine)
    {
        const string testCode = """
                                using System;

                                internal class C
                                {
                                    internal void M(int value)
                                    {
                                        switch (value)
                                            case 1:
                                                [Obsolete] void L()
                                                {
                                                }

                                                break;
                                        }
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<SwitchStatementSyntax>(ConvertEndOfLine(testCode, endOfLine),
                                                                                            scope => scope.OpenBraceToken);
    }

    /// <summary>
    /// Verifies that the diagnostic is reported and no code fix is offered when the top-level switch statement that
    /// encloses the local function is missing its closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-005")]
    [Requirement("SHARED-ATTR-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task NoFixIsOfferedWhenTheEnclosingSwitchStatementIsMissingItsClosingBrace(string endOfLine)
    {
        const string testCode = """
                                using System;

                                var value = 1;

                                switch (value)
                                {
                                    case 1:
                                        [Obsolete] void L()
                                        {
                                        }

                                        break;
                                """;

        await VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<SwitchStatementSyntax>(ConvertEndOfLine(testCode, endOfLine),
                                                                                            scope => scope.CloseBraceToken);
    }

    /// <summary>
    /// Verifies that the diagnostic is reported and no code fix is offered when the object initializer that encloses
    /// the local function is missing its closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-005")]
    [Requirement("SHARED-ATTR-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task NoFixIsOfferedWhenTheEnclosingObjectInitializerIsMissingItsClosingBrace(string endOfLine)
    {
        const string testCode = """
                                using System;

                                internal class C
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = () =>
                                        {
                                            [Obsolete] void L()
                                            {
                                            }
                                        };

                                    internal void N()
                                    {
                                    }
                                }

                                internal sealed class Config
                                {
                                    public Action Handler { get; set; }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<InitializerExpressionSyntax>(ConvertEndOfLine(testCode, endOfLine),
                                                                                                  scope => scope.CloseBraceToken);
    }

    /// <summary>
    /// Verifies that the diagnostic is reported and no code fix is offered when the collection initializer that
    /// encloses the local function is missing its closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-005")]
    [Requirement("SHARED-ATTR-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task NoFixIsOfferedWhenTheEnclosingCollectionInitializerIsMissingItsClosingBrace(string endOfLine)
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                internal class C
                                {
                                    private readonly List<Action> _actions = new List<Action>
                                    {
                                        () =>
                                        {
                                            [Obsolete] void L()
                                            {
                                            }
                                        };

                                    internal void N()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<InitializerExpressionSyntax>(ConvertEndOfLine(testCode, endOfLine),
                                                                                                  scope => scope.CloseBraceToken);
    }

    /// <summary>
    /// Verifies that the diagnostic is reported and no code fix is offered when the array initializer that encloses
    /// the local function is missing its closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-005")]
    [Requirement("SHARED-ATTR-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task NoFixIsOfferedWhenTheEnclosingArrayInitializerIsMissingItsClosingBrace(string endOfLine)
    {
        const string testCode = """
                                using System;

                                internal class C
                                {
                                    private readonly Action[] _actions =
                                    {
                                        () =>
                                        {
                                            [Obsolete] void L()
                                            {
                                            }
                                        };

                                    internal void N()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<InitializerExpressionSyntax>(ConvertEndOfLine(testCode, endOfLine),
                                                                                                  scope => scope.CloseBraceToken);
    }

    /// <summary>
    /// Verifies that the diagnostic is reported and no code fix is offered when the <c>with</c> initializer that
    /// encloses the local function is missing its closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-005")]
    [Requirement("SHARED-ATTR-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task NoFixIsOfferedWhenTheEnclosingWithInitializerIsMissingItsClosingBrace(string endOfLine)
    {
        const string testCode = """
                                using System;

                                internal class C
                                {
                                    private static readonly Config Base = new Config(null);

                                    private readonly Config _config = Base with
                                    {
                                        Handler = () =>
                                        {
                                            [Obsolete] void L()
                                            {
                                            }
                                        };

                                    internal void N()
                                    {
                                    }
                                }

                                internal sealed record Config(Action Handler);
                                """;

        await VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<InitializerExpressionSyntax>(ConvertEndOfLine(testCode, endOfLine),
                                                                                                  scope => scope.CloseBraceToken);
    }

    /// <summary>
    /// Verifies that the diagnostic is reported and no code fix is offered when the anonymous object that encloses the
    /// local function is missing its closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-005")]
    [Requirement("SHARED-ATTR-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task NoFixIsOfferedWhenTheEnclosingAnonymousObjectIsMissingItsClosingBrace(string endOfLine)
    {
        const string testCode = """
                                using System;

                                internal class C
                                {
                                    private readonly object _config = new
                                    {
                                        Handler = (Action)(() =>
                                        {
                                            [Obsolete] void L()
                                            {
                                            }
                                        })
                                    ;

                                    internal void N()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<AnonymousObjectCreationExpressionSyntax>(ConvertEndOfLine(testCode, endOfLine),
                                                                                                              scope => scope.CloseBraceToken);
    }

    /// <summary>
    /// Verifies that the code fix is offered for a method of an extension block and indents the method at the extension
    /// block's nesting depth: the extension block's braces count as one scope level
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-004")]
    [Requirement("SHARED-ATTR-008")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixIndentsAMethodOfAnExtensionBlockAtTheBlocksDepth(string endOfLine)
    {
        const string testCode = """
                                using System;

                                internal static class StringExtensions
                                {
                                    extension(string value)
                                    {
                                        {|RH5513:[Obsolete]|} public int Twice() => value.Length * 2;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 internal static class StringExtensions
                                 {
                                     extension(string value)
                                     {
                                         [Obsolete]
                                         public int Twice() => value.Length * 2;
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that Fix All of the lists of two methods on one line gives the result of the single fixes one after another, in
    /// one iteration, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-ATTR-026")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllOfTheListsOfTwoMethodsOnOneLineEqualsTheSingleFixesInOneIteration(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5513:[A]|} void M() { } {|RH5513:[A]|} void N() { }
                                }

                                class AAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A]
                                     void M() { }
                                     [A]
                                     void N() { }
                                 }

                                 class AAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the SHARED-ATTR-029 example: the code fix is offered for a list whose line comment keeps its <c>]</c> on a
    /// later line, and a list with a directive and disabled text between its brackets; each fix moves the method onto the line
    /// behind the <c>]</c>, Fix All corrects both in one iteration, and the trivia between the brackets stays between the same
    /// two tokens, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-029")]
    [Requirement("RH5513-004")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecificationExampleACommentOrDirectiveBetweenTheBracketsDoesNotWithholdTheFix(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5513:[A // c
                                    ]|} void N()
                                    {
                                    }

                                    {|RH5513:[A
                                #if DEBUG
                                    , B
                                #endif
                                    ]|} void O()
                                    {
                                    }
                                }

                                sealed class A : System.Attribute;

                                sealed class B : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C
                                 {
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

                                 sealed class A : System.Attribute;

                                 sealed class B : System.Attribute;
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment between the brackets of a list, or inside the argument list of its attribute, on the line that
    /// the fix would split, withholds the fix: a comment that RH5104 reports stands on a line that the fix would change, so the
    /// diagnostic is reported and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifyACommentInsideTheBracketsOnTheLineOfTheMethodWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5513:[A(1) /* c */]|} void M()
                                  {
                                  }

                                  {|RH5513:[A(1 /* c */)]|} void N()
                                  {
                                  }
                              }

                              sealed class A : System.Attribute
                              {
                                  public A(int x)
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a delimited documentation comment between the brackets of a list, whether the parser reads it as
    /// structured trivia or not, withholds the fix: a comment that RH5104 reports stands on a line that the fix would change,
    /// so the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.None)]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifyADelimitedDocumentationCommentBetweenTheBracketsWithholdsTheFix(DocumentationMode documentationMode)
    {
        const string source = """
                              class C
                              {
                                  {|RH5513:[A /** c */]|} void M()
                                  {
                                  }
                              }

                              sealed class A : System.Attribute;
                              """;

        await VerifyNoCodeFixIsOffered(source, documentationMode);
    }

    /// <summary>
    /// Verifies that a list with a comment that keeps its <c>]</c> on the next line and a second list on the line of that
    /// <c>]</c> are both fixed by Fix All in one iteration, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-029")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixAllPlacesTwoListsBehindACommentBetweenTheBracketsOnLinesOfTheirOwn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5513:[A // c
                                    ]|} {|RH5513:[B]|} void M()
                                    {
                                    }
                                }

                                sealed class A : System.Attribute;

                                sealed class B : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     [A // c
                                     ]
                                     [B]
                                     void M()
                                     {
                                     }
                                 }

                                 sealed class A : System.Attribute;

                                 sealed class B : System.Attribute;
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind the <c>]</c> of a list that also holds a comment between its brackets keeps the list
    /// unreported: the comment behind the list decides, not the one between its brackets
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-005")]
    [Requirement("SHARED-ATTR-029")]
    public async Task VerifyACommentBehindAListWithACommentBetweenItsBracketsKeepsTheListUnreported()
    {
        const string testCode = """
                                class C
                                {
                                    [A /* c */] /* d */ void M()
                                    {
                                    }
                                }

                                sealed class A : System.Attribute;
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies the example of SHARED-ATTR-028: a <c>param:</c> or <c>typevar:</c> list of every method, local function,
    /// finalizer, and operator that shares its line with the declaration is reported, and that no other list is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-001")]
    [Requirement("SHARED-ATTR-028")]
    public async Task VerifyDiagnosticForParamAndTypevarListsOnTheDeclarationsOfTheRule()
    {
        await Verify(ParamAndTypevarAttributeListSources.MarkedFor(ParamAndTypevarAttributeListSources.Placement, "RH5513"));
    }

    /// <summary>
    /// Verifies the example of SHARED-ATTR-028: Fix All places the <c>typevar:</c> and <c>param:</c> lists of methods on
    /// lines of their own and keeps their specifiers, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-001")]
    [Requirement("SHARED-ATTR-028")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixAllPlacesParamAndTypevarListsOnTheirOwnLines(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5513:[typevar: A]|} void N<T>()
                                    {
                                    }

                                    {|RH5513:[param: A]|} {|RH5513:[B]|} void M()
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
    /// Verifies that a <c>param:</c> list with a comment that keeps its <c>]</c> on the next line is reported and fixed, and
    /// that one with a comment between it and the method is not reported, as for a list without a specifier, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-005")]
    [Requirement("SHARED-ATTR-028")]
    [Requirement("SHARED-ATTR-029")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyCommentsAroundAParamListAreTreatedAsForAListWithoutASpecifier(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5513:[param: A // c
                                    ]|} void M()
                                    {
                                    }

                                    [param: A] /* c */ void N()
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
                                     [param: A // c
                                     ]
                                     void M()
                                     {
                                     }

                                     [param: A] /* c */ void N()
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

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a list that shares its line only with the code in front of it is reported, behind a
    /// member, a statement, and a <c>case</c> label, and the list behind a <c>goto</c> label is not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-001")]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleListBehindCodeOnItsLineIsReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a; {|RH5513:[A]|}
                                    void M(int i)
                                    {
                                        i++; {|RH5513:[A]|}
                                        void K()
                                        {
                                        }

                                        switch (i)
                                        {
                                            case 1: {|RH5513:[A]|}
                                                void L()
                                                {
                                                }

                                                break;
                                        }

                                        goto x;
                                        x: [A]
                                        void N()
                                        {
                                        }
                                    }
                                }

                                sealed class A : System.Attribute;
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: the fix starts the list on its own line at the indentation of the declaration, and the declaration on
    /// the next one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5513-004")]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleFixGivesAListBehindCodeALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int i)
                                    {
                                        i++; {|RH5513:[A]|}
                                        void K()
                                        {
                                        }

                                        switch (i)
                                        {
                                            case 1: {|RH5513:[A]|} void L()
                                                {
                                                }

                                                break;
                                        }
                                    }
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int i)
                                     {
                                         i++;
                                         [A]
                                         void K()
                                         {
                                         }

                                         switch (i)
                                         {
                                             case 1:
                                                 [A]
                                                 void L()
                                                 {
                                                 }

                                                 break;
                                         }
                                     }
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered where only a comment that spans several lines separates the changed member from another member,
    /// under LF and CRLF
    /// </summary>
    /// <param name="members">Members of the type, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("{|RH5513:[System.Obsolete]|} void M() { } /** c\n        d */ int _a;")]
    [DataRow("{|RH5513:[System.Obsolete]|} void M() { } /** c\n        d */ /* e */ int _a;")]
    [DataRow("{|RH5513:[System.Obsolete]|} void M()\n    {\n    } /* c\n        d */ int _a;")]
    [DataRow("int _a; /** c\n        d */ {|RH5513:[System.Obsolete]|} void M() { }")]
    [DataRow("int _a; /* c\n        d */ [System.CLSCompliant(false)]\n    {|RH5513:[System.Obsolete]|} void M() { }")]
    [Requirement("SHARED-ATTR-026")]
    [Requirement("SHARED-FIX-020")]
    public async Task NoFixIsOfferedWhereOnlyACommentOnSeveralLinesSeparatesTheMemberFromAnotherOne(string members)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed($"class C\n{{\n    {members}\n}}");
    }

    /// <summary>
    /// Verifies that the fix stays offered for local functions, which are no members, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-020")]
    public async Task FixIsOfferedForALocalFunctionNextToACommentOnSeveralLines(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      int x = 1; /* c
                                          d */ [CLSCompliant(false)]
                                      {|RH5513:[Obsolete]|} void F() { }

                                      {|RH5513:[Obsolete]|} void G()
                                      {
                                      } /* e
                                          f */ int y = 2;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M()
                                       {
                                           int x = 1; /* c
                                               d */ [CLSCompliant(false)]
                                           [Obsolete]
                                           void F() { }

                                           [Obsolete]
                                           void G()
                                           {
                                           } /* e
                                               f */ int y = 2;
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix stays offered behind a comment that starts a line of its own and on the line below a comment, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-020")]
    public async Task FixIsOfferedWhereALineBreakSeparatesTheCommentFromOneOfTheMembers(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _b;
                                  /** c
                                      d */ {|RH5513:[A]|} void N() { }

                                  int _d; /** g
                                      h */
                                  {|RH5513:[A]|} void O() { }
                              }

                              class AAttribute : System.Attribute;
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       int _b;
                                       /** c
                                           d */ [A]
                                       void N() { }

                                       int _d; /** g
                                           h */
                                       [A]
                                       void O() { }
                                   }

                                   class AAttribute : System.Attribute;
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class Example
                                {
                                    {|#0:[First]|} {|#1:[Second]|} internal void M() { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;

        const string fixedCode = """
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

        // The two attribute lists already share one line: under WellKnownFixAllProviders.BatchFixer both fixes
        // are computed against the same original document. The second list's own leading trivia is empty there
        // (the intervening whitespace belongs to the first list's close bracket's trailing trivia instead),
        // which used to make its derived indentation zero-width
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5513MethodAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
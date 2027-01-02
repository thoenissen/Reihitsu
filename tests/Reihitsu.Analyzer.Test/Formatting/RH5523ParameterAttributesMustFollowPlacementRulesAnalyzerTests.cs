using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5523ParameterAttributesMustFollowPlacementRulesAnalyzer"/> and <see cref="RH5523ParameterAttributesMustFollowPlacementRulesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5523ParameterAttributesMustFollowPlacementRulesAnalyzerTests : BatchCodeFixTestsBase<RH5523ParameterAttributesMustFollowPlacementRulesAnalyzer, RH5523ParameterAttributesMustFollowPlacementRulesCodeFixProvider>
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
    /// Verifies that policy violations are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5523-001")]
    [Requirement("RH5523-002")]
    [Requirement("RH5523-003")]
    [Requirement("SHARED-ATTR-010")]
    public async Task VerifyDiagnosticAndCodeFixForPolicyViolation()
    {
        const string testData = """
                                internal class Example
                                {
                                    internal void M({|#0:[First]|}
                                                    int value) { }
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
                                     internal void M([First] int value) { }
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
                     Diagnostics(RH5523ParameterAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that compliant code is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5523-001")]
    public async Task VerifyNoDiagnosticForCompliantCode()
    {
        const string testData = """
                                internal class Example
                                {
                                    internal void M([First] int value) { }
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
    /// Verifies that the code fix is offered for a list whose line comment keeps its <c>]</c> on the next line, joins the
    /// parameter onto the line of the list, and leaves the comment between the same two tokens, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5523-003")]
    [Requirement("SHARED-ATTR-029")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyCodeFixKeepsACommentBetweenTheListsBrackets(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M({|RH5523:[A // c
                                           ]|}
                                           int value)
                                    {
                                    }
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M([A // c
                                            ] int value)
                                     {
                                     }
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that no diagnostic is reported when a comment prevents the parameter from being joined to its
    /// attribute list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5523-001")]
    [Requirement("SHARED-ATTR-005")]
    public async Task VerifyNoDiagnosticWhenCommentBlocksJoin()
    {
        const string testData = """
                                internal class Example
                                {
                                    internal void M([First]
                                                    // Legacy callers pass null.
                                                    int value) { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that no diagnostic is reported when a trailing comment would absorb the joined parameter
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5523-001")]
    [Requirement("SHARED-ATTR-005")]
    public async Task VerifyNoDiagnosticWhenTrailingCommentBlocksJoin()
    {
        const string testData = """
                                internal class Example
                                {
                                    internal void M([First] // Keep this explanation.
                                                    int value) { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a stale diagnostic does not offer a code fix when a trailing comment blocks the join
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-005")]
    public async Task VerifyNoCodeFixWhenTrailingCommentBlocksJoin()
    {
        const string testData = """
                                internal class Example
                                {
                                    internal void M([First] // Keep this explanation.
                                                    int value) { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testData,
                                                   RH5523ParameterAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<AttributeListSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that no diagnostic is reported when a preprocessor directive prevents the parameter from being
    /// joined to its attribute list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5523-001")]
    [Requirement("SHARED-ATTR-005")]
    public async Task VerifyNoDiagnosticWhenDirectiveBlocksJoin()
    {
        const string testData = """
                                internal class Example
                                {
                                    internal void M([First]
                                #if FEATURE
                                #endif
                                                    int value) { }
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
    /// Verifies that a <c>property:</c> attribute on its own line before a positional record parameter is reported and joined onto the parameter's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5523-001")]
    [Requirement("RH5523-003")]
    [Requirement("SHARED-ATTR-003")]
    public async Task VerifyDiagnosticAndCodeFixForPropertyTargetedAttributeOnRecordParameter()
    {
        const string testData = """
                                internal sealed record Example({|#0:[property: First]|}
                                                               int Id);
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                sealed class ThirdAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal sealed record Example([property: First] int Id);
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 sealed class ThirdAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5523ParameterAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a <c>property:</c> attribute on a positional record parameter's line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5523-001")]
    [Requirement("SHARED-ATTR-003")]
    public async Task VerifyNoDiagnosticForPropertyTargetedAttributeOnRecordParameterLine()
    {
        const string testData = """
                                internal sealed record Example([property: First] int Id);
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                sealed class ThirdAttribute : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a <c>property:</c> attribute separated from its parameter by a line comment is not reported, because joining would move the parameter into the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-005")]
    public async Task VerifyNoDiagnosticForPropertyTargetedAttributeFollowedByLineComment()
    {
        const string testData = """
                                internal sealed record Example([property: First] // keep
                                                               int Id);
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                sealed class ThirdAttribute : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an attribute list of a primary constructor parameter is checked
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5523-001")]
    [Requirement("SHARED-ATTR-001")]
    public async Task VerifyDiagnosticAndCodeFixForPrimaryConstructorParameter()
    {
        const string testData = """
                                internal class Example({|#0:[First]|}
                                                       int value)
                                {
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example([First] int value)
                                 {
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5523ParameterAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an attribute list of a lambda parameter is checked
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5523-001")]
    [Requirement("SHARED-ATTR-001")]
    public async Task VerifyDiagnosticAndCodeFixForLambdaParameter()
    {
        const string testData = """
                                internal class Example
                                {
                                    internal void M()
                                    {
                                        System.Func<int, int> f = ({|#0:[First]|}
                                                                   int value) => value;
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
                                         System.Func<int, int> f = ([First] int value) => value;
                                     }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5523ParameterAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that only the property-targeted list of a record parameter that is separated from its parameter is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5523-001")]
    [Requirement("SHARED-ATTR-003")]
    [Requirement("SHARED-ATTR-004")]
    public async Task VerifyDiagnosticAndCodeFixForPropertyTargetedAttributeInMultiParameterRecord()
    {
        const string testData = """
                                internal sealed record Example({|#0:[property: First]|}
                                                               int Id, [property: First] int Code);
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 internal sealed record Example([property: First] int Id, [property: First] int Code);
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5523ParameterAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix replaces line breaks and blank lines between the lists and the parameter with single spaces
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5523-003")]
    [Requirement("SHARED-ATTR-010")]
    public async Task VerifyCodeFixJoinsListsSeparatedByBlankLine()
    {
        const string testData = """
                                internal class Example
                                {
                                    internal void M({|#0:[First]|}

                                                    {|#1:[Second]|}
                                                    int value) { }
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
                                     internal void M([First] [Second] int value) { }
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
                     Diagnostics(RH5523ParameterAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that no diagnostic is reported when disabled text lies between the attribute list and the parameter
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5523-001")]
    [Requirement("SHARED-ATTR-005")]
    public async Task VerifyNoDiagnosticWhenDisabledTextBlocksJoin()
    {
        const string testData = """
                                internal class Example
                                {
                                    internal void M([First]
                                    #if FEATURE
                                                    [Second]
                                    #endif
                                                    int value) { }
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
    /// Verifies the example of RH5523-001: a <c>param:</c> list attached to a node that is neither a parameter nor a type
    /// parameter is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5523-001")]
    public async Task VerifyNoDiagnosticForTheListsOfANodeThatIsNeitherAParameterNorATypeParameter()
    {
        const string testData = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    private int _v;

                                    [param: A]
                                    void M(int a)
                                    {
                                    }

                                    int P
                                    {
                                        get => _v;
                                        [param: A]
                                        set => _v = value;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the example of SHARED-ATTR-028: the lists of a parameter and a type parameter are reported, and none
    /// of a method's or a setter's
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-028")]
    public async Task VerifySharedExampleReportsOnlyTheListsOfAParameterAndATypeParameter()
    {
        const string testData = """
                                using System;

                                class A : Attribute;
                                class B : Attribute;

                                class C
                                {
                                    [param: A]
                                    [param: B]
                                    void M<[typevar: A] [typevar: B] T>({|RH5523:[param: A]|}
                                        int a, [param: A] [param: B] int b)
                                    {
                                    }

                                    [typevar: A]
                                    [typevar: B]
                                    void N<T>()
                                    {
                                    }

                                    int P
                                    {
                                        get;
                                        [param: A]
                                        [param: B]
                                        set;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that no <c>param:</c> or <c>typevar:</c> list is reported on a type, an interface, a delegate, an enum
    /// member, a constructor, a field, a method, a local function, an event and its accessors, an indexer and its setter,
    /// and a setter in an accessor list on the declaration's line and over several lines, whether the list shares its line
    /// with the token behind it or starts a line of its own, however many attributes it holds, and whether another list
    /// of the owner has the same specifier
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-028")]
    public async Task VerifyNoDiagnosticForParamAndTypevarListsOnEveryOtherOwner()
    {
        const string testData = """
                                using System;

                                class A : Attribute;
                                class B : Attribute;
                                class F : Attribute;

                                [typevar: A] [typevar: B] class D<T>;

                                [typevar: A, B]
                                [typevar: F]
                                interface I<T>;

                                [param: A, B]
                                [param: F]
                                delegate void E(int x);

                                enum G
                                {
                                    [param: A] [param: B] X,
                                    [param: A]
                                    Y
                                }

                                class C
                                {
                                    private int _v;

                                    [param: A] [param: B] C()
                                    {
                                    }

                                    [param: A]
                                    [param: B]
                                    private int _f;

                                    [typevar: A, B] [typevar: F] void M<T>()
                                    {
                                        [param: A]
                                        [param: B] void L()
                                        {
                                        }
                                    }

                                    [param: A] event Action Ev { [param: A] [param: B] add { } [param: A]
                                        remove { } }

                                    [param: A] int this[int i] { get => i; [param: A] [param: B] set { } }

                                    int P { get; [param: A] [param: B] set; }

                                    int Q
                                    {
                                        get => _v;
                                        [param: A]
                                        [param: B] set => _v = value;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a <c>param:</c> list on a type parameter and a <c>typevar:</c> list on a parameter are not exempted
    /// and keep the diagnostics they had: only the list marked here is reported by this rule
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-028")]
    public async Task VerifyCrossedSpecifierOnAParameterOrATypeParameterKeepsItsDiagnostic()
    {
        const string testData = """
                                using System;

                                class A : Attribute;
                                class B : Attribute;

                                class C<[param: A] [param: B] T>
                                {
                                    void M([typevar: A] [typevar: B] int a, [typevar: A]
                                        int b)
                                    {
                                    }

                                    void N<{|RH5523:[param: A]|}
                                        U>()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the SHARED-ATTR-029 example: the code fix is offered for a parameter's list whose line comment keeps its
    /// <c>]</c> on a later line; the fix joins the parameter onto the line of the <c>]</c>, and the comment stays between the
    /// same two tokens, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-029")]
    [Requirement("RH5523-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecificationExampleACommentBetweenTheBracketsDoesNotWithholdTheFix(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M({|RH5523:[B // c
                                           ]|}
                                           int b)
                                    {
                                    }
                                }

                                sealed class B : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M([B // c
                                            ] int b)
                                     {
                                     }
                                 }

                                 sealed class B : System.Attribute;
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the SHARED-ATTR-029 example: a block comment between the brackets of a parameter's list, on the line that the
    /// fix would join, withholds the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-ATTR-029")]
    [Requirement("SHARED-FIX-017")]
    public async Task SpecificationExampleACommentOnTheLineOfTheClosingBracketWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M({|RH5523:[A /* c */]|}
                                         int a)
                                  {
                                  }
                              }

                              sealed class A : System.Attribute;
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class Example
                                {
                                    internal void M({|#0:[First]|}
                                                    {|#1:[Second]|}
                                                    int value) { }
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
                                     internal void M([First] [Second] int value) { }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 """;

        // Two attribute lists on one parameter each sit on their own line: the first fix rewrites the gap up to
        // the second list's opening bracket, and the second fix rewrites the gap up to the parameter type, so
        // their fix spans abut
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5523ParameterAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
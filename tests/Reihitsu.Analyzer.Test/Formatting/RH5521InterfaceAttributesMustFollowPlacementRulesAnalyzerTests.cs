using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5521InterfaceAttributesMustFollowPlacementRulesAnalyzer"/> and <see cref="RH5521InterfaceAttributesMustFollowPlacementRulesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5521InterfaceAttributesMustFollowPlacementRulesAnalyzerTests : BatchCodeFixTestsBase<RH5521InterfaceAttributesMustFollowPlacementRulesAnalyzer, RH5521InterfaceAttributesMustFollowPlacementRulesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that policy violations are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5521-001")]
    [Requirement("RH5521-002")]
    [Requirement("RH5521-003")]
    public async Task VerifyDiagnosticAndCodeFixForPolicyViolation()
    {
        const string testData = """
                                {|#0:[First]|} internal interface IExample { }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 [First]
                                 internal interface IExample { }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5521InterfaceAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that compliant code is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5521-001")]
    public async Task VerifyNoDiagnosticForCompliantCode()
    {
        const string testData = """
                                [First]
                                internal interface IExample { }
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
    [Requirement("RH5521-003")]
    [Requirement("SHARED-ATTR-029")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyCodeFixKeepsACommentBetweenTheListsBrackets(string endOfLine)
    {
        const string testCode = """
                                {|RH5521:[A // c
                                ]|} interface I
                                {
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 [A // c
                                 ]
                                 interface I
                                 {
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the list of an interface declared with a semicolon is reported and moved when other code
    /// precedes it
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5521-001")]
    [Requirement("RH5521-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task InterfaceDeclaredWithSemicolonAfterOtherCodeIsReportedAndMoved(string endOfLine)
    {
        const string testCode = """
                                using System;

                                {|RH5521:[Obsolete]|} internal interface IMarker;
                                """;
        const string fixedCode = """
                                 using System;

                                 [Obsolete]
                                 internal interface IMarker;
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that the code fix is offered and moves the interface onto its own line when the interface that owns
    /// the list is missing its closing brace: the interface's own braces follow the list and do not enclose it
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5521-003")]
    [Requirement("SHARED-ATTR-008")]
    [Requirement("SHARED-ATTR-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixIsOfferedWhenTheInterfaceOwningTheListIsMissingItsClosingBrace(string endOfLine)
    {
        const string testCode = """
                                using System;

                                [Obsolete] internal interface IMarker
                                {
                                    void Run();
                                """;
        const string fixedCode = """
                                 using System;

                                 [Obsolete]
                                 internal interface IMarker
                                 {
                                     void Run();
                                 """;

        await VerifyCodeFixWhileABraceOfTheOwnDeclarationIsMissing(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that Fix All of the lists of two interfaces on one line gives the result of the single fixes one after another, in
    /// one iteration, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-ATTR-026")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllOfTheListsOfTwoInterfacesOnOneLineEqualsTheSingleFixesInOneIteration(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5521:[A]|} interface I1 { } {|RH5521:[A]|} interface I2 { }
                                }

                                class AAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A]
                                     interface I1 { }
                                     [A]
                                     interface I2 { }
                                 }

                                 class AAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the diagnostic is reported and no code fix is offered for the list of an interface when the namespace that
    /// encloses it is missing its closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5521-004")]
    [Requirement("SHARED-ATTR-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsClosingBrace(string endOfLine)
    {
        const string testCode = """
                                using System;

                                namespace N
                                {
                                    [Obsolete] internal interface I
                                    {
                                    }
                                """;

        await VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<NamespaceDeclarationSyntax>(ConvertEndOfLine(testCode, endOfLine),
                                                                                                 scope => scope.CloseBraceToken);
    }

    /// <summary>
    /// Verifies the example of SHARED-ATTR-028: a <c>param:</c> or <c>typevar:</c> list of every interface that shares its
    /// line with the declaration is reported, and that no other list is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5521-001")]
    [Requirement("SHARED-ATTR-028")]
    public async Task VerifyDiagnosticForParamAndTypevarListsOnTheDeclarationsOfTheRule()
    {
        await Verify(ParamAndTypevarAttributeListSources.MarkedFor(ParamAndTypevarAttributeListSources.Placement, "RH5521"));
    }

    /// <summary>
    /// Verifies the specification example: a list that shares its line only with the code in front of it is reported, behind a
    /// type
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5521-001")]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleListBehindCodeOnItsLineIsReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                } {|RH5521:[A]|}
                                interface I
                                {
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
    [Requirement("RH5521-003")]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleFixGivesAListBehindCodeALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                } {|RH5521:[A]|} interface I
                                {
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                 }
                                 [A]
                                 interface I
                                 {
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered where only a comment that spans several lines separates the changed member from another member,
    /// under LF and CRLF
    /// </summary>
    /// <param name="members">Members of the type, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("{|RH5521:[System.Obsolete]|} interface D { void N(); } /** c\n        d */ int _a;")]
    [DataRow("{|RH5521:[System.Obsolete]|} interface D\n    {\n    } /* c\n        d */ int _a;")]
    [DataRow("int _a; /** c\n        d */ {|RH5521:[System.Obsolete]|} interface D { void N(); }")]
    [DataRow("int _a; /* c\n        d */ [System.CLSCompliant(false)]\n    {|RH5521:[System.Obsolete]|} interface D { void N(); }")]
    [Requirement("SHARED-ATTR-026")]
    [Requirement("SHARED-FIX-020")]
    public async Task NoFixIsOfferedWhereOnlyACommentOnSeveralLinesSeparatesTheMemberFromAnotherOne(string members)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed($"class C\n{{\n    {members}\n}}");
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                {|#0:[First]|} {|#1:[Second]|} internal interface IExample { }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;

        const string fixedCode = """
                                 [First]
                                 [Second]
                                 internal interface IExample { }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 """;

        // Two interface attribute lists share one line: the first fix rewrites the gap up to the second list's
        // opening bracket, and the second fix rewrites the gap up to the interface keyword, so their fix spans abut
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5521InterfaceAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
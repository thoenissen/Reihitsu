using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5503ModuleAttributesMustFollowPlacementRulesAnalyzer"/> and <see cref="RH5503ModuleAttributesMustFollowPlacementRulesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5503ModuleAttributesMustFollowPlacementRulesAnalyzerTests : BatchCodeFixTestsBase<RH5503ModuleAttributesMustFollowPlacementRulesAnalyzer, RH5503ModuleAttributesMustFollowPlacementRulesCodeFixProvider>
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
    [Requirement("RH5503-001")]
    [Requirement("RH5503-002")]
    [Requirement("RH5503-003")]
    public async Task VerifyDiagnosticAndCodeFixForPolicyViolation()
    {
        const string testData = """
                                {|#0:[module: First]|} internal class Example { }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 [module: First]
                                 internal class Example { }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5503ModuleAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix does not insert a blank line when the declaration that follows has a non-empty body
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5503-003")]
    [Requirement("SHARED-ATTR-008")]
    public async Task VerifyCodeFixDoesNotInsertBlankLineWhenDeclarationHasBody()
    {
        const string testData = """
                                {|#0:[module: First]|} internal class Example
                                {
                                    private void Run()
                                    {
                                    }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 [module: First]
                                 internal class Example
                                 {
                                     private void Run()
                                     {
                                     }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5503ModuleAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that compliant code is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5503-001")]
    public async Task VerifyNoDiagnosticForCompliantCode()
    {
        const string testData = """
                                [module: First]
                                internal class Example { }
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
    [Requirement("RH5503-003")]
    [Requirement("SHARED-ATTR-029")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyCodeFixKeepsACommentBetweenTheListsBrackets(string endOfLine)
    {
        const string testCode = """
                                {|RH5503:[module: A // c
                                ]|} class C
                                {
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 [module: A // c
                                 ]
                                 class C
                                 {
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that an explicit module specifier on an accessor of a single-line property is not reported, because the formatter keeps the list inline
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5503-001")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyNoDiagnosticForModuleSpecifierOnSingleLinePropertyAccessor()
    {
        const string testData = """
                                internal class Example
                                {
                                    public int Value { [module: First] get; set; }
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
    /// Verifies that a list on the line of a using directive is reported although a line break follows it, and that the fix starts it on
    /// its own line
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5503-001")]
    [Requirement("RH5503-003")]
    [Requirement("SHARED-ATTR-031")]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task ListBehindUsingDirectiveIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                using System; {|RH5503:[module: CLSCompliant(true)]|}
                                class C
                                {
                                }
                                """;
        const string fixedCode = """
                                 using System;
                                 [module: CLSCompliant(true)]
                                 class C
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a list with a using directive in front of it and code behind it on its line gets one diagnostic, and that one
    /// application of the fix breaks the line on both sides
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5503-003")]
    [Requirement("SHARED-ATTR-007")]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task ListBetweenUsingDirectiveAndCodeGetsBothLineBreaksInOneApplication(string endOfLine)
    {
        const string testCode = """
                                using System; {|RH5503:[module: CLSCompliant(true)]|} class C
                                {
                                }
                                """;
        const string fixedCode = """
                                 using System;
                                 [module: CLSCompliant(true)]
                                 class C
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a module list behind an assembly list is reported for the code behind it, and that its fix leaves the gaps in front of
    /// it to RH5501
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task ModuleListBehindAnAssemblyListIsFixedOnlyBehindIt(string endOfLine)
    {
        const string testCode = """
                                using System; [assembly: CLSCompliant(true)] {|RH5503:[module: CLSCompliant(true)]|} class C
                                {
                                }
                                """;
        const string fixedCode = """
                                 using System; [assembly: CLSCompliant(true)] [module: CLSCompliant(true)]
                                 class C
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a module list is not reported for the assembly list in front of it on its line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    public async Task NoDiagnosticForAListBehindAnotherList()
    {
        const string testCode = """
                                using System;
                                [assembly: CLSCompliant(true)] [module: CLSCompliant(true)]
                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a module list is not reported for the comment and the assembly list in front of it on its line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    public async Task NoDiagnosticForAListBehindACommentAndAnotherList()
    {
        const string testCode = """
                                [assembly: System.CLSCompliant(true)] /* c */ [module: System.CLSCompliant(true)]
                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                {|#0:[module: First]|} {|#1:[module: Second]|} internal class Example { }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;

        const string fixedCode = """
                                 [module: First]
                                 [module: Second]
                                 internal class Example { }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 """;

        // Two module attribute lists share one line: the first fix rewrites the gap up to the second list's
        // opening bracket, and the second fix rewrites the gap up to the class keyword, so their fix spans abut
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5503ModuleAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
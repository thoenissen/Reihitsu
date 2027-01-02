using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5507StructAttributesMustFollowPlacementRulesAnalyzer"/> and <see cref="RH5507StructAttributesMustFollowPlacementRulesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5507StructAttributesMustFollowPlacementRulesAnalyzerTests : BatchCodeFixTestsBase<RH5507StructAttributesMustFollowPlacementRulesAnalyzer, RH5507StructAttributesMustFollowPlacementRulesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that policy violations are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5507-001")]
    [Requirement("RH5507-002")]
    [Requirement("RH5507-003")]
    public async Task VerifyDiagnosticAndCodeFixForPolicyViolation()
    {
        const string testData = """
                                {|#0:[First]|} internal struct Example { }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 [First]
                                 internal struct Example { }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5507StructAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that compliant code is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5507-001")]
    public async Task VerifyNoDiagnosticForCompliantCode()
    {
        const string testData = """
                                [First]
                                internal struct Example { }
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
    [Requirement("RH5507-003")]
    [Requirement("SHARED-ATTR-029")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyCodeFixKeepsACommentBetweenTheListsBrackets(string endOfLine)
    {
        const string testCode = """
                                {|RH5507:[A // c
                                ]|} struct S
                                {
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 [A // c
                                 ]
                                 struct S
                                 {
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that an attribute list of a record struct is checked as a struct attribute list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5507-001")]
    [Requirement("SHARED-ATTR-001")]
    public async Task VerifyDiagnosticAndCodeFixForRecordStruct()
    {
        const string testData = """
                                {|#0:[First]|} internal record struct Example;
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 [First]
                                 internal record struct Example;
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5507StructAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the union example of RH5507-001: an attribute list of a union that shares its line with the union is
    /// reported, and the fix moves the union onto the next line
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5507-001")]
    [Requirement("RH5507-002")]
    [Requirement("RH5507-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task UnionAttributeListOnDeclarationLineIsReportedAndMoved(string endOfLine)
    {
        const string testCode = """
                                using System;

                                {|RH5507:[Serializable]|} union U(int, string);

                                [Serializable]
                                union V(int, string);

                                public class C
                                {
                                    {|RH5507:[type: Serializable]|} union N(int, string);
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 [Serializable]
                                 union U(int, string);

                                 [Serializable]
                                 union V(int, string);

                                 public class C
                                 {
                                     [type: Serializable]
                                     union N(int, string);
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies the struct example of RH5507-001 with the fix of RH5507-003: the list of a struct and the list of a
    /// record struct declared with a semicolon behind it are reported and moved, and the list on its own line is not
    /// reported
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5507-001")]
    [Requirement("RH5507-002")]
    [Requirement("RH5507-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task StructSpecificationExampleIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                {|RH5507:[A]|} struct S
                                {
                                }

                                {|RH5507:[A]|} record struct R;

                                [A]
                                struct T
                                {
                                }

                                sealed class AAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedCode = """
                                 [A]
                                 struct S
                                 {
                                 }

                                 [A]
                                 record struct R;

                                 [A]
                                 struct T
                                 {
                                 }

                                 sealed class AAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that the list of a struct declared with a semicolon is reported and moved when other code precedes it
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5507-001")]
    [Requirement("RH5507-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task StructDeclaredWithSemicolonAfterOtherCodeIsReportedAndMoved(string endOfLine)
    {
        const string testCode = """
                                using System;

                                {|RH5507:[Serializable]|} internal struct Empty;
                                """;
        const string fixedCode = """
                                 using System;

                                 [Serializable]
                                 internal struct Empty;
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that the code fix is offered and moves the struct onto its own line when the struct that owns the list
    /// is missing its closing brace: the struct's own braces follow the list and do not enclose it
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5507-003")]
    [Requirement("SHARED-ATTR-008")]
    [Requirement("SHARED-ATTR-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixIsOfferedWhenTheStructOwningTheListIsMissingItsClosingBrace(string endOfLine)
    {
        const string testCode = """
                                using System;

                                [Serializable] internal struct S
                                {
                                    internal int Value;
                                """;
        const string fixedCode = """
                                 using System;

                                 [Serializable]
                                 internal struct S
                                 {
                                     internal int Value;
                                 """;

        await VerifyCodeFixWhileABraceOfTheOwnDeclarationIsMissing(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that Fix All of the lists of two structs on one line gives the result of the single fixes one after another, in
    /// one iteration, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-ATTR-026")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllOfTheListsOfTwoStructsOnOneLineEqualsTheSingleFixesInOneIteration(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5507:[A]|} struct D { } {|RH5507:[A]|} struct E { }
                                }

                                class AAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A]
                                     struct D { }
                                     [A]
                                     struct E { }
                                 }

                                 class AAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the diagnostic is reported and no code fix is offered for the list of a struct when the namespace that
    /// encloses it is missing its closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5507-004")]
    [Requirement("SHARED-ATTR-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsClosingBrace(string endOfLine)
    {
        const string testCode = """
                                using System;

                                namespace N
                                {
                                    [Serializable] internal struct S
                                    {
                                    }
                                """;

        await VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<NamespaceDeclarationSyntax>(ConvertEndOfLine(testCode, endOfLine),
                                                                                                 scope => scope.CloseBraceToken);
    }

    /// <summary>
    /// Verifies the example of SHARED-ATTR-028: a <c>param:</c> or <c>typevar:</c> list of every struct, record struct, and
    /// union that shares its line with the declaration is reported, and that no other list is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5507-001")]
    [Requirement("SHARED-ATTR-028")]
    public async Task VerifyDiagnosticForParamAndTypevarListsOnTheDeclarationsOfTheRule()
    {
        await Verify(ParamAndTypevarAttributeListSources.MarkedFor(ParamAndTypevarAttributeListSources.Placement, "RH5507"));
    }

    /// <summary>
    /// Verifies the specification example: a list that shares its line only with the code in front of it is reported, behind
    /// the head of a file-scoped namespace
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5507-001")]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleListBehindCodeOnItsLineIsReported(string endOfLine)
    {
        const string testCode = """
                                namespace N; {|RH5507:[A]|}
                                struct S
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
    [Requirement("RH5507-003")]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleFixGivesAListBehindCodeALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                namespace N; {|RH5507:[A]|} struct S
                                {
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 namespace N;
                                 [A]
                                 struct S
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
    [DataRow("{|RH5507:[System.Obsolete]|} struct D { int _x; } /** c\n        d */ int _a;")]
    [DataRow("{|RH5507:[System.Obsolete]|} struct D\n    {\n    } /* c\n        d */ int _a;")]
    [DataRow("int _a; /** c\n        d */ {|RH5507:[System.Obsolete]|} struct D { int _x; }")]
    [DataRow("int _a; /* c\n        d */ [System.CLSCompliant(false)]\n    {|RH5507:[System.Obsolete]|} struct D { int _x; }")]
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
                                {|#0:[First]|} {|#1:[Second]|} internal struct Example { }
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
                                 internal struct Example { }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 """;

        // Two struct attribute lists share one line: the first fix rewrites the gap up to the second list's
        // opening bracket, and the second fix rewrites the gap up to the struct keyword, so their fix spans abut
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5507StructAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
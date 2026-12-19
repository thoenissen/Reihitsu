using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5505ClassAttributesMustFollowPlacementRulesAnalyzer"/> and <see cref="RH5505ClassAttributesMustFollowPlacementRulesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5505ClassAttributesMustFollowPlacementRulesAnalyzerTests : BatchCodeFixTestsBase<RH5505ClassAttributesMustFollowPlacementRulesAnalyzer, RH5505ClassAttributesMustFollowPlacementRulesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that policy violations are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-001")]
    [Requirement("RH5505-002")]
    [Requirement("RH5505-003")]
    public async Task VerifyDiagnosticAndCodeFixForPolicyViolation()
    {
        const string testData = """
                                {|#0:[First]|} internal class Example { }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 [First]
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
                     Diagnostics(RH5505ClassAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that compliant code is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-001")]
    public async Task VerifyNoDiagnosticForCompliantCode()
    {
        const string testData = """
                                [First]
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
    /// Verifies that commented violations are still reported without offering an unsafe code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-004")]
    [Requirement("SHARED-ATTR-011")]
    public async Task VerifyDiagnosticWithoutCodeFixWhenCommentsArePresent()
    {
        const string testData = """
                                {|#0:[First /* keep */]|} internal class Example { }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;
        const string codeFixData = """
                                   [First /* keep */] internal class Example { }
                                   sealed class FirstAttribute : System.Attribute
                                   {
                                   }
                                   sealed class SecondAttribute : System.Attribute
                                   {
                                   }
                                   """;

        await Verify(testData,
                     Diagnostics(RH5505ClassAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5505ClassAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<AttributeListSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that the inserted line break matches the document's detected CRLF end-of-line sequence instead of
    /// <see cref="System.Environment.NewLine"/>, so the fix does not introduce mixed line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-003")]
    [Requirement("SHARED-ATTR-008")]
    public async Task VerifyInsertedLineBreakUsesDetectedCarriageReturnLineFeedEndOfLine()
    {
        const string testData = """
                                [First] internal class Example
                                {
                                }

                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;

        var fixedSource = await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(testData));

        Assert.DoesNotContain("\n", fixedSource.Replace("\r\n", string.Empty));
    }

    /// <summary>
    /// Verifies that a comment between the closing bracket and the member keeps the fix from being offered. The
    /// fix rewrites the trailing trivia of the closing bracket and clears the leading trivia of the member token,
    /// so anything sitting in that gap would be deleted
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-005")]
    public async Task VerifyCommentBetweenAttributeListAndMemberIsNotOfferedACodeFix()
    {
        const string codeFixData = """
                                   [First] /* keep me */ internal class Example { }
                                   sealed class FirstAttribute : System.Attribute
                                   {
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5505ClassAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<AttributeListSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that a comment between the closing bracket and the member keeps the diagnostic from being reported.
    /// The fix refuses that gap under either placement, so reporting here would leave a diagnostic nobody can clear
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-001")]
    [Requirement("SHARED-ATTR-005")]
    public async Task VerifyNoDiagnosticWhenCommentSitsBetweenAttributeListAndMember()
    {
        const string testData = """
                                [First] /* keep me */ internal class Example { }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an attribute list of a record is checked as a class attribute list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-001")]
    [Requirement("SHARED-ATTR-001")]
    public async Task VerifyDiagnosticAndCodeFixForRecordDeclaration()
    {
        const string testData = """
                                {|#0:[First]|} internal record Example;
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 [First]
                                 internal record Example;
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5505ClassAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an attribute list of a record class is checked as a class attribute list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-001")]
    [Requirement("SHARED-ATTR-001")]
    public async Task VerifyDiagnosticAndCodeFixForRecordClassDeclaration()
    {
        const string testData = """
                                {|#0:[First]|} internal record class Example;
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 [First]
                                 internal record class Example;
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5505ClassAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an attribute list with the type specifier resolves to the class target
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-001")]
    [Requirement("SHARED-ATTR-001")]
    public async Task VerifyDiagnosticAndCodeFixForTypeSpecifier()
    {
        const string testData = """
                                {|#0:[type: First]|} internal class Example { }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 [type: First]
                                 internal class Example { }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5505ClassAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an attribute list of a record struct is left to the struct rule
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-001")]
    [Requirement("SHARED-ATTR-001")]
    public async Task VerifyNoDiagnosticForRecordStruct()
    {
        const string testData = """
                                [First] internal record struct Example;
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the code fix indents the class by one level inside a block-scoped namespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-003")]
    [Requirement("SHARED-ATTR-008")]
    public async Task VerifyCodeFixIndentsInsideBlockScopedNamespace()
    {
        const string testData = """
                                namespace Sample
                                {
                                    {|#0:[First]|} internal class Example { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 namespace Sample
                                 {
                                     [First]
                                     internal class Example { }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5505ClassAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix does not indent the class inside a file-scoped namespace, which has no braces
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-003")]
    [Requirement("SHARED-ATTR-008")]
    public async Task VerifyCodeFixDoesNotIndentInsideFileScopedNamespace()
    {
        const string testData = """
                                namespace Sample;

                                {|#0:[First]|} internal class Example { }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 namespace Sample;

                                 [First]
                                 internal class Example { }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5505ClassAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a violation with a preprocessor directive inside the attribute list is still reported without offering a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-004")]
    [Requirement("SHARED-ATTR-011")]
    public async Task VerifyDiagnosticWithoutCodeFixWhenDirectiveIsInsideAttributeList()
    {
        const string testData = """
                                {|#0:[First
                                #if FEATURE
                                , Second
                                #endif
                                ]|} internal class Example { }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;
        const string codeFixData = """
                                   [First
                                   #if FEATURE
                                   , Second
                                   #endif
                                   ] internal class Example { }
                                   sealed class FirstAttribute : System.Attribute
                                   {
                                   }
                                   sealed class SecondAttribute : System.Attribute
                                   {
                                   }
                                   """;

        await Verify(testData,
                     Diagnostics(RH5505ClassAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5505ClassAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<AttributeListSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies the example of RH5505-001 with the fix of RH5505-003: the list of a class and the list of a record
    /// declared with a semicolon behind it are reported and moved, and the lists on their own lines are not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-001")]
    [Requirement("RH5505-002")]
    [Requirement("RH5505-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecificationExampleIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                {|RH5505:[A]|} class C
                                {
                                }

                                {|RH5505:[A]|} record R;

                                [A]
                                [B]
                                record class Q;

                                sealed class AAttribute : System.Attribute
                                {
                                }

                                sealed class BAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedCode = """
                                 [A]
                                 class C
                                 {
                                 }

                                 [A]
                                 record R;

                                 [A]
                                 [B]
                                 record class Q;

                                 sealed class AAttribute : System.Attribute
                                 {
                                 }

                                 sealed class BAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that the list of a class declared with a semicolon is reported and moved when other code precedes it
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-001")]
    [Requirement("RH5505-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task ClassDeclaredWithSemicolonAfterOtherCodeIsReportedAndMoved(string endOfLine)
    {
        const string testCode = """
                                using System;

                                {|RH5505:[Serializable]|} internal class Plain;
                                """;
        const string fixedCode = """
                                 using System;

                                 [Serializable]
                                 internal class Plain;
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that the code fix is offered and moves the class onto its own line when the class that owns the list
    /// is missing its closing brace: the class's own braces follow the list and do not enclose it, so no enclosing
    /// brace is missing
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-003")]
    [Requirement("SHARED-ATTR-008")]
    [Requirement("SHARED-ATTR-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixIsOfferedWhenTheClassOwningTheListIsMissingItsClosingBrace(string endOfLine)
    {
        const string testCode = """
                                using System;

                                [Serializable] internal class C
                                {
                                    internal int Value;
                                """;
        const string fixedCode = """
                                 using System;

                                 [Serializable]
                                 internal class C
                                 {
                                     internal int Value;
                                 """;

        await VerifyCodeFixWhileABraceOfTheOwnDeclarationIsMissing(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that the code fix is offered and moves the class onto its own line when the class that owns the list
    /// is missing its opening brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-003")]
    [Requirement("SHARED-ATTR-008")]
    [Requirement("SHARED-ATTR-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixIsOfferedWhenTheClassOwningTheListIsMissingItsOpeningBrace(string endOfLine)
    {
        const string testCode = """
                                using System;

                                [Serializable] internal class C
                                    internal int Value;
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 [Serializable]
                                 internal class C
                                     internal int Value;
                                 }
                                 """;

        await VerifyCodeFixWhileABraceOfTheOwnDeclarationIsMissing(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that the code fix is offered and moves the record onto its own line when the record that owns the list
    /// is missing its closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-003")]
    [Requirement("SHARED-ATTR-008")]
    [Requirement("SHARED-ATTR-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixIsOfferedWhenTheRecordOwningTheListIsMissingItsClosingBrace(string endOfLine)
    {
        const string testCode = """
                                using System;

                                [Serializable] internal record R
                                {
                                    internal int Value { get; init; }
                                """;
        const string fixedCode = """
                                 using System;

                                 [Serializable]
                                 internal record R
                                 {
                                     internal int Value { get; init; }
                                 """;

        await VerifyCodeFixWhileABraceOfTheOwnDeclarationIsMissing(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that the diagnostic is reported and no code fix is offered when the block-scoped namespace that
    /// encloses the class is missing its closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-004")]
    [Requirement("SHARED-ATTR-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsClosingBrace(string endOfLine)
    {
        const string testCode = """
                                using System;

                                namespace N
                                {
                                    [Serializable] internal class C
                                    {
                                    }
                                """;

        await VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<NamespaceDeclarationSyntax>(ConvertEndOfLine(testCode, endOfLine), scope => scope.CloseBraceToken);
    }

    /// <summary>
    /// Verifies that the diagnostic is reported and no code fix is offered when the block-scoped namespace that
    /// encloses the class is missing its opening brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-004")]
    [Requirement("SHARED-ATTR-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsOpeningBrace(string endOfLine)
    {
        const string testCode = """
                                using System;

                                namespace N
                                    [Serializable] internal class C
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<NamespaceDeclarationSyntax>(ConvertEndOfLine(testCode, endOfLine), scope => scope.OpenBraceToken);
    }

    /// <summary>
    /// Verifies that the diagnostic is reported and no code fix is offered when the block-scoped namespace that
    /// encloses the class is missing its opening brace and the attribute list starts at column 0 of the next line, so
    /// the list begins exactly where the parser placed the missing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-004")]
    [Requirement("SHARED-ATTR-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsOpeningBraceAndTheListStartsTheNextLine(string endOfLine)
    {
        const string testCode = """
                                using System;

                                namespace N
                                [Serializable] internal class C
                                {
                                }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<NamespaceDeclarationSyntax>(ConvertEndOfLine(testCode, endOfLine), scope => scope.OpenBraceToken);
    }

    /// <summary>
    /// Verifies that the diagnostic is reported and no code fix is offered when the block-scoped namespace that
    /// encloses the class is missing its opening brace and the attribute list stands on the namespace's line
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-004")]
    [Requirement("SHARED-ATTR-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsOpeningBraceAndTheListStandsOnTheNamespacesLine(string endOfLine)
    {
        const string testCode = """
                                using System;

                                namespace N [Serializable] internal class C
                                {
                                }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<NamespaceDeclarationSyntax>(ConvertEndOfLine(testCode, endOfLine), scope => scope.OpenBraceToken);
    }

    /// <summary>
    /// Verifies that the diagnostic is reported and no code fix is offered when the block-scoped namespace that
    /// encloses the class is missing its opening brace, the namespace's line ends in a comment, and the attribute list
    /// starts at column 0 of the next line
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-004")]
    [Requirement("SHARED-ATTR-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsOpeningBraceAndItsLineEndsInAComment(string endOfLine)
    {
        const string testCode = """
                                using System;

                                namespace N // c
                                [Serializable] internal class C
                                {
                                }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<NamespaceDeclarationSyntax>(ConvertEndOfLine(testCode, endOfLine), scope => scope.OpenBraceToken);
    }

    /// <summary>
    /// Verifies that the diagnostic is reported and no code fix is offered when the block-scoped namespace that
    /// encloses the class is missing its opening brace and the attribute list follows an inline comment on the
    /// namespace's line
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-004")]
    [Requirement("SHARED-ATTR-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsOpeningBraceAndAnInlineCommentPrecedesTheList(string endOfLine)
    {
        const string testCode = """
                                using System;

                                namespace N /* c */ [Serializable] internal class C
                                {
                                }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<NamespaceDeclarationSyntax>(ConvertEndOfLine(testCode, endOfLine), scope => scope.OpenBraceToken);
    }

    /// <summary>
    /// Verifies that for a record declared with a semicolon inside a class whose opening brace is not indented at its
    /// depth, the diagnostic is reported and no code fix is offered: the record has no braces, so the innermost
    /// enclosing brace is the class's
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5505-004")]
    [Requirement("SHARED-ATTR-021")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task NoFixIsOfferedForASemicolonRecordWhenTheEnclosingBraceIsOffItsDepthColumn(string endOfLine)
    {
        const string testCode = """
                                using System;

                                internal class Outer
                                  {
                                    {|RH5505:[Serializable]|} internal record Inner(int X);
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that Fix All of the lists of two classes on one line gives the result of the single fixes one after another, in
    /// one iteration, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-ATTR-026")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllOfTheListsOfTwoClassesOnOneLineEqualsTheSingleFixesInOneIteration(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    {|RH5505:[A]|} class D { } {|RH5505:[A]|} class E { }
                                }

                                class AAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     [A]
                                     class D { }
                                     [A]
                                     class E { }
                                 }

                                 class AAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the rule of the owner's own target reports no <c>param:</c> or <c>typevar:</c> list on a type, a
    /// delegate, a member, an enum member, a local function, or an accessor, wherever the list stands, however many
    /// attributes it holds, and whether another list of the owner has the same specifier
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

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                {|#0:[First]|} {|#1:[Second]|} internal class Example { }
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
                                 internal class Example { }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 """;

        // Two class attribute lists share one line: the first fix rewrites the gap up to the second list's
        // opening bracket, and the second fix rewrites the gap up to the class keyword, so their fix spans abut
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5505ClassAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
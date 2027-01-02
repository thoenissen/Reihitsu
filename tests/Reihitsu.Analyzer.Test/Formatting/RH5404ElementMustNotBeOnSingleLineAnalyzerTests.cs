using System;
using System.Linq;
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
/// Test methods for <see cref="RH5404ElementMustNotBeOnSingleLineAnalyzer"/> and <see cref="RH5404ElementMustNotBeOnSingleLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5404ElementMustNotBeOnSingleLineAnalyzerTests : BatchCodeFixTestsBase<RH5404ElementMustNotBeOnSingleLineAnalyzer, RH5404ElementMustNotBeOnSingleLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    public async Task VerifyNoDiagnosticsWhenCodeIsClean()
    {
        const string testData = """
                                internal class TestClass
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the issue is detected and fixed, and that the member keeps its code, its one-line body included
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    [Requirement("RH5404-002")]
    [Requirement("RH5404-003")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class {|#0:TestClass|} { public void Foo() { } }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     public void Foo() { }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that fixing a single-line type with several members places every member on its own line, where each member
    /// keeps its code, its one-line body included
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    [Requirement("RH5404-002")]
    [Requirement("RH5404-003")]
    public async Task VerifyFixPlacesEveryMemberOnItsOwnLine()
    {
        const string testData = """
                                internal class {|#0:TestClass|} { public void Foo() { } public void Bar() { } }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     public void Foo() { }
                                     public void Bar() { }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that fixing an empty single-line type converges to the canonical semicolon declaration in one pass
    /// instead of producing a braced body that would be re-flagged by the empty-type semicolon rules
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    [Requirement("RH5404-003")]
    public async Task VerifyEmptyTypeConvergesToSemicolonDeclaration()
    {
        const string testData = """
                                internal class {|#0:TestClass|} { }

                                """;
        const string fixedData = """
                                 internal class TestClass;

                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that fixing a single-line class that holds an empty class followed by a semicolon keeps the nested class as
    /// written, with its semicolon, and writes the document's line break, which the file-scoped namespace in front of the class
    /// carries. The nested class is reported as well, since a semicolon behind its braces does not change the report, and fixing
    /// every diagnostic gives it the semicolon declaration the formatter writes, with one semicolon
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-006")]
    [Requirement("SHARED-FIX-013")]
    public async Task VerifyNestedEmptyTypeFollowedByASemicolonConvergesToSemicolonDeclaration(string endOfLine)
    {
        const string testData = """
                                namespace N;

                                class {|RH5404:H|} { class {|RH5404:I|} { }; }
                                """;
        const string fixedByOuterData = """
                                        namespace N;

                                        class H
                                        {
                                            class {|RH5404:I|} { };
                                        }
                                        """;
        const string fixedData = """
                                 namespace N;

                                 class H
                                 {
                                     class I;
                                 }
                                 """;

        var fixedByOuter = await TryApplyCodeFixAtAsync(RemoveMarkup(ConvertEndOfLine(testData, endOfLine)),
                                                        RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId,
                                                        root => GetTypeNameLocation(root, "H"));

        Assert.AreEqual(RemoveMarkup(ConvertEndOfLine(fixedByOuterData, endOfLine)), fixedByOuter);

        await Verify(ConvertEndOfLine(fixedByOuterData, endOfLine));
        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the inserted line breaks match the document's detected CRLF end-of-line sequence instead of
    /// <see cref="System.Environment.NewLine"/>, so the fix does not introduce mixed line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyInsertedLineBreaksUseDetectedCarriageReturnLineFeedEndOfLine()
    {
        const string testData = """
                                internal class Other
                                {
                                }

                                internal class TestClass { }
                                """;

        var fixedSource = await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(testData));

        Assert.DoesNotContain("\n", fixedSource.Replace("\r\n", string.Empty));
    }

    /// <summary>
    /// Verifies that record structs without braces do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    public async Task VerifyPrimaryConstructorRecordStructDoesNotProduceDiagnostics()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal readonly record struct DiffHunk(int OriginalStart, int OriginalCount, int FormattedStart, int FormattedCount, List<int> Operations);
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an interface declaration using the semicolon-body syntax does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    public async Task VerifyInterfaceSemicolonBodyDoesNotProduceDiagnostics()
    {
        const string testData = """
                                internal interface IBase
                                {
                                }

                                internal interface IMySpecialInterface : IBase;
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a class declaration using the semicolon-body syntax does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    public async Task VerifyClassSemicolonBodyDoesNotProduceDiagnostics()
    {
        const string testData = """
                                internal class BaseClass
                                {
                                }

                                internal class DerivedClass : BaseClass;
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a struct declaration using the semicolon-body syntax does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    public async Task VerifyStructSemicolonBodyDoesNotProduceDiagnostics()
    {
        const string testData = """
                                internal interface IBase
                                {
                                }

                                internal struct MyStruct : IBase;
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a record declaration using the semicolon-body syntax does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    public async Task VerifyRecordSemicolonBodyDoesNotProduceDiagnostics()
    {
        const string testData = """
                                internal interface IBase
                                {
                                }

                                internal record MyRecord : IBase;
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a record struct declaration using the semicolon-body syntax does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    public async Task VerifyRecordStructSemicolonBodyDoesNotProduceDiagnostics()
    {
        const string testData = """
                                internal interface IBase
                                {
                                }

                                internal record struct MyRecordStruct : IBase;
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an attribute on its own line above a single-line type body is still flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    [Requirement("RH5404-003")]
    public async Task VerifyAttributeOnOwnLineWithSingleLineBodyIsFlagged()
    {
        const string testData = """
                                using System;

                                [Serializable]
                                internal class {|#0:TestClass|} { }

                                """;
        const string fixedData = """
                                 using System;

                                 [Serializable]
                                 internal class TestClass;

                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an attribute on its own line above a multi-line type body is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    public async Task VerifyAttributeOnOwnLineWithMultiLineBodyIsNotFlagged()
    {
        const string testData = """
                                using System;

                                [Serializable]
                                internal class TestClass
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a single-line enum declaration is flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    [Requirement("RH5404-002")]
    public async Task VerifySingleLineEnumIsFlagged()
    {
        const string testData = """
                                internal enum {|#0:TestEnum|} { First }
                                """;

        await Verify(testData, Diagnostics(RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a single-line extension block is reported on its <c>extension</c> keyword, and that the code fix lays it
    /// out with its braces and its member on lines of their own
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    [Requirement("RH5404-002")]
    [Requirement("RH5404-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySingleLineExtensionBlockIsFlaggedAndFixed(string endOfLine)
    {
        const string testData = """
                                internal static class Extensions
                                {
                                    {|RH5404:extension|}(int value) { public int Doubled => value * 2; }
                                }
                                """;
        const string fixedData = """
                                 internal static class Extensions
                                 {
                                     extension(int value)
                                     {
                                         public int Doubled => value * 2;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an empty single-line extension block is reported on its <c>extension</c> keyword, and that the code fix
    /// gives it its braces on two lines instead of a semicolon declaration
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    [Requirement("RH5404-002")]
    [Requirement("RH5404-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyEmptySingleLineExtensionBlockIsFixedToBracesOnTwoLines(string endOfLine)
    {
        const string testData = """
                                internal static class Extensions
                                {
                                    {|RH5404:extension|}(int value) { }
                                }
                                """;
        const string fixedData = """
                                 internal static class Extensions
                                 {
                                     extension(int value)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a single-line extension block whose closing brace is followed by a semicolon: it
    /// is reported on its keyword like the same block without the semicolon, and the fix lays it out and removes the semicolon
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySingleLineExtensionBlockFollowedByASemicolonIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                static class X
                                {
                                    {|RH5404:extension|}(int value) { public int Doubled => value * 2; };
                                }
                                """;
        const string fixedData = """
                                 static class X
                                 {
                                     extension(int value)
                                     {
                                         public int Doubled => value * 2;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a generic single-line extension block is reported on its <c>extension</c> keyword and laid out by the code
    /// fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-002")]
    [Requirement("RH5404-003")]
    public async Task VerifyGenericSingleLineExtensionBlockIsReportedOnItsKeywordAndFixed()
    {
        const string testData = """
                                internal static class Extensions
                                {
                                    {|RH5404:extension|}<T>(T[] values) { public int Count2 => values.Length * 2; }
                                }
                                """;
        const string fixedData = """
                                 internal static class Extensions
                                 {
                                     extension<T>(T[] values)
                                     {
                                         public int Count2 => values.Length * 2;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that a single-line extension block in a file whose first type is another declaration is reported on its own
    /// keyword, and that the code fix lays out only the block, so no other type of the file is changed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-002")]
    [Requirement("RH5404-003")]
    public async Task VerifySingleLineExtensionBlockBehindAnotherTypeIsReportedOnItsKeywordAndFixed()
    {
        const string testData = """
                                internal class A
                                {
                                }

                                internal static class X
                                {
                                    {|RH5404:extension|}(int value) { public int Doubled => value * 2; }
                                }
                                """;
        const string fixedData = """
                                 internal class A
                                 {
                                 }

                                 internal static class X
                                 {
                                     extension(int value)
                                     {
                                         public int Doubled => value * 2;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that a single-line extension block in a file that starts with a using directive is reported on its keyword and
    /// laid out by the code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-002")]
    [Requirement("RH5404-003")]
    public async Task VerifySingleLineExtensionBlockBehindAUsingDirectiveIsReportedOnItsKeywordAndFixed()
    {
        const string testData = """
                                using System;

                                internal static class X
                                {
                                    {|RH5404:extension|}(int value) { public int Doubled => Math.Abs(value) * 2; }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 internal static class X
                                 {
                                     extension(int value)
                                     {
                                         public int Doubled => Math.Abs(value) * 2;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies the requirement's example: in a type on one line holding an extension block on one line, the type is reported
    /// on its name and the block on its <c>extension</c> keyword; a fix is offered for each, and fixing them all lays out both,
    /// the empty block with its braces on two lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-002")]
    [Requirement("RH5404-003")]
    public async Task VerifySingleLineTypeHoldingASingleLineExtensionBlockAndTheBlockBothGetAFix()
    {
        const string testData = """
                                class {|RH5404:A|} { class {|RH5404:B|} { } }

                                static class {|RH5404:X|} { {|RH5404:extension|}(int value) { } }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     class B;
                                 }

                                 static class X
                                 {
                                     extension(int value)
                                     {
                                     }
                                 }
                                 """;
        const string source = """
                              class A { class B { } }

                              static class X { extension(int value) { } }
                              """;

        await Verify(testData, fixedData);

        var typeActions = await GetCodeFixActionsAsync(source,
                                                       RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId,
                                                       root => root.DescendantNodes()
                                                                   .OfType<ClassDeclarationSyntax>()
                                                                   .Single(declaration => declaration.Identifier.ValueText == "X")
                                                                   .Identifier
                                                                   .GetLocation());
        var blockActions = await GetCodeFixActionsAsync(source,
                                                        RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId,
                                                        root => root.DescendantNodes()
                                                                    .OfType<ExtensionBlockDeclarationSyntax>()
                                                                    .Single()
                                                                    .Keyword
                                                                    .GetLocation());

        Assert.IsNotEmpty(typeActions, "The fix of the type holding the extension block must be offered.");
        Assert.IsNotEmpty(blockActions, "The fix of the extension block must be offered.");
    }

    /// <summary>
    /// Verifies the RH5404-003 example of extension blocks, one with members and one empty: both are reported, and fixing them
    /// lays out the first with its members on their own lines and gives the empty one its braces on two lines
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfExtensionBlocksIsFixed(string endOfLine)
    {
        const string testData = """
                                static class X
                                {
                                    {|RH5404:extension|}(int value) { public int Doubled => value * 2; public int Tripled => value * 3; }

                                    {|RH5404:extension|}(long value) { }
                                }
                                """;
        const string fixedData = """
                                 static class X
                                 {
                                     extension(int value)
                                     {
                                         public int Doubled => value * 2;
                                         public int Tripled => value * 3;
                                     }

                                     extension(long value)
                                     {
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine), ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix of a type on one line that holds an extension block on one line, applied once, keeps the block
    /// inside the type as written, which stays reported. The source ends with a line break, so the line ending of the fix is
    /// the one FMT-PIPE-007 detects in the source rather than the platform's fallback
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    [Requirement("SHARED-FIX-013")]
    public async Task VerifyFixOfATypeKeepsTheExtensionBlockInsideIt(string endOfLine)
    {
        const string source = """
                              static class X { extension(int value) { public int Doubled => value * 2; public int Tripled => value * 3; } }
                              """;
        const string fixedData = """
                                 static class X
                                 {
                                     {|RH5404:extension|}(int value) { public int Doubled => value * 2; public int Tripled => value * 3; }
                                 }
                                 """;

        var fixedSource = await TryApplyCodeFixAtAsync(source + endOfLine,
                                                       RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId,
                                                       root => root.DescendantNodes()
                                                                   .OfType<ClassDeclarationSyntax>()
                                                                   .Single()
                                                                   .Identifier
                                                                   .GetLocation());

        Assert.AreEqual(RemoveMarkup(ConvertEndOfLine(fixedData, endOfLine)) + endOfLine, fixedSource);

        await Verify(ConvertEndOfLine(fixedData, endOfLine) + endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of an extension block whose header carries a block comment in front of the opening brace is
    /// offered, keeps the comment on the header line, and lays out the block, whose opening brace starts the next line, in one
    /// pass
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixOfAnExtensionBlockWithACommentInFrontOfItsOpeningBraceKeepsTheComment(string endOfLine)
    {
        const string testData = """
                                static class X
                                {
                                    {|RH5404:extension|}(int value) /* c */
                                    { public int D => value; }
                                }
                                """;
        const string fixedData = """
                                 static class X
                                 {
                                     extension(int value) /* c */
                                     {
                                         public int D => value;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a block comment inside an empty extension block on one line withholds the fix: a comment that RH5104
    /// reports stands on a line that the fix would change, so the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifyACommentInsideAnEmptyExtensionBlockWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              static class X
                              {
                                  {|RH5404:extension|}(long value) { /* c */ }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix of a one-line extension block on the header line of a class whose braces stand on different lines
    /// is offered and, applied once, leaves nothing for the rule to report on the block. The class is reported as well, since
    /// the block shares the line of its opening brace, and keeps that diagnostic until its own fix is applied
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixOfAnExtensionBlockOnTheHeaderLineOfItsClassConvergesInOnePass(string endOfLine)
    {
        const string testData = """
                                static class {|RH5404:X|} { {|RH5404:extension|}(int value) { public int D => value; }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));

        var fixedSource = await TryApplyCodeFixAtAsync(ConvertEndOfLine(RemoveMarkup(testData), endOfLine),
                                                       RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId,
                                                       root => root.DescendantNodes()
                                                                   .OfType<ExtensionBlockDeclarationSyntax>()
                                                                   .Single()
                                                                   .Keyword
                                                                   .GetLocation());

        Assert.IsNotNull(fixedSource, "The fix of the extension block must be offered.");
        Assert.AreNotEqual(ConvertEndOfLine(RemoveMarkup(testData), endOfLine), fixedSource, "The fix must change the document.");

        await Verify(fixedSource,
                     Diagnostic(RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId).WithSpan(1, 14, 1, 15).WithMessage(MessageFormat));
    }

    /// <summary>
    /// Verifies the requirement's example of reported and unreported declarations, the extension blocks included
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    public async Task VerifyTheRequirementExampleIsReported()
    {
        const string testData = """
                                class {|RH5404:A|} { int _x; }

                                struct {|RH5404:B|} { }

                                enum {|RH5404:E|} { One, Two }

                                class D;

                                record struct P(int X);

                                class F
                                {
                                }

                                static class X
                                {
                                    {|RH5404:extension|}(int value) { public int Doubled => value * 2; }

                                    extension(string text)
                                    {
                                        public int Length2 => text.Length * 2;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a multi-line extension block is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyMultiLineExtensionBlockIsNotFlagged()
    {
        const string testData = """
                                internal static class Extensions
                                {
                                    extension(int value)
                                    {
                                        public int Doubled => value * 2;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the set of declaration types reachable by the rule is still the one its registration was
    /// written against. The rule registers an explicit syntax-kind list, so a declaration type added by a future
    /// Roslyn version would silently fall out of scope; this test fails when that happens, and the registration in
    /// <see cref="RH5404ElementMustNotBeOnSingleLineAnalyzer"/> has to be revisited together with
    /// <c>documentation/rules/RH5404.md</c>.
    /// <para>
    /// This guards the declaration <em>types</em>. Individual syntax <em>kinds</em> are guarded by one positive
    /// test per registered kind, which is the check that fails if a kind is dropped from the registration - a
    /// distinction that matters because <see cref="RecordDeclarationSyntax"/> alone carries two kinds.
    /// </para>
    /// </summary>
    [TestMethod]
    public void VerifyBaseTypeDeclarationTypesAreFullyEnumerated()
    {
        var declarationTypes = typeof(BaseTypeDeclarationSyntax).Assembly
                                                                .GetTypes()
                                                                .Where(type => type.IsAbstract == false
                                                                               && typeof(BaseTypeDeclarationSyntax).IsAssignableFrom(type))
                                                                .Select(type => type.Name)
                                                                .OrderBy(name => name, StringComparer.Ordinal)
                                                                .ToArray();

        string[] expected = [
                                "ClassDeclarationSyntax",
                                "EnumDeclarationSyntax",
                                "ExtensionBlockDeclarationSyntax",
                                "InterfaceDeclarationSyntax",
                                "RecordDeclarationSyntax",
                                "StructDeclarationSyntax",
                                "UnionDeclarationSyntax"
                            ];

        Assert.AreSequenceEqual(expected,
                                declarationTypes,
                                $"Declaration types reachable by the rule changed: [{string.Join(", ", declarationTypes)}]");
    }

    /// <summary>
    /// Verifies that a single-line struct declaration is flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    [Requirement("RH5404-002")]
    public async Task VerifySingleLineStructIsFlagged()
    {
        const string testData = """
                                internal struct {|#0:TestStruct|} { private int _value; }
                                """;

        await Verify(testData, Diagnostics(RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a single-line interface declaration is flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    [Requirement("RH5404-002")]
    public async Task VerifySingleLineInterfaceIsFlagged()
    {
        const string testData = """
                                internal interface {|#0:ITestInterface|} { void Method(); }
                                """;

        await Verify(testData, Diagnostics(RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a single-line record declaration is flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    [Requirement("RH5404-002")]
    public async Task VerifySingleLineRecordIsFlagged()
    {
        const string testData = """
                                internal record {|#0:TestRecord|} { public int Value { get; init; } }
                                """;

        await Verify(testData, Diagnostics(RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a single-line record struct declaration is flagged. It carries its own syntax kind, so it is
    /// pinned separately from the record declaration above
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    [Requirement("RH5404-002")]
    public async Task VerifySingleLineRecordStructIsFlagged()
    {
        const string testData = """
                                internal record struct {|#0:TestRecordStruct|} { public int Value { get; init; } }
                                """;

        await Verify(testData, Diagnostics(RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a class, struct, or enum whose body is on one line is reported on its name, also when the body is
    /// empty, while declarations without a body and a body whose braces are on different lines are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    [Requirement("RH5404-002")]
    public async Task VerifyTypeBodyOnOneLineIsReportedOnName()
    {
        const string testCode = """
                                class {|RH5404:A|} { int _x; }

                                struct {|RH5404:B|} { }

                                enum {|RH5404:E|} { One, Two }

                                class D;

                                record struct P(int X);

                                class F
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a type nested in a one-line type body is reported on its own name, apart from its container
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-002")]
    public async Task VerifyNestedTypesAreReportedOnTheirOwnNames()
    {
        const string testCode = """
                                class {|RH5404:A|} { class {|RH5404:B|} { } }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the fix puts the braces on their own lines and every member of a class or interface on its own
    /// line, turns an empty struct into a semicolon declaration, puts every member of an enum on its own line, and keeps the
    /// braces of an empty enum
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    public async Task VerifyFixLaysOutTypeDeclarations()
    {
        const string testCode = """
                                class {|RH5404:A|} { int _x; }

                                struct {|RH5404:B|} { }

                                interface {|RH5404:I|} { void M(); }

                                enum {|RH5404:E|} { One, Two }

                                enum {|RH5404:F|} { }
                                """;
        const string fixedCode = """
                                 class A
                                 {
                                     int _x;
                                 }

                                 struct B;

                                 interface I
                                 {
                                     void M();
                                 }

                                 enum E
                                 {
                                     One,
                                     Two
                                 }

                                 enum F
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the fix puts the braces on their own lines and every member of a class or interface on its own
    /// line, turns an empty struct into a semicolon declaration, puts every member of an enum on its own line, and keeps the
    /// braces of an empty enum, with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    public async Task VerifyFixLaysOutTypeDeclarationsWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                class {|RH5404:A|} { int _x; }

                                struct {|RH5404:B|} { }

                                interface {|RH5404:I|} { void M(); }

                                enum {|RH5404:E|} { One, Two }

                                enum {|RH5404:F|} { }
                                """;
        const string fixedCode = """
                                 class A
                                 {
                                     int _x;
                                 }

                                 struct B;

                                 interface I
                                 {
                                     void M();
                                 }

                                 enum E
                                 {
                                     One,
                                     Two
                                 }

                                 enum F
                                 {
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testCode), NormalizeToCarriageReturnLineFeed(fixedCode));
    }

    /// <summary>
    /// Verifies that the fix, which lays out its result through the formatter, is not offered in a file with a syntax error,
    /// while the diagnostic is still reported, and that it is offered once the syntax error is gone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-011")]
    public async Task NoFixIsOfferedInAFileWithASyntaxError()
    {
        const string source = """
                              internal class Outer { internal class Inner { } }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    /// <summary>
    /// Verifies the spec example: no blank line is inserted above a comment that leads the declaration whose body the
    /// fix lays out, where formatting the document would insert one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5404-003")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifyFixInsertsNoBlankLineAboveCommentThatLeadsTheDeclaration(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class A
                                    {
                                        int _y;
                                    }
                                    // c
                                    class {|RH5404:B|} { int _x; }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class A
                                     {
                                         int _y;
                                     }
                                     // c
                                     class B
                                     {
                                         int _x;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a one-line documentation comment above the declaration whose body the fix lays out stays on one
    /// line, where formatting the document would spread it over three lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifyFixKeepsAOneLineDocumentationCommentAboveTheDeclaration(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    /// <summary>B</summary>
                                    class {|RH5404:B|} { int _x; }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     /// <summary>B</summary>
                                     class B
                                     {
                                         int _x;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a nested type whose body the fix lays out, and which shares its line with a member in front of it
    /// and a member behind it, starts on a line of its own, and that the member behind it starts on the next line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixGivesANestedTypeThatSharesItsLineWithOtherMembersALineOfItsOwn(string endOfLine)
    {
        const string testData = """
                                class A
                                {
                                    int _a; class {|RH5404:B|} { int _x; } int _b;
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     int _a;
                                     class B
                                     {
                                         int _x;
                                     }
                                     int _b;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a single-line union inside a single-line class is reported as well, and that the fix of the class lays out
    /// the union declared in it as a class: its braces and members start their own lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    [Requirement("RH5404-003")]
    public async Task VerifyFixLaysOutAUnionInsideTheFixedType()
    {
        const string testData = """
                                class {|#0:C|} { union {|#1:U|}(int, string) { public int X => 1; } }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     union U(int, string)
                                     {
                                         public int X => 1;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the union example of RH5404-001 and RH5404-003: a union whose braces share one line is reported on its
    /// name, and the fix lays out its body or, when the body is empty, writes the semicolon declaration
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    [Requirement("RH5404-002")]
    [Requirement("RH5404-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SingleLineUnionIsReportedAndLaidOut(string endOfLine)
    {
        const string testCode = """
                                union {|RH5404:U|}(int, string) { public int X => 1; }

                                union {|RH5404:V|}(int, string) { }
                                """;

        const string fixedCode = """
                                 union U(int, string)
                                 {
                                     public int X => 1;
                                 }

                                 union V(int, string);
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a union without a body and a union whose braces are on different lines are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    public async Task UnionWithoutBodyOrWithBracesOnDifferentLinesIsNotReported()
    {
        const string testCode = """
                                union V(int, string);

                                union W(int, string)
                                {
                                    public int X => 1;
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that a union nested in a class whose braces share one line is reported and laid out
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-001")]
    [Requirement("RH5404-003")]
    public async Task NestedSingleLineUnionIsReportedAndLaidOut()
    {
        const string testCode = """
                                public class C
                                {
                                    union {|RH5404:U|}(int, string) { public int X => 1; }
                                }
                                """;

        const string fixedCode = """
                                 public class C
                                 {
                                     union U(int, string)
                                     {
                                         public int X => 1;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the fix of a single-line union keeps the union's header, so its attribute list with two attributes stays
    /// one list on the header's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    public async Task FixOfSingleLineUnionKeepsItsAttributeListOnTheHeadersLine()
    {
        const string testCode = """
                                using System;

                                [Serializable, Obsolete] union {|RH5404:U|}(int, string) { public int X => 1; }
                                """;

        const string fixedCode = """
                                 using System;

                                 [Serializable, Obsolete] union U(int, string)
                                 {
                                     public int X => 1;
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that fixing a one-line class that holds a class with members and a semicolon behind its braces keeps the nested
    /// class as written, with its semicolon. The nested class is reported as well, and fixing every diagnostic lays it out and
    /// removes its semicolon
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-006")]
    [Requirement("SHARED-FIX-013")]
    public async Task VerifyFixKeepsTheSemicolonBehindANestedClassWithMembers(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class {|RH5404:H|} { class {|RH5404:I|} { int _x; }; }
                                }
                                """;
        const string fixedByOuterData = """
                                        namespace N
                                        {
                                            class H
                                            {
                                                class {|RH5404:I|} { int _x; };
                                            }
                                        }
                                        """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class H
                                     {
                                         class I
                                         {
                                             int _x;
                                         }
                                     }
                                 }
                                 """;

        var fixedByOuter = await TryApplyCodeFixAtAsync(RemoveMarkup(ConvertEndOfLine(testData, endOfLine)),
                                                        RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId,
                                                        root => GetTypeNameLocation(root, "H"));

        Assert.AreEqual(RemoveMarkup(ConvertEndOfLine(fixedByOuterData, endOfLine)), fixedByOuter);

        await Verify(ConvertEndOfLine(fixedByOuterData, endOfLine));
        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the first enum of the change doc's RH5404 example of enums that own a semicolon: fixing the one-line enum lays
    /// it out and removes its semicolon
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixRemovesTheSemicolonBehindAOneLineEnum(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    enum {|RH5404:E|} { A, B };
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     enum E
                                     {
                                         A,
                                         B
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of the other side of the condition: a comment behind an enum's semicolon does not
    /// withhold the fix, which lays the enum out, removes the semicolon, and leaves the comment behind the closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-004")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfCommentBehindTheSemicolonOfAnEnumIsFixed(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    enum {|RH5404:E|} { A, B };
                                    // note
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     enum E
                                     {
                                         A,
                                         B
                                     }
                                     // note
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's RH5404 example of enums that own a semicolon with Fix All: fixing both one-line enums of one
    /// document lays them out and removes each semicolon
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixAllRemovesTheSemicolonBehindOneLineEnums(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    enum {|RH5404:E|} { A, B };
                                }

                                class D
                                {
                                    enum {|RH5404:E|} { A, B };
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     enum E
                                     {
                                         A,
                                         B
                                     }
                                 }

                                 class D
                                 {
                                     enum E
                                     {
                                         A,
                                         B
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine), ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of a block comment between an enum's closing brace and its semicolon: the enum is
    /// reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-004")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfBlockCommentInFrontOfTheSemicolonOfAnEnumIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testData = """
                                namespace N;

                                enum {|RH5404:E|} { A, B } /* c */;
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of a comment on a line of its own between an enum's closing brace and its semicolon:
    /// the enum is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-004")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfOwnLineCommentInFrontOfTheSemicolonOfAnEnumIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    enum {|RH5404:E|} { A, B }
                                    // c
                                    ;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a directive between an enum's closing brace and its semicolon withholds the fix: the enum is reported, and
    /// no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-004")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyDirectiveInFrontOfTheSemicolonOfAnEnumIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    enum {|RH5404:E|} { A, B }
                                #if X
                                    int _x;
                                #endif
                                    ;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of a comment in front of the semicolon of a class nested inside the reported class,
    /// on the line of both classes, for both classes: a comment that RH5104 reports stands on a line that the fix would change,
    /// so the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-004")]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifySpecificationExampleOfCommentInFrontOfTheSemicolonOfANestedClassWithholdsBothFixes(string endOfLine)
    {
        const string source = """
                              class {|RH5404:H|} { class {|RH5404:I|} { int _x; } /* c */; }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that fixing a one-line enum whose semicolon stands on a line of its own removes that semicolon
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixRemovesTheSemicolonOnALineOfItsOwnBehindAnEnum(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    enum {|RH5404:E|} { A }
                                    ;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     enum E
                                     {
                                         A
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of braces that share their line with the body's code: the first member on the
    /// opening brace's line, the last member on the closing brace's line, an opening brace on a line of its own with a member
    /// behind it, enums on either side, and an extension block are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-005")]
    public async Task VerifySpecificationExampleOfBracesThatShareTheirLineWithTheBodyIsReported()
    {
        const string testData = """
                                class {|RH5404:J|} { int _y; int _z;
                                }

                                class {|RH5404:K|}
                                {
                                    int _y; }

                                class {|RH5404:L|}
                                { int _y;
                                }

                                enum {|RH5404:E|} { A, B
                                }

                                enum {|RH5404:F|}
                                {
                                    A, B }

                                static class X
                                {
                                    {|RH5404:extension|}(int value) { public int A => value;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example of the other side: members that share a line with each other, an opening brace on the
    /// header's line with nothing behind it, an end-of-line comment behind the opening brace, an empty body on two lines, and
    /// enum members that share a line between braces on lines of their own are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-005")]
    public async Task VerifySpecificationExampleOfBracesThatShareNoLineWithTheBodyIsNotReported()
    {
        const string testData = """
                                class M
                                {
                                    int _a; int _b;
                                }

                                class N {
                                    int _a;
                                }

                                class P { // c
                                    int _a;
                                }

                                class Q
                                {
                                }

                                enum G
                                {
                                    A, B
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example of the fix of bodies whose braces are on different lines: each declaration is laid
    /// out as a body written on one line is
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfBracesOnDifferentLinesIsFixed(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:J|} { int _y; int _z;
                                }

                                class {|RH5404:K|}
                                {
                                    int _y; }

                                enum {|RH5404:F|}
                                {
                                    A, B }
                                """;
        const string fixedData = """
                                 class J
                                 {
                                     int _y;
                                     int _z;
                                 }

                                 class K
                                 {
                                     int _y;
                                 }

                                 enum F
                                 {
                                     A,
                                     B
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a multi-line type whose last member shares the closing brace's line: only the
    /// closing brace moves onto a line of its own, and the members keep their code and the blank lines between them
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-005")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-035")]
    public async Task VerifySpecificationExampleOfAMultiLineTypeKeepsTheCodeOfItsMembers(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|}
                                {
                                    int  _a;


                                    [System.Obsolete, System.CLSCompliant(false)]
                                    void M() { var x = 1; }

                                    int P => _a;
                                    int _y; }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int  _a;


                                     [System.Obsolete, System.CLSCompliant(false)]
                                     void M() { var x = 1; }

                                     int P => _a;
                                     int _y;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an extension block whose first member shares the opening brace's line, while its closing brace stands on a
    /// line of its own, is reported on its keyword and laid out by the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-002")]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyExtensionBlockWhoseFirstMemberSharesTheOpeningBraceLineIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                static class X
                                {
                                    {|RH5404:extension|}(int value) { public int A => value;
                                    }
                                }
                                """;
        const string fixedData = """
                                 static class X
                                 {
                                     extension(int value)
                                     {
                                         public int A => value;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an extension block whose last member shares the closing brace's line, while its opening brace stands on a
    /// line of its own, is reported on its keyword and laid out by the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-002")]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyExtensionBlockWhoseLastMemberSharesTheClosingBraceLineIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                static class X
                                {
                                    {|RH5404:extension|}(int value)
                                    {
                                        public int A => value; }
                                }
                                """;
        const string fixedData = """
                                 static class X
                                 {
                                     extension(int value)
                                     {
                                         public int A => value;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a class whose opening brace shares its line with an extension block, while its closing brace stands on a
    /// line of its own, is reported, that its fix gives the block a line of its own and keeps it as written, and that fixing
    /// every diagnostic lays out the block as well
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-005")]
    [Requirement("SHARED-FIX-013")]
    public async Task VerifyClassWhoseOpeningBraceSharesItsLineWithAnExtensionBlockIsFixed(string endOfLine)
    {
        const string testData = """
                                static class {|RH5404:X|} { {|RH5404:extension|}(int value) { public int D => value; }
                                }
                                """;
        const string fixedByOuterData = """
                                        static class X
                                        {
                                            {|RH5404:extension|}(int value) { public int D => value; }
                                        }
                                        """;
        const string fixedData = """
                                 static class X
                                 {
                                     extension(int value)
                                     {
                                         public int D => value;
                                     }
                                 }
                                 """;

        var fixedByOuter = await TryApplyCodeFixAtAsync(RemoveMarkup(ConvertEndOfLine(testData, endOfLine)),
                                                        RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId,
                                                        root => GetTypeNameLocation(root, "X"));

        Assert.AreEqual(RemoveMarkup(ConvertEndOfLine(fixedByOuterData, endOfLine)), fixedByOuter);

        await Verify(ConvertEndOfLine(fixedByOuterData, endOfLine));
        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a declaration whose first member shares the opening brace's line and whose last member shares the closing
    /// brace's line is reported once, on its name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-002")]
    [Requirement("RH5404-005")]
    public async Task VerifyMembersOnBothBraceLinesAreReportedOnce()
    {
        const string testData = """
                                class {|RH5404:B|} { int _a;
                                    int _b; }
                                """;
        const string fixedData = """
                                 class B
                                 {
                                     int _a;
                                     int _b;
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies that a struct, an interface, a record with a parameter list, and a record struct whose first member shares the
    /// opening brace's line are reported and laid out by the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyEveryKindWhoseFirstMemberSharesTheOpeningBraceLineIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                struct {|RH5404:S|} { int _a;
                                }

                                interface {|RH5404:I|} { void M();
                                }

                                record {|RH5404:R|}(int X) { int _y;
                                }

                                record struct {|RH5404:T|} { int _a;
                                }

                                enum {|RH5404:E|} { A, B
                                }
                                """;
        const string fixedData = """
                                 struct S
                                 {
                                     int _a;
                                 }

                                 interface I
                                 {
                                     void M();
                                 }

                                 record R(int X)
                                 {
                                     int _y;
                                 }

                                 record struct T
                                 {
                                     int _a;
                                 }

                                 enum E
                                 {
                                     A,
                                     B
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a struct, an interface, a record with a parameter list, and a record struct whose last member shares the
    /// closing brace's line are reported and laid out by the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyEveryKindWhoseLastMemberSharesTheClosingBraceLineIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                struct {|RH5404:S|}
                                {
                                    int _a; }

                                interface {|RH5404:I|}
                                {
                                    void M(); }

                                record {|RH5404:R|}(int X)
                                {
                                    int _y; }

                                record struct {|RH5404:T|}
                                {
                                    int _a; }
                                """;
        const string fixedData = """
                                 struct S
                                 {
                                     int _a;
                                 }

                                 interface I
                                 {
                                     void M();
                                 }

                                 record R(int X)
                                 {
                                     int _y;
                                 }

                                 record struct T
                                 {
                                     int _a;
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a union whose first member shares the opening brace's line and a union whose last member shares the
    /// closing brace's line are reported and laid out by the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyUnionWhoseMemberSharesABraceLineIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                union {|RH5404:W|}(int, string) { public int X => 1;
                                }

                                union {|RH5404:Y|}(int, string)
                                {
                                    public int X => 1; }
                                """;
        const string fixedCode = """
                                 union W(int, string)
                                 {
                                     public int X => 1;
                                 }

                                 union Y(int, string)
                                 {
                                     public int X => 1;
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a block comment between the opening brace and a first member on the brace's line, or between a last member
    /// and the closing brace on its line, does not hide the member: the declaration is reported, and the comment withholds the
    /// fix: a comment that RH5104 reports stands on a line that the fix would change, so the diagnostic is reported and no code
    /// fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-005")]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifyBlockCommentBesideAMemberOnABraceLineIsReportedAndWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class {|RH5404:P|} { /* c */ int _a;
                              }

                              class {|RH5404:K|}
                              {
                                  int _y; /* c */ }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a documentation comment between the opening brace and a first member on the brace's line does not hide the
    /// member: the declaration is reported, and the fix keeps the comment in front of the member
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyDocumentationCommentInFrontOfAFirstMemberOnTheOpeningBraceLineIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:P|} { /** c */ int _a;
                                }
                                """;
        const string fixedData = """
                                 class P
                                 {
                                     /** c */ int _a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a documentation-style block comment between the last member and the closing brace on the brace's line is
    /// trivia: the last member still ends on the closing brace's line, so the declaration is reported, and the comment, which
    /// documents nothing, withholds the fix: a comment that RH5104 reports stands on a line that the fix would change, so the
    /// diagnostic is reported and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-005")]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifyDocumentationCommentBehindALastMemberOnTheClosingBraceLineIsReportedAndWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class {|RH5404:K|}
                              {
                                  int _y; /** a */ }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a block comment that starts on the opening brace's line and ends on the line of the first member is
    /// trivia: the first member starts on a later line than the brace, so the declaration is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-005")]
    public async Task VerifyMultiLineCommentBehindTheOpeningBraceIsNotReported()
    {
        const string testData = """
                                class P { /* a
                                   b */ int _a;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an empty body whose braces are on different lines is not reported, also when a comment stands behind its
    /// opening brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-005")]
    public async Task VerifyEmptyBodyWithACommentBehindTheOpeningBraceIsNotReported()
    {
        const string testData = """
                                class Q { // c
                                }

                                class R { /* c */
                                }

                                enum E { /* c */
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that directives between the braces and the members, which always stand on lines of their own, leave a
    /// declaration whose members share no line with its braces unreported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-005")]
    public async Task VerifyDirectivesBetweenTheBracesAndTheMembersAreNotReported()
    {
        const string testData = """
                                class Q {
                                #pragma warning disable CS0169
                                    int _a;
                                #pragma warning restore CS0169
                                }

                                class R
                                {
                                    int _a;
                                #if X
                                    int _b;
                                #endif
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a declaration whose first member shares the opening brace's line and whose body holds a directive with
    /// disabled text is reported, and that the fix keeps the directive and the disabled text
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyDirectiveInABodyWhoseFirstMemberSharesTheOpeningBraceLineIsKeptByTheFix(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:Q|} { int _a;
                                #if X
                                    int _b;
                                #endif
                                }
                                """;
        const string fixedData = """
                                 class Q
                                 {
                                     int _a;
                                 #if X
                                     int _b;
                                 #endif
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an attribute list that starts the first member on the opening brace's line is reported, and that the fix
    /// gives the member a line of its own and keeps the attribute list on the member's line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-005")]
    [Requirement("SHARED-FIX-013")]
    public async Task VerifyAttributeListOnTheOpeningBraceLineIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:A|} { [System.Obsolete] int _a;
                                }
                                """;
        const string fixedData = """
                                 class A
                                 {
                                     [System.Obsolete] int _a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the trailing comma of an enum's last member, on the closing brace's line, is a token in front of the
    /// closing brace: the enum is reported and laid out by the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyEnumTrailingCommaOnTheClosingBraceLineIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                enum {|RH5404:F|}
                                {
                                    A, B, }
                                """;
        const string fixedData = """
                                 enum F
                                 {
                                     A,
                                     B
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that in a body of three members only the last one decides on the closing side: a middle member that shares the
    /// last member's line leaves the declaration unreported, and so does a first member that shares the second member's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-005")]
    public async Task VerifyMembersSharingALineAwayFromTheBracesInABodyOfThreeAreNotReported()
    {
        const string testData = """
                                class K
                                {
                                    int _a;
                                    int _b; int _c;
                                }

                                class J
                                {
                                    int _a; int _b;
                                    int _c;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that in a body of three members the last member on the closing brace's line, and the first member on the
    /// opening brace's line, are reported, and that the fix gives every member a line of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFirstOrLastOfThreeMembersOnABraceLineIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|}
                                {
                                    int _a; int _b;
                                    int _c; }

                                class {|RH5404:J|} { int _a;
                                    int _b; int _c;
                                }
                                """;
        const string fixedData = """
                                 class K
                                 {
                                     int _a;
                                     int _b;
                                     int _c;
                                 }

                                 class J
                                 {
                                     int _a;
                                     int _b;
                                     int _c;
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a class is reported when only the closing brace of a nested type shares the class's closing brace line,
    /// while the nested type, empty with its braces on different lines, is not, and that the fix moves the class's closing
    /// brace onto a line of its own and keeps the nested type as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-005")]
    [Requirement("SHARED-FIX-013")]
    public async Task VerifyNestedTypeClosingOnTheClosingBraceLineOfItsContainerIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:O|}
                                {
                                    class I
                                    {
                                    } }
                                """;
        const string fixedData = """
                                 class O
                                 {
                                     class I
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a class is reported when only the header of a nested type shares the class's opening brace line, while the
    /// nested type, laid out, is not, and that the fix lays out the class
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyNestedTypeStartingOnTheOpeningBraceLineOfItsContainerIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:O|} { class I
                                    {
                                        int _a;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class O
                                 {
                                     class I
                                     {
                                         int _a;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a nested type and its container that both share their closing brace line with the body's code are both
    /// reported, that the container's fix keeps the nested type as written, which stays reported, and that fixing every
    /// diagnostic leaves neither reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-005")]
    [Requirement("SHARED-FIX-013")]
    public async Task VerifyNestedTypeAndItsContainerOnOneClosingLineAreBothReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:O|}
                                {
                                    class {|RH5404:I|}
                                    {
                                        int _a; } }
                                """;
        const string fixedByOuterData = """
                                        class O
                                        {
                                            class {|RH5404:I|}
                                            {
                                                int _a; }
                                        }
                                        """;
        const string fixedData = """
                                 class O
                                 {
                                     class I
                                     {
                                         int _a;
                                     }
                                 }
                                 """;

        var fixedByOuter = await TryApplyCodeFixAtAsync(RemoveMarkup(ConvertEndOfLine(testData, endOfLine)),
                                                        RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId,
                                                        root => GetTypeNameLocation(root, "O"));

        Assert.AreEqual(RemoveMarkup(ConvertEndOfLine(fixedByOuterData, endOfLine)), fixedByOuter);

        await Verify(ConvertEndOfLine(fixedByOuterData, endOfLine));
        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of declarations with a semicolon behind their closing brace: a class with members, an
    /// empty class, a class whose first member shares the opening brace's line, and an extension block are reported as they are
    /// without the semicolon, and declarations whose semicolon stands in place of a body are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-006")]
    public async Task VerifySpecificationExampleOfASemicolonBehindTheClosingBraceIsReported()
    {
        const string testData = """
                                class {|RH5404:C|} { int _x; };

                                class {|RH5404:D|} { };

                                class {|RH5404:G|} { int _x;
                                };

                                static class X
                                {
                                    {|RH5404:extension|}(int value) { public int Doubled => value * 2; };
                                }

                                class E;

                                record struct P(int X);
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example of the fix of declarations with a semicolon behind their closing brace: the class
    /// with a member is laid out without the semicolon, and the empty class becomes a semicolon declaration
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfASemicolonBehindTheClosingBraceIsFixed(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:C|} { int _x; };

                                class {|RH5404:D|} { };
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _x;
                                 }

                                 class D;
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a struct, an interface, a record, and a record struct with members and a semicolon behind their closing
    /// brace are reported, and that the fix lays them out and removes the semicolon
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyEveryKindWithMembersAndASemicolonBehindItsBracesIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                struct {|RH5404:S|} { int _x; };

                                interface {|RH5404:I|} { void M(); };

                                record {|RH5404:R|} { int _x; };

                                record struct {|RH5404:T|} { int _x; };
                                """;
        const string fixedData = """
                                 struct S
                                 {
                                     int _x;
                                 }

                                 interface I
                                 {
                                     void M();
                                 }

                                 record R
                                 {
                                     int _x;
                                 }

                                 record struct T
                                 {
                                     int _x;
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an empty struct, interface, record, record with a parameter list, and record struct with a semicolon behind
    /// their closing brace are reported, and that the fix gives each the semicolon declaration with exactly one semicolon
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyEveryEmptyKindWithASemicolonBehindItsBracesIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                struct {|RH5404:S|} { };

                                interface {|RH5404:I|} { };

                                record {|RH5404:R|} { };

                                record {|RH5404:P|}(int X) { };

                                record struct {|RH5404:T|} { };
                                """;
        const string fixedData = """
                                 struct S;

                                 interface I;

                                 record R;

                                 record P(int X);

                                 record struct T;
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a union with members and an empty union, each with a semicolon behind its closing brace, are reported, and
    /// that the fix lays out the first and gives the second the semicolon declaration
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyUnionWithASemicolonBehindItsBracesIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                union {|RH5404:U|}(int, string) { public int X => 1; };

                                union {|RH5404:V|}(int, string) { };
                                """;
        const string fixedCode = """
                                 union U(int, string)
                                 {
                                     public int X => 1;
                                 }

                                 union V(int, string);
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies that an empty extension block with a semicolon behind its closing brace is reported on its keyword, and that the
    /// fix gives it its braces on two lines without the semicolon
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyEmptyExtensionBlockWithASemicolonBehindItsBracesIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                static class X
                                {
                                    {|RH5404:extension|}(long value) { };
                                }
                                """;
        const string fixedData = """
                                 static class X
                                 {
                                     extension(long value)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a class whose member shares a brace line, with its braces on different lines and a semicolon behind its
    /// closing brace, is reported once on either side, and that the fix lays it out without the semicolon
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-005")]
    [Requirement("RH5404-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyMemberOnABraceLineWithASemicolonBehindTheClosingBraceIsReportedAndFixed(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:G|} { int _x;
                                };

                                class {|RH5404:H|}
                                {
                                    int _x; };
                                """;
        const string fixedData = """
                                 class G
                                 {
                                     int _x;
                                 }

                                 class H
                                 {
                                     int _x;
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a semicolon behind a closing brace does not report a declaration that is not reported without it: members
    /// between braces on lines of their own, with the semicolon on the brace's line or on a line of its own, and an empty body
    /// on two lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-006")]
    public async Task VerifyBracesOnTheirOwnLinesWithASemicolonBehindTheClosingBraceAreNotReported()
    {
        const string testData = """
                                class S
                                {
                                    int _x;
                                };

                                class T
                                {
                                    int _x;
                                }
                                ;

                                class Q
                                {
                                };
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a generic class with a constraint clause and a semicolon in place of its body has no brace body and is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-006")]
    public async Task VerifyGenericClassWithAConstraintAndASemicolonBodyIsNotReported()
    {
        const string testData = """
                                class C<T>
                                    where T : class;
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an empty class with a semicolon behind its braces is reported below C# 12 as well, and that the fix, which
    /// has no semicolon declaration there, gives it its braces on two lines, which the rule no longer reports
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-006")]
    public async Task VerifyEmptyClassWithASemicolonBehindItsBracesIsFixedBelowCSharp12()
    {
        const string testData = """
                                class {|RH5404:D|} { };
                                """;
        const string fixedData = """
                                 class D
                                 {
                                 }
                                 """;

        await Verify(testData, fixedData, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies the specification example of a class and an extension block with a block comment between the closing brace and
    /// the semicolon: both are reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-004")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfACommentInFrontOfTheSemicolonOfAClassAndAnExtensionBlockIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:C|} { int _x; } /* c */;

                                static class X
                                {
                                    {|RH5404:extension|}(int value) { public int Doubled => value * 2; } /* c */;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that an end-of-line comment behind the closing brace of a class, with the semicolon on the next line, withholds
    /// the fix: the class is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-004")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyEndOfLineCommentBehindTheClosingBraceOfAClassIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:C|} { int _x; } // c
                                ;
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment on a line of its own in front of the semicolon of a class withholds the fix: the class is
    /// reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-004")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyOwnLineCommentInFrontOfTheSemicolonOfAClassIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:C|} { int _x; }
                                // c
                                ;
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a documentation comment between the closing brace of a class and its semicolon withholds the fix: the class
    /// is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-004")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyDocumentationCommentInFrontOfTheSemicolonOfAClassIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:C|} { int _x; } /** c */;
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a conditional directive with disabled text between the closing brace of a class and its semicolon withholds
    /// the fix: the class is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-004")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyConditionalDirectiveInFrontOfTheSemicolonOfAClassIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:C|} { int _x; }
                                #if X
                                int _y;
                                #endif
                                ;
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a pragma directive between the closing brace of a class and its semicolon withholds the fix: the class is
    /// reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-004")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyPragmaDirectiveInFrontOfTheSemicolonOfAClassIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:C|} { int _x; }
                                #pragma warning disable CS0169
                                ;
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment behind the semicolon of a one-line class withholds the fix: a comment that RH5104 reports stands
    /// on a line that the fix would change, so the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifyCommentBehindTheSemicolonOfAClassWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              namespace N;

                              class {|RH5404:C|} { int _x; }; // note
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment above the declaration behind the semicolon of a class does not withhold the fix, which removes the
    /// semicolon and leaves the comment and the next declaration where they are
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("RH5404-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyCommentAboveTheNextDeclarationKeepsItsPlaceWhenTheSemicolonOfAClassIsRemoved(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:C|} { int _x; };
                                // next
                                class D
                                {
                                    int _y;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _x;
                                 }
                                 // next
                                 class D
                                 {
                                     int _y;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the change example: a comment behind the <c>.</c> of a member's qualified type withholds the fix, because the
    /// formatter refuses the type it would format, while the diagnostic stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-017")]
    public async Task VerifyNoFixIsOfferedForACommentBehindTheDotOfAQualifiedName()
    {
        const string source = """
                              class {|RH5404:C|} { System. /* c */ String P { get; set; } }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies the RH5404-003 example: members on the line of the braces each get a line of their own and keep their code, an
    /// expression body and an attribute list on the member's line included. The document ends with a line break, so the line ending
    /// the fix detects and writes is the one of the variant (FMT-PIPE-007)
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    [Requirement("SHARED-FIX-013")]
    public async Task FixKeepsTheCodeOfMembersOnTheLineOfTheBraces(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:C|} { int  _x; int M() => _x; [System.Obsolete] void N() { } }

                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int  _x;
                                     int M() => _x;
                                     [System.Obsolete] void N() { }
                                 }

                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5404-003 example: a member that spans lines moves as one piece with its first token, so its second line
    /// moves by the same number of columns
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixMovesAMemberThatSpansLinesAsOnePiece(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:D|} { int M(int a,
                                            int  b) => a; }
                                """;
        const string fixedData = """
                                 class D
                                 {
                                     int M(int a,
                                       int  b) => a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5404-003 example of a nested type: one application of the fix to the outer type keeps the nested type as
    /// written, which stays reported, and fixing every diagnostic lays out both while the member of the nested type keeps its
    /// code. The document ends with a line break, so the line ending
    /// the fix detects and writes is the one of the variant (FMT-PIPE-007)
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    [Requirement("SHARED-FIX-013")]
    public async Task FixOfTheOuterTypeKeepsANestedReportedType(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:A|} { class {|RH5404:B|} { int  _x; } }

                                """;
        const string fixedByOuterData = """
                                        class A
                                        {
                                            class {|RH5404:B|} { int  _x; }
                                        }

                                        """;
        const string fixedData = """
                                 class A
                                 {
                                     class B
                                     {
                                         int  _x;
                                     }
                                 }

                                 """;

        var fixedByOuter = await TryApplyCodeFixAtAsync(RemoveMarkup(ConvertEndOfLine(testData, endOfLine)),
                                                        RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId,
                                                        root => GetTypeNameLocation(root, "A"));

        Assert.AreEqual(RemoveMarkup(ConvertEndOfLine(fixedByOuterData, endOfLine)), fixedByOuter);

        await Verify(ConvertEndOfLine(fixedByOuterData, endOfLine));
        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5404-003 example: a field with several declarators stays one declaration, and an expression body stays an
    /// expression body. The document ends with a line break, so the line ending
    /// the fix detects and writes is the one of the variant (FMT-PIPE-007)
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    [Requirement("SHARED-FIX-013")]
    public async Task FixKeepsAFieldWithSeveralDeclaratorsAsOneDeclaration(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:C|} { int  a, b; int M() => a; }

                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int  a, b;
                                     int M() => a;
                                 }

                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5404-003 example: a member on the line of the opening brace whose later lines would start left of the line
    /// the declaration starts on is laid out as the formatter lays it out
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixLaysOutAMemberWhoseLaterLinesWouldStartLeftOfTheDeclarationsLine(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:E|} { void M()
                                    {
                                        M();
                                    } }
                                """;
        const string fixedData = """
                                 class E
                                 {
                                     void M()
                                     {
                                         M();
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5404-003 example: behind a field that does not keep its code, the fix writes the blank line formatting the
    /// document writes in front of a field of another accessibility, and none between two fields that keep their code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    public async Task FixSeparatesFieldsOfTwoAccessibilitiesBehindAFieldThatDoesNotKeepItsCode(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:H|} { public int[] A = {
                                    1,
                                  2
                                }; private int _b;
                                  private int  _c;
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     public int[] A = {
                                                          1,
                                                          2
                                                      };

                                     private int _b;
                                     private int  _c;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix separates two fields of different accessibility in a nested type that does not keep its code, while two
    /// fields of the reported type that keep their code get no blank line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    public async Task FixSeparatesFieldsOfTwoAccessibilitiesInALaidOutNestedType(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:Outer|} { public int A; private int  _b; class {|RH5404:Inner|} { public int[] A = {
                                    1,
                                  2
                                }; private int _b; }; private int _d; }
                                """;
        const string fixedData = """
                                 class Outer
                                 {
                                     public int A;
                                     private int  _b;

                                     class Inner
                                     {
                                         public int[] A = {
                                                              1,
                                                              2
                                                          };

                                         private int _b;
                                     }

                                     private int _d;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix inserts no blank line between two fields of different accessibility that both keep their code. The
    /// document ends with a line break, so the line ending the fix detects and writes is the one of the variant (FMT-PIPE-007)
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    public async Task FixInsertsNoBlankLineBetweenFieldsOfTwoAccessibilitiesThatKeepTheirCode(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:K|} { public int A; private int  _b; private int  _c; }

                                """;
        const string fixedData = """
                                 class K
                                 {
                                     public int A;
                                     private int  _b;
                                     private int  _c;
                                 }

                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a line break formatting would join inside a member is joined, and that the rest of the member keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixJoinsALineBreakInsideAMemberAndKeepsTheRestOfItsCode(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:C|} { int _x
                                        = 1+2; }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _x = 1+2;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the members of an enum move between the braces, each on its own line, and keep their code. The document
    /// ends with a line break, so the line ending the fix detects and writes is the one of the variant (FMT-PIPE-007)
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    [Requirement("SHARED-FIX-013")]
    public async Task FixKeepsTheCodeOfEnumMembers(string endOfLine)
    {
        const string testData = """
                                enum {|RH5404:E|} { A=1, B }

                                """;
        const string fixedData = """
                                 enum E
                                 {
                                     A=1,
                                     B
                                 }

                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of an attribute list behind the comma in front of an enum member: the list stays on
    /// its member's line, and that line starts with it
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfAnAttributeListBehindAnEnumCommaIsFixed(string endOfLine)
    {
        const string testData = """
                                using System;

                                enum {|RH5404:E|} { A, [Obsolete] B }
                                """;
        const string fixedData = """
                                 using System;

                                 enum E
                                 {
                                     A,
                                     [Obsolete] B
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a one-line enum with three members puts each member on its own line; the source holds a line
    /// break so that its line ending decides the line ending of the result
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixPutsEachEnumMemberOnItsOwnLine(string endOfLine)
    {
        const string testData = """
                                using System;

                                enum {|RH5404:E|} { A, B, C }
                                """;
        const string fixedData = """
                                 using System;

                                 enum E
                                 {
                                     A,
                                     B,
                                     C
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a documentation comment in front of a member keeps its text and keeps documenting that member, that no
    /// blank line is inserted between the two members, and that the member keeps its attribute list on its line and its spacing
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-PIPE-037")]
    [Requirement("RH5404-003")]
    public async Task FixInsertsNoBlankLineInFrontOfADocumentationCommentBetweenTwoMembers(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:C|} { int _a;
                                    /// <summary>e</summary>
                                    [System.Obsolete] int  _y; }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _a;
                                     /// <summary>e</summary>
                                     [System.Obsolete] int  _y;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5404-003 example of a join inside a member: the member moves six columns to the left, the join puts
    /// <c>"a"</c> six columns to the right, behind <c>=</c>, and <c>+"b"</c>, written two columns right of <c>"a"</c>, moves
    /// with <c>"a"</c>, stays two columns right of it, and keeps its spacing
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixMovesAnOperatorLineWithTheJoinedTokenItHangsFromAndKeepsItsOffset(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:C|} { string _x
                                        = "a"
                                            +"b"; }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     string _x = "a"
                                                   +"b";
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the line breaks behind the question mark and the colon of a conditional expression in a field initializer
    /// are kept where they are written, although the line-break phase moves them in front of those tokens, and that the field
    /// moves as one piece, its later lines by the twenty-one columns its first token moves to the left
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5404-003")]
    [Requirement("FMT-PIPE-035")]
    public async Task FixKeepsTheLineBreaksBehindTheOperatorsOfAConditionalInAFieldInitializer(string endOfLine)
    {
        const string testData = """
                                class {|RH5404:C|} { static bool a; int _x = a ?
                                                              1 :
                                                              2; }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     static bool a;
                                     int _x = a ?
                                          1 :
                                          2;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's example: a comment in front of the opening brace of a list of auto accessors withholds the fix,
    /// because the formatter refuses the type it would format (FMT-UNSUP-025), while the diagnostic stays, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-025")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyNoFixIsOfferedForACommentInFrontOfTheOpeningBraceOfAnAccessorList(string endOfLine)
    {
        const string source = """
                              class {|RH5404:C|} { int P /* p */ { get; set; } }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the change doc's example: the closing brace of the namespace behind the type that the fix lays out over
    /// several lines gets a line of its own, in the column of the line on which the namespace starts, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheClosingBraceOfTheNamespaceBehindTheLaidOutTypeALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                namespace N
                                {
                                    class {|RH5404:D|} { int _x; } }
                                """;
        const string fixedCode = """
                                 namespace N
                                 {
                                     class D
                                     {
                                         int _x;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a class on a single line keeps its <c>param:</c> list on a line of its own, with the class on the
    /// line behind it, and leaves <c>param:</c> lists that share the class's line as written
    /// </summary>
    /// <param name="endOfLine">The line ending of the source and of the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyParamListOfAClassStaysWhereItStandsAfterTheFix(string endOfLine)
    {
        const string testData = """
                                using System;

                                class A : Attribute;
                                class B : Attribute;

                                [param: A]
                                class {|RH5404:D|} { int x; }

                                [param: A, B] [param: A] class {|RH5404:E|} { int x; }
                                """;
        const string fixedData = """
                                 using System;

                                 class A : Attribute;
                                 class B : Attribute;

                                 [param: A]
                                 class D
                                 {
                                     int x;
                                 }

                                 [param: A, B] [param: A] class E
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix leaves no blank line between the reported type's opening brace with a comment behind it and a region
    /// directive, whether or not the input holds one
    /// </summary>
    /// <param name="blankLine">Blank line in front of the directive, or nothing</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "Blank line")]
    [DataRow("", DisplayName = "No blank line")]
    [Requirement("SHARED-FIX-007")]
    [Requirement("SHARED-BLANK-005")]
    [Requirement("FMT-BLANK-007")]
    public async Task VerifyFixLeavesNoBlankLineBetweenCommentBehindBraceAndRegionDirective(string blankLine)
    {
        var testData = $$"""
                         class {|RH5404:C|}
                         { // note
                         {{blankLine}}    #region R

                             int _x;

                             #endregion // R

                             int _y; }
                         """;
        const string fixedData = """
                                 class C
                                 { // note
                                     #region R

                                     int _x;

                                     #endregion // R

                                     int _y;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\n");
        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\r\n");
    }

    /// <summary>
    /// Verifies that the fix keeps the lines below the opening brace of a type nested in the reported type as written, with and
    /// without a blank line between the comment behind the brace and a region directive
    /// </summary>
    /// <param name="blankLine">Blank line in front of the directive, or nothing</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "Blank line")]
    [DataRow("", DisplayName = "No blank line")]
    [Requirement("RH5404-003")]
    public async Task VerifyFixKeepsLinesBelowCommentBehindBraceOfNestedType(string blankLine)
    {
        var testData = $$"""
                         class {|RH5404:C|}
                         {
                             class D
                             { // note
                         {{blankLine}}        #region R

                                 int _x;

                                 #endregion // R
                             }

                             int _y; }
                         """;
        var fixedData = $$"""
                          class C
                          {
                              class D
                              { // note
                          {{blankLine}}        #region R

                                  int _x;

                                  #endregion // R
                              }

                              int _y;
                          }
                          """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\n");
        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\r\n");
    }

    /// <summary>
    /// Verifies that the fix leaves no blank line below a documentation comment that it moves off the opening brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5404-003")]
    [Requirement("FMT-BLANK-007")]
    [Requirement("FMT-DOC-001")]
    public async Task VerifyFixRemovesTheBlankLineBelowCommentsMovedOffTheBrace()
    {
        const string testData = """
                                class {|RH5404:C|}
                                { /** a */

                                    int _a; }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     /** a */
                                     int _a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\n");
        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\r\n");
    }

    /// <summary>
    /// Verifies that a member is laid out as formatting lays it out where the target's line starts in column 0 and the lines
    /// of the raw string literal would start left of it, so the literal keeps its value, with the literal indented with
    /// spaces and with tabs, under LF and CRLF
    /// </summary>
    /// <param name="indentation">The whitespace in front of the content and the closing quotes of the raw string literal</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("  ", "\n")]
    [DataRow("  ", "\r\n")]
    [DataRow("\t\t", "\n")]
    [DataRow("\t\t", "\r\n")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("SHARED-FIX-015")]
    public async Task ARawStringThatWouldStartLeftOfColumnZeroKeepsItsValue(string indentation, string endOfLine)
    {
        const string source = """"
                              namespace N;

                              class {|RH5404:E|} { string _s = """
                              →→a
                              →→  b
                              →→"""; int _y; }
                              """";
        const string fixedSource = """"
                                   namespace N;

                                   class E
                                   {
                                       string _s = """
                                                   a
                                                     b
                                                   """;
                                       int _y;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source.Replace("→→", indentation), fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a member is laid out as formatting lays it out where the target's line starts in column 0 and the lines
    /// of the raw string literal would start left of it, so the literal keeps its value, with the literal indented with
    /// spaces and with tabs, under LF and CRLF
    /// </summary>
    /// <param name="indentation">The whitespace in front of the content and the closing quotes of the raw string literal</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("  ", "\n")]
    [DataRow("  ", "\r\n")]
    [DataRow("\t\t", "\n")]
    [DataRow("\t\t", "\r\n")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("SHARED-FIX-015")]
    public async Task AnInterpolatedRawStringThatWouldStartLeftOfColumnZeroKeepsItsValue(string indentation, string endOfLine)
    {
        const string source = """"
                              namespace N;

                              class {|RH5404:E|} { string _s = $"""
                              →→a{1}
                              →→  b
                              →→"""; int _y; }
                              """";
        const string fixedSource = """"
                                   namespace N;

                                   class E
                                   {
                                       string _s = $"""
                                                    a{1}
                                                      b
                                                    """;
                                       int _y;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source.Replace("→→", indentation), fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a member is laid out as formatting lays it out where the target's line starts in column 0 and the lines
    /// of the raw string literal would start left of it, so the literal keeps its value, with the literal indented with
    /// spaces and with tabs, under LF and CRLF
    /// </summary>
    /// <param name="indentation">The whitespace in front of the content and the closing quotes of the raw string literal</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("  ", "\n")]
    [DataRow("  ", "\r\n")]
    [DataRow("\t\t", "\n")]
    [DataRow("\t\t", "\r\n")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("SHARED-FIX-015")]
    public async Task AUtf8RawStringThatWouldStartLeftOfColumnZeroKeepsItsValue(string indentation, string endOfLine)
    {
        const string source = """"
                              namespace N;

                              class {|RH5404:E|} { byte[] _s = """
                              →→a
                              →→  b
                              →→"""u8.ToArray(); int _y; }
                              """";
        const string fixedSource = """"
                                   namespace N;

                                   class E
                                   {
                                       byte[] _s = """
                                                   a
                                                     b
                                                   """u8.ToArray();
                                       int _y;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source.Replace("→→", indentation), fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a member with an empty content line and with a tab behind the whitespace the compiler strips is laid out
    /// as formatting lays it out where the target's line starts in column 0 and the lines of the raw string literal would
    /// start left of it, so the literal keeps its value, with the literal indented with spaces and with tabs, under LF and
    /// CRLF
    /// </summary>
    /// <param name="indentation">The whitespace in front of the content and the closing quotes of the raw string literal</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("  ", "\n")]
    [DataRow("  ", "\r\n")]
    [DataRow("\t\t", "\n")]
    [DataRow("\t\t", "\r\n")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("SHARED-FIX-015")]
    public async Task ARawStringWithAnEmptyLineAndATabInItsTextKeepsItsValueWhereItWouldStartLeftOfColumnZero(string indentation, string endOfLine)
    {
        const string source = """"
                              namespace N;

                              class {|RH5404:E|} { string _s = """
                              →→a

                              →→{TAB}b
                              →→"""; int _y; }
                              """";
        const string fixedSource = """"
                                   namespace N;

                                   class E
                                   {
                                       string _s = """
                                                   a

                                                   {TAB}b
                                                   """;
                                       int _y;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source.Replace("→→", indentation).Replace("{TAB}", "\t"), fixedSource.Replace("{TAB}", "\t"), endOfLine);
    }

    /// <summary>
    /// Verifies the other side: the lines of the raw string literal move six columns to the left and start exactly in column
    /// 0, the column of the target's line, so the member keeps its code and the literal its value, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-PIPE-035")]
    public async Task ARawStringThatWouldStartExactlyInColumnZeroKeepsItsCode(string endOfLine)
    {
        const string source = """"
                              namespace N;

                              class {|RH5404:E|} { string _s = """
                                    a
                                      b
                                    """; int _y; }
                              """";
        const string fixedSource = """"
                                   namespace N;

                                   class E
                                   {
                                       string _s = """
                                   a
                                     b
                                   """;
                                       int _y;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a member whose raw string literal would start left of an indented type is laid out as formatting lays it
    /// out, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-PIPE-035")]
    public async Task ARawStringThatWouldStartLeftOfAnIndentedTargetKeepsItsValue(string endOfLine)
    {
        const string source = """"
                              namespace N
                              {
                                  class {|RH5404:E|} { string _s = """
                                a
                                  b
                                """; int _y; }
                              }
                              """";
        const string fixedSource = """"
                                   namespace N
                                   {
                                       class E
                                       {
                                           string _s = """
                                                       a
                                                         b
                                                       """;
                                           int _y;
                                       }
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered where only a comment that spans several lines separates the changed member from another member,
    /// under LF and CRLF
    /// </summary>
    /// <param name="members">Members of the type, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class {|RH5404:D|} { int _x; } /** c\n        d */ int _a;")]
    [DataRow("class {|RH5404:D|} { int _x;\n    } /* c\n        d */ int _a;")]
    [DataRow("class {|RH5404:D|} { } /** c\n        d */ int _a;")]
    [DataRow("int _a; /* c\n        d */ [System.Obsolete]\n    class {|RH5404:D|} { int _x; }")]
    [Requirement("SHARED-FIX-020")]
    public async Task NoFixIsOfferedWhereOnlyACommentOnSeveralLinesSeparatesTheMemberFromAnotherOne(string members)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed($"class C\n{{\n    {members}\n}}");
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies the change example: the fix joins the parts of the types of the members it puts on their own lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-076")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixJoinsThePartsOfTheTypesOfTheMembers(string endOfLine)
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class {|RH5404:C|} { int
                                        ? P { get; set; } List
                                        <int> _a; }
                                """;
        const string fixedCode = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     int? P { get; set; }
                                     List<int> _a;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Gets the location of the name of the type declared with the given name
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="name">Name of the type</param>
    /// <returns>The location of the type's name</returns>
    private static Location GetTypeNameLocation(SyntaxNode root, string name)
    {
        return root.DescendantNodes()
                   .OfType<BaseTypeDeclarationSyntax>()
                   .Single(declaration => declaration.Identifier.ValueText == name)
                   .Identifier
                   .GetLocation();
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class {|#0:Outer|} { internal class {|#1:Inner|} { } }
                                """;

        const string fixedCode = """
                                 internal class Outer
                                 {
                                     internal class Inner;
                                 }
                                 """;

        // The inner class declaration is a member of the outer class, so the outer fix keeps it as written and it stays
        // reported; one Fix All application still has to give it the semicolon declaration, as applying the two fixes
        // one after the other does
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5404ElementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
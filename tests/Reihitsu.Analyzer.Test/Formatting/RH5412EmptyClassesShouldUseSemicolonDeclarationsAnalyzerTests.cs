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
/// Test methods for <see cref="RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer"/>
/// </summary>
[TestClass]
public class RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests : BatchCodeFixTestsBase<RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer, RH5412EmptyClassesShouldUseSemicolonDeclarationsCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying that an empty class is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-001")]
    [Requirement("SHARED-EMPTY-003")]
    [Requirement("RH5412-001")]
    public async Task VerifyEmptyClassIsDetectedAndFixed()
    {
        const string testData = """
                                internal class {|#0:Example|}
                                {
                                }
                                """;
        const string fixedData = """
                                 internal class Example;
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix puts the base list behind a primary constructor's parameter list over several lines on a line of its
    /// own, as formatting does, and leaves one behind a parameter list on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-003")]
    [Requirement("FMT-BREAK-087")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixPutsTheBaseListBehindAWrappedParameterListOnItsOwnLine(string endOfLine)
    {
        const string testData = """
                                interface IOrderCache;

                                class {|RH5412:OrderCache|}(int orders,
                                                 int logger) : IOrderCache
                                {
                                }

                                class {|RH5412:PlainCache|}(int orders, int logger) : IOrderCache
                                {
                                }
                                """;
        const string fixedData = """
                                 interface IOrderCache;

                                 class OrderCache(int orders,
                                                  int logger)
                                     : IOrderCache;

                                 class PlainCache(int orders, int logger) : IOrderCache;
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine), ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifying that semicolon class declarations are not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-002")]
    [Requirement("RH5412-001")]
    public async Task VerifySemicolonClassIsNotFlagged()
    {
        const string testData = """
                                internal class Example;
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that unsupported language versions are not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5412-001")]
    public async Task VerifyUnsupportedLanguageVersionIsNotFlagged()
    {
        const string testData = """
                                internal class Example
                                {
                                }
                                """;

        await Verify(testData,
                     test => test.SolutionTransforms.Add(ApplyCSharp11ToTestProject));

        static Microsoft.CodeAnalysis.Solution ApplyCSharp11ToTestProject(Microsoft.CodeAnalysis.Solution solution,
                                                                          Microsoft.CodeAnalysis.ProjectId projectId)
        {
            var project = solution.GetProject(projectId);

            if (project?.ParseOptions is CSharpParseOptions parseOptions)
            {
                solution = solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(LanguageVersion.CSharp11));
            }

            return solution;
        }
    }

    /// <summary>
    /// Verifying that commented empty classes are reported without offering an unsafe code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-001")]
    [Requirement("SHARED-EMPTY-004")]
    public async Task VerifyCommentedEmptyClassIsReportedWithoutCodeFix()
    {
        const string testData = """
                                internal class {|#0:Example|}
                                {
                                    // Comment
                                }
                                """;
        const string codeFixData = """
                                   internal class Example
                                   {
                                       // Comment
                                   }
                                   """;

        await Verify(testData,
                     Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ClassDeclarationSyntax>()
                                                               .Single()
                                                               .Identifier
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying that a comment between the class header and the open brace is reported without offering an unsafe code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-001")]
    [Requirement("SHARED-EMPTY-004")]
    public async Task VerifyLeadingBraceCommentEmptyClassIsReportedWithoutCodeFix()
    {
        const string testData = """
                                internal class {|#0:Example|}
                                // why this type is empty
                                {
                                }
                                """;
        const string codeFixData = """
                                   internal class Example
                                   // why this type is empty
                                   {
                                   }
                                   """;

        await Verify(testData,
                     Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ClassDeclarationSyntax>()
                                                               .Single()
                                                               .Identifier
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying that a comment trailing the class header line is reported without offering an unsafe code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-001")]
    [Requirement("SHARED-EMPTY-004")]
    public async Task VerifyTrailingHeaderCommentEmptyClassIsReportedWithoutCodeFix()
    {
        const string testData = """
                                internal class {|#0:Example|} // why this type is empty
                                {
                                }
                                """;
        const string codeFixData = """
                                   internal class Example // why this type is empty
                                   {
                                   }
                                   """;

        await Verify(testData,
                     Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId, MessageFormat));

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<ClassDeclarationSyntax>()
                                                               .Single()
                                                               .Identifier
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying that the fix keeps the blank line between a file-scoped namespace and the converted class
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-003")]
    public async Task VerifyBlankLineAboveFixedClassInFileScopedNamespaceIsKept()
    {
        const string testData = """
                                namespace Sample;

                                internal class {|#0:Example|}
                                {
                                }
                                """;
        const string fixedData = """
                                 namespace Sample;

                                 internal class Example;
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that the fix inserts no blank line above a comment that directly follows a file-scoped namespace, because
    /// the leading trivia of the class the fix formats stays as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifyNoBlankLineIsInsertedAboveCommentOfFixedClassInFileScopedNamespace()
    {
        const string testData = """
                                namespace Sample;
                                // Describes the class
                                internal class {|#0:Example|}
                                {
                                }
                                """;
        const string fixedData = """
                                 namespace Sample;
                                 // Describes the class
                                 internal class Example;
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example of empty bodies: a multi-line and a one-line empty body, a nested empty
    /// class, a body that holds only a comment, and a multi-line and a one-line empty body followed by a semicolon are
    /// reported on the name, while the class holding the nested class is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-001")]
    [Requirement("RH5412-001")]
    public async Task VerifySpecificationExampleOfEmptyBodiesIsReported()
    {
        const string testData = """
                                class {|#0:A|}
                                {
                                }

                                class {|#1:B|} { }

                                class C
                                {
                                    class {|#2:D|}
                                    {
                                    }
                                }

                                class {|#3:E|}
                                {
                                    // reserved
                                }

                                class {|#4:F|}
                                {
                                };

                                class {|#5:G|} { };
                                """;

        await Verify(testData, Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId, MessageFormat, 6));
    }

    /// <summary>
    /// Verifies that the fix converts an empty class nested in another class and leaves the outer class's braces in place
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-001")]
    [Requirement("SHARED-EMPTY-003")]
    public async Task VerifyNestedEmptyClassIsReportedAndFixed()
    {
        const string testData = """
                                class C
                                {
                                    class {|#0:D|}
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     class D;
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example of declarations that are not reported: a class with a member, a semicolon
    /// declaration, and a class with a member and a semicolon behind its closing brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-002")]
    public async Task VerifySpecificationExampleOfClassWithMemberAndSemicolonDeclarationIsNotReported()
    {
        const string testData = """
                                class A
                                {
                                    int _x;
                                }

                                class B;

                                class C
                                {
                                    int _x;
                                };
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example of the fix: the braces are replaced with a semicolon, and a comment behind
    /// the closing brace follows the semicolon
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-003")]
    public async Task VerifySpecificationExampleOfSemicolonDeclarationFix()
    {
        const string testData = """
                                class {|#0:A|}
                                {
                                }

                                class {|#1:B|} { } // note
                                """;
        const string fixedData = """
                                 class A;

                                 class B; // note
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that the fix keeps the CRLF line breaks of the document when it writes the semicolon declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-003")]
    public async Task VerifySemicolonDeclarationFixWithCarriageReturnLineFeeds()
    {
        const string testData = """
                                class A
                                {
                                }

                                class B
                                {
                                    int _x;
                                }

                                """;
        const string fixedData = """
                                 class A;

                                 class B
                                 {
                                     int _x;
                                 }

                                 """;

        var actual = await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(testData));

        Assert.AreEqual(NormalizeToCarriageReturnLineFeed(fixedData), actual);
    }

    /// <summary>
    /// Verifies that a comment behind the closing brace of a multi-line empty class follows the semicolon
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-003")]
    public async Task VerifyCommentBehindClosingBraceOfMultiLineClassFollowsSemicolon()
    {
        const string testData = """
                                class {|#0:A|}
                                {
                                } // note
                                """;
        const string fixedData = """
                                 class A; // note
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example of a withheld fix: a comment after the header, a comment on its own line in
    /// front of the opening brace, and a comment inside the body are reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-001")]
    [Requirement("SHARED-EMPTY-004")]
    public async Task VerifySpecificationExampleOfWithheldFix()
    {
        const string testData = """
                                class {|#0:A|} // note
                                {
                                }

                                class {|#1:B|}
                                // note
                                {
                                }

                                class {|#2:C|}
                                {
                                    // reserved
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData,
                                       test => test.ExpectedDiagnostics.AddRange(Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId,
                                                                                             MessageFormat,
                                                                                             3)));
    }

    /// <summary>
    /// Verifies that a comment behind the opening brace is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-001")]
    [Requirement("SHARED-EMPTY-004")]
    public async Task VerifyCommentBehindOpeningBraceIsReportedWithoutCodeFix()
    {
        const string testData = """
                                class {|#0:A|}
                                { // note
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData,
                                       test => test.ExpectedDiagnostics.AddRange(Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId,
                                                                                             MessageFormat)));
    }

    /// <summary>
    /// Verifies that modifiers, a primary constructor, and a base list stay in the header written by the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-001")]
    [Requirement("SHARED-EMPTY-003")]
    public async Task VerifyEmptyPartialClassWithPrimaryConstructorAndBaseListIsFixed()
    {
        const string testData = """
                                using System;

                                internal sealed partial class {|#0:Example|}(int value) : EventArgs
                                {
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 internal sealed partial class Example(int value) : EventArgs;
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example of the rule: an empty class and an empty static class are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5412-001")]
    public async Task VerifySpecificationExampleOfEmptyClassesIsReportedAndFixed()
    {
        const string testData = """
                                class {|#0:A|}
                                {
                                }

                                static class {|#1:B|}
                                {
                                }
                                """;
        const string fixedData = """
                                 class A;

                                 static class B;
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that under C# 11 neither class of the specification example is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5412-001")]
    [Requirement("SHARED-DIAG-011")]
    public async Task VerifySpecificationExampleIsNotReportedUnderCSharp11()
    {
        const string testData = """
                                class A
                                {
                                }

                                static class B
                                {
                                }
                                """;

        await Verify(testData,
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyLanguageVersion(solution,
                                                                                                       projectId,
                                                                                                       LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies that an empty class is reported under C# 12, the first version with semicolon class declarations
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5412-001")]
    [Requirement("SHARED-DIAG-011")]
    public async Task VerifyEmptyClassIsReportedUnderCSharp12()
    {
        const string testData = """
                                class {|#0:A|}
                                {
                                }
                                """;

        await Verify(testData,
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyLanguageVersion(solution,
                                                                                                       projectId,
                                                                                                       LanguageVersion.CSharp12)),
                     Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies a <c>#region</c>/<c>#endregion</c> pair in the body does not keep an empty class from being reported, and
    /// that no code fix is offered, since the fix would rewrite the body that holds the directives
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-008")]
    [Requirement("RH5412-001")]
    public async Task VerifyRegionDirectivesInBodyAreReportedWithoutCodeFix()
    {
        const string testData = """
                                class {|#0:A|}
                                {
                                    #region R
                                    #endregion
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData,
                                       test => test.ExpectedDiagnostics.AddRange(Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId,
                                                                                             MessageFormat)));
    }

    /// <summary>
    /// Verifies the specification example of a class whose only member lies in an <c>#if</c> block: in a build that does
    /// not define the symbol, the body holds no member, the class is reported, and no code fix is offered; in a build
    /// that defines it, the class has a member and is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-008")]
    [Requirement("SHARED-EMPTY-001")]
    [Requirement("SHARED-EMPTY-004")]
    public async Task VerifyClassWhoseOnlyMemberLiesInAConditionalBlockIsReportedWithoutCodeFix()
    {
        const string testData = """
                                class {|RH5412:A|}
                                {
                                #if DEBUG
                                    int _x;
                                #endif
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
        await VerifyWithPreprocessorSymbols(RemoveMarkup(testData), "DEBUG");
    }

    /// <summary>
    /// Verifies a <c>#pragma</c> directive in the body does not keep an empty class from being reported, and that no code
    /// fix is offered, since the fix would rewrite the body that holds the directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-008")]
    [Requirement("RH5412-001")]
    public async Task VerifyPragmaDirectiveInBodyIsReportedWithoutCodeFix()
    {
        const string testData = """
                                class {|#0:A|}
                                {
                                #pragma warning disable CS0169
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData,
                                       test => test.ExpectedDiagnostics.AddRange(Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId,
                                                                                             MessageFormat)));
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
                              internal class First
                              {
                              }
                              internal class Second
                              {
                              }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    /// <summary>
    /// Verifies that an empty class the fix gives a semicolon body, and which shares its line with a field in front of it,
    /// starts on the next line in the column of that line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixGivesAClassThatSharesItsLineWithAFieldInFrontALineOfItsOwn(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    private int _x; public class {|RH5412:A|} { }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     private int _x;
                                     public class A;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an empty class the fix gives a semicolon body, and which shares its line with a class behind it,
    /// keeps its own line, and that the class behind it starts on the next line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixGivesAClassThatSharesItsLineWithAClassBehindItALineOfItsOwn(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    public class {|RH5412:A|} { } public class B
                                    {
                                        public int X;
                                    }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     public class A;
                                     public class B
                                     {
                                         public int X;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an empty class the fix gives a semicolon body, and which shares its line with a field behind it across a
    /// comment, keeps its own line, the comment stays behind the semicolon, and the field starts the next line, under LF and
    /// CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixSeparatesAClassFromAFieldBehindItAcrossAComment(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    public class {|RH5412:A|} { } /* c */ private int _x;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     public class A; /* c */
                                     private int _x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a top-level empty class the fix gives a semicolon body, and which shares its line with a class behind it
    /// across a comment, keeps its own line in column 0, the comment stays behind the semicolon, and the class behind it
    /// starts the next line in column 0, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyFixSeparatesATopLevelClassFromAClassBehindItAcrossAComment(string endOfLine)
    {
        // The final line break gives the document its line ending, so the arm decides the line ending the fix writes
        const string testData = "class {|RH5412:A|} { } /* c */ class B { int X; }\n";
        const string fixedData = "class A; /* c */\nclass B { int X; }\n";

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All of two reported top-level classes on one line gives the result of the single fixes one after
    /// another, in one iteration, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixAllOfTwoTopLevelClassesOnOneLineEqualsTheSingleFixesInOneIteration(string endOfLine)
    {
        // The final line break gives the document its line ending, so the arm decides the line ending the fix writes
        const string testData = "class {|RH5412:A|} { } class {|RH5412:B|} { }\n";
        const string fixedData = "class A;\nclass B;\n";

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All of two reported top-level classes on one line, each followed by a semicolon, gives the result of
    /// the single fixes one after another, in one iteration, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixAllOfTwoTopLevelClassesWithSemicolonsOnOneLineEqualsTheSingleFixesInOneIteration(string endOfLine)
    {
        // The final line break gives the document its line ending, so the arm decides the line ending the fix writes
        const string testData = "class {|RH5412:A|} { }; class {|RH5412:B|} { };\n";
        const string fixedData = "class A;\nclass B;\n";

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All of two reported nested classes on one line gives the result of the single fixes one after
    /// another, in one iteration, without a whitespace-only line between them, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixAllOfTwoNestedClassesOnOneLineEqualsTheSingleFixesInOneIteration(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    class {|RH5412:A|} { } class {|RH5412:B|} { }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     class A;
                                     class B;
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All of two reported nested classes on one line with a comment in the gap between them gives the
    /// result of the single fixes one after another, in one iteration, and the comment stays behind the first semicolon,
    /// under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixAllOfTwoNestedClassesOnOneLineAcrossACommentEqualsTheSingleFixesInOneIteration(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    class {|RH5412:A|} { } /* c */ class {|RH5412:B|} { }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     class A; /* c */
                                     class B;
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of an empty class whose base list is wrapped behind its colon gives the formatter's layout, with the
    /// first base type on the colon's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5412-001")]
    [Requirement("FMT-BREAK-042")]
    public async Task VerifyFixOfClassWithBaseListWrappedBehindItsColonJoinsTheFirstBaseType()
    {
        const string testData = """
                                internal interface I1;

                                internal class {|#0:Example|} :
                                    I1
                                {
                                }
                                """;
        const string fixedData = """
                                 internal interface I1;

                                 internal class Example : I1;
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example of a semicolon behind the braces: a multi-line and a one-line empty body followed
    /// by a semicolon, an empty body whose semicolon stands on the next line, and one whose semicolon carries a comment are
    /// reported, and the fix writes one semicolon behind each header, with the comment behind it
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-001")]
    [Requirement("SHARED-EMPTY-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfSemicolonBehindTheBracesIsFixed(string endOfLine)
    {
        const string testData = """
                                class {|#0:A|}
                                {
                                };

                                class {|#1:B|} { };

                                class {|#2:C|}
                                {
                                }
                                ;

                                class {|#3:D|}
                                {
                                }; // note
                                """;
        const string fixedData = """
                                 class A;

                                 class B;

                                 class C;

                                 class D; // note
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(fixedData, endOfLine),
                     Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies that the fix of an empty class whose semicolon stands on the line below the closing brace removes that line
    /// break with the braces, and that the result keeps the document's line breaks
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySemicolonOnTheLineBelowTheClosingBraceIsFixedWithTheDocumentLineBreaks(string endOfLine)
    {
        const string testData = """
                                namespace N;

                                class {|RH5412:C|}
                                {
                                }
                                ;

                                class D
                                {
                                    int _x;
                                }
                                """;
        const string fixedData = """
                                 namespace N;

                                 class C;

                                 class D
                                 {
                                     int _x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that whitespace and a blank line between the closing brace and the semicolon go with the braces
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-005")]
    public async Task VerifyWhitespaceAndBlankLineBetweenClosingBraceAndSemicolonAreRemoved()
    {
        const string testData = """
                                class {|#0:A|}
                                {
                                } ;

                                class {|#1:B|}
                                {
                                }

                                ;
                                """;
        const string fixedData = """
                                 class A;

                                 class B;
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that a block comment behind the semicolon that follows the closing brace follows the new semicolon
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-005")]
    public async Task VerifyBlockCommentBehindTheSemicolonFollowsTheNewSemicolon()
    {
        const string testData = """
                                class {|#0:A|}
                                {
                                }; /* note */
                                """;
        const string fixedData = """
                                 class A; /* note */
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix converts an empty class with a semicolon behind its braces nested in another class, and leaves
    /// the outer class's braces in place
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-001")]
    [Requirement("SHARED-EMPTY-005")]
    public async Task VerifyNestedEmptyClassWithSemicolonBehindTheBracesIsFixed()
    {
        const string testData = """
                                class H
                                {
                                    class {|#0:I|}
                                    {
                                    };
                                }
                                """;
        const string fixedData = """
                                 class H
                                 {
                                     class I;
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that two one-line empty classes with a semicolon behind their braces, each on a line of its own, are both
    /// fixed, each to one semicolon, also by Fix All in one iteration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-005")]
    public async Task VerifyTwoEmptyClassesWithSemicolonsOnTheirOwnLinesAreFixed()
    {
        const string testData = """
                                class {|#0:A|} { };
                                class {|#1:B|} { };
                                """;
        const string fixedData = """
                                 class A;
                                 class B;
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the specification example of a comment between the closing brace and the semicolon: a line comment behind
    /// the closing brace, a line comment on a line of its own, and a block comment in front of the semicolon on the brace's
    /// line stay behind the new semicolon as written, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfCommentBetweenClosingBraceAndSemicolonIsFixed(string endOfLine)
    {
        const string testData = """
                                class {|RH5412:A|}
                                {
                                } // note
                                ;

                                class {|RH5412:B|}
                                {
                                }
                                // c
                                ;

                                class {|RH5412:C|}
                                {
                                } /* note */;

                                class E;
                                """;
        const string fixedData = """
                                 class A; // note

                                 class B;
                                 // c

                                 class C; /* note */

                                 class E;
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a comment behind the semicolon: behind a line comment of the gap, it follows on
    /// the next line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfCommentBehindTheSemicolonFollowsOnTheNextLine(string endOfLine)
    {
        const string testData = """
                                class {|RH5412:I|}
                                {
                                } // note
                                ; // tail
                                """;
        const string fixedData = """
                                 class I; // note
                                 // tail
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of directives between the closing brace and the semicolon, parsed without a symbol
    /// <c>X</c>: a conditional group that opens and closes in the gap and holds no disabled text, and a <c>#pragma</c>, keep
    /// the fix and stay behind the new semicolon, each with the line break that ends it, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-006")]
    [Requirement("SHARED-EMPTY-007")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfDirectivesBetweenClosingBraceAndSemicolonIsFixed(string endOfLine)
    {
        const string testData = """
                                class {|RH5412:P|}
                                {
                                }
                                #if X
                                #endif
                                ;

                                class {|RH5412:S|}
                                {
                                }
                                #pragma warning disable CS0168
                                ;
                                """;

        // The directive's own line break ends the file; the semicolon's line goes with the semicolon
        const string fixedData = """
                                 class P;
                                 #if X
                                 #endif

                                 class S;
                                 #pragma warning disable CS0168

                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a conditional group with an <c>#else</c> that opens and closes in the gap and holds no disabled text,
    /// parsed without a symbol <c>X</c>, keeps the fix and stays behind the new semicolon, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-007")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyConditionalGroupWithAnElseThatOpensAndClosesInTheGapKeepsTheFix(string endOfLine)
    {
        const string testData = """
                                class {|RH5412:B|}
                                {
                                }
                                #if X
                                #else
                                #endif
                                ;

                                class E;
                                """;
        const string fixedData = """
                                 class B;
                                 #if X
                                 #else
                                 #endif

                                 class E;
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of blank lines in the gap: the blank line in front of a comment of the gap stays,
    /// and the blank line in front of the semicolon goes with it, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfBlankLinesBetweenClosingBraceAndSemicolonIsFixed(string endOfLine)
    {
        const string testData = """
                                class {|RH5412:B|}
                                {
                                }

                                // c

                                ;

                                class E;
                                """;
        const string fixedData = """
                                 class B;

                                 // c

                                 class E;
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that several blank lines in front of a comment of the gap stay as written, although formatting the document
    /// collapses them, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySeveralBlankLinesInFrontOfACommentOfTheGapStayAsWritten(string endOfLine)
    {
        const string testData = """
                                class {|RH5412:B|}
                                {
                                }



                                // c
                                ;

                                class E;
                                """;
        const string fixedData = """
                                 class B;



                                 // c

                                 class E;
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a comment of the gap in a namespace: it keeps its column, and the semicolon's
    /// line goes with the semicolon, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfCommentOfTheGapKeepsItsColumn(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class {|RH5412:B|}
                                    {
                                    }
                                    // c
                                    ;
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class B;
                                     // c
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that comments of the gap in column 0 and in a column deeper than the declaration keep their columns, although
    /// formatting the document indents both, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyCommentsOfTheGapInOtherColumnsKeepTheirColumns(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class {|RH5412:B|}
                                    {
                                    }
                                // c0
                                        // c8
                                    ;
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class B;
                                 // c0
                                         // c8
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered for an empty class in code indented with tabs, because RH5601 reports the tab,
    /// under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-015")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyNoFixIsOfferedForAClassIndentedWithATab(string endOfLine)
    {
        const string testData = "namespace N\n{\n\tclass {|RH5412:B|}\n\t{\n\t}\n\t// c\n\t;\n}";

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of a declaration behind the semicolon on its line: behind a block comment that ends
    /// on the semicolon's line, it is separated onto a line of its own, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfDeclarationBehindTheSemicolonOnItsLineIsSeparated(string endOfLine)
    {
        const string testData = """
                                class {|RH5412:C|}
                                {
                                } /* note */; class E;
                                """;
        const string fixedData = """
                                 class C; /* note */
                                 class E;
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of code behind the semicolon that the removal puts at the start of a line: behind a
    /// line comment, a block comment that ends its line, and a directive of the gap, the next declaration and a comment
    /// behind the semicolon start in the converted declaration's column, without a blank line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfCodeBehindTheSemicolonStartsInTheDeclarationsColumn(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class {|RH5412:B|}
                                    {
                                    } // note
                                    ; class E;

                                    class {|RH5412:C|}
                                    {
                                    } /* note */
                                    ; class F;

                                    class {|RH5412:D|}
                                    {
                                    }
                                #if X
                                #endif
                                    ; class G;

                                    class {|RH5412:H|}
                                    {
                                    } // note
                                    ; // tail
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class B; // note
                                     class E;

                                     class C; /* note */
                                     class F;

                                     class D;
                                 #if X
                                 #endif
                                     class G;

                                     class H; // note
                                     // tail
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a block comment on a line of its own with the semicolon behind it on its line keeps its line, and that
    /// the next declaration follows on the next line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyBlockCommentOnItsOwnLineInFrontOfTheSemicolonKeepsItsLine(string endOfLine)
    {
        const string testData = """
                                class {|RH5412:B|}
                                {
                                }
                                /* c */ ;
                                class E;
                                """;
        const string fixedData = """
                                 class B;
                                 /* c */
                                 class E;
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a declaration behind the semicolon stays on its line behind a block comment of the gap that ends on the
    /// semicolon's line and stands on a line of its own, since it does not share its line with the converted declaration,
    /// under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyDeclarationBehindTheSemicolonStaysBehindABlockCommentOnItsOwnLine(string endOfLine)
    {
        const string testData = """
                                class {|RH5412:B|}
                                {
                                }
                                /* c */ ; class E;
                                """;
        const string fixedData = """
                                 class B;
                                 /* c */ class E;
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a block comment on a line of its own that ends its line in front of the semicolon keeps its line, and
    /// that the semicolon's line goes with the semicolon, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyBlockCommentThatEndsItsLineInFrontOfTheSemicolonKeepsItsLine(string endOfLine)
    {
        const string testData = """
                                class {|RH5412:B|}
                                {
                                }
                                /* c */
                                ;

                                class E;
                                """;
        const string fixedData = """
                                 class B;
                                 /* c */

                                 class E;
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that whitespace at the end of the line of a block comment behind the closing brace goes with the semicolon
    /// on the next line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyWhitespaceBehindABlockCommentOnTheBraceLineGoesWithTheSemicolon(string endOfLine)
    {
        const string testData = "class {|RH5412:B|}\n{\n} /* c */   \n;\n\nclass E;";
        const string fixedData = "class B; /* c */\n\nclass E;";

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a block comment that starts behind the closing brace and ends on the semicolon's line stays behind the
    /// new semicolon with its lines, and the next declaration follows on the next line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyMultiLineBlockCommentEndingOnTheSemicolonLineFollowsTheNewSemicolon(string endOfLine)
    {
        const string testData = """
                                class {|RH5412:B|}
                                {
                                } /* a
                                   b */;
                                class E;
                                """;
        const string fixedData = """
                                 class B; /* a
                                    b */
                                 class E;
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment in front of the declaration behind the semicolon stays in front of it, behind a line comment
    /// of the gap, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyCommentInFrontOfTheNextDeclarationStaysInFrontOfIt(string endOfLine)
    {
        const string testData = """
                                class {|RH5412:A|}
                                {
                                } // note
                                ;
                                // lead
                                class E;
                                """;
        const string fixedData = """
                                 class A; // note
                                 // lead
                                 class E;
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a one-line empty body with a line comment between the closing brace and the semicolon keeps the
    /// comment behind the new semicolon, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyOneLineEmptyBodyWithCommentBetweenClosingBraceAndSemicolonIsFixed(string endOfLine)
    {
        const string testData = """
                                class {|RH5412:A|} { } // note
                                ;

                                class E;
                                """;
        const string fixedData = """
                                 class A; // note

                                 class E;
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a class in a file-scoped namespace with a comment on a line of its own between the closing
    /// brace and the semicolon keeps the comment behind the new semicolon, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyClassInFileScopedNamespaceWithCommentBetweenClosingBraceAndSemicolonIsFixed(string endOfLine)
    {
        const string testData = """
                                namespace N;

                                class {|RH5412:A|}
                                {
                                }
                                // c
                                ;

                                class E;
                                """;
        const string fixedData = """
                                 namespace N;

                                 class A;
                                 // c

                                 class E;
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a class nested in a class with a line comment between the closing brace and the semicolon
    /// keeps the comment behind the new semicolon and the outer class's closing brace on its line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyNestedClassWithCommentBetweenClosingBraceAndSemicolonIsFixed(string endOfLine)
    {
        const string testData = """
                                class O
                                {
                                    class {|RH5412:A|}
                                    {
                                    } // note
                                    ;
                                }
                                """;
        const string fixedData = """
                                 class O
                                 {
                                     class A; // note
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All of two classes, each with a line comment between its closing brace and its semicolon, gives the
    /// result of the single fixes one after another, in one iteration, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-EMPTY-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixAllOfTwoClassesWithCommentsBetweenClosingBraceAndSemicolonEqualsTheSingleFixesInOneIteration(string endOfLine)
    {
        const string testData = """
                                class {|RH5412:A|}
                                {
                                } // a
                                ;
                                class {|RH5412:B|}
                                {
                                } // b
                                ;
                                class E;
                                """;
        const string fixedData = """
                                 class A; // a
                                 class B; // b
                                 class E;
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of region directives between the closing brace and the semicolon: a region that
    /// opens and closes in the gap, a <c>#region</c> in the gap whose <c>#endregion</c> stands behind the semicolon, and an
    /// <c>#endregion</c> in the gap whose <c>#region</c> stands in front of the declaration are reported, and no code fix is
    /// offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-010")]
    public async Task VerifyRegionDirectivesBetweenClosingBraceAndSemicolonAreReportedWithoutCodeFix()
    {
        const string testData = """
                                class {|RH5412:A|}
                                {
                                }
                                #region R
                                #endregion
                                ;

                                class {|RH5412:B|}
                                {
                                }
                                #region R
                                ;
                                #endregion

                                #region R
                                class {|RH5412:C|}
                                {
                                }
                                #endregion
                                ;
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies the specification example of a region around the declaration and its semicolon: a region directive outside
    /// the gap keeps the fix, and the line comment of the gap follows the new semicolon, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-010")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfRegionAroundTheDeclarationAndItsSemicolonKeepsTheFix(string endOfLine)
    {
        const string testData = """
                                #region R
                                class {|RH5412:D|}
                                {
                                } // note
                                ;
                                #endregion
                                """;
        const string fixedData = """
                                 #region R
                                 class D; // note
                                 #endregion
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a gap another build reads differently, parsed without a symbol <c>X</c>: the
    /// semicolon inside a group that the gap opens, disabled text in a group that opens and closes in the gap, and an
    /// <c>#endif</c> in the gap whose <c>#if</c> stands in front of the declaration are reported, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-007")]
    public async Task VerifySpecificationExampleOfGapAnotherBuildReadsDifferentlyIsReportedWithoutCodeFix()
    {
        const string testData = """
                                class {|RH5412:A|}
                                {
                                }
                                #if !X
                                ;
                                #endif

                                class {|RH5412:B|}
                                {
                                }
                                #if X
                                #else
                                ;
                                #endif

                                class {|RH5412:Q|}
                                {
                                }
                                #if X
                                class R;
                                #endif
                                ;

                                #if X
                                class D
                                #else
                                class {|RH5412:H|}
                                {
                                }
                                #endif
                                ;
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that, parsed without symbols <c>X</c> and <c>Y</c>, disabled text without a semicolon in a group that opens and
    /// closes in the gap, an <c>#else</c> with disabled text and an <c>#endif</c> in the gap whose <c>#if</c> stands in front
    /// of the declaration, and an <c>#elif</c> and an <c>#endif</c> in the gap whose <c>#if</c> stands in front of the
    /// declaration withhold the fix, and the declarations stay reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-007")]
    public async Task VerifyDisabledTextOrConditionalDirectiveReachingBeyondTheGapWithholdsTheFix()
    {
        const string testData = """
                                class {|RH5412:B|}
                                {
                                }
                                #if X
                                class D
                                #endif
                                ;

                                #if !X
                                class {|RH5412:C|}
                                {
                                }
                                #else
                                class F
                                #endif
                                ;

                                #if !X
                                class {|RH5412:G|}
                                {
                                }
                                #elif Y
                                #endif
                                ;
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that a nested class whose <c>#if</c> stands in front of it in its containing class, with the <c>#endif</c> in
    /// the gap between its closing brace and its semicolon, is reported, and that no code fix is offered, parsed without a
    /// symbol <c>X</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-007")]
    public async Task VerifyEndifInTheGapOfANestedClassWhoseIfStandsInFrontOfItWithholdsTheFix()
    {
        const string testData = """
                                class C
                                {
                                #if X
                                    int _x = 1
                                #else
                                    class {|RH5412:B|}
                                    {
                                    }
                                #endif
                                    ;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies the specification example of a documentation comment between the closing brace and the semicolon: a
    /// delimited documentation comment behind the closing brace in front of the semicolon, a single-line documentation
    /// comment behind the closing brace, and one on a line of its own with a documented declaration behind the semicolon are
    /// reported, and no code fix is offered, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-008")]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    public async Task VerifySpecificationExampleOfDocumentationCommentBetweenClosingBraceAndSemicolonIsReportedWithoutCodeFix(DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5412:M|}
                                {
                                } /** d */;
                                class O;

                                class {|RH5412:K|}
                                {
                                } /// d
                                ;

                                class {|RH5412:L|}
                                {
                                }
                                /// d
                                ;
                                /// <summary>P</summary>
                                class P;
                                """;

        await VerifyNoCodeFixIsOffered(testData, documentationMode);
    }

    /// <summary>
    /// Verifies the specification example of comments that are not documentation comments: a line comment with four
    /// slashes, the empty block comment <c>/**/</c>, and a comment that starts with <c>/***</c> between the closing brace and the
    /// semicolon keep the fix, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-008")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfCommentsThatAreNotDocumentationCommentsIsFixed(string endOfLine)
    {
        const string testData = """
                                class {|RH5412:K|}
                                {
                                } //// note
                                ;

                                class {|RH5412:L|}
                                {
                                } /**/;

                                class {|RH5412:N|}
                                {
                                } /*** d ***/;
                                """;
        const string fixedData = """
                                 class K; //// note

                                 class L; /**/

                                 class N; /*** d ***/
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment that starts with <c>/***</c> between the closing brace and the semicolon keeps the fix and stays
    /// in its place, and that the documentation of the declaration behind it does not change, in every documentation mode, under
    /// LF and CRLF
    /// </summary>
    /// <param name="source">Source with markup for the expected diagnostic</param>
    /// <param name="fixedSource">Expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-008")]
    [Requirement("SHARED-COMMENT-001")]
    [DataRow("class {|RH5412:K|}\n{\n} /*** d ***/;", "class K; /*** d ***/", DisplayName = "Behind the closing brace")]
    [DataRow("class {|RH5412:K|}\n{\n} /***/;", "class K; /***/", DisplayName = "Of nothing but one star")]
    [DataRow("class {|RH5412:K|}\n{\n}\n/*** d ***/\n;\n\nclass E;", "class K;\n/*** d ***/\n\nclass E;", DisplayName = "On its own line")]
    [DataRow("class {|RH5412:K|}\n{\n}\n/*** d ***/ ; class E;", "class K;\n/*** d ***/ class E;", DisplayName = "In front of a declaration on the line of the semicolon")]
    [DataRow("class {|RH5412:K|}\n{\n}\n/*** d ***/ ;\n/// <summary>P</summary>\nclass P;", "class K;\n/*** d ***/\n/// <summary>P</summary>\nclass P;", DisplayName = "In front of a documented declaration")]
    [DataRow("class {|RH5412:K|}\n{\n} /*** a\n   b ***/;\nclass E;", "class K; /*** a\n   b ***/\nclass E;", DisplayName = "On two lines")]
    public async Task VerifyThreeStarCommentBetweenClosingBraceAndSemicolonKeepsTheFixInEveryDocumentationMode(string source, string fixedSource)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLineAndDocumentationMode(source, fixedSource, endOfLine, DocumentationMode.Parse);
            await VerifyCodeFixWithEndOfLineAndDocumentationMode(source, fixedSource, endOfLine, DocumentationMode.None);
        }
    }

    /// <summary>
    /// Verifies that a comment that starts with <c>/***</c> behind the semicolon keeps the fix behind a line comment of the gap
    /// and follows on the next line, at the end of the file as in the specification example, in front of a declaration on its
    /// line, and in front of a documented declaration, in every documentation mode, under LF and CRLF
    /// </summary>
    /// <param name="source">Source with markup for the expected diagnostic</param>
    /// <param name="fixedSource">Expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-012")]
    [Requirement("SHARED-COMMENT-001")]
    [DataRow("class {|RH5412:K|}\n{\n} // note\n; /*** e ***/", "class K; // note\n/*** e ***/", DisplayName = "At the end of the file")]
    [DataRow("class {|RH5412:K|}\n{\n} // note\n; /*** e ***/ class E;", "class K; // note\n/*** e ***/ class E;", DisplayName = "In front of a declaration on its line")]
    [DataRow("class {|RH5412:K|}\n{\n} // note\n; /*** e ***/\n/// <summary>P</summary>\nclass P;", "class K; // note\n/*** e ***/\n/// <summary>P</summary>\nclass P;", DisplayName = "In front of a documented declaration")]
    public async Task VerifyThreeStarCommentBehindTheSemicolonKeepsTheFixInEveryDocumentationMode(string source, string fixedSource)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLineAndDocumentationMode(source, fixedSource, endOfLine, DocumentationMode.Parse);
            await VerifyCodeFixWithEndOfLineAndDocumentationMode(source, fixedSource, endOfLine, DocumentationMode.None);
        }
    }

    /// <summary>
    /// Verifies that a documentation comment next to a comment that starts with <c>/***</c> withholds the fix, between the
    /// closing brace and the semicolon and behind the semicolon, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-008")]
    [Requirement("SHARED-EMPTY-012")]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    public async Task VerifyDocumentationCommentNextToAThreeStarCommentWithholdsTheFixInEveryDocumentationMode(DocumentationMode documentationMode)
    {
        const string testData = """
                                class {|RH5412:K|}
                                {
                                } /*** a ***/ /** d */;

                                class {|RH5412:L|}
                                {
                                } /*** a ***/ /// d
                                ;

                                class {|RH5412:N|}
                                {
                                } // note
                                ; /*** a ***/ /** d */
                                """;

        await VerifyNoCodeFixIsOffered(testData, documentationMode);
    }

    /// <summary>
    /// Verifies the specification example of the containing namespace's closing brace on the semicolon's line, behind a line
    /// comment of the gap: the removal would put that brace at the start of a line, so the class is reported and no code fix
    /// is offered, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-009")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyContainingNamespaceClosingBraceBehindALineCommentOfTheGapWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class {|RH5412:A|}
                                    {
                                    } // note
                                    ; }
                                """;

        await VerifyNoCodeFixIsOffered(testData.ReplaceLineEndings(endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of the containing class's closing brace on the semicolon's line, behind a block
    /// comment of the gap that ends its line: the removal would put that brace at the start of a line, so the class is
    /// reported and no code fix is offered, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-009")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyContainingClassClosingBraceBehindABlockCommentOfTheGapWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                class O
                                {
                                    class {|RH5412:B|}
                                    {
                                    } /* note */
                                    ; }
                                """;

        await VerifyNoCodeFixIsOffered(testData.ReplaceLineEndings(endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of the containing class's closing brace on the semicolon's line, behind a directive
    /// of the gap, parsed without a symbol <c>X</c>: the removal would put that brace at the start of a line, so the class is
    /// reported and no code fix is offered, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-009")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyContainingClassClosingBraceBehindADirectiveOfTheGapWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                class T
                                {
                                    class {|RH5412:C|}
                                    {
                                    }
                                #if X
                                #endif
                                    ; }
                                """;

        await VerifyNoCodeFixIsOffered(testData.ReplaceLineEndings(endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of the containing namespace's closing brace on a line of its own behind the
    /// semicolon's line: the removal does not move it, so the fix is offered and the line comment of the gap follows the new
    /// semicolon, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-009")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfContainingClosingBraceOnALineOfItsOwnKeepsTheFix(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class {|RH5412:A|}
                                    {
                                    } // note
                                    ;
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class A; // note
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of the containing namespace's closing brace behind the semicolon on the closing
    /// brace's line, behind a block comment that does not end its line: the fix is kept because the removal does not put the
    /// brace at the start of a line, and the brace, which still shares the converted declaration's line, gets a line of its
    /// own in the column of the namespace's line while the comment stays behind the new semicolon, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-006")]
    [Requirement("SHARED-EMPTY-009")]
    [Requirement("SHARED-FIX-007")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyContainingClosingBraceBehindABlockCommentOnItsLineKeepsTheFixAndGetsALineOfItsOwn(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class {|RH5412:A|}
                                    {
                                    } /* note */; }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class A; /* note */
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a block comment between the semicolon and the containing namespace's closing
    /// brace on the semicolon's line: the removal puts the comment, not the brace, at the start of a line, so the fix is
    /// offered and the comment starts in the converted declaration's column with the brace behind it, in every
    /// documentation mode, under LF and CRLF
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-006")]
    [Requirement("SHARED-EMPTY-009")]
    [Requirement("SHARED-EMPTY-012")]
    [DataRow(DocumentationMode.None, "\n", DisplayName = "None LF")]
    [DataRow(DocumentationMode.None, "\r\n", DisplayName = "None CRLF")]
    [DataRow(DocumentationMode.Parse, "\n", DisplayName = "Parse LF")]
    [DataRow(DocumentationMode.Parse, "\r\n", DisplayName = "Parse CRLF")]
    [DataRow(DocumentationMode.Diagnose, "\n", DisplayName = "Diagnose LF")]
    [DataRow(DocumentationMode.Diagnose, "\r\n", DisplayName = "Diagnose CRLF")]
    public async Task VerifyBlockCommentBetweenTheSemicolonAndTheContainingClosingBraceKeepsTheFixInEveryDocumentationMode(DocumentationMode documentationMode,
                                                                                                                           string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class {|RH5412:A|}
                                    {
                                    } // note
                                    ; /* x */ }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class A; // note
                                     /* x */ }
                                 """;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies the specification example of a delimited documentation comment between the semicolon and the containing
    /// namespace's closing brace on the semicolon's line, behind a line comment of the gap: the class is reported and no
    /// code fix is offered, in every documentation mode, under LF and CRLF
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-012")]
    [DataRow(DocumentationMode.None, "\n", DisplayName = "None LF")]
    [DataRow(DocumentationMode.None, "\r\n", DisplayName = "None CRLF")]
    [DataRow(DocumentationMode.Parse, "\n", DisplayName = "Parse LF")]
    [DataRow(DocumentationMode.Parse, "\r\n", DisplayName = "Parse CRLF")]
    [DataRow(DocumentationMode.Diagnose, "\n", DisplayName = "Diagnose LF")]
    [DataRow(DocumentationMode.Diagnose, "\r\n", DisplayName = "Diagnose CRLF")]
    public async Task VerifyDelimitedDocumentationCommentBetweenTheSemicolonAndTheContainingClosingBraceWithholdsTheFixInEveryDocumentationMode(DocumentationMode documentationMode,
                                                                                                                                                string endOfLine)
    {
        const string testData = """
                                namespace O
                                {
                                    class {|RH5412:B|}
                                    {
                                    } // note
                                    ; /** x */ }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies the specification example of a single-line documentation comment behind the semicolon with the containing
    /// namespace's closing brace on the next line, behind a line comment of the gap: the class is reported and no code fix
    /// is offered, in every documentation mode, under LF and CRLF
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-012")]
    [DataRow(DocumentationMode.None, "\n", DisplayName = "None LF")]
    [DataRow(DocumentationMode.None, "\r\n", DisplayName = "None CRLF")]
    [DataRow(DocumentationMode.Parse, "\n", DisplayName = "Parse LF")]
    [DataRow(DocumentationMode.Parse, "\r\n", DisplayName = "Parse CRLF")]
    [DataRow(DocumentationMode.Diagnose, "\n", DisplayName = "Diagnose LF")]
    [DataRow(DocumentationMode.Diagnose, "\r\n", DisplayName = "Diagnose CRLF")]
    public async Task VerifySingleLineDocumentationCommentBehindTheSemicolonWithTheContainingClosingBraceOnTheNextLineWithholdsTheFixInEveryDocumentationMode(DocumentationMode documentationMode,
                                                                                                                                                              string endOfLine)
    {
        const string testData = """
                                namespace P
                                {
                                    class {|RH5412:C|}
                                    {
                                    } // note
                                    ; /// x
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies the specification example of a delimited documentation comment between the semicolon and a member on the
    /// semicolon's line, behind a line comment of the gap: the class is reported and no code fix is offered, in every
    /// documentation mode, under LF and CRLF
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-012")]
    [DataRow(DocumentationMode.None, "\n", DisplayName = "None LF")]
    [DataRow(DocumentationMode.None, "\r\n", DisplayName = "None CRLF")]
    [DataRow(DocumentationMode.Parse, "\n", DisplayName = "Parse LF")]
    [DataRow(DocumentationMode.Parse, "\r\n", DisplayName = "Parse CRLF")]
    [DataRow(DocumentationMode.Diagnose, "\n", DisplayName = "Diagnose LF")]
    [DataRow(DocumentationMode.Diagnose, "\r\n", DisplayName = "Diagnose CRLF")]
    public async Task VerifyDelimitedDocumentationCommentBetweenTheSemicolonAndAMemberWithholdsTheFixInEveryDocumentationMode(DocumentationMode documentationMode,
                                                                                                                              string endOfLine)
    {
        const string testData = """
                                namespace R
                                {
                                    class {|RH5412:G|}
                                    {
                                    } // note
                                    ; /** x */ class E;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies the specification example of a single-line documentation comment behind the semicolon, behind a delimited
    /// comment of the gap that ends on the semicolon's line, where the removal keeps the comment on the converted
    /// declaration's line: the class is reported and no code fix is offered, in every documentation mode, under LF and CRLF
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-012")]
    [DataRow(DocumentationMode.None, "\n", DisplayName = "None LF")]
    [DataRow(DocumentationMode.None, "\r\n", DisplayName = "None CRLF")]
    [DataRow(DocumentationMode.Parse, "\n", DisplayName = "Parse LF")]
    [DataRow(DocumentationMode.Parse, "\r\n", DisplayName = "Parse CRLF")]
    [DataRow(DocumentationMode.Diagnose, "\n", DisplayName = "Diagnose LF")]
    [DataRow(DocumentationMode.Diagnose, "\r\n", DisplayName = "Diagnose CRLF")]
    public async Task VerifySingleLineDocumentationCommentBehindTheSemicolonThatStaysOnTheDeclarationsLineWithholdsTheFixInEveryDocumentationMode(DocumentationMode documentationMode,
                                                                                                                                                  string endOfLine)
    {
        const string testData = """
                                namespace S
                                {
                                    class {|RH5412:K|}
                                    {
                                    } /* note */; /// x
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies the specification example of a delimited documentation comment between the semicolon and a member, behind
    /// a delimited comment of the gap that ends on the semicolon's line, where the removal keeps the comment and the member
    /// on the converted declaration's line: the class is reported and no code fix is offered, in every documentation mode,
    /// under LF and CRLF
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-012")]
    [DataRow(DocumentationMode.None, "\n", DisplayName = "None LF")]
    [DataRow(DocumentationMode.None, "\r\n", DisplayName = "None CRLF")]
    [DataRow(DocumentationMode.Parse, "\n", DisplayName = "Parse LF")]
    [DataRow(DocumentationMode.Parse, "\r\n", DisplayName = "Parse CRLF")]
    [DataRow(DocumentationMode.Diagnose, "\n", DisplayName = "Diagnose LF")]
    [DataRow(DocumentationMode.Diagnose, "\r\n", DisplayName = "Diagnose CRLF")]
    public async Task VerifyDelimitedDocumentationCommentBetweenTheSemicolonAndAMemberThatStaysOnTheDeclarationsLineWithholdsTheFixInEveryDocumentationMode(DocumentationMode documentationMode,
                                                                                                                                                            string endOfLine)
    {
        const string testData = """
                                namespace S
                                {
                                    class {|RH5412:L|}
                                    {
                                    } /* note */; /** x */ class E;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies the specification example of a single-line documentation comment behind the semicolon at the end of the
    /// file, behind a line comment of the gap: the class is reported and no code fix is offered, in every documentation
    /// mode, under LF and CRLF
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-012")]
    [DataRow(DocumentationMode.None, "\n", DisplayName = "None LF")]
    [DataRow(DocumentationMode.None, "\r\n", DisplayName = "None CRLF")]
    [DataRow(DocumentationMode.Parse, "\n", DisplayName = "Parse LF")]
    [DataRow(DocumentationMode.Parse, "\r\n", DisplayName = "Parse CRLF")]
    [DataRow(DocumentationMode.Diagnose, "\n", DisplayName = "Diagnose LF")]
    [DataRow(DocumentationMode.Diagnose, "\r\n", DisplayName = "Diagnose CRLF")]
    public async Task VerifySingleLineDocumentationCommentBehindTheSemicolonAtTheEndOfTheFileWithholdsTheFixInEveryDocumentationMode(DocumentationMode documentationMode,
                                                                                                                                     string endOfLine)
    {
        const string testData = """
                                    class {|RH5412:D|}
                                    {
                                    } // note
                                    ; /// x
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies the specification example of a delimited documentation comment behind the semicolon at the end of the
    /// file, behind a line comment of the gap: the class is reported and no code fix is offered, in every documentation
    /// mode, under LF and CRLF
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-012")]
    [DataRow(DocumentationMode.None, "\n", DisplayName = "None LF")]
    [DataRow(DocumentationMode.None, "\r\n", DisplayName = "None CRLF")]
    [DataRow(DocumentationMode.Parse, "\n", DisplayName = "Parse LF")]
    [DataRow(DocumentationMode.Parse, "\r\n", DisplayName = "Parse CRLF")]
    [DataRow(DocumentationMode.Diagnose, "\n", DisplayName = "Diagnose LF")]
    [DataRow(DocumentationMode.Diagnose, "\r\n", DisplayName = "Diagnose CRLF")]
    public async Task VerifyDelimitedDocumentationCommentBehindTheSemicolonAtTheEndOfTheFileWithholdsTheFixInEveryDocumentationMode(DocumentationMode documentationMode,
                                                                                                                                    string endOfLine)
    {
        const string testData = """
                                    class {|RH5412:F|}
                                    {
                                    } // note
                                    ; /** x */
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine), documentationMode);
    }

    /// <summary>
    /// Verifies the specification example of a line comment behind the semicolon with the containing namespace's closing
    /// brace on the next line, behind a line comment of the gap: the fix is offered and the comment starts in the converted
    /// declaration's column, in every documentation mode, under LF and CRLF
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-012")]
    [DataRow(DocumentationMode.None, "\n", DisplayName = "None LF")]
    [DataRow(DocumentationMode.None, "\r\n", DisplayName = "None CRLF")]
    [DataRow(DocumentationMode.Parse, "\n", DisplayName = "Parse LF")]
    [DataRow(DocumentationMode.Parse, "\r\n", DisplayName = "Parse CRLF")]
    [DataRow(DocumentationMode.Diagnose, "\n", DisplayName = "Diagnose LF")]
    [DataRow(DocumentationMode.Diagnose, "\r\n", DisplayName = "Diagnose CRLF")]
    public async Task VerifyLineCommentBehindTheSemicolonWithTheContainingClosingBraceOnTheNextLineKeepsTheFixInEveryDocumentationMode(DocumentationMode documentationMode,
                                                                                                                                       string endOfLine)
    {
        const string testData = """
                                namespace T
                                {
                                    class {|RH5412:H|}
                                    {
                                    } // note
                                    ; // tail
                                }
                                """;
        const string fixedData = """
                                 namespace T
                                 {
                                     class H; // note
                                     // tail
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies the specification example of a line comment behind the semicolon at the end of the file, behind a line
    /// comment of the gap: the fix is offered and the comment starts in the converted declaration's column, in every
    /// documentation mode, under LF and CRLF
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-012")]
    [DataRow(DocumentationMode.None, "\n", DisplayName = "None LF")]
    [DataRow(DocumentationMode.None, "\r\n", DisplayName = "None CRLF")]
    [DataRow(DocumentationMode.Parse, "\n", DisplayName = "Parse LF")]
    [DataRow(DocumentationMode.Parse, "\r\n", DisplayName = "Parse CRLF")]
    [DataRow(DocumentationMode.Diagnose, "\n", DisplayName = "Diagnose LF")]
    [DataRow(DocumentationMode.Diagnose, "\r\n", DisplayName = "Diagnose CRLF")]
    public async Task VerifyLineCommentBehindTheSemicolonAtTheEndOfTheFileKeepsTheFixInEveryDocumentationMode(DocumentationMode documentationMode,
                                                                                                              string endOfLine)
    {
        const string testData = """
                                    class {|RH5412:D|}
                                    {
                                    } // note
                                    ; // x
                                """;
        const string fixedData = """
                                     class D; // note
                                     // x
                                 """;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that a line comment with four slashes behind the semicolon is no documentation comment: behind a line
    /// comment of the gap, with the containing namespace's closing brace on the next line, the fix is offered and the
    /// comment starts in the converted declaration's column, in every documentation mode, under LF and CRLF
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-012")]
    [DataRow(DocumentationMode.None, "\n", DisplayName = "None LF")]
    [DataRow(DocumentationMode.None, "\r\n", DisplayName = "None CRLF")]
    [DataRow(DocumentationMode.Parse, "\n", DisplayName = "Parse LF")]
    [DataRow(DocumentationMode.Parse, "\r\n", DisplayName = "Parse CRLF")]
    [DataRow(DocumentationMode.Diagnose, "\n", DisplayName = "Diagnose LF")]
    [DataRow(DocumentationMode.Diagnose, "\r\n", DisplayName = "Diagnose CRLF")]
    public async Task VerifyLineCommentWithFourSlashesBehindTheSemicolonKeepsTheFixInEveryDocumentationMode(DocumentationMode documentationMode,
                                                                                                            string endOfLine)
    {
        const string testData = """
                                namespace U
                                {
                                    class {|RH5412:C|}
                                    {
                                    } // note
                                    ; //// x
                                }
                                """;
        const string fixedData = """
                                 namespace U
                                 {
                                     class C; // note
                                     //// x
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that the empty block comment <c>/**/</c> behind the semicolon is no documentation comment: behind a line
    /// comment of the gap, in front of a member on the semicolon's line, the fix is offered and the comment starts in the
    /// converted declaration's column with the member behind it, in every documentation mode, under LF and CRLF
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-012")]
    [DataRow(DocumentationMode.None, "\n", DisplayName = "None LF")]
    [DataRow(DocumentationMode.None, "\r\n", DisplayName = "None CRLF")]
    [DataRow(DocumentationMode.Parse, "\n", DisplayName = "Parse LF")]
    [DataRow(DocumentationMode.Parse, "\r\n", DisplayName = "Parse CRLF")]
    [DataRow(DocumentationMode.Diagnose, "\n", DisplayName = "Diagnose LF")]
    [DataRow(DocumentationMode.Diagnose, "\r\n", DisplayName = "Diagnose CRLF")]
    public async Task VerifyEmptyBlockCommentBetweenTheSemicolonAndAMemberKeepsTheFixInEveryDocumentationMode(DocumentationMode documentationMode,
                                                                                                              string endOfLine)
    {
        const string testData = """
                                namespace V
                                {
                                    class {|RH5412:G|}
                                    {
                                    } // note
                                    ; /**/ class E;
                                }
                                """;
        const string fixedData = """
                                 namespace V
                                 {
                                     class G; // note
                                     /**/ class E;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies that a documentation comment behind the semicolon of a declaration with nothing but whitespace and line
    /// breaks between its closing brace and its semicolon keeps the fix: the comment follows the new semicolon on its line,
    /// in every documentation mode, under LF and CRLF
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-012")]
    [DataRow(DocumentationMode.None, "\n", DisplayName = "None LF")]
    [DataRow(DocumentationMode.None, "\r\n", DisplayName = "None CRLF")]
    [DataRow(DocumentationMode.Parse, "\n", DisplayName = "Parse LF")]
    [DataRow(DocumentationMode.Parse, "\r\n", DisplayName = "Parse CRLF")]
    [DataRow(DocumentationMode.Diagnose, "\n", DisplayName = "Diagnose LF")]
    [DataRow(DocumentationMode.Diagnose, "\r\n", DisplayName = "Diagnose CRLF")]
    public async Task VerifyDocumentationCommentBehindTheSemicolonWithAWhitespaceOnlyGapKeepsTheFixInEveryDocumentationMode(DocumentationMode documentationMode,
                                                                                                                            string endOfLine)
    {
        const string testData = """
                                namespace W
                                {
                                    class {|RH5412:A|}
                                    {
                                    }; /** x */
                                    class E;
                                }
                                """;
        const string fixedData = """
                                 namespace W
                                 {
                                     class A; /** x */
                                     class E;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLineAndDocumentationMode(testData, fixedData, endOfLine, documentationMode);
    }

    /// <summary>
    /// Verifies the specification example of a declaration behind a namespace's opening brace on its line, with a member and
    /// a comment behind the semicolon: the line does not begin with a member, so the classes are reported and no code fix is
    /// offered, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-011")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfDeclarationBehindANamespacesOpeningBraceOnItsLineWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                namespace N { class {|RH5412:A|}
                                {
                                } // note
                                ; class E;
                                }

                                namespace O { class {|RH5412:B|}
                                {
                                } // note
                                ; // tail
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData.ReplaceLineEndings(endOfLine));
    }

    /// <summary>
    /// Verifies that a nested class written behind its containing class's opening brace on its line, with a member behind
    /// the semicolon, is reported, and that no code fix is offered, because its line does not begin with a member, under LF
    /// and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-011")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyNestedClassBehindItsContainingClassesOpeningBraceOnItsLineWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                class O { class {|RH5412:A|}
                                {
                                } // note
                                ; class E;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData.ReplaceLineEndings(endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of nothing behind the semicolon on its line, where the declaration's line does not
    /// begin with a member, and of a line that begins with the declaration's attribute list: both keep the fix, under LF and
    /// CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-011")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfDeclarationWhoseRemovalPutsNothingAtALineStartOrWhoseLineBeginsWithAnAttributeKeepsTheFix(string endOfLine)
    {
        const string testData = """
                                using System;

                                namespace N { class {|RH5412:A|}
                                {
                                } // note
                                ;
                                }

                                namespace O
                                {
                                    [Serializable] class {|RH5412:B|}
                                    {
                                    } // note
                                    ; class E;
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 namespace N { class A; // note
                                 }

                                 namespace O
                                 {
                                     [Serializable]
                                     class B; // note
                                     class E;
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a declaration whose line begins with a member in front of it in the same member list keeps the fix: the
    /// line begins with a member, so the member behind the semicolon starts in the converted declaration's column and the
    /// member in front is separated onto a line of its own, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-011")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyDeclarationWhoseLineBeginsWithAMemberInFrontOfItKeepsTheFix(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class X; class {|RH5412:A|}
                                    {
                                    } // note
                                    ; class E;
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class X;
                                     class A; // note
                                     class E;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of declarations behind the closing brace of a sibling on its last line, with a
    /// member behind the semicolon and without a semicolon: the chain starts on the line of the sibling, which begins with a
    /// member, so both fixes are offered and each declaration gets a line of its own in that line's column, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-011")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfDeclarationsBehindTheClosingBraceOfASiblingKeepTheFix(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class B
                                    {
                                        int _x;
                                    } class {|RH5412:A|}
                                    {
                                    } // note
                                    ; class E;

                                    class F
                                    {
                                        int _y;
                                    } class {|RH5412:G|}
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class B
                                     {
                                         int _x;
                                     }
                                     class A; // note
                                     class E;

                                     class F
                                     {
                                         int _y;
                                     }
                                     class G;
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a declaration behind the continuation of a sibling's wrapped initializer: the
    /// chain starts on the line of the sibling, so the declaration and the member behind its semicolon start in the column of
    /// that line, not in the column of the declaration's own line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-006")]
    [Requirement("SHARED-EMPTY-011")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfDeclarationBehindTheContinuationOfASiblingsInitializerTakesTheColumnOfTheSiblingsLine(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class B
                                    {
                                        static int Compute(int a, int b) => a;

                                        int _a = Compute(1,
                                                         2); class {|RH5412:A|}
                                        {
                                        } // note
                                        ; class E;
                                    }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class B
                                     {
                                         static int Compute(int a, int b) => a;

                                         int _a = Compute(1,
                                                          2);
                                         class A; // note
                                         class E;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that only whitespace behind the semicolon at the end of the file, behind a line comment of the gap, keeps
    /// the fix where the declaration's line does not begin with a member — behind a using directive, or behind the tail of
    /// a multi-line comment —, and that the whitespace goes with the semicolon's text, so no line of whitespace is left
    /// behind the comment's line break, under LF and CRLF
    /// </summary>
    /// <param name="prefix">What stands in front of the declaration on the lines up to and including its own</param>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-006")]
    [Requirement("SHARED-EMPTY-011")]
    [DataRow("using System; ", "\n", DisplayName = "Using directive LF")]
    [DataRow("using System; ", "\r\n", DisplayName = "Using directive CRLF")]
    [DataRow("/* x\n */ ", "\n", DisplayName = "Comment tail LF")]
    [DataRow("/* x\n */ ", "\r\n", DisplayName = "Comment tail CRLF")]
    public async Task VerifyWhitespaceBehindTheSemicolonAtTheEndOfTheFileGoesWithItWhereTheLineDoesNotBeginWithAMember(string prefix,
                                                                                                                       string endOfLine)
    {
        var testData = prefix + "class {|RH5412:A|}\n{\n} // note\n;   ";
        var fixedData = prefix + "class A; // note\n";

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of the other side: a declaration behind the closing brace of a sibling whose chain
    /// starts on the header of a namespace written on one line is reported, and no code fix is offered, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-011")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySpecificationExampleOfDeclarationWhoseChainStartsOnANamespacesHeaderWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                namespace N { class B
                                    {
                                        int _x;
                                    } class {|RH5412:A|}
                                    {
                                    } // note
                                    ; class E;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData.ReplaceLineEndings(endOfLine));
    }

    /// <summary>
    /// Verifies that every order of the single fixes of three empty classes, each starting behind the semicolon of the one in
    /// front of it, with a comment between its braces and its semicolon, gives the result of Fix All: each class's chain
    /// starts on the line of the first class, which begins with a member, under LF and CRLF
    /// </summary>
    /// <param name="order">The names of the classes in the order their fixes are applied</param>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("PQR", "\n")]
    [DataRow("PQR", "\r\n")]
    [DataRow("PRQ", "\n")]
    [DataRow("PRQ", "\r\n")]
    [DataRow("QPR", "\n")]
    [DataRow("QPR", "\r\n")]
    [DataRow("QRP", "\n")]
    [DataRow("QRP", "\r\n")]
    [DataRow("RPQ", "\n")]
    [DataRow("RPQ", "\r\n")]
    [DataRow("RQP", "\n")]
    [DataRow("RQP", "\r\n")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-007")]
    [Requirement("SHARED-EMPTY-006")]
    public async Task EveryOrderOfTheSingleFixesOfChainedEmptyClassesGivesTheResultOfFixAll(string order, string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class P
                                    {
                                    } // p
                                    ; class Q
                                    {
                                    } // q
                                    ; class R
                                    {
                                    } // r
                                    ; class S;
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class P; // p
                                     class Q; // q
                                     class R; // r
                                     class S;
                                 }
                                 """;

        var actual = await ApplyCodeFixesAtInOrderAsync(ConvertEndOfLine(testData, endOfLine),
                                                        RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId,
                                                        order.Select(name => (Func<SyntaxNode, Location>)(root => root.DescendantNodes()
                                                                                                                      .OfType<ClassDeclarationSyntax>()
                                                                                                                      .Single(declaration => declaration.Identifier.ValueText
                                                                                                                                             == name.ToString())
                                                                                                                      .Identifier
                                                                                                                      .GetLocation()))
                                                             .ToArray());

        Assert.AreEqual(ConvertEndOfLine(fixedData, endOfLine), actual, $"The fixes applied in the order {order} must give the result of Fix All.");

        await Verify(actual);
    }

    /// <summary>
    /// Verifies that a declaration behind the closing brace of a sibling in a file-scoped namespace gets a line of its own in
    /// the column of the sibling's line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyDeclarationBehindTheClosingBraceOfASiblingInAFileScopedNamespaceGetsALineOfItsOwn(string endOfLine)
    {
        const string testData = """
                                namespace N;

                                class B
                                {
                                    int _x;
                                } class {|RH5412:A|}
                                {
                                }
                                """;
        const string fixedData = """
                                 namespace N;

                                 class B
                                 {
                                     int _x;
                                 }
                                 class A;
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a declaration behind the continuation of a top-level statement gets a line of its own in the column of the
    /// statement's line: the statement is a member of the file's list, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-007")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyDeclarationBehindTheContinuationOfATopLevelStatementGetsALineOfItsOwn(string endOfLine)
    {
        const string testData = """
                                static void Foo(int a, int b)
                                {
                                }

                                Foo(1,
                                    2); class {|RH5412:A|}
                                {
                                }
                                """;
        const string fixedData = """
                                 static void Foo(int a, int b)
                                 {
                                 }

                                 Foo(1,
                                     2);
                                 class A;
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(fixedData, endOfLine),
                     test => test.SolutionTransforms.Add((solution, projectId) => solution.WithProjectCompilationOptions(projectId,
                                                                                                                         solution.GetProject(projectId)
                                                                                                                                 .CompilationOptions
                                                                                                                                 .WithOutputKind(OutputKind.ConsoleApplication))));
    }

    /// <summary>
    /// Verifies that under C# 11 an empty class with a semicolon behind its braces is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5412-001")]
    public async Task VerifyEmptyClassWithSemicolonBehindTheBracesIsNotReportedUnderCSharp11()
    {
        const string testData = """
                                class A
                                {
                                };

                                class B { };
                                """;

        await Verify(testData,
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyLanguageVersion(solution,
                                                                                                       projectId,
                                                                                                       LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies that an empty class with a semicolon behind its braces is reported under C# 12, the first version with
    /// semicolon class declarations
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5412-001")]
    public async Task VerifyEmptyClassWithSemicolonBehindTheBracesIsReportedUnderCSharp12()
    {
        const string testData = """
                                class {|#0:A|}
                                {
                                };
                                """;

        await Verify(testData,
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyLanguageVersion(solution,
                                                                                                       projectId,
                                                                                                       LanguageVersion.CSharp12)),
                     Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example of SHARED-EMPTY-004 for disabled text behind the closing brace with no semicolon
    /// token behind it, parsed without a symbol <c>X</c>: FMT-STRUCT-018 keeps the braces, so the class is reported and no
    /// code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-004")]
    public async Task VerifySpecificationExampleOfDisabledTextBehindTheBracesIsReportedWithoutCodeFix()
    {
        const string testData = """
                                class {|RH5412:E|}
                                {
                                }
                                #if X
                                ;
                                #endif
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that disabled text behind the closing brace that holds a declaration rather than a semicolon withholds the fix
    /// too, since no disabled text is read: the class is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-004")]
    public async Task VerifyDisabledDeclarationBehindTheBracesIsReportedWithoutCodeFix()
    {
        const string testData = """
                                class {|RH5412:E|}
                                {
                                }
                                #if DEBUG
                                class F
                                {
                                    int _x;
                                }
                                #endif
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies the other side of the disabled-text case: a conditional group without disabled text behind the closing brace,
    /// with no semicolon behind it, keeps the fix, which converts the class and leaves the group behind it
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-004")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyGroupWithoutDisabledTextBehindTheBracesKeepsTheFix(string endOfLine)
    {
        const string testData = """
                                class {|RH5412:E|}
                                {
                                }
                                #if X
                                #endif
                                class G;
                                """;
        const string fixedData = """
                                 class E;
                                 #if X
                                 #endif
                                 class G;
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a conditional group between the attribute lists of an empty class followed by a semicolon withholds the
    /// fix, parsed without a symbol <c>X</c>: the group stands inside the declaration, so the formatter keeps the semicolon and
    /// the braces (FMT-STRUCT-031, FMT-STRUCT-018), and the class is reported without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-EMPTY-004")]
    public async Task VerifyConditionalGroupBetweenTheAttributeListsInFrontOfASemicolonIsReportedWithoutCodeFix()
    {
        const string testData = """
                                [System.Obsolete]
                                #if !X
                                [System.Serializable]
                                #endif
                                class {|RH5412:F|}
                                {
                                }
                                ;
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies the change doc's code-fix result: the fix formats the whole type declaration, so the line break behind the
    /// <c>class</c> keyword is joined in the fixed declaration, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">The line break of the source and the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-BREAK-066")]
    public async Task VerifyFixJoinsTheLineBreakBehindTheClassKeyword(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    class
                                        {|RH5412:C|}
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     class C;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment between the <c>class</c> keyword and the name, which the formatter refuses, withholds the fix,
    /// while the declaration stays reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    public async Task VerifyCommentBetweenTheKeywordAndTheNameWithholdsFix()
    {
        const string testData = """
                                class /* c */ {|#0:A|}
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData,
                                       test => test.ExpectedDiagnostics.AddRange(Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId,
                                                                                             MessageFormat)));
    }

    /// <summary>
    /// Verifies that the closing brace of the namespace behind the class declaration converted to a semicolon declaration gets
    /// a line of its own, in the column of the line on which the namespace starts, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task FixGivesTheClosingBraceOfTheNamespaceBehindTheConvertedClassALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                namespace N
                                {
                                    class {|RH5412:D|} { } }
                                """;
        const string fixedCode = """
                                 namespace N
                                 {
                                     class D;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of an empty class with two <c>typevar:</c> lists lays the lists out as the formatter does: each on a
    /// line of its own and not merged, with the class on the line behind them
    /// </summary>
    /// <param name="endOfLine">The line ending of the source and of the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-STRUCT-029")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyTypevarListsOfAnEmptyClassStayOnTheirOwnLinesAfterTheFix(string endOfLine)
    {
        const string testData = """
                                using System;

                                class A : Attribute;
                                class B : Attribute;

                                [typevar: A] [typevar: B]
                                class {|RH5412:D|}<T>
                                {
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class A : Attribute;
                                 class B : Attribute;

                                 [typevar: A]
                                 [typevar: B]
                                 class D<T>;
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, which formats the class through the formatter, places an attribute list with a comment between
    /// its brackets on a line of its own, like every other list, with the comment between the same two tokens
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5412-001")]
    public async Task VerifyFixPlacesAnAttributeListWithACommentBetweenItsBracketsOnALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class A : Attribute;

                                [A /* c */] class {|RH5412:E|}
                                {
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class A : Attribute;

                                 [A /* c */]
                                 class E;
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Applies the given C# language version to the test project parse options
    /// </summary>
    /// <param name="solution">Solution</param>
    /// <param name="projectId">Project ID</param>
    /// <param name="languageVersion">Language version</param>
    /// <returns>Solution</returns>
    private static Solution ApplyLanguageVersion(Solution solution, ProjectId projectId, LanguageVersion languageVersion)
    {
        var project = solution.GetProject(projectId);

        if (project?.ParseOptions is CSharpParseOptions parseOptions)
        {
            solution = solution.WithProjectParseOptions(projectId, parseOptions.WithLanguageVersion(languageVersion));
        }

        return solution;
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source and the result of the code fix with the syntax tree parsed in the given
    /// documentation mode and every line break of both texts written as <paramref name="endOfLine"/>. In
    /// <see cref="DocumentationMode.Parse"/>, the mode of the raw application, it also asserts that the fix applied to the
    /// source without markup returns exactly the expected text, line endings included
    /// </summary>
    /// <param name="source">The source text with markup for the expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text, without markup</param>
    /// <param name="endOfLine">Line break of both texts</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyCodeFixWithEndOfLineAndDocumentationMode(string source,
                                                                             string fixedSource,
                                                                             string endOfLine,
                                                                             DocumentationMode documentationMode)
    {
        var sourceWithEndOfLine = ConvertEndOfLine(source, endOfLine);
        var fixedSourceWithEndOfLine = ConvertEndOfLine(fixedSource, endOfLine);

        await Verify(sourceWithEndOfLine,
                     fixedSourceWithEndOfLine,
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                      projectId,
                                                                                                                      documentationMode)));

        if (documentationMode == DocumentationMode.Parse)
        {
            Assert.AreEqual(fixedSourceWithEndOfLine, await ApplyCodeFixAsync(RemoveMarkup(sourceWithEndOfLine)).ConfigureAwait(false));
        }
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class {|#0:First|}
                                {
                                }
                                internal class {|#1:Second|}
                                {
                                }
                                """;

        const string fixedCode = """
                                 internal class First;
                                 internal class Second;
                                 """;

        // The two empty classes are adjacent with no blank line between them, so the first fix's collapsed
        // replacement span directly abuts the second occurrence's leading trivia
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
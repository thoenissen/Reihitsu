using System;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesAnalyzer"/> and <see cref="RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesCodeFixProvider"/>.
/// No reference provides the aliases of the sources, so no test compares compiler diagnostics
/// </summary>
[TestClass]
public class RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesAnalyzerTests : BatchCodeFixTestsBase<RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesAnalyzer, RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that a directive behind another one on its line is reported, in the file and in a namespace, with a comment, a space, or
    /// nothing between the two
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-001")]
    [Requirement("RH5119-002")]
    public async Task DirectiveBehindAnotherDirectiveIsReported()
    {
        const string testCode = """
                                extern alias A; {|RH5119:extern alias B;|}
                                extern alias D; /* text */ {|RH5119:extern alias E;|}
                                extern alias F;{|RH5119:extern alias G;|}

                                namespace N
                                {
                                    extern alias H; {|RH5119:extern alias I;|}

                                    class C
                                    {
                                    }
                                }
                                """;

        await VerifyWithoutCompilerDiagnostics(testCode);
    }

    /// <summary>
    /// Verifies that a directive on a later line than the semicolon in front of it is not reported, whatever the gap holds and whether or
    /// not documentation comments are parsed
    /// </summary>
    /// <param name="gap">Text between the semicolon and the directive</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [DataRow(" // c\n")]
    [DataRow(" /// c\n")]
    [DataRow(" /* a\nb */ ")]
    [DataRow(" /* a\r\nb */ ")]
    [DataRow(" /** a\nb */ ")]
    [DataRow("\n/* a */ ")]
    [DataRow("\n#pragma warning disable CS8020\n")]
    [DataRow("\n#if NEVER\nextern alias W;\n#endif\n")]
    public async Task NoDiagnosticWhenALineBreakSeparatesTheDirectiveFromTheElementInFront(string gap)
    {
        var testCode = $"extern alias X;{gap}extern alias Y;\n\nnamespace N;{gap}extern alias Z;\n\nclass C\n{{\n}}\n";

        foreach (var documentationMode in new[] { DocumentationMode.Parse, DocumentationMode.None })
        {
            await Verify(testCode,
                         test =>
                         {
                             test.CompilerDiagnostics = CompilerDiagnostics.None;
                             test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                      projectId,
                                                                                                                      documentationMode));
                         });
        }
    }

    /// <summary>
    /// Verifies that a directive behind a namespace's opening brace is not reported, whether the brace stands on the line of the
    /// <c>namespace</c> keyword or on its own line
    /// </summary>
    /// <param name="head">Head of the namespace with its opening brace</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-001")]
    [DataRow("namespace N { ")]
    [DataRow("namespace N {")]
    [DataRow("namespace N\n{ ")]
    public async Task NoDiagnosticBehindTheOpeningBraceOfANamespace(string head)
    {
        await VerifyWithoutCompilerDiagnostics($"{head}extern alias X;\n    extern alias Y;\n\n    class C\n    {{\n    }}\n}}\n");
    }

    /// <summary>
    /// Verifies that a directive behind a namespace's name is not reported when the opening brace is missing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-001")]
    public async Task NoDiagnosticBehindANamespaceWithoutAnOpeningBrace()
    {
        await VerifyWithoutCompilerDiagnostics("namespace N extern alias X;\n\n    class C\n    {\n    }\n}\n");
    }

    /// <summary>
    /// Verifies that code behind a directive on its line does not make the directive reported
    /// </summary>
    /// <param name="code">Code behind the directive</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-001")]
    [DataRow("class C\n{\n}\n")]
    [DataRow("using System;\n\nclass C\n{\n}\n")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n\nclass C\n{\n}\n")]
    public async Task NoDiagnosticForDirectiveWithOtherCodeBehindIt(string code)
    {
        await VerifyWithoutCompilerDiagnostics($"extern alias X; {code}");
    }

    /// <summary>
    /// Verifies that a directive behind a using directive or an attribute list, where the language allows none, is not reported
    /// </summary>
    /// <param name="element">Element in front of the directive</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-001")]
    [DataRow("using System;")]
    [DataRow("[assembly: System.CLSCompliant(true)]")]
    public async Task NoDiagnosticBehindAnElementThatMayNotPrecedeADirective(string element)
    {
        await VerifyWithoutCompilerDiagnostics($"{element} extern alias X;\n\nclass C\n{{\n}}\n");
    }

    /// <summary>
    /// Verifies that the second and the third of three directives on a line are reported and that each directive is moved to the
    /// indentation of its block, in the file and in a namespace, in one Fix All iteration
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-001")]
    [Requirement("RH5119-002")]
    [Requirement("RH5119-003")]
    [Requirement("SHARED-USING-010")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task EveryDirectiveMovesOntoItsOwnLine(string endOfLine)
    {
        const string testCode = """
                                extern alias X; {|RH5119:extern alias Y;|} {|RH5119:extern alias Z;|}

                                namespace N
                                {
                                    extern alias V;{|RH5119:extern alias W;|}

                                    class C
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 extern alias X;
                                 extern alias Y;
                                 extern alias Z;

                                 namespace N
                                 {
                                     extern alias V;
                                     extern alias W;

                                     class C
                                     {
                                     }
                                 }
                                 """;

        await VerifySeveralFixes(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that whitespace of any length between two directives is replaced as a whole, so the fix leaves none at the end of the
    /// line
    /// </summary>
    /// <param name="gap">Whitespace between the two directives</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-001")]
    [Requirement("RH5119-003")]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("    ")]
    [DataRow("\f")]
    [DataRow("\u00A0")]
    public async Task WhitespaceBetweenTheDirectivesIsReplaced(string gap)
    {
        await VerifySingleFix($"extern alias X;{gap}{{|RH5119:extern alias Y;|}}\n\nclass C\n{{\n}}\n",
                              "extern alias X;\nextern alias Y;\n\nclass C\n{\n}\n");
    }

    /// <summary>
    /// Verifies that a directive behind the head of a file-scoped namespace is reported and moved without a blank line
    /// </summary>
    /// <param name="gap">Whitespace between the head and the directive</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-001")]
    [Requirement("RH5119-003")]
    [DataRow("")]
    [DataRow(" ")]
    public async Task DirectiveBehindFileScopedNamespaceHeadIsMovedWithoutABlankLine(string gap)
    {
        await VerifySingleFix($"namespace N;{gap}{{|RH5119:extern alias X;|}}\n\nclass C\n{{\n}}\n",
                              "namespace N;\nextern alias X;\n\nclass C\n{\n}\n");
    }

    /// <summary>
    /// Verifies that every directive behind the head of a file-scoped namespace is reported, the first one included, and that one Fix All
    /// iteration moves all of them
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-002")]
    [Requirement("RH5119-003")]
    [Requirement("SHARED-USING-010")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task EveryDirectiveBehindFileScopedNamespaceHeadIsReportedAndMoved(string endOfLine)
    {
        const string testCode = """
                                namespace N; {|RH5119:extern alias X;|} {|RH5119:extern alias Y;|}

                                class C
                                {
                                }
                                """;
        const string fixedCode = """
                                 namespace N;
                                 extern alias X;
                                 extern alias Y;

                                 class C
                                 {
                                 }
                                 """;

        await VerifySeveralFixes(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that only the directive is moved when the head of the file-scoped namespace in front of it shares its line with a
    /// directive of the file
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-001")]
    [Requirement("RH5119-003")]
    public async Task NamespaceHeadBehindADirectiveOfTheFileStaysOnItsLine()
    {
        await VerifySingleFix("extern alias A; namespace N; {|RH5119:extern alias B;|}\n\nclass C\n{\n}\n",
                              "extern alias A; namespace N;\nextern alias B;\n\nclass C\n{\n}\n");
    }

    /// <summary>
    /// Verifies that a directive in a nested namespace is moved to the indentation of that namespace's directives
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-001")]
    [Requirement("RH5119-003")]
    [Requirement("SHARED-USING-010")]
    public async Task DirectiveInNestedNamespaceIsMovedToItsIndentation()
    {
        const string testCode = """
                                namespace Outer
                                {
                                    extern alias X;

                                    namespace Inner
                                    {
                                        extern alias Y; {|RH5119:extern alias Z;|}

                                        class C
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 namespace Outer
                                 {
                                     extern alias X;

                                     namespace Inner
                                     {
                                         extern alias Y;
                                         extern alias Z;

                                         class C
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifySingleFix(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a directive behind one that stands behind a namespace's opening brace takes the indentation of the line that starts
    /// with <c>namespace</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-001")]
    [Requirement("RH5119-003")]
    [Requirement("SHARED-USING-010")]
    public async Task DirectiveBehindTheOneBehindAnOpeningBraceTakesTheIndentationOfTheNamespaceLine()
    {
        const string testCode = """
                                namespace N { extern alias X; {|RH5119:extern alias Y;|}

                                    class C
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 namespace N { extern alias X;
                                 extern alias Y;

                                     class C
                                     {
                                     }
                                 }
                                 """;

        await VerifySingleFix(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the line on which the block's first directive starts decides the indentation, not the line that is split
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-003")]
    [Requirement("SHARED-USING-010")]
    public async Task IndentationIsNotTheOneOfTheLineThatIsSplit()
    {
        const string testCode = """
                                extern alias X;
                                  extern alias Y; {|RH5119:extern alias Z;|}

                                class C
                                {
                                }
                                """;
        const string fixedCode = """
                                 extern alias X;
                                   extern alias Y;
                                 extern alias Z;

                                 class C
                                 {
                                 }
                                 """;

        await VerifySingleFix(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a directive behind a later line of the wrapped first directive takes the indentation of the line on which that
    /// directive starts
    /// </summary>
    /// <param name="firstDirective">First directive, on two lines</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-003")]
    [Requirement("SHARED-USING-010")]
    [DataRow("extern alias\n    X;")]
    [DataRow("extern alias X\n    ;")]
    public async Task IndentationIsNotTheOneOfALaterLineOfTheFirstDirective(string firstDirective)
    {
        await VerifySingleFix($"{firstDirective} {{|RH5119:extern alias Y;|}}\n\nclass C\n{{\n}}\n",
                              $"{firstDirective}\nextern alias Y;\n\nclass C\n{{\n}}\n");
    }

    /// <summary>
    /// Verifies that the line of a first directive behind a namespace's opening brace decides the indentation of a directive on a later
    /// line as well
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-003")]
    [Requirement("SHARED-USING-010")]
    public async Task FirstDirectiveBehindAnOpeningBraceDecidesTheIndentationOfALaterLine()
    {
        const string testCode = """
                                namespace N { extern alias X;
                                    extern alias Y; {|RH5119:extern alias Z;|}

                                    class C
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 namespace N { extern alias X;
                                     extern alias Y;
                                 extern alias Z;

                                     class C
                                     {
                                     }
                                 }
                                 """;

        await VerifySingleFix(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a directive that is itself the first of its block takes the indentation of the line it stood on, which begins with
    /// the name of the file-scoped namespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-003")]
    [Requirement("SHARED-USING-010")]
    public async Task DirectiveBehindWrappedFileScopedNamespaceHeadTakesTheIndentationOfItsLine()
    {
        await VerifySingleFix("namespace\n    N; {|RH5119:extern alias X;|}\n\nclass C\n{\n}\n",
                              "namespace\n    N;\n    extern alias X;\n\nclass C\n{\n}\n");
    }

    /// <summary>
    /// Verifies that the indentation is that of the line on which a comment starts when the line of the block's first directive begins
    /// inside that comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-003")]
    [Requirement("SHARED-USING-010")]
    public async Task IndentationIsThatOfTheCommentInWhichTheLineOfTheFirstDirectiveBegins()
    {
        const string testCode = """
                                namespace N
                                {
                                  /* a
                                      b */ extern alias X;
                                    extern alias Y; {|RH5119:extern alias Z;|}

                                    class C
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 namespace N
                                 {
                                   /* a
                                       b */ extern alias X;
                                     extern alias Y;
                                   extern alias Z;

                                     class C
                                     {
                                     }
                                 }
                                 """;

        await VerifySingleFix(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that code behind the moved directive stays on the directive's line
    /// </summary>
    /// <param name="code">Code behind the directive</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-001")]
    [Requirement("RH5119-003")]
    [DataRow("class C\n{\n}\n")]
    [DataRow("using System;\n\nclass C\n{\n}\n")]
    public async Task CodeBehindTheDirectiveStaysOnItsLine(string code)
    {
        await VerifySingleFix($"extern alias X; {{|RH5119:extern alias Y;|}} {code}", $"extern alias X;\nextern alias Y; {code}");
    }

    /// <summary>
    /// Verifies that a later line of the moved directive stays as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-002")]
    [Requirement("RH5119-003")]
    public async Task LaterLineOfTheMovedDirectiveStaysAsWritten()
    {
        await VerifySingleFix("extern alias X; {|RH5119:extern\n      alias Y;|}\n\nclass C\n{\n}\n",
                              "extern alias X;\nextern\n      alias Y;\n\nclass C\n{\n}\n");
    }

    /// <summary>
    /// Verifies that preprocessor directives and disabled text around the split line stay as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-001")]
    [Requirement("RH5119-003")]
    public async Task PreprocessorDirectivesAroundTheSplitLineStayAsWritten()
    {
        const string testCode = """
                                extern alias W;
                                #if NEVER
                                  extern alias V; extern alias U;
                                #endif
                                #pragma warning disable CS8020
                                extern alias X; {|RH5119:extern alias Y;|}
                                #pragma warning restore CS8020

                                class C
                                {
                                }
                                """;
        const string fixedCode = """
                                 extern alias W;
                                 #if NEVER
                                   extern alias V; extern alias U;
                                 #endif
                                 #pragma warning disable CS8020
                                 extern alias X;
                                 extern alias Y;
                                 #pragma warning restore CS8020

                                 class C
                                 {
                                 }
                                 """;

        await VerifySingleFix(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the fix of a directive that ends a file without a final line break writes the line break the rest of the file uses
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-003")]
    [Requirement("SHARED-FIX-008")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task DirectiveAtTheEndOfTheFileGetsTheLineEndingOfTheFile(string endOfLine)
    {
        Assert.AreEqual($"extern alias X;{endOfLine}extern alias Y;{endOfLine}extern alias Z;",
                        await ApplyCodeFixAsync($"extern alias X;{endOfLine}extern alias Y; extern alias Z;"));
    }

    /// <summary>
    /// Verifies that the fix writes the line break of the platform into a file that holds none
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-008")]
    public async Task FileWithoutALineBreakGetsTheLineEndingOfThePlatform()
    {
        Assert.AreEqual($"extern alias X;{Environment.NewLine}extern alias Y;",
                        await ApplyCodeFixAsync("extern alias X; extern alias Y;"));
    }

    /// <summary>
    /// Verifies that a comment on the line that the fix would split does not hide the diagnostic but withholds the fix, wherever on the line
    /// it stands
    /// </summary>
    /// <param name="testCode">Code in front of the class, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-001")]
    [Requirement("RH5119-003")]
    [Requirement("SHARED-FIX-017")]
    [DataRow("extern alias X; /* a */ {|RH5119:extern alias Y;|}")]
    [DataRow("extern alias X; /** a */ {|RH5119:extern alias Y;|}")]
    [DataRow("namespace N; /* a */ {|RH5119:extern alias Y;|}")]
    [DataRow("namespace N; /** a */ {|RH5119:extern alias Y;|}")]
    [DataRow("extern alias X; {|RH5119:extern alias Y;|} // b")]
    [DataRow("extern alias X; {|RH5119:extern alias Y;|} /* b */")]
    [DataRow("/* a */ extern alias X; {|RH5119:extern alias Y;|}")]
    [DataRow("/* a\n   b */ extern alias X; {|RH5119:extern alias Y;|}")]
    public async Task CommentOnTheLineWithholdsTheFix(string testCode)
    {
        await VerifyNoCodeFixIsOffered($"{testCode}\n\nclass C\n{{\n}}\n", test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a tab between two directives does not hide the diagnostic but withholds the fix, because RH5601 reports the tab
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-001")]
    [Requirement("SHARED-FIX-015")]
    public async Task TabBetweenTheDirectivesWithholdsTheFix()
    {
        await VerifyNoCodeFixIsOffered("extern alias X;\t{|RH5119:extern alias Y;|}\n\nclass C\n{\n}\n",
                                       test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that text the parser skipped between a directive and the semicolon in front of it does not hide the diagnostic but withholds
    /// the fix
    /// </summary>
    /// <param name="testCode">Code in front of the class, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-004")]
    [DataRow("extern alias X; ) {|RH5119:extern alias Y;|}")]
    [DataRow("extern alias X;){|RH5119:extern alias Y;|}")]
    public async Task SkippedTextInFrontOfTheDirectiveWithholdsTheFix(string testCode)
    {
        await VerifyNoCodeFixIsOffered($"{testCode}\n\nclass C\n{{\n}}\n", test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that skipped text withholds the fix only of the directive behind it, not of the next directive on the same line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-004")]
    public async Task SkippedTextInAnotherGapDoesNotWithholdTheFix()
    {
        const string testCode = "extern alias X; ) {|RH5119:extern alias Y;|} {|RH5119:extern alias Z;|}\n\nclass C\n{\n}\n";

        await VerifyWithoutCompilerDiagnostics(testCode);

        var source = RemoveMarkup(testCode);

        Assert.IsNull(await TryApplyCodeFixAtAsync(source,
                                                   RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesAnalyzer.DiagnosticId,
                                                   static root => GetDirectiveLocation(root, "Y")));
        Assert.AreEqual("extern alias X; ) extern alias Y;\nextern alias Z;\n\nclass C\n{\n}\n",
                        await TryApplyCodeFixAtAsync(source,
                                                     RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesAnalyzer.DiagnosticId,
                                                     static root => GetDirectiveLocation(root, "Z")));
    }

    /// <summary>
    /// Verifies that skipped text behind the directive does not withhold the fix and stays on the directive's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-004")]
    public async Task SkippedTextBehindTheDirectiveDoesNotWithholdTheFix()
    {
        await VerifySingleFix("extern alias X; {|RH5119:extern alias Y;|} )\n\nclass C\n{\n}\n",
                              "extern alias X;\nextern alias Y; )\n\nclass C\n{\n}\n");
    }

    /// <summary>
    /// Verifies that a directive behind a directive whose semicolon is missing is not reported. Only inside a namespace does the parser
    /// keep both directives
    /// </summary>
    /// <param name="head">Head of the namespace</param>
    /// <param name="tail">Text that ends the namespace</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-001")]
    [DataRow("namespace N;", "")]
    [DataRow("namespace N\n{", "}\n")]
    public async Task NoDiagnosticBehindADirectiveWithoutItsSemicolon(string head, string tail)
    {
        await VerifyWithoutCompilerDiagnostics($"{head}\nextern alias X extern alias Y;\n\nclass C\n{{\n}}\n{tail}");
    }

    /// <summary>
    /// Verifies that an <c>extern</c> keyword without the <c>alias</c> keyword is not reported: as the modifier of a declaration, with a
    /// misspelled keyword behind it, and at the end of an unfinished file
    /// </summary>
    /// <param name="testCode">Source text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-005")]
    [DataRow("namespace N; extern class C\n{\n}\n")]
    [DataRow("namespace N\n{\n    extern alias X; extern class C\n    {\n    }\n}\n")]
    [DataRow("namespace N; extern alais X;\n\nclass C\n{\n}\n")]
    [DataRow("namespace N;\nextern alias X; extern")]
    [DataRow("extern alias X; extern class C\n{\n}\n")]
    public async Task NoDiagnosticForExternWithoutTheAliasKeyword(string testCode)
    {
        await VerifyWithoutCompilerDiagnostics(testCode);
    }

    /// <summary>
    /// Verifies that a directive behind an <c>extern</c> without the <c>alias</c> keyword is not reported, whether that <c>extern</c>
    /// stands behind the head of the namespace, on its own line, or behind an extern alias directive
    /// </summary>
    /// <param name="testCode">Source text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-005")]
    [DataRow("namespace N; extern X; extern alias Y;\n\nclass C\n{\n}\n")]
    [DataRow("namespace N;\nextern X; extern alias Y;\n\nclass C\n{\n}\n")]
    [DataRow("namespace N\n{\n    extern alias X; extern Y; extern alias Z;\n\n    class C\n    {\n    }\n}\n")]
    public async Task NoDiagnosticBehindAnExternWithoutTheAliasKeyword(string testCode)
    {
        await VerifyWithoutCompilerDiagnostics(testCode);
    }

    /// <summary>
    /// Verifies that a directive behind an extern alias directive is still reported and moved when an <c>extern</c> without the
    /// <c>alias</c> keyword stands further in front on the line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-001")]
    [Requirement("RH5119-005")]
    public async Task DirectiveBehindADirectiveThatFollowsAnExternWithoutTheAliasKeywordIsMoved()
    {
        await VerifySingleFix("namespace N; extern X; extern alias Y; {|RH5119:extern alias Z;|}\n\nclass C\n{\n}\n",
                              "namespace N; extern X; extern alias Y;\nextern alias Z;\n\nclass C\n{\n}\n");
    }

    /// <summary>
    /// Verifies that a directive with the <c>alias</c> keyword is reported and moved although its name or its semicolon is missing.
    /// Without its semicolon, it ends the file, so the marked text ends where the directive does
    /// </summary>
    /// <param name="directive">Incomplete directive</param>
    /// <param name="tail">Text behind the directive</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-005")]
    [DataRow("extern alias ;", "\n\nclass C\n{\n}\n")]
    [DataRow("extern alias X", "")]
    public async Task IncompleteDirectiveWithTheAliasKeywordIsMoved(string directive, string tail)
    {
        await VerifySingleFix($"// Text\nnamespace N; {{|RH5119:{directive}|}}{tail}",
                              $"// Text\nnamespace N;\n{directive}{tail}");
    }

    /// <summary>
    /// Verifies that a directive behind a directive without a name is reported and moved, because the <c>alias</c> keyword is there
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-005")]
    public async Task DirectiveBehindADirectiveWithoutANameIsMoved()
    {
        await VerifySingleFix("namespace N;\nextern alias ; {|RH5119:extern alias Y;|}\n\nclass C\n{\n}\n",
                              "namespace N;\nextern alias ;\nextern alias Y;\n\nclass C\n{\n}\n");
    }

    /// <summary>
    /// Verifies that the first directive with the <c>alias</c> keyword decides the indentation, not an <c>extern</c> without that
    /// keyword in front of it; a directive that only misses its name does decide it
    /// </summary>
    /// <param name="firstLines">Lines in front of the line that is split</param>
    /// <param name="indentation">Expected indentation of the moved directive</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5119-005")]
    [Requirement("SHARED-USING-010")]
    [DataRow("extern X;", "  ")]
    [DataRow("extern W;\n    extern X;", "  ")]
    [DataRow("extern alias ;", "")]
    public async Task IndentationIsNotTheOneOfAnExternWithoutTheAliasKeyword(string firstLines, string indentation)
    {
        await VerifySingleFix($"namespace N;\n{firstLines}\n  extern alias Y; {{|RH5119:extern alias Z;|}}\n\nclass C\n{{\n}}\n",
                              $"namespace N;\n{firstLines}\n  extern alias Y;\n{indentation}extern alias Z;\n\nclass C\n{{\n}}\n");
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Gets the location of the extern alias directive that names the given alias
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="alias">Name of the alias</param>
    /// <returns>The location of the directive</returns>
    private static Location GetDirectiveLocation(SyntaxNode root, string alias)
    {
        return root.DescendantNodes()
                   .OfType<ExternAliasDirectiveSyntax>()
                   .Single(directive => directive.Identifier.ValueText == alias)
                   .GetLocation();
    }

    /// <summary>
    /// Verifies that exactly the diagnostics marked in the source are reported, without comparing compiler diagnostics
    /// </summary>
    /// <param name="source">The source text, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyWithoutCompilerDiagnostics(string source)
    {
        await Verify(source, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies the one diagnostic marked in the source and the exact result of its fix, under LF and CRLF, without comparing compiler
    /// diagnostics
    /// </summary>
    /// <param name="source">The source text with markup for the expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text, without markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifySingleFix(string source, string fixedSource)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var sourceWithEndOfLine = ConvertEndOfLine(source, endOfLine);
            var fixedSourceWithEndOfLine = ConvertEndOfLine(fixedSource, endOfLine);

            await Verify(sourceWithEndOfLine, fixedSourceWithEndOfLine, test => test.CompilerDiagnostics = CompilerDiagnostics.None);

            Assert.AreEqual(fixedSourceWithEndOfLine, await ApplyCodeFixAsync(RemoveMarkup(sourceWithEndOfLine)));
        }
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source and that both the single fixes, applied one after another, and one Fix All iteration
    /// give the expected text, without comparing compiler diagnostics
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic, of which there are several</param>
    /// <param name="fixedSource">The expected fixed source text, without markup</param>
    /// <param name="endOfLine">Line break of both texts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifySeveralFixes(string source, string fixedSource, string endOfLine)
    {
        await VerifyEachCodeFixWithEndOfLine(source,
                                             fixedSource,
                                             endOfLine,
                                             test =>
                                             {
                                                 test.CompilerDiagnostics = CompilerDiagnostics.None;
                                                 test.NumberOfFixAllIterations = 1;
                                             });
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                extern alias X; {|#0:extern alias X;|} {|#1:extern alias X;|}

                                namespace N
                                {
                                    extern alias Y; {|#2:extern alias Y;|} {|#3:extern alias Y;|}

                                    class C
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 extern alias X;
                                 extern alias X;
                                 extern alias X;

                                 namespace N
                                 {
                                     extern alias Y;
                                     extern alias Y;
                                     extern alias Y;

                                     class C
                                     {
                                     }
                                 }
                                 """;

        // Verifies that identical directives, in the file and in a namespace, are told apart by their position
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesAnalyzer.DiagnosticId, MessageFormat, 4),
                                  static config =>
                                         {
                                             config.CompilerDiagnostics = CompilerDiagnostics.None;
                                             config.NumberOfFixAllIterations = 1;
                                         });
    }

    #endregion // BatchCodeFixTestsBase
}
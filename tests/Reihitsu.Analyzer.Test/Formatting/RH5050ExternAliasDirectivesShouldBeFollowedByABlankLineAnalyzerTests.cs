using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5050ExternAliasDirectivesShouldBeFollowedByABlankLineAnalyzer"/> and <see cref="RH5050ExternAliasDirectivesShouldBeFollowedByABlankLineCodeFixProvider"/>:
/// the blank line behind the last extern alias directive of a file or a namespace
/// </summary>
[TestClass]
public class RH5050ExternAliasDirectivesShouldBeFollowedByABlankLineAnalyzerTests : HeaderBlockBlankLineTestsBase<RH5050ExternAliasDirectivesShouldBeFollowedByABlankLineAnalyzer, RH5050ExternAliasDirectivesShouldBeFollowedByABlankLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the examples of the requirement and every other kind of element that can stand behind the directive in a file
    /// </summary>
    /// <param name="source">Source with a mark for the expected diagnostic</param>
    /// <param name="fixedSource">Expected source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("{|RH5050:extern alias X;|}\nusing System;\n\nclass C;", "extern alias X;\n\nusing System;\n\nclass C;")]
    [DataRow("{|RH5050:extern alias X;|}\n[assembly: System.CLSCompliant(true)]\n\nclass C;", "extern alias X;\n\n[assembly: System.CLSCompliant(true)]\n\nclass C;")]
    [DataRow("{|RH5050:extern alias X;|}\n[System.Obsolete]\nclass C;", "extern alias X;\n\n[System.Obsolete]\nclass C;")]
    [DataRow("{|RH5050:extern alias X;|}\nnamespace N\n{\n}", "extern alias X;\n\nnamespace N\n{\n}")]
    [DataRow("{|RH5050:extern alias X;|}\nnamespace N;\n\nclass C;", "extern alias X;\n\nnamespace N;\n\nclass C;")]
    [DataRow("{|RH5050:extern alias X;|}\ndelegate void D();", "extern alias X;\n\ndelegate void D();")]
    [DataRow("{|RH5050:extern alias X;|}\nenum E;", "extern alias X;\n\nenum E;")]
    [DataRow("{|RH5050:extern alias X;|}\nSystem.Console.WriteLine();", "extern alias X;\n\nSystem.Console.WriteLine();")]
    [DataRow("{|RH5050:extern alias X;|}\nglobal using System;", "extern alias X;\n\nglobal using System;")]
    [Requirement("RH5050-001")]
    [Requirement("RH5050-002")]
    public async Task EveryElementBehindTheDirectiveIsSeparatedFromIt(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that of two and three directives, also of two or three identical ones, only the last one is reported, and that
    /// the directives stay together
    /// </summary>
    /// <param name="source">Source with a mark for the expected diagnostic</param>
    /// <param name="fixedSource">Expected source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("extern alias X;\n{|RH5050:extern alias Y;|}\nclass C;", "extern alias X;\nextern alias Y;\n\nclass C;")]
    [DataRow("extern alias X;\nextern alias Y;\n{|RH5050:extern alias Z;|}\nclass C;", "extern alias X;\nextern alias Y;\nextern alias Z;\n\nclass C;")]
    [DataRow("extern alias X;\n{|RH5050:extern alias X;|}\nclass C;", "extern alias X;\nextern alias X;\n\nclass C;")]
    [DataRow("extern alias X;\nextern alias X;\n{|RH5050:extern alias X;|}\nclass C;", "extern alias X;\nextern alias X;\nextern alias X;\n\nclass C;")]
    [DataRow("extern alias X;\n\n{|RH5050:extern alias Y;|}\nclass C;", "extern alias X;\n\nextern alias Y;\n\nclass C;")]
    [Requirement("RH5050-001")]
    [Requirement("RH5050-002")]
    public async Task OnlyTheLastDirectiveOfABlockIsReported(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies the namespace example: the empty line behind the directive of a namespace with a body holds no indentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5050-001")]
    [Requirement("RH5050-002")]
    [Requirement("SHARED-HEADER-004")]
    public async Task DirectiveOfANamespaceIsSeparatedWithoutIndentation()
    {
        const string testCode = """
                                namespace N
                                {
                                    {|RH5050:extern alias X;|}
                                    using System;

                                    class C;
                                }
                                """;
        const string fixedCode = """
                                 namespace N
                                 {
                                     extern alias X;

                                     using System;

                                     class C;
                                 }
                                 """;

        await VerifyFix(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the example of a file-scoped namespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5050-001")]
    [Requirement("RH5050-002")]
    public async Task DirectiveOfAFileScopedNamespaceIsSeparated()
    {
        const string testCode = """
                                namespace N;

                                {|RH5050:extern alias X;|}
                                class C;
                                """;
        const string fixedCode = """
                                 namespace N;

                                 extern alias X;

                                 class C;
                                 """;

        await VerifyFix(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the example of the fix: the two directives stay together, and the using directive behind them is separated
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5050-002")]
    public async Task SpecExampleFixKeepsTheDirectivesTogether()
    {
        const string testCode = """
                                extern alias X;
                                {|RH5050:extern alias Y;|}
                                using System;

                                class C;
                                """;
        const string fixedCode = """
                                 extern alias X;
                                 extern alias Y;

                                 using System;

                                 class C;
                                 """;

        await VerifyFix(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the example of a conditional group that holds a using directive: the group stays with the extern alias directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5050-002")]
    public async Task SpecExampleGroupWithAUsingDirectiveStaysWithTheDirectives()
    {
        const string testCode = """
                                {|RH5050:extern alias X;|}
                                #if NEVER
                                using System.Text;
                                #endif
                                using System;

                                class C;
                                """;
        const string fixedCode = """
                                 extern alias X;
                                 #if NEVER
                                 using System.Text;
                                 #endif

                                 using System;

                                 class C;
                                 """;

        await VerifyFix(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that nothing is reported with the blank line, also when another one stands between two directives, without one
    /// between them, and when only a closing brace follows
    /// </summary>
    /// <param name="source">Source with a mark for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("extern alias X;\n\nextern alias Y;\n\nusing System;\n\nclass C;")]
    [DataRow("extern alias X;\nextern alias Y;\n\nclass C;")]
    [DataRow("namespace N\n{\n    extern alias X;\n}")]
    [DataRow("namespace N\n{\n    extern alias X;\n    // c\n}")]
    [Requirement("RH5050-001")]
    [Requirement("SHARED-HEADER-001")]
    public async Task SeparatedDirectivesAreNotReported(string source)
    {
        await VerifyReported(source);
    }

    /// <summary>
    /// Verifies that a directive with a syntax error in it — a missing <c>;</c>, a missing name, or a missing <c>alias</c>
    /// keyword — is not reported
    /// </summary>
    /// <param name="source">Source with a mark for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("extern alias X\nclass C;")]
    [DataRow("extern alias ;\nclass C;")]
    [DataRow("namespace N\n{\n    extern X;\n    class C;\n}")]
    [DataRow("namespace N;\n\nextern X;\nclass C;")]
    [Requirement("SHARED-HEADER-006")]
    public async Task IncompleteDirectiveIsNotReported(string source)
    {
        await VerifyReported(source);
    }

    /// <summary>
    /// Verifies that a directive of a namespace is not reported when the parser skips text over several lines between it and the next
    /// element, up to the line the next element starts on
    /// </summary>
    /// <param name="source">Source with a mark for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("namespace N;\n\nextern alias X;\n(\n[module: B] using System;")]
    [DataRow("namespace N\n{\n    extern alias X;\n    (\n    [module: B] using System;\n}")]
    [Requirement("SHARED-HEADER-006")]
    public async Task SkippedTextBehindTheDirectiveOfANamespaceSilencesTheRule(string source)
    {
        await VerifyReported(source);
    }

    /// <summary>
    /// Verifies that the directive of a namespace is reported, and its fix is offered, in front of a <c>partial</c> declaration that the parser reads as a field
    /// of the namespace, so that no text is skipped
    /// </summary>
    /// <param name="source">Source with a mark for the expected diagnostic</param>
    /// <param name="fixedSource">Expected source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("namespace N;\n\n{|RH5050:extern alias X;|}\npartial int x;", "namespace N;\n\nextern alias X;\n\npartial int x;")]
    [DataRow("namespace N;\n\n{|RH5050:extern alias X;|}\npartial\nint x;", "namespace N;\n\nextern alias X;\n\npartial\nint x;")]
    [DataRow("namespace N;\n\n{|RH5050:extern alias X;|}\npartial\nstring s = \"a\";", "namespace N;\n\nextern alias X;\n\npartial\nstring s = \"a\";")]
    [DataRow("namespace N;\n\n{|RH5050:extern alias X;|}\npartial public int X;", "namespace N;\n\nextern alias X;\n\npartial public int X;")]
    [DataRow("namespace N;\n\n{|RH5050:extern alias X;|}\npartial\n#error E\nint x;", "namespace N;\n\nextern alias X;\n\npartial\n#error E\nint x;")]
    [DataRow("namespace N;\n\n{|RH5050:extern alias X;|}\npartial\nint x\nclass C;", "namespace N;\n\nextern alias X;\n\npartial\nint x\nclass C;")]
    [DataRow("namespace N\n{\n    {|RH5050:extern alias X;|}\n    partial int x;\n}", "namespace N\n{\n    extern alias X;\n\n    partial int x;\n}")]
    [Requirement("SHARED-HEADER-006")]
    [Requirement("SHARED-HEADER-004")]
    public async Task PartialDeclarationOfANamespaceIsSeparatedFromTheDirective(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that text the parser skips behind one directive silences the rule for that directive only: the directive of the
    /// namespace is reported and its fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-HEADER-006")]
    [Requirement("SHARED-HEADER-004")]
    public async Task SkippedTextSilencesTheRuleForItsOwnGapOnly()
    {
        const string testCode = """
                                extern alias X;
                                #pragma foo
                                )
                                namespace N
                                {
                                    {|RH5050:extern alias Y;|}
                                    class C;
                                }
                                """;
        const string fixedCode = """
                                 extern alias X;
                                 #pragma foo
                                 )
                                 namespace N
                                 {
                                     extern alias Y;

                                     class C;
                                 }
                                 """;

        await VerifyFix(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the rule reports its own element, and none of the others, in a header without any blank line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-HEADER-003")]
    public async Task OnlyTheOwnElementOfAHeaderIsReported()
    {
        const string testCode = """
                                {|RH5050:extern alias X;|}
                                using System;
                                [assembly: CLSCompliant(true)]
                                namespace N;
                                class C;
                                """;

        await VerifyReported(testCode);
    }

    #endregion // Tests

    #region HeaderElementBlankLineTestsBase

    /// <inheritdoc/>
    protected override string Element => "extern alias X;";

    /// <inheritdoc/>
    protected override string UndocumentedNextElement => "using System;";

    #endregion // HeaderElementBlankLineTestsBase

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                extern alias X;
                                {|#0:extern alias Y;|}
                                using System;

                                namespace N
                                {
                                    {|#1:extern alias Z;|}
                                    using System.IO;
                                }

                                namespace M
                                {
                                    {|#2:extern alias W;|}
                                #pragma warning disable CS0169
                                    // about C
                                    class C;
                                }
                                """;
        const string fixedCode = """
                                 extern alias X;
                                 extern alias Y;

                                 using System;

                                 namespace N
                                 {
                                     extern alias Z;

                                     using System.IO;
                                 }

                                 namespace M
                                 {
                                     extern alias W;

                                 #pragma warning disable CS0169

                                     // about C
                                     class C;
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5050ExternAliasDirectivesShouldBeFollowedByABlankLineAnalyzer.DiagnosticId, MessageFormat, 3),
                                  static config =>
                                         {
                                             config.CompilerDiagnostics = CompilerDiagnostics.None;
                                             config.NumberOfFixAllIterations = 1;
                                         });
    }

    #endregion // BatchCodeFixTestsBase
}
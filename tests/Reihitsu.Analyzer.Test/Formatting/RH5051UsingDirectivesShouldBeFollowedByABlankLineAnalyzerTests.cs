using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5051UsingDirectivesShouldBeFollowedByABlankLineAnalyzer"/> and <see cref="RH5051UsingDirectivesShouldBeFollowedByABlankLineCodeFixProvider"/>:
/// the blank line behind the last using directive of a file or a namespace
/// </summary>
[TestClass]
public class RH5051UsingDirectivesShouldBeFollowedByABlankLineAnalyzerTests : HeaderBlockBlankLineTestsBase<RH5051UsingDirectivesShouldBeFollowedByABlankLineAnalyzer, RH5051UsingDirectivesShouldBeFollowedByABlankLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies every kind of element that can stand behind the directive in a file
    /// </summary>
    /// <param name="source">Source with a mark for the expected diagnostic</param>
    /// <param name="fixedSource">Expected source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("{|RH5051:using System;|}\n[assembly: CLSCompliant(true)]\n\nclass C;", "using System;\n\n[assembly: CLSCompliant(true)]\n\nclass C;")]
    [DataRow("{|RH5051:using System;|}\n[Obsolete]\nclass C;", "using System;\n\n[Obsolete]\nclass C;")]
    [DataRow("{|RH5051:using System;|}\nnamespace N\n{\n}", "using System;\n\nnamespace N\n{\n}")]
    [DataRow("{|RH5051:using System;|}\nnamespace N;\n\nclass C;", "using System;\n\nnamespace N;\n\nclass C;")]
    [DataRow("{|RH5051:using System;|}\ndelegate void D();", "using System;\n\ndelegate void D();")]
    [DataRow("{|RH5051:using System;|}\nrecord R;", "using System;\n\nrecord R;")]
    [DataRow("{|RH5051:using System;|}\nConsole.WriteLine();", "using System;\n\nConsole.WriteLine();")]
    [Requirement("RH5051-001")]
    [Requirement("RH5051-002")]
    public async Task EveryElementBehindTheDirectiveIsSeparatedFromIt(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a plain, a static, an alias, a global, and an unsafe alias directive are reported, also one written over
    /// several lines
    /// </summary>
    /// <param name="source">Source with a mark for the expected diagnostic</param>
    /// <param name="fixedSource">Expected source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("{|RH5051:using static System.Console;|}\nclass C;", "using static System.Console;\n\nclass C;")]
    [DataRow("{|RH5051:using S = System;|}\nclass C;", "using S = System;\n\nclass C;")]
    [DataRow("{|RH5051:global using System;|}\nclass C;", "global using System;\n\nclass C;")]
    [DataRow("{|RH5051:global using static System.Console;|}\nclass C;", "global using static System.Console;\n\nclass C;")]
    [DataRow("{|RH5051:using unsafe P = int*;|}\nclass C;", "using unsafe P = int*;\n\nclass C;")]
    [DataRow("{|RH5051:using\n    System;|}\nclass C;", "using\n    System;\n\nclass C;")]
    [Requirement("RH5051-001")]
    [Requirement("SHARED-HEADER-003")]
    public async Task EveryKindOfDirectiveIsReported(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that of two and three directives, also of identical ones and of ones with a blank line between two groups, only
    /// the last one is reported
    /// </summary>
    /// <param name="source">Source with a mark for the expected diagnostic</param>
    /// <param name="fixedSource">Expected source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("using System;\n{|RH5051:using System.IO;|}\nclass C;", "using System;\nusing System.IO;\n\nclass C;")]
    [DataRow("using System;\nusing System.IO;\n{|RH5051:using System.Text;|}\nclass C;", "using System;\nusing System.IO;\nusing System.Text;\n\nclass C;")]
    [DataRow("using System;\nusing System;\n{|RH5051:using System;|}\nclass C;", "using System;\nusing System;\nusing System;\n\nclass C;")]
    [DataRow("using System;\n\n{|RH5051:using Microsoft.Win32;|}\nclass C;", "using System;\n\nusing Microsoft.Win32;\n\nclass C;")]
    [Requirement("RH5051-001")]
    [Requirement("RH5051-002")]
    public async Task OnlyTheLastDirectiveOfABlockIsReported(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies the example with a file and a namespace: the last directive of each is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5051-001")]
    public async Task SpecExampleDirectivesOfAFileAndANamespaceAreReported()
    {
        const string testCode = """
                                using System;
                                {|RH5051:using System.IO;|}
                                namespace N
                                {
                                    {|RH5051:using System.Text;|}
                                    class C;
                                }
                                """;

        await VerifyReported(testCode);
    }

    /// <summary>
    /// Verifies that the empty line behind the directive of a namespace with a body holds no indentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5051-001")]
    [Requirement("RH5051-002")]
    [Requirement("SHARED-HEADER-004")]
    public async Task DirectiveOfANamespaceIsSeparatedWithoutIndentation()
    {
        const string testCode = """
                                namespace N
                                {
                                    extern alias X;

                                    {|RH5051:using System;|}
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
    /// Verifies that the last directive of a file-scoped namespace is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5051-001")]
    [Requirement("RH5051-002")]
    public async Task DirectiveOfAFileScopedNamespaceIsSeparated()
    {
        const string testCode = """
                                namespace N;

                                {|RH5051:using System;|}
                                class C;
                                """;
        const string fixedCode = """
                                 namespace N;

                                 using System;

                                 class C;
                                 """;

        await VerifyFix(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the example with two missing blank lines: one application inserts the one in front of the directive and the one
    /// above the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-HEADER-004")]
    public async Task SpecExampleFixInsertsBothMissingBlankLines()
    {
        const string testCode = """
                                {|RH5051:using System;|}
                                #pragma warning disable CS0169
                                // about C
                                class C
                                {
                                    int _a;
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 #pragma warning disable CS0169

                                 // about C
                                 class C
                                 {
                                     int _a;
                                 }
                                 """;

        await VerifyFix(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that every place of a gap that holds several directives and comments gets its empty line, and no other line
    /// changes
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-HEADER-001")]
    [Requirement("SHARED-HEADER-004")]
    public async Task EmptyLineIsInsertedInALongGap()
    {
        const string testCode = """
                                {|RH5051:using System;|} // note
                                #pragma warning restore CS0105
                                #pragma warning disable CS0169

                                #pragma warning disable CS0649
                                // first
                                // second
                                /* third */ class C;
                                """;
        const string fixedCode = """
                                 using System; // note
                                 #pragma warning restore CS0105

                                 #pragma warning disable CS0169

                                 #pragma warning disable CS0649

                                 // first
                                 // second
                                 /* third */ class C;
                                 """;

        await VerifyFix(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that nothing is reported with the blank line, without one between two directives, and when only a closing brace
    /// follows
    /// </summary>
    /// <param name="source">Source with a mark for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("using System;\nusing System.Text;\n\nclass C;")]
    [DataRow("namespace N\n{\n    using System;\n}")]
    [DataRow("namespace N\n{\n    using System;\n    // c\n}")]
    [DataRow("class C;")]
    [Requirement("RH5051-001")]
    [Requirement("SHARED-HEADER-001")]
    public async Task SeparatedDirectivesAreNotReported(string source)
    {
        await VerifyReported(source);
    }

    /// <summary>
    /// Verifies that a directive with a syntax error in it, or with an extern alias directive behind it that the parser skips, is
    /// not reported
    /// </summary>
    /// <param name="source">Source with a mark for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("using System\nclass C;")]
    [DataRow("using ;\nclass C;")]
    [DataRow("using X = ;\nclass C;")]
    [DataRow("using System;\nextern alias X;\nclass C;")]
    [DataRow("namespace N\n{\n    using System\n    class C;\n}")]
    [Requirement("SHARED-HEADER-006")]
    public async Task DirectiveAtASyntaxErrorIsNotReported(string source)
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
    [DataRow("namespace N;\n\n{|RH5051:using System;|}\npartial int x;", "namespace N;\n\nusing System;\n\npartial int x;")]
    [DataRow("namespace N;\n\n{|RH5051:using System;|}\npartial\nint x;", "namespace N;\n\nusing System;\n\npartial\nint x;")]
    [DataRow("namespace N;\n\n{|RH5051:using System;|}\npartial\nstring s = \"a\";", "namespace N;\n\nusing System;\n\npartial\nstring s = \"a\";")]
    [DataRow("namespace N;\n\n{|RH5051:using System;|}\npartial public int X;", "namespace N;\n\nusing System;\n\npartial public int X;")]
    [DataRow("namespace N;\n\n{|RH5051:using System;|}\npartial\n#error E\nint x;", "namespace N;\n\nusing System;\n\npartial\n#error E\nint x;")]
    [DataRow("namespace N;\n\n{|RH5051:using System;|}\npartial\nint x\nclass C;", "namespace N;\n\nusing System;\n\npartial\nint x\nclass C;")]
    [DataRow("namespace N\n{\n    {|RH5051:using System;|}\n    partial int x;\n}", "namespace N\n{\n    using System;\n\n    partial int x;\n}")]
    [Requirement("SHARED-HEADER-006")]
    [Requirement("SHARED-HEADER-004")]
    public async Task PartialDeclarationOfANamespaceIsSeparatedFromTheDirective(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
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
                                extern alias X;
                                {|RH5051:using System;|}
                                [assembly: CLSCompliant(true)]
                                namespace N;
                                class C;
                                """;

        await VerifyReported(testCode);
    }

    #endregion // Tests

    #region HeaderElementBlankLineTestsBase

    /// <inheritdoc/>
    protected override string Element => "using System;";

    /// <inheritdoc/>
    protected override string UndocumentedNextElement => "[assembly: System.CLSCompliant(true)]";

    #endregion // HeaderElementBlankLineTestsBase

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                {|#0:using System;|}
                                namespace N
                                {
                                    {|#1:using System.IO;|}
                                    class C;
                                }

                                namespace M
                                {
                                    using System.IO;
                                    {|#2:using System.Text;|}
                                #pragma warning disable CS0169
                                    // about C
                                    class C;
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 namespace N
                                 {
                                     using System.IO;

                                     class C;
                                 }

                                 namespace M
                                 {
                                     using System.IO;
                                     using System.Text;

                                 #pragma warning disable CS0169

                                     // about C
                                     class C;
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5051UsingDirectivesShouldBeFollowedByABlankLineAnalyzer.DiagnosticId, MessageFormat, 3),
                                  static config =>
                                         {
                                             config.CompilerDiagnostics = CompilerDiagnostics.None;
                                             config.NumberOfFixAllIterations = 1;
                                         });
    }

    #endregion // BatchCodeFixTestsBase
}
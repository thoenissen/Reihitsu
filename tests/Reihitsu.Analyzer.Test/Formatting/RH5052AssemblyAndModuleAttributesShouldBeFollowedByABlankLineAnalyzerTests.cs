using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5052AssemblyAndModuleAttributesShouldBeFollowedByABlankLineAnalyzer"/> and <see cref="RH5052AssemblyAndModuleAttributesShouldBeFollowedByABlankLineCodeFixProvider"/>:
/// the blank line behind the last <c>assembly:</c> or <c>module:</c> attribute list of a file
/// </summary>
[TestClass]
public class RH5052AssemblyAndModuleAttributesShouldBeFollowedByABlankLineAnalyzerTests : HeaderBlockBlankLineTestsBase<RH5052AssemblyAndModuleAttributesShouldBeFollowedByABlankLineAnalyzer, RH5052AssemblyAndModuleAttributesShouldBeFollowedByABlankLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the examples of the requirement and every other kind of member that can stand behind the list, also one with an
    /// attribute list of its own
    /// </summary>
    /// <param name="source">Source with a mark for the expected diagnostic</param>
    /// <param name="fixedSource">Expected source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("{|RH5052:[assembly: System.CLSCompliant(true)]|}\nnamespace N;\n\nclass C;", "[assembly: System.CLSCompliant(true)]\n\nnamespace N;\n\nclass C;")]
    [DataRow("{|RH5052:[assembly: System.CLSCompliant(true)]|}\nnamespace N\n{\n}", "[assembly: System.CLSCompliant(true)]\n\nnamespace N\n{\n}")]
    [DataRow("{|RH5052:[assembly: System.CLSCompliant(true)]|}\n[System.Obsolete]\nclass C;", "[assembly: System.CLSCompliant(true)]\n\n[System.Obsolete]\nclass C;")]
    [DataRow("{|RH5052:[assembly: System.CLSCompliant(true)]|}\ndelegate void D();", "[assembly: System.CLSCompliant(true)]\n\ndelegate void D();")]
    [DataRow("{|RH5052:[assembly: System.CLSCompliant(true)]|}\nSystem.Console.WriteLine();", "[assembly: System.CLSCompliant(true)]\n\nSystem.Console.WriteLine();")]
    [DataRow("{|RH5052:[assembly: System.CLSCompliant(true)]|}\npublic class C;", "[assembly: System.CLSCompliant(true)]\n\npublic class C;")]
    [Requirement("RH5052-001")]
    [Requirement("RH5052-002")]
    public async Task EveryMemberBehindTheListIsSeparatedFromIt(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that of one, two, and three lists, whatever their targets are and also when they are identical, only the last one
    /// is reported, and that the lists stay together
    /// </summary>
    /// <param name="source">Source with a mark for the expected diagnostic</param>
    /// <param name="fixedSource">Expected source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("{|RH5052:[module: System.CLSCompliant(true)]|}\nclass C;", "[module: System.CLSCompliant(true)]\n\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n{|RH5052:[module: System.CLSCompliant(true)]|}\nclass C;", "[assembly: System.CLSCompliant(true)]\n[module: System.CLSCompliant(true)]\n\nclass C;")]
    [DataRow("[module: System.CLSCompliant(true)]\n{|RH5052:[assembly: System.CLSCompliant(true)]|}\nclass C;", "[module: System.CLSCompliant(true)]\n[assembly: System.CLSCompliant(true)]\n\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n[module: System.CLSCompliant(true)]\n{|RH5052:[assembly: System.CLSCompliant(true)]|}\nclass C;", "[assembly: System.CLSCompliant(true)]\n[module: System.CLSCompliant(true)]\n[assembly: System.CLSCompliant(true)]\n\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n[assembly: System.CLSCompliant(true)]\n{|RH5052:[assembly: System.CLSCompliant(true)]|}\nclass C;", "[assembly: System.CLSCompliant(true)]\n[assembly: System.CLSCompliant(true)]\n[assembly: System.CLSCompliant(true)]\n\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n\n{|RH5052:[module: System.CLSCompliant(true)]|}\nclass C;", "[assembly: System.CLSCompliant(true)]\n\n[module: System.CLSCompliant(true)]\n\nclass C;")]
    [Requirement("RH5052-001")]
    [Requirement("RH5052-002")]
    public async Task OnlyTheLastListIsReported(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies the example of a list written over several lines: the diagnostic covers the list from its first to its last
    /// bracket
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-HEADER-003")]
    public async Task SpecExampleListOverSeveralLinesIsMarkedAsAWhole()
    {
        const string testCode = """
                                using System;

                                [assembly: CLSCompliant(true)]
                                {|RH5052:[module: CLSCompliant(
                                    true)]|}
                                class C;
                                """;
        const string fixedCode = """
                                 using System;

                                 [assembly: CLSCompliant(true)]
                                 [module: CLSCompliant(
                                     true)]

                                 class C;
                                 """;

        await VerifyFix(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the example of a directive pair around the list: the restoring directive stays with the list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5052-002")]
    public async Task SpecExampleRestoringDirectiveStaysWithTheList()
    {
        const string testCode = """
                                #pragma warning disable CS3021
                                {|RH5052:[assembly: System.CLSCompliant(true)]|}
                                #pragma warning restore CS3021
                                class C;
                                """;
        const string fixedCode = """
                                 #pragma warning disable CS3021
                                 [assembly: System.CLSCompliant(true)]
                                 #pragma warning restore CS3021

                                 class C;
                                 """;

        await VerifyFix(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the example of a conditional group that holds a further list: the group stays with the list in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5052-002")]
    public async Task SpecExampleGroupWithAListStaysWithTheList()
    {
        const string testCode = """
                                {|RH5052:[assembly: System.CLSCompliant(true)]|}
                                #if NEVER
                                [assembly: System.Reflection.AssemblyTitle("T")]
                                #endif
                                class C;
                                """;
        const string fixedCode = """
                                 [assembly: System.CLSCompliant(true)]
                                 #if NEVER
                                 [assembly: System.Reflection.AssemblyTitle("T")]
                                 #endif

                                 class C;
                                 """;

        await VerifyFix(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that an attribute list of a declaration is not reported, with or without a file attribute list in front of it
    /// </summary>
    /// <param name="source">Source with a mark for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("[System.Obsolete]\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n\n[System.Obsolete]\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n[module: System.CLSCompliant(true)]\n\nclass C;")]
    [DataRow("class C\n{\n    [System.Obsolete]\n    void M()\n    {\n    }\n}")]
    [Requirement("RH5052-001")]
    public async Task ListOfADeclarationIsNotReported(string source)
    {
        await VerifyReported(source);
    }

    /// <summary>
    /// Verifies that a list with a syntax error in it — no attribute, a missing <c>]</c>, or a missing argument — is not reported
    /// </summary>
    /// <param name="source">Source with a mark for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("[assembly: ]\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true]\nclass C;")]
    [Requirement("SHARED-HEADER-006")]
    public async Task IncompleteListIsNotReported(string source)
    {
        await VerifyReported(source);
    }

    /// <summary>
    /// Verifies that a list is not reported when the parser skips a <c>using</c> keyword or directive between it and the next element,
    /// also when the skipped text stands on the line of the next element
    /// </summary>
    /// <param name="source">Source with a mark for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("[assembly: System.CLSCompliant(true)]\nusing class C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\nusing namespace N;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\nusing /* a */ class C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n// note\nusing class C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\n#pragma warning disable CS0169\nusing class C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\nusing\nclass C;")]
    [DataRow("[assembly: System.CLSCompliant(true)]\nusing X;\nclass C;")]
    [Requirement("SHARED-HEADER-006")]
    public async Task SkippedUsingKeywordOrDirectiveBehindTheListSilencesTheRule(string source)
    {
        await VerifyReported(source);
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
                                using System;
                                {|RH5052:[assembly: CLSCompliant(true)]|}
                                namespace N;
                                class C;
                                """;

        await VerifyReported(testCode);
    }

    #endregion // Tests

    #region HeaderElementBlankLineTestsBase

    /// <inheritdoc/>
    protected override string Element => "[assembly: System.CLSCompliant(true)]";

    /// <inheritdoc/>
    protected override string UndocumentedNextElement => "namespace M;";

    #endregion // HeaderElementBlankLineTestsBase

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                {|#0:[assembly: System.CLSCompliant(true)]|}
                                class C;
                                """;
        const string fixedCode = """
                                 [assembly: System.CLSCompliant(true)]

                                 class C;
                                 """;
        const string otherTestCode = """
                                     [assembly: System.CLSCompliant(true)]
                                     {|#1:[module: System.CLSCompliant(true)]|}
                                     #pragma warning disable CS0169
                                     // about D
                                     class D;
                                     """;
        const string otherFixedCode = """
                                      [assembly: System.CLSCompliant(true)]
                                      [module: System.CLSCompliant(true)]

                                      #pragma warning disable CS0169

                                      // about D
                                      class D;
                                      """;

        // A file holds only one last list, so the second diagnostic stands in a second file
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5052AssemblyAndModuleAttributesShouldBeFollowedByABlankLineAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config =>
                                         {
                                             config.TestState.Sources.Add(("/0/Test1.cs", otherTestCode));
                                             config.FixedState.Sources.Add(("/0/Test1.cs", otherFixedCode));
                                             config.CompilerDiagnostics = CompilerDiagnostics.None;
                                             config.NumberOfFixAllInDocumentIterations = 2;
                                             config.NumberOfFixAllInProjectIterations = 1;
                                             config.NumberOfFixAllIterations = 1;
                                         });
    }

    #endregion // BatchCodeFixTestsBase
}
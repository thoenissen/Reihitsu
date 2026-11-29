using System;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Design;

/// <summary>
/// Test methods for <see cref="RH8501CodeAnalysisSuppressionMustHaveJustificationAnalyzer"/>
/// </summary>
[TestClass]
public class RH8501CodeAnalysisSuppressionMustHaveJustificationAnalyzerTests : AnalyzerTestsBase<RH8501CodeAnalysisSuppressionMustHaveJustificationAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifying that missing or empty suppression justifications trigger diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8501-001")]
    [Requirement("RH8501-002")]
    [Requirement("RH8501-003")]
    public async Task VerifyDiagnostics()
    {
        const string testData = """
                                using System.Diagnostics.CodeAnalysis;

                                namespace Reihitsu.Analyzer.Test.Design.Resources;

                                internal class Sample
                                {
                                    private const string Reason = "Used for testing";

                                    [{|#0:SuppressMessage|}("Microsoft.Performance", "CA1822")]
                                    internal void WithoutJustification()
                                    {
                                    }

                                    [{|#1:SuppressMessage|}("Microsoft.Performance", "CA1822", Justification = "")]
                                    internal void WithEmptyJustification()
                                    {
                                    }

                                    [SuppressMessage("Microsoft.Performance", "CA1822", Justification = Reason)]
                                    internal void WithJustification()
                                    {
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH8501CodeAnalysisSuppressionMustHaveJustificationAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the specification example: a suppression without a justification is reported on its name however it is
    /// written and whatever it targets, an unconditional suppression included, while an attribute of the same name that
    /// binds to another type is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8501-001")]
    [Requirement("RH8501-003")]
    public async Task VerifySuppressionsWithoutJustificationAreReportedHoweverWritten()
    {
        const string testData = """
                                using System.Diagnostics.CodeAnalysis;
                                using Suppress = System.Diagnostics.CodeAnalysis.SuppressMessageAttribute;

                                [assembly: {|#0:SuppressMessage|}("Design", "CA1000", Scope = "member", Target = "~M:C.M")]

                                namespace Other
                                {
                                    public class SuppressMessageAttribute : System.Attribute
                                    {
                                        public SuppressMessageAttribute(string category, string checkId)
                                        {
                                        }
                                    }
                                }

                                class C
                                {
                                    [{|#1:SuppressMessage|}("Design", "CA1000")]
                                    void M()
                                    {
                                    }

                                    [{|#2:System.Diagnostics.CodeAnalysis.SuppressMessageAttribute|}("Design", "CA1000", MessageId = "Id")]
                                    void N()
                                    {
                                    }

                                    [{|#3:Suppress|}("Design", "CA1000")]
                                    void O()
                                    {
                                    }

                                    [Other.SuppressMessage("Design", "CA1000")]
                                    void P()
                                    {
                                    }

                                    [{|#4:UnconditionalSuppressMessage|}("Trimming", "IL2026")]
                                    void Q()
                                    {
                                    }

                                    [{|#5:UnconditionalSuppressMessage|}("Trimming", "IL2026", Justification = "")]
                                    void R()
                                    {
                                    }

                                    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The type is preserved by the caller.")]
                                    void S()
                                    {
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH8501CodeAnalysisSuppressionMustHaveJustificationAnalyzer.DiagnosticId, MessageFormat, 6));
    }

    /// <summary>
    /// Verifies that a suppression targeting the module without a justification is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8501-001")]
    [Requirement("RH8501-003")]
    public async Task VerifyModuleSuppressionWithoutJustificationIsReported()
    {
        const string testData = """
                                using System.Diagnostics.CodeAnalysis;

                                [module: {|#0:SuppressMessage|}("Design", "CA1000")]

                                class C
                                {
                                }
                                """;

        await Verify(testData, Diagnostics(RH8501CodeAnalysisSuppressionMustHaveJustificationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a justification that is empty, only white space, <see langword="null"/>, or an empty constant is
    /// reported, while a constant and a concatenation that yield text are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8501-002")]
    public async Task VerifyJustificationsWithoutTextAreReported()
    {
        const string testData = """
                                using System.Diagnostics.CodeAnalysis;

                                class C
                                {
                                    const string Reason = "Validated by the caller.";
                                    const string Empty = "";

                                    [{|#0:SuppressMessage|}("Design", "CA1000", Justification = "")]
                                    void M()
                                    {
                                    }

                                    [{|#1:SuppressMessage|}("Design", "CA1000", Justification = "   ")]
                                    void N()
                                    {
                                    }

                                    [{|#2:SuppressMessage|}("Design", "CA1000", Justification = null)]
                                    void O()
                                    {
                                    }

                                    [{|#3:SuppressMessage|}("Design", "CA1000", Justification = Empty)]
                                    void P()
                                    {
                                    }

                                    [SuppressMessage("Design", "CA1000", Justification = Reason)]
                                    void Q()
                                    {
                                    }

                                    [SuppressMessage("Design", "CA1000", Justification = "Validated " + "by the caller.")]
                                    void R()
                                    {
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH8501CodeAnalysisSuppressionMustHaveJustificationAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies that a justification written with <see langword="nameof"/> is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8501-002")]
    public async Task VerifyNameofJustificationDoesNotProduceDiagnostics()
    {
        const string testData = """
                                using System.Diagnostics.CodeAnalysis;

                                class C
                                {
                                    [SuppressMessage("Design", "CA1000", Justification = nameof(C))]
                                    void M()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an unconditional suppression without a justification is reported on its name however it is written
    /// — with the attribute suffix, qualified, through a using alias — and whatever it targets, while an attribute of the
    /// same name that binds to another type is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8501-001")]
    [Requirement("RH8501-003")]
    public async Task VerifyUnconditionalSuppressionsWithoutJustificationAreReportedHoweverWritten()
    {
        const string testData = """
                                using System.Diagnostics.CodeAnalysis;
                                using Unconditional = System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessageAttribute;

                                [assembly: {|#0:UnconditionalSuppressMessage|}("Trimming", "IL2026", Scope = "member", Target = "~M:C.M")]
                                [module: {|#1:UnconditionalSuppressMessageAttribute|}("Trimming", "IL2026")]

                                namespace Other
                                {
                                    public class UnconditionalSuppressMessageAttribute : System.Attribute
                                    {
                                        public UnconditionalSuppressMessageAttribute(string category, string checkId)
                                        {
                                        }
                                    }
                                }

                                class C
                                {
                                    [{|#2:System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage|}("Trimming", "IL2026", MessageId = "Id")]
                                    void M()
                                    {
                                    }

                                    [{|#3:Unconditional|}("Trimming", "IL2026", Justification = "   ")]
                                    void N()
                                    {
                                    }

                                    [{|#4:UnconditionalSuppressMessage|}("Trimming", "IL2026", Justification = null)]
                                    void O()
                                    {
                                    }

                                    [Other.UnconditionalSuppressMessage("Trimming", "IL2026")]
                                    void P()
                                    {
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH8501CodeAnalysisSuppressionMustHaveJustificationAnalyzer.DiagnosticId, MessageFormat, 5));
    }

    /// <summary>
    /// Verifies that an unconditional suppression declared in source, as a library that targets an older framework
    /// declares it, binds like the framework's attribute and is reported without a justification
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8501-001")]
    public async Task VerifySourceDeclaredUnconditionalSuppressionWithoutJustificationIsReported()
    {
        const string testData = """
                                namespace System.Diagnostics.CodeAnalysis
                                {
                                    [AttributeUsage(AttributeTargets.All, Inherited = false, AllowMultiple = true)]
                                    internal sealed class UnconditionalSuppressMessageAttribute : Attribute
                                    {
                                        public UnconditionalSuppressMessageAttribute(string category, string checkId)
                                        {
                                            Category = category;
                                            CheckId = checkId;
                                        }

                                        public string Category { get; }

                                        public string CheckId { get; }

                                        public string Justification { get; set; }
                                    }
                                }

                                namespace Sample
                                {
                                    using System.Diagnostics.CodeAnalysis;

                                    class C
                                    {
                                        [{|#0:UnconditionalSuppressMessage|}("Trimming", "IL2026")]
                                        void M()
                                        {
                                        }

                                        [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The type is preserved by the caller.")]
                                        void N()
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH8501CodeAnalysisSuppressionMustHaveJustificationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example of the IDE's placeholder: <c>&lt;Pending&gt;</c> and a translation of it are
    /// reported on both suppression attributes and through a constant, while a value that differs in case, in white
    /// space around it, or that only contains the placeholder is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8501-004")]
    [Requirement("RH8501-003")]
    public async Task VerifySpecExampleOfPlaceholderJustificationIsReported()
    {
        const string testData = """
                                using System.Diagnostics.CodeAnalysis;

                                class C
                                {
                                    const string Placeholder = "<Pending>";

                                    [{|#0:SuppressMessage|}("Design", "CA1000", Justification = "<Pending>")]
                                    void M()
                                    {
                                    }

                                    [{|#1:UnconditionalSuppressMessage|}("Trimming", "IL2026", Justification = "<Pending>")]
                                    void N()
                                    {
                                    }

                                    [{|#2:SuppressMessage|}("Design", "CA1000", Justification = Placeholder)]
                                    void O()
                                    {
                                    }

                                    [{|#3:SuppressMessage|}("Design", "CA1000", Justification = "<Ausstehend>")]
                                    void T()
                                    {
                                    }

                                    [SuppressMessage("Design", "CA1000", Justification = "<pending>")]
                                    void P()
                                    {
                                    }

                                    [SuppressMessage("Design", "CA1000", Justification = " <Pending> ")]
                                    void Q()
                                    {
                                    }

                                    [SuppressMessage("Design", "CA1000", Justification = "<Pending> Validated by the caller.")]
                                    void R()
                                    {
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH8501CodeAnalysisSuppressionMustHaveJustificationAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies that the English placeholder and every one of its thirteen translations is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8501-004")]
    public async Task VerifyEveryPlaceholderTranslationIsReported()
    {
        const string testData = """
                                using System.Diagnostics.CodeAnalysis;

                                [assembly: {|#0:SuppressMessage|}("Design", "CA1000", Justification = "<Pending>")]
                                [assembly: {|#1:SuppressMessage|}("Design", "CA1001", Justification = "<Čeká>")]
                                [assembly: {|#2:SuppressMessage|}("Design", "CA1002", Justification = "<Ausstehend>")]
                                [assembly: {|#3:SuppressMessage|}("Design", "CA1003", Justification = "<pendiente>")]
                                [assembly: {|#4:SuppressMessage|}("Design", "CA1004", Justification = "<En attente>")]
                                [assembly: {|#5:SuppressMessage|}("Design", "CA1005", Justification = "<In sospeso>")]
                                [assembly: {|#6:SuppressMessage|}("Design", "CA1006", Justification = "<保留中>")]
                                [assembly: {|#7:SuppressMessage|}("Design", "CA1007", Justification = "<보류 중>")]
                                [assembly: {|#8:SuppressMessage|}("Design", "CA1008", Justification = "<Oczekujące>")]
                                [assembly: {|#9:SuppressMessage|}("Design", "CA1009", Justification = "<Pendente>")]
                                [assembly: {|#10:SuppressMessage|}("Design", "CA1010", Justification = "<Ожидание>")]
                                [assembly: {|#11:SuppressMessage|}("Design", "CA1011", Justification = "<bekleyen>")]
                                [assembly: {|#12:SuppressMessage|}("Design", "CA1012", Justification = "<挂起>")]
                                [assembly: {|#13:UnconditionalSuppressMessage|}("Trimming", "IL2026", Justification = "<暫止>")]

                                class C
                                {
                                }
                                """;

        await Verify(testData, Diagnostics(RH8501CodeAnalysisSuppressionMustHaveJustificationAnalyzer.DiagnosticId, MessageFormat, 14));
    }

    /// <summary>
    /// Verifies that the placeholder written as a constant concatenation is reported, while values next to a placeholder
    /// — another case of a translation or of the English text, the text without its angle brackets, a line break or a
    /// space inside the brackets, or a placeholder with a further reason — are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8501-004")]
    [Requirement("RH8501-002")]
    public async Task VerifyOnlyTheExactPlaceholderIsReported()
    {
        const string testData = """
                                using System.Diagnostics.CodeAnalysis;

                                class C
                                {
                                    [{|#0:SuppressMessage|}("Design", "CA1000", Justification = "<Pend" + "ing>")]
                                    void M()
                                    {
                                    }

                                    [SuppressMessage("Design", "CA1000", Justification = "<PENDING>")]
                                    void N()
                                    {
                                    }

                                    [SuppressMessage("Design", "CA1000", Justification = "<Pendiente>")]
                                    void O()
                                    {
                                    }

                                    [SuppressMessage("Design", "CA1000", Justification = "Pending")]
                                    void P()
                                    {
                                    }

                                    [SuppressMessage("Design", "CA1000", Justification = "<Pending>\n")]
                                    void Q()
                                    {
                                    }

                                    [SuppressMessage("Design", "CA1000", Justification = "< Pending >")]
                                    void R()
                                    {
                                    }

                                    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Validated by the caller. <Pending>")]
                                    void S()
                                    {
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH8501CodeAnalysisSuppressionMustHaveJustificationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the placeholder on an attribute of the same name that binds to another type is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8501-004")]
    [Requirement("RH8501-001")]
    public async Task VerifyPlaceholderOnAttributeOfAnotherTypeIsNotReported()
    {
        const string testData = """
                                namespace Other
                                {
                                    public class SuppressMessageAttribute : System.Attribute
                                    {
                                        public SuppressMessageAttribute(string category, string checkId)
                                        {
                                        }

                                        public string Justification { get; set; }
                                    }

                                    class C
                                    {
                                        [SuppressMessage("Design", "CA1000", Justification = "<Pending>")]
                                        void M()
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: a rule whose subject is an attribute and not a documentation comment reports
    /// it in a syntax tree whose documentation mode is none
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8501-001")]
    [Requirement("SHARED-DOC-008")]
    public async Task VerifyDiagnosticWhenDocumentationModeIsNone()
    {
        await VerifyInDocumentationMode(DocumentationMode.None, ApplyDocumentationModeNoneToTestProject);
    }

    /// <summary>
    /// Verifies the specification example in a syntax tree whose documentation mode is parse, so the report in mode none
    /// is the same report as in a mode that parses documentation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8501-001")]
    [Requirement("SHARED-DOC-008")]
    public async Task VerifyDiagnosticWhenDocumentationModeIsParse()
    {
        await VerifyInDocumentationMode(DocumentationMode.Parse, ApplyDocumentationModeParseToTestProject);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that the specification example of SHARED-DOC-008 is reported in the given documentation mode, and that
    /// the test project was really parsed in that mode
    /// </summary>
    /// <param name="expectedMode">Documentation mode the transform applies</param>
    /// <param name="applyMode">Transform that applies the documentation mode to the test project</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyInDocumentationMode(DocumentationMode expectedMode, Func<Solution, ProjectId, Solution> applyMode)
    {
        const string source = """
                              using System.Diagnostics.CodeAnalysis;

                              class C
                              {
                                  [{|#0:SuppressMessage|}("Design", "CA1000")]
                                  void M()
                                  {
                                  }
                              }
                              """;

        DocumentationMode? appliedMode = null;

        await Verify(source,
                     test => test.SolutionTransforms.Add((solution, projectId) =>
                                                         {
                                                             var transformedSolution = applyMode(solution, projectId);

                                                             appliedMode = (transformedSolution.GetProject(projectId)?.ParseOptions as CSharpParseOptions)?.DocumentationMode;

                                                             return transformedSolution;
                                                         }),
                     Diagnostics(RH8501CodeAnalysisSuppressionMustHaveJustificationAnalyzer.DiagnosticId, MessageFormat));

        Assert.AreEqual(expectedMode, appliedMode);
    }

    #endregion // Methods
}
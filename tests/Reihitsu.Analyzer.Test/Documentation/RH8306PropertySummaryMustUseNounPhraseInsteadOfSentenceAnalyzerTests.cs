using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Test methods for <see cref="RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer"/>
/// </summary>
[TestClass]
public class RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzerTests : AnalyzerTestsBase<RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that a property summary written as a noun phrase does not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-002")]
    [Requirement("RH8306-003")]
    public async Task VerifyNoDiagnosticForNounPhrasePropertySummary()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// Current project configuration
                                    /// </summary>
                                    public int Configuration { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a single-word property summary does not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-003")]
    public async Task VerifyNoDiagnosticForSingleWordPropertySummary()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// Configuration
                                    /// </summary>
                                    public int Configuration { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a property summary containing a verb that is not the first word does not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-003")]
    public async Task VerifyNoDiagnosticWhenVerbIsNotTheFirstWord()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// Name that represents the user
                                    /// </summary>
                                    public string Name { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a property summary ending with a period is detected
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-002")]
    [Requirement("RH8306-004")]
    public async Task VerifyDiagnosticForPropertySummaryEndingWithPeriod()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// {|#0:<summary>
                                    /// Current project configuration.
                                    /// </summary>|}
                                    public int Configuration { get; set; }
                                }
                                """;

        await Verify(testData, Diagnostics(RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a property summary ending with an exclamation mark is detected
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-002")]
    [Requirement("RH8306-004")]
    public async Task VerifyDiagnosticForPropertySummaryEndingWithExclamationMark()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// {|#0:<summary>
                                    /// Current project configuration!
                                    /// </summary>|}
                                    public int Configuration { get; set; }
                                }
                                """;

        await Verify(testData, Diagnostics(RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a Boolean property summary ending with a question mark does not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-002")]
    public async Task VerifyNoDiagnosticForBooleanPropertySummaryEndingWithQuestionMark()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// Is the value valid?
                                    /// </summary>
                                    public bool IsValid { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a nullable Boolean property summary ending with a question mark does not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-002")]
    public async Task VerifyNoDiagnosticForNullableBooleanPropertySummaryEndingWithQuestionMark()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// Is the value valid?
                                    /// </summary>
                                    public bool? IsValid { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a Nullable Boolean property summary ending with a question mark does not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-002")]
    public async Task VerifyNoDiagnosticForNullableBooleanTypePropertySummaryEndingWithQuestionMark()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// Is the value valid?
                                    /// </summary>
                                    public System.Nullable<bool> IsValid { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a non-Boolean property summary ending with a question mark is detected
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-002")]
    [Requirement("RH8306-004")]
    public async Task VerifyDiagnosticForNonBooleanPropertySummaryEndingWithQuestionMark()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// {|#0:<summary>
                                    /// Current value?
                                    /// </summary>|}
                                    public int Value { get; set; }
                                }
                                """;

        await Verify(testData, Diagnostics(RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a Boolean property summary ending with a period is detected
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-002")]
    [Requirement("RH8306-004")]
    public async Task VerifyDiagnosticForBooleanPropertySummaryEndingWithPeriod()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// {|#0:<summary>
                                    /// Is the value valid.
                                    /// </summary>|}
                                    public bool IsValid { get; set; }
                                }
                                """;

        await Verify(testData, Diagnostics(RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a Boolean property summary ending with an exclamation mark is detected
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-002")]
    [Requirement("RH8306-004")]
    public async Task VerifyDiagnosticForBooleanPropertySummaryEndingWithExclamationMark()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// {|#0:<summary>
                                    /// Is the value valid!
                                    /// </summary>|}
                                    public bool IsValid { get; set; }
                                }
                                """;

        await Verify(testData, Diagnostics(RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a Boolean property summary starting with a sentence-leading verb is detected when it ends with a question mark
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-003")]
    [Requirement("RH8306-004")]
    public async Task VerifyDiagnosticForBooleanPropertySummaryStartingWithSentenceLeadingVerbAndEndingWithQuestionMark()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// {|#0:<summary>
                                    /// Indicates whether the value is valid?
                                    /// </summary>|}
                                    public bool IsValid { get; set; }
                                }
                                """;

        await Verify(testData, Diagnostics(RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a property summary starting with "Gets or sets" is detected
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-003")]
    [Requirement("RH8306-004")]
    public async Task VerifyDiagnosticForPropertySummaryStartingWithGetsOrSets()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// {|#0:<summary>
                                    /// Gets or sets the current project configuration
                                    /// </summary>|}
                                    public int Configuration { get; set; }
                                }
                                """;

        await Verify(testData, Diagnostics(RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a property summary starting with "Represents" is detected
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-003")]
    [Requirement("RH8306-004")]
    public async Task VerifyDiagnosticForPropertySummaryStartingWithRepresents()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// {|#0:<summary>
                                    /// Represents the current project configuration
                                    /// </summary>|}
                                    public int Configuration { get; set; }
                                }
                                """;

        await Verify(testData, Diagnostics(RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a method summary ending with a period does not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticForMethodSummaryEndingWithPeriod()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// Validates the input.
                                    /// </summary>
                                    public void Method()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a parameter description ending with a period does not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticForParamEndingWithPeriod()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// Method summary
                                    /// </summary>
                                    /// <param name="value">The value to validate.</param>
                                    public void Method(int value)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a property using inheritdoc does not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    public async Task VerifyNoDiagnosticForPropertyUsingInheritdoc()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <inheritdoc/>
                                    public int Configuration { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a property with an empty summary does not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    public async Task VerifyNoDiagnosticForPropertyWithEmptySummary()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    ///
                                    /// </summary>
                                    public int Configuration { get; set; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a sentence-like summary nested in remarks is ignored
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    public async Task VerifyNoDiagnosticForSentenceSummaryNestedInRemarks()
    {
        const string testData = """
                                namespace TestNamespace
                                {
                                    internal class TestClass
                                    {
                                        /// <remarks><summary>Gets the value.</summary></remarks>
                                        internal string TestProperty { get; }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies no diagnostics are reported when documentation mode is none
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("SHARED-DOC-008")]
    public async Task VerifyNoDiagnosticsWhenDocumentationModeIsNone()
    {
        const string source = """
                              internal class TestClass
                              {
                                  /// <summary>
                                  /// Gets or sets the current project configuration.
                                  /// </summary>
                                  public int Configuration { get; set; }
                              }
                              """;

        await Verify(source, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that the summary of every property is checked whatever its accessibility, also for an explicit
    /// interface implementation and with an inline reference counted as a word, while undocumented, inherited, and
    /// empty summaries and the summaries of fields are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("RH8306-004")]
    public async Task VerifySummaryOfEveryPropertyIsChecked()
    {
        const string testData = """
                                interface I
                                {
                                    int Total { get; }
                                }

                                class C : I
                                {
                                    /// {|#0:<summary>
                                    /// Gets or sets the size.
                                    /// </summary>|}
                                    public int Size { get; set; }

                                    /// {|#1:<summary>Value <see cref="C"/>.</summary>|}
                                    private int Value { get; }

                                    /// <summary>
                                    /// Current size
                                    /// </summary>
                                    public int Length { get; set; }

                                    /// <inheritdoc/>
                                    public int Count { get; }

                                    /// <summary></summary>
                                    public int Width { get; }

                                    /// {|#2:<summary>Gets the total</summary>|}
                                    int I.Total => 0;

                                    /// <summary>
                                    /// Gets the name.
                                    /// </summary>
                                    public string Name;
                                }
                                """;

        await Verify(testData, Diagnostics(RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies that summaries ending with a period, an exclamation mark, or a question mark are reported, except a
    /// question mark on a Boolean or nullable Boolean property
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-002")]
    public async Task VerifySummariesEndingLikeSentencesAreReported()
    {
        const string testData = """
                                class C
                                {
                                    /// {|#0:<summary>Current size.</summary>|}
                                    public int Size { get; set; }

                                    /// {|#1:<summary>Current size!</summary>|}
                                    public int Length { get; set; }

                                    /// {|#2:<summary>Is it open?</summary>|}
                                    public int Count { get; set; }

                                    /// <summary>Is it open?</summary>
                                    public bool IsOpen { get; set; }

                                    /// <summary>Is it closed?</summary>
                                    public bool? IsClosed { get; set; }
                                }
                                """;

        await Verify(testData, Diagnostics(RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies that a narrating verb as the first word is reported in any casing and for any property type, while
    /// the verb further along and a first word that only starts with a verb are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-003")]
    public async Task VerifySummariesStartingWithNarratingVerbsAreReported()
    {
        const string testData = """
                                class C
                                {
                                    /// {|#0:<summary>Gets or sets the size</summary>|}
                                    public int Size { get; set; }

                                    /// {|#1:<summary>returns the length</summary>|}
                                    public int Length { get; set; }

                                    /// {|#2:<summary>Indicates whether it is open?</summary>|}
                                    public bool IsOpen { get; set; }

                                    /// <summary>Name that represents the user</summary>
                                    public string Name { get; set; }

                                    /// <summary>Getset value</summary>
                                    public int Value { get; set; }
                                }
                                """;

        await Verify(testData, Diagnostics(RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies that each narrating verb is reported as the first word of a property summary
    /// </summary>
    /// <param name="verb">Narrating verb that starts the summary</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("Gets")]
    [DataRow("Sets")]
    [DataRow("Returns")]
    [DataRow("Represents")]
    [DataRow("Indicates")]
    [DataRow("Specifies")]
    [DataRow("Determines")]
    [DataRow("Holds")]
    [DataRow("Stores")]
    [Requirement("RH8306-003")]
    public async Task VerifyEveryNarratingVerbIsReported(string verb)
    {
        var testData = $$"""
                         class C
                         {
                             /// {|#0:<summary>{{verb}} the size</summary>|}
                             public int Size { get; set; }
                         }
                         """;

        await Verify(testData, Diagnostics(RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example of a partial property both of whose parts carry a summary that reads as a
    /// sentence: both summaries are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("SHARED-DIAG-004")]
    public async Task VerifyPartialPropertyWithTwoSentenceSummariesIsReportedOnBothParts()
    {
        const string testData = """
                                public partial class C
                                {
                                    /// {|#0:<summary>Gets the value.</summary>|}
                                    public partial int P { get; }

                                    /// {|#1:<summary>Gets the value.</summary>|}
                                    public partial int P => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that a partial property both of whose parts carry a summary that reads as a sentence, with the
    /// implementing part first, is reported on both summaries
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("SHARED-DIAG-004")]
    public async Task VerifyPartialPropertyWithImplementingPartFirstIsReportedOnBothParts()
    {
        const string testData = """
                                public partial class C
                                {
                                    /// {|#0:<summary>Gets the value.</summary>|}
                                    public partial int P => 0;

                                    /// {|#1:<summary>Gets the value.</summary>|}
                                    public partial int P { get; }
                                }
                                """;

        await Verify(testData, Diagnostics(RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the specification example of a partial property whose implementing part alone carries a summary that
    /// reads as a sentence: that summary is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("SHARED-DIAG-004")]
    public async Task VerifyPartialPropertyWithSentenceSummaryOnTheImplementingPartIsReportedThere()
    {
        const string testData = """
                                public partial class C
                                {
                                    /// <summary>Value</summary>
                                    public partial int P { get; }

                                    /// {|#0:<summary>Gets the value.</summary>|}
                                    public partial int P => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a partial property whose defining part alone carries a summary that reads as a sentence is
    /// reported on that summary
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("SHARED-DIAG-004")]
    public async Task VerifyPartialPropertyWithSentenceSummaryOnTheDefiningPartIsReportedThere()
    {
        const string testData = """
                                public partial class C
                                {
                                    /// {|#0:<summary>Gets the value.</summary>|}
                                    public partial int P { get; }

                                    /// <summary>Value</summary>
                                    public partial int P => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a partial property whose two summaries both read as noun phrases is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    public async Task VerifyPartialPropertyWithNounPhraseSummariesIsNotReported()
    {
        const string testData = """
                                public partial class C
                                {
                                    /// <summary>Value</summary>
                                    public partial int P { get; }

                                    /// <summary>Value</summary>
                                    public partial int P => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a partial property whose defining part lies in generated code, with a summary that reads as a
    /// sentence on both parts, is reported on the summary of the implementing part only
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("SHARED-DIAG-001")]
    public async Task VerifyPartialPropertyWithGeneratedDefiningPartIsReportedOnTheImplementingPart()
    {
        const string implementingPart = """
                                        public partial class C
                                        {
                                            /// {|#0:<summary>Gets the value.</summary>|}
                                            public partial int P => 0;
                                        }
                                        """;

        const string definingPart = """
                                    public partial class C
                                    {
                                        /// <summary>Gets the value.</summary>
                                        public partial int P { get; }
                                    }
                                    """;

        await Verify(implementingPart,
                     test => test.TestState.Sources.Add(("/0/C.g.cs", definingPart)),
                     Diagnostics(RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a partial property whose implementing part lies in generated code, with a summary that reads as a
    /// sentence on both parts, is reported on the summary of the defining part only
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("SHARED-DIAG-001")]
    public async Task VerifyPartialPropertyWithGeneratedImplementingPartIsReportedOnTheDefiningPart()
    {
        const string definingPart = """
                                    public partial class C
                                    {
                                        /// {|#0:<summary>Gets the value.</summary>|}
                                        public partial int P { get; }
                                    }
                                    """;

        const string implementingPart = """
                                        public partial class C
                                        {
                                            /// <summary>Gets the value.</summary>
                                            public partial int P => 0;
                                        }
                                        """;

        await Verify(definingPart,
                     test => test.TestState.Sources.Add(("/0/C.g.cs", implementingPart)),
                     Diagnostics(RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: a summary that reads as a sentence is reported whether it comes before or
    /// after a summary that reads as a noun phrase
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    public async Task VerifySpecificationExampleSentenceSummaryIsReportedInEitherOrder()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>Current depth</summary>
                                    /// {|RH8306:<summary>Gets the depth.</summary>|}
                                    public int Depth { get; }

                                    /// {|RH8306:<summary>Gets the height.</summary>|}
                                    /// <summary>Current height</summary>
                                    public int Height { get; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: each of several summaries of a property that read as a sentence is reported
    /// with a diagnostic of its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-004")]
    public async Task VerifySpecificationExampleEverySentenceSummaryIsReported()
    {
        const string testData = """
                                class C
                                {
                                    /// {|RH8306:<summary>Gets the size.</summary>|}
                                    /// {|RH8306:<summary>Gets the length.</summary>|}
                                    public int Size { get; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a property with several summaries that read as noun phrases is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    public async Task VerifyNoDiagnosticForSeveralNounPhraseSummaries()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>Current size</summary>
                                    /// <summary>Current length</summary>
                                    public int Size { get; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: the summary of an indexer is checked like the summary of a property, whatever
    /// its accessibility and also for an explicit interface implementation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("RH8306-004")]
    public async Task VerifyIndexerSummaryIsCheckedLikeAPropertySummary()
    {
        const string testData = """
                                interface I
                                {
                                    int this[string key] { get; }
                                }

                                class C : I
                                {
                                    /// {|#0:<summary>Value.</summary>|}
                                    public int this[int i] => 0;

                                    /// {|#1:<summary>Gets the value at the index</summary>|}
                                    private int this[long i] => 0;

                                    /// <summary>Value at the index</summary>
                                    public int this[byte i] => 0;

                                    /// <inheritdoc/>
                                    public int this[short i] => 0;

                                    /// {|#2:<summary>Value of the key.</summary>|}
                                    int I.this[string key] => 0;
                                }
                                """;

        await Verify(testData, Diagnostics(RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies that the summary of an indexer that starts with a narrating verb and ends with a period is reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("RH8306-004")]
    public async Task VerifyIndexerSummaryThatIsNarratingSentenceIsReported()
    {
        const string testData = """
                                class C
                                {
                                    /// {|RH8306:<summary>Gets the value at the index.</summary>|}
                                    public int this[int i] => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that summaries of indexers ending with a sentence terminator are reported, except a question mark on a
    /// Boolean or nullable Boolean indexer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-002")]
    public async Task VerifyIndexerSummariesEndingLikeSentencesAreReported()
    {
        const string testData = """
                                class C
                                {
                                    /// {|RH8306:<summary>Is the bit set?</summary>|}
                                    public int this[int i] => 0;

                                    /// <summary>Is the bit set?</summary>
                                    public bool this[char i] => false;

                                    /// <summary>Is the bit known?</summary>
                                    public bool? this[byte i] => null;

                                    /// {|RH8306:<summary>Entry!</summary>|}
                                    public bool this[long i] => false;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a summary ending with a question mark is not reported on an indexer that returns a Boolean by reference
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-002")]
    public async Task VerifyQuestionOnRefBooleanIndexerIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    private bool _bit;

                                    /// <summary>Is the bit set?</summary>
                                    public ref bool this[int i] => ref _bit;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a summary ending with a question mark is reported on an indexer of type <c>dynamic</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-002")]
    public async Task VerifyQuestionOnDynamicIndexerIsReported()
    {
        const string testData = """
                                class C
                                {
                                    /// {|RH8306:<summary>Is the bit set?</summary>|}
                                    public dynamic this[int i] => null;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a narrating verb as the first word of an indexer summary is reported, also on a Boolean indexer, while
    /// the verb further along is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-003")]
    public async Task VerifyIndexerSummariesStartingWithNarratingVerbsAreReported()
    {
        const string testData = """
                                class C
                                {
                                    /// {|RH8306:<summary>Indicates whether the bit is set?</summary>|}
                                    public bool this[int i] => false;

                                    /// <summary>Entry that represents the user</summary>
                                    public string this[long i] => null;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the summary of an indexer is reported in every kind of type that can hold an indexer with a body
    /// </summary>
    /// <param name="type">Head of the type declaration that holds the indexer</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C")]
    [DataRow("struct C")]
    [DataRow("record C")]
    [DataRow("record struct C")]
    [DataRow("union C(int, string)")]
    [Requirement("RH8306-001")]
    public async Task VerifyIndexerSummaryIsReportedInEveryTypeWithBody(string type)
    {
        var testData = $$"""
                         {{type}}
                         {
                             /// {|RH8306:<summary>Gets the entry.</summary>|}
                             public int this[int i] => 0;
                         }
                         """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the summary of an indexer in a nested type is reported next to that of the enclosing type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    public async Task VerifyIndexerSummaryInNestedTypeIsReported()
    {
        const string testData = """
                                class C
                                {
                                    /// {|RH8306:<summary>Value.</summary>|}
                                    public int this[int i] => 0;

                                    class N
                                    {
                                        /// {|RH8306:<summary>Gets the entry.</summary>|}
                                        public int this[int i] => 0;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the summary of an interface indexer without a body is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    public async Task VerifyIndexerSummaryInInterfaceIsReported()
    {
        const string testData = """
                                interface I
                                {
                                    /// {|RH8306:<summary>Gets the entry.</summary>|}
                                    int this[string key] { get; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the summary of a <c>readonly</c> indexer in a <c>ref struct</c> is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    public async Task VerifyReadOnlyIndexerSummaryInRefStructIsReported()
    {
        const string testData = """
                                ref struct S
                                {
                                    /// {|RH8306:<summary>Sets the value</summary>|}
                                    public readonly int this[int i]
                                    {
                                        get => 0;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the summary of an indexer in an extension block is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    public async Task VerifyIndexerSummaryInExtensionBlockIsReported()
    {
        const string testData = """
                                static class E
                                {
                                    extension(string value)
                                    {
                                        /// {|RH8306:<summary>Gets the entry.</summary>|}
                                        public int this[long i] => 0;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the summary of an abstract indexer is reported and that a question on a virtual nullable Boolean
    /// indexer is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("RH8306-002")]
    public async Task VerifyAbstractAndVirtualIndexerSummariesAreChecked()
    {
        const string testData = """
                                abstract class C
                                {
                                    /// {|RH8306:<summary>Gets the entry.</summary>|}
                                    public abstract int this[int i] { get; }

                                    /// <summary>Is it set?</summary>
                                    public virtual bool? this[long i] => null;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the summary of an indexer in a delimited documentation comment is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("RH8306-004")]
    public async Task VerifyIndexerSummaryInDelimitedCommentIsReported()
    {
        const string testData = """
                                class C
                                {
                                    /** {|RH8306:<summary>Value.</summary>|} */
                                    public int this[int i] => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the diagnostic covers the whole summary of an indexer when the summary spans several lines and is
    /// followed by other documentation elements and an attribute list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-004")]
    public async Task VerifyIndexerSummaryOverSeveralLinesIsReportedAsAWhole()
    {
        const string testData = """
                                class C
                                {
                                    /// {|RH8306:<summary>
                                    /// Gets the value
                                    /// at the index.
                                    /// </summary>|}
                                    /// <param name="i">Index.</param>
                                    /// <returns>Returns the value.</returns>
                                    [System.Obsolete]
                                    public int this[int i] => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that each of several summaries of an indexer that read as a sentence is reported, and the noun phrase
    /// between them is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("RH8306-004")]
    public async Task VerifyEverySentenceSummaryOfAnIndexerIsReported()
    {
        const string testData = """
                                class C
                                {
                                    /// {|RH8306:<summary>Value.</summary>|}
                                    /// <summary>Entry</summary>
                                    /// {|RH8306:<summary>Gets it</summary>|}
                                    public int this[int i] => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an indexer without documentation, with a nested summary, or with a summary without text is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    public async Task VerifyIndexerWithoutTopLevelSummaryTextIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    public int this[int i] => 0;

                                    /// <remarks><summary>Value.</summary></remarks>
                                    public int this[long i] => 0;

                                    /// <summary/>
                                    public int this[byte i] => 0;

                                    /// <summary>   </summary>
                                    public int this[char i] => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a summary with an inline reference is reported on an explicit interface implementation of an indexer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    public async Task VerifyInlineReferenceInIndexerSummaryCountsAsAWord()
    {
        const string testData = """
                                interface I
                                {
                                    int this[string key] { get; }
                                }

                                class C : I
                                {
                                    /// {|RH8306:<summary>Value <see cref="C"/>.</summary>|}
                                    int I.this[string key] => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the summary of an indexer is not reported when the documentation mode is none
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("SHARED-DOC-008")]
    public async Task VerifyNoDiagnosticForIndexerWhenDocumentationModeIsNone()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>Gets the value.</summary>
                                    public int this[int i] => 0;
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies the specification example: each summary of one part of a partial property that reads as a sentence is reported,
    /// and the noun phrase on the other part is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-004")]
    [Requirement("SHARED-DIAG-004")]
    public async Task VerifyEverySentenceSummaryOfOnePropertyPartIsReported()
    {
        const string testData = """
                                partial class P
                                {
                                    /// {|RH8306:<summary>Gets the width.</summary>|}
                                    /// {|RH8306:<summary>Gets the height.</summary>|}
                                    public partial int Width { get; }

                                    /// <summary>Width</summary>
                                    public partial int Width => default;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that both parts of a partial property are reported when they lie in two files
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("SHARED-DIAG-004")]
    public async Task VerifyPartialPropertyInTwoFilesIsReportedOnBothParts()
    {
        const string testData = """
                                public partial class C
                                {
                                    /// {|RH8306:<summary>Gets the size.</summary>|}
                                    public partial int Size { get; }
                                }
                                """;

        const string implementingPart = """
                                        public partial class C
                                        {
                                            /// {|RH8306:<summary>Gets the length.</summary>|}
                                            public partial int Size => 0;
                                        }
                                        """;

        await Verify(testData, test => test.TestState.Sources.Add(implementingPart));
    }

    /// <summary>
    /// Verifies that both parts of a partial property and of a partial indexer are reported in every other kind of partial
    /// type
    /// </summary>
    /// <param name="type">Kind of the partial type that holds the members</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("struct")]
    [DataRow("record")]
    [DataRow("record struct")]
    [DataRow("interface")]
    [Requirement("RH8306-001")]
    [Requirement("SHARED-DIAG-004")]
    public async Task VerifyPartialMembersAreReportedOnBothPartsInEveryPartialType(string type)
    {
        var testData = $$"""
                         public partial {{type}} C
                         {
                             /// {|RH8306:<summary>Gets the size.</summary>|}
                             public partial int Size { get; }

                             /// {|RH8306:<summary>Gets the length.</summary>|}
                             public partial int Size => default;

                             /// {|RH8306:<summary>Gets the item.</summary>|}
                             public partial int this[int i] { get; }

                             /// {|RH8306:<summary>Gets the entry.</summary>|}
                             public partial int this[int i] => default;
                         }
                         """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a summary ending with a question mark is not reported on either part of a partial Boolean property or
    /// indexer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("RH8306-002")]
    public async Task VerifyQuestionOnBothPartsOfPartialBooleanMembersIsNotReported()
    {
        const string testData = """
                                public partial class C
                                {
                                    /// <summary>Is it open?</summary>
                                    public partial bool IsOpen { get; }

                                    /// <summary>Is it closed?</summary>
                                    public partial bool IsOpen => default;

                                    /// <summary>Is it set?</summary>
                                    public partial bool this[int i] { get; }

                                    /// <summary>Is it on?</summary>
                                    public partial bool this[int i] => default;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example of a partial indexer both of whose parts carry a summary that reads as a sentence:
    /// both summaries are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("SHARED-DIAG-004")]
    public async Task VerifyPartialIndexerWithTwoSentenceSummariesIsReportedOnBothParts()
    {
        const string testData = """
                                public partial class C
                                {
                                    /// {|RH8306:<summary>Gets the item.</summary>|}
                                    public partial int this[int i] { get; }

                                    /// {|RH8306:<summary>Gets the entry.</summary>|}
                                    public partial int this[int i] => default;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that both parts of a partial indexer are reported when the implementing part comes first
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("SHARED-DIAG-004")]
    public async Task VerifyPartialIndexerWithImplementingPartFirstIsReportedOnBothParts()
    {
        const string testData = """
                                public partial class C
                                {
                                    /// {|RH8306:<summary>Gets the entry.</summary>|}
                                    public partial int this[int i] => default;

                                    /// {|RH8306:<summary>Gets the item.</summary>|}
                                    public partial int this[int i] { get; }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that both parts of a partial indexer are reported when the names of their parameters differ
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("SHARED-DIAG-004")]
    public async Task VerifyPartialIndexerWithDifferentParameterNamesIsReportedOnBothParts()
    {
        const string testData = """
                                public partial class C
                                {
                                    /// {|RH8306:<summary>Gets the item.</summary>|}
                                    public partial int this[int i] { get; }

                                    /// {|RH8306:<summary>Gets the entry.</summary>|}
                                    public partial int this[int j] => default;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a partial indexer whose implementing part alone carries a summary that reads as a sentence is reported on
    /// that summary
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("SHARED-DIAG-004")]
    public async Task VerifyPartialIndexerWithSentenceSummaryOnTheImplementingPartIsReportedThere()
    {
        const string testData = """
                                public partial class C
                                {
                                    /// <summary>Item</summary>
                                    public partial int this[int i] { get; }

                                    /// {|RH8306:<summary>Gets the entry.</summary>|}
                                    public partial int this[int i] => default;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a partial indexer whose defining part alone carries a summary that reads as a sentence is reported on that
    /// summary
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("SHARED-DIAG-004")]
    public async Task VerifyPartialIndexerWithSentenceSummaryOnTheDefiningPartIsReportedThere()
    {
        const string testData = """
                                public partial class C
                                {
                                    /// {|RH8306:<summary>Gets the item.</summary>|}
                                    public partial int this[int i] { get; }

                                    /// <summary>Entry</summary>
                                    public partial int this[int i] => default;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a partial indexer whose two summaries both read as noun phrases is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    public async Task VerifyPartialIndexerWithNounPhraseSummariesIsNotReported()
    {
        const string testData = """
                                public partial class C
                                {
                                    /// <summary>Item</summary>
                                    public partial int this[int i] { get; }

                                    /// <summary>Entry</summary>
                                    public partial int this[int i] => default;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a partial indexer with documentation on its implementing part alone is reported there
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("SHARED-DIAG-004")]
    public async Task VerifyPartialIndexerWithOneUndocumentedPartIsReportedOnTheOther()
    {
        const string testData = """
                                public partial class C
                                {
                                    public partial int this[int i] { get; }

                                    /// {|RH8306:<summary>Entry.</summary>|}
                                    public partial int this[int i] => default;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that each summary of the implementing part of a partial indexer that reads as a sentence is reported, and the
    /// noun phrase on the defining part is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-004")]
    [Requirement("SHARED-DIAG-004")]
    public async Task VerifyEverySentenceSummaryOfOneIndexerPartIsReported()
    {
        const string testData = """
                                public partial class C
                                {
                                    /// <summary>Item</summary>
                                    public partial int this[int i] { get; }

                                    /// {|RH8306:<summary>Gets the entry.</summary>|}
                                    /// {|RH8306:<summary>Value.</summary>|}
                                    public partial int this[int i] => default;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a partial indexer whose defining part lies in generated code, with a summary that reads as a sentence on
    /// both parts, is reported on the summary of the implementing part only
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("SHARED-DIAG-001")]
    public async Task VerifyPartialIndexerWithGeneratedDefiningPartIsReportedOnTheImplementingPart()
    {
        const string testData = """
                                public partial class C
                                {
                                    /// {|RH8306:<summary>Gets the entry.</summary>|}
                                    public partial int this[int i] => 0;
                                }
                                """;

        const string generatedPart = """
                                     public partial class C
                                     {
                                         /// <summary>Gets the item.</summary>
                                         public partial int this[int i] { get; }
                                     }
                                     """;

        await Verify(testData, test => test.TestState.Sources.Add(("/0/C.g.cs", generatedPart)));
    }

    /// <summary>
    /// Verifies that a partial indexer whose implementing part lies in generated code, with a summary that reads as a sentence
    /// on both parts, is reported on the summary of the defining part only
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8306-001")]
    [Requirement("SHARED-DIAG-001")]
    public async Task VerifyPartialIndexerWithGeneratedImplementingPartIsReportedOnTheDefiningPart()
    {
        const string testData = """
                                public partial class C
                                {
                                    /// {|RH8306:<summary>Gets the item.</summary>|}
                                    public partial int this[int i] { get; }
                                }
                                """;

        const string generatedPart = """
                                     public partial class C
                                     {
                                         /// <summary>Gets the entry.</summary>
                                         public partial int this[int i] => 0;
                                     }
                                     """;

        await Verify(testData, test => test.TestState.Sources.Add(("/0/C.g.cs", generatedPart)));
    }

    /// <summary>
    /// Verifies the specification example: a summary in a later comment is checked, and an element that is no summary is not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8306-001")]
    [Requirement("SHARED-DOC-024")]
    [Requirement("SHARED-DOC-027")]
    public async Task VerifySpecificationExampleSummaryInLaterCommentIsChecked(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>Remarks</remarks>

                                  /// {|RH8306:<summary>Gets the size.</summary>|}
                                  public int Size { get; }

                                  /// <Summary>Gets the length.</Summary>
                                  public int Length { get; }

                                  /// <summary xmlns="urn:x">Gets the width.</summary>
                                  public int Width { get; }
                              }
                              """;

        await Verify(source.ReplaceLineEndings(endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: an XML comment and a processing instruction are left out of the text, while a nested element
    /// counts as a space
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8306-001")]
    public async Task VerifySpecificationExampleMarkupInsideTheSummary(string endOfLine)
    {
        const string source = """
                              public class Box
                              {
                                  /// <summary>Gets<!-- c -->value</summary>
                                  public int A => 0;

                                  /// {|RH8306:<summary>Value.<!-- c --></summary>|}
                                  public int B => 0;

                                  /// <summary>Gets<?pi ?>value</summary>
                                  public int C => 0;

                                  /// {|RH8306:<summary>Gets<see cref="Box"/>value</summary>|}
                                  public int D => 0;

                                  /// <summary><para>Gets value</para></summary>
                                  public int E => 0;

                                  /// <summary>Gets&#32;value</summary>
                                  public int F => 0;

                                  /// <summary>Value&#46;</summary>
                                  public int G => 0;

                                  /// <summary><![CDATA[Gets value]]></summary>
                                  public int H => 0;

                                  /// {|RH8306:<summary>Ge<!-- c -->ts value</summary>|}
                                  public int I => 0;
                              }
                              """;

        await Verify(source.ReplaceLineEndings(endOfLine));
    }

    /// <summary>
    /// Verifies that XML comments and processing instructions are left out in front of, inside, and behind the text, also over several
    /// lines, whatever they hold, while a CDATA section counts as a space
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH8306-001")]
    public async Task VerifyXmlCommentsAndProcessingInstructionsAreLeftOutAtEveryPosition(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// {|RH8306:<summary><!-- c -->Gets value</summary>|}
                                  public int A => 0;

                                  /// {|RH8306:<summary>Gets <!-- c -->value</summary>|}
                                  public int B => 0;

                                  /// {|RH8306:<summary>Gets<!-- c --></summary>|}
                                  public int D => 0;

                                  /// <summary>Gets<!-- c
                                  /// d -->value</summary>
                                  public int E => 0;

                                  /// <summary>Is set?<!-- c --></summary>
                                  public bool F => true;

                                  /// {|RH8306:<summary>Is set?<!-- c --></summary>|}
                                  public int G => 0;

                                  /// {|RH8306:<summary>Value.<?pi ?></summary>|}
                                  public int H => 0;

                                  /// <summary>Value<!-- . --><?pi .?></summary>
                                  public int I => 0;

                                  /// <summary><!-- Gets value. --></summary>
                                  public int J => 0;

                                  /// <summary>Gets<!-- c --><?pi ?>value</summary>
                                  public int K => 0;

                                  /// {|RH8306:<summary>Gets<![CDATA[x]]>value</summary>|}
                                  public int L => 0;

                                  /// <summary>Gets<!-- c -->value</summary>
                                  public int this[int index] => 0;

                                  /// {|RH8306:<summary>Ge<?pi ?>ts value</summary>|}
                                  public int this[string index] => 0;
                              }
                              """;

        await Verify(source.ReplaceLineEndings(endOfLine));
    }

    #endregion // Tests
}
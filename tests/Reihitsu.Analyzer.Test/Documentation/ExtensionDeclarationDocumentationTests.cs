using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Verifies that the rules about extension declarations read the documentation the compiler writes, also for the
/// declarations it merges into one extension
/// </summary>
[TestClass]
public class ExtensionDeclarationDocumentationTests : DocumentationRulesTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: an inheritdoc element, a later comment, and another merged declaration document an
    /// extension declaration, while another tag name, an ignored comment, and malformed XML do not
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8031")]
    [Requirement("RH8031-001")]
    [Requirement("RH8031-003")]
    [Requirement("SHARED-DOC-013")]
    public async Task VerifySpecificationExampleSummariesThatCountAndElementsThatDoNot(string diagnosticId)
    {
        const string source = """
                              /// <summary>
                              /// Extensions
                              /// </summary>
                              public static class Extensions
                              {
                                  /// <inheritdoc cref="Extensions"/>
                                  extension(string value)
                                  {
                                  }

                                  /// <remarks>
                                  /// Remarks
                                  /// </remarks>

                                  /// <summary>
                                  /// Integer values
                                  /// </summary>
                                  extension(int value)
                                  {
                                  }

                                  /// <summary>
                                  /// Characters
                                  /// </summary>
                                  extension(char value)
                                  {
                                  }

                                  extension(char value)
                                  {
                                  }

                                  {|RH8031:extension|}(byte value)
                                  {
                                  }

                                  {|RH8031:extension|}(byte value)
                                  {
                                  }

                                  /// <Summary>
                                  /// Long values
                                  /// </Summary>
                                  {|RH8031:extension|}(long value)
                                  {
                                  }

                                  /// <summary>
                                  /// Dropped
                                  /// </summary>
                                  // Ordinary comment
                                  /// <remarks>
                                  /// Remarks
                                  /// </remarks>
                                  {|RH8031:extension|}(short value)
                                  {
                                  }

                                  /// <summary>
                                  /// Single values
                                  /// </summary>
                                  extension(float value)
                                  {
                                  }

                                  /// <summary>
                                  /// a & b
                                  /// </summary>
                                  {|RH8031:extension|}(float value)
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that an included summary, one in a later comment, and one on another merged declaration count, and that an
    /// empty summary in a later comment and an include element that brings one in are reported on the element
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8031")]
    [Requirement("RH8031-001")]
    [Requirement("RH8031-002")]
    [Requirement("RH8031-003")]
    public async Task VerifyIncludedLaterAndMergedSummariesCount(string diagnosticId)
    {
        const string source = """
                              /// <summary>Extensions</summary>
                              public static class Extensions
                              {
                                  /// <inheritdoc cref="Extensions"/>
                                  extension(string value) { }

                                  /// <include file='docs.xml' path='doc/*'/>
                                  extension(short value) { }

                                  /// <include file='docs.xml' path='doc/unknown'/>
                                  {|RH8031:extension|}(ushort value) { }

                                  /// {|RH8031:<include file='docs.xml' path='doc/empty/*'/>|}
                                  extension(uint value) { }

                                  /// <remarks>Remarks</remarks>

                                  /// <summary>Later</summary>
                                  extension(int value) { }

                                  /// <summary>First</summary>
                                  extension(char value) { }

                                  extension(char value) { }

                                  {|RH8031:extension|}(byte value) { }

                                  {|RH8031:extension|}(byte value) { }

                                  /// <remarks>Remarks</remarks>

                                  /// {|RH8031:<summary></summary>|}
                                  extension(long value) { }
                              }
                              """;

        const string documentation = """
                                     <doc>
                                         <summary>From the file</summary>
                                         <empty>
                                             <summary></summary>
                                         </empty>
                                     </doc>
                                     """;

        await VerifyRule(diagnosticId, source, documentation: documentation);
    }

    /// <summary>
    /// Verifies that of merged extension declarations only the malformed one is reported, and that the others are judged as if
    /// it were not there
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8031")]
    [DataRow("RH8032")]
    [DataRow("RH8033")]
    [Requirement("SHARED-DOC-013")]
    [Requirement("SHARED-DOC-025")]
    [Requirement("RH8031-001")]
    public async Task VerifyOnlyTheMalformedMergedDeclarationIsReported(string diagnosticId)
    {
        const string source = """
                              /// <summary>Extensions</summary>
                              public static class Extensions
                              {
                                  /// <summary>First</summary>
                                  /// <param name="value">Value</param>
                                  extension(long value) { }

                                  /// <summary>a & b</summary>
                                  /// <param name="value">Value</param>
                                  {|RH8031:extension|}(long {|RH8032:value|}) { }

                                  /// <inheritdoc/>
                                  extension<T>(T[] value) { }

                                  /// <summary>a & b</summary>
                                  {|RH8031:extension|}<{|RH8033:T|}>(T[] {|RH8032:value|}) { }

                                  /// <summary>First</summary>
                                  /// <param name="value">Value</param>
                                  extension(int value) { }

                                  /// <summary>a & b</summary>
                                  {|RH8031:extension|}(int {|RH8032:value|}) { }

                                  /// <remarks>Third</remarks>
                                  extension(int value) { }

                                  /// <remarks>First</remarks>
                                  {|RH8031:extension|}(char {|RH8032:value|}) { }

                                  /// <summary>a & b</summary>
                                  /// <param name="value">Value</param>
                                  {|RH8031:extension|}(char {|RH8032:value|}) { }

                                  {|RH8031:extension|}(char value) { }

                                  /// <summary>First</summary>
                                  /// <param name="value">Value</param>
                                  extension(byte value) { }

                                  /// <summary>a & b</summary>
                                  // Note
                                  /// <remarks>Second</remarks>
                                  extension(byte value) { }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that merged extension declarations in two parts of the static class share their documentation, whichever file
    /// holds it
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8031")]
    [DataRow("RH8032")]
    [Requirement("RH8031-001")]
    [Requirement("SHARED-DOC-013")]
    public async Task VerifyMergedDeclarationsAcrossFilesShareTheSummary(string diagnosticId)
    {
        const string source = """
                              /// <summary>Extensions</summary>
                              public static partial class Extensions
                              {
                                  extension(int value) { }

                                  /// <remarks>Remarks</remarks>
                                  extension(long value) { }

                                  /// <summary>First</summary>
                                  /// <param name="value">Value</param>
                                  extension(char value) { }

                                  {|RH8031:extension|}(byte value) { }
                              }
                              """;

        const string otherSource = """
                                   public static partial class Extensions
                                   {
                                       /// <summary>Second</summary>
                                       /// <param name="value">Value</param>
                                       extension(int value) { }

                                       /// <inheritdoc cref="Extensions"/>
                                       extension(long value) { }

                                       /// <summary>a & b</summary>
                                       {|RH8031:extension|}(char {|RH8032:value|}) { }

                                       {|RH8031:extension|}(byte value) { }
                                   }
                                   """;

        await VerifyRule(diagnosticId, source, otherSource: ("/0/Test1.cs", otherSource));
    }

    /// <summary>
    /// Verifies that an own summary without text is reported on the element, also next to an inheritdoc element or a merged
    /// declaration with a summary, and on the keyword when the documentation is malformed
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8031")]
    [Requirement("RH8031-001")]
    [Requirement("RH8031-002")]
    [Requirement("RH8031-003")]
    public async Task VerifyOwnSummaryWithoutTextIsReportedOnTheElement(string diagnosticId)
    {
        const string source = """
                              /// <summary>Extensions</summary>
                              public static class Extensions
                              {
                                  /// {|RH8031:<summary></summary>|}
                                  /// <inheritdoc cref="Extensions"/>
                                  extension(int value) { }

                                  /// {|RH8031:<summary/>|}
                                  extension(long value) { }

                                  /// <summary>Second</summary>
                                  extension(long value) { }

                                  /// <summary></summary>
                                  /// <remarks>a & b</remarks>
                                  {|RH8031:extension|}(char value) { }

                                  /// <summary></summary>
                                  // Note
                                  /// <summary>Text</summary>
                                  extension(byte value) { }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the specification example: an empty summary on one of the merged declarations is reported, and the declaration
    /// merged with it is not
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8031")]
    [Requirement("RH8031-001")]
    [Requirement("RH8031-002")]
    public async Task VerifySpecificationExampleEmptySummaryOfMergedDeclarationIsTheOnlyReport(string diagnosticId)
    {
        const string source = """
                              /// <summary>
                              /// Extensions
                              /// </summary>
                              public static class Extensions
                              {
                                  /// {|RH8031:<summary></summary>|}
                                  extension(char value)
                                  {
                                  }

                                  extension(char value)
                                  {
                                  }

                                  /// {|RH8031:<summary></summary>|}
                                  extension(long value)
                                  {
                                  }

                                  /// <summary>
                                  /// Long values
                                  /// </summary>
                                  extension(long value)
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that an empty summary counts for the declarations merged with it wherever it stands, and that every empty summary
    /// is reported, an included one on its include element
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8031")]
    [Requirement("RH8031-001")]
    [Requirement("RH8031-002")]
    public async Task VerifyEmptySummaryCountsForEveryMergedDeclaration(string diagnosticId)
    {
        const string source = """
                              /// <summary>Extensions</summary>
                              public static partial class Extensions
                              {
                                  extension(int value) { }

                                  /// {|RH8031:<summary/>|}
                                  extension(int value) { }

                                  /// <remarks>Third</remarks>
                                  extension(int value) { }

                                  /// {|RH8031:<summary></summary>|}
                                  extension(long value) { }

                                  /// {|RH8031:<summary> </summary>|}
                                  extension(long value) { }

                                  extension<T>(T[] value) { }

                                  /// {|RH8031:<summary></summary>|}
                                  extension<T>(T[] value) { }

                                  /// {|RH8031:<summary></summary>|}
                                  extension(char value) { }

                                  /// <inheritdoc cref="Extensions"/>
                                  extension(char value) { }

                                  /// {|RH8031:<include file='docs.xml' path='doc/*'/>|}
                                  extension(byte value) { }

                                  extension(byte value) { }

                                  /// {|RH8031:<summary></summary>|}
                                  extension(short value) { }
                              }
                              """;

        const string otherSource = """
                                   public static partial class Extensions
                                   {
                                       extension(short value) { }
                                   }
                                   """;

        const string documentation = """
                                     <doc>
                                         <summary></summary>
                                     </doc>
                                     """;

        await VerifyRule(diagnosticId, source, otherSource: ("/0/Test1.cs", otherSource), documentation: documentation);
    }

    /// <summary>
    /// Verifies that an empty summary counts for the declarations merged with it when another one is malformed, and that an empty
    /// summary of the malformed one does not count
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8031")]
    [Requirement("RH8031-001")]
    [Requirement("RH8031-002")]
    [Requirement("SHARED-DOC-013")]
    public async Task VerifyEmptySummaryNextToMalformedMergedDeclaration(string diagnosticId)
    {
        const string source = """
                              /// <summary>Extensions</summary>
                              public static class Extensions
                              {
                                  /// {|RH8031:<summary></summary>|}
                                  extension(int value) { }

                                  /// <remarks>a & b</remarks>
                                  {|RH8031:extension|}(int value) { }

                                  extension(int value) { }

                                  /// <summary></summary>
                                  /// <remarks>a & b</remarks>
                                  {|RH8031:extension|}(long value) { }

                                  {|RH8031:extension|}(long value) { }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the specification example: each summary without text is reported, wherever it stands among the others
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8031")]
    [Requirement("RH8031-002")]
    [Requirement("RH8031-003")]
    public async Task VerifySpecificationExampleEverySummaryWithoutTextIsReported(string diagnosticId)
    {
        const string source = """
                              /// <summary>
                              /// Extensions
                              /// </summary>
                              public static class Extensions
                              {
                                  /// {|RH8031:<summary></summary>|}
                                  /// <summary>Text values</summary>
                                  extension(string value)
                                  {
                                  }

                                  /// <summary>Integer values</summary>
                                  /// {|RH8031:<summary></summary>|}
                                  extension(int value)
                                  {
                                  }

                                  /// <summary>Long values</summary>

                                  /// {|RH8031:<summary></summary>|}
                                  extension(long value)
                                  {
                                  }

                                  /// {|RH8031:<summary></summary>|}
                                  /// {|RH8031:<summary></summary>|}
                                  extension(char value)
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the specification example: an include element that brings in a summary without text is reported, and the summary
    /// counts for the declaration and for those merged with it, unless another element brings it in
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8031")]
    [Requirement("RH8031-001")]
    [Requirement("RH8031-002")]
    [Requirement("RH8031-003")]
    public async Task VerifySpecificationExampleIncludedSummariesWithoutTextAreReported(string diagnosticId)
    {
        const string source = """
                              /// <summary>
                              /// Extensions
                              /// </summary>
                              public static class Extensions
                              {
                                  /// {|RH8031:<include file='docs.xml' path='doc/empty/*'/>|}
                                  extension(string value)
                                  {
                                  }

                                  /// <summary>Integer values</summary>
                                  /// {|RH8031:<include file='docs.xml' path='doc/empty/*'/>|}
                                  extension(int value)
                                  {
                                  }

                                  /// <inheritdoc cref="Extensions"/>
                                  /// {|RH8031:<include file='docs.xml' path='doc/empty/*'/>|}
                                  extension(byte value)
                                  {
                                  }

                                  /// {|RH8031:<include file='docs.xml' path='doc/empty/*'/>|}
                                  extension(long value)
                                  {
                                  }

                                  extension(long value)
                                  {
                                  }

                                  /// {|RH8031:<include file='docs.xml' path='doc/empty/*'/>|}
                                  extension(char value)
                                  {
                                  }

                                  /// <summary>Characters</summary>
                                  extension(char value)
                                  {
                                  }

                                  /// <include file='docs.xml' path='doc/filled/*'/>
                                  extension(short value)
                                  {
                                  }

                                  /// {|RH8031:<include file='docs.xml' path='doc/both/*'/>|}
                                  extension(float value)
                                  {
                                  }

                                  /// <Include file='docs.xml' path='doc/empty/*'/>
                                  {|RH8031:extension|}(double value)
                                  {
                                  }

                                  /// <Include file='docs.xml' path='doc/markup/*'/>
                                  {|RH8031:extension|}(decimal value)
                                  {
                                  }
                              }
                              """;

        const string documentation = """
                                     <doc>
                                         <empty><summary></summary></empty>
                                         <filled><summary>From the file</summary></filled>
                                         <both><summary></summary><summary>From the file</summary></both>
                                         <markup><summary><para/></summary></markup>
                                     </doc>
                                     """;

        await VerifyRule(diagnosticId, source, documentation: documentation);
    }

    /// <summary>
    /// Verifies that an include element is reported once and as a whole, next to other summaries and include elements and in a later
    /// comment, and that malformed documentation is reported on the keyword
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8031")]
    [Requirement("RH8031-001")]
    [Requirement("RH8031-002")]
    [Requirement("RH8031-003")]
    public async Task VerifyIncludeElementIsReportedOnceAsAWhole(string diagnosticId)
    {
        const string source = """
                              /// <summary>Extensions</summary>
                              public static class Extensions
                              {
                                  /// {|RH8031:<include file='docs.xml' path='doc/twice/*'></include>|}
                                  extension(string value) { }

                                  /// {|RH8031:<include file='docs.xml' path='doc/markup/*'/>|}
                                  extension(int value) { }

                                  /// <include file='docs.xml' path='doc/filled/*'/>
                                  /// {|RH8031:<summary></summary>|}

                                  /// {|RH8031:<include file='docs.xml' path='doc/empty/*'/>|}
                                  /// <include file='docs.xml' path='doc/filled/*'/>
                                  extension(long value) { }

                                  /// <include file='docs.xml' path='doc/casing/*'/>
                                  {|RH8031:extension|}(char value) { }

                                  /// <include file='docs.xml' path='doc/empty/*'/>
                                  /// <remarks>a & b</remarks>
                                  {|RH8031:extension|}(byte value) { }

                                  /// <remarks><include file='docs.xml' path='doc/empty/*'/></remarks>
                                  {|RH8031:extension|}(short value) { }

                                  /// <include file='docs.xml' path='doc/empty/*'/>
                                  // Note
                                  /// <summary>Text</summary>
                                  extension(uint value) { }
                              }
                              """;

        const string documentation = """
                                     <doc>
                                         <empty><summary></summary></empty>
                                         <markup><summary><para/></summary></markup>
                                         <filled><summary>From the file</summary></filled>
                                         <twice><summary/><summary> </summary></twice>
                                         <casing><SUMMARY></SUMMARY></casing>
                                     </doc>
                                     """;

        await VerifyRule(diagnosticId, source, documentation: documentation);
    }

    /// <summary>
    /// Verifies that a summary without text that an element in another letter case brings in documents neither its declaration nor
    /// those merged with it, and that one with text and a summary next to it do
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8031")]
    [Requirement("RH8031-001")]
    public async Task VerifySummaryThatAnotherElementBringsInOnMergedDeclarations(string diagnosticId)
    {
        const string source = """
                              /// <summary>Extensions</summary>
                              public static class Extensions
                              {
                                  /// <Include file='docs.xml' path='doc/empty/*'/>
                                  {|RH8031:extension|}(string value) { }

                                  {|RH8031:extension|}(string value) { }

                                  /// <Include file='docs.xml' path='doc/empty/*'/>
                                  extension(int value) { }

                                  /// <summary>Integer values</summary>
                                  extension(int value) { }

                                  /// <Include file='docs.xml' path='doc/empty/*'/>
                                  extension(long value) { }

                                  /// {|RH8031:<include file='docs.xml' path='doc/empty/*'/>|}
                                  extension(long value) { }

                                  /// <summary>Characters</summary>
                                  /// <Include file='docs.xml' path='doc/empty/*'/>
                                  extension(char value) { }
                              }
                              """;

        const string documentation = """
                                     <doc>
                                         <empty><summary></summary></empty>
                                         <markup><summary><para/></summary></markup>
                                         <filled><summary>From the file</summary></filled>
                                         <twice><summary/><summary> </summary></twice>
                                         <casing><SUMMARY></SUMMARY></casing>
                                     </doc>
                                     """;

        await VerifyRule(diagnosticId, source, documentation: documentation);
    }

    /// <summary>
    /// Verifies that a summary that has content but no text, which an element in another letter case brings in, is reported on the
    /// keyword of its declaration and of those merged with it, while one with text and a summary next to it document them
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [DataRow("RH8031")]
    [Requirement("RH8030-003")]
    [Requirement("SHARED-DOC-010")]
    [Requirement("RH8031-001")]
    public async Task VerifySummaryWithContentButWithoutTextThatAnotherElementBringsIn(string diagnosticId)
    {
        const string source = """
                              /// <Include file='docs.xml' path='doc/markup/*'/>
                              public class Markup { }

                              /// <summary>Extensions</summary>
                              public static class Extensions
                              {
                                  /// <Include file='docs.xml' path='doc/blank/*'/>
                                  {|RH8031:extension|}(string value) { }

                                  /// <Include file='docs.xml' path='doc/nothing/*'/>
                                  {|RH8031:extension|}(int value) { }

                                  /// <Include file='docs.xml' path='doc/markup/*'/>
                                  {|RH8031:extension|}(long value) { }

                                  {|RH8031:extension|}(long value) { }

                                  /// <Include file='docs.xml' path='doc/markup/*'/>
                                  extension(char value) { }

                                  /// <summary>Characters</summary>
                                  extension(char value) { }

                                  /// <Include file='docs.xml' path='doc/unresolved/*'/>
                                  extension(byte value) { }
                              }
                              """;

        const string documentation = """
                                     <doc>
                                         <markup><summary><para/></summary></markup>
                                         <blank><summary>&#x200B;</summary></blank>
                                         <nothing><summary><see cref=""/></summary></nothing>
                                         <unresolved><summary><see cref="Nope"/></summary></unresolved>
                                     </doc>
                                     """;

        await VerifyRule(diagnosticId, source, documentation: documentation);
    }

    #endregion // Tests
}
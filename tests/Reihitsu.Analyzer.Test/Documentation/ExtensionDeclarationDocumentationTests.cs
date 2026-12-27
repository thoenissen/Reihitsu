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
    /// empty summary in a later comment is reported on the element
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

                                  /// <include file='docs.xml' path='doc/empty/*'/>
                                  {|RH8031:extension|}(uint value) { }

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
    /// is reported, while an included one without text does not count
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8031")]
    [Requirement("RH8031-001")]
    [Requirement("RH8031-002")]
    public async Task VerifyWrittenEmptySummaryCountsForEveryMergedDeclaration(string diagnosticId)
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

                                  /// <include file='docs.xml' path='doc/*'/>
                                  {|RH8031:extension|}(byte value) { }

                                  {|RH8031:extension|}(byte value) { }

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

    #endregion // Tests
}
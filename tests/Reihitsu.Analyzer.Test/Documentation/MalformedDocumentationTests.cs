using System;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Verifies that documentation whose XML is not well-formed documents nothing for the rules that require documentation, and
/// that the rules that check a written element keep reporting it
/// </summary>
[TestClass]
public class MalformedDocumentationTests : DocumentationRulesTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: a declaration with a malformed comment is undocumented, a reported element stays
    /// reported, an empty summary is not, and a malformed comment that documents nothing changes nothing
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8001")]
    [DataRow("RH8020")]
    [DataRow("RH8026")]
    [DataRow("RH8030")]
    [DataRow("RH8101")]
    [DataRow("RH8105")]
    [DataRow("RH8107")]
    [Requirement("SHARED-DOC-024")]
    public async Task VerifySpecificationExampleMalformedDocumentationDocumentsNothing(string diagnosticId)
    {
        const string source = """
                              /// <summary>
                              /// Service a & b
                              /// </summary>
                              public class {|RH8001:C|}
                              {
                                  /// <summary>
                                  /// Runs a & b
                                  /// </summary>
                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  public void {|RH8020:Run|}()
                                  {
                                  }

                                  /// <summary>
                                  /// Adds a & b
                                  /// </summary>
                                  /// <param name="value">Value</param>
                                  /// <returns>Sum</returns>
                                  public {|RH8105:int|} {|RH8020:Add|}(int {|RH8101:value|}) => value;

                                  /// <inheritdoc/>
                                  /// <remarks>
                                  /// a & b
                                  /// </remarks>
                                  public override {|RH8105:string|} {|RH8020:ToString|}() => "";

                                  /// <summary></summary>
                                  /// <remarks>
                                  /// a & b
                                  /// </remarks>
                                  public int {|RH8026:Count|};

                                  /// <summary>
                                  /// Size
                                  /// </summary>

                                  /// <remarks>
                                  /// a & b
                                  /// </remarks>
                                  public int {|RH8026:Size|};

                                  /// <summary>
                                  /// a & b
                                  /// </summary>
                                  // Ordinary comment
                                  /// <summary>
                                  /// Weight
                                  /// </summary>
                                  public int Weight;
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the verdicts on members whose only, first, second, or ignored comment is malformed, with and without an
    /// inheritdoc element
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8001")]
    [DataRow("RH8020")]
    [DataRow("RH8026")]
    [DataRow("RH8030")]
    [DataRow("RH8101")]
    [DataRow("RH8105")]
    [DataRow("RH8107")]
    [DataRow("RH8108")]
    [DataRow("RH8203")]
    [Requirement("SHARED-DOC-024")]
    [Requirement("SHARED-DOC-011")]
    [Requirement("SHARED-DOC-012")]
    public async Task VerifyMalformedDocumentationForMembersOfEveryPosition(string diagnosticId)
    {
        const string source = """
                              /// <summary>C</summary>
                              public class C
                              {
                                  /// <summary>Adds a & b</summary>
                                  /// <param name="value">Value</param>
                                  /// <returns>Sum</returns>
                                  public {|RH8105:int|} {|RH8020:Add|}(int {|RH8101:value|}) => value;

                                  /// {|RH8203:<inheritdoc/>|}
                                  /// <remarks>a & b</remarks>
                                  public {|RH8105:int|} {|RH8020:Subtract|}<{|RH8108:T|}>(int {|RH8101:value|}) => value;

                                  /// <summary>Runs</summary>

                                  /// <remarks>a & b</remarks>
                                  public void {|RH8020:Run|}() { }

                                  /// <remarks>a & b</remarks>

                                  /// <summary>Walks</summary>
                                  public void {|RH8020:Walk|}() { }

                                  /// <summary></summary>
                                  /// <remarks>a & b</remarks>
                                  public int {|RH8026:Count|};

                                  /// <summary>Text
                                  public int {|RH8026:Size|};

                                  /// <x:summary>Text</x:summary>
                                  public int {|RH8026:Width|};

                                  /// <summary>a & b</summary>
                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  public void {|RH8020:Stop|}() { }

                                  /// <summary>a & b</summary>
                                  // Note
                                  /// <summary>Resets</summary>
                                  public void Reset() { }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that every form of XML that is not well-formed discards the documentation of its declaration
    /// </summary>
    /// <param name="form">The content of the remarks element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("a & b")]
    [DataRow("&nbsp;")]
    [DataRow("<x:b>a</x:b>")]
    [DataRow("List<string>")]
    [DataRow("<b a=\"1\" a=\"2\">a</b>")]
    [DataRow("<!-- a -- b -->")]
    [DataRow("<b>a")]
    [DataRow("<b>a</i>")]
    [DataRow("<b>a\n\n    /// </b>")]
    [DataRow("x < y")]
    [DataRow("&#0;")]
    [Requirement("SHARED-DOC-024")]
    public async Task VerifyEveryFormOfMalformedXmlDiscardsTheDocumentation(string form)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public class C
                              {
                                  /// <summary>Adds</summary>
                                  /// <param name="value">Value</param>
                                  /// <returns>Sum</returns>
                                  /// <remarks>Form</remarks>
                                  public {|RH8105:int|} {|RH8020:Add|}(int {|RH8101:value|}) => value;
                              }
                              """;

        foreach (var diagnosticId in new[] { "RH8020", "RH8101", "RH8105" })
        {
            await VerifyRule(diagnosticId, source.Replace("Form", form, StringComparison.Ordinal));
        }
    }

    /// <summary>
    /// Verifies that the well-formed counterparts of the malformed forms keep the documentation of their declaration
    /// </summary>
    /// <param name="form">The content of the remarks element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("a &amp; b")]
    [DataRow("&#160;")]
    [DataRow("List&lt;string&gt;")]
    [DataRow("<![CDATA[a & b < c]]>")]
    [DataRow("<!-- a & b -->")]
    [DataRow("x > y")]
    [DataRow("<b>a</b>")]
    [DataRow("<x:b xmlns:x=\"urn:x\">a</x:b>")]
    [Requirement("SHARED-DOC-024")]
    public async Task VerifyWellFormedXmlNextToTheMalformedFormsIsKept(string form)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public class C
                              {
                                  /// <summary>Adds</summary>
                                  /// <param name="value">Value</param>
                                  /// <returns>Sum</returns>
                                  /// <remarks>Form</remarks>
                                  public int Add(int value) => value;
                              }
                              """;

        foreach (var diagnosticId in new[] { "RH8020", "RH8101", "RH8105" })
        {
            await VerifyRule(diagnosticId, source.Replace("Form", form, StringComparison.Ordinal));
        }
    }

    /// <summary>
    /// Verifies for the rules that check a written element, apart from the one that asks a summary for text, that they judge
    /// the elements of a malformed comment, in the first comment and in a later one
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [DataRow("RH8102")]
    [DataRow("RH8103")]
    [DataRow("RH8104")]
    [DataRow("RH8106")]
    [DataRow("RH8109")]
    [DataRow("RH8110")]
    [DataRow("RH8111")]
    [DataRow("RH8201")]
    [DataRow("RH8202")]
    [DataRow("RH8204")]
    [DataRow("RH8306")]
    [DataRow("RH8309")]
    [Requirement("SHARED-DOC-024")]
    public async Task VerifyWrittenElementsOfMalformedDocumentationStayReported(string diagnosticId)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public class Service
                              {
                                  /// <summary></summary>
                                  /// {|RH8111:<typeparam name="T"></typeparam>|}
                                  /// {|RH8109:<typeparam name="z">Z</typeparam>|}
                                  /// {|RH8110:<typeparam>Unnamed</typeparam>|}
                                  /// {|RH8104:<param name="a"></param>|}
                                  /// {|RH8102:<param name="z">Z</param>|}
                                  /// {|RH8103:<param>Unnamed</param>|}
                                  /// {|RH8106:<returns></returns>|}
                                  /// {|RH8202:<value>Value</value>|}
                                  /// <remarks>a & b {|RH8204:<placeholder>P</placeholder>|}</remarks>
                                  public int Stop<T>(int a, int b) => 0;

                                  /// <summary>Runs</summary>

                                  /// {|RH8104:<param name="a"></param>|}
                                  /// {|RH8106:<returns></returns>|}
                                  /// {|RH8202:<value>Value</value>|}
                                  /// <remarks>a & b {|RH8204:<placeholder>P</placeholder>|}</remarks>
                                  public int Run(int a) => 0;

                                  /// {|RH8306:<summary>Gets the size.</summary>|}
                                  /// <remarks>a & b</remarks>
                                  public int Size => 0;

                                  /// <remarks>a & b</remarks>
                                  /// {|RH8309:<summary>Opens</summary>|}
                                  public void Open() { }

                                  ///{|RH8201: <summary>a & b</summary>
                              |}    public override string ToString() => "";

                                  /// <inheritdoc/>
                                  /// <remarks>a & b</remarks>
                                  public override int GetHashCode() => 0;
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    #endregion // Tests
}
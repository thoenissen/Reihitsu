using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Verifies that the documentation rules take an element for a documentation element only when its tag name is written in
/// lower case, without a prefix, and in no XML namespace
/// </summary>
[TestClass]
public class DocumentationTagNameTests : DocumentationRulesTestsBase
{
    #region Properties

    /// <summary>
    /// The rules that read the tag names of documentation elements
    /// </summary>
    private static IEnumerable<string> RulesThatReadTagNames => [
                                                                    "RH8001",
                                                                    "RH8020",
                                                                    "RH8022",
                                                                    "RH8026",
                                                                    "RH8030",
                                                                    "RH8101",
                                                                    "RH8102",
                                                                    "RH8103",
                                                                    "RH8104",
                                                                    "RH8105",
                                                                    "RH8106",
                                                                    "RH8107",
                                                                    "RH8108",
                                                                    "RH8109",
                                                                    "RH8110",
                                                                    "RH8111",
                                                                    "RH8201",
                                                                    "RH8202",
                                                                    "RH8203",
                                                                    "RH8204",
                                                                    "RH8306",
                                                                    "RH8309"
                                                                ];

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies the specification example: elements whose tag name has another letter case, a prefix, or an XML namespace
    /// document nothing and are not reported
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8001")]
    [DataRow("RH8020")]
    [DataRow("RH8105")]
    [DataRow("RH8106")]
    [DataRow("RH8202")]
    [Requirement("SHARED-DOC-024")]
    public async Task VerifySpecificationExampleElementsWithAnotherTagNameDocumentNothing(string diagnosticId)
    {
        const string source = """
                              /// <Summary>
                              /// Service
                              /// </Summary>
                              public class {|RH8001:C|}
                              {
                                  /// <x:inheritdoc xmlns:x="urn:x"/>
                                  public void {|RH8020:Run|}()
                                  {
                                  }

                                  /// <summary xmlns="urn:x">
                                  /// Stops
                                  /// </summary>
                                  public void {|RH8020:Stop|}()
                                  {
                                  }

                                  /// <summary>
                                  /// Counts
                                  /// </summary>
                                  /// <RETURNS></RETURNS>
                                  public {|RH8105:int|} Count() => 0;

                                  /// <summary>
                                  /// Size
                                  /// </summary>
                                  /// <VALUE>Size</VALUE>
                                  /// {|RH8202:<value>Size</value>|}
                                  public int Size => 0;
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the specification example: elements that an element around them puts in an XML namespace are not reported and
    /// do not count
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8107")]
    [DataRow("RH8201")]
    [DataRow("RH8202")]
    [Requirement("SHARED-DOC-024")]
    public async Task VerifySpecificationExampleNestedElementsInNamespaceDoNotCount(string diagnosticId)
    {
        const string source = """
                              public class C
                              {
                                  /// <remarks xmlns="urn:x"><returns>Nothing</returns><value>Value</value></remarks>
                                  public void Run()
                                  {
                                  }

                                  ///{|RH8201: <remarks xmlns="urn:x"><inheritdoc/></remarks>
                              |}    public override string ToString() => "";
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the specification example: param elements in upper case are not reported
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8102")]
    [DataRow("RH8103")]
    [DataRow("RH8104")]
    [Requirement("SHARED-DOC-024")]
    public async Task VerifySpecificationExampleParameterElementsInUpperCaseAreNotReported(string diagnosticId)
    {
        const string source = """
                              public class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <PARAM name="z"></PARAM>
                                  /// <PARAM>Unnamed</PARAM>
                                  public void Run()
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies for the documentation rules that elements in another letter case, with a prefix, and in an XML namespace
    /// neither count nor are reported, apart from placeholder
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(RulesThatReadTagNames))]
    [Requirement("SHARED-DOC-024")]
    public async Task VerifyEveryRuleComparesTagNamesExactly(string diagnosticId)
    {
        const string source = """
                              /// <Summary>C</Summary>
                              public class {|RH8001:C|}
                              {
                                  ///{|RH8201: <INHERITDOC/>
                              |}    public override {|RH8105:string|} {|RH8020:ToString|}() => "";

                                  /// <summary>Adds</summary>
                                  /// <INHERITDOC/>
                                  public {|RH8105:int|} Add<{|RH8108:T|}>(int {|RH8101:value|}) => value;

                                  /// <summary>Gets</summary>
                                  /// <RETURNS></RETURNS>
                                  public {|RH8105:int|} Get() => 0;

                                  /// <summary>Runs</summary>
                                  /// <RETURNS>Nothing</RETURNS>
                                  public void Run() { }

                                  /// <summary>Moves</summary>
                                  /// <TYPEPARAM name="z"></TYPEPARAM>
                                  /// <TYPEPARAM>A</TYPEPARAM>
                                  /// <PARAM name="z"></PARAM>
                                  /// <PARAM>A</PARAM>
                                  public void Move() { }

                                  /// <summary>Copies</summary>
                                  /// <x:typeparam xmlns:x="urn:x" name="z"></x:typeparam>
                                  /// <typeparam xmlns="urn:x"></typeparam>
                                  /// <x:param xmlns:x="urn:x" name="z"></x:param>
                                  /// <param xmlns="urn:x"></param>
                                  public void Copy() { }

                                  /// <summary>Size</summary>
                                  /// <VALUE>Size</VALUE>
                                  public int Size => 0;

                                  /// <Summary>Gets the value.</Summary>
                                  public int {|RH8022:Value|} => 0;

                                  /// <summary xmlns="urn:x">Gets the width.</summary>
                                  public int {|RH8022:Width|} => 0;

                                  /// <Summary></Summary>
                                  public int {|RH8026:A|};

                                  /// <x:summary xmlns:x="urn:x"></x:summary>
                                  public int {|RH8026:B|};

                                  /// <Remarks>R</Remarks>
                                  /// <summary>
                                  /// Text
                                  /// </summary>
                                  public int D;

                                  /// <summary>Closes</summary>
                                  /// <remarks xmlns="urn:x"><returns>N</returns><value>V</value>{|RH8204:<placeholder>P</placeholder>|}</remarks>
                                  public void Close() { }

                                  ///{|RH8201: <remarks xmlns="urn:x"><inheritdoc/></remarks>
                              |}    public override {|RH8105:int|} {|RH8020:GetHashCode|}() => 0;
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that an empty default namespace is no XML namespace, and that an element is identified by the name in its start
    /// tag
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8020")]
    [DataRow("RH8107")]
    [DataRow("RH8202")]
    [Requirement("SHARED-DOC-024")]
    public async Task VerifyEmptyNamespaceAndNameOfTheStartTagDecide(string diagnosticId)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public class C
                              {
                                  /// <summary xmlns="">Runs</summary>
                                  /// {|RH8107:<returns xmlns="">Nothing</returns>|}
                                  public void Run() { }

                                  /// <summary>Stops</summary>
                                  /// <remarks xmlns="urn:x"><b xmlns="">{|RH8107:<returns>Nothing</returns>|}{|RH8202:<value>Value</value>|}</b></remarks>
                                  public void Stop() { }

                                  /// <Summary>Closes</summary>
                                  /// <Returns>Nothing</returns>
                                  public void {|RH8020:Close|}() { }

                                  /// <summary>Opens</Summary>
                                  /// {|RH8107:<returns>Nothing</Returns>|}
                                  public void {|RH8020:Open|}() { }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that elements that an include element brings in count only with the exact tag name and in no XML namespace
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8020")]
    [DataRow("RH8101")]
    [DataRow("RH8105")]
    [DataRow("RH8203")]
    [Requirement("SHARED-DOC-024")]
    [Requirement("SHARED-DOC-007")]
    public async Task VerifyIncludedElementsWithAnotherTagNameDoNotCount(string diagnosticId)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public class C
                              {
                                  /// <include file='docs.xml' path='doc/members/member[@name="Case"]/*'/>
                                  public {|RH8105:int|} {|RH8020:Case|}(int {|RH8101:value|}) => value;

                                  /// <include file='docs.xml' path='doc/members/member[@name="Prefix"]/*'/>
                                  public {|RH8105:int|} {|RH8020:Prefix|}(int {|RH8101:value|}) => value;

                                  /// <include file='docs.xml' path='doc/members/member[@name="Namespace"]/*'/>
                                  public {|RH8105:int|} {|RH8020:Namespace|}(int {|RH8101:value|}) => value;

                                  /// <include file='docs.xml' path='doc/members/member[@name="Exact"]/*'/>
                                  public int Exact(int {|RH8101:value|}) => value;
                              }
                              """;

        const string documentation = """
                                     <doc>
                                         <members>
                                             <member name="Case">
                                                 <Summary>Adds</Summary>
                                                 <Returns>Sum</Returns>
                                                 <Inheritdoc/>
                                             </member>
                                             <member name="Prefix">
                                                 <x:summary xmlns:x="urn:x">Adds</x:summary>
                                                 <x:returns xmlns:x="urn:x">Sum</x:returns>
                                                 <x:inheritdoc xmlns:x="urn:x"/>
                                             </member>
                                             <member name="Namespace">
                                                 <summary xmlns="urn:x">Adds</summary>
                                                 <returns xmlns="urn:x">Sum</returns>
                                                 <inheritdoc xmlns="urn:x"/>
                                             </member>
                                             <member name="Exact">
                                                 <summary>Adds</summary>
                                                 <returns>Sum</returns>
                                             </member>
                                         </members>
                                     </doc>
                                     """;

        await VerifyRule(diagnosticId, source, documentation: documentation);
    }

    /// <summary>
    /// Verifies the specification example: a param or typeparam element in another letter case, with a prefix, or in an XML namespace
    /// documents no parameter
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [DataRow("RH8108")]
    [Requirement("SHARED-DOC-012")]
    [Requirement("SHARED-DOC-024")]
    public async Task VerifySpecificationExampleParameterElementsWithAnotherTagNameDocumentNothing(string diagnosticId)
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <PARAM name="value">Value</PARAM>
                                  public void Casing(int {|RH8101:value|})
                                  {
                                  }

                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <x:param xmlns:x="urn:x" name="value">Value</x:param>
                                  public void Prefix(int {|RH8101:value|})
                                  {
                                  }

                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <param xmlns="urn:x" name="value">Value</param>
                                  public void Namespace(int {|RH8101:value|})
                                  {
                                  }

                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <TYPEPARAM name="T">Element</TYPEPARAM>
                                  public void Generic<{|RH8108:T|}>()
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies for every rule that requires a parameter to be documented that an element with another tag name does not document it,
    /// in a later comment, in an included file, on another part of a type, on a merged extension declaration, and next to an element that counts
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8032")]
    [DataRow("RH8033")]
    [DataRow("RH8101")]
    [DataRow("RH8108")]
    [Requirement("SHARED-DOC-012")]
    [Requirement("SHARED-DOC-024")]
    public async Task VerifyParameterElementsWithAnotherTagNameDocumentNothing(string diagnosticId)
    {
        const string source = """
                              /// <summary>Service</summary>
                              /// <PARAM name="size">Size</PARAM>
                              /// <TypeParam name="TItem">Item</TypeParam>
                              public class Service<{|RH8108:TItem|}>(int {|RH8101:size|})
                              {
                                  /// <summary>Runs</summary>

                                  /// <x:typeparam xmlns:x="urn:x" name="T">Element</x:typeparam>
                                  /// <x:param xmlns:x="urn:x" name="value">Value</x:param>
                                  public void Later<{|RH8108:T|}>(int {|RH8101:value|}) { }

                                  /// <summary>Runs</summary>
                                  /// <Param name="a">A</Param>
                                  /// <param name="b">B</param>
                                  /// <PARAM name="b">B</PARAM>
                                  /// <param xmlns="urn:x" name="c">C</param>
                                  public void Mixed(int {|RH8101:a|}, int b, int {|RH8101:c|}) { }

                                  /// <summary>Runs</summary>
                                  /// <typeparam xmlns="" name="T">Element</typeparam>
                                  /// <param xmlns="" name="value">Value</param>
                                  public void EmptyNamespace<T>(int value) { }

                                  /// <include file='docs.xml' path='doc/casing/*'/>
                                  public void Casing<{|RH8108:T|}>(int {|RH8101:value|}) { }

                                  /// <include file='docs.xml' path='doc/prefix/*'/>
                                  public void Prefix<{|RH8108:T|}>(int {|RH8101:value|}) { }

                                  /// <include file='docs.xml' path='doc/space/*'/>
                                  public void Namespace<{|RH8108:T|}>(int {|RH8101:value|}) { }

                                  /// <include file='docs.xml' path='doc/exact/*'/>
                                  public void Exact<T>(int value) { }
                              }

                              /// <summary>Parts</summary>
                              public partial class Parts(int {|RH8101:a|}, int b) { }

                              /// <PARAM name="a">A</PARAM>
                              /// <param name="b">B</param>
                              public partial class Parts { }

                              /// <summary>Extensions</summary>
                              public static class Extensions
                              {
                                  /// <summary>Arrays</summary>
                                  /// <TypeParam name="T">Element</TypeParam>
                                  /// <Param name="values">Values</Param>
                                  extension<{|RH8033:T|}>(T[] {|RH8032:values|}) { }

                                  /// <summary>Numbers</summary>
                                  extension(int {|RH8032:value|}) { }

                                  /// <x:param xmlns:x="urn:x" name="value">Value</x:param>
                                  extension(int {|RH8032:value|}) { }

                                  /// <include file='docs.xml' path='doc/casing/*'/>
                                  /// <summary>Lists</summary>
                                  extension<{|RH8033:T|}>(System.Collections.Generic.List<T> {|RH8032:value|}) { }

                                  /// <include file='docs.xml' path='doc/exact/*'/>
                                  extension<T>(System.Collections.Generic.Queue<T> value) { }
                              }
                              """;

        const string documentation = """
                                     <doc>
                                         <casing><TYPEPARAM name="T">Element</TYPEPARAM><PARAM name="value">Value</PARAM></casing>
                                         <prefix xmlns:x="urn:x"><x:typeparam name="T">Element</x:typeparam><x:param name="value">Value</x:param></prefix>
                                         <space><typeparam xmlns="urn:x" name="T">Element</typeparam><param xmlns="urn:x" name="value">Value</param></space>
                                         <exact><summary>Runs</summary><typeparam name="T">Element</typeparam><param name="value">Value</param></exact>
                                     </doc>
                                     """;

        await VerifyRule(diagnosticId, source, documentation: documentation);
    }

    /// <summary>
    /// Verifies the specification example: a name attribute documents a parameter only when its value, with character references
    /// decoded, is exactly the name of the parameter
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [Requirement("SHARED-DOC-012")]
    public async Task VerifySpecificationExampleNameAttributeIsComparedExactly(string diagnosticId)
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <param name=" value ">Value</param>
                                  public void Spaces(int {|RH8101:value|})
                                  {
                                  }

                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <param name="va&#x200B;lue">Value</param>
                                  public void FormatCharacter(int {|RH8101:value|})
                                  {
                                  }

                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <param name="v\u0061lue">Value</param>
                                  public void Escape(int {|RH8101:value|})
                                  {
                                  }

                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <param name="value x">Value</param>
                                  public void TwoWords(int {|RH8101:value|})
                                  {
                                  }

                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <param Name="value">Value</param>
                                  public void AttributeCasing(int {|RH8101:value|})
                                  {
                                  }

                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <param name="valu&#101;">Value</param>
                                  public void CharacterReference(int value)
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    #endregion // Tests
}
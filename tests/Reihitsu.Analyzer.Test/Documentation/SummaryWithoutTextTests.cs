using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Tests for which summaries without text RH8030 reports: several summaries, those of later comments and of explicit interface
/// implementations, and those that an include element brings in
/// </summary>
[TestClass]
public class SummaryWithoutTextTests : DocumentationRulesTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: each summary without text is reported, next to one with text, in a later comment, and on
    /// a part of a partial declaration
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [Requirement("RH8030-001")]
    [Requirement("RH8030-002")]
    public async Task VerifySpecificationExampleEverySummaryWithoutTextIsReported(string diagnosticId)
    {
        const string source = """
                              /// {|RH8030:<summary></summary>|}
                              /// <summary>Text</summary>
                              public class A
                              {
                              }

                              /// <summary>Text</summary>
                              /// {|RH8030:<summary></summary>|}
                              public class B
                              {
                              }

                              /// <summary>Text</summary>

                              /// {|RH8030:<summary></summary>|}
                              public class C
                              {
                              }

                              /// <remarks>Remarks</remarks>

                              /// {|RH8030:<summary></summary>|}
                              public class D
                              {
                              }

                              /// {|RH8030:<summary></summary>|}
                              /// {|RH8030:<summary></summary>|}
                              public class E
                              {
                              }

                              /// {|RH8030:<summary></summary>|}
                              public partial class F
                              {
                                  /// {|RH8030:<summary></summary>|}
                                  public partial void Run();

                                  /// <summary>Runs</summary>
                                  public partial void Run()
                                  {
                                  }
                              }

                              /// <summary>Text</summary>
                              public partial class F
                              {
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the specification example: a summary without text on an explicit interface implementation is reported, while one in
    /// malformed documentation and a missing one are not
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [DataRow("RH8020")]
    [DataRow("RH8021")]
    [Requirement("RH8030-001")]
    [Requirement("SHARED-DOC-009")]
    [Requirement("SHARED-DOC-025")]
    public async Task VerifySpecificationExampleExplicitImplementationsAreChecked(string diagnosticId)
    {
        const string source = """
                              using System;

                              /// <summary>
                              /// Resource
                              /// </summary>
                              public class Resource : IDisposable, ICloneable, IComparable
                              {
                                  /// {|RH8030:<summary></summary>|}
                                  void IDisposable.Dispose()
                                  {
                                  }

                                  object ICloneable.Clone() => null;

                                  /// <summary></summary>
                                  /// <remarks>a & b</remarks>
                                  int IComparable.CompareTo(object obj) => 0;
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that a summary without text is reported as the first, the middle, and the last of three, in one comment and over
    /// three comments
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [Requirement("RH8030-001")]
    public async Task VerifySummaryWithoutTextIsReportedAtEveryPosition(string diagnosticId)
    {
        const string source = """
                              /// {|RH8030:<summary/>|}
                              /// <summary>Second</summary>
                              /// <summary>Third</summary>
                              public class First { }

                              /// <summary>First</summary>
                              /// {|RH8030:<summary> </summary>|}
                              /// <summary>Third</summary>
                              public class Middle { }

                              /// <summary>First</summary>
                              /// <summary>Second</summary>
                              /// {|RH8030:<summary>
                              /// </summary>|}
                              public class Last { }

                              /// {|RH8030:<summary></summary>|}

                              /// <summary>Second</summary>

                              /// <summary>Third</summary>
                              public class FirstComment { }

                              /// <summary>First</summary>

                              /// {|RH8030:<summary></summary>|}

                              /// <summary>Third</summary>
                              public class MiddleComment { }

                              /// <summary>First</summary>

                              /** <summary>Second</summary> */

                              /** {|RH8030:<summary></summary>|} */
                              public class LastComment { }

                              /// {|RH8030:<summary></summary>|}
                              /// {|RH8030:<summary/>|}

                              /// {|RH8030:<summary> </summary>|}
                              public class All { }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that a summary without text is reported on every kind of member that explicitly implements an interface member, in a
    /// class and in an interface, while a summary with text and a missing one are not
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [Requirement("RH8030-001")]
    [Requirement("SHARED-DOC-009")]
    public async Task VerifySummaryWithoutTextOnEveryKindOfExplicitImplementationIsReported(string diagnosticId)
    {
        const string source = """
                              using System;

                              /// <summary>Contract</summary>
                              public interface IContract<TSelf>
                                  where TSelf : IContract<TSelf>
                              {
                                  /// <summary>Size</summary>
                                  int Size { get; }

                                  /// <summary>Value</summary>
                                  int this[int index] { get; }

                                  /// <summary>Changed</summary>
                                  event Action Changed;

                                  /// <summary>Runs</summary>
                                  void Run();

                                  /// <summary>Stops</summary>
                                  void Stop();

                                  /// <summary>Closes</summary>
                                  void Close();

                                  /// <summary>Adds</summary>
                                  static abstract TSelf operator +(TSelf left, TSelf right);

                                  /// <summary>Converts</summary>
                                  static abstract explicit operator int(TSelf value);
                              }

                              /// <summary>Service</summary>
                              public class Service : IContract<Service>
                              {
                                  /// {|RH8030:<summary></summary>|}
                                  int IContract<Service>.Size => 0;

                                  /// {|RH8030:<summary></summary>|}
                                  int IContract<Service>.this[int index] => index;

                                  /// {|RH8030:<summary></summary>|}
                                  event Action IContract<Service>.Changed { add { } remove { } }

                                  /// {|RH8030:<summary><para/></summary>|}
                                  void IContract<Service>.Run() { }

                                  /// <summary>Stops</summary>
                                  void IContract<Service>.Stop() { }

                                  void IContract<Service>.Close() { }

                                  /// {|RH8030:<summary></summary>|}
                                  static Service IContract<Service>.operator +(Service left, Service right) => left;

                                  /// {|RH8030:<summary></summary>|}
                                  static explicit IContract<Service>.operator int(Service value) => 0;
                              }

                              /// <summary>Base</summary>
                              public interface IBase
                              {
                                  /// <summary>Runs</summary>
                                  void Run();
                              }

                              /// <summary>Derived</summary>
                              public interface IDerived : IBase
                              {
                                  /// <summary>Runs</summary>

                                  /// {|RH8030:<summary></summary>|}
                                  void IBase.Run() { }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that a summary without text is reported on either part of a partial member, in its first and in a later comment,
    /// whatever the other part says, and not on the defining part of a constructor
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [Requirement("RH8030-001")]
    public async Task VerifyPartsOfPartialMembersAreJudgedByTheirOwnComments(string diagnosticId)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class Service
                              {
                                  /// <summary></summary>
                                  public partial Service(int size);

                                  /// {|RH8030:<summary></summary>|}
                                  public partial Service(int size) { }

                                  /// <summary>Runs</summary>
                                  public partial void Run();

                                  /// <summary>Runs</summary>

                                  /// {|RH8030:<summary></summary>|}
                                  public partial void Run() { }

                                  /// {|RH8030:<summary></summary>|}
                                  public partial int Size { get; }

                                  /// {|RH8030:<summary></summary>|}
                                  public partial int Size => 0;
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the specification example: an include element that brings in a summary without text is reported, whatever other
    /// summaries the declaration or the included content has, while one written in another letter case is not
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [Requirement("RH8030-003")]
    public async Task VerifySpecificationExampleIncludeThatBringsInSummaryWithoutTextIsReported(string diagnosticId)
    {
        const string source = """
                              /// {|RH8030:<include file='docs.xml' path='doc/empty/*'/>|}
                              public class A
                              {
                              }

                              /// <include file='docs.xml' path='doc/filled/*'/>
                              public class B
                              {
                              }

                              /// {|RH8030:<include file='docs.xml' path='doc/both/*'/>|}
                              public class C
                              {
                              }

                              /// <summary>Text</summary>
                              /// {|RH8030:<include file='docs.xml' path='doc/empty/*'/>|}
                              public class D
                              {
                              }

                              /// <summary>Text</summary>
                              /// <include file='docs.xml' path='doc/nested/*'/>
                              public class E
                              {
                              }

                              /// <summary>Text</summary>
                              /// <Include file='docs.xml' path='doc/empty/*'/>
                              public class F
                              {
                              }
                              """;

        const string documentation = """
                                     <doc>
                                         <empty><summary></summary></empty>
                                         <filled><summary>From the file</summary></filled>
                                         <both><summary></summary><summary>From the file</summary></both>
                                         <nested><remarks><summary></summary></remarks></nested>
                                     </doc>
                                     """;

        await VerifyRule(diagnosticId, source, documentation: documentation);
    }

    /// <summary>
    /// Verifies that an include element is reported once and as a whole, with an end tag, for several summaries without text, and for
    /// a nested include element, and that only a summary that counts by its name is one
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [Requirement("RH8030-003")]
    [Requirement("SHARED-DOC-024")]
    public async Task VerifyIncludeElementIsReportedOnceAsAWhole(string diagnosticId)
    {
        const string source = """
                              /// {|RH8030:<include file='docs.xml' path='doc/empty/*'></include>|}
                              public class EndTag { }

                              /// {|RH8030:<include file='docs.xml'
                              ///          path='doc/empty/*'>
                              /// </include>|}
                              public class SeveralLines { }

                              /// {|RH8030:<include file='docs.xml' path='doc/twice/*'/>|}
                              public class Twice { }

                              /// {|RH8030:<include file='docs.xml' path='doc/outer/*'/>|}
                              public class Outer { }

                              /// {|RH8030:<include file='docs.xml' path='doc/broken/*'/>|}
                              public class Broken { }

                              /// <include file='docs.xml' path='doc/casing/*'/>
                              public class Casing { }

                              /// <include file='docs.xml' path='doc/space/*'/>
                              public class Space { }

                              /// <include file='missing.xml' path='doc/empty/*'/>
                              public class Missing { }

                              /// <include file='docs.xml' path='doc/unknown/*'/>
                              public class Unknown { }

                              /// <include file='docs.xml' path='doc/unknown/*'><summary></summary></include>
                              public class LeftInPlace { }
                              """;

        const string documentation = """
                                     <doc>
                                         <empty><summary></summary></empty>
                                         <filled><summary>From the file</summary></filled>
                                         <twice><summary/><remarks>Remarks</remarks><summary> </summary></twice>
                                         <outer><include file='docs.xml' path='doc/empty/*'/></outer>
                                         <casing><SUMMARY></SUMMARY></casing>
                                         <space><summary xmlns="urn:x"></summary></space>
                                         <broken><summary><include file='missing.xml' path='doc/*'/></summary></broken>
                                     </doc>
                                     """;

        await VerifyRule(diagnosticId, source, documentation: documentation);
    }

    /// <summary>
    /// Verifies that of several include elements and summaries of one declaration exactly those are reported that have or bring in no
    /// text, at every position and in every comment
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [Requirement("RH8030-003")]
    [Requirement("RH8030-001")]
    public async Task VerifyOnlyTheIncludeThatBringsInTheSummaryWithoutTextIsReported(string diagnosticId)
    {
        const string source = """
                              /// {|RH8030:<include file='docs.xml' path='doc/empty/*'/>|}
                              /// <include file='docs.xml' path='doc/filled/*'/>
                              /// <include file='docs.xml' path='doc/filled/*'/>
                              public class First { }

                              /// <include file='docs.xml' path='doc/filled/*'/>
                              /// {|RH8030:<include file='docs.xml' path='doc/empty/*'/>|}
                              /// <include file='docs.xml' path='doc/filled/*'/>
                              public class Middle { }

                              /// <include file='docs.xml' path='doc/filled/*'/>
                              /// <include file='docs.xml' path='doc/unknown/*'/>
                              /// {|RH8030:<include file='docs.xml' path='doc/empty/*'/>|}
                              public class Last { }

                              /// {|RH8030:<include file='docs.xml' path='doc/empty/*'/>|}
                              /// {|RH8030:<include file='docs.xml' path='doc/empty/*'/>|}
                              public class Both { }

                              /// {|RH8030:<summary></summary>|}
                              /// <include file='docs.xml' path='doc/filled/*'/>
                              /// {|RH8030:<include file='docs.xml' path='doc/empty/*'/>|}
                              public class Mixed { }

                              /// <include file='docs.xml' path='doc/filled/*'/>

                              /// {|RH8030:<include file='docs.xml' path='doc/empty/*'/>|}
                              public class Later { }

                              /// <include file='docs.xml' path='doc/empty/*'/>
                              // Note
                              /// {|RH8030:<include file='docs.xml' path='doc/empty/*'/>|}
                              public class Behind { }

                              /** {|RH8030:<include file='docs.xml' path='doc/empty/*'/>|} */
                              public class Delimited { }
                              """;

        const string documentation = """
                                     <doc>
                                         <empty><summary></summary></empty>
                                         <filled><summary>From the file</summary></filled>
                                         <twice><summary/><remarks>Remarks</remarks><summary> </summary></twice>
                                         <outer><include file='docs.xml' path='doc/empty/*'/></outer>
                                         <casing><SUMMARY></SUMMARY></casing>
                                         <space><summary xmlns="urn:x"></summary></space>
                                         <broken><summary><include file='missing.xml' path='doc/*'/></summary></broken>
                                     </doc>
                                     """;

        await VerifyRule(diagnosticId, source, documentation: documentation);
    }

    /// <summary>
    /// Verifies that an include element is reported on every kind of declaration on which a written summary without text is, and next
    /// to an inheritdoc element, but not nested in another element, in malformed documentation, or on an extension declaration
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [Requirement("RH8030-003")]
    public async Task VerifyIncludeIsReportedUnderTheConditionsOfAWrittenSummary(string diagnosticId)
    {
        const string source = """
                              using System;

                              /// <summary>Service</summary>
                              public partial class Service : IDisposable
                              {
                                  /// {|RH8030:<include file='docs.xml' path='doc/empty/*'/>|}
                                  private int _a, _b;

                                  /// {|RH8030:<include file='docs.xml' path='doc/empty/*'/>|}
                                  public event Action Moved, Resized;

                                  /// {|RH8030:<include file='docs.xml' path='doc/empty/*'/>|}
                                  void IDisposable.Dispose() { }

                                  /// {|RH8030:<include file='docs.xml' path='doc/empty/*'/>|}
                                  public partial void Run();

                                  /// <summary>Runs</summary>
                                  public partial void Run() { }

                                  /// <summary>Stops</summary>
                                  public partial void Stop();

                                  /// {|RH8030:<include file='docs.xml' path='doc/empty/*'/>|}
                                  public partial void Stop() { }

                                  /// <include file='docs.xml' path='doc/empty/*'/>
                                  public partial Service(int size);

                                  /// <summary>Service</summary>
                                  public partial Service(int size) { }

                                  /// <inheritdoc/>
                                  /// {|RH8030:<include file='docs.xml' path='doc/empty/*'/>|}
                                  public override string ToString() => "";

                                  /// <summary>Closes</summary>
                                  /// <remarks><include file='docs.xml' path='doc/empty/*'/></remarks>
                                  public void Close() { }

                                  /// <include file='docs.xml' path='doc/empty/*'/>
                                  /// <remarks>a & b</remarks>
                                  public void Open() { }
                              }

                              /// {|RH8030:<include file='docs.xml' path='doc/empty/*'/>|}
                              public partial class Service { }

                              /// <include file='docs.xml' path='doc/empty/*'/>
                              public partial class Malformed { }

                              /// <remarks>a & b</remarks>
                              public partial class Malformed { }

                              /// <summary>Status</summary>
                              public enum Status
                              {
                                  /// {|RH8030:<include file='docs.xml' path='doc/empty/*'/>|}
                                  Active,
                              }

                              /// <summary>Extensions</summary>
                              public static class Extensions
                              {
                                  /// <include file='docs.xml' path='doc/empty/*'/>
                                  extension(string value) { }
                              }
                              """;

        const string documentation = """
                                     <doc>
                                         <empty><summary></summary></empty>
                                         <filled><summary>From the file</summary></filled>
                                         <twice><summary/><remarks>Remarks</remarks><summary> </summary></twice>
                                         <outer><include file='docs.xml' path='doc/empty/*'/></outer>
                                         <casing><SUMMARY></SUMMARY></casing>
                                         <space><summary xmlns="urn:x"></summary></space>
                                         <broken><summary><include file='missing.xml' path='doc/*'/></summary></broken>
                                     </doc>
                                     """;

        await VerifyRule(diagnosticId, source, documentation: documentation);
    }

    /// <summary>
    /// Verifies that an include element is judged on a union whose documentation holds a param element, which the compiler does not
    /// expand for the union itself, also next to a part whose XML is malformed
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [Requirement("RH8030-001")]
    [Requirement("RH8030-003")]
    [Requirement("SHARED-DOC-010")]
    public async Task VerifyIncludeOnUnionWhoseDocumentationHoldsParamElement(string diagnosticId)
    {
        const string source = """
                              /// {|RH8030:<include file='docs.xml' path='doc/empty/*'/>|}
                              /// <param name="q">Q</param>
                              public union Included(int, string);

                              /// <include file='docs.xml' path='doc/filled/*'/>
                              /// <param name="q">Q</param>
                              public union Filled(int, string);

                              /// {|RH8030:<summary><include file='missing.xml' path='doc/empty/*'/></summary>|}
                              /// <param name="q">Q</param>
                              public union Written(int, string);

                              /// {|RH8030:<include file='docs.xml' path='doc/empty/*'/>|}
                              /// <param name="q">Q</param>
                              public partial union Parts(int, string);

                              /// <remarks>a & b</remarks>
                              public partial union Parts { }
                              """;

        const string documentation = """
                                     <doc>
                                         <empty><summary></summary></empty>
                                         <filled><summary>From the file</summary></filled>
                                         <twice><summary/><remarks>Remarks</remarks><summary> </summary></twice>
                                         <outer><include file='docs.xml' path='doc/empty/*'/></outer>
                                         <casing><SUMMARY></SUMMARY></casing>
                                         <space><summary xmlns="urn:x"></summary></space>
                                         <broken><summary><include file='missing.xml' path='doc/*'/></summary></broken>
                                     </doc>
                                     """;

        await VerifyRule(diagnosticId,
                         source,
                         documentation: documentation,
                         configure: UnionParameterDocumentationCompilerFailure.IgnoreCompilerDiagnostics);
    }

    /// <summary>
    /// Verifies that an include element that brings in a summary without text is reported when the documentation mode is parse
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [Requirement("RH8030-003")]
    [Requirement("SHARED-DOC-008")]
    public async Task VerifyIncludeIsReportedInParseMode(string diagnosticId)
    {
        const string source = """
                              /// {|RH8030:<include file='docs.xml' path='doc/empty/*'/>|}
                              public class A { }

                              /// <include file='docs.xml' path='doc/filled/*'/>
                              public class B { }
                              """;

        const string documentation = """
                                     <doc>
                                         <empty><summary></summary></empty>
                                         <filled><summary>From the file</summary></filled>
                                         <twice><summary/><remarks>Remarks</remarks><summary> </summary></twice>
                                         <outer><include file='docs.xml' path='doc/empty/*'/></outer>
                                         <casing><SUMMARY></SUMMARY></casing>
                                         <space><summary xmlns="urn:x"></summary></space>
                                         <broken><summary><include file='missing.xml' path='doc/*'/></summary></broken>
                                     </doc>
                                     """;

        await VerifyRule(diagnosticId,
                         source,
                         documentation: documentation,
                         configure: static test => test.SolutionTransforms.Add(ApplyDocumentationModeParseToTestProject));
    }

    #endregion // Tests
}
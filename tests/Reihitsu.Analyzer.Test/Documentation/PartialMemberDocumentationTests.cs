using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Verifiers;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Tests for the shared requirement that each part of a partial member is judged by its own documentation. Every test runs
/// its source once per rule: the source marks the diagnostics of all the rules, and the marks of the other rules are
/// removed. The base class only provides the helper for included files
/// </summary>
[TestClass]
public class PartialMemberDocumentationTests : AnalyzerTestsBase<RH8101ElementParametersMustBeDocumentedAnalyzer>
{
    #region Constants

    /// <summary>
    /// The included file of the tests with a separator between two documentation comments
    /// </summary>
    private const string SeparatorDocumentation = """
                                                  <doc>
                                                      <members>
                                                          <member name="Full">
                                                              <summary>From the file</summary>
                                                              <typeparam name="T">Element</typeparam>
                                                              <param name="value">Value</param>
                                                              <returns>Result</returns>
                                                          </member>
                                                          <member name="Summary">
                                                              <summary>From the file</summary>
                                                          </member>
                                                          <member name="Inheritdoc">
                                                              <inheritdoc/>
                                                          </member>
                                                      </members>
                                                  </doc>
                                                  """;

    /// <summary>
    /// The line of a source that a test replaces with what stands between two documentation comments
    /// </summary>
    private const string SeparatorPlaceholder = "// Separator";

    /// <summary>
    /// The line of a source that a test replaces with the element of the first documentation comment
    /// </summary>
    private const string FirstElementPlaceholder = "/// <remarks>First</remarks>";

    /// <summary>
    /// The line of a source that a test replaces with the element of the last documentation comment
    /// </summary>
    private const string LastElementPlaceholder = "/// <remarks>Last</remarks>";

    /// <summary>
    /// The same documentation comments on a declaration in one part, on a defining part, and on an implementing part, next to
    /// a part with a summary and next to a part without a comment. A test replaces the line of the first element with the comments
    /// </summary>
    private const string OwnCommentParts = """
                                           /// <summary>Service</summary>
                                           public partial class C
                                           {
                                               /// <remarks>First</remarks>
                                               public void OnePart()
                                               {
                                               }

                                               /// <remarks>First</remarks>
                                               public partial void OwnAndSummary();

                                               /// <summary>Runs</summary>
                                               public partial void OwnAndSummary()
                                               {
                                               }

                                               /// <summary>Runs</summary>
                                               public partial void SummaryAndOwn();

                                               /// <remarks>First</remarks>
                                               public partial void SummaryAndOwn()
                                               {
                                               }

                                               /// <remarks>First</remarks>
                                               public partial void OwnAndBare();

                                               public partial void OwnAndBare()
                                               {
                                               }

                                               public partial void BareAndOwn();

                                               /// <remarks>First</remarks>
                                               public partial void BareAndOwn()
                                               {
                                               }
                                           }
                                           """;

    /// <summary>
    /// An include element that brings in a summary
    /// </summary>
    private const string IncludedSummaryElement = "/// <include file='docs.xml' path='doc/members/member[@name=\"Summary\"]/*'/>";

    /// <summary>
    /// The specification example of the parts of non-private members
    /// </summary>
    private const string NonPrivatePartsExample = """
                                                  using System;

                                                  /// <summary>
                                                  /// Service
                                                  /// </summary>
                                                  public partial class C
                                                  {
                                                      /// <remarks>
                                                      /// Remarks
                                                      /// </remarks>
                                                      public partial C(int size);

                                                      /// <summary>
                                                      /// Creates
                                                      /// </summary>
                                                      public partial C(int size)
                                                      {
                                                      }

                                                      /// <summary>
                                                      /// Creates
                                                      /// </summary>
                                                      public partial C(string name);

                                                      /// <remarks>
                                                      /// Remarks
                                                      /// </remarks>
                                                      public partial {|RH8017:C|}(string name)
                                                      {
                                                      }

                                                      /// <remarks>
                                                      /// Remarks
                                                      /// </remarks>
                                                      public partial void {|RH8020:Run|}();

                                                      /// <summary>
                                                      /// Runs
                                                      /// </summary>
                                                      public partial void Run()
                                                      {
                                                      }

                                                      /// <summary>
                                                      /// Stops
                                                      /// </summary>
                                                      public partial void Stop();

                                                      /// <remarks>
                                                      /// Remarks
                                                      /// </remarks>
                                                      public partial void {|RH8020:Stop|}()
                                                      {
                                                      }

                                                      /// <remarks>
                                                      /// Remarks
                                                      /// </remarks>
                                                      public partial void {|RH8020:Reset|}();

                                                      /// <remarks>
                                                      /// Remarks
                                                      /// </remarks>
                                                      public partial void {|RH8020:Reset|}()
                                                      {
                                                      }

                                                      public partial void {|RH8020:Close|}();

                                                      /// <summary>
                                                      /// Closes
                                                      /// </summary>
                                                      public partial void Close()
                                                      {
                                                      }

                                                      /// <remarks>
                                                      /// Remarks
                                                      /// </remarks>
                                                      public override partial string {|RH8020:ToString|}();

                                                      /// <inheritdoc/>
                                                      public override partial string ToString() => "";

                                                      /// <remarks>
                                                      /// Remarks
                                                      /// </remarks>
                                                      public partial int {|RH8022:Count|} { get; }

                                                      /// <summary>
                                                      /// Count
                                                      /// </summary>
                                                      public partial int Count => 0;

                                                      /// <remarks>
                                                      /// Remarks
                                                      /// </remarks>
                                                      public partial int {|RH8024:this|}[int index] { get; }

                                                      /// <summary>
                                                      /// Item
                                                      /// </summary>
                                                      public partial int this[int index] => 0;

                                                      /// <remarks>
                                                      /// Remarks
                                                      /// </remarks>
                                                      public partial event Action {|RH8028:Changed|};

                                                      /// <summary>
                                                      /// Raised after a change
                                                      /// </summary>
                                                      public partial event Action Changed
                                                      {
                                                          add
                                                          {
                                                          }
                                                          remove
                                                          {
                                                          }
                                                      }
                                                  }
                                                  """;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// What makes the compiler ignore the documentation comments in front of it when another one follows
    /// </summary>
    private static string[] Separators => [
                                              "// Note",
                                              "/* Note */",
                                              "#pragma warning disable CS1591",
                                              "#region Note\n#endregion // Note",
                                              "#if UNDEFINED\n#endif",
                                              "#if UNDEFINED\nint Removed;\n#endif"
                                          ];

    /// <summary>
    /// The rules about the elements of a method, each with every separator
    /// </summary>
    private static IEnumerable<object[]> ElementRulesAndSeparators => new[] { "RH8101", "RH8105", "RH8108", "RH8020" }.SelectMany(_ => Separators,
                                                                                                                                  (diagnosticId,
                                                                                                                                   separator) => new object[]
                                                                                                                                                 {
                                                                                                                                                     diagnosticId,
                                                                                                                                                     separator
                                                                                                                                                 });

    /// <summary>
    /// The rule about the <c>inheritdoc</c> element, with every separator
    /// </summary>
    private static IEnumerable<object[]> InheritdocRuleAndSeparators => Separators.Select(separator => new object[] { "RH8203", separator });

    /// <summary>
    /// The rule about the <c>inheritdoc</c> element, with every separator, each without an include element, with one in the
    /// first documentation comment, and with one in the last documentation comment
    /// </summary>
    private static IEnumerable<object[]> InheritdocRuleSeparatorsAndElements => Separators.SelectMany(separator => new[]
                                                                                                                   {
                                                                                                                       new object[]
                                                                                                                       {
                                                                                                                           "RH8203",
                                                                                                                           separator,
                                                                                                                           FirstElementPlaceholder,
                                                                                                                           LastElementPlaceholder
                                                                                                                       },
                                                                                                                       new object[]
                                                                                                                       {
                                                                                                                           "RH8203",
                                                                                                                           separator,
                                                                                                                           IncludedSummaryElement,
                                                                                                                           LastElementPlaceholder
                                                                                                                       },
                                                                                                                       new object[]
                                                                                                                       {
                                                                                                                           "RH8203",
                                                                                                                           separator,
                                                                                                                           FirstElementPlaceholder,
                                                                                                                           IncludedSummaryElement
                                                                                                                       }
                                                                                                                   });

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies the specification example: a part that lacks the described parameter, type parameter, or return value
    /// is reported whatever the other part describes or inherits, and a complete part is not
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [DataRow("RH8105")]
    [DataRow("RH8108")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-DOC-011")]
    [Requirement("SHARED-DOC-012")]
    [Requirement("RH8101-001")]
    [Requirement("RH8105-001")]
    [Requirement("RH8108-001")]
    public async Task VerifySpecificationExampleMethodPartsAreJudgedByTheirOwnElements(string diagnosticId)
    {
        const string source = """
                              /// <summary>
                              /// Contract
                              /// </summary>
                              public interface I
                              {
                                  /// <summary>
                                  /// Reads
                                  /// </summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  int Read<T>(int value);

                                  /// <summary>
                                  /// Writes
                                  /// </summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  int Write<T>(int value);
                              }

                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C : I
                              {
                                  /// <summary>
                                  /// Converts
                                  /// </summary>
                                  public partial {|RH8105:int|} Convert<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <summary>
                                  /// Converts
                                  /// </summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int Convert<T>(int value) => 0;

                                  /// <summary>
                                  /// Parses
                                  /// </summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int Parse<T>(int value);

                                  /// <summary>
                                  /// Parses
                                  /// </summary>
                                  public partial {|RH8105:int|} Parse<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /// <summary>
                                  /// Reads
                                  /// </summary>
                                  public partial {|RH8105:int|} Read<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <inheritdoc/>
                                  public partial int Read<T>(int value) => 0;

                                  /// <inheritdoc/>
                                  public partial int Write<T>(int value);

                                  /// <summary>
                                  /// Writes
                                  /// </summary>
                                  public partial {|RH8105:int|} Write<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /// <summary>
                                  /// Counts
                                  /// </summary>
                                  public partial {|RH8105:int|} Count<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <summary>
                                  /// Counts
                                  /// </summary>
                                  public partial {|RH8105:int|} Count<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /// <summary>
                                  /// Sums
                                  /// </summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int Sum<T>(int value);

                                  public partial int Sum<T>(int value) => 0;
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the specification example: elements that an included file brings in count for the part that includes
    /// them and not for the other part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [DataRow("RH8105")]
    [DataRow("RH8108")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("SHARED-DOC-012")]
    [Requirement("RH8101-001")]
    [Requirement("RH8105-001")]
    [Requirement("RH8108-001")]
    public async Task VerifySpecificationExampleIncludedElementsCountForTheirOwnPart(string diagnosticId)
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C
                              {
                                  /// <include file='docs.xml' path='doc/members/member[@name="Full"]/*'/>
                                  public partial int Convert<T>(int value);

                                  /// <summary>
                                  /// Converts
                                  /// </summary>
                                  public partial {|RH8105:int|} Convert<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  public partial {|RH8105:int|} Parse<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <include file='docs.xml' path='doc/members/member[@name="Full"]/*'/>
                                  public partial int Parse<T>(int value) => 0;
                              }
                              """;

        const string documentation = """
                                     <doc>
                                         <members>
                                             <member name="Full">
                                                 <summary>From the file</summary>
                                                 <typeparam name="T">Element</typeparam>
                                                 <param name="value">Value</param>
                                                 <returns>Result</returns>
                                             </member>
                                             <member name="Summary">
                                                 <summary>From the file</summary>
                                             </member>
                                         </members>
                                     </doc>
                                     """;

        await VerifyRule(diagnosticId, source, documentation: documentation);
    }

    /// <summary>
    /// Verifies the specification example: the defining part is judged by its own documentation when the implementing
    /// part lies in a file with an auto-generated comment
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("RH8101-001")]
    public async Task VerifySpecificationExampleGeneratedFileWithImplementingPartDoesNotChangeTheDefiningPart(string diagnosticId)
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <param name="value">Value</param>
                                  public partial void Run(int value);

                                  /// <summary>
                                  /// Stops
                                  /// </summary>
                                  public partial void Stop(int {|RH8101:value|});
                              }
                              """;

        const string otherSource = """
                                   // <auto-generated/>
                                   public partial class C
                                   {
                                       /// <remarks>
                                       /// Generated
                                       /// </remarks>
                                       public partial void Run(int value)
                                       {
                                       }

                                       /// <summary>
                                       /// Stops
                                       /// </summary>
                                       /// <param name="value">Value</param>
                                       public partial void Stop(int value)
                                       {
                                       }
                                   }
                                   """;

        await VerifyRule(diagnosticId, source, otherSource: ("/0/Test1.cs", otherSource));
    }

    /// <summary>
    /// Verifies the specification example: neither part is reported when either part carries the attribute for
    /// generated code
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("RH8101-001")]
    public async Task VerifySpecificationExamplePartialMemberWithGeneratedCodeAttributeIsNotReported(string diagnosticId)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  public partial void Run(int value);

                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  [GeneratedCode("Generator", "1.0")]
                                  public partial void Run(int value)
                                  {
                                  }

                                  /// <summary>
                                  /// Stops
                                  /// </summary>
                                  [GeneratedCode("Generator", "1.0")]
                                  public partial void Stop(int value);

                                  /// <summary>
                                  /// Stops
                                  /// </summary>
                                  public partial void Stop(int value)
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the specification example: each non-private part that a rule can report needs a summary or inheritdoc
    /// element of its own
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8017")]
    [DataRow("RH8020")]
    [DataRow("RH8022")]
    [DataRow("RH8024")]
    [DataRow("RH8028")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-DOC-001")]
    [Requirement("SHARED-DOC-005")]
    [Requirement("RH8017-001")]
    [Requirement("RH8020-001")]
    [Requirement("RH8022-001")]
    [Requirement("RH8024-001")]
    [Requirement("RH8028-001")]
    public async Task VerifySpecificationExampleNonPrivatePartsNeedTheirOwnSummary(string diagnosticId)
    {
        await VerifyRule(diagnosticId, NonPrivatePartsExample);
    }

    /// <summary>
    /// Verifies the specification example: each private part that a rule can report needs a summary or inheritdoc
    /// element of its own
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8018")]
    [DataRow("RH8021")]
    [DataRow("RH8023")]
    [DataRow("RH8025")]
    [DataRow("RH8029")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("SHARED-DOC-001")]
    [Requirement("SHARED-DOC-005")]
    [Requirement("RH8018-001")]
    [Requirement("RH8021-001")]
    [Requirement("RH8023-001")]
    [Requirement("RH8025-001")]
    [Requirement("RH8029-001")]
    public async Task VerifySpecificationExamplePrivatePartsNeedTheirOwnSummary(string diagnosticId)
    {
        const string source = """
                              using System;

                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C
                              {
                                  /// <summary>
                                  /// Creates
                                  /// </summary>
                                  private partial C(int size);

                                  /// <remarks>
                                  /// Remarks
                                  /// </remarks>
                                  private partial {|RH8018:C|}(int size)
                                  {
                                  }

                                  /// <remarks>
                                  /// Remarks
                                  /// </remarks>
                                  partial void {|RH8021:Run|}();

                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  partial void Run()
                                  {
                                  }

                                  /// <remarks>
                                  /// Remarks
                                  /// </remarks>
                                  private partial int {|RH8023:Count|} { get; }

                                  /// <summary>
                                  /// Count
                                  /// </summary>
                                  private partial int Count => 0;

                                  /// <remarks>
                                  /// Remarks
                                  /// </remarks>
                                  private partial int {|RH8025:this|}[int index] { get; }

                                  /// <summary>
                                  /// Item
                                  /// </summary>
                                  private partial int this[int index] => 0;

                                  /// <remarks>
                                  /// Remarks
                                  /// </remarks>
                                  private partial event Action {|RH8029:Changed|};

                                  /// <summary>
                                  /// Raised after a change
                                  /// </summary>
                                  private partial event Action Changed
                                  {
                                      add
                                      {
                                      }
                                      remove
                                      {
                                      }
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the specification example: a summary that an included file brings in counts for the part that includes
    /// it and not for the other part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8020")]
    [DataRow("RH8022")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("SHARED-DOC-007")]
    [Requirement("RH8020-001")]
    [Requirement("RH8022-001")]
    public async Task VerifySpecificationExampleIncludedSummaryCountsForItsOwnPart(string diagnosticId)
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C
                              {
                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  public partial void Run();

                                  /// <remarks>
                                  /// Remarks
                                  /// </remarks>
                                  public partial void {|RH8020:Run|}()
                                  {
                                  }

                                  /// <include file='docs.xml' path='doc/members/member[@name="Remarks"]/*'/>
                                  public partial int {|RH8022:Count|} { get; }

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  public partial int Count => 0;
                              }
                              """;

        const string documentation = """
                                     <doc>
                                         <members>
                                             <member name="Summary">
                                                 <summary>From the file</summary>
                                             </member>
                                             <member name="Remarks">
                                                 <remarks>From the file</remarks>
                                             </member>
                                         </members>
                                     </doc>
                                     """;

        await VerifyRule(diagnosticId, source, documentation: documentation);
    }

    /// <summary>
    /// Verifies the specification example: the implementing part of a constructor, both parts of an indexer, and parts
    /// that name a parameter differently are judged by their own param elements
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("RH8101-001")]
    public async Task VerifySpecificationExampleParametersOfConstructorIndexerAndRenamedParametersAreJudgedPartByPart(string diagnosticId)
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C
                              {
                                  /// <summary>
                                  /// Creates
                                  /// </summary>
                                  public partial C(int size);

                                  /// <summary>
                                  /// Creates
                                  /// </summary>
                                  /// <param name="size">Size</param>
                                  public partial C(int size)
                                  {
                                  }

                                  /// <summary>
                                  /// Creates
                                  /// </summary>
                                  /// <param name="name">Name</param>
                                  public partial C(string name);

                                  /// <summary>
                                  /// Creates
                                  /// </summary>
                                  public partial C(string {|RH8101:name|})
                                  {
                                  }

                                  /// <summary>
                                  /// Item
                                  /// </summary>
                                  /// <param name="index">Index</param>
                                  public partial int this[int index] { get; }

                                  /// <summary>
                                  /// Item
                                  /// </summary>
                                  public partial int this[int {|RH8101:index|}] => 0;

                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <param name="a">A</param>
                                  public partial void Run(int a);

                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <param name="b">B</param>
                                  public partial void Run(int b)
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies a member that inherits nothing satisfies every rule that judges the parts when both parts carry the
    /// full description
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [DataRow("RH8105")]
    [DataRow("RH8108")]
    [DataRow("RH8020")]
    [DataRow("RH8203")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("RH8101-001")]
    [Requirement("RH8105-001")]
    [Requirement("RH8108-001")]
    [Requirement("RH8020-001")]
    public async Task VerifyCompleteCommentOnBothPartsSatisfiesEveryRule(string diagnosticId)
    {
        const string source = """
                              public partial class C
                              {
                                  /// <summary>Converts</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int Convert<T>(int value);

                                  /// <summary>Converts</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int Convert<T>(int value) => 0;
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the combinations of a complete comment, a summary, an inheritdoc element, and no comment on the two
    /// parts that the specification example does not show: only a part with a summary alone is reported
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [DataRow("RH8105")]
    [DataRow("RH8108")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("SHARED-DOC-011")]
    [Requirement("RH8101-001")]
    [Requirement("RH8105-001")]
    [Requirement("RH8108-001")]
    public async Task VerifyRemainingCombinationsOfElementsOnMethodParts(string diagnosticId)
    {
        const string source = """
                              /// <summary>Contract</summary>
                              public interface I
                              {
                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  int CompleteAndInheritdoc<T>(int value);

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  int InheritdocAndComplete<T>(int value);

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  int BothInheritdoc<T>(int value);

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  int InheritdocAndNoComment<T>(int value);
                              }

                              /// <summary>Service</summary>
                              public partial class C : I
                              {
                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int BothComplete<T>(int value);

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int BothComplete<T>(int value) => 0;

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int CompleteAndInheritdoc<T>(int value);

                                  /// <inheritdoc/>
                                  public partial int CompleteAndInheritdoc<T>(int value) => 0;

                                  /// <inheritdoc/>
                                  public partial int InheritdocAndComplete<T>(int value);

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int InheritdocAndComplete<T>(int value) => 0;

                                  /// <inheritdoc/>
                                  public partial int BothInheritdoc<T>(int value);

                                  /// <inheritdoc/>
                                  public partial int BothInheritdoc<T>(int value) => 0;

                                  /// <summary>Runs</summary>
                                  public partial {|RH8105:int|} SummaryAndNoComment<{|RH8108:T|}>(int {|RH8101:value|});

                                  public partial int SummaryAndNoComment<T>(int value) => 0;

                                  /// <inheritdoc/>
                                  public partial int InheritdocAndNoComment<T>(int value);

                                  public partial int InheritdocAndNoComment<T>(int value) => 0;

                                  public partial int NoCommentAndSummary<T>(int value);

                                  /// <summary>Runs</summary>
                                  public partial {|RH8105:int|} NoCommentAndSummary<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  public partial int NoCommentAndComplete<T>(int value);

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int NoCommentAndComplete<T>(int value) => 0;
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the combinations of a summary, an inheritdoc element, remarks, and no comment on the two parts that the
    /// specification example does not show: each part without a summary or inheritdoc element is reported
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8020")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("SHARED-DOC-005")]
    [Requirement("RH8020-001")]
    public async Task VerifyRemainingCombinationsOfSummaryOnMethodParts(string diagnosticId)
    {
        const string source = """
                              /// <summary>Contract</summary>
                              public interface I
                              {
                                  /// <summary>Runs</summary>
                                  void SummaryAndInheritdoc();

                                  /// <summary>Runs</summary>
                                  void InheritdocAndSummary();

                                  /// <summary>Runs</summary>
                                  void InheritdocAndRemarks();

                                  /// <summary>Runs</summary>
                                  void InheritdocAndNoComment();
                              }

                              /// <summary>Service</summary>
                              public partial class C : I
                              {
                                  /// <summary>Runs</summary>
                                  public partial void BothSummary();

                                  /// <summary>Runs</summary>
                                  public partial void BothSummary()
                                  {
                                  }

                                  /// <summary>Runs</summary>
                                  public partial void SummaryAndInheritdoc();

                                  /// <inheritdoc/>
                                  public partial void SummaryAndInheritdoc()
                                  {
                                  }

                                  /// <inheritdoc/>
                                  public partial void InheritdocAndSummary();

                                  /// <summary>Runs</summary>
                                  public partial void InheritdocAndSummary()
                                  {
                                  }

                                  /// <inheritdoc/>
                                  public partial void InheritdocAndRemarks();

                                  /// <remarks>Remarks</remarks>
                                  public partial void {|RH8020:InheritdocAndRemarks|}()
                                  {
                                  }

                                  /// <summary>Runs</summary>
                                  public partial void SummaryAndNoComment();

                                  public partial void {|RH8020:SummaryAndNoComment|}()
                                  {
                                  }

                                  /// <inheritdoc/>
                                  public partial void InheritdocAndNoComment();

                                  public partial void {|RH8020:InheritdocAndNoComment|}()
                                  {
                                  }

                                  /// <remarks>Remarks</remarks>
                                  public partial void {|RH8020:RemarksAndNoComment|}();

                                  public partial void {|RH8020:RemarksAndNoComment|}()
                                  {
                                  }

                                  public partial void {|RH8020:NoCommentAndRemarks|}();

                                  /// <remarks>Remarks</remarks>
                                  public partial void {|RH8020:NoCommentAndRemarks|}()
                                  {
                                  }

                                  public partial void {|RH8020:NoCommentOnBothParts|}();

                                  public partial void {|RH8020:NoCommentOnBothParts|}()
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies a defining part of an indexer with only a summary is reported next to a complete or inheriting
    /// implementing part, and an inheriting defining part is not reported next to one with only a summary
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("RH8101-001")]
    public async Task VerifyIndexerPartsAreJudgedByTheirOwnParameterDocumentation(string diagnosticId)
    {
        const string source = """
                              /// <summary>Contract</summary>
                              public interface I
                              {
                                  /// <summary>Item</summary>
                                  /// <param name="key">Key</param>
                                  int this[string key] { get; }

                                  /// <summary>Item</summary>
                                  /// <param name="key">Key</param>
                                  int this[long key] { get; }
                              }

                              /// <summary>Service</summary>
                              public partial class C : I
                              {
                                  /// <summary>Item</summary>
                                  public partial int this[int {|RH8101:key|}] { get; }

                                  /// <summary>Item</summary>
                                  /// <param name="key">Key</param>
                                  public partial int this[int key] => 0;

                                  /// <summary>Item</summary>
                                  public partial int this[string {|RH8101:key|}] { get; }

                                  /// <inheritdoc/>
                                  public partial int this[string key] => 0;

                                  /// <inheritdoc/>
                                  public partial int this[long key] { get; }

                                  /// <summary>Item</summary>
                                  public partial int this[long {|RH8101:key|}] => 0;
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies an inheritdoc element from an included file exempts the part that includes it and not the other part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [DataRow("RH8105")]
    [DataRow("RH8108")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("SHARED-DOC-011")]
    [Requirement("RH8101-001")]
    [Requirement("RH8105-001")]
    [Requirement("RH8108-001")]
    public async Task VerifyIncludedInheritdocCountsForItsOwnPart(string diagnosticId)
    {
        const string source = """
                              /// <summary>Contract</summary>
                              public interface I
                              {
                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  int InheritdocAndSummary<T>(int value);

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  int SummaryAndInheritdoc<T>(int value);
                              }

                              /// <summary>Service</summary>
                              public partial class C : I
                              {
                                  /// <include file='docs.xml' path='doc/members/member[@name="Inheritdoc"]/*'/>
                                  public partial int InheritdocAndSummary<T>(int value);

                                  /// <summary>Runs</summary>
                                  public partial {|RH8105:int|} InheritdocAndSummary<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /// <summary>Runs</summary>
                                  public partial {|RH8105:int|} SummaryAndInheritdoc<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <include file='docs.xml' path='doc/members/member[@name="Inheritdoc"]/*'/>
                                  public partial int SummaryAndInheritdoc<T>(int value) => 0;

                                  /// <summary>Runs</summary>
                                  public partial {|RH8105:int|} SummaryAndComplete<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <include file='docs.xml' path='doc/members/member[@name="Full"]/*'/>
                                  public partial int SummaryAndComplete<T>(int value) => 0;
                              }
                              """;

        const string documentation = """
                                     <doc>
                                         <members>
                                             <member name="Full">
                                                 <summary>From the file</summary>
                                                 <typeparam name="T">Element</typeparam>
                                                 <param name="value">Value</param>
                                                 <returns>Result</returns>
                                             </member>
                                             <member name="Summary">
                                                 <summary>From the file</summary>
                                             </member>
                                             <member name="Inheritdoc">
                                                 <inheritdoc/>
                                             </member>
                                         </members>
                                     </doc>
                                     """;

        await VerifyRule(diagnosticId, source, documentation: documentation);
    }

    /// <summary>
    /// Verifies an included inheritdoc element on a method part, and an included summary on the part of an indexer or
    /// event, documents that part and not the other one
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8020")]
    [DataRow("RH8024")]
    [DataRow("RH8028")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("SHARED-DOC-007")]
    [Requirement("RH8020-001")]
    [Requirement("RH8024-001")]
    [Requirement("RH8028-001")]
    public async Task VerifyIncludedSummaryOrInheritdocCountsForItsOwnPartOfEachMemberKind(string diagnosticId)
    {
        const string source = """
                              using System;

                              /// <summary>Contract</summary>
                              public interface I
                              {
                                  /// <summary>Runs</summary>
                                  void InheritdocAndRemarks();

                                  /// <summary>Runs</summary>
                                  void RemarksAndInheritdoc();
                              }

                              /// <summary>Service</summary>
                              public partial class C : I
                              {
                                  /// <include file='docs.xml' path='doc/members/member[@name="Inheritdoc"]/*'/>
                                  public partial void InheritdocAndRemarks();

                                  /// <remarks>Remarks</remarks>
                                  public partial void {|RH8020:InheritdocAndRemarks|}()
                                  {
                                  }

                                  /// <remarks>Remarks</remarks>
                                  public partial void {|RH8020:RemarksAndInheritdoc|}();

                                  /// <include file='docs.xml' path='doc/members/member[@name="Inheritdoc"]/*'/>
                                  public partial void RemarksAndInheritdoc()
                                  {
                                  }

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  public partial int this[int key] { get; }

                                  /// <remarks>Remarks</remarks>
                                  public partial int {|RH8024:this|}[int key] => 0;

                                  /// <remarks>Remarks</remarks>
                                  public partial int {|RH8024:this|}[string key] { get; }

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  public partial int this[string key] => 0;

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  public partial event Action Changed;

                                  /// <remarks>Remarks</remarks>
                                  public partial event Action {|RH8028:Changed|}
                                  {
                                      add
                                      {
                                      }
                                      remove
                                      {
                                      }
                                  }

                                  /// <remarks>Remarks</remarks>
                                  public partial event Action {|RH8028:Closed|};

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  public partial event Action Closed
                                  {
                                      add
                                      {
                                      }
                                      remove
                                      {
                                      }
                                  }
                              }
                              """;

        const string documentation = """
                                     <doc>
                                         <members>
                                             <member name="Full">
                                                 <summary>From the file</summary>
                                                 <typeparam name="T">Element</typeparam>
                                                 <param name="value">Value</param>
                                                 <returns>Result</returns>
                                             </member>
                                             <member name="Summary">
                                                 <summary>From the file</summary>
                                             </member>
                                             <member name="Inheritdoc">
                                                 <inheritdoc/>
                                             </member>
                                         </members>
                                     </doc>
                                     """;

        await VerifyRule(diagnosticId, source, documentation: documentation);
    }

    /// <summary>
    /// Verifies the elements in a later documentation comment of a part count for that part and not for the other one
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [DataRow("RH8105")]
    [DataRow("RH8108")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("SHARED-DOC-011")]
    [Requirement("SHARED-DOC-012")]
    [Requirement("RH8101-001")]
    [Requirement("RH8105-001")]
    [Requirement("RH8108-001")]
    public async Task VerifyElementsInLaterCommentCountForTheirOwnPart(string diagnosticId)
    {
        const string source = """
                              /// <summary>Contract</summary>
                              public interface I
                              {
                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  int InheritdocAndSummary<T>(int value);

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  int SummaryAndInheritdoc<T>(int value);
                              }

                              /// <summary>Service</summary>
                              public partial class C : I
                              {
                                  /// <summary>Runs</summary>

                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int CompleteAndSummary<T>(int value);

                                  /// <summary>Runs</summary>
                                  public partial {|RH8105:int|} CompleteAndSummary<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /// <summary>Runs</summary>
                                  public partial {|RH8105:int|} SummaryAndComplete<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <summary>Runs</summary>

                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int SummaryAndComplete<T>(int value) => 0;

                                  /// <summary>Runs</summary>

                                  /// <inheritdoc/>
                                  public partial int InheritdocAndSummary<T>(int value);

                                  /// <summary>Runs</summary>
                                  public partial {|RH8105:int|} InheritdocAndSummary<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /// <summary>Runs</summary>
                                  public partial {|RH8105:int|} SummaryAndInheritdoc<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <summary>Runs</summary>

                                  /// <inheritdoc/>
                                  public partial int SummaryAndInheritdoc<T>(int value) => 0;
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies a summary or inheritdoc element in a later documentation comment of a part documents that part and not
    /// the other one
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8020")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("SHARED-DOC-006")]
    [Requirement("RH8020-001")]
    public async Task VerifySummaryInLaterCommentCountsForItsOwnPart(string diagnosticId)
    {
        const string source = """
                              /// <summary>Contract</summary>
                              public interface I
                              {
                                  /// <summary>Runs</summary>
                                  void InheritdocAndRemarks();

                                  /// <summary>Runs</summary>
                                  void RemarksAndInheritdoc();
                              }

                              /// <summary>Service</summary>
                              public partial class C : I
                              {
                                  /// <remarks>Remarks</remarks>

                                  /// <summary>Runs</summary>
                                  public partial void SummaryAndRemarks();

                                  /// <remarks>Remarks</remarks>
                                  public partial void {|RH8020:SummaryAndRemarks|}()
                                  {
                                  }

                                  /// <remarks>Remarks</remarks>
                                  public partial void {|RH8020:RemarksAndSummary|}();

                                  /// <remarks>Remarks</remarks>

                                  /// <summary>Runs</summary>
                                  public partial void RemarksAndSummary()
                                  {
                                  }

                                  /// <remarks>Remarks</remarks>

                                  /// <inheritdoc/>
                                  public partial void InheritdocAndRemarks();

                                  /// <remarks>Remarks</remarks>
                                  public partial void {|RH8020:InheritdocAndRemarks|}()
                                  {
                                  }

                                  /// <remarks>Remarks</remarks>
                                  public partial void {|RH8020:RemarksAndInheritdoc|}();

                                  /// <remarks>Remarks</remarks>

                                  /// <inheritdoc/>
                                  public partial void RemarksAndInheritdoc()
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies a part is judged by its own documentation when that is a delimited comment, and when an ordinary
    /// comment and an attribute list stand behind it
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [DataRow("RH8105")]
    [DataRow("RH8108")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("RH8101-001")]
    [Requirement("RH8105-001")]
    [Requirement("RH8108-001")]
    public async Task VerifyDelimitedCommentAndAttributedPartsAreJudgedByTheirOwnElements(string diagnosticId)
    {
        const string source = """
                              using System;

                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /** <summary>Runs</summary>
                                      <typeparam name="T">Element</typeparam>
                                      <param name="value">Value</param>
                                      <returns>Result</returns> */
                                  public partial int BlockCompleteAndSummary<T>(int value);

                                  /// <summary>Runs</summary>
                                  public partial {|RH8105:int|} BlockCompleteAndSummary<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /** <summary>Runs</summary> */
                                  public partial {|RH8105:int|} BlockSummaryAndComplete<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int BlockSummaryAndComplete<T>(int value) => 0;

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  // Note
                                  [Obsolete("Old")]
                                  public partial int AttributeOnCompleteAndSummary<T>(int value);

                                  /// <summary>Runs</summary>
                                  public partial {|RH8105:int|} AttributeOnCompleteAndSummary<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /// <summary>Runs</summary>
                                  // Note
                                  [Obsolete("Old")]
                                  public partial {|RH8105:int|} AttributeOnSummaryAndComplete<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int AttributeOnSummaryAndComplete<T>(int value) => 0;
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies a part is judged by its own documentation when a preprocessor directive stands between the
    /// documentation and the part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [DataRow("RH8105")]
    [DataRow("RH8108")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("RH8101-001")]
    [Requirement("RH8105-001")]
    [Requirement("RH8108-001")]
    public async Task VerifyDirectiveBehindDocumentationDoesNotChangeWhichPartIsReported(string diagnosticId)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                              #pragma warning disable CS1591
                                  public partial int CompleteAndSummary<T>(int value);

                                  /// <summary>Runs</summary>
                                  public partial {|RH8105:int|} CompleteAndSummary<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /// <summary>Runs</summary>
                              #pragma warning disable CS1591
                                  public partial {|RH8105:int|} SummaryAndComplete<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int SummaryAndComplete<T>(int value) => 0;
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the order in which the two parts stand in the file does not change which part is reported
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [DataRow("RH8105")]
    [DataRow("RH8108")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("RH8101-001")]
    [Requirement("RH8105-001")]
    [Requirement("RH8108-001")]
    public async Task VerifyImplementingPartInFrontOfDefiningPartIsJudgedTheSameWay(string diagnosticId)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int SummaryAndComplete<T>(int value) => 0;

                                  /// <summary>Runs</summary>
                                  public partial {|RH8105:int|} SummaryAndComplete<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <summary>Runs</summary>
                                  public partial {|RH8105:int|} CompleteAndSummary<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int CompleteAndSummary<T>(int value);
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the names in the documentation of a part have to match the names that this part declares, not those of
    /// the other part, and a verbatim identifier is matched by its value
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [DataRow("RH8108")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("SHARED-DOC-012")]
    [Requirement("RH8101-001")]
    [Requirement("RH8108-001")]
    public async Task VerifyNamesOfElementsAreMatchedAgainstTheNamesOfTheirOwnPart(string diagnosticId)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <summary>Runs</summary>
                                  /// <param name="b">Value</param>
                                  public partial void Swap(int {|RH8101:a|});

                                  /// <summary>Runs</summary>
                                  /// <param name="a">Value</param>
                                  public partial void Swap(int {|RH8101:b|})
                                  {
                                  }

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="TItem">Element</typeparam>
                                  public partial void Map<{|RH8108:T|}>();

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  public partial void Map<{|RH8108:TItem|}>()
                                  {
                                  }

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  public partial void Fill<T>();

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="TItem">Element</typeparam>
                                  public partial void Fill<TItem>()
                                  {
                                  }

                                  /// <summary>Runs</summary>
                                  /// <param name="class">Value</param>
                                  public partial void Verbatim(int @class);

                                  /// <summary>Runs</summary>
                                  public partial void Verbatim(int {|RH8101:@class|})
                                  {
                                  }

                                  /// <summary>Runs</summary>
                                  public partial void VerbatimReversed(int {|RH8101:@class|});

                                  /// <summary>Runs</summary>
                                  /// <param name="class">Value</param>
                                  public partial void VerbatimReversed(int @class)
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies a partial method without an implementing part is reported when its own documentation lacks an element
    /// and is not reported when it is complete
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8021")]
    [DataRow("RH8101")]
    [DataRow("RH8108")]
    [Requirement("RH8021-001")]
    [Requirement("RH8101-001")]
    [Requirement("RH8108-001")]
    public async Task VerifyDefiningPartWithoutImplementingPartIsJudgedByItsDocumentation(string diagnosticId)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  partial void Complete<T>(int value);

                                  /// <summary>Runs</summary>
                                  partial void Summary<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <remarks>Remarks</remarks>
                                  partial void {|RH8021:Remarks|}<{|RH8108:T|}>(int {|RH8101:value|});
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the parts in two files that are not generated are each judged by their own documentation
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("RH8101-001")]
    public async Task VerifyPartsInTwoHandWrittenFilesAreBothJudged(string diagnosticId)
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <param name="value">Value</param>
                                  public partial void Run(int value);

                                  /// <summary>
                                  /// Stops
                                  /// </summary>
                                  public partial void Stop(int {|RH8101:value|});
                              }
                              """;

        const string otherSource = """
                                   /// <summary>
                                   /// Service
                                   /// </summary>
                                   public partial class C
                                   {
                                       /// <remarks>
                                       /// Remarks
                                       /// </remarks>
                                       public partial void Run(int {|RH8101:value|})
                                       {
                                       }

                                       /// <summary>
                                       /// Stops
                                       /// </summary>
                                       /// <param name="value">Value</param>
                                       public partial void Stop(int value)
                                       {
                                       }
                                   }
                                   """;

        await VerifyRule(diagnosticId, source, otherSource: ("/0/Test1.cs", otherSource));
    }

    /// <summary>
    /// Verifies the defining part is judged by its own documentation when the implementing part lies in a file that
    /// only its name marks as generated
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("RH8101-001")]
    public async Task VerifyFileNamedAsGeneratedWithImplementingPartDoesNotChangeTheDefiningPart(string diagnosticId)
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <param name="value">Value</param>
                                  public partial void Run(int value);

                                  /// <summary>
                                  /// Stops
                                  /// </summary>
                                  public partial void Stop(int {|RH8101:value|});
                              }
                              """;

        const string otherSource = """
                                   /// <summary>
                                   /// Service
                                   /// </summary>
                                   public partial class C
                                   {
                                       /// <remarks>
                                       /// Generated
                                       /// </remarks>
                                       public partial void Run(int value)
                                       {
                                       }

                                       /// <summary>
                                       /// Stops
                                       /// </summary>
                                       /// <param name="value">Value</param>
                                       public partial void Stop(int value)
                                       {
                                       }
                                   }
                                   """;

        await VerifyRule(diagnosticId, source, otherSource: ("C.g.cs", otherSource));
    }

    /// <summary>
    /// Verifies the implementing part is judged by its own documentation when the defining part lies in a file with an
    /// auto-generated comment
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("RH8101-001")]
    public async Task VerifyGeneratedFileWithDefiningPartDoesNotChangeTheImplementingPart(string diagnosticId)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <summary>Runs</summary>
                                  public partial void Run(int {|RH8101:value|})
                                  {
                                  }

                                  /// <summary>Stops</summary>
                                  /// <param name="value">Value</param>
                                  public partial void Stop(int value)
                                  {
                                  }
                              }
                              """;

        const string otherSource = """
                                   // <auto-generated/>
                                   public partial class C
                                   {
                                       /// <summary>Runs</summary>
                                       /// <param name="value">Value</param>
                                       public partial void Run(int value);

                                       /// <summary>Stops</summary>
                                       public partial void Stop(int value);
                                   }
                                   """;

        await VerifyRule(diagnosticId, source, otherSource: ("/0/Test1.cs", otherSource));
    }

    /// <summary>
    /// Verifies no part without a summary is reported when either part carries the attribute for generated code
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8020")]
    [DataRow("RH8022")]
    [Requirement("SHARED-DOC-020")]
    [Requirement("RH8020-001")]
    [Requirement("RH8022-001")]
    public async Task VerifyPartWithoutSummaryOfMemberWithGeneratedCodeAttributeIsNotReported(string diagnosticId)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <remarks>Remarks</remarks>
                                  public partial void Run();

                                  /// <remarks>Remarks</remarks>
                                  [GeneratedCode("Generator", "1.0")]
                                  public partial void Run()
                                  {
                                  }

                                  /// <remarks>Remarks</remarks>
                                  [GeneratedCode("Generator", "1.0")]
                                  public partial int Count { get; }

                                  /// <remarks>Remarks</remarks>
                                  public partial int Count => 0;
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the parts of a partial type, unlike those of a partial member, share the summary and the typeparam
    /// elements that one of them carries
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8001")]
    [DataRow("RH8108")]
    public async Task VerifyPartsOfPartialTypeShareTheirDocumentation(string diagnosticId)
    {
        const string source = """
                              /// <summary>Service</summary>
                              /// <typeparam name="T">Element</typeparam>
                              public partial class C<T>
                              {
                              }

                              /// <remarks>Remarks</remarks>
                              public partial class C<T>
                              {
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the specification example of an ordinary comment between two documentation comments
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifySpecificationExampleOrdinaryCommentBetweenDocumentationCommentsIsJudgedAsInOnePart(string diagnosticId)
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <param name="value">Value</param>
                                  // Note
                                  /// <remarks>
                                  /// Remarks
                                  /// </remarks>
                                  public void Run(int {|RH8101:value|})
                                  {
                                  }

                                  /// <summary>
                                  /// Starts
                                  /// </summary>
                                  /// <param name="value">Value</param>
                                  // Note
                                  /// <remarks>
                                  /// Remarks
                                  /// </remarks>
                                  public partial void Start(int {|RH8101:value|});

                                  /// <summary>
                                  /// Starts
                                  /// </summary>
                                  /// <param name="value">Value</param>
                                  // Note
                                  /// <remarks>
                                  /// Remarks
                                  /// </remarks>
                                  public partial void Start(int {|RH8101:value|})
                                  {
                                  }

                                  /// <summary>
                                  /// Closes
                                  /// </summary>
                                  // Note
                                  /// <param name="value">Value</param>
                                  public void Close(int value)
                                  {
                                  }

                                  /// <summary>
                                  /// Stops
                                  /// </summary>
                                  // Note
                                  /// <param name="value">Value</param>
                                  public partial void Stop(int value);

                                  /// <summary>
                                  /// Stops
                                  /// </summary>
                                  // Note
                                  /// <param name="value">Value</param>
                                  public partial void Stop(int value)
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies content that an include element brings in does not count for a part when an ordinary comment, a
    /// directive, or disabled text separates it from a later documentation comment, as for a declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="separator">What stands between the documentation comments</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(ElementRulesAndSeparators))]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyIncludedContentInFrontOfSeparatorDoesNotCountForEitherPart(string diagnosticId, string separator)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <include file='docs.xml' path='doc/members/member[@name="Full"]/*'/>
                                  // Separator
                                  /// <remarks>Remarks</remarks>
                                  public {|RH8105:int|} {|RH8020:Elements|}<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /// <include file='docs.xml' path='doc/members/member[@name="Full"]/*'/>
                                  // Separator
                                  /// <remarks>Remarks</remarks>
                                  public partial {|RH8105:int|} {|RH8020:ElementsAndComplete|}<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int ElementsAndComplete<T>(int value) => 0;

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int CompleteAndElements<T>(int value);

                                  /// <include file='docs.xml' path='doc/members/member[@name="Full"]/*'/>
                                  // Separator
                                  /// <remarks>Remarks</remarks>
                                  public partial {|RH8105:int|} {|RH8020:CompleteAndElements|}<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /// <include file='docs.xml' path='doc/members/member[@name="Inheritdoc"]/*'/>
                                  // Separator
                                  /// <remarks>Remarks</remarks>
                                  public {|RH8105:int|} {|RH8020:Inheritdoc|}<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /// <include file='docs.xml' path='doc/members/member[@name="Inheritdoc"]/*'/>
                                  // Separator
                                  /// <remarks>Remarks</remarks>
                                  public partial {|RH8105:int|} {|RH8020:InheritdocAndComplete|}<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int InheritdocAndComplete<T>(int value) => 0;

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int CompleteAndInheritdoc<T>(int value);

                                  /// <include file='docs.xml' path='doc/members/member[@name="Inheritdoc"]/*'/>
                                  // Separator
                                  /// <remarks>Remarks</remarks>
                                  public partial {|RH8105:int|} {|RH8020:CompleteAndInheritdoc|}<{|RH8108:T|}>(int {|RH8101:value|}) => 0;
                              }
                              """;

        await VerifyRule(diagnosticId,
                         source.Replace(SeparatorPlaceholder, separator, StringComparison.Ordinal),
                         documentation: SeparatorDocumentation);
    }

    /// <summary>
    /// Verifies the elements of a part do not count in a comment that an ordinary comment separates from a later
    /// documentation comment, as for a declaration in one part: neither in the first comment nor between two separators
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [DataRow("RH8105")]
    [DataRow("RH8108")]
    [DataRow("RH8020")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyElementsInFrontOfSeparatorDoNotCountForEitherPart(string diagnosticId)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public {|RH8105:int|} Direct<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public partial {|RH8105:int|} DirectAndComplete<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int DirectAndComplete<T>(int value) => 0;

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int CompleteAndDirect<T>(int value);

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public partial {|RH8105:int|} CompleteAndDirect<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /// <remarks>Remarks</remarks>
                                  // Note
                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public {|RH8105:int|} {|RH8020:Between|}<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /// <remarks>Remarks</remarks>
                                  // Note
                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public partial {|RH8105:int|} {|RH8020:BetweenAndComplete|}<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int BetweenAndComplete<T>(int value) => 0;

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int CompleteAndBetween<T>(int value);

                                  /// <remarks>Remarks</remarks>
                                  // Note
                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public partial {|RH8105:int|} {|RH8020:CompleteAndBetween|}<{|RH8108:T|}>(int {|RH8101:value|}) => 0;
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the elements in front of an ordinary comment that a later documentation comment follows do not count
    /// when they stand in the second of two comments, and when another ordinary comment stands behind the last
    /// documentation comment
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [DataRow("RH8105")]
    [DataRow("RH8108")]
    [DataRow("RH8020")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyFurtherCommentOrSeparatorDoesNotMakeElementsInFrontOfSeparatorCount(string diagnosticId)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <remarks>Remarks</remarks>

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public {|RH8105:int|} {|RH8020:Later|}<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /// <remarks>Remarks</remarks>

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public partial {|RH8105:int|} {|RH8020:LaterAndComplete|}<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int LaterAndComplete<T>(int value) => 0;

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int CompleteAndLater<T>(int value);

                                  /// <remarks>Remarks</remarks>

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public partial {|RH8105:int|} {|RH8020:CompleteAndLater|}<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /// <include file='docs.xml' path='doc/members/member[@name="Full"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  // Note
                                  public {|RH8105:int|} {|RH8020:Enclosed|}<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /// <include file='docs.xml' path='doc/members/member[@name="Full"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  // Note
                                  public partial {|RH8105:int|} {|RH8020:EnclosedAndComplete|}<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int EnclosedAndComplete<T>(int value) => 0;

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int CompleteAndEnclosed<T>(int value);

                                  /// <include file='docs.xml' path='doc/members/member[@name="Full"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  // Note
                                  public partial {|RH8105:int|} {|RH8020:CompleteAndEnclosed|}<{|RH8108:T|}>(int {|RH8101:value|}) => 0;
                              }
                              """;

        await VerifyRule(diagnosticId, source, documentation: SeparatorDocumentation);
    }

    /// <summary>
    /// Verifies documentation behind an ordinary comment, a directive, or disabled text counts for its own part and not
    /// for the other one, direct and from an include element
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="separator">What stands between the documentation comments</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(ElementRulesAndSeparators))]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyDocumentationBehindSeparatorCountsForItsOwnPart(string diagnosticId, string separator)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <remarks>Remarks</remarks>
                                  // Separator
                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public int Direct<T>(int value) => 0;

                                  /// <remarks>Remarks</remarks>
                                  // Separator
                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int DirectAndRemarks<T>(int value);

                                  /// <remarks>Remarks</remarks>
                                  public partial {|RH8105:int|} {|RH8020:DirectAndRemarks|}<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /// <remarks>Remarks</remarks>
                                  public partial {|RH8105:int|} {|RH8020:RemarksAndDirect|}<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <remarks>Remarks</remarks>
                                  // Separator
                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int RemarksAndDirect<T>(int value) => 0;

                                  /// <remarks>Remarks</remarks>
                                  // Separator
                                  /// <include file='docs.xml' path='doc/members/member[@name="Full"]/*'/>
                                  public int Included<T>(int value) => 0;

                                  /// <remarks>Remarks</remarks>
                                  // Separator
                                  /// <include file='docs.xml' path='doc/members/member[@name="Full"]/*'/>
                                  public partial int IncludedAndRemarks<T>(int value);

                                  /// <remarks>Remarks</remarks>
                                  public partial {|RH8105:int|} {|RH8020:IncludedAndRemarks|}<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /// <remarks>Remarks</remarks>
                                  public partial {|RH8105:int|} {|RH8020:RemarksAndIncluded|}<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <remarks>Remarks</remarks>
                                  // Separator
                                  /// <include file='docs.xml' path='doc/members/member[@name="Full"]/*'/>
                                  public partial int RemarksAndIncluded<T>(int value) => 0;
                              }
                              """;

        await VerifyRule(diagnosticId,
                         source.Replace(SeparatorPlaceholder, separator, StringComparison.Ordinal),
                         documentation: SeparatorDocumentation);
    }

    /// <summary>
    /// Verifies documentation behind an ordinary comment, a directive, or disabled text counts for its own part when it
    /// stands in the second of two comments, and when another separator stands behind it
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="separator">What stands between the documentation comments</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(ElementRulesAndSeparators))]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyFurtherCommentOrSeparatorDoesNotMakeDocumentationBehindSeparatorIgnored(string diagnosticId, string separator)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <remarks>Remarks</remarks>
                                  // Separator
                                  /// <remarks>Remarks</remarks>

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public int Later<T>(int value) => 0;

                                  /// <remarks>Remarks</remarks>
                                  // Separator
                                  /// <remarks>Remarks</remarks>

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int LaterAndRemarks<T>(int value);

                                  /// <remarks>Remarks</remarks>
                                  public partial {|RH8105:int|} {|RH8020:LaterAndRemarks|}<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /// <remarks>Remarks</remarks>
                                  public partial {|RH8105:int|} {|RH8020:RemarksAndLater|}<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <remarks>Remarks</remarks>
                                  // Separator
                                  /// <remarks>Remarks</remarks>

                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  public partial int RemarksAndLater<T>(int value) => 0;

                                  /// <remarks>Remarks</remarks>
                                  // Separator
                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  // Separator
                                  public int Enclosed<T>(int value) => 0;

                                  /// <remarks>Remarks</remarks>
                                  // Separator
                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  // Separator
                                  public partial int EnclosedAndRemarks<T>(int value);

                                  /// <remarks>Remarks</remarks>
                                  public partial {|RH8105:int|} {|RH8020:EnclosedAndRemarks|}<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                  /// <remarks>Remarks</remarks>
                                  public partial {|RH8105:int|} {|RH8020:RemarksAndEnclosed|}<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <remarks>Remarks</remarks>
                                  // Separator
                                  /// <summary>Runs</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  /// <returns>Result</returns>
                                  // Separator
                                  public partial int RemarksAndEnclosed<T>(int value) => 0;
                              }
                              """;

        await VerifyRule(diagnosticId, source.Replace(SeparatorPlaceholder, separator, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies a summary that an include element brings in does not count for either part of a non-private
    /// constructor, method, or property when an ordinary comment separates it from a later documentation comment, as
    /// for a declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8017")]
    [DataRow("RH8020")]
    [DataRow("RH8022")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyIncludedSummaryInFrontOfSeparatorDoesNotCountForPartsOfNonPrivateConstructorsMethodsAndProperties(string diagnosticId)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public {|RH8017:C|}(int a)
                                  {
                                  }

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public partial C(string a);

                                  /// <summary>Summary</summary>
                                  public partial C(string a)
                                  {
                                  }

                                  /// <summary>Summary</summary>
                                  public partial C(bool a);

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public partial {|RH8017:C|}(bool a)
                                  {
                                  }

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public void {|RH8020:ShownOne|}()
                                  {
                                  }

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public partial void {|RH8020:ShownA|}();

                                  /// <summary>Summary</summary>
                                  public partial void ShownA()
                                  {
                                  }

                                  /// <summary>Summary</summary>
                                  public partial void ShownB();

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public partial void {|RH8020:ShownB|}()
                                  {
                                  }

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public int {|RH8022:ShownPropertyOne|} => 0;

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public partial int {|RH8022:ShownPropertyA|} { get; }

                                  /// <summary>Summary</summary>
                                  public partial int ShownPropertyA => 0;

                                  /// <summary>Summary</summary>
                                  public partial int ShownPropertyB { get; }

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public partial int {|RH8022:ShownPropertyB|} => 0;
                              }
                              """;

        await VerifyRule(diagnosticId, source, documentation: SeparatorDocumentation);
    }

    /// <summary>
    /// Verifies a summary that an include element brings in does not count for either part of a non-private indexer or
    /// event when an ordinary comment separates it from a later documentation comment, as for a declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8024")]
    [DataRow("RH8028")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyIncludedSummaryInFrontOfSeparatorDoesNotCountForPartsOfNonPrivateIndexersAndEvents(string diagnosticId)
    {
        const string source = """
                              using System;

                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public int {|RH8024:this|}[int a] => 0;

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public partial int {|RH8024:this|}[string a] { get; }

                                  /// <summary>Summary</summary>
                                  public partial int this[string a] => 0;

                                  /// <summary>Summary</summary>
                                  public partial int this[bool a] { get; }

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public partial int {|RH8024:this|}[bool a] => 0;

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public event EventHandler {|RH8028:ShownEventOne|} { add { } remove { } }

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public partial event EventHandler {|RH8028:ShownEventA|};

                                  /// <summary>Summary</summary>
                                  public partial event EventHandler ShownEventA { add { } remove { } }

                                  /// <summary>Summary</summary>
                                  public partial event EventHandler ShownEventB;

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public partial event EventHandler {|RH8028:ShownEventB|} { add { } remove { } }
                              }
                              """;

        await VerifyRule(diagnosticId, source, documentation: SeparatorDocumentation);
    }

    /// <summary>
    /// Verifies a summary that an include element brings in does not count for either part of a private constructor,
    /// method, or property when an ordinary comment separates it from a later documentation comment, as for a
    /// declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8018")]
    [DataRow("RH8021")]
    [DataRow("RH8023")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyIncludedSummaryInFrontOfSeparatorDoesNotCountForPartsOfPrivateConstructorsMethodsAndProperties(string diagnosticId)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  private {|RH8018:C|}(int a, int b)
                                  {
                                  }

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  private partial C(string a, int b);

                                  /// <summary>Summary</summary>
                                  private partial C(string a, int b)
                                  {
                                  }

                                  /// <summary>Summary</summary>
                                  private partial C(bool a, int b);

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  private partial {|RH8018:C|}(bool a, int b)
                                  {
                                  }

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  private void {|RH8021:HiddenOne|}()
                                  {
                                  }

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  private partial void {|RH8021:HiddenA|}();

                                  /// <summary>Summary</summary>
                                  private partial void HiddenA()
                                  {
                                  }

                                  /// <summary>Summary</summary>
                                  private partial void HiddenB();

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  private partial void {|RH8021:HiddenB|}()
                                  {
                                  }

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  private int {|RH8023:HiddenPropertyOne|} => 0;

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  private partial int {|RH8023:HiddenPropertyA|} { get; }

                                  /// <summary>Summary</summary>
                                  private partial int HiddenPropertyA => 0;

                                  /// <summary>Summary</summary>
                                  private partial int HiddenPropertyB { get; }

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  private partial int {|RH8023:HiddenPropertyB|} => 0;
                              }
                              """;

        await VerifyRule(diagnosticId, source, documentation: SeparatorDocumentation);
    }

    /// <summary>
    /// Verifies a summary that an include element brings in does not count for either part of a private indexer or
    /// event when an ordinary comment separates it from a later documentation comment, as for a declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8025")]
    [DataRow("RH8029")]
    [Requirement("SHARED-DOC-020")]
    public async Task VerifyIncludedSummaryInFrontOfSeparatorDoesNotCountForPartsOfPrivateIndexersAndEvents(string diagnosticId)
    {
        const string source = """
                              using System;

                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  private int {|RH8025:this|}[int a, int b] => 0;

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  private partial int {|RH8025:this|}[string a, int b] { get; }

                                  /// <summary>Summary</summary>
                                  private partial int this[string a, int b] => 0;

                                  /// <summary>Summary</summary>
                                  private partial int this[bool a, int b] { get; }

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  private partial int {|RH8025:this|}[bool a, int b] => 0;

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  private event EventHandler {|RH8029:HiddenEventOne|} { add { } remove { } }

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  private partial event EventHandler {|RH8029:HiddenEventA|};

                                  /// <summary>Summary</summary>
                                  private partial event EventHandler HiddenEventA { add { } remove { } }

                                  /// <summary>Summary</summary>
                                  private partial event EventHandler HiddenEventB;

                                  /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  private partial event EventHandler {|RH8029:HiddenEventB|} { add { } remove { } }
                              }
                              """;

        await VerifyRule(diagnosticId, source, documentation: SeparatorDocumentation);
    }

    /// <summary>
    /// Verifies an included inheritdoc element is not reported on either part when an ordinary comment, a directive, or
    /// disabled text separates it from a later documentation comment, as on a declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="separator">What stands between the documentation comments</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(InheritdocRuleAndSeparators))]
    public async Task VerifyIncludedInheritdocInFrontOfSeparatorIsNotReportedOnEitherPart(string diagnosticId, string separator)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <include file='docs.xml' path='doc/members/member[@name="Inheritdoc"]/*'/>
                                  // Separator
                                  /// <remarks>Remarks</remarks>
                                  public void Included()
                                  {
                                  }

                                  /// <include file='docs.xml' path='doc/members/member[@name="Inheritdoc"]/*'/>
                                  // Separator
                                  /// <remarks>Remarks</remarks>
                                  public partial void IncludedAndComment();

                                  /// <summary>Runs</summary>
                                  public partial void IncludedAndComment()
                                  {
                                  }

                                  /// <summary>Runs</summary>
                                  public partial void CommentAndIncluded();

                                  /// <include file='docs.xml' path='doc/members/member[@name="Inheritdoc"]/*'/>
                                  // Separator
                                  /// <remarks>Remarks</remarks>
                                  public partial void CommentAndIncluded()
                                  {
                                  }

                                  /// <include file='docs.xml' path='doc/members/member[@name="Inheritdoc"]/*'/>
                                  // Separator
                                  /// <remarks>Remarks</remarks>
                                  public partial void IncludedAndBare();

                                  public partial void IncludedAndBare()
                                  {
                                  }

                                  public partial void BareAndIncluded();

                                  /// <include file='docs.xml' path='doc/members/member[@name="Inheritdoc"]/*'/>
                                  // Separator
                                  /// <remarks>Remarks</remarks>
                                  public partial void BareAndIncluded()
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId,
                         source.Replace(SeparatorPlaceholder, separator, StringComparison.Ordinal),
                         documentation: SeparatorDocumentation);
    }

    /// <summary>
    /// Verifies an included inheritdoc element behind an ordinary comment, a directive, or disabled text is reported on
    /// its own part, as on a declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="separator">What stands between the documentation comments</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(InheritdocRuleAndSeparators))]
    public async Task VerifyIncludedInheritdocBehindSeparatorIsReportedOnItsOwnPart(string diagnosticId, string separator)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <remarks>Remarks</remarks>
                                  // Separator
                                  /// <include file='docs.xml' path='doc/members/member[@name="Inheritdoc"]/*'/>
                                  public void {|RH8203:Included|}()
                                  {
                                  }

                                  /// <remarks>Remarks</remarks>
                                  // Separator
                                  /// <include file='docs.xml' path='doc/members/member[@name="Inheritdoc"]/*'/>
                                  public partial void {|RH8203:IncludedAndComment|}();

                                  /// <summary>Runs</summary>
                                  public partial void IncludedAndComment()
                                  {
                                  }

                                  /// <summary>Runs</summary>
                                  public partial void CommentAndIncluded();

                                  /// <remarks>Remarks</remarks>
                                  // Separator
                                  /// <include file='docs.xml' path='doc/members/member[@name="Inheritdoc"]/*'/>
                                  public partial void {|RH8203:CommentAndIncluded|}()
                                  {
                                  }

                                  /// <remarks>Remarks</remarks>
                                  // Separator
                                  /// <include file='docs.xml' path='doc/members/member[@name="Inheritdoc"]/*'/>
                                  public partial void {|RH8203:IncludedAndBare|}();

                                  public partial void IncludedAndBare()
                                  {
                                  }

                                  public partial void BareAndIncluded();

                                  /// <remarks>Remarks</remarks>
                                  // Separator
                                  /// <include file='docs.xml' path='doc/members/member[@name="Inheritdoc"]/*'/>
                                  public partial void {|RH8203:BareAndIncluded|}()
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId,
                         source.Replace(SeparatorPlaceholder, separator, StringComparison.Ordinal),
                         documentation: SeparatorDocumentation);
    }

    /// <summary>
    /// Verifies a direct inheritdoc element of the first documentation comment is reported on its own part when an
    /// ordinary comment, a directive, or disabled text separates it from a later documentation comment, as on a
    /// declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="separator">What stands between the documentation comments</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(InheritdocRuleAndSeparators))]
    public async Task VerifyInheritdocOfFirstCommentInFrontOfSeparatorIsReportedOnItsOwnPart(string diagnosticId, string separator)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// {|RH8203:<inheritdoc/>|}
                                  // Separator
                                  /// <remarks>Remarks</remarks>
                                  public void Direct()
                                  {
                                  }

                                  /// {|RH8203:<inheritdoc/>|}
                                  // Separator
                                  /// <remarks>Remarks</remarks>
                                  public partial void DirectAndComment();

                                  /// <summary>Runs</summary>
                                  public partial void DirectAndComment()
                                  {
                                  }

                                  /// <summary>Runs</summary>
                                  public partial void CommentAndDirect();

                                  /// {|RH8203:<inheritdoc/>|}
                                  // Separator
                                  /// <remarks>Remarks</remarks>
                                  public partial void CommentAndDirect()
                                  {
                                  }

                                  /// {|RH8203:<inheritdoc/>|}
                                  // Separator
                                  /// <remarks>Remarks</remarks>
                                  public partial void DirectAndBare();

                                  public partial void DirectAndBare()
                                  {
                                  }

                                  public partial void BareAndDirect();

                                  /// {|RH8203:<inheritdoc/>|}
                                  // Separator
                                  /// <remarks>Remarks</remarks>
                                  public partial void BareAndDirect()
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source.Replace(SeparatorPlaceholder, separator, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies a direct inheritdoc element of a later documentation comment is not reported on either part when an ordinary
    /// comment, a directive, or disabled text separates it from another documentation comment behind it, as on a declaration
    /// in one part, with and without an include element in another documentation comment
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="separator">What stands between the documentation comments</param>
    /// <param name="firstElement">The element of the first documentation comment</param>
    /// <param name="lastElement">The element of the last documentation comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(InheritdocRuleSeparatorsAndElements))]
    public async Task VerifyInheritdocOfLaterCommentInFrontOfSeparatorIsNotReportedOnEitherPart(string diagnosticId,
                                                                                                string separator,
                                                                                                string firstElement,
                                                                                                string lastElement)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <remarks>First</remarks>

                                  /// <inheritdoc/>
                                  // Separator
                                  /// <remarks>Last</remarks>
                                  public void Direct()
                                  {
                                  }

                                  /// <remarks>First</remarks>

                                  /// <inheritdoc/>
                                  // Separator
                                  /// <remarks>Last</remarks>
                                  public partial void DirectAndComment();

                                  /// <summary>Runs</summary>
                                  public partial void DirectAndComment()
                                  {
                                  }

                                  /// <summary>Runs</summary>
                                  public partial void CommentAndDirect();

                                  /// <remarks>First</remarks>

                                  /// <inheritdoc/>
                                  // Separator
                                  /// <remarks>Last</remarks>
                                  public partial void CommentAndDirect()
                                  {
                                  }

                                  /// <remarks>First</remarks>

                                  /// <inheritdoc/>
                                  // Separator
                                  /// <remarks>Last</remarks>
                                  public partial void DirectAndBare();

                                  public partial void DirectAndBare()
                                  {
                                  }

                                  public partial void BareAndDirect();

                                  /// <remarks>First</remarks>

                                  /// <inheritdoc/>
                                  // Separator
                                  /// <remarks>Last</remarks>
                                  public partial void BareAndDirect()
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId,
                         source.Replace(SeparatorPlaceholder, separator, StringComparison.Ordinal)
                               .Replace(FirstElementPlaceholder, firstElement, StringComparison.Ordinal)
                               .Replace(LastElementPlaceholder, lastElement, StringComparison.Ordinal),
                         documentation: SeparatorDocumentation);
    }

    /// <summary>
    /// Verifies a direct inheritdoc element behind an ordinary comment, a directive, or disabled text is reported on its own
    /// part, as on a declaration in one part, with and without an include element elsewhere in the documentation
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="separator">What stands between the documentation comments</param>
    /// <param name="firstElement">The element of the first documentation comment</param>
    /// <param name="lastElement">The element of the last documentation comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(InheritdocRuleSeparatorsAndElements))]
    public async Task VerifyInheritdocBehindSeparatorIsReportedOnItsOwnPart(string diagnosticId,
                                                                            string separator,
                                                                            string firstElement,
                                                                            string lastElement)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <remarks>First</remarks>
                                  // Separator
                                  /// <inheritdoc/>
                                  /// <remarks>Last</remarks>
                                  public void {|RH8203:Direct|}()
                                  {
                                  }

                                  /// <remarks>First</remarks>
                                  // Separator
                                  /// <inheritdoc/>
                                  /// <remarks>Last</remarks>
                                  public partial void {|RH8203:DirectAndComment|}();

                                  /// <summary>Runs</summary>
                                  public partial void DirectAndComment()
                                  {
                                  }

                                  /// <summary>Runs</summary>
                                  public partial void CommentAndDirect();

                                  /// <remarks>First</remarks>
                                  // Separator
                                  /// <inheritdoc/>
                                  /// <remarks>Last</remarks>
                                  public partial void {|RH8203:CommentAndDirect|}()
                                  {
                                  }

                                  /// <remarks>First</remarks>
                                  // Separator
                                  /// <inheritdoc/>
                                  /// <remarks>Last</remarks>
                                  public partial void {|RH8203:DirectAndBare|}();

                                  public partial void DirectAndBare()
                                  {
                                  }

                                  public partial void BareAndDirect();

                                  /// <remarks>First</remarks>
                                  // Separator
                                  /// <inheritdoc/>
                                  /// <remarks>Last</remarks>
                                  public partial void {|RH8203:BareAndDirect|}()
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId,
                         source.Replace(SeparatorPlaceholder, separator, StringComparison.Ordinal)
                               .Replace(FirstElementPlaceholder, firstElement, StringComparison.Ordinal)
                               .Replace(LastElementPlaceholder, lastElement, StringComparison.Ordinal),
                         documentation: SeparatorDocumentation);
    }

    /// <summary>
    /// Verifies a direct inheritdoc element of a later documentation comment is reported on its own part when nothing but
    /// white space stands between the documentation comments and one of them holds an include element, as on a declaration in
    /// one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="firstElement">The element of the first documentation comment</param>
    /// <param name="lastElement">The element of the last documentation comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8203", IncludedSummaryElement, LastElementPlaceholder)]
    [DataRow("RH8203", FirstElementPlaceholder, IncludedSummaryElement)]
    [Requirement("RH8203-001")]
    [Requirement("RH8203-002")]
    public async Task VerifyInheritdocOfLaterCommentNextToIncludeIsReportedOnItsOwnPart(string diagnosticId, string firstElement, string lastElement)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <remarks>First</remarks>

                                  /// <inheritdoc/>

                                  /// <remarks>Last</remarks>
                                  public void {|RH8203:Direct|}()
                                  {
                                  }

                                  /// <remarks>First</remarks>

                                  /// <inheritdoc/>

                                  /// <remarks>Last</remarks>
                                  public partial void {|RH8203:DirectAndComment|}();

                                  /// <summary>Runs</summary>
                                  public partial void DirectAndComment()
                                  {
                                  }

                                  /// <summary>Runs</summary>
                                  public partial void CommentAndDirect();

                                  /// <remarks>First</remarks>

                                  /// <inheritdoc/>

                                  /// <remarks>Last</remarks>
                                  public partial void {|RH8203:CommentAndDirect|}()
                                  {
                                  }

                                  /// <remarks>First</remarks>

                                  /// <inheritdoc/>

                                  /// <remarks>Last</remarks>
                                  public partial void {|RH8203:DirectAndBare|}();

                                  public partial void DirectAndBare()
                                  {
                                  }

                                  public partial void BareAndDirect();

                                  /// <remarks>First</remarks>

                                  /// <inheritdoc/>

                                  /// <remarks>Last</remarks>
                                  public partial void {|RH8203:BareAndDirect|}()
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId,
                         source.Replace(FirstElementPlaceholder, firstElement, StringComparison.Ordinal)
                               .Replace(LastElementPlaceholder, lastElement, StringComparison.Ordinal),
                         documentation: SeparatorDocumentation);
    }

    /// <summary>
    /// Verifies a direct inheritdoc element of the last documentation comment is reported on its own part when an ordinary
    /// comment, a directive, or disabled text stands between that comment and the part, as on a declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="separator">What stands between the last documentation comment and the declaration</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(InheritdocRuleAndSeparators))]
    [Requirement("RH8203-001")]
    [Requirement("RH8203-002")]
    [Requirement("SHARED-DOC-004")]
    public async Task VerifyInheritdocOfLastCommentInFrontOfSeparatorIsReportedOnItsOwnPart(string diagnosticId, string separator)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <remarks>First</remarks>

                                  /// <inheritdoc/>
                                  // Separator
                                  public void {|RH8203:Direct|}()
                                  {
                                  }

                                  /// <remarks>First</remarks>

                                  /// <inheritdoc/>
                                  // Separator
                                  public partial void {|RH8203:DirectAndComment|}();

                                  /// <summary>Runs</summary>
                                  public partial void DirectAndComment()
                                  {
                                  }

                                  /// <summary>Runs</summary>
                                  public partial void CommentAndDirect();

                                  /// <remarks>First</remarks>

                                  /// <inheritdoc/>
                                  // Separator
                                  public partial void {|RH8203:CommentAndDirect|}()
                                  {
                                  }

                                  /// <remarks>First</remarks>

                                  /// <inheritdoc/>
                                  // Separator
                                  public partial void {|RH8203:DirectAndBare|}();

                                  public partial void DirectAndBare()
                                  {
                                  }

                                  public partial void BareAndDirect();

                                  /// <remarks>First</remarks>

                                  /// <inheritdoc/>
                                  // Separator
                                  public partial void {|RH8203:BareAndDirect|}()
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source.Replace(SeparatorPlaceholder, separator, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies a direct inheritdoc element of a later documentation comment in front of an ordinary comment does not decide
    /// whether a direct inheritdoc element behind that comment is reported: only the cref attribute of the one behind it
    /// counts, on either part as on a declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8203")]
    public async Task VerifyInheritdocInFrontOfSeparatorDoesNotChangeTheVerdictOnInheritdocBehindIt(string diagnosticId)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <remarks>First</remarks>

                                  /// <inheritdoc cref="C"/>
                                  // Note
                                  /// <inheritdoc/>
                                  public void {|RH8203:CrefAndPlain|}()
                                  {
                                  }

                                  /// <remarks>First</remarks>

                                  /// <inheritdoc cref="C"/>
                                  // Note
                                  /// <inheritdoc/>
                                  public partial void {|RH8203:CrefAndPlainAndComment|}();

                                  /// <summary>Runs</summary>
                                  public partial void CrefAndPlainAndComment()
                                  {
                                  }

                                  /// <summary>Runs</summary>
                                  public partial void CommentAndCrefAndPlain();

                                  /// <remarks>First</remarks>

                                  /// <inheritdoc cref="C"/>
                                  // Note
                                  /// <inheritdoc/>
                                  public partial void {|RH8203:CommentAndCrefAndPlain|}()
                                  {
                                  }

                                  /// <remarks>First</remarks>

                                  /// <inheritdoc/>
                                  // Note
                                  /// <inheritdoc cref="C"/>
                                  public void PlainAndCref()
                                  {
                                  }

                                  /// <remarks>First</remarks>

                                  /// <inheritdoc/>
                                  // Note
                                  /// <inheritdoc cref="C"/>
                                  public partial void PlainAndCrefAndComment();

                                  /// <summary>Runs</summary>
                                  public partial void PlainAndCrefAndComment()
                                  {
                                  }

                                  /// <summary>Runs</summary>
                                  public partial void CommentAndPlainAndCref();

                                  /// <remarks>First</remarks>

                                  /// <inheritdoc/>
                                  // Note
                                  /// <inheritdoc cref="C"/>
                                  public partial void CommentAndPlainAndCref()
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the first inheritdoc element is reported on either part when it has no cref attribute and stands in the first
    /// documentation comment, whatever a later inheritdoc element carries, as on a declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comments">The documentation comments of the declaration in one part and of the parts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8203", "/// {|RH8203:<inheritdoc/>|}\n\n/// <inheritdoc cref=\"C\"/>")]
    [DataRow("RH8203", "/// {|RH8203:<inheritdoc/>|}\n\n/// <inheritdoc/>")]
    [DataRow("RH8203", "/// {|RH8203:<inheritdoc/>|}\n\n/// <inheritdoc cref=\"C\"/>\n\n/// <inheritdoc/>")]
    [DataRow("RH8203", "/// {|RH8203:<inheritdoc/>|}\n\n/// <inheritdoc/>\n\n/// <inheritdoc cref=\"C\"/>")]
    [DataRow("RH8203", "/// {|RH8203:<inheritdoc/>|}\n/// <inheritdoc cref=\"C\"/>")]
    public async Task VerifyFirstOfSeveralInheritdocInFirstCommentIsReportedOnEitherPart(string diagnosticId, string comments)
    {
        await VerifyRule(diagnosticId, OwnCommentParts.Replace(FirstElementPlaceholder, comments, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies the first inheritdoc element is reported on the name of either part when it has no cref attribute and stands in
    /// a later documentation comment, whatever an inheritdoc element behind it carries, as on a declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comments">The documentation comments of the declaration in one part and of the parts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8203", "/// <remarks>First</remarks>\n\n/// <inheritdoc/>\n\n/// <inheritdoc cref=\"C\"/>")]
    [DataRow("RH8203", "/// <remarks>First</remarks>\n\n/// <inheritdoc/>\n\n/// <inheritdoc/>")]
    [DataRow("RH8203", "/// <remarks>First</remarks>\n\n/// <inheritdoc/>\n/// <inheritdoc cref=\"C\"/>")]
    public async Task VerifyFirstOfSeveralInheritdocInLaterCommentIsReportedOnEitherPart(string diagnosticId, string comments)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <remarks>First</remarks>
                                  public void {|RH8203:OnePart|}()
                                  {
                                  }

                                  /// <remarks>First</remarks>
                                  public partial void {|RH8203:OwnAndSummary|}();

                                  /// <summary>Runs</summary>
                                  public partial void OwnAndSummary()
                                  {
                                  }

                                  /// <summary>Runs</summary>
                                  public partial void SummaryAndOwn();

                                  /// <remarks>First</remarks>
                                  public partial void {|RH8203:SummaryAndOwn|}()
                                  {
                                  }

                                  /// <remarks>First</remarks>
                                  public partial void {|RH8203:OwnAndBare|}();

                                  public partial void OwnAndBare()
                                  {
                                  }

                                  public partial void BareAndOwn();

                                  /// <remarks>First</remarks>
                                  public partial void {|RH8203:BareAndOwn|}()
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source.Replace(FirstElementPlaceholder, comments, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies no inheritdoc element is reported on either part when the first one has a cref attribute, as on a declaration in
    /// one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comments">The documentation comments of the declaration in one part and of the parts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8203", "/// <inheritdoc cref=\"C\"/>\n\n/// <inheritdoc/>")]
    [DataRow("RH8203", "/// <inheritdoc cref=\"C\"/>\n\n/// <inheritdoc/>\n\n/// <inheritdoc cref=\"C\"/>")]
    [DataRow("RH8203", "/// <remarks>First</remarks>\n\n/// <inheritdoc cref=\"C\"/>\n\n/// <inheritdoc/>")]
    [DataRow("RH8203", "/// <inheritdoc cref=\"C\"/>\n/// <inheritdoc/>")]
    public async Task VerifyInheritdocBehindOneWithCrefIsNotReportedOnEitherPart(string diagnosticId, string comments)
    {
        await VerifyRule(diagnosticId, OwnCommentParts.Replace(FirstElementPlaceholder, comments, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies an inheritdoc element of a later documentation comment is not reported on either part when one of the comments is
    /// malformed XML, whichever comment that is, as on a declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comments">The documentation comments of the declaration in one part and of the parts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8203", "/// <remarks>Broken\n\n/// <inheritdoc/>")]
    [DataRow("RH8203", "/// <remarks>First</remarks>\n\n/// <inheritdoc/>\n/// <remarks>Broken")]
    [DataRow("RH8203", "/// <remarks>First</remarks>\n\n/// <inheritdoc/>\n\n/// <remarks>Broken")]
    [DataRow("RH8203", "/// <summary>a & b</summary>\n\n/// <inheritdoc/>")]
    public async Task VerifyInheritdocOfLaterCommentNextToMalformedXmlIsNotReportedOnEitherPart(string diagnosticId, string comments)
    {
        await VerifyRule(diagnosticId, OwnCommentParts.Replace(FirstElementPlaceholder, comments, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies an inheritdoc element of the first documentation comment is reported on either part when one of the comments is
    /// malformed XML, also when a later inheritdoc element has a cref attribute, as on a declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comments">The documentation comments of the declaration in one part and of the parts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8203", "/// {|RH8203:<inheritdoc/>|}\n\n/// <remarks>Broken")]
    [DataRow("RH8203", "/// {|RH8203:<inheritdoc/>|}\n/// <remarks>Broken\n\n/// <summary>Runs</summary>")]
    [DataRow("RH8203", "/// {|RH8203:<inheritdoc/>|}\n\n/// <remarks>Broken\n\n/// <inheritdoc cref=\"C\"/>")]
    public async Task VerifyInheritdocOfFirstCommentNextToMalformedXmlIsReportedOnEitherPart(string diagnosticId, string comments)
    {
        await VerifyRule(diagnosticId, OwnCommentParts.Replace(FirstElementPlaceholder, comments, StringComparison.Ordinal));
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies, with LF and with CRLF line endings, that one rule reports exactly the diagnostics marked with its ID
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule</param>
    /// <param name="source">Source with the marked diagnostics of every rule of the test</param>
    /// <param name="documentation">Content of the file <c>docs.xml</c>, or <see langword="null"/> without an included file</param>
    /// <param name="otherSource">Path and content of a second source file, or <see langword="null"/></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyRule(string diagnosticId,
                                         string source,
                                         string documentation = null,
                                         (string Path, string Content)? otherSource = null)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var test = CreateTest(diagnosticId);

            test.ReferenceAssemblies = TestReferenceAssemblies.Value;
            test.TestState.Sources.Add(PrepareSource(diagnosticId, source, endOfLine));

            if (otherSource is { } other)
            {
                test.TestState.Sources.Add((other.Path, PrepareSource(diagnosticId, other.Content, endOfLine)));
            }

            if (documentation != null)
            {
                test.SolutionTransforms.Add(CreateIncludedDocumentationTransform("docs.xml", documentation));
            }

            await test.RunAsync(CancellationToken.None);
        }
    }

    /// <summary>
    /// Removes the marks of every other rule from a source and sets its line endings
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID whose marks are kept</param>
    /// <param name="source">Source</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The source for the rule</returns>
    private static string PrepareSource(string diagnosticId, string source, string endOfLine)
    {
        return Regex.Replace(source,
                             @"\{\|(?<id>RH\d{4}):(?<text>[^|]*)\|\}",
                             match => match.Groups["id"].Value == diagnosticId ? match.Value : match.Groups["text"].Value,
                             RegexOptions.None,
                             Regex.InfiniteMatchTimeout)
                    .ReplaceLineEndings(endOfLine);
    }

    /// <summary>
    /// Creates the test of one rule
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule</param>
    /// <returns>The test without sources</returns>
    private static AnalyzerTest<DefaultVerifier> CreateTest(string diagnosticId)
    {
        return diagnosticId switch
               {
                   RH8001NonPrivateClassesMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8001NonPrivateClassesMustBeDocumentedAnalyzer>(),
                   RH8017NonPrivateConstructorsMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8017NonPrivateConstructorsMustBeDocumentedAnalyzer>(),
                   RH8018PrivateConstructorsMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8018PrivateConstructorsMustBeDocumentedAnalyzer>(),
                   RH8020NonPrivateMethodsMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8020NonPrivateMethodsMustBeDocumentedAnalyzer>(),
                   RH8021PrivateMethodsMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8021PrivateMethodsMustBeDocumentedAnalyzer>(),
                   RH8022NonPrivatePropertiesMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8022NonPrivatePropertiesMustBeDocumentedAnalyzer>(),
                   RH8023PrivatePropertiesMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8023PrivatePropertiesMustBeDocumentedAnalyzer>(),
                   RH8024NonPrivateIndexersMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8024NonPrivateIndexersMustBeDocumentedAnalyzer>(),
                   RH8025PrivateIndexersMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8025PrivateIndexersMustBeDocumentedAnalyzer>(),
                   RH8028NonPrivateEventsMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8028NonPrivateEventsMustBeDocumentedAnalyzer>(),
                   RH8029PrivateEventsMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8029PrivateEventsMustBeDocumentedAnalyzer>(),
                   RH8101ElementParametersMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8101ElementParametersMustBeDocumentedAnalyzer>(),
                   RH8105ElementReturnValueMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8105ElementReturnValueMustBeDocumentedAnalyzer>(),
                   RH8108GenericTypeParametersMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8108GenericTypeParametersMustBeDocumentedAnalyzer>(),
                   RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer>(),
                   _ => throw new ArgumentOutOfRangeException(nameof(diagnosticId), diagnosticId, null)
               };
    }

    #endregion // Methods
}
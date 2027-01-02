using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Verifies that the documentation rules read only the comments that document a declaration: a comment in front of an
/// ordinary comment or a directive that a later documentation comment follows documents nothing
/// </summary>
[TestClass]
public class DocumentingCommentRulesTests : PartialMemberDocumentationTestsBase
{
    #region Properties

    /// <summary>
    /// A rule that requires documentation and a rule that checks a written element, with everything that separates two documentation
    /// comments
    /// </summary>
    private static IEnumerable<object[]> RulesAndSeparators => new[] { "RH8020", "RH8107" }.SelectMany(_ => Separators.Concat([
                                                                                                                                  "/***/",
                                                                                                                                  "#if true\n#endif"
                                                                                                                              ]),
                                                                                                       (diagnosticId, separator) => new object[]
                                                                                                                                    {
                                                                                                                                        diagnosticId,
                                                                                                                                        separator
                                                                                                                                    });

    /// <summary>
    /// The rules that check a written element
    /// </summary>
    private static IEnumerable<string> WrittenElementRules => [
                                                                  "RH8030",
                                                                  "RH8102",
                                                                  "RH8103",
                                                                  "RH8104",
                                                                  "RH8106",
                                                                  "RH8109",
                                                                  "RH8110",
                                                                  "RH8111",
                                                                  "RH8202",
                                                                  "RH8203",
                                                                  "RH8306"
                                                              ];

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies the specification example: only the comments behind the last ordinary comment or directive document a
    /// declaration, and only their elements are reported
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8001")]
    [DataRow("RH8020")]
    [DataRow("RH8107")]
    [Requirement("SHARED-DOC-004")]
    public async Task VerifySpecificationExampleOnlyTheCommentsBehindTheLastSeparatorCount(string diagnosticId)
    {
        const string source = """
                              /// <summary>
                              /// Dropped
                              /// </summary>
                              // Ordinary comment
                              /// <remarks>
                              /// Remarks
                              /// </remarks>
                              public class {|RH8001:E|}
                              {
                                  /// <remarks>
                                  /// Remarks
                                  /// </remarks>
                                  /// <returns>Dropped</returns>
                                  #region Methods

                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  public void Run()
                                  {
                                  }

                                  #endregion // Methods

                                  /// <inheritdoc/>
                                  /* Ordinary comment */
                                  /// <remarks>
                                  /// Remarks
                                  /// </remarks>
                                  public void {|RH8020:Stop|}()
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the specification example: a summary or inheritdoc element that an include element brings in counts, and one
    /// with another tag name does not
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8001")]
    [Requirement("SHARED-DOC-007")]
    [Requirement("SHARED-DOC-024")]
    public async Task VerifySpecificationExampleIncludedElementsCountOnlyWithTheExactTagName(string diagnosticId)
    {
        const string source = """
                              /// <include file='docs.xml' path='doc/members/member[@name="A"]/*'/>
                              public class A
                              {
                              }

                              /// <include file='docs.xml' path='doc/members/member[@name="U"]/*'/>
                              public class {|RH8001:U|}
                              {
                              }

                              /// <include file='docs.xml' path='doc/members/member[@name="B"]/*'/>
                              public class {|RH8001:B|}
                              {
                              }

                              /// <include file='missing.xml' path='doc/members/member[@name="A"]/*'/>
                              public class {|RH8001:C|}
                              {
                              }
                              """;

        const string documentation = """
                                     <doc>
                                         <members>
                                             <member name="A">
                                                 <summary>From the file</summary>
                                             </member>
                                             <member name="B">
                                                 <remarks>Only remarks</remarks>
                                             </member>
                                             <member name="U">
                                                 <Summary>Another tag</Summary>
                                             </member>
                                         </members>
                                     </doc>
                                     """;

        await VerifyRule(diagnosticId, source, documentation: documentation);
    }

    /// <summary>
    /// Verifies that an element of an ignored comment is not reported, and that one of the comment behind it is, on the element
    /// itself
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8107")]
    [DataRow("RH8201")]
    [DataRow("RH8203")]
    [DataRow("RH8204")]
    [Requirement("SHARED-DOC-004")]
    public async Task VerifyElementsOfIgnoredCommentAreNotReported(string diagnosticId)
    {
        const string source = """
                              /// <summary>C</summary>
                              public class C
                              {
                                  /// <summary>Runs <placeholder>now</placeholder></summary>
                                  /// <returns>Nothing</returns>
                                  // Note
                                  /// <remarks>Slow</remarks>
                                  public void Run() { }

                                  /// <summary>Stops</summary>
                                  // Note
                                  /// <summary>Stops</summary>
                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  public void Stop()
                                  {
                                      /// Later: <placeholder>text</placeholder>
                                      var a = 0;
                                  }

                                  /// <summary>Resumes</summary>
                                  /// <inheritdoc/>
                                  // Note
                                  /// <summary>Resumes</summary>
                                  public void Resume() { }

                                  /// <remarks>Slow</remarks>
                                  // Note
                                  /// {|RH8203:<inheritdoc/>|}
                                  public void Open() { }

                                  /// <summary>Old</summary>
                                  // Note
                                  ///{|RH8201: <summary>Text</summary>
                              |}    public override string ToString() => "";
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that a summary, an inheritdoc element, and a description that stand only in an ignored comment do not count
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8001")]
    [DataRow("RH8020")]
    [DataRow("RH8101")]
    [DataRow("RH8105")]
    [DataRow("RH8108")]
    [DataRow("RH8201")]
    [Requirement("SHARED-DOC-004")]
    [Requirement("SHARED-DOC-005")]
    [Requirement("SHARED-DOC-011")]
    [Requirement("SHARED-DOC-012")]
    public async Task VerifyDocumentationOnlyInIgnoredCommentDoesNotCount(string diagnosticId)
    {
        const string source = """
                              /// <summary>Service</summary>
                              // Note
                              /// <remarks>Slow</remarks>
                              public class {|RH8001:Service|}
                              {
                                  /// <summary>Runs</summary>
                                  /// <returns>Count</returns>
                                  // Note
                                  /// <remarks>Slow</remarks>
                                  public {|RH8105:int|} {|RH8020:Run|}() => 0;

                                  /// <inheritdoc/>
                                  // Note
                                  /// <summary>Adds</summary>
                                  public {|RH8105:int|} Add<{|RH8108:T|}>(int {|RH8101:value|}) => value;

                                  /// <summary>Multiplies</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  // Note
                                  /// <summary>Multiplies</summary>
                                  /// <returns>Product</returns>
                                  public int Multiply<{|RH8108:T|}>(int {|RH8101:value|}) => value;

                                  /// <inheritdoc/>
                                  // Note
                                  ///{|RH8201: <summary>Text</summary>
                                  /// <returns>Text</returns>
                              |}    public override string ToString() => "";

                                  /// <remarks>Slow</remarks>
                                  // Note
                                  /// <summary>Stops</summary>
                                  public void Stop() { }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that a parameter element that stands only in an ignored comment does not keep a union without a summary from
    /// being reported
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8035")]
    [Requirement("SHARED-DOC-004")]
    [Requirement("SHARED-DOC-019")]
    public async Task VerifyParameterElementInIgnoredCommentLeavesNoUnionUnjudged(string diagnosticId)
    {
        const string source = """
                              /// <param name="x">X</param>
                              // Note
                              /// <remarks>Remarks</remarks>
                              public union {|RH8035:Shape|}(int, string);
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies for every rule that checks a written element that it skips the elements of an ignored comment and reports those
    /// of the comment behind it
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(WrittenElementRules))]
    [Requirement("SHARED-DOC-004")]
    public async Task VerifyWrittenElementsAreReadBehindTheSeparator(string diagnosticId)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public class Service
                              {
                                  /// <inheritdoc/>
                                  /// <summary></summary>
                                  /// <typeparam name="z"></typeparam>
                                  /// <typeparam>Unnamed</typeparam>
                                  /// <param name="z"></param>
                                  /// <param>Unnamed</param>
                                  /// <returns></returns>
                                  /// <value>Value</value>
                                  // Note
                                  /// <summary>Runs</summary>
                                  public int Run() => 0;

                                  /// <summary>Gets the size.</summary>
                                  // Note
                                  /// <summary>Size</summary>
                                  public int Size => 0;

                                  /// <summary>Old</summary>
                                  // Note
                                  /// <summary>Stops</summary>
                                  /// {|RH8111:<typeparam name="T"></typeparam>|}
                                  /// {|RH8109:<typeparam name="z">Z</typeparam>|}
                                  /// {|RH8110:<typeparam>Unnamed</typeparam>|}
                                  /// {|RH8104:<param name="a"></param>|}
                                  /// {|RH8102:<param name="z">Z</param>|}
                                  /// {|RH8103:<param>Unnamed</param>|}
                                  /// {|RH8106:<returns></returns>|}
                                  /// {|RH8202:<value>Value</value>|}
                                  public int Stop<T>(int a, int b) => 0;

                                  /// <summary>Old</summary>
                                  // Note
                                  /// {|RH8306:<summary>Gets the length.</summary>|}
                                  public int Length => 0;

                                  /// <summary>Old</summary>
                                  // Note
                                  /// {|RH8030:<summary></summary>|}
                                  public int Count;
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that every kind of ordinary comment and directive makes the documentation comment in front of it ignored when
    /// another one follows, and not when only the declaration follows
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="separator">What stands behind the documentation comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(RulesAndSeparators))]
    [Requirement("SHARED-DOC-004")]
    public async Task VerifyEverySeparatorMakesTheCommentInFrontOfItIgnored(string diagnosticId, string separator)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public class C
                              {
                                  /// <summary>Runs</summary>
                                  /// <returns>Nothing</returns>
                                  // Separator
                                  /// <remarks>Remarks</remarks>
                                  public void {|RH8020:InFront|}() { }

                                  /// <remarks>Remarks</remarks>
                                  // Separator
                                  /// <summary>Runs</summary>
                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  public void Behind() { }

                                  /// <summary>Runs</summary>
                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  // Separator
                                  public void InFrontOfTheDeclaration() { }
                              }
                              """;

        await VerifyRule(diagnosticId, source.Replace(SeparatorPlaceholder, separator, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies which comments count when the comments share a line, touch each other, start behind code, or stand on both
    /// sides of a separator
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8020")]
    [DataRow("RH8107")]
    [Requirement("SHARED-DOC-004")]
    public async Task VerifyPositionOfTheSeparatorDecidesWhichCommentsCount(string diagnosticId)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public class C
                              {
                                  /** <summary>Runs</summary> <returns>Nothing</returns> */ /* Note */ /** <remarks>Remarks</remarks> */
                                  public void {|RH8020:OneLine|}() { }

                                  /** <summary>Runs</summary> {|RH8107:<returns>Nothing</returns>|} */
                                  /// <remarks>Remarks</remarks>
                                  public void Touching() { }

                                  /// <summary>Runs</summary>
                                  /// <returns>Nothing</returns>
                                  // Note
                                  /// <remarks>Remarks</remarks>

                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  public void {|RH8020:SeparatorBehindTheFirst|}() { }

                                  /// <summary>Runs</summary>

                                  /// <returns>Nothing</returns>
                                  // Note
                                  /// {|RH8107:<returns>Nothing</returns>|}
                                  public void {|RH8020:SeparatorBehindTheSecond|}() { }

                                  /// <summary>Count</summary>
                                  public int Count; /// <summary>Runs</summary>
                                  /// <returns>Nothing</returns>
                                  // Note
                                  /// <remarks>Remarks</remarks>
                                  public void {|RH8020:BehindCode|}() { }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    #endregion // Tests
}
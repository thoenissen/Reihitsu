using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Verifies how a part of a type that the GeneratedCode attribute marks, on the part itself or on a type declaration around it, counts
/// for the documentation of the type, and that nothing is reported in it
/// </summary>
[TestClass]
public class MarkedPartDocumentationTests : DocumentationRulesTestsBase
{
    #region Constants

    /// <summary>
    /// The included file of the elements without text
    /// </summary>
    private const string DocumentationWithoutText = """
                                                    <doc>
                                                        <empty><summary></summary></empty>
                                                        <markup><para/></markup>
                                                    </doc>
                                                    """;

    /// <summary>
    /// The included file of the descriptions in another casing
    /// </summary>
    private const string DocumentationInOtherCasing = """
                                                      <doc>
                                                          <casing>
                                                              <PARAM name="a">Text</PARAM>
                                                              <PARAM name="values">Text</PARAM>
                                                              <TYPEPARAM name="T">Text</TYPEPARAM>
                                                          </casing>
                                                      </doc>
                                                      """;

    /// <summary>
    /// The included file of a summary without text that is brought in as a whole
    /// </summary>
    private const string SummaryWithoutText = """
                                              <doc>
                                                  <markup><summary><para/></summary></markup>
                                              </doc>
                                              """;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// The rules that ask an element of a type for text, each with the elements without text: a written one, one whose content is
    /// brought in, and for the summary one that is brought in as a whole
    /// </summary>
    private static IEnumerable<object[]> ElementsWithoutText => [
                                                                    ["RH8030", "<summary></summary>"],
                                                                    ["RH8030", "<summary><include file='docs.xml' path='doc/markup/*'/></summary>"],
                                                                    ["RH8030", "<include file='docs.xml' path='doc/empty/*'/>"],
                                                                    ["RH8104", "<param name=\"a\"></param>"],
                                                                    [
                                                                        "RH8104",
                                                                        "<param name=\"a\"><include file='docs.xml' path='doc/markup/*'/></param>"
                                                                    ],
                                                                    ["RH8111", "<typeparam name=\"T\"></typeparam>"],
                                                                    [
                                                                        "RH8111",
                                                                        "<typeparam name=\"T\"><include file='docs.xml' path='doc/markup/*'/></typeparam>"
                                                                    ]
                                                                ];

    /// <summary>
    /// The elements of <see cref="ElementsWithoutText"/> and those of the rule for return values, which no type can have
    /// </summary>
    private static IEnumerable<object[]> MemberElementsWithoutText => [
                                                                          .. ElementsWithoutText,
                                                                          ["RH8106", "<returns></returns>"],
                                                                          [
                                                                              "RH8106",
                                                                              "<returns><include file='docs.xml' path='doc/markup/*'/></returns>"
                                                                          ]
                                                                      ];

    /// <summary>
    /// The elements of <see cref="MemberElementsWithoutText"/>, for a member of an extension declaration, and the summaries without
    /// text of the extension declaration itself
    /// </summary>
    private static IEnumerable<object[]> ExtensionElementsWithoutText => [
                                                                             .. MemberElementsWithoutText,
                                                                             ["RH8031", "<summary></summary>"],
                                                                             [
                                                                                 "RH8031",
                                                                                 "<summary><include file='docs.xml' path='doc/markup/*'/></summary>"
                                                                             ],
                                                                             ["RH8031", "<include file='docs.xml' path='doc/empty/*'/>"]
                                                                         ];

    /// <summary>
    /// The rules that ask for the description of a parameter or type parameter, and the rule for the summary of a property or indexer,
    /// each with comments it reports: a plain one, and ones that hide the finding behind another casing or an XML comment
    /// </summary>
    private static IEnumerable<object[]> ReportedMemberComments => [
                                                                       ["RH8101", "<summary>Text</summary>"],
                                                                       ["RH8101", "<PARAM name=\"a\">Text</PARAM>"],
                                                                       ["RH8101", "<include file='docs.xml' path='doc/casing/*'/>"],
                                                                       ["RH8108", "<summary>Text</summary>"],
                                                                       ["RH8108", "<TYPEPARAM name=\"T\">Text</TYPEPARAM>"],
                                                                       ["RH8108", "<include file='docs.xml' path='doc/casing/*'/>"],
                                                                       ["RH8306", "<summary>Gets value</summary>"],
                                                                       ["RH8306", "<summary>Ge<!-- c -->ts value</summary>"]
                                                                   ];

    /// <summary>
    /// The comments of <see cref="ReportedMemberComments"/>, and those of the two rules that ask an extension declaration for the
    /// description of its parameter and type parameters
    /// </summary>
    private static IEnumerable<object[]> ReportedExtensionComments => [
                                                                          .. ReportedMemberComments,
                                                                          ["RH8032", "<summary>Text</summary>"],
                                                                          ["RH8032", "<PARAM name=\"values\">Text</PARAM>"],
                                                                          ["RH8032", "<include file='docs.xml' path='doc/casing/*'/>"],
                                                                          ["RH8033", "<summary>Text</summary>"],
                                                                          ["RH8033", "<TYPEPARAM name=\"T\">Text</TYPEPARAM>"],
                                                                          ["RH8033", "<include file='docs.xml' path='doc/casing/*'/>"]
                                                                      ];

    /// <summary>
    /// The rules for every kind of partial type, and the rule about an empty summary for two of the kinds: the rule
    /// that is verified, the rules for the non-private and the private types of the kind, the keyword, and the case
    /// types of a union
    /// </summary>
    private static IEnumerable<object[]> KindsOfPartialTypes => [
                                                                    ["RH8001", "RH8001", "RH8002", "class", string.Empty],
                                                                    ["RH8002", "RH8001", "RH8002", "class", string.Empty],
                                                                    ["RH8003", "RH8003", "RH8004", "struct", string.Empty],
                                                                    ["RH8004", "RH8003", "RH8004", "struct", string.Empty],
                                                                    ["RH8005", "RH8005", "RH8006", "interface", string.Empty],
                                                                    ["RH8006", "RH8005", "RH8006", "interface", string.Empty],
                                                                    ["RH8007", "RH8007", "RH8008", "record", string.Empty],
                                                                    ["RH8008", "RH8007", "RH8008", "record", string.Empty],
                                                                    ["RH8009", "RH8009", "RH8010", "record struct", string.Empty],
                                                                    ["RH8010", "RH8009", "RH8010", "record struct", string.Empty],
                                                                    ["RH8035", "RH8035", "RH8036", "union", "(int, string)"],
                                                                    ["RH8036", "RH8035", "RH8036", "union", "(int, string)"],
                                                                    ["RH8030", "RH8001", "RH8002", "class", string.Empty],
                                                                    ["RH8030", "RH8035", "RH8036", "union", "(int, string)"]
                                                                ];

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Gets members and nested types of a class <c>C</c>, with the comment on each kind of declaration the rule checks
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule</param>
    /// <param name="comment">Content of the documentation comments</param>
    /// <returns>The members</returns>
    private static string GetMembers(string diagnosticId, string comment)
    {
        return diagnosticId switch
               {
                   "RH8030" => $$"""
                                 /// {{comment}}
                                 public C() { }

                                 /// {{comment}}
                                 ~C() { }

                                 /// {{comment}}
                                 public void Method() { }

                                 /// {{comment}}
                                 public int Property { get; set; }

                                 /// {{comment}}
                                 public int this[int a] => a;

                                 /// {{comment}}
                                 public int First, Second;

                                 /// {{comment}}
                                 public event System.Action Raised;

                                 /// {{comment}}
                                 public static C operator +(C a, C b) => a;

                                 /// {{comment}}
                                 public static implicit operator int(C a) => 0;

                                 /// {{comment}}
                                 public delegate void Handler();

                                 /// {{comment}}
                                 public enum Kind
                                 {
                                     /// {{comment}}
                                     None
                                 }

                                 /// {{comment}}
                                 public class Nested
                                 {
                                     /// {{comment}}
                                     public struct Inner
                                     {
                                         /// {{comment}}
                                         public void Method() { }
                                     }
                                 }

                                 /// {{comment}}
                                 public partial class Parts { }

                                 /// {{comment}}
                                 public partial class Parts { }
                                 """,
                   "RH8104" => $$"""
                                 /// {{comment}}
                                 public C(int a) { }

                                 /// {{comment}}
                                 public void Method(int a) { }

                                 /// {{comment}}
                                 public int this[int a] => a;

                                 /// {{comment}}
                                 public static C operator +(C a, C b) => a;

                                 /// {{comment}}
                                 public static implicit operator int(C a) => 0;

                                 /// {{comment}}
                                 public delegate void Handler(int a);

                                 /// {{comment}}
                                 public class Nested(int a)
                                 {
                                     /// {{comment}}
                                     public void Method(int a) { }
                                 }
                                 """,
                   "RH8106" => $$"""
                                 /// {{comment}}
                                 public int Method() => 0;

                                 /// {{comment}}
                                 public static C operator +(C a, C b) => a;

                                 /// {{comment}}
                                 public static implicit operator int(C a) => 0;

                                 /// {{comment}}
                                 public delegate int Handler();

                                 public class Nested
                                 {
                                     /// {{comment}}
                                     public int Method() => 0;
                                 }
                                 """,
                   "RH8111" => $$"""
                                 /// {{comment}}
                                 public void Method<T>() { }

                                 /// {{comment}}
                                 public delegate void Handler<T>();

                                 /// {{comment}}
                                 public class Nested<T>
                                 {
                                     /// {{comment}}
                                     public void Method<T1>() { }
                                 }
                                 """,
                   _ => throw new ArgumentOutOfRangeException(nameof(diagnosticId))
               };
    }

    /// <summary>
    /// Gets an extension declaration with the comment on itself for the rule that checks extension declarations, and on its member
    /// for every other rule
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule</param>
    /// <param name="comment">Content of the documentation comment</param>
    /// <param name="methodName">Name of the member</param>
    /// <returns>The extension declaration</returns>
    private static string GetExtension(string diagnosticId, string comment, string methodName)
    {
        const string withText = "<summary>Text</summary>";
        var isExtensionChecked = diagnosticId == "RH8031";
        var extensionComment = isExtensionChecked ? comment : withText;
        var memberComment = isExtensionChecked ? withText : comment;

        return $$"""
                 /// {{extensionComment}}
                 extension(string value)
                 {
                     /// {{memberComment}}
                     public int {{methodName}}<T>(int a) => a;
                 }
                 """;
    }

    /// <summary>
    /// Marks a comment as reported when the rule reports the comment itself, not a name in the declaration below it
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule</param>
    /// <param name="comment">Content of the documentation comment</param>
    /// <returns>The comment of a property or indexer</returns>
    private static string GetPropertyComment(string diagnosticId, string comment)
    {
        return diagnosticId == "RH8306" ? $"{{|RH8306:{comment}|}}" : comment;
    }

    /// <summary>
    /// Removes the marks of all diagnostics, for the copy of a source that stands in a part with the GeneratedCode attribute
    /// </summary>
    /// <param name="source">Source with marked diagnostics</param>
    /// <returns>The source without marks</returns>
    private static string RemoveMarks(string source)
    {
        return Regex.Replace(source,
                             @"\{\|RH\d{4}:(?<text>[^|]*)\|\}",
                             "${text}",
                             RegexOptions.None,
                             Regex.InfiniteMatchTimeout);
    }

    /// <summary>
    /// Gets a source that holds a marked part and two hand-written ones of a type three times, each in a namespace of its own: with the
    /// marked part in front of, between, and behind the hand-written ones
    /// </summary>
    /// <param name="markedPart">Part with the GeneratedCode attribute</param>
    /// <param name="firstPart">First hand-written part</param>
    /// <param name="secondPart">Second hand-written part</param>
    /// <returns>The source</returns>
    private static string GetPartsInEveryOrder(string markedPart, string firstPart, string secondPart)
    {
        return $$"""
                 using System.CodeDom.Compiler;

                 namespace InFront
                 {
                 {{markedPart}}

                 {{firstPart}}

                 {{secondPart}}
                 }

                 namespace Between
                 {
                 {{firstPart}}

                 {{markedPart}}

                 {{secondPart}}
                 }

                 namespace Behind
                 {
                 {{firstPart}}

                 {{secondPart}}

                 {{markedPart}}
                 }
                 """;
    }

    /// <summary>
    /// Gets members that every rule but those for extension declarations reports, with the marks of the diagnostics. The method without
    /// text carries an attribute of its own
    /// </summary>
    /// <param name="prefix">Prefix of the names</param>
    /// <returns>The members</returns>
    private static string GetReportedMembers(string prefix)
    {
        return $$"""
                 /// {|RH8030:<summary></summary>|}
                 /// {|RH8111:<typeparam name="T1"></typeparam>|}
                 /// {|RH8104:<param name="b"></param>|}
                 /// {|RH8106:<returns></returns>|}
                 [System.Obsolete]
                 public int {{prefix}}WithoutText<T1>(int b) => 0;

                 /// <summary>Text</summary>
                 public int {{prefix}}Undescribed<{|RH8108:T1|}>(int {|RH8101:b|}) => 0;

                 /// {|RH8306:<summary>Gets value</summary>|}
                 public int {{prefix}}Property => 0;
                 """;
    }

    /// <summary>
    /// Gets two extension declarations that every rule for extension declarations reports, with the marks of the diagnostics
    /// </summary>
    /// <returns>The extension declarations</returns>
    private static string GetReportedExtensions()
    {
        return """
               /// {|RH8031:<summary></summary>|}
               extension<{|RH8033:T|}>(T[] {|RH8032:values|}) { }

               {|RH8031:extension|}(string value) { }
               """;
    }

    /// <summary>
    /// Verifies that the parts of a nested type count as hand-written next to the given part of the outer type
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="markedPart">The marked part of the outer type, or an empty text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyPartOfNestedTypeCounts(string diagnosticId, string markedPart)
    {
        var source = $$"""
                       public partial class Outer
                       {
                           /// <summary>Text</summary>
                           public partial class Generic<{|RH8108:T|}> { }

                           /// <summary>Text</summary>
                           public partial class Documented { }

                           public partial class {|RH8001:Undocumented|} { }

                           /// <remarks>a & b</remarks>
                           public partial class {|RH8001:Malformed|}<{|RH8108:T|}> { }

                           /// <remarks>a & b</remarks>
                           public partial class {|RH8001:EmptySummary|} { }

                           /// <remarks>a & b</remarks>
                           public partial class {|RH8001:IncludedSummary|} { }

                           /// <summary>Text</summary>
                           public partial union Figure { }

                           public partial union {|RH8035:Shape|} { }

                           /// <summary>Text</summary>
                           private partial union HiddenFigure { }

                           private partial union {|RH8036:HiddenShape|} { }
                       }

                       {{markedPart}}

                       /// <summary>Outer</summary>
                       public partial class Outer
                       {
                           /// <summary>Text</summary>
                           public partial class Generic<T> { }

                           public partial class Documented { }

                           public partial class Undocumented { }

                           /// <summary>Text</summary>
                           /// <typeparam name="T">Element</typeparam>
                           /// <param name="a">A</param>
                           public partial class Malformed<T>(int {|RH8101:a|}) { }

                           /// <summary></summary>
                           public partial class EmptySummary { }

                           /// <include file='docs.xml' path='doc/empty/*'/>
                           public partial class IncludedSummary { }

                           public partial union Figure(int, string);

                           public partial union Shape(int, string);

                           private partial union HiddenFigure(int, string);

                           private partial union HiddenShape(int, string);
                       }
                       """;

        await VerifyRule(diagnosticId, source, documentation: "<doc><empty><summary></summary></empty></doc>");
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the specification example: a part that carries the GeneratedCode attribute neither documents the type nor is
    /// reported
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8001")]
    [DataRow("RH8108")]
    [Requirement("SHARED-DOC-026")]
    public async Task VerifySpecificationExamplePartWithGeneratedCodeAttributeDoesNotCount(string diagnosticId)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              public partial class {|RH8001:A|}
                              {
                              }

                              /// <summary>
                              /// Generated
                              /// </summary>
                              [GeneratedCode("Generator", "1.0")]
                              public partial class A
                              {
                              }

                              /// <summary>
                              /// Documented
                              /// </summary>
                              public partial class B<{|RH8108:T|}>
                              {
                              }

                              /// <typeparam name="T">Generated</typeparam>
                              [GeneratedCode("Generator", "1.0")]
                              public partial class B<T>
                              {
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that a part that carries the GeneratedCode attribute is skipped in front of, between, and behind the hand-
    /// written parts, that its malformed XML changes nothing, and that its modifiers count
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8001")]
    [DataRow("RH8002")]
    [Requirement("SHARED-DOC-026")]
    [Requirement("SHARED-DOC-002")]
    public async Task VerifyPartWithGeneratedCodeAttributeInEveryPosition(string diagnosticId)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              /// <summary>Outer</summary>
                              public class Outer
                              {
                                  [GeneratedCode("Generator", "1.0")]
                                  public partial class First { }

                                  public partial class {|RH8001:First|} { }

                                  public partial class First { }

                                  public partial class {|RH8001:Middle|} { }

                                  /// <summary>Middle</summary>
                                  [GeneratedCode("Generator", "1.0")]
                                  public partial class Middle { }

                                  public partial class Middle { }

                                  /// <remarks>Last</remarks>
                                  partial class {|RH8001:Last|} { }

                                  partial class Last { }

                                  /// <summary>a & b</summary>
                                  [GeneratedCode("Generator", "1.0")]
                                  public partial class Last { }

                                  /// <summary>Settings</summary>
                                  public partial class Settings { }

                                  [GeneratedCode("Generator", "1.0")]
                                  public partial class Settings { }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that an empty summary stays reported when no comment that counts on another hand-written part is malformed
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    public async Task VerifyEmptySummaryIsReportedWithoutMalformedHandWrittenPart(string diagnosticId)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              /// {|RH8030:<summary></summary>|}
                              public partial class Intact { }

                              /// <remarks>a and b</remarks>
                              public partial class Intact { }

                              /// {|RH8030:<summary></summary>|}
                              public partial class Undocumented { }

                              public partial class Undocumented { }

                              /// {|RH8030:<summary></summary>|}
                              public partial class Ignored { }

                              /// <remarks>a & b</remarks>
                              // Note
                              /// <remarks>Second</remarks>
                              public partial class Ignored { }

                              /// {|RH8030:<summary></summary>|}
                              public partial class Generated { }

                              /// <remarks>a & b</remarks>
                              [GeneratedCode("Generator", "1.0")]
                              public partial class Generated { }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that malformed XML on a part with the GeneratedCode attribute changes nothing for the parameters of a primary
    /// constructor: the inheritdoc and param elements of the hand-written parts count, and only an undescribed one is reported
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [Requirement("RH8101-001")]
    public async Task VerifyMalformedPartWithGeneratedCodeAttributeChangesNothingForPrimaryConstructor(string diagnosticId)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              /// <summary>Base</summary>
                              /// <param name="a">A</param>
                              public class Base(int a) { }

                              /// <inheritdoc/>
                              public partial class First(int a) : Base(a) { }

                              /// <remarks>a & b</remarks>
                              [GeneratedCode("Generator", "1.0")]
                              public partial class First { }

                              /// <summary>Second</summary>
                              /// <param name="a">A</param>
                              public partial class Second(int a) : Base(a) { }

                              /// <remarks>a & b</remarks>
                              [GeneratedCode("Generator", "1.0")]
                              public partial class Second { }

                              /** <remarks>a & b</remarks> */
                              [GeneratedCode("Generator", "1.0")]
                              public partial record struct InFront { }

                              /// <param name="first">First</param>
                              public partial record struct InFront(int first, int {|RH8101:second|}, int third) { }

                              /// <param name="third">Third</param>
                              public partial record struct InFront { }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that a malformed hand-written part still discards the documentation of a primary constructor when a generated
    /// part is malformed as well, whichever of the two is written first
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [Requirement("RH8101-001")]
    public async Task VerifyMalformedHandWrittenPartNextToMalformedGeneratedPartIsStillReported(string diagnosticId)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              /// <inheritdoc/>
                              public partial class GeneratedFirst(int {|RH8101:a|}) { }

                              /// <remarks>a & b</remarks>
                              [GeneratedCode("Generator", "1.0")]
                              public partial class GeneratedFirst { }

                              /// <remarks>a & b</remarks>
                              public partial class GeneratedFirst { }

                              /// <param name="a">A</param>
                              public partial class HandWrittenFirst(int {|RH8101:a|}) { }

                              /// <remarks>a & b</remarks>
                              public partial class HandWrittenFirst { }

                              /// <remarks>a & b</remarks>
                              [GeneratedCode("Generator", "1.0")]
                              public partial class HandWrittenFirst { }

                              /// <inheritdoc/>
                              /// <remarks>a & b</remarks>
                              public partial class SamePart(int {|RH8101:a|}) { }

                              /// <remarks>a & b</remarks>
                              [GeneratedCode("Generator", "1.0")]
                              public partial class SamePart { }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that what a well-formed generated part describes keeps counting for the parameters of a primary constructor
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    public async Task VerifyWellFormedGeneratedPartKeepsCountingForPrimaryConstructor(string diagnosticId)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              /// <summary>Described</summary>
                              public partial class Described(int a, int {|RH8101:b|}) { }

                              /// <param name="a">A</param>
                              [GeneratedCode("Generator", "1.0")]
                              public partial class Described { }

                              /// <summary>Inherited</summary>
                              public partial class Inherited(int a) { }

                              /// <inheritdoc/>
                              [GeneratedCode("Generator", "1.0")]
                              public partial class Inherited { }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that a malformed generated part describes nothing itself: its own inheritdoc and param elements do not count
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    public async Task VerifyElementsInMalformedGeneratedPartDoNotCountForPrimaryConstructor(string diagnosticId)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              /// <summary>Described</summary>
                              public partial class Described(int {|RH8101:a|}) { }

                              /// <param name="a">a & b</param>
                              [GeneratedCode("Generator", "1.0")]
                              public partial class Described { }

                              /// <summary>Inherited</summary>
                              public partial class Inherited(int {|RH8101:a|}) { }

                              /// <inheritdoc/>
                              /// <remarks>a & b</remarks>
                              [GeneratedCode("Generator", "1.0")]
                              public partial class Inherited { }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the specification example: a union is not judged when its generated part holds a parameter element,
    /// whatever makes the part generated, and that it is reported when the generated part holds another element
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8035")]
    [Requirement("SHARED-DOC-019")]
    [Requirement("SHARED-DOC-026")]
    public async Task VerifyUnionWithParameterElementInGeneratedPartIsNotJudged(string diagnosticId)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              public partial union Shape(int, string);

                              /// <param name="value">Value</param>
                              [GeneratedCode("Generator", "1.0")]
                              public partial union Shape { }

                              public partial union {|RH8035:Remarks|}(int, string);

                              /// <remarks>Remarks</remarks>
                              [GeneratedCode("Generator", "1.0")]
                              public partial union Remarks { }

                              public partial union OtherFile(int, string);

                              public partial union {|RH8035:OtherFileRemarks|}(int, string);
                              """;

        const string generatedParts = """
                                      // <auto-generated/>
                                      /// <param name="value">Value</param>
                                      public partial union OtherFile { }

                                      /// <remarks>Remarks</remarks>
                                      public partial union OtherFileRemarks { }
                                      """;

        await VerifyRule(diagnosticId, source, otherSource: ("/0/Test1.cs", generatedParts));
    }

    /// <summary>
    /// Verifies that an element without text is not reported on a part that carries the GeneratedCode attribute, whichever part is
    /// written first, while the same element on the hand-written part next to it is
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="element">Element without text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(ElementsWithoutText))]
    [Requirement("SHARED-DIAG-001")]
    [Requirement("SHARED-DOC-026")]
    public async Task VerifyElementWithoutTextOnPartWithGeneratedCodeAttributeIsNotReported(string diagnosticId, string element)
    {
        var source = $$"""
                       using System.CodeDom.Compiler;

                       /// <remarks>Remarks</remarks>
                       public partial class Behind<T>(int a) { }

                       /// {{element}}
                       [GeneratedCode("Generator", "1.0")]
                       public partial class Behind<T> { }

                       /// {{element}}
                       [GeneratedCode("Generator", "1.0")]
                       public partial class InFront<T> { }

                       /// <remarks>Remarks</remarks>
                       public partial class InFront<T>(int a) { }

                       /// {|{{diagnosticId}}:{{element}}|}
                       public partial class Both<T>(int a) { }

                       /// {{element}}
                       [GeneratedCode("Generator", "1.0")]
                       public partial class Both<T> { }
                       """;

        await VerifyRule(diagnosticId, source, documentation: DocumentationWithoutText);
    }

    /// <summary>
    /// Verifies that an element without text is reported on a hand-written part next to one that carries the GeneratedCode attribute,
    /// and on each part when none carries it
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="element">Element without text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(ElementsWithoutText))]
    [Requirement("RH8030-001")]
    [Requirement("RH8030-003")]
    [Requirement("RH8104-001")]
    [Requirement("RH8111-001")]
    public async Task VerifyElementWithoutTextOnHandWrittenPartIsReported(string diagnosticId, string element)
    {
        var source = $$"""
                       using System.CodeDom.Compiler;

                       /// {|{{diagnosticId}}:{{element}}|}
                       public partial class HandWritten<T>(int a) { }

                       /// <summary>Text</summary>
                       /// <typeparam name="T">Text</typeparam>
                       /// <param name="a">Text</param>
                       [GeneratedCode("Generator", "1.0")]
                       public partial class HandWritten<T> { }

                       /// <remarks>Remarks</remarks>
                       public partial class Unmarked<T>(int a) { }

                       /// {|{{diagnosticId}}:{{element}}|}
                       public partial class Unmarked<T> { }

                       /// {|{{diagnosticId}}:{{element}}|}
                       public partial class Each<T>(int a) { }

                       /// {|{{diagnosticId}}:{{element}}|}
                       public partial class Each<T> { }
                       """;

        await VerifyRule(diagnosticId, source, documentation: DocumentationWithoutText);
    }

    /// <summary>
    /// Verifies for every other kind of partial type that a summary without text is reported on the hand-written part and not on the
    /// one that carries the GeneratedCode attribute
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [Requirement("SHARED-DIAG-001")]
    [Requirement("SHARED-DOC-026")]
    public async Task VerifySummaryWithoutTextOnPartWithGeneratedCodeAttributeOfEveryKindIsNotReported(string diagnosticId)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              /// {|RH8030:<summary></summary>|}
                              public partial struct S { }

                              /// <summary></summary>
                              [GeneratedCode("Generator", "1.0")]
                              public partial struct S { }

                              /// {|RH8030:<summary></summary>|}
                              public partial interface I { }

                              /// <summary></summary>
                              [GeneratedCode("Generator", "1.0")]
                              public partial interface I { }

                              /// {|RH8030:<summary></summary>|}
                              public partial record R { }

                              /// <summary></summary>
                              [GeneratedCode("Generator", "1.0")]
                              public partial record R { }

                              /// {|RH8030:<summary></summary>|}
                              public partial record struct V { }

                              /// <summary></summary>
                              [GeneratedCode("Generator", "1.0")]
                              public partial record struct V { }

                              /// {|RH8030:<summary></summary>|}
                              public partial union U(int, string);

                              /// <summary></summary>
                              [GeneratedCode("Generator", "1.0")]
                              public partial union U { }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that an element without text is not reported on a member or a nested type inside a part that carries the GeneratedCode
    /// attribute, while the same code is reported in a hand-written part next to one that carries it
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="element">Element without text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(MemberElementsWithoutText))]
    [Requirement("SHARED-DIAG-001")]
    [Requirement("RH8030-001")]
    [Requirement("RH8030-003")]
    [Requirement("RH8104-001")]
    [Requirement("RH8106-001")]
    [Requirement("RH8111-001")]
    public async Task VerifyElementWithoutTextInsidePartWithGeneratedCodeAttributeIsNotReported(string diagnosticId, string element)
    {
        var markedElement = $"{{|{diagnosticId}:{element}|}}";
        var source = $$"""
                       using System.CodeDom.Compiler;

                       namespace InMarkedPart
                       {
                           public partial class C { }

                           [GeneratedCode("Generator", "1.0")]
                           public partial class C
                           {
                               {{GetMembers(diagnosticId, element)}}
                           }
                       }

                       namespace InHandWrittenPart
                       {
                           public partial class C
                           {
                               {{GetMembers(diagnosticId, markedElement)}}
                           }

                           [GeneratedCode("Generator", "1.0")]
                           public partial class C { }
                       }
                       """;

        await VerifyRule(diagnosticId, source, documentation: DocumentationWithoutText);
    }

    /// <summary>
    /// Verifies that a part of a nested type is not reported when it lies in a part of the outer type that carries the GeneratedCode
    /// attribute, or carries it itself in a hand-written part, while the hand-written part next to it is
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="element">Element without text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(ElementsWithoutText))]
    [Requirement("SHARED-DIAG-001")]
    [Requirement("SHARED-DOC-026")]
    [Requirement("RH8030-001")]
    [Requirement("RH8030-003")]
    [Requirement("RH8104-001")]
    [Requirement("RH8111-001")]
    public async Task VerifyElementWithoutTextOnPartOfNestedTypeIsReportedOnlyInHandWrittenPart(string diagnosticId, string element)
    {
        var markedElement = $"{{|{diagnosticId}:{element}|}}";
        var source = $$"""
                       using System.CodeDom.Compiler;

                       public partial class MarkedOuterPart
                       {
                           /// {{markedElement}}
                           public partial class Nested<T>(int a) { }
                       }

                       [GeneratedCode("Generator", "1.0")]
                       public partial class MarkedOuterPart
                       {
                           /// {{element}}
                           public partial class Nested<T>
                           {
                               /// {{element}}
                               public void Method<T1>(int a) { }
                           }
                       }

                       public partial class MarkedNestedPart
                       {
                           /// {{markedElement}}
                           public partial class Nested<T>(int a)
                           {
                               /// {{markedElement}}
                               public void HandWritten<T1>(int a) { }
                           }

                           /// {{element}}
                           [GeneratedCode("Generator", "1.0")]
                           public partial class Nested<T>
                           {
                               /// {{element}}
                               public void Method<T1>(int a) { }
                           }
                       }
                       """;

        await VerifyRule(diagnosticId, source, documentation: DocumentationWithoutText);
    }

    /// <summary>
    /// Verifies that an element without text is not reported on an extension declaration, or on its member, inside a part that carries
    /// the GeneratedCode attribute, while the same code in a hand-written part is, also when both parts hold the declaration
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="element">Element without text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(ExtensionElementsWithoutText))]
    [Requirement("SHARED-DIAG-001")]
    [Requirement("RH8030-001")]
    [Requirement("RH8030-003")]
    [Requirement("RH8031-002")]
    [Requirement("RH8104-001")]
    [Requirement("RH8106-001")]
    [Requirement("RH8111-001")]
    public async Task VerifyElementWithoutTextOnExtensionInsidePartWithGeneratedCodeAttributeIsNotReported(string diagnosticId, string element)
    {
        var markedElement = $"{{|{diagnosticId}:{element}|}}";
        var source = $$"""
                       using System.CodeDom.Compiler;

                       public static partial class InMarkedPart { }

                       [GeneratedCode("Generator", "1.0")]
                       public static partial class InMarkedPart
                       {
                           {{GetExtension(diagnosticId, element, "Method")}}
                       }

                       public static partial class InHandWrittenPart
                       {
                           {{GetExtension(diagnosticId, markedElement, "Method")}}
                       }

                       [GeneratedCode("Generator", "1.0")]
                       public static partial class InHandWrittenPart { }

                       public static partial class InBothParts
                       {
                           {{GetExtension(diagnosticId, markedElement, "HandWritten")}}
                       }

                       [GeneratedCode("Generator", "1.0")]
                       public static partial class InBothParts
                       {
                           {{GetExtension(diagnosticId, element, "Method")}}
                       }
                       """;

        await VerifyRule(diagnosticId, source, documentation: DocumentationWithoutText);
    }

    /// <summary>
    /// Verifies that no rule that asks for text, or for the parameter of an extension declaration, reports a type, a member, a nested type,
    /// or an extension declaration in the parts that carry the GeneratedCode attribute, when each has every element without text at once
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [DataRow("RH8031")]
    [DataRow("RH8032")]
    [DataRow("RH8104")]
    [DataRow("RH8106")]
    [DataRow("RH8111")]
    [Requirement("SHARED-DIAG-001")]
    [Requirement("SHARED-DOC-026")]
    public async Task VerifyDeclarationsWithoutTextInPartsWithGeneratedCodeAttributeAreNotReported(string diagnosticId)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              /// <summary>Buffer</summary>
                              /// <typeparam name="T">Element</typeparam>
                              /// <param name="size">Size</param>
                              public partial class Buffer<T>(int size) { }

                              /// <summary></summary>
                              /// <typeparam name="T"></typeparam>
                              /// <param name="size"></param>
                              [GeneratedCode("Generator", "1.0")]
                              public partial class Buffer<T>
                              {
                                  /// <summary></summary>
                                  /// <typeparam name="TItem"></typeparam>
                                  /// <param name="start"></param>
                                  /// <returns></returns>
                                  public int Count<TItem>(int start) => 0;

                                  /// <summary></summary>
                                  public class Entry { }
                              }

                              /// <summary>Extensions</summary>
                              public static partial class Extensions { }

                              [GeneratedCode("Generator", "1.0")]
                              public static partial class Extensions
                              {
                                  /// <summary></summary>
                                  extension(string value) { }

                                  /// <include file='empty.xml' path='doc/*'/>
                                  extension(int value) { }
                              }
                              """;

        await VerifyRule(diagnosticId,
                         source,
                         configure: static test => test.SolutionTransforms.Add(CreateIncludedDocumentationTransform("empty.xml",
                                                                                                                    "<doc><summary></summary></doc>")));
    }

    /// <summary>
    /// Verifies that nothing is reported on a member or a nested type inside a part that carries the GeneratedCode attribute, while the
    /// same code in a hand-written part next to one that carries it is reported
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comment">Comment of the declarations</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(ReportedMemberComments))]
    [Requirement("SHARED-DIAG-001")]
    [Requirement("RH8101-001")]
    [Requirement("RH8108-001")]
    [Requirement("RH8306-001")]
    public async Task VerifyMembersInsidePartWithGeneratedCodeAttributeAreNotReported(string diagnosticId, string comment)
    {
        var propertyComment = GetPropertyComment(diagnosticId, comment);

        var members = $$"""
                        /// {{comment}}
                        public C(int {|RH8101:a|}) { }

                        /// {{comment}}
                        public void Method<{|RH8108:T|}>(int {|RH8101:a|}) { }

                        /// {{propertyComment}}
                        public int Property { get; set; }

                        /// {{propertyComment}}
                        public int this[int {|RH8101:a|}] => 0;

                        /// {{comment}}
                        public static C operator +(C {|RH8101:a|}, C {|RH8101:b|}) => null;

                        /// {{comment}}
                        public static implicit operator int(C {|RH8101:a|}) => 0;

                        /// {{comment}}
                        public delegate void Handler<{|RH8108:T|}>(int {|RH8101:a|});

                        /// {{comment}}
                        public class Nested<{|RH8108:T|}>(int {|RH8101:a|})
                        {
                            /// {{comment}}
                            public record struct Inner<{|RH8108:T1|}>(int {|RH8101:a|})
                            {
                                /// {{comment}}
                                public void Method<{|RH8108:T2|}>(int {|RH8101:a|}) { }

                                /// {{propertyComment}}
                                public int Property => 0;
                            }
                        }

                        /// {{comment}}
                        public interface INested<{|RH8108:T|}>
                        {
                            /// {{comment}}
                            void Method<{|RH8108:T1|}>(int {|RH8101:a|});

                            /// {{propertyComment}}
                            int Property { get; }
                        }

                        /// {{comment}}
                        public partial class Parts<{|RH8108:T|}>(int {|RH8101:a|}) { }

                        /// {{comment}}
                        public partial class Parts<T> { }
                        """;

        var source = $$"""
                       using System.CodeDom.Compiler;

                       namespace InMarkedPart
                       {
                           public partial class C { }

                           [GeneratedCode("Generator", "1.0")]
                           public partial class C
                           {
                               {{RemoveMarks(members)}}
                           }
                       }

                       namespace InHandWrittenPart
                       {
                           public partial class C
                           {
                               {{members}}
                           }

                           [GeneratedCode("Generator", "1.0")]
                           public partial class C { }
                       }
                       """;

        await VerifyRule(diagnosticId, source, documentation: DocumentationInOtherCasing);
    }

    /// <summary>
    /// Verifies that the parameters of a primary constructor and the type parameters are not reported on the part that carries the
    /// GeneratedCode attribute, whichever part is written first and also when a hand-written part is malformed, while those on the
    /// hand-written part are
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comment">Comment of the declarations</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101", "<summary>Text</summary>")]
    [DataRow("RH8101", "<PARAM name=\"a\">Text</PARAM>")]
    [DataRow("RH8108", "<summary>Text</summary>")]
    [DataRow("RH8108", "<TYPEPARAM name=\"T\">Text</TYPEPARAM>")]
    [Requirement("SHARED-DIAG-001")]
    [Requirement("SHARED-DOC-026")]
    [Requirement("RH8101-001")]
    public async Task VerifyParametersOnPartWithGeneratedCodeAttributeAreNotReported(string diagnosticId, string comment)
    {
        var source = $$"""
                       using System.CodeDom.Compiler;

                       /// {{comment}}
                       [GeneratedCode("Generator", "1.0")]
                       public partial class InFront<T>(int a, int b, int c) { }

                       /// <summary>Text</summary>
                       public partial class InFront<{|RH8108:T|}> { }

                       /// <summary>Text</summary>
                       public partial struct Behind<{|RH8108:T|}> { }

                       /// {{comment}}
                       [GeneratedCode("Generator", "1.0")]
                       public partial struct Behind<T>(int a) { }

                       public partial record WithoutComment<T> { }

                       /// {{comment}}
                       [GeneratedCode("Generator", "1.0")]
                       public partial record WithoutComment<T>(int a) { }

                       /// {{comment}}
                       [GeneratedCode("Generator", "1.0")]
                       public partial record struct Malformed<T>(int a) { }

                       /// <remarks>a & b</remarks>
                       public partial record struct Malformed<{|RH8108:T|}> { }

                       /// {{comment}}
                       public partial class HandWritten<{|RH8108:T|}>(int {|RH8101:a|}, int {|RH8101:b|}) { }

                       /// {{comment}}
                       [GeneratedCode("Generator", "1.0")]
                       public partial class HandWritten<T> { }
                       """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that a part of a nested type and its members are not reported when the part lies in a part of the outer type that carries
    /// the GeneratedCode attribute, or carries it itself in a hand-written part, while the hand-written part next to it is
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comment">Comment of the declarations</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(ReportedMemberComments))]
    [Requirement("SHARED-DIAG-001")]
    [Requirement("SHARED-DOC-026")]
    [Requirement("RH8101-001")]
    [Requirement("RH8108-001")]
    [Requirement("RH8306-001")]
    public async Task VerifyPartOfNestedTypeIsReportedOnlyInHandWrittenPart(string diagnosticId, string comment)
    {
        var propertyComment = GetPropertyComment(diagnosticId, comment);

        var source = $$"""
                       using System.CodeDom.Compiler;

                       public partial class MarkedOuterPart
                       {
                           /// {{comment}}
                           public partial class Nested<{|RH8108:T|}>
                           {
                               /// {{comment}}
                               public void HandWritten<{|RH8108:T1|}>(int {|RH8101:a|}) { }

                               /// {{propertyComment}}
                               public int HandWrittenProperty => 0;
                           }
                       }

                       [GeneratedCode("Generator", "1.0")]
                       public partial class MarkedOuterPart
                       {
                           /// {{comment}}
                           public partial class Nested<T>(int a)
                           {
                               /// {{comment}}
                               public void Method<T1>(int a) { }

                               /// {{comment}}
                               public int Property => 0;
                           }
                       }

                       public partial class MarkedNestedPart
                       {
                           /// {{comment}}
                           [GeneratedCode("Generator", "1.0")]
                           public partial class Nested<T>(int a)
                           {
                               /// {{comment}}
                               public void Method<T1>(int a) { }

                               /// {{comment}}
                               public int Property => 0;
                           }

                           /// {{comment}}
                           public partial class Nested<{|RH8108:T|}>
                           {
                               /// {{comment}}
                               public void HandWritten<{|RH8108:T1|}>(int {|RH8101:a|}) { }

                               /// {{propertyComment}}
                               public int HandWrittenProperty => 0;
                           }
                       }
                       """;

        await VerifyRule(diagnosticId, source, documentation: DocumentationInOtherCasing);
    }

    /// <summary>
    /// Verifies that of a partial member whose parts stand in a hand-written part and in one that carries the GeneratedCode attribute,
    /// only the part in the hand-written one is reported, whether it is the defining or the implementing part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comment">Comment of the declarations</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(ReportedMemberComments))]
    [Requirement("SHARED-DIAG-001")]
    [Requirement("RH8101-001")]
    [Requirement("RH8108-001")]
    [Requirement("RH8306-001")]
    public async Task VerifyPartOfPartialMemberIsReportedOnlyInHandWrittenPart(string diagnosticId, string comment)
    {
        var propertyComment = GetPropertyComment(diagnosticId, comment);

        var definingParts = $$"""
                              /// {{comment}}
                              public partial void Method<{|RH8108:T|}>(int {|RH8101:a|});

                              /// {{propertyComment}}
                              public partial int Property { get; }

                              /// {{propertyComment}}
                              public partial int this[int {|RH8101:a|}] { get; }
                              """;

        var implementingParts = $$"""
                                  /// {{comment}}
                                  public partial void Method<{|RH8108:T|}>(int {|RH8101:a|}) { }

                                  /// {{propertyComment}}
                                  public partial int Property => 0;

                                  /// {{propertyComment}}
                                  public partial int this[int {|RH8101:a|}] => 0;
                                  """;

        var source = $$"""
                       using System.CodeDom.Compiler;

                       public partial class ImplementedInMarkedPart
                       {
                           {{definingParts}}
                       }

                       [GeneratedCode("Generator", "1.0")]
                       public partial class ImplementedInMarkedPart
                       {
                           {{RemoveMarks(implementingParts)}}
                       }

                       [GeneratedCode("Generator", "1.0")]
                       public partial class DefinedInMarkedPart
                       {
                           {{RemoveMarks(definingParts)}}
                       }

                       public partial class DefinedInMarkedPart
                       {
                           {{implementingParts}}
                       }
                       """;

        await VerifyRule(diagnosticId, source, documentation: DocumentationInOtherCasing);
    }

    /// <summary>
    /// Verifies that nothing is reported on an extension declaration, or on its members, inside a part that carries the GeneratedCode
    /// attribute, while the same code in a hand-written part is, also when both parts hold the declaration
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comment">Comment of the declarations</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(ReportedExtensionComments))]
    [Requirement("SHARED-DIAG-001")]
    [Requirement("RH8032-001")]
    [Requirement("RH8033-001")]
    [Requirement("RH8101-001")]
    [Requirement("RH8108-001")]
    [Requirement("RH8306-001")]
    public async Task VerifyExtensionInsidePartWithGeneratedCodeAttributeIsNotReported(string diagnosticId, string comment)
    {
        var propertyComment = GetPropertyComment(diagnosticId, comment);

        var extension = $$"""
                          /// {{comment}}
                          extension<{|RH8033:T|}>(T[] {|RH8032:values|})
                          {
                              /// {{comment}}
                              public int Method<{|RH8108:T1|}>(int {|RH8101:a|}) => 0;

                              /// {{propertyComment}}
                              public int Property => 0;
                          }
                          """;

        var source = $$"""
                       using System.CodeDom.Compiler;

                       public static partial class InMarkedPart { }

                       [GeneratedCode("Generator", "1.0")]
                       public static partial class InMarkedPart
                       {
                           {{RemoveMarks(extension)}}
                       }

                       public static partial class InHandWrittenPart
                       {
                           {{extension}}
                       }

                       [GeneratedCode("Generator", "1.0")]
                       public static partial class InHandWrittenPart { }

                       public static partial class InBothParts
                       {
                           {{extension}}
                       }

                       [GeneratedCode("Generator", "1.0")]
                       public static partial class InBothParts
                       {
                           /// {{comment}}
                           extension<T>(T[] values)
                           {
                               /// {{comment}}
                               public int OtherMethod<T1>(int a) => 0;

                               /// {{comment}}
                               public int OtherProperty => 0;
                           }
                       }
                       """;

        await VerifyRule(diagnosticId, source, documentation: DocumentationInOtherCasing);
    }

    /// <summary>
    /// Verifies that the keyword of an extension declaration without a summary is not reported inside a part that carries the GeneratedCode
    /// attribute, while the same declaration in a hand-written part is, also when both parts hold it
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comment">Comment of the declarations</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8031", "// No documentation")]
    [DataRow("RH8031", "/// <remarks>Remarks</remarks>")]
    [DataRow("RH8031", "/// <remarks>a & b</remarks>")]
    [DataRow("RH8031", "/// <Include file='docs.xml' path='doc/markup/*'/>")]
    [Requirement("SHARED-DIAG-001")]
    [Requirement("RH8031-001")]
    [Requirement("RH8031-003")]
    public async Task VerifyExtensionWithoutSummaryInsidePartWithGeneratedCodeAttributeIsNotReported(string diagnosticId, string comment)
    {
        var extension = $$"""
                          {{comment}}
                          {|RH8031:extension|}(string value) { }
                          """;

        var source = $$"""
                       using System.CodeDom.Compiler;

                       public static partial class InMarkedPart { }

                       [GeneratedCode("Generator", "1.0")]
                       public static partial class InMarkedPart
                       {
                           {{RemoveMarks(extension)}}
                       }

                       public static partial class InHandWrittenPart
                       {
                           {{extension}}
                       }

                       [GeneratedCode("Generator", "1.0")]
                       public static partial class InHandWrittenPart { }

                       public static partial class InBothParts
                       {
                           {{extension}}
                       }

                       [GeneratedCode("Generator", "1.0")]
                       public static partial class InBothParts
                       {
                           {{RemoveMarks(extension)}}
                       }
                       """;

        await VerifyRule(diagnosticId, source, documentation: SummaryWithoutText);
    }

    /// <summary>
    /// Verifies that no rule reports a parameter, an extension declaration, or the summary of a property in the parts that carry the
    /// GeneratedCode attribute, when one type holds all of them
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8031")]
    [DataRow("RH8032")]
    [DataRow("RH8033")]
    [DataRow("RH8101")]
    [DataRow("RH8108")]
    [DataRow("RH8306")]
    [Requirement("SHARED-DIAG-001")]
    public async Task VerifyParametersAndExtensionsInPartsWithGeneratedCodeAttributeAreNotReported(string diagnosticId)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              /// <summary>Service</summary>
                              public partial class Service { }

                              /// <remarks>Remarks</remarks>
                              [GeneratedCode("Generator", "1.0")]
                              public partial class Service(int size)
                              {
                                  /// <summary>Runs</summary>
                                  /// <PARAM name="value">Value</PARAM>
                                  public void Casing(int value) { }

                                  /// <summary>Runs</summary>
                                  /// <TYPEPARAM name="T">Element</TYPEPARAM>
                                  public void Generic<T>() { }

                                  /// <summary>Runs</summary>
                                  public void Missing<T>(int value) { }

                                  /// <summary>Ge<!-- c -->ts value</summary>
                                  public int Joined => 0;

                                  /// <summary>Gets the size</summary>
                                  public int Size => 0;
                              }

                              /// <summary>Extensions</summary>
                              public static partial class Extensions { }

                              [GeneratedCode("Generator", "1.0")]
                              public static partial class Extensions
                              {
                                  /// <summary>Arrays</summary>
                                  /// <TypeParam name="T">Element</TypeParam>
                                  /// <Param name="values">Values</Param>
                                  extension<T>(T[] values) { }

                                  /// <summary>Lists</summary>
                                  extension<T>(System.Collections.Generic.List<T> values) { }

                                  /// <Include file='docs.xml' path='doc/markup/*'/>
                                  /// <param name="value">Value</param>
                                  extension(string value) { }

                                  extension(long value) { }
                              }
                              """;

        await VerifyRule(diagnosticId, source, documentation: SummaryWithoutText);
    }

    /// <summary>
    /// Verifies that a part of a nested type in a part of the outer type that carries the GeneratedCode attribute
    /// neither documents the type nor is reported, and the hand-written part carries the report
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8001")]
    [DataRow("RH8108")]
    [Requirement("SHARED-DIAG-001")]
    [Requirement("SHARED-DOC-026")]
    public async Task VerifyPartOfNestedTypeInMarkedOuterPartDoesNotCount(string diagnosticId)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              [GeneratedCode("Generator", "1.0")]
                              public partial class Outer
                              {
                                  /// <summary>Text</summary>
                                  public partial class Generic<T> { }

                                  /// <summary>Text</summary>
                                  public partial class Documented { }

                                  public partial class Undocumented { }
                              }

                              /// <summary>Outer</summary>
                              public partial class Outer
                              {
                                  /// <summary>Text</summary>
                                  public partial class Generic<{|RH8108:T|}> { }

                                  public partial class {|RH8001:Documented|} { }

                                  public partial class {|RH8001:Undocumented|} { }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that a part of a nested union in a part of the outer type that carries the GeneratedCode attribute neither documents the
    /// union nor is reported, and the hand-written part carries the report
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="accessibility">Accessibility of the unions, which decides the rule that checks them</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8035", "public")]
    [DataRow("RH8036", "private")]
    [Requirement("SHARED-DIAG-001")]
    [Requirement("SHARED-DOC-026")]
    [Requirement("RH8035-002")]
    [Requirement("RH8036-002")]
    public async Task VerifyPartOfNestedUnionInMarkedOuterPartDoesNotCount(string diagnosticId, string accessibility)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              [GeneratedCode("Generator", "1.0")]
                              public partial class Outer
                              {
                                  /// <summary>Text</summary>
                                  public partial union Figure { }

                                  public partial union Shape { }
                              }

                              /// <summary>Outer</summary>
                              public partial class Outer
                              {
                                  public partial union {|RH8035:Figure|}(int, string);

                                  public partial union {|RH8035:Shape|}(int, string);
                              }
                              """;

        await VerifyRule(diagnosticId,
                         source.Replace("RH8035", diagnosticId, StringComparison.Ordinal)
                               .Replace("public partial union", $"{accessibility} partial union", StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies that a nested union is not judged when its part in a marked part of the outer type holds a parameter element, although
    /// that part does not count as documentation
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="accessibility">Accessibility of the unions, which decides the rule that checks them</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8035", "public")]
    [DataRow("RH8036", "private")]
    [Requirement("SHARED-DOC-019")]
    [Requirement("SHARED-DOC-026")]
    public async Task VerifyNestedUnionWithParameterElementInMarkedOuterPartIsNotJudged(string diagnosticId, string accessibility)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              [GeneratedCode("Generator", "1.0")]
                              public partial class Outer
                              {
                                  /// <param name="value">Value</param>
                                  public partial union Figure { }

                                  /// <remarks><paramref name="value"/></remarks>
                                  public partial union Shape { }
                              }

                              /// <summary>Outer</summary>
                              public partial class Outer
                              {
                                  public partial union Figure(int, string);

                                  /// <remarks>Text</remarks>
                                  public partial union Shape(int, string);
                              }
                              """;

        await VerifyRule(diagnosticId, source.Replace("public partial union", $"{accessibility} partial union", StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies that an empty summary of a nested type is reported when only its part in a marked part of the outer type has malformed
    /// XML, and that the type is not reported as undocumented
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8001")]
    [DataRow("RH8030")]
    [Requirement("SHARED-DOC-026")]
    [Requirement("RH8030-001")]
    public async Task VerifyEmptySummaryNextToMalformedPartInMarkedOuterPartIsReported(string diagnosticId)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              [GeneratedCode("Generator", "1.0")]
                              public partial class Outer
                              {
                                  /// <remarks>a & b</remarks>
                                  public partial class Nested { }
                              }

                              /// <summary>Outer</summary>
                              public partial class Outer
                              {
                                  /// {|RH8030:<summary></summary>|}
                                  public partial class Nested { }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that an include element that brings in an empty summary is reported when only the part in a marked part of the outer type
    /// has malformed XML
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [Requirement("SHARED-DOC-026")]
    [Requirement("RH8030-003")]
    public async Task VerifyIncludedEmptySummaryNextToMalformedPartInMarkedOuterPartIsReported(string diagnosticId)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              [GeneratedCode("Generator", "1.0")]
                              public partial class Outer
                              {
                                  /// <remarks>a & b</remarks>
                                  public partial class Nested { }
                              }

                              /// <summary>Outer</summary>
                              public partial class Outer
                              {
                                  /// {|RH8030:<include file='docs.xml' path='doc/empty/*'/>|}
                                  public partial class Nested { }
                              }
                              """;

        await VerifyRule(diagnosticId, source, documentation: "<doc><empty><summary></summary></empty></doc>");
    }

    /// <summary>
    /// Verifies the specification example: a part of a union in a marked part of the outer type does not count, for the report of the
    /// union and of its type parameters, and malformed XML there changes nothing
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8035")]
    [DataRow("RH8036")]
    [DataRow("RH8108")]
    [Requirement("SHARED-DOC-026")]
    public async Task VerifySpecificationExampleUnionPartInsideMarkedTypeDeclarationDoesNotCount(string diagnosticId)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              [GeneratedCode("Generator", "1.0")]
                              public partial class Outer
                              {
                                  /// <summary>
                                  /// Generated
                                  /// </summary>
                                  public partial union Figure
                                  {
                                  }

                                  public partial union Shape
                                  {
                                  }

                                  /// <summary>
                                  /// Generated
                                  /// </summary>
                                  private partial union Hidden
                                  {
                                  }

                                  /// <typeparam name="T">Generated</typeparam>
                                  public partial union Result<T>
                                  {
                                  }

                                  /// <remarks>
                                  /// a & b
                                  /// </remarks>
                                  public partial union Malformed
                                  {
                                  }
                              }

                              /// <summary>
                              /// Outer
                              /// </summary>
                              public partial class Outer
                              {
                                  public partial union {|RH8035:Figure|}(int, string);

                                  public partial union {|RH8035:Shape|}(int, string);

                                  private partial union {|RH8036:Hidden|}(int, string);

                                  /// <summary>
                                  /// Text
                                  /// </summary>
                                  public partial union Result<{|RH8108:T|}>(T, string);

                                  /// <summary>
                                  /// Text
                                  /// </summary>
                                  public partial union Malformed(int, string);
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the specification example: malformed XML in a generated part, marked itself or lying in a marked part of the outer type,
    /// does not keep the empty summary of the hand-written part from being reported
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8001")]
    [DataRow("RH8030")]
    [Requirement("RH8030-001")]
    public async Task VerifySpecificationExampleEmptySummaryNextToMalformedGeneratedPartIsReported(string diagnosticId)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              /// <remarks>a & b</remarks>
                              [GeneratedCode("Generator", "1.0")]
                              public partial class Service
                              {
                              }

                              /// {|RH8030:<summary></summary>|}
                              public partial class Service
                              {
                              }

                              [GeneratedCode("Generator", "1.0")]
                              public partial class Outer
                              {
                                  /// <remarks>a & b</remarks>
                                  public partial class Nested
                                  {
                                  }
                              }

                              /// <summary>Outer</summary>
                              public partial class Outer
                              {
                                  /// {|RH8030:<summary></summary>|}
                                  public partial class Nested
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies for every kind of partial type that its part in a marked part of the outer type, in front of, between, and behind the
    /// hand-written parts, does not count, that malformed XML there changes nothing, for the report
    /// of an empty summary too, and that its modifiers still count
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="nonPrivateDiagnosticId">Diagnostic ID of the rule for the non-private types of the kind</param>
    /// <param name="privateDiagnosticId">Diagnostic ID of the rule for the private types of the kind</param>
    /// <param name="keyword">Keyword of the kind</param>
    /// <param name="cases">The case types of a union, or an empty text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(KindsOfPartialTypes))]
    [Requirement("SHARED-DIAG-001")]
    [Requirement("SHARED-DOC-026")]
    [Requirement("SHARED-DOC-002")]
    [Requirement("RH8030-001")]
    public async Task VerifyPartOfEveryKindInMarkedOuterPartDoesNotCount(string diagnosticId,
                                                                         string nonPrivateDiagnosticId,
                                                                         string privateDiagnosticId,
                                                                         string keyword,
                                                                         string cases)
    {
        const string markedPart = """
                                  [GeneratedCode("Generator", "1.0")]
                                  public partial class Outer
                                  {
                                      /// <summary>Text</summary>
                                      internal partial Kind Documented { }

                                      internal partial Kind Undocumented { }

                                      /// <remarks>a & b</remarks>
                                      internal partial Kind Malformed { }

                                      /// <remarks>a & b</remarks>
                                      internal partial Kind MalformedNextToSummary { }

                                      /// <remarks>a & b</remarks>
                                      internal partial Kind BothMalformed { }

                                      internal partial Kind ModifierOnlyHere { }

                                      /// <inheritdoc/>
                                      partial Kind Hidden { }

                                      /// <remarks>a & b</remarks>
                                      partial Kind HiddenMalformed { }

                                      /// <remarks>a & b</remarks>
                                      internal partial Kind EmptySummary { }

                                      /// <remarks>a & b</remarks>
                                      internal partial Kind EmptySummaryNextToMalformed { }
                                  }
                                  """;
        const string firstPart = """
                                 /// <summary>Outer</summary>
                                 public partial class Outer
                                 {
                                     internal partial Kind {|RH8001:Documented|} { }

                                     internal partial Kind {|RH8001:Undocumented|} { }

                                     internal partial Kind {|RH8001:Malformed|} { }

                                     internal partial Kind MalformedNextToSummary { }

                                     internal partial Kind BothMalformed { }

                                     partial Kind {|RH8001:ModifierOnlyHere|} { }

                                     partial Kind {|RH8002:Hidden|} { }

                                     partial Kind {|RH8002:HiddenMalformed|} { }

                                     /// {|RH8030:<summary></summary>|}
                                     internal partial Kind EmptySummary { }

                                     /// <summary></summary>
                                     internal partial Kind EmptySummaryNextToMalformed { }
                                 }
                                 """;
        const string secondPart = """
                                  public partial class Outer
                                  {
                                      internal partial Kind Documented { }

                                      internal partial Kind Undocumented { }

                                      internal partial Kind Malformed { }

                                      /// <summary>Text</summary>
                                      internal partial Kind MalformedNextToSummary { }

                                      /// <summary>a & b</summary>
                                      internal partial Kind {|RH8001:BothMalformed|} { }

                                      partial Kind ModifierOnlyHere { }

                                      partial Kind Hidden { }

                                      partial Kind HiddenMalformed { }

                                      internal partial Kind EmptySummary { }

                                      /// <remarks>a & b</remarks>
                                      internal partial Kind {|RH8001:EmptySummaryNextToMalformed|} { }
                                  }
                                  """;

        var source = GetPartsInEveryOrder(markedPart, firstPart.Replace(" { }", $"{cases} {{ }}", StringComparison.Ordinal), secondPart);

        await VerifyRule(diagnosticId,
                         source.Replace("RH8001", nonPrivateDiagnosticId, StringComparison.Ordinal)
                               .Replace("RH8002", privateDiagnosticId, StringComparison.Ordinal)
                               .Replace("partial Kind", $"partial {keyword}", StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies that a type parameter of a nested type is judged by the hand-written parts only and reported on the first documented one
    /// of them, wherever the marked part of the outer type stands
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8108")]
    [Requirement("SHARED-DIAG-001")]
    [Requirement("SHARED-DOC-026")]
    [Requirement("RH8108-001")]
    public async Task VerifyTypeParameterOfNestedTypeInMarkedOuterPartDoesNotCount(string diagnosticId)
    {
        const string markedPart = """
                                  [GeneratedCode("Generator", "1.0")]
                                  public partial class Outer
                                  {
                                      /// <summary>Text</summary>
                                      public partial class Summary<T> { }

                                      /// <typeparam name="T">Element</typeparam>
                                      public partial struct Described<T> { }

                                      /// <inheritdoc/>
                                      public partial interface Inherited<T> { }

                                      /// <remarks>a & b</remarks>
                                      public partial record Malformed<T, U> { }

                                      /// <remarks>a & b</remarks>
                                      public partial record struct BothMalformed<T> { }

                                      /// <summary>Text</summary>
                                      public partial class CommentOnlyHere<T> { }
                                  }
                                  """;
        const string firstPart = """
                                 public partial class Outer
                                 {
                                     public partial class Summary<T> { }

                                     /// <summary>Text</summary>
                                     public partial struct Described<{|RH8108:T|}> { }

                                     /// <summary>Text</summary>
                                     public partial interface Inherited<{|RH8108:T|}> { }

                                     /// <typeparam name="T">Element</typeparam>
                                     public partial record Malformed<T, {|RH8108:U|}> { }

                                     /// <typeparam name="T">Element</typeparam>
                                     public partial record struct BothMalformed<T> { }

                                     public partial class CommentOnlyHere<T> { }
                                 }
                                 """;
        const string secondPart = """
                                  public partial class Outer
                                  {
                                      /// <summary>Text</summary>
                                      public partial class Summary<{|RH8108:T|}> { }

                                      /// <remarks>Text</remarks>
                                      public partial struct Described<T> { }

                                      public partial interface Inherited<T> { }

                                      /// <remarks>Text</remarks>
                                      public partial record Malformed<T, U> { }

                                      /// <remarks>a & b</remarks>
                                      public partial record struct BothMalformed<{|RH8108:T|}> { }

                                      public partial class CommentOnlyHere<T> { }
                                  }
                                  """;

        await VerifyRule(diagnosticId, GetPartsInEveryOrder(markedPart, firstPart, secondPart));
    }

    /// <summary>
    /// Verifies that malformed XML on a part of a nested type in a marked part of the outer type changes nothing for the parameters of a
    /// primary constructor, while a malformed hand-written part next to it still discards the documentation
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [Requirement("SHARED-DOC-026")]
    [Requirement("RH8101-001")]
    public async Task VerifyMalformedPartInMarkedOuterPartChangesNothingForPrimaryConstructor(string diagnosticId)
    {
        const string markedPart = """
                                  [GeneratedCode("Generator", "1.0")]
                                  public partial class Outer
                                  {
                                      /// <remarks>a & b</remarks>
                                      public partial class Inherited { }

                                      /// <remarks>a & b</remarks>
                                      public partial struct Described { }

                                      /// <remarks>a & b</remarks>
                                      public partial record BothMalformed { }
                                  }
                                  """;
        const string firstPart = """
                                 public partial class Outer
                                 {
                                     /// <inheritdoc/>
                                     public partial class Inherited(int a) { }

                                     /// <param name="first">First</param>
                                     public partial struct Described(int first, int {|RH8101:second|}, int third) { }

                                     /// <param name="a">A</param>
                                     public partial record BothMalformed(int {|RH8101:a|}) { }
                                 }
                                 """;
        const string secondPart = """
                                  public partial class Outer
                                  {
                                      public partial class Inherited { }

                                      /// <param name="third">Third</param>
                                      public partial struct Described { }

                                      /// <remarks>a & b</remarks>
                                      public partial record BothMalformed { }
                                  }
                                  """;

        await VerifyRule(diagnosticId, GetPartsInEveryOrder(markedPart, firstPart, secondPart));
    }

    /// <summary>
    /// Verifies that a part of a type nested several levels deep does not count when any type around it carries the GeneratedCode
    /// attribute on that part, whatever the kind of the types around it
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8001")]
    [DataRow("RH8030")]
    [DataRow("RH8035")]
    [DataRow("RH8101")]
    [DataRow("RH8108")]
    [Requirement("SHARED-DIAG-001")]
    [Requirement("SHARED-DOC-026")]
    [Requirement("RH8101-001")]
    [Requirement("RH8030-001")]
    public async Task VerifyPartOfDeeplyNestedTypeInMarkedPartDoesNotCount(string diagnosticId)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              [GeneratedCode("Generator", "1.0")]
                              public partial struct OutermostMarked
                              {
                                  public partial interface Middle
                                  {
                                      public partial record Inner
                                      {
                                          /// <summary>Text</summary>
                                          public partial class Documented<T> { }

                                          /// <remarks>a & b</remarks>
                                          public partial class Malformed { }

                                          /// <remarks>a & b</remarks>
                                          public partial class EmptySummary { }

                                          /// <summary>Text</summary>
                                          public partial union Shape { }
                                      }
                                  }
                              }

                              public partial struct OutermostMarked
                              {
                                  public partial interface Middle
                                  {
                                      public partial record Inner
                                      {
                                          /// <remarks>Text</remarks>
                                          public partial class {|RH8001:Documented|}<{|RH8108:T|}> { }

                                          /// <summary>Text</summary>
                                          /// <param name="a">A</param>
                                          public partial class Malformed(int a) { }

                                          /// {|RH8030:<summary></summary>|}
                                          public partial class EmptySummary { }

                                          public partial union {|RH8035:Shape|}(int, string);
                                      }
                                  }
                              }

                              public partial interface MiddleMarked
                              {
                                  [GeneratedCode("Generator", "1.0")]
                                  public partial record struct Middle
                                  {
                                      public partial struct Inner
                                      {
                                          /// <summary>Text</summary>
                                          public partial class Documented<T> { }

                                          /// <remarks>a & b</remarks>
                                          public partial class Malformed { }

                                          /// <remarks>a & b</remarks>
                                          public partial class EmptySummary { }

                                          /// <summary>Text</summary>
                                          public partial union Shape { }
                                      }
                                  }

                                  public partial record struct Middle
                                  {
                                      public partial struct Inner
                                      {
                                          /// <remarks>Text</remarks>
                                          public partial class {|RH8001:Documented|}<{|RH8108:T|}> { }

                                          /// <summary>Text</summary>
                                          /// <param name="a">A</param>
                                          public partial class Malformed(int a) { }

                                          /// {|RH8030:<summary></summary>|}
                                          public partial class EmptySummary { }

                                          public partial union {|RH8035:Shape|}(int, string);
                                      }
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that a part of a nested type does not count when the marked part of the outer type lies in another file, whichever file
    /// the compiler is given first
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="isMarkedPartFirst">Whether the file with the marked part is the first one</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8001", true)]
    [DataRow("RH8001", false)]
    [DataRow("RH8108", true)]
    [DataRow("RH8108", false)]
    [Requirement("SHARED-DIAG-001")]
    [Requirement("SHARED-DOC-026")]
    public async Task VerifyPartOfNestedTypeInMarkedOuterPartOfOtherFileDoesNotCount(string diagnosticId, bool isMarkedPartFirst)
    {
        const string markedPart = """
                                  [System.CodeDom.Compiler.GeneratedCode("Generator", "1.0")]
                                  public partial class Outer
                                  {
                                      /// <summary>Text</summary>
                                      public partial class Nested<T> { }
                                  }
                                  """;
        const string handWrittenPart = """
                                       /// <summary>Outer</summary>
                                       public partial class Outer
                                       {
                                           /// <remarks>Text</remarks>
                                           public partial class {|RH8001:Nested|}<{|RH8108:T|}> { }
                                       }
                                       """;

        await VerifyRule(diagnosticId,
                         isMarkedPartFirst ? markedPart : handWrittenPart,
                         otherSource: ("/0/Test1.cs", isMarkedPartFirst ? handWrittenPart : markedPart));
    }

    /// <summary>
    /// Verifies that nothing is reported for a nested type all parts of which lie in the marked part of the outer type
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8001")]
    [DataRow("RH8035")]
    [DataRow("RH8108")]
    [Requirement("SHARED-DIAG-001")]
    [Requirement("SHARED-DOC-026")]
    public async Task VerifyNestedTypeWithoutHandWrittenPartIsNotReported(string diagnosticId)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              [GeneratedCode("Generator", "1.0")]
                              public partial class Outer
                              {
                                  public partial class Undocumented { }

                                  public partial class Undocumented { }

                                  public partial union Shape(int, string);

                                  public partial union Shape { }

                                  /// <remarks>Text</remarks>
                                  public partial class Remarks<T> { }

                                  /// <remarks>a & b</remarks>
                                  public partial class Remarks<T> { }
                              }

                              /// <summary>Outer</summary>
                              public partial class Outer { }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that the parts of a nested type count as hand-written when no part of the outer type carries the
    /// GeneratedCode attribute
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="markedPart">The marked part of the outer type, or an empty text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8001", "")]
    [DataRow("RH8030", "")]
    [DataRow("RH8035", "")]
    [DataRow("RH8036", "")]
    [DataRow("RH8101", "")]
    [DataRow("RH8108", "")]
    [Requirement("SHARED-DOC-026")]
    [Requirement("RH8101-001")]
    [Requirement("RH8030-001")]
    [Requirement("RH8030-003")]
    public async Task VerifyPartOfNestedTypeCountsWithoutMarkedOuterPart(string diagnosticId, string markedPart)
    {
        await VerifyPartOfNestedTypeCounts(diagnosticId, markedPart);
    }

    /// <summary>
    /// Verifies that the parts of a nested type count as hand-written when only a part of the outer type next to them
    /// carries the GeneratedCode attribute
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="markedPart">The marked part of the outer type, or an empty text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8001", "[System.CodeDom.Compiler.GeneratedCode(\"Generator\", \"1.0\")] public partial class Outer { }")]
    [DataRow("RH8030", "[System.CodeDom.Compiler.GeneratedCode(\"Generator\", \"1.0\")] public partial class Outer { }")]
    [DataRow("RH8035", "[System.CodeDom.Compiler.GeneratedCode(\"Generator\", \"1.0\")] public partial class Outer { }")]
    [DataRow("RH8036", "[System.CodeDom.Compiler.GeneratedCode(\"Generator\", \"1.0\")] public partial class Outer { }")]
    [DataRow("RH8101", "[System.CodeDom.Compiler.GeneratedCode(\"Generator\", \"1.0\")] public partial class Outer { }")]
    [DataRow("RH8108", "[System.CodeDom.Compiler.GeneratedCode(\"Generator\", \"1.0\")] public partial class Outer { }")]
    [Requirement("SHARED-DOC-026")]
    [Requirement("RH8101-001")]
    [Requirement("RH8030-001")]
    [Requirement("RH8030-003")]
    public async Task VerifyPartOfNestedTypeCountsNextToMarkedOuterPart(string diagnosticId, string markedPart)
    {
        await VerifyPartOfNestedTypeCounts(diagnosticId, markedPart);
    }

    /// <summary>
    /// Verifies the specification example: the attribute on a type declaration around a part, at any depth, makes the part generated, and
    /// the other parts of the outer type and what they hold stay hand-written
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8001")]
    [DataRow("RH8108")]
    [Requirement("SHARED-DOC-026")]
    public async Task VerifySpecificationExamplePartInsideMarkedTypeDeclarationDoesNotCount(string diagnosticId)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              [GeneratedCode("Generator", "1.0")]
                              public partial class Outer
                              {
                                  /// <summary>
                                  /// Generated
                                  /// </summary>
                                  public partial class Generic<T>
                                  {
                                  }

                                  /// <summary>
                                  /// Generated
                                  /// </summary>
                                  public partial class Documented
                                  {
                                  }

                                  public partial class Undocumented
                                  {
                                  }

                                  /// <remarks>
                                  /// a & b
                                  /// </remarks>
                                  public partial class Malformed
                                  {
                                  }

                                  public partial class Middle
                                  {
                                      /// <summary>
                                      /// Generated
                                      /// </summary>
                                      public partial class Deep
                                      {
                                      }
                                  }
                              }

                              /// <summary>
                              /// Outer
                              /// </summary>
                              public partial class Outer
                              {
                                  /// <summary>
                                  /// Text
                                  /// </summary>
                                  public partial class Generic<{|RH8108:T|}>
                                  {
                                  }

                                  public partial class {|RH8001:Documented|}
                                  {
                                  }

                                  public partial class {|RH8001:Undocumented|}
                                  {
                                  }

                                  /// <summary>
                                  /// Text
                                  /// </summary>
                                  public partial class Malformed
                                  {
                                  }

                                  /// <summary>
                                  /// Middle
                                  /// </summary>
                                  public partial class Middle
                                  {
                                      public partial class {|RH8001:Deep|}
                                      {
                                      }
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the specification example: malformed XML on a part inside a marked type declaration changes nothing for the parameters of
    /// a primary constructor, and only the undescribed one is reported
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [Requirement("RH8101-001")]
    public async Task VerifySpecificationExampleMalformedPartInsideMarkedTypeDeclarationChangesNothing(string diagnosticId)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              [GeneratedCode("Generator", "1.0")]
                              public partial class Outer
                              {
                                  /// <remarks>
                                  /// a & b
                                  /// </remarks>
                                  public partial class Nested
                                  {
                                  }
                              }

                              /// <summary>
                              /// Outer
                              /// </summary>
                              public partial class Outer
                              {
                                  /// <summary>
                                  /// Nested
                                  /// </summary>
                                  /// <param name="a">A</param>
                                  public partial class Nested(int a, int {|RH8101:b|})
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies for the three rules together that a generated description of a type parameter does not count, that malformed XML in a
    /// generated part discards nothing, and that a type without a hand-written part is not reported
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8001")]
    [DataRow("RH8101")]
    [DataRow("RH8108")]
    [Requirement("SHARED-DOC-026")]
    [Requirement("RH8101-001")]
    public async Task VerifyPartsOfNestedTypesInMarkedOuterPartForAllRules(string diagnosticId)
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              [GeneratedCode("Generator", "1.0")]
                              public partial class Outer
                              {
                                  /// <summary>Text</summary>
                                  public partial class Generic<T> { }

                                  /// <typeparam name="T">Element</typeparam>
                                  public partial class Described<T> { }

                                  /// <summary>Text</summary>
                                  public partial class Documented { }

                                  public partial class Undocumented { }

                                  /// <remarks>a & b</remarks>
                                  public partial class Malformed<T> { }

                                  public partial class Generated { }

                                  public partial class Generated { }
                              }

                              /// <summary>Outer</summary>
                              public partial class Outer
                              {
                                  /// <summary>Text</summary>
                                  public partial class Generic<{|RH8108:T|}> { }

                                  /// <summary>Text</summary>
                                  public partial class Described<{|RH8108:T|}> { }

                                  public partial class {|RH8001:Documented|} { }

                                  public partial class {|RH8001:Undocumented|} { }

                                  /// <summary>Text</summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="size">Size</param>
                                  public partial class Malformed<T>(int size) { }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that an extension declaration without a summary is not reported when it is merged with one in a part that carries the
    /// GeneratedCode attribute and has a summary without text, a written one or one that is brought in, and that nothing is reported
    /// in that part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-001")]
    [Requirement("SHARED-DOC-013")]
    [Requirement("RH8031-001")]
    public async Task VerifyExtensionMergedWithSummaryWithoutTextInMarkedPartIsNotReported()
    {
        const string source = """
                              using System.CodeDom.Compiler;

                              /// <summary>Extensions</summary>
                              public static partial class Extensions
                              {
                                  extension(string value) { }

                                  /// <remarks>Remarks</remarks>
                                  extension(int value) { }

                                  extension(long value) { }

                                  {|RH8031:extension|}(char value) { }
                              }

                              [GeneratedCode("Generator", "1.0")]
                              public static partial class Extensions
                              {
                                  /// <include file='docs.xml' path='doc/empty/*'/>
                                  extension(string value) { }

                                  /// <include file='docs.xml' path='doc/empty/*'/>
                                  extension(int value) { }

                                  /// <summary></summary>
                                  extension(long value) { }

                                  /// <remarks>Remarks</remarks>
                                  extension(char value) { }
                              }
                              """;

        await VerifyRule("RH8031", source, documentation: DocumentationWithoutText);
    }

    /// <summary>
    /// Verifies that a nested type with another attribute, and its members, are not reported inside a part that carries the
    /// GeneratedCode attribute, while the same type in a hand-written part next to one that carries it is reported
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [DataRow("RH8101")]
    [DataRow("RH8104")]
    [DataRow("RH8106")]
    [DataRow("RH8108")]
    [DataRow("RH8111")]
    [DataRow("RH8306")]
    [Requirement("SHARED-DIAG-001")]
    public async Task VerifyNestedTypeWithOtherAttributeIsReportedOnlyInHandWrittenPart(string diagnosticId)
    {
        var members = $$"""
                        {{GetReportedMembers("Outer")}}

                        /// {|RH8030:<summary></summary>|}
                        /// {|RH8111:<typeparam name="T"></typeparam>|}
                        /// {|RH8104:<param name="a"></param>|}
                        [System.Serializable]
                        public class WithoutText<T>(int a)
                        {
                            {{GetReportedMembers("Inner")}}
                        }

                        /// <summary>Text</summary>
                        [System.Serializable]
                        public class Undescribed<{|RH8108:T|}>(int {|RH8101:a|}) { }
                        """;

        var source = $$"""
                       using System.CodeDom.Compiler;

                       public partial class InMarkedPart { }

                       [GeneratedCode("Generator", "1.0")]
                       public partial class InMarkedPart
                       {
                           {{RemoveMarks(members)}}
                       }

                       public partial class InHandWrittenPart
                       {
                           {{members}}
                       }

                       [GeneratedCode("Generator", "1.0")]
                       public partial class InHandWrittenPart { }
                       """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that a part of a nested type is not reported inside a part that carries the GeneratedCode attribute, while the part next
    /// to it is, when the nested type, the type around it, or both have another attribute on each of their parts
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [DataRow("RH8101")]
    [DataRow("RH8104")]
    [DataRow("RH8106")]
    [DataRow("RH8108")]
    [DataRow("RH8111")]
    [DataRow("RH8306")]
    [Requirement("SHARED-DIAG-001")]
    [Requirement("SHARED-DOC-026")]
    public async Task VerifyPartOfNestedTypeWithOtherAttributeIsReportedOnlyInHandWrittenPart(string diagnosticId)
    {
        const string otherAttribute = "[System.Diagnostics.CodeAnalysis.SuppressMessage(\"Category\", \"Check\")]";

        static string GetNestedParts(string prefix)
        {
            return $$"""
                     /// {|RH8030:<summary></summary>|}
                     /// {|RH8111:<typeparam name="T"></typeparam>|}
                     {{otherAttribute}}
                     public partial class Nested<T>
                     {
                         {{GetReportedMembers(prefix)}}
                     }

                     {{otherAttribute}}
                     public partial class Middle
                     {
                         {{GetReportedMembers(prefix)}}

                         public partial class WithoutAttribute
                         {
                             {{GetReportedMembers(prefix)}}
                         }

                         {{otherAttribute}}
                         public partial class WithAttribute
                         {
                             {{GetReportedMembers(prefix)}}
                         }
                     }
                     """;
        }

        var source = $$"""
                       using System.CodeDom.Compiler;

                       public partial class Outer
                       {
                           {{GetNestedParts("HandWritten")}}
                       }

                       [GeneratedCode("Generator", "1.0")]
                       public partial class Outer
                       {
                           {{RemoveMarks(GetNestedParts("Marked"))}}
                       }
                       """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that only the part that carries the GeneratedCode attribute is not reported when another attribute stands in front of or
    /// behind it, in the same attribute list or in one of its own, and the hand-written part has an attribute as well
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [DataRow("RH8031")]
    [DataRow("RH8032")]
    [DataRow("RH8033")]
    [DataRow("RH8101")]
    [DataRow("RH8104")]
    [DataRow("RH8106")]
    [DataRow("RH8108")]
    [DataRow("RH8111")]
    [DataRow("RH8306")]
    [Requirement("SHARED-DIAG-001")]
    public async Task VerifyMarkNextToOtherAttributeCountsOnlyForItsPart(string diagnosticId)
    {
        const string otherAttribute = "SuppressMessage(\"Category\", \"Check\")";
        const string mark = "GeneratedCode(\"Generator\", \"1.0\")";

        foreach (var attributes in new[] { $"[{otherAttribute}, {mark}]", $"[{otherAttribute}] [{mark}]", $"[{mark}] [{otherAttribute}]" })
        {
            var source = $$"""
                           using System.CodeDom.Compiler;
                           using System.Diagnostics.CodeAnalysis;

                           {{attributes}}
                           public partial class C
                           {
                               {{RemoveMarks(GetReportedMembers("Marked"))}}
                           }

                           [{{otherAttribute}}]
                           public partial class C
                           {
                               {{GetReportedMembers("HandWritten")}}
                           }

                           {{attributes}}
                           public static partial class InMarkedPart
                           {
                               {{RemoveMarks(GetReportedExtensions())}}
                           }

                           [{{otherAttribute}}]
                           public static partial class InMarkedPart { }

                           {{attributes}}
                           public static partial class InHandWrittenPart { }

                           [{{otherAttribute}}]
                           public static partial class InHandWrittenPart
                           {
                               {{GetReportedExtensions()}}
                           }
                           """;

            await VerifyRule(diagnosticId, source);
        }
    }

    /// <summary>
    /// Verifies that a part is reported when its attribute only has the name GeneratedCode and is another type, and that it is not
    /// when the attribute is written with an alias
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [DataRow("RH8031")]
    [DataRow("RH8032")]
    [DataRow("RH8033")]
    [DataRow("RH8101")]
    [DataRow("RH8104")]
    [DataRow("RH8106")]
    [DataRow("RH8108")]
    [DataRow("RH8111")]
    [DataRow("RH8306")]
    [Requirement("SHARED-DIAG-001")]
    public async Task VerifyMarkIsRecognizedByItsTypeAndNotByItsName(string diagnosticId)
    {
        var source = $$"""
                       using Mark = System.CodeDom.Compiler.GeneratedCodeAttribute;

                       public partial class WithAlias { }

                       [Mark("Generator", "1.0")]
                       public partial class WithAlias
                       {
                           {{RemoveMarks(GetReportedMembers(string.Empty))}}
                       }

                       public static partial class ExtensionsWithAlias { }

                       [Mark("Generator", "1.0")]
                       public static partial class ExtensionsWithAlias
                       {
                           {{RemoveMarks(GetReportedExtensions())}}
                       }

                       namespace Other
                       {
                           internal class GeneratedCodeAttribute : System.Attribute { }

                           public partial class WithOtherType { }

                           [GeneratedCode]
                           public partial class WithOtherType
                           {
                               {{GetReportedMembers(string.Empty)}}
                           }

                           public static partial class ExtensionsWithOtherType { }

                           [GeneratedCode]
                           public static partial class ExtensionsWithOtherType
                           {
                               {{GetReportedExtensions()}}
                           }
                       }
                       """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that a hand-written part with another attribute is reported when the part that carries the GeneratedCode attribute
    /// stands at the same place of another file, whichever file the compiler is given first
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="isMarkedPartFirst">Whether the file with the marked part is the first one</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030", true)]
    [DataRow("RH8030", false)]
    [DataRow("RH8101", true)]
    [DataRow("RH8101", false)]
    [Requirement("SHARED-DIAG-001")]
    public async Task VerifyPartAtPlaceOfMarkedPartInOtherFileIsReported(string diagnosticId, bool isMarkedPartFirst)
    {
        // Both files have the same length up to the end of the part, so the two parts have the same span
        var markedPart = $$"""
                           [System.CodeDom.Compiler.GeneratedCode("Generator", "1.0")]
                           public partial class C
                           {
                               {{RemoveMarks(GetReportedMembers("Marked"))}}
                           }
                           """;
        var handWrittenPart = $$"""
                                [System.ComponentModel.Description("Description of the C")]
                                public partial class C
                                {
                                    {{GetReportedMembers("Manual")}}
                                }
                                """;

        Assert.AreEqual(markedPart.Length, RemoveMarks(handWrittenPart).Length);

        await VerifyRule(diagnosticId,
                         isMarkedPartFirst ? markedPart : handWrittenPart,
                         otherSource: ("/0/Test1.cs", isMarkedPartFirst ? handWrittenPart : markedPart));
    }

    #endregion // Tests
}
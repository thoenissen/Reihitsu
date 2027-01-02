using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Verifies that the rules that require a summary read the same documentation for every kind of declaration
/// </summary>
[TestClass]
public class RequiredSummaryOfEveryDeclarationKindTests : DocumentationRulesTestsBase
{
    #region Constants

    /// <summary>
    /// The line of the source that a test replaces with the documentation comments it verifies
    /// </summary>
    private const string OwnCommentPlaceholder = "/// <remarks>Own comment</remarks>";

    /// <summary>
    /// A declaration of every kind that a rule requires a summary for, in both accessibility groups, each with the same comment
    /// </summary>
    private const string EveryKind = """
                                     using System;

                                     /// <summary>Outer</summary>
                                     public class Outer
                                     {
                                         /// <remarks>Own comment</remarks>
                                         internal class {|RH8001:ShownClass|} { }

                                         /// <remarks>Own comment</remarks>
                                         private class {|RH8002:HiddenClass|} { }

                                         /// <remarks>Own comment</remarks>
                                         internal struct {|RH8003:ShownStruct|} { }

                                         /// <remarks>Own comment</remarks>
                                         private struct {|RH8004:HiddenStruct|} { }

                                         /// <remarks>Own comment</remarks>
                                         internal interface {|RH8005:ShownInterface|} { }

                                         /// <remarks>Own comment</remarks>
                                         private interface {|RH8006:HiddenInterface|} { }

                                         /// <remarks>Own comment</remarks>
                                         internal record {|RH8007:ShownRecord|};

                                         /// <remarks>Own comment</remarks>
                                         private record {|RH8008:HiddenRecord|};

                                         /// <remarks>Own comment</remarks>
                                         internal record struct {|RH8009:ShownRecordStruct|};

                                         /// <remarks>Own comment</remarks>
                                         private record struct {|RH8010:HiddenRecordStruct|};

                                         /// <remarks>Own comment</remarks>
                                         internal enum {|RH8011:ShownEnum|} { }

                                         /// <remarks>Own comment</remarks>
                                         private enum {|RH8012:HiddenEnum|} { }

                                         /// <summary>Enum</summary>
                                         internal enum ShownMembers
                                         {
                                             /// <remarks>Own comment</remarks>
                                             {|RH8013:First|},

                                             /// <summary>Second</summary>
                                             Second
                                         }

                                         /// <summary>Enum</summary>
                                         private enum HiddenMembers
                                         {
                                             /// <remarks>Own comment</remarks>
                                             {|RH8014:First|},

                                             /// <summary>Second</summary>
                                             Second
                                         }

                                         /// <remarks>Own comment</remarks>
                                         internal delegate void {|RH8015:ShownDelegate|}();

                                         /// <remarks>Own comment</remarks>
                                         private delegate void {|RH8016:HiddenDelegate|}();

                                         /// <remarks>Own comment</remarks>
                                         internal {|RH8017:Outer|}(int value) { }

                                         /// <remarks>Own comment</remarks>
                                         private {|RH8018:Outer|}(string value) { }

                                         /// <remarks>Own comment</remarks>
                                         ~{|RH8019:Outer|}() { }

                                         /// <remarks>Own comment</remarks>
                                         internal void {|RH8020:ShownMethod|}() { }

                                         /// <remarks>Own comment</remarks>
                                         private void {|RH8021:HiddenMethod|}() { }

                                         /// <remarks>Own comment</remarks>
                                         internal int {|RH8022:ShownProperty|} => 0;

                                         /// <remarks>Own comment</remarks>
                                         private int {|RH8023:HiddenProperty|} => 0;

                                         /// <remarks>Own comment</remarks>
                                         internal int {|RH8024:this|}[int index] => 0;

                                         /// <remarks>Own comment</remarks>
                                         private int {|RH8025:this|}[string index] => 0;

                                         /// <remarks>Own comment</remarks>
                                         internal int {|RH8026:ShownField|}, ShownOtherField;

                                         /// <remarks>Own comment</remarks>
                                         private int {|RH8027:HiddenField|}, HiddenOtherField;

                                         /// <remarks>Own comment</remarks>
                                         internal event Action {|RH8028:ShownEventField|}, ShownOtherEventField;

                                         /// <remarks>Own comment</remarks>
                                         private event Action {|RH8029:HiddenEventField|}, HiddenOtherEventField;

                                         /// <remarks>Own comment</remarks>
                                         internal event Action {|RH8028:ShownEvent|} { add { } remove { } }

                                         /// <remarks>Own comment</remarks>
                                         private event Action {|RH8029:HiddenEvent|} { add { } remove { } }

                                         /// <remarks>Own comment</remarks>
                                         public static Outer operator {|RH8034:+|}(Outer value) => value;

                                         /// <remarks>Own comment</remarks>
                                         public static implicit {|RH8034:operator|} int(Outer value) => 0;

                                         /// <remarks>Own comment</remarks>
                                         internal union {|RH8035:ShownUnion|}(int, string);

                                         /// <remarks>Own comment</remarks>
                                         private union {|RH8036:HiddenUnion|}(int, string);
                                     }

                                     /// <summary>Extensions</summary>
                                     public static class Extensions
                                     {
                                         /// <remarks>Own comment</remarks>
                                         {|RH8031:extension|}(string value) { }
                                     }
                                     """;

    #endregion // Constants

    #region Properties

    /// <summary>
    /// The rules that require a summary, one for each kind of declaration and accessibility group
    /// </summary>
    private static string[] RuleIds => [
                                           "RH8001",
                                           "RH8002",
                                           "RH8003",
                                           "RH8004",
                                           "RH8005",
                                           "RH8006",
                                           "RH8007",
                                           "RH8008",
                                           "RH8009",
                                           "RH8010",
                                           "RH8011",
                                           "RH8012",
                                           "RH8013",
                                           "RH8014",
                                           "RH8015",
                                           "RH8016",
                                           "RH8017",
                                           "RH8018",
                                           "RH8019",
                                           "RH8020",
                                           "RH8021",
                                           "RH8022",
                                           "RH8023",
                                           "RH8024",
                                           "RH8025",
                                           "RH8026",
                                           "RH8027",
                                           "RH8028",
                                           "RH8029",
                                           "RH8031",
                                           "RH8034",
                                           "RH8035",
                                           "RH8036"
                                       ];

    /// <summary>
    /// The rules, each with documentation that documents nothing
    /// </summary>
    private static IEnumerable<object[]> UndocumentedCases => RuleIds.SelectMany(_ => new[]
                                                                                      {
                                                                                          "/// <summary>a & b</summary>",
                                                                                          "/// <summary>Text</summary>\n\n/// <remarks>a & b</remarks>",
                                                                                          "/// <summary>Text</summary>\n// Note\n/// <remarks>Remarks</remarks>",
                                                                                          "/// <Summary>Text</Summary>"
                                                                                      },
                                                                                 (diagnosticId, comments) => new object[] { diagnosticId, comments });

    /// <summary>
    /// The rules, each with documentation that documents the declaration
    /// </summary>
    private static IEnumerable<object[]> DocumentedCases => RuleIds.SelectMany(_ => new[]
                                                                                    {
                                                                                        "/// <remarks>Remarks</remarks>\n\n/// <inheritdoc cref=\"Outer\"/>",
                                                                                        "/// <summary>a & b</summary>\n// Note\n/// <summary>Text</summary>"
                                                                                    },
                                                                               (diagnosticId, comments) => new object[] { diagnosticId, comments });

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that a declaration of every kind is reported when its documentation is malformed, stands only in an ignored
    /// comment, or has only a summary in another letter case
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comments">The documentation comments of the declarations</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(UndocumentedCases))]
    [Requirement("SHARED-DOC-004")]
    [Requirement("SHARED-DOC-024")]
    [Requirement("SHARED-DOC-025")]
    public async Task VerifyDocumentationThatDocumentsNothingIsReportedForEveryKind(string diagnosticId, string comments)
    {
        await VerifyRule(diagnosticId, EveryKind.Replace(OwnCommentPlaceholder, comments, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies that no kind of declaration is reported when a later comment has an inheritdoc element, or when a malformed
    /// comment stands in front of an ordinary comment and the summary behind it
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comments">The documentation comments of the declarations</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(DocumentedCases))]
    [Requirement("SHARED-DOC-006")]
    [Requirement("SHARED-DOC-025")]
    public async Task VerifyDocumentationThatCountsIsNotReportedForAnyKind(string diagnosticId, string comments)
    {
        var source = EveryKind.Replace($"{{|{diagnosticId}:", "{|RH0000:", StringComparison.Ordinal)
                              .Replace(OwnCommentPlaceholder, comments, StringComparison.Ordinal);

        await VerifyRule(diagnosticId, source);
    }

    #endregion // Tests
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Tests for RH8203 on the parts of a partial member: an <c>inheritdoc</c> element on a part is judged as on a declaration in
/// one part, also next to an included file and next to what separates two documentation comments
/// </summary>
[TestClass]
public class PartialMemberInheritdocTests : PartialMemberDocumentationTestsBase
{
    #region Constants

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
    /// The line of a source that a test replaces with the documentation comments of the defining part of a constructor
    /// </summary>
    private const string DefiningElementPlaceholder = "/// <remarks>Defining</remarks>";

    /// <summary>
    /// The same documentation comments on a constructor in one part and on both parts of a partial constructor, next to a part with a
    /// summary, next to a part without a comment, and on both parts at once. A test replaces the lines of the first element and of
    /// the defining element with the comments
    /// </summary>
    private const string ConstructorParts = """
                                            /// <summary>Service</summary>
                                            public partial class C
                                            {
                                                /// <remarks>First</remarks>
                                                public C(int first, int second)
                                                {
                                                }

                                                /// <remarks>Defining</remarks>
                                                public partial C(int size);

                                                /// <summary>Creates</summary>
                                                public partial C(int size)
                                                {
                                                }

                                                /// <summary>Creates</summary>
                                                public partial C(string name);

                                                /// <remarks>First</remarks>
                                                public partial C(string name)
                                                {
                                                }

                                                public partial C(long count);

                                                /// <remarks>First</remarks>
                                                public partial C(long count)
                                                {
                                                }

                                                /// <remarks>Defining</remarks>
                                                public partial C(byte value);

                                                /// <remarks>First</remarks>
                                                public partial C(byte value)
                                                {
                                                }
                                            }
                                            """;

    #endregion // Constants

    #region Properties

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
    /// Verifies an included inheritdoc element is not reported on either part when an ordinary comment, a directive, or
    /// disabled text separates it from a later documentation comment, as on a declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="separator">What stands between the documentation comments</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(InheritdocRuleAndSeparators))]
    [Requirement("RH8203-004")]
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
    [Requirement("RH8203-004")]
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
    /// Verifies a direct inheritdoc element of the first documentation comment is not reported on either part when an ordinary
    /// comment, a directive, or disabled text separates it from a later documentation comment, as on a declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="separator">What stands between the documentation comments</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(InheritdocRuleAndSeparators))]
    [Requirement("RH8203-001")]
    [Requirement("RH8203-004")]
    [Requirement("SHARED-DOC-004")]
    public async Task VerifyInheritdocOfFirstCommentInFrontOfSeparatorIsNotReportedOnEitherPart(string diagnosticId, string separator)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <inheritdoc/>
                                  // Separator
                                  /// <remarks>Remarks</remarks>
                                  public void Direct()
                                  {
                                  }

                                  /// <inheritdoc/>
                                  // Separator
                                  /// <remarks>Remarks</remarks>
                                  public partial void DirectAndComment();

                                  /// <summary>Runs</summary>
                                  public partial void DirectAndComment()
                                  {
                                  }

                                  /// <summary>Runs</summary>
                                  public partial void CommentAndDirect();

                                  /// <inheritdoc/>
                                  // Separator
                                  /// <remarks>Remarks</remarks>
                                  public partial void CommentAndDirect()
                                  {
                                  }

                                  /// <inheritdoc/>
                                  // Separator
                                  /// <remarks>Remarks</remarks>
                                  public partial void DirectAndBare();

                                  public partial void DirectAndBare()
                                  {
                                  }

                                  public partial void BareAndDirect();

                                  /// <inheritdoc/>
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
    [Requirement("RH8203-004")]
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
    /// Verifies a direct inheritdoc element behind an ordinary comment, a directive, or disabled text is reported where it
    /// stands, on its own part, as on a declaration in one part, with and without an include element elsewhere in the documentation
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="separator">What stands between the documentation comments</param>
    /// <param name="firstElement">The element of the first documentation comment</param>
    /// <param name="lastElement">The element of the last documentation comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(InheritdocRuleSeparatorsAndElements))]
    [Requirement("RH8203-002")]
    [Requirement("RH8203-004")]
    [Requirement("SHARED-DOC-004")]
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
                                  /// {|RH8203:<inheritdoc/>|}
                                  /// <remarks>Last</remarks>
                                  public void Direct()
                                  {
                                  }

                                  /// <remarks>First</remarks>
                                  // Separator
                                  /// {|RH8203:<inheritdoc/>|}
                                  /// <remarks>Last</remarks>
                                  public partial void DirectAndComment();

                                  /// <summary>Runs</summary>
                                  public partial void DirectAndComment()
                                  {
                                  }

                                  /// <summary>Runs</summary>
                                  public partial void CommentAndDirect();

                                  /// <remarks>First</remarks>
                                  // Separator
                                  /// {|RH8203:<inheritdoc/>|}
                                  /// <remarks>Last</remarks>
                                  public partial void CommentAndDirect()
                                  {
                                  }

                                  /// <remarks>First</remarks>
                                  // Separator
                                  /// {|RH8203:<inheritdoc/>|}
                                  /// <remarks>Last</remarks>
                                  public partial void DirectAndBare();

                                  public partial void DirectAndBare()
                                  {
                                  }

                                  public partial void BareAndDirect();

                                  /// <remarks>First</remarks>
                                  // Separator
                                  /// {|RH8203:<inheritdoc/>|}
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
    [Requirement("RH8203-004")]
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
    [Requirement("RH8203-004")]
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
    [Requirement("RH8203-004")]
    public async Task VerifyInheritdocInFrontOfSeparatorDoesNotChangeTheVerdictOnInheritdocBehindIt(string diagnosticId)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <remarks>First</remarks>

                                  /// <inheritdoc cref="C"/>
                                  // Note
                                  /// {|RH8203:<inheritdoc/>|}
                                  public void CrefAndPlain()
                                  {
                                  }

                                  /// <remarks>First</remarks>

                                  /// <inheritdoc cref="C"/>
                                  // Note
                                  /// {|RH8203:<inheritdoc/>|}
                                  public partial void CrefAndPlainAndComment();

                                  /// <summary>Runs</summary>
                                  public partial void CrefAndPlainAndComment()
                                  {
                                  }

                                  /// <summary>Runs</summary>
                                  public partial void CommentAndCrefAndPlain();

                                  /// <remarks>First</remarks>

                                  /// <inheritdoc cref="C"/>
                                  // Note
                                  /// {|RH8203:<inheritdoc/>|}
                                  public partial void CommentAndCrefAndPlain()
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
    [Requirement("RH8203-004")]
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
    [Requirement("RH8203-004")]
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
    [Requirement("RH8203-004")]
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
    [Requirement("RH8203-004")]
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
    [Requirement("RH8203-004")]
    public async Task VerifyInheritdocOfFirstCommentNextToMalformedXmlIsReportedOnEitherPart(string diagnosticId, string comments)
    {
        await VerifyRule(diagnosticId, OwnCommentParts.Replace(FirstElementPlaceholder, comments, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies the specification example with parts of methods: each part gets the verdict of the method in one part in front of it
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8203")]
    [Requirement("RH8203-004")]
    public async Task VerifySpecificationExamplePartsOfMethodsAreJudgedAsInOnePart(string diagnosticId)
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C
                              {
                                  /// {|RH8203:<inheritdoc/>|}

                                  /// <inheritdoc cref="object"/>
                                  public void Run()
                                  {
                                  }

                                  /// {|RH8203:<inheritdoc/>|}

                                  /// <inheritdoc cref="object"/>
                                  public partial void Start();

                                  /// {|RH8203:<inheritdoc/>|}

                                  /// <inheritdoc cref="object"/>
                                  public partial void Start()
                                  {
                                  }

                                  /// <remarks>
                                  /// Remarks
                                  /// </remarks>

                                  /// <inheritdoc/>
                                  // Note
                                  /// <summary>
                                  /// Stops
                                  /// </summary>
                                  public void Stop()
                                  {
                                  }

                                  /// <remarks>
                                  /// Remarks
                                  /// </remarks>

                                  /// <inheritdoc/>
                                  // Note
                                  /// <summary>
                                  /// Pauses
                                  /// </summary>
                                  public partial void Pause();

                                  /// <remarks>
                                  /// Remarks
                                  /// </remarks>

                                  /// <inheritdoc/>
                                  // Note
                                  /// <summary>
                                  /// Pauses
                                  /// </summary>
                                  public partial void Pause()
                                  {
                                  }

                                  /// <remarks>
                                  /// Remarks

                                  /// <inheritdoc/>
                                  public void Close()
                                  {
                                  }

                                  /// <remarks>
                                  /// Remarks

                                  /// <inheritdoc/>
                                  public partial void Open();

                                  /// <remarks>
                                  /// Remarks

                                  /// <inheritdoc/>
                                  public partial void Open()
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the specification example with a partial constructor, whose defining part is not reported
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8203")]
    [Requirement("RH8203-004")]
    public async Task VerifySpecificationExampleImplementingPartOfConstructorIsJudgedAsInOnePart(string diagnosticId)
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C
                              {
                                  /// <inheritdoc/>
                                  public partial C(int size);

                                  /// {|RH8203:<inheritdoc/>|}

                                  /// <inheritdoc cref="object"/>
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

                                  /// <inheritdoc/>
                                  // Note
                                  /// <summary>
                                  /// Creates
                                  /// </summary>
                                  /// <param name="name">Name</param>
                                  public partial C(string name)
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the verdict on the implementing part of a constructor is that of a constructor in one part with the
    /// same comments, on the <c>inheritdoc</c> element of the first comment, whatever the defining part carries, and
    /// the defining part is never reported
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comments">The documentation comments of the constructor in one part and of the parts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8203", "/// {|RH8203:<inheritdoc/>|}\n\n/// <inheritdoc cref=\"C\"/>")]
    [DataRow("RH8203", "/// {|RH8203:<inheritdoc/>|}\n/// <inheritdoc cref=\"C\"/>")]
    [DataRow("RH8203", "/// {|RH8203:<inheritdoc/>|}\n\n/// <inheritdoc/>")]
    [DataRow("RH8203", "/// {|RH8203:<inheritdoc/>|}\n\n/// <remarks>Broken")]
    [DataRow("RH8203", "/// {|RH8203:<inheritdoc/>|}\n\n/// <remarks>Broken\n\n/// <inheritdoc cref=\"C\"/>")]
    [Requirement("RH8203-004")]
    public async Task VerifyInheritdocInFirstCommentOfImplementingPartOfConstructorIsReported(string diagnosticId, string comments)
    {
        await VerifyImplementingPartOfConstructor(diagnosticId, comments);
    }

    /// <summary>
    /// Verifies the verdict on the implementing part of a constructor is that of a constructor in one part with the
    /// same comments, no report for an <c>inheritdoc</c> element in a later comment, whatever the defining part
    /// carries, and the defining part is never reported
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comments">The documentation comments of the constructor in one part and of the parts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8203", "/// <inheritdoc cref=\"C\"/>\n\n/// <inheritdoc/>")]
    [DataRow("RH8203", "/// <remarks>First</remarks>\n\n/// <inheritdoc cref=\"C\"/>\n\n/// <inheritdoc/>")]
    [DataRow("RH8203", "/// <remarks>Broken\n\n/// <inheritdoc/>")]
    [DataRow("RH8203", "/// <remarks>First</remarks>\n\n/// <inheritdoc/>\n\n/// <remarks>Broken")]
    [Requirement("RH8203-004")]
    public async Task VerifyInheritdocInLaterCommentOfImplementingPartOfConstructorIsNotReported(string diagnosticId, string comments)
    {
        await VerifyImplementingPartOfConstructor(diagnosticId, comments);
    }

    /// <summary>
    /// Verifies the verdict on the implementing part of a constructor is that of a constructor in one part with the
    /// same comments, next to a comment that an ordinary comment behind it makes the compiler ignore, whatever the
    /// defining part carries, and the defining part is never reported
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comments">The documentation comments of the constructor in one part and of the parts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8203", "/// <remarks>First</remarks>\n\n/// <inheritdoc/>\n// Note\n/// <remarks>First</remarks>")]
    [DataRow("RH8203", "/// <remarks>First</remarks>\n// Note\n/// {|RH8203:<inheritdoc/>|}")]
    [DataRow("RH8203", "/// <inheritdoc/>\n// Note\n/// <remarks>First</remarks>")]
    [Requirement("RH8203-004")]
    public async Task VerifyInheritdocNextToIgnoredCommentOfImplementingPartOfConstructorIsJudgedAsInOnePart(string diagnosticId, string comments)
    {
        await VerifyImplementingPartOfConstructor(diagnosticId, comments);
    }

    /// <summary>
    /// Verifies an inheritdoc element of a later documentation comment is reported on the name of the implementing part of a
    /// constructor, as on a constructor in one part, whatever the defining part carries, and the defining part is never reported
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comments">The documentation comments of the constructor in one part and of the parts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8203", "/// <remarks>First</remarks>\n\n/// <inheritdoc/>")]
    [DataRow("RH8203", "/// <remarks>First</remarks>\n\n/// <inheritdoc/>\n\n/// <inheritdoc cref=\"C\"/>")]
    [Requirement("RH8203-004")]
    public async Task VerifyInheritdocOfLaterCommentIsReportedOnNameOfImplementingPartOfConstructor(string diagnosticId, string comments)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class C
                              {
                                  /// <remarks>First</remarks>
                                  public {|RH8203:C|}(int first, int second)
                                  {
                                  }

                                  /// <remarks>Defining</remarks>
                                  public partial C(int size);

                                  /// <summary>Creates</summary>
                                  public partial C(int size)
                                  {
                                  }

                                  /// <summary>Creates</summary>
                                  public partial C(string name);

                                  /// <remarks>First</remarks>
                                  public partial {|RH8203:C|}(string name)
                                  {
                                  }

                                  public partial C(long count);

                                  /// <remarks>First</remarks>
                                  public partial {|RH8203:C|}(long count)
                                  {
                                  }

                                  /// <remarks>Defining</remarks>
                                  public partial C(byte value);

                                  /// <remarks>First</remarks>
                                  public partial {|RH8203:C|}(byte value)
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId,
                         source.Replace(FirstElementPlaceholder, comments, StringComparison.Ordinal)
                               .Replace(DefiningElementPlaceholder, comments, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies an inheritdoc element whose tag name has another letter case, a namespace prefix, or an XML namespace is not
    /// reported on either part, as on a declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comments">The documentation comments of the declaration in one part and of the parts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8203", "/// <Inheritdoc/>")]
    [DataRow("RH8203", "/// <x:inheritdoc xmlns:x=\"u\"/>")]
    [DataRow("RH8203", "/// <inheritdoc xmlns=\"u\"/>")]
    [Requirement("RH8203-004")]
    [Requirement("SHARED-DOC-024")]
    public async Task VerifyInheritdocWithTagNameInOtherFormIsNotReportedOnEitherPart(string diagnosticId, string comments)
    {
        await VerifyRule(diagnosticId, OwnCommentParts.Replace(FirstElementPlaceholder, comments, StringComparison.Ordinal));
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies the verdict on the implementing part of a constructor whose defining part carries the same comments,
    /// and that the defining part is never reported
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comments">The documentation comments of the constructor in one part and of the parts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyImplementingPartOfConstructor(string diagnosticId, string comments)
    {
        var definingComments = comments.Replace("{|RH8203:", string.Empty, StringComparison.Ordinal)
                                       .Replace("|}", string.Empty, StringComparison.Ordinal);

        await VerifyRule(diagnosticId,
                         ConstructorParts.Replace(FirstElementPlaceholder, comments, StringComparison.Ordinal)
                                         .Replace(DefiningElementPlaceholder, definingComments, StringComparison.Ordinal));
    }

    #endregion // Methods
}
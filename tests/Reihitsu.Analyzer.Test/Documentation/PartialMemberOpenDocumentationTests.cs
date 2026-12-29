using System;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Tests for the parts of a partial member whose documentation has malformed XML, or a tag name or a <c>name</c> attribute in
/// another form. A part gets the verdict of a declaration in one part with the same comments
/// </summary>
[TestClass]
public class PartialMemberOpenDocumentationTests : PartialMemberDocumentationTestsBase
{
    #region Constants

    /// <summary>
    /// The line of a source that a test replaces with the documentation comments it verifies
    /// </summary>
    private const string OwnCommentPlaceholder = "/// <remarks>Own comment</remarks>";

    /// <summary>
    /// The same documentation comments, which every rule reports, on a declaration in one part, on a defining part, and on an
    /// implementing part, next to a part with a complete comment
    /// </summary>
    private const string ReportedOwnCommentParts = """
                                                   /// <summary>Service</summary>
                                                   public partial class C
                                                   {
                                                       /// <remarks>Own comment</remarks>
                                                       public {|RH8105:int|} {|RH8020:OnePart|}<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                                       /// <remarks>Own comment</remarks>
                                                       public partial {|RH8105:int|} {|RH8020:OwnAndComplete|}<{|RH8108:T|}>(int {|RH8101:value|});

                                                       /// <summary>Runs</summary>
                                                       /// <typeparam name="T">Element</typeparam>
                                                       /// <param name="value">Value</param>
                                                       /// <returns>Result</returns>
                                                       public partial int OwnAndComplete<T>(int value) => 0;

                                                       /// <summary>Runs</summary>
                                                       /// <typeparam name="T">Element</typeparam>
                                                       /// <param name="value">Value</param>
                                                       /// <returns>Result</returns>
                                                       public partial int CompleteAndOwn<T>(int value);

                                                       /// <remarks>Own comment</remarks>
                                                       public partial {|RH8105:int|} {|RH8020:CompleteAndOwn|}<{|RH8108:T|}>(int {|RH8101:value|}) => 0;
                                                   }
                                                   """;

    /// <summary>
    /// The same documentation comments, which no rule reports, on a declaration in one part, on a defining part, and on an
    /// implementing part, next to a part that every rule reports
    /// </summary>
    private const string NotReportedOwnCommentParts = """
                                                      /// <summary>Service</summary>
                                                      public partial class C
                                                      {
                                                          /// <remarks>Own comment</remarks>
                                                          public int OnePart<T>(int value) => 0;

                                                          /// <remarks>Own comment</remarks>
                                                          public partial int OwnAndRemarks<T>(int value);

                                                          /// <remarks>Remarks</remarks>
                                                          public partial {|RH8105:int|} {|RH8020:OwnAndRemarks|}<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

                                                          /// <remarks>Remarks</remarks>
                                                          public partial {|RH8105:int|} {|RH8020:RemarksAndOwn|}<{|RH8108:T|}>(int {|RH8101:value|});

                                                          /// <remarks>Own comment</remarks>
                                                          public partial int RemarksAndOwn<T>(int value) => 0;
                                                      }
                                                      """;

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Verifies the specification example with XML that is not well-formed: a part is judged as a declaration in one part with
    /// the same comment, whichever part carries it
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [DataRow("RH8108")]
    [DataRow("RH8020")]
    [Requirement("SHARED-DOC-022")]
    public async Task VerifySpecificationExampleMalformedXmlIsJudgedAsInOnePart(string diagnosticId)
    {
        const string source = """
                              /// <summary>
                              /// Service
                              /// </summary>
                              public partial class C
                              {
                                  /// <summary>
                                  /// Runs a & b
                                  /// </summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  public void {|RH8020:Run|}<{|RH8108:T|}>(int {|RH8101:value|})
                                  {
                                  }

                                  /// <summary>
                                  /// Starts a & b
                                  /// </summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  public partial void {|RH8020:Start|}<{|RH8108:T|}>(int {|RH8101:value|});

                                  /// <summary>
                                  /// Starts
                                  /// </summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  public partial void Start<T>(int value)
                                  {
                                  }

                                  /// <summary>
                                  /// Stops
                                  /// </summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  public partial void Stop<T>(int value);

                                  /// <summary>
                                  /// Stops a & b
                                  /// </summary>
                                  /// <typeparam name="T">Element</typeparam>
                                  /// <param name="value">Value</param>
                                  public partial void {|RH8020:Stop|}<{|RH8108:T|}>(int {|RH8101:value|})
                                  {
                                  }

                                  /// <remarks>
                                  /// Closes a & b
                                  /// </remarks>
                                  public partial void {|RH8020:Close|}();

                                  /// <summary>
                                  /// Closes
                                  /// </summary>
                                  public partial void Close()
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the specification example with a <c>name</c> attribute and a tag name that do not count: a part is judged
    /// as a declaration in one part with the same comment
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [Requirement("SHARED-DOC-022")]
    public async Task VerifySpecificationExampleOtherFormsOfNameAndTagAreJudgedAsInOnePart(string diagnosticId)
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
                                  /// <param name=" value ">Value</param>
                                  public void Run(int {|RH8101:value|})
                                  {
                                  }

                                  /// <summary>
                                  /// Starts
                                  /// </summary>
                                  /// <param name=" value ">Value</param>
                                  public partial void Start(int {|RH8101:value|});

                                  /// <summary>
                                  /// Starts
                                  /// </summary>
                                  /// <param name="value">Value</param>
                                  public partial void Start(int value)
                                  {
                                  }

                                  /// <summary>
                                  /// Closes
                                  /// </summary>
                                  /// <Param name="value">Value</Param>
                                  public void Close(int {|RH8101:value|})
                                  {
                                  }

                                  /// <summary>
                                  /// Stops
                                  /// </summary>
                                  /// <Param name="value">Value</Param>
                                  public partial void Stop(int {|RH8101:value|});

                                  /// <summary>
                                  /// Stops
                                  /// </summary>
                                  public partial void Stop(int {|RH8101:value|})
                                  {
                                  }
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the elements next to malformed XML do not count for either part when the element a rule requires stands in a later
    /// documentation comment, for every kind of malformed XML and in either comment, as on a declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comments">The documentation comments of the declaration in one part and of the parts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101", "/// <remarks>a & b</remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8105", "/// <remarks>a & b</remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8108", "/// <remarks>a & b</remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8020", "/// <remarks>a & b</remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8101", "/// <remarks>a &unknown; b</remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8105", "/// <remarks>a &unknown; b</remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8108", "/// <remarks>a &unknown; b</remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8020", "/// <remarks>a &unknown; b</remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8101", "/// <remarks><b>a</remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8105", "/// <remarks><b>a</remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8108", "/// <remarks><b>a</remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8020", "/// <remarks><b>a</remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8101", "/// <remarks><b>a</i></remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8105", "/// <remarks><b>a</i></remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8108", "/// <remarks><b>a</i></remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8020", "/// <remarks><b>a</i></remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8101", "/// <remarks><x:b>a</x:b></remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8105", "/// <remarks><x:b>a</x:b></remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8108", "/// <remarks><x:b>a</x:b></remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8020", "/// <remarks><x:b>a</x:b></remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8101", "/// <remarks><b a=\"1\" a=\"2\">a</b></remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8105", "/// <remarks><b a=\"1\" a=\"2\">a</b></remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8108", "/// <remarks><b a=\"1\" a=\"2\">a</b></remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8020", "/// <remarks><b a=\"1\" a=\"2\">a</b></remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>")]
    [DataRow("RH8101", "/// <remarks>First</remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>\n\n/// <remarks>a & b</remarks>")]
    [DataRow("RH8105", "/// <remarks>First</remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>\n\n/// <remarks>a & b</remarks>")]
    [DataRow("RH8108", "/// <remarks>First</remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>\n\n/// <remarks>a & b</remarks>")]
    [DataRow("RH8020", "/// <remarks>First</remarks>\n\n/// <summary>Runs</summary>\n/// <typeparam name=\"T\">Element</typeparam>\n/// <param name=\"value\">Value</param>\n/// <returns>Result</returns>\n\n/// <remarks>a & b</remarks>")]
    [Requirement("SHARED-DOC-022")]
    public async Task VerifyElementsOfLaterCommentNextToMalformedXmlDoNotCountForEitherPart(string diagnosticId, string comments)
    {
        await VerifyRule(diagnosticId, ReportedOwnCommentParts.Replace(OwnCommentPlaceholder, comments, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies a summary, returns, or inheritdoc element at the top level of the first documentation comment does not count for
    /// either part when the XML of a comment is malformed, as on a declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comments">The documentation comments of the declaration in one part and of the parts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8105", "/// <summary>a & b</summary>\n/// <returns>Result</returns>")]
    [DataRow("RH8020", "/// <summary>a & b</summary>\n/// <returns>Result</returns>")]
    [DataRow("RH8105", "/// <summary>Runs</summary>\n/// <returns>Result</returns>\n\n/// <remarks>a & b</remarks>")]
    [DataRow("RH8020", "/// <summary>Runs</summary>\n/// <returns>Result</returns>\n\n/// <remarks>a & b</remarks>")]
    [DataRow("RH8105", "/// <inheritdoc cref=\"C\"/>\n/// <remarks>a & b</remarks>")]
    [DataRow("RH8020", "/// <inheritdoc cref=\"C\"/>\n/// <remarks>a & b</remarks>")]
    [DataRow("RH8101", "/// <inheritdoc cref=\"C\"/>\n/// <remarks>a & b</remarks>")]
    [DataRow("RH8108", "/// <inheritdoc cref=\"C\"/>\n/// <remarks>a & b</remarks>")]
    [Requirement("SHARED-DOC-022")]
    [Requirement("SHARED-DOC-025")]
    public async Task VerifyElementsOfFirstCommentNextToMalformedXmlDoNotCountForEitherPart(string diagnosticId, string comments)
    {
        await VerifyRule(diagnosticId, ReportedOwnCommentParts.Replace(OwnCommentPlaceholder, comments, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies a <c>name</c> attribute that does not name the element, because of the form it is written in, does not count for
    /// either part, as on a declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comments">The documentation comments of the declaration in one part and of the parts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101", "/// <summary>Runs</summary>\n/// <typeparam name=\" T \">Element</typeparam>\n/// <param name=\" value \">Value</param>")]
    [DataRow("RH8108", "/// <summary>Runs</summary>\n/// <typeparam name=\" T \">Element</typeparam>\n/// <param name=\" value \">Value</param>")]
    [DataRow("RH8101", "/// <summary>Runs</summary>\n/// <typeparam name=\"@T\">Element</typeparam>\n/// <param name=\"@value\">Value</param>")]
    [DataRow("RH8108", "/// <summary>Runs</summary>\n/// <typeparam name=\"@T\">Element</typeparam>\n/// <param name=\"@value\">Value</param>")]
    [DataRow("RH8101", "/// <summary>Runs</summary>\n/// <typeparam name=\"\\u0054\">Element</typeparam>\n/// <param name=\"v\\u0061lue\">Value</param>")]
    [DataRow("RH8108", "/// <summary>Runs</summary>\n/// <typeparam name=\"\\u0054\">Element</typeparam>\n/// <param name=\"v\\u0061lue\">Value</param>")]
    [DataRow("RH8101", "/// <summary>Runs</summary>\n/// <typeparam Name=\"T\">Element</typeparam>\n/// <param Name=\"value\">Value</param>")]
    [DataRow("RH8108", "/// <summary>Runs</summary>\n/// <typeparam Name=\"T\">Element</typeparam>\n/// <param Name=\"value\">Value</param>")]
    [Requirement("SHARED-DOC-022")]
    public async Task VerifyNameAttributeInOtherFormDoesNotCountForEitherPart(string diagnosticId, string comments)
    {
        await VerifyRule(diagnosticId, ReportedOwnCommentParts.Replace(OwnCommentPlaceholder, comments, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies a <c>name</c> attribute with a character reference counts for its own part, as on a declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comments">The documentation comments of the declaration in one part and of the parts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101", "/// <summary>Runs</summary>\n/// <typeparam name=\"&#84;\">Element</typeparam>\n/// <param name=\"v&#97;lue\">Value</param>")]
    [DataRow("RH8108", "/// <summary>Runs</summary>\n/// <typeparam name=\"&#84;\">Element</typeparam>\n/// <param name=\"v&#97;lue\">Value</param>")]
    [Requirement("SHARED-DOC-022")]
    public async Task VerifyNameAttributeWithCharacterReferenceCountsForItsOwnPart(string diagnosticId, string comments)
    {
        await VerifyRule(diagnosticId, NotReportedOwnCommentParts.Replace(OwnCommentPlaceholder, comments, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies a param or typeparam element whose tag name has another letter case, a namespace prefix, or an XML
    /// namespace does not count for either part, as on a declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comments">The documentation comments of the declaration in one part and of the parts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101", "/// <Summary>Runs</Summary>\n/// <TypeParam name=\"T\">Element</TypeParam>\n/// <Param name=\"value\">Value</Param>\n/// <Returns>Result</Returns>")]
    [DataRow("RH8108", "/// <Summary>Runs</Summary>\n/// <TypeParam name=\"T\">Element</TypeParam>\n/// <Param name=\"value\">Value</Param>\n/// <Returns>Result</Returns>")]
    [DataRow("RH8101", "/// <x:summary xmlns:x=\"u\">Runs</x:summary>\n/// <x:typeparam xmlns:x=\"u\" name=\"T\">Element</x:typeparam>\n/// <x:param xmlns:x=\"u\" name=\"value\">Value</x:param>\n/// <x:returns xmlns:x=\"u\">Result</x:returns>")]
    [DataRow("RH8108", "/// <x:summary xmlns:x=\"u\">Runs</x:summary>\n/// <x:typeparam xmlns:x=\"u\" name=\"T\">Element</x:typeparam>\n/// <x:param xmlns:x=\"u\" name=\"value\">Value</x:param>\n/// <x:returns xmlns:x=\"u\">Result</x:returns>")]
    [DataRow("RH8101", "/// <summary xmlns=\"u\">Runs</summary>\n/// <typeparam xmlns=\"u\" name=\"T\">Element</typeparam>\n/// <param xmlns=\"u\" name=\"value\">Value</param>\n/// <returns xmlns=\"u\">Result</returns>")]
    [DataRow("RH8108", "/// <summary xmlns=\"u\">Runs</summary>\n/// <typeparam xmlns=\"u\" name=\"T\">Element</typeparam>\n/// <param xmlns=\"u\" name=\"value\">Value</param>\n/// <returns xmlns=\"u\">Result</returns>")]
    [Requirement("SHARED-DOC-012")]
    [Requirement("SHARED-DOC-022")]
    public async Task VerifyParameterTagNameInOtherFormDoesNotCountForEitherPart(string diagnosticId, string comments)
    {
        await VerifyRule(diagnosticId, ReportedOwnCommentParts.Replace(OwnCommentPlaceholder, comments, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies a summary or returns element whose tag name has another letter case, a namespace prefix, or an XML namespace does
    /// not count for either part, as on a declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="comments">The documentation comments of the declaration in one part and of the parts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8105", "/// <Summary>Runs</Summary>\n/// <TypeParam name=\"T\">Element</TypeParam>\n/// <Param name=\"value\">Value</Param>\n/// <Returns>Result</Returns>")]
    [DataRow("RH8020", "/// <Summary>Runs</Summary>\n/// <TypeParam name=\"T\">Element</TypeParam>\n/// <Param name=\"value\">Value</Param>\n/// <Returns>Result</Returns>")]
    [DataRow("RH8105", "/// <x:summary xmlns:x=\"u\">Runs</x:summary>\n/// <x:typeparam xmlns:x=\"u\" name=\"T\">Element</x:typeparam>\n/// <x:param xmlns:x=\"u\" name=\"value\">Value</x:param>\n/// <x:returns xmlns:x=\"u\">Result</x:returns>")]
    [DataRow("RH8020", "/// <x:summary xmlns:x=\"u\">Runs</x:summary>\n/// <x:typeparam xmlns:x=\"u\" name=\"T\">Element</x:typeparam>\n/// <x:param xmlns:x=\"u\" name=\"value\">Value</x:param>\n/// <x:returns xmlns:x=\"u\">Result</x:returns>")]
    [DataRow("RH8105", "/// <summary xmlns=\"u\">Runs</summary>\n/// <typeparam xmlns=\"u\" name=\"T\">Element</typeparam>\n/// <param xmlns=\"u\" name=\"value\">Value</param>\n/// <returns xmlns=\"u\">Result</returns>")]
    [DataRow("RH8020", "/// <summary xmlns=\"u\">Runs</summary>\n/// <typeparam xmlns=\"u\" name=\"T\">Element</typeparam>\n/// <param xmlns=\"u\" name=\"value\">Value</param>\n/// <returns xmlns=\"u\">Result</returns>")]
    [Requirement("SHARED-DOC-022")]
    [Requirement("SHARED-DOC-024")]
    public async Task VerifySummaryAndReturnsTagNameInOtherFormDoesNotCountForEitherPart(string diagnosticId, string comments)
    {
        await VerifyRule(diagnosticId, ReportedOwnCommentParts.Replace(OwnCommentPlaceholder, comments, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies the elements of an included file that is malformed XML do not count for either part, as on a declaration in one part
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8101")]
    [DataRow("RH8105")]
    [DataRow("RH8108")]
    [DataRow("RH8020")]
    [Requirement("SHARED-DOC-022")]
    public async Task VerifyElementsOfMalformedIncludedFileDoNotCountForEitherPart(string diagnosticId)
    {
        const string comments = "/// <include file='docs.xml' path='doc/members/member[@name=\"Full\"]/*'/>";

        await VerifyRule(diagnosticId,
                         ReportedOwnCommentParts.Replace(OwnCommentPlaceholder, comments, StringComparison.Ordinal),
                         documentation: SeparatorDocumentation.Replace("</doc>", string.Empty, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies a part of every member kind whose comment is malformed XML without a summary is reported by the rule for its
    /// accessibility, whatever the other part carries. The defining part of a constructor is never reported
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="markedDiagnosticId">Diagnostic ID that marks the diagnostics of the member kind in the source</param>
    /// <param name="accessibility">Accessibility of the members</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8017", "RH8017", "public")]
    [DataRow("RH8020", "RH8020", "public")]
    [DataRow("RH8022", "RH8022", "public")]
    [DataRow("RH8024", "RH8024", "public")]
    [DataRow("RH8028", "RH8028", "public")]
    [DataRow("RH8018", "RH8017", "private")]
    [DataRow("RH8021", "RH8020", "private")]
    [DataRow("RH8023", "RH8022", "private")]
    [DataRow("RH8025", "RH8024", "private")]
    [DataRow("RH8029", "RH8028", "private")]
    [Requirement("SHARED-DOC-022")]
    public async Task VerifyMalformedXmlWithoutSummaryIsReportedOnItsOwnPartOfEachMemberKind(string diagnosticId,
                                                                                             string markedDiagnosticId,
                                                                                             string accessibility)
    {
        const string source = """
                              using System;

                              /// <summary>Service</summary>
                              internal partial class C
                              {
                                  /// <remarks>a & b</remarks>
                                  public partial void {|RH8020:OwnFirst|}();

                                  /// <summary>Runs</summary>
                                  public partial void OwnFirst() { }

                                  /// <summary>Runs</summary>
                                  public partial void OwnLast();

                                  /// <remarks>a & b</remarks>
                                  public partial void {|RH8020:OwnLast|}() { }

                                  /// <remarks>a & b</remarks>
                                  public partial int {|RH8022:PropertyFirst|} { get; }

                                  /// <summary>Runs</summary>
                                  public partial int PropertyFirst => 0;

                                  /// <summary>Runs</summary>
                                  public partial int PropertyLast { get; }

                                  /// <remarks>a & b</remarks>
                                  public partial int {|RH8022:PropertyLast|} => 0;

                                  /// <remarks>a & b</remarks>
                                  public partial int {|RH8024:this|}[int index] { get; }

                                  /// <summary>Runs</summary>
                                  public partial int this[int index] => 0;

                                  /// <summary>Runs</summary>
                                  public partial int this[string index] { get; }

                                  /// <remarks>a & b</remarks>
                                  public partial int {|RH8024:this|}[string index] => 0;

                                  /// <remarks>a & b</remarks>
                                  public partial event Action {|RH8028:EventFirst|};

                                  /// <summary>Runs</summary>
                                  public partial event Action EventFirst { add { } remove { } }

                                  /// <summary>Runs</summary>
                                  public partial event Action EventLast;

                                  /// <remarks>a & b</remarks>
                                  public partial event Action {|RH8028:EventLast|} { add { } remove { } }

                                  /// <remarks>a & b</remarks>
                                  public partial C(int size);

                                  /// <summary>Runs</summary>
                                  public partial C(int size) { }

                                  /// <summary>Runs</summary>
                                  public partial C(string name);

                                  /// <remarks>a & b</remarks>
                                  public partial {|RH8017:C|}(string name) { }
                              }
                              """;

        await VerifyRule(diagnosticId,
                         source.Replace("public partial", $"{accessibility} partial", StringComparison.Ordinal)
                               .Replace($"{{|{markedDiagnosticId}:", $"{{|{diagnosticId}:", StringComparison.Ordinal));
    }

    #endregion // Tests
}
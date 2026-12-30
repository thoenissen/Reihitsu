using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes;
using Reihitsu.Analyzer.CodeFixes.Rules.Documentation;
using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Tests for <see cref="RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer"/> and
/// <see cref="RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzerTests : BatchCodeFixTestsBase<RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer, RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixProvider>
{
    #region Fields

    /// <summary>
    /// The known documentation tags
    /// </summary>
    private static readonly string[] _knownTags = [
                                                      "a",
                                                      "b",
                                                      "br",
                                                      "c",
                                                      "code",
                                                      "completionlist",
                                                      "description",
                                                      "example",
                                                      "exception",
                                                      "i",
                                                      "include",
                                                      "inheritdoc",
                                                      "item",
                                                      "list",
                                                      "listheader",
                                                      "para",
                                                      "param",
                                                      "paramref",
                                                      "permission",
                                                      "remarks",
                                                      "returns",
                                                      "see",
                                                      "seealso",
                                                      "summary",
                                                      "term",
                                                      "typeparam",
                                                      "typeparamref",
                                                      "u",
                                                      "value"
                                                  ];

    #endregion // Fields

    #region Tests

    /// <summary>
    /// Verifies that known tags in another casing are reported at the top level, nested, in a later documentation comment, in a
    /// comment behind code, and in both comment forms
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8205-001")]
    [Requirement("SHARED-DOC-004")]
    public async Task KnownTagsInAnotherCasingAreReported()
    {
        const string source = """
                              class C
                              {
                                  /// <{|RH8205:Summary|}>Gets the value.</Summary>
                                  int A => 0;

                                  /// <summary>Runs</summary>
                                  /// <{|RH8205:PARAM|} name="x">The x.</PARAM>
                                  /// <remarks>Like <{|RH8205:SEE|} cref="A"/>.</remarks>
                                  void M(int x)
                                  {
                                  }

                                  /** <{|RH8205:Summary|}>First</Summary>
                                   * <{|RH8205:Remarks|}>Second</Remarks> */
                                  int B;

                                  /// <summary>First</summary>

                                  /// <{|RH8205:Remarks|}>Second</Remarks>
                                  int D;

                                  int E; /// <{|RH8205:Summary|}>Behind code</Summary>
                                  int F;

                                  /// <summary>One<{|RH8205:BR|}/>two <{|RH8205:B|}>bold</B></summary>
                                  int G;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that tags in lower case, unknown tags, and text that only looks like a tag are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8205-002")]
    public async Task LowerCaseTagsUnknownTagsAndTextAreNotReported()
    {
        const string source = """
                              class C
                              {
                                  /// <summary>Text</summary>
                                  /// <Custom>Text</Custom>
                                  /// <custom>Text</Custom>
                                  int A;

                                  /// <summary>Writes &lt;Summary&gt; and <![CDATA[<Summary>]]></summary>
                                  /// <!-- <Summary>Text</Summary> -->
                                  int B;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that elements with a prefix, and elements in a default XML namespace, are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8205-003")]
    [Requirement("SHARED-DOC-023")]
    public async Task ElementsWithAPrefixOrInANamespaceAreNotReported()
    {
        const string source = """
                              class C
                              {
                                  /// <x:Summary xmlns:x="urn:x">Text</x:Summary>
                                  int A;

                                  /// <Summary xmlns="urn:x">Text</Summary>
                                  int B;

                                  /// <custom xmlns="urn:x"><Para>Text</Para></custom>
                                  int D;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a declared prefix the element does not use and an empty default namespace leave the element reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8205-003")]
    [Requirement("SHARED-DOC-023")]
    public async Task ElementsInNoNamespaceAreReported()
    {
        const string source = """
                              class C
                              {
                                  /// <{|RH8205:Summary|} xmlns:x="urn:x">Text</Summary>
                                  int A;

                                  /// <{|RH8205:Summary|} xmlns="">Text</Summary>
                                  int B;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an element is reported whichever of its two tags has the other casing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8205-004")]
    [Requirement("RH8205-001")]
    public async Task ElementsWhoseTagsDifferInCasingAreReported()
    {
        const string source = """
                              class C
                              {
                                  /// <{|RH8205:Summary|}>Text</summary>
                                  int A;

                                  /// <summary>Text</{|RH8205:Summary|}>
                                  int B;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an element without an end tag, or with an end tag of another name, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8205-004")]
    public async Task ElementsWithoutAnEndTagOfTheirNameAreNotReported()
    {
        const string source = """
                              class C
                              {
                                  /// <summary>Holds a List<Item></summary>
                                  int A;

                                  /// <Summary>Text
                                  int B;

                                  /// <Summary>Text</remarks>
                                  int D;

                                  /// <custom>Text</Summary>
                                  int E;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an element is not reported when an element of the same name around it has no end tag of that name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8205-004")]
    public async Task ElementsInAnUnclosedElementOfTheSameNameAreNotReported()
    {
        const string source = """
                              class C
                              {
                                  /// <summary>Repository for IList<Summary></summary>
                                  int A;

                                  /// <value>An Option<value></Value>
                                  int B;

                                  /// <remarks><Para>One <Para>Two</Para></remarks>
                                  int D;

                                  /// <remarks><list><item>A List<Item></item></list></remarks>
                                  int E;

                                  /// <summary>One <para>IList<Summary></summary>
                                  int F;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an element is reported when the element of the same name around it has its own end tag, and that an empty
    /// element is reported also in an unclosed element of the same name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8205-004")]
    public async Task ElementsInAClosedElementOfTheSameNameAndEmptyElementsAreReported()
    {
        const string source = """
                              class C
                              {
                                  /// <list><item>a<list><{|RH8205:Item|}>b</item></list></item></list>
                                  int A;

                                  /// <remarks>One <see cref="C"> and <{|RH8205:See|} cref="C"/></remarks>
                                  int B;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that the content of a code element is not reported, whatever the casing of the outer tag, and that the outer tag is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8205-005")]
    public async Task ContentOfCodeElementsIsNotReported()
    {
        const string source = """
                              class C
                              {
                                  /// <summary>Reads the file</summary>
                                  /// <example>
                                  /// <{|RH8205:Para|}>A file:</Para>
                                  /// <code><List><Item>1</Item></List></code>
                                  /// </example>
                                  /// <remarks>Written as <{|RH8205:C|}><Value>1</Value></C></remarks>
                                  int A;

                                  /// <remarks>Written as <c><See cref="C"/></c></remarks>
                                  int B;

                                  /// <remarks>Foo<C> then <Para>Text</Para></remarks>
                                  int D;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an element has one diagnostic, on the name in the start tag, or in the end tag when only that one is wrong
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8205-006")]
    public async Task EachElementHasOneDiagnosticOnItsName()
    {
        const string source = """
                              class C
                              {
                                  /// <{|RH8205:Remarks|}>
                                  /// Text with <{|RH8205:See|} cref="C"/>
                                  /// </REMARKS>
                                  int A;

                                  /// <remarks>Text</{|RH8205:Remarks|}>
                                  int B;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a comment behind an attribute list, in a method body, or detached by an ordinary comment is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8205-007")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task CommentsThatDocumentNothingAreNotReported()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  [Obsolete]
                                  /// <Summary>Behind an attribute list</Summary>
                                  int A;

                                  void M()
                                  {
                                      /// <Summary>In a method body</Summary>
                                      int a = 0;
                                  }

                                  /// <Summary>Detached by the comment below</Summary>
                                  // An ordinary comment
                                  /// <summary>B</summary>
                                  int B;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that the fix, one after another and with one Fix All application, writes the names of both tags in lower case and
    /// keeps attributes, content, white space, and line breaks in both comment forms
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8205-008")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-FIX-006")]
    public async Task FixWritesOnlyTheTagNamesInLowerCase(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <{|RH8205:Summary|}>Gets the value.</Summary>
                                  int A => 0;

                                  /// <summary>Runs</summary>
                                  /// <{|RH8205:PARAM|}   name='x'>The x &amp; more.</PARAM >
                                  /// <{|RH8205:SEE|} cref="A"/>
                                  void M(int x)
                                  {
                                  }

                                  /** <{|RH8205:Remarks|}>
                                   *   Text with <{|RH8205:See|} cref="A"/>
                                   * </Remarks> */
                                  int B;

                                  /// <{|RH8205:Summary|}>Text</summary>
                                  int D;

                                  /// <summary>Text</{|RH8205:Summary|}>
                                  int E;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>Gets the value.</summary>
                                       int A => 0;

                                       /// <summary>Runs</summary>
                                       /// <param   name='x'>The x &amp; more.</param >
                                       /// <see cref="A"/>
                                       void M(int x)
                                       {
                                       }

                                       /** <remarks>
                                        *   Text with <see cref="A"/>
                                        * </remarks> */
                                       int B;

                                       /// <summary>Text</summary>
                                       int D;

                                       /// <summary>Text</summary>
                                       int E;
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that every known tag is reported in upper case, as an element with two tags and as an empty element, and that the
    /// fix writes it in lower case
    /// </summary>
    /// <param name="format">Format of an element, from the name in its first tag and the name in its end tag</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<{0}>x</{1}>")]
    [DataRow("<{0}/>")]
    [Requirement("RH8205-001")]
    [Requirement("RH8205-008")]
    public async Task EveryKnownTagIsReportedAndFixed(string format)
    {
        var source = CreateComment(_knownTags.Select(tag => string.Format(CultureInfo.InvariantCulture,
                                                                          format,
                                                                          $"{{|RH8205:{tag.ToUpperInvariant()}|}}",
                                                                          tag.ToUpperInvariant())));
        var fixedSource = CreateComment(_knownTags.Select(tag => string.Format(CultureInfo.InvariantCulture, format, tag, tag)));

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that names that are no known tag are not reported, the tags of other tools and misspelled ones included
    /// </summary>
    /// <param name="comment">Content of the documentation comment, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<Placeholder>x</Placeholder>")]
    [DataRow("<Preliminary/>")]
    [DataRow("<Threadsafety/>")]
    [DataRow("<Sumary>x</Sumary>")]
    [DataRow("<Summaries>x</Summaries>")]
    [DataRow("<Em>x</Em>")]
    [DataRow("<P>x</P>")]
    [DataRow("<Block>x</Block>")]
    [Requirement("RH8205-002")]
    public async Task UnknownTagsAreNotReported(string comment)
    {
        await Verify(CreateField(comment));
    }

    /// <summary>
    /// Verifies that a tag with the letter I is reported and written in lower case under a culture whose casing of that letter differs
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8205-001")]
    [Requirement("RH8205-008")]
    public async Task NamesAreComparedAndWrittenIndependentlyOfTheCulture()
    {
        const string source = """
                              class C
                              {
                                  /// <{|RH8205:LIST|}><{|RH8205:ITEM|}>x</ITEM></LIST>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <list><item>x</item></list>
                                       int A;
                                   }
                                   """;

        var culture = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");

            Assert.AreEqual("ı", "I".ToLower(CultureInfo.CurrentCulture), "The culture must have a casing of its own.");

            await Verify(source, fixedSource);
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    /// <summary>
    /// Verifies every combination of casings of an unclosed element, an element of the same name in it, and the one end
    /// tag
    /// </summary>
    /// <param name="comment">Content of the documentation comment, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<summary>IList<Summary></summary>")]
    [DataRow("<value>Option<value></Value>")]
    [DataRow("<summary>IList<Summary></Summary>")]
    [DataRow("<Value>Option<value></Value>")]
    [DataRow("<Value>Option<Value></Value>")]
    [DataRow("<Value>Option<Value></value>")]
    [DataRow("<Value>Option<value></value>")]
    [DataRow("<value>Option<value></value>")]
    [Requirement("RH8205-004")]
    public async Task NoTagIsReportedWhereAnEndTagStandsForTwoStartTags(string comment)
    {
        await Verify(CreateField(comment));
    }

    /// <summary>
    /// Verifies that an unclosed element at any depth around the inner one of the same name counts
    /// </summary>
    /// <param name="comment">Content of the documentation comment, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<summary>One <para>IList<Summary></summary>")]
    [DataRow("<remarks><list><item>List<Item></item></list></remarks>")]
    [DataRow("<remarks><para>A <para>B <Para>C</Para></para></remarks>")]
    [Requirement("RH8205-004")]
    public async Task NoTagIsReportedWhereAnEndTagStandsForAStartTagAtAnyDepth(string comment)
    {
        await Verify(CreateField(comment));
    }

    /// <summary>
    /// Verifies that an element with both tags is reported and fixed in an unclosed element of another name, a name with a prefix
    /// included, and in a closed element of the same name
    /// </summary>
    /// <param name="comment">Content of the documentation comment, with markup for every expected diagnostic</param>
    /// <param name="fixedComment">Content of the documentation comment after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<remarks>List<Item> and <{|RH8205:Para|}>x</Para></remarks>", "<remarks>List<Item> and <para>x</para></remarks>")]
    [DataRow("<remarks xmlns:x=\"u\"><x:para>One <{|RH8205:Para|}>x</Para></remarks>", "<remarks xmlns:x=\"u\"><x:para>One <para>x</para></remarks>")]
    [DataRow("<list><item>a<list><{|RH8205:Item|}>b</item></list></item></list>", "<list><item>a<list><item>b</item></list></item></list>")]
    [DataRow("<{|RH8205:Para|}>a<{|RH8205:PARA|}>b</para></Para>", "<para>a<para>b</para></para>")]
    [Requirement("RH8205-004")]
    [Requirement("RH8205-008")]
    public async Task AnUnclosedElementOfAnotherNameDoesNotMatter(string comment, string fixedComment)
    {
        await Verify(CreateField(comment), CreateField(fixedComment));
    }

    /// <summary>
    /// Verifies that an end tag with a prefix, and an end tag without a start tag, belong to no element
    /// </summary>
    /// <param name="comment">Content of the documentation comment, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<remarks xmlns:x=\"u\"><Para>x</x:Para></remarks>")]
    [DataRow("</Summary>")]
    [Requirement("RH8205-004")]
    public async Task AnEndTagOfAnotherNameIsNoEndTagOfTheElement(string comment)
    {
        await Verify(CreateField(comment));
    }

    /// <summary>
    /// Verifies that the innermost default namespace declaration decides, on an element with a prefix as well, and that a prefix
    /// alone leaves out an empty element
    /// </summary>
    /// <param name="comment">Content of the documentation comment, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<x:See xmlns:x=\"u\"/>")]
    [DataRow("<See xmlns=\"u\"/>")]
    [DataRow("<x:custom xmlns:x=\"u\" xmlns=\"v\"><Para>x</Para></x:custom>")]
    [DataRow("<custom xmlns=\"\"><list xmlns=\"u\"><Item>x</Item></list></custom>")]
    [Requirement("RH8205-003")]
    [Requirement("SHARED-DOC-023")]
    public async Task ElementsInTheNamespaceOfTheInnermostDeclarationAreNotReported(string comment)
    {
        await Verify(CreateField(comment));
    }

    /// <summary>
    /// Verifies that an element is reported when an empty declaration ends the default namespace around it, when only a prefix is
    /// declared around it, and behind an element with a namespace
    /// </summary>
    /// <param name="comment">Content of the documentation comment, with markup for every expected diagnostic</param>
    /// <param name="fixedComment">Content of the documentation comment after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<custom xmlns=\"u\"><{|RH8205:Para|} xmlns=\"\">x</Para></custom>", "<custom xmlns=\"u\"><para xmlns=\"\">x</para></custom>")]
    [DataRow("<x:custom xmlns:x=\"u\"><{|RH8205:Para|}>x</Para></x:custom>", "<x:custom xmlns:x=\"u\"><para>x</para></x:custom>")]
    [DataRow("<custom xmlns=\"u\">x</custom><{|RH8205:Para|}>x</Para>", "<custom xmlns=\"u\">x</custom><para>x</para>")]
    [Requirement("RH8205-003")]
    [Requirement("SHARED-DOC-023")]
    [Requirement("RH8205-008")]
    public async Task ElementsOutsideOfADefaultNamespaceAreReported(string comment, string fixedComment)
    {
        await Verify(CreateField(comment), CreateField(fixedComment));
    }

    /// <summary>
    /// Verifies that only the outer code tag is reported, whatever its casing, and that an empty code element, a code element with a
    /// prefix or in a namespace, and one in front of the element leave the element reported
    /// </summary>
    /// <param name="comment">Content of the documentation comment, with markup for every expected diagnostic</param>
    /// <param name="fixedComment">Content of the documentation comment after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<{|RH8205:Code|}><Para>x</Para></Code>", "<code><Para>x</Para></code>")]
    [DataRow("<{|RH8205:C|}/><{|RH8205:Para|}>x</Para>", "<c/><para>x</para>")]
    [DataRow("<c>x</c><{|RH8205:Para|}>x</Para>", "<c>x</c><para>x</para>")]
    [DataRow("<x:code xmlns:x=\"u\"><{|RH8205:Para|}>x</Para></x:code>", "<x:code xmlns:x=\"u\"><para>x</para></x:code>")]
    [DataRow("<code xmlns=\"u\"><{|RH8205:Para|} xmlns=\"\">x</Para></code>", "<code xmlns=\"u\"><para xmlns=\"\">x</para></code>")]
    [Requirement("RH8205-005")]
    [Requirement("RH8205-008")]
    public async Task ElementsOutsideOfCodeElementsAreReported(string comment, string fixedComment)
    {
        await Verify(CreateField(comment), CreateField(fixedComment));
    }

    /// <summary>
    /// Verifies that the content of a code element is not reported at any depth, a code element in it included
    /// </summary>
    /// <param name="comment">Content of the documentation comment, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<code><custom><list><Item>x</Item></list></custom></code>")]
    [DataRow("<c><Code>x</Code><See/></c>")]
    [DataRow("<code>One <Para>x</Para>")]
    [Requirement("RH8205-005")]
    public async Task ContentOfCodeElementsAtAnyDepthIsNotReported(string comment)
    {
        await Verify(CreateField(comment));
    }

    /// <summary>
    /// Verifies that the documentation of a type, a delegate, an enum member, and members with attributes and modifiers is reported
    /// and fixed in both comment forms
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8205-001")]
    [Requirement("RH8205-008")]
    public async Task CommentsOfEveryDocumentableDeclarationAreReported()
    {
        const string source = """
                              /// <{|RH8205:Summary|}>x</Summary>
                              [System.Obsolete]
                              public class C
                              {
                                  /** <{|RH8205:Summary|}>x</Summary> */
                                  [System.Obsolete]
                                  public C()
                                  {
                                  }

                                  /// <{|RH8205:Summary|}>x</Summary>
                                  public event System.Action E;

                                  /** <{|RH8205:Summary|}>x</Summary> */
                                  public int this[int index] => index;
                              }

                              /// <{|RH8205:Summary|}>x</Summary>
                              public delegate void D();

                              /// <summary>x</summary>
                              public enum N
                              {
                                  /// <{|RH8205:Summary|}>x</Summary>
                                  First,

                                  /** <{|RH8205:Summary|}>x</Summary> */
                                  Second
                              }
                              """;
        const string fixedSource = """
                                   /// <summary>x</summary>
                                   [System.Obsolete]
                                   public class C
                                   {
                                       /** <summary>x</summary> */
                                       [System.Obsolete]
                                       public C()
                                       {
                                       }

                                       /// <summary>x</summary>
                                       public event System.Action E;

                                       /** <summary>x</summary> */
                                       public int this[int index] => index;
                                   }

                                   /// <summary>x</summary>
                                   public delegate void D();

                                   /// <summary>x</summary>
                                   public enum N
                                   {
                                       /// <summary>x</summary>
                                       First,

                                       /** <summary>x</summary> */
                                       Second
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a comment in front of a namespace, a parameter, an accessor, or a local function, and behind the last member, in
    /// either comment form, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8205-007")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task CommentsInFrontOfOtherCodeAreNotReported()
    {
        const string source = """
                              /// <Summary>x</Summary>
                              namespace N
                              {
                                  class C
                                  {
                                      int P
                                      {
                                          /// <Summary>x</Summary>
                                          get;
                                          /** <Summary>x</Summary> */
                                          set;
                                      }

                                      void M(/** <Summary>x</Summary> */ int x)
                                      {
                                          /// <Summary>x</Summary>
                                          void L()
                                          {
                                          }

                                          L();
                                      }

                                      /** <Summary>x</Summary> */
                                      /// <Summary>x</Summary>
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a directive between two documentation comments detaches the first one, and that a directive or an ordinary
    /// comment between the last one and its declaration does not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8205-007")]
    [Requirement("SHARED-COMMENT-001")]
    [Requirement("SHARED-DOC-004")]
    public async Task OnlyCommentsBehindTheLastSeparatorAreReported()
    {
        const string source = """
                              class C
                              {
                                  /// <Summary>x</Summary>
                              #pragma warning disable CS0169
                                  /// <{|RH8205:Remarks|}>x</Remarks>
                              #pragma warning restore CS0169
                                  // An ordinary comment
                                  int A;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a blank line ends a comment, so that a start tag in front of it and an end tag behind it are no element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8205-004")]
    public async Task NoTagIsReportedInACommentThatABlankLineSplits()
    {
        const string source = """
                              class C
                              {
                                  /// <Summary>

                                  /// x</Summary>
                                  int A;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that the names of tags whose attributes or closing brackets stand on later lines are the only change
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8205-006")]
    [Requirement("RH8205-008")]
    public async Task TagsWrittenOverSeveralLinesAreFixedInPlace(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <{|RH8205:Param|}
                                  ///     name="x"
                                  /// >x</Param
                                  /// >
                                  void M(int x)
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <param
                                       ///     name="x"
                                       /// >x</param
                                       /// >
                                       void M(int x)
                                       {
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment that starts behind code and goes on below it is reported and fixed where it stands
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8205-001")]
    [Requirement("RH8205-008")]
    [Requirement("SHARED-DOC-004")]
    public async Task ACommentThatStartsBehindCodeIsFixedInPlace(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int E; /// <{|RH8205:Summary|}>
                                  /// x</Summary>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int E; /// <summary>
                                       /// x</summary>
                                       int A;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that an element with both tags is reported and fixed in a comment that is malformed for another reason
    /// </summary>
    /// <param name="comment">Content of the documentation comment, with markup for every expected diagnostic</param>
    /// <param name="fixedComment">Content of the documentation comment after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<{|RH8205:Summary|}>a & b</Summary>", "<summary>a & b</summary>")]
    [Requirement("RH8205-001")]
    [Requirement("RH8205-008")]
    public async Task AnElementInMalformedXmlIsReported(string comment, string fixedComment)
    {
        await Verify(CreateField(comment), CreateField(fixedComment));
    }

    /// <summary>
    /// Verifies that a tag is reported in the documentation modes that parse documentation comments and not in the one that does not
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="comment">Content of the documentation comment, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(DocumentationMode.None, "<Summary>x</Summary>")]
    [DataRow(DocumentationMode.Parse, "<{|RH8205:Summary|}>x</Summary>")]
    [DataRow(DocumentationMode.Diagnose, "<{|RH8205:Summary|}>x</Summary>")]
    [Requirement("RH8205-001")]
    [Requirement("SHARED-DOC-008")]
    public async Task TagsAreReportedOnlyWhenDocumentationIsParsed(DocumentationMode documentationMode, string comment)
    {
        await Verify(CreateField(comment),
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                      projectId,
                                                                                                                      documentationMode)));
    }

    /// <summary>
    /// Verifies that one fix corrects both tags of the outer element, and that the reported element in it keeps its tags
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8205-008")]
    public async Task FixOfAnElementKeepsTheTagsOfAReportedElementInIt()
    {
        const string source = """
                              class C
                              {
                                  /// <Remarks>a <Para>b</Para> c</REMARKS>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <remarks>a <Para>b</Para> c</remarks>
                                       int A;
                                   }
                                   """;

        Assert.AreEqual(fixedSource, await ApplyCodeFixAsync(source));
    }

    /// <summary>
    /// Verifies that the fix of the second of two elements with identical text on one line changes the second and not the first
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8205-008")]
    public async Task FixOfOneOfTwoIdenticalElementsChangesOnlyThatOne()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks><Para>a</Para><Para>a</Para></remarks>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <remarks><Para>a</Para><para>a</para></remarks>
                                       int A;
                                   }
                                   """;

        var actualSource = await TryApplyCodeFixAtAsync(source,
                                                        RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer.DiagnosticId,
                                                        static root => root.DescendantNodes(descendIntoTrivia: true)
                                                                           .OfType<XmlElementSyntax>()
                                                                           .Last()
                                                                           .StartTag
                                                                           .Name
                                                                           .GetLocation());

        Assert.AreEqual(fixedSource, actualSource);
    }

    /// <summary>
    /// Verifies that one Fix All application corrects reported elements nested in each other, and several on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8205-008")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllCorrectsNestedElementsInOneIteration(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <{|RH8205:Remarks|}><{|RH8205:List|}><{|RH8205:Item|}>a <{|RH8205:See|} cref="C"/></Item><{|RH8205:Item|}>a <{|RH8205:See|} cref="C"/></item></List></Remarks>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <remarks><list><item>a <see cref="C"/></item><item>a <see cref="C"/></item></list></remarks>
                                       int A;
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the name in an attribute, in the text, and in an XML comment inside the element stays as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8205-008")]
    public async Task FixKeepsAttributesAndTextThatHoldTheName()
    {
        const string source = """
                              class C
                              {
                                  /// <{|RH8205:Summary|} Summary="Summary">Summary <!-- <Summary> --> &lt;Summary&gt;</Summary>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary Summary="Summary">Summary <!-- <Summary> --> &lt;Summary&gt;</summary>
                                       int A;
                                   }
                                   """;

        await VerifyExactCodeFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the indentation, the spacing, and a tab inside the comment stay as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8205-008")]
    [Requirement("SHARED-FIX-006")]
    public async Task FixFormatsNeitherTheCommentNorTheCodeAroundIt()
    {
        const string source = """
                              class C
                              {
                                int  B=1 ;


                                    ///→<{|RH8205:Summary|}>  a  </Summary>
                                      ///  b
                                int  A=2 ;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                     int  B=1 ;


                                         ///→<summary>  a  </summary>
                                           ///  b
                                     int  A=2 ;
                                   }
                                   """;

        await VerifyExactCodeFix(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource));
    }

    /// <summary>
    /// Verifies that the line breaks inside the element stay as written in a document with mixed line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8205-008")]
    public async Task FixKeepsMixedLineBreaksInTheElement()
    {
        const string source = """
                              class C
                              {
                                  /// <{|RH8205:Summary|}>¶
                                  /// x
                                  /// </Summary>¶
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>¶
                                       /// x
                                       /// </summary>¶
                                       int A;
                                   }
                                   """;

        await VerifyExactCodeFix(WriteMarkedEndOfLines(source, "\n", "\r\n"), WriteMarkedEndOfLines(fixedSource, "\n", "\r\n"));
    }

    /// <summary>
    /// Verifies that a syntax error elsewhere in the document does not withhold the fix, which formats nothing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8205-008")]
    public async Task FixIsOfferedInADocumentWithASyntaxError()
    {
        const string source = """
                              class C
                              {
                                  /// <Summary>x</Summary>
                                  int A;

                                  void N(
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>x</summary>
                                       int A;

                                       void N(
                                   }
                                   """;

        Assert.AreEqual(fixedSource, await ApplyCodeFixAsync(source));
    }

    /// <summary>
    /// Verifies that the diagnostic is reported without a fix in a document whose text another build compiles as code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-012")]
    public async Task NoFixIsOfferedInADocumentWithAHidingCarrier(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <{|RH8205:Summary|}>x</Summary>
                                  void M()
                                  {
                              #if !X
                                      /*
                              #else
                                      var s = @"
                                      */
                                      //";
                              #endif
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the diagnostic is reported without a fix in a document that holds a tab RH5601 reports
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-015")]
    public async Task NoFixIsOfferedInADocumentWithAReportedTab()
    {
        const string source = """
                              class C
                              {
                                  /// <{|RH8205:Summary|}>x</Summary>
                                  int A;
                              →int B;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ExpandWhitespaceMarkers(source));
    }

    /// <summary>
    /// Verifies that one action is offered for a diagnostic and that its title names the correction
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8205-008")]
    public async Task FixIsOneActionWithItsTitle()
    {
        const string source = """
                              class C
                              {
                                  /// <Summary>x</Summary>
                                  int A;
                              }
                              """;

        var actions = await GetCodeFixActionsAsync(source,
                                                   RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer.DiagnosticId,
                                                   static root => root.DescendantNodes(descendIntoTrivia: true)
                                                                      .OfType<XmlElementSyntax>()
                                                                      .Single()
                                                                      .StartTag
                                                                      .Name
                                                                      .GetLocation());

        Assert.HasCount(1, actions);
        Assert.AreEqual(CodeFixResources.RH8205Title, actions[0].Title);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates a field with a documentation comment of one line
    /// </summary>
    /// <param name="comment">Content of the documentation comment</param>
    /// <returns>The source</returns>
    private static string CreateField(string comment)
    {
        return CreateComment([comment]);
    }

    /// <summary>
    /// Creates a field with a documentation comment
    /// </summary>
    /// <param name="lines">Lines of the documentation comment</param>
    /// <returns>The source</returns>
    private static string CreateComment(IEnumerable<string> lines)
    {
        return $"class C\n{{\n{string.Concat(lines.Select(static line => $"    /// {line}\n"))}    int A;\n}}";
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string source = """
                              class C
                              {
                                  /// <{|#0:Summary|}>x</Summary>
                                  /// <remarks>x</{|#1:Remarks|}>
                                  int A;

                                  /** <{|#2:Value|}>x <{|#3:See|} cref="C"/></value> */
                                  int B => 0;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>x</summary>
                                       /// <remarks>x</remarks>
                                       int A;

                                       /** <value>x <see cref="C"/></value> */
                                       int B => 0;
                                   }
                                   """;

        return new FixAllScenario(source, fixedSource, Diagnostics(RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    #endregion // BatchCodeFixTestsBase
}
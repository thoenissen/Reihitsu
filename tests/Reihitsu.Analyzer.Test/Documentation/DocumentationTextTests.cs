using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Tests for when a summary, or a description of a parameter, a type parameter, or a return value, has text, in every rule that
/// asks for one
/// </summary>
[TestClass]
public class DocumentationTextTests : DocumentationRulesTestsBase
{
    #region Fields

    /// <summary>
    /// Contents of an element without text
    /// </summary>
    private static readonly string[] _contentsWithoutText = [
                                                                " ",
                                                                "&#x200B;",
                                                                "&#xAD;",
                                                                "&#x2060;",
                                                                "&#xFEFF;",
                                                                "&#x7F;",
                                                                "&#x9F;",
                                                                "&#xE0001;",
                                                                "&#x200B;&#32;&#x7F;",
                                                                "\u200B",
                                                                "\u007F",
                                                                "\uFEFF",
                                                                "\U000E0001",
                                                                "<!-- later -->",
                                                                "<?pi ?>",
                                                                "<?pi data?>",
                                                                "<![CDATA[]]>",
                                                                "<![CDATA[ ]]>",
                                                                "<![CDATA[\u200B]]>",
                                                                "<![CDATA[\n/// ]]>",
                                                                "<para/>",
                                                                "<para></para>",
                                                                "<c></c>",
                                                                "<c>&#xAD;</c>",
                                                                "<br/>",
                                                                "<img src=\"a.png\"/>",
                                                                "<code source=\"a.cs\"/>",
                                                                "<exception cref=\"string\"/>",
                                                                "<list type=\"bullet\"><item><description></description></item></list>",
                                                                "<para><c><!-- c --></c><c> </c></para>",
                                                                "\n/// <para>\n/// <c>\n/// </c>\n/// </para>\n/// ",
                                                                "<see/>",
                                                                "<see></see>",
                                                                "<see cref=\"\"/>",
                                                                "<see cref=\" \"/>",
                                                                "<see cref=\"!:\"/>",
                                                                "<see cref=\"T:\"/>",
                                                                "<see cref=\"T:\"></see>",
                                                                "<see cref=\"T: \"/>",
                                                                "<see cref=\"T:&#x200B;\"/>",
                                                                "<see cref=\"X:\"/>",
                                                                "<see cref=\"&#84;:\"/>",
                                                                "<see xmlns=\"\"/>",
                                                                "<see xmlns=\"urn:x\"/>",
                                                                "<see langword=\"\"/>",
                                                                "<see langword=\" \"/>",
                                                                "<see langword=\"&#x200B;\"/>",
                                                                "<see cref=\"string\"> </see>",
                                                                "<see cref=\"string\">\n/// </see>",
                                                                "<see cref=\"string\">&#x200B;</see>",
                                                                "<see cref=\"string\"><!-- c --></see>",
                                                                "<see cref=\"string\"><?pi ?></see>",
                                                                "<see cref=\"string\" xml:space=\"preserve\"> </see>",
                                                                "<see cref=\"string\"><c></c></see>",
                                                                "<seealso/>",
                                                                "<seealso cref=\"string\"> </seealso>",
                                                                "<seealso cref=\"T:\"/>",
                                                                "<paramref/>",
                                                                "<paramref name=\"\"/>",
                                                                "<paramref name=\"&#x200B;\"/>",
                                                                "<paramref cref=\"\"/>",
                                                                "<paramref cref=\"T:\"/>",
                                                                "<typeparamref/>",
                                                                "<a/>",
                                                                "<a href=\"\"/>",
                                                                "<a cref=\"T:\"/>",
                                                                "<a href=\"https://example.com\"> </a>",
                                                                "<SEE cref=\"string\"/>",
                                                                "<SeeAlso cref=\"string\"/>",
                                                                "<ParamRef name=\"a\"/>",
                                                                "<TypeParamRef name=\"T\"/>",
                                                                "<A href=\"https://example.com\"/>",
                                                                "<Inheritdoc/>",
                                                                "<INHERITDOC cref=\"string\"/>",
                                                                "<x:see xmlns:x=\"urn:x\" cref=\"string\"/>",
                                                                "<x:inheritdoc xmlns:x=\"urn:x\"/>",
                                                                "<para xmlns=\"urn:x\"><see cref=\"string\"/></para>"
                                                            ];

    /// <summary>
    /// Contents of an element with text
    /// </summary>
    private static readonly string[] _contentsWithText = [
                                                             "&#x3164;",
                                                             "&#x2800;",
                                                             "&#x1F600;",
                                                             "&#xE000;",
                                                             "\u3164",
                                                             "\U0001F600",
                                                             "&#x200B;.",
                                                             "*",
                                                             "<![CDATA[Reads a < b]]>",
                                                             "<![CDATA[&#x200B;]]>",
                                                             "<c>Text</c>",
                                                             "<para/>Text",
                                                             "<!-- c -->Text",
                                                             "<para><c></c><c>Text</c></para>",
                                                             "\n/// <para>\n/// <c>Text</c>\n/// </para>\n/// ",
                                                             "<list type=\"bullet\"><item><description>Text</description></item></list>",
                                                             "<see cref=\"string\"/>",
                                                             "<see cref=\"string\"></see>",
                                                             "<see cref=\"string\">Text</see>",
                                                             "<see cref=\"Unknown\"/>",
                                                             "<see cref=\"!:Unknown\"/>",
                                                             "<see cref=\"T:Unknown\"/>",
                                                             "<see cref=\":\"/>",
                                                             "<see cref=\"::\"/>",
                                                             "<see cref=\"T:\" langword=\"null\"/>",
                                                             "<see langword=\"T:\"/>",
                                                             "<see xmlns:x=\"urn:x\"/>",
                                                             "<see xmlns=\"\" cref=\"string\"/>",
                                                             "<see langword=\"null\"/>",
                                                             "<see langword=\"&#x3164;\"/>",
                                                             "<see href=\"https://example.com\"/>",
                                                             "<see other=\"bar\"/>",
                                                             "<see>Text</see>",
                                                             "<seealso cref=\"string\"/>",
                                                             "<seealso href=\"https://example.com\"></seealso>",
                                                             "<paramref name=\"a\"/>",
                                                             "<paramref cref=\"string\"/>",
                                                             "<paramref name=\"a\"> </paramref>",
                                                             "<paramref name=\"a\"><c></c></paramref>",
                                                             "<typeparamref name=\"T\"/>",
                                                             "<typeparamref name=\"T\"> </typeparamref>",
                                                             "<a href=\"https://example.com\"/>",
                                                             "<a href=\"https://example.com\"></a>",
                                                             "<a href=\"https://example.com\">Manual</a>",
                                                             "<a name=\"top\"/>",
                                                             "<a>Manual</a>",
                                                             "<inheritdoc/>",
                                                             "<inheritdoc></inheritdoc>",
                                                             "<inheritdoc cref=\"string\"/>",
                                                             "<para><inheritdoc/></para>",
                                                             "<para><see cref=\"string\"/></para>",
                                                             "<SEE>Text</SEE>",
                                                             "<SEE cref=\"string\">Text</SEE>",
                                                             "<x:see xmlns:x=\"urn:x\">Text</x:see>"
                                                         ];

    /// <summary>
    /// Contents of an element with the start of a verbatim identifier, <c>@</c>, that no identifier follows, and the contents next to
    /// them, each with whether the element is reported. The compiler accepts most of them only in the documentation mode
    /// <see cref="DocumentationMode.Parse"/>
    /// </summary>
    private static readonly (string Content, bool IsReported)[] _contentsWithVerbatimPrefix = [
                                                                                                  ("<see cref=\"@\"/>", false),
                                                                                                  ("<see cref=\"@\"></see>", false),
                                                                                                  ("<see cref=\"@@\"/>", false),
                                                                                                  ("<see cref=\" @ \"/>", false),
                                                                                                  ("<see cref=\"@ @\"/>", false),
                                                                                                  ("<see cref=\"&#x200B;@\"/>", false),
                                                                                                  ("<see cref=\"@&#xAD;\"/>", false),
                                                                                                  ("<see cref=\"&#x7F;@@&#x200B;\"/>", false),
                                                                                                  ("<see cref=\"&#64;\"/>", false),
                                                                                                  ("<para><see cref=\"@\"/></para>", false),
                                                                                                  ("<seealso cref=\"@\"/>", false),
                                                                                                  ("<a cref=\"@\"/>", false),
                                                                                                  ("<paramref cref=\"@\"/>", false),
                                                                                                  ("<paramref cref=\"@\"> </paramref>", false),
                                                                                                  ("<typeparamref cref=\"@\"/>", false),
                                                                                                  ("<see cref=\"!:@\"/>", false),
                                                                                                  ("<see cref=\"T:@\"/>", false),
                                                                                                  ("<see cref=\"@string\"/>", false),
                                                                                                  ("<see cref=\"@Unknown\"/>", false),
                                                                                                  ("<see cref=\"@.\"/>", false),
                                                                                                  ("<see cref=\"@&#x3164;\"/>", false),
                                                                                                  ("<see langword=\"@\"/>", false),
                                                                                                  ("<paramref name=\"@\"/>", false),
                                                                                                  ("<see cref=\"@\"> </see>", true),
                                                                                                  ("<see cref=\"@\"><c></c></see>", true),
                                                                                                  ("<see cref=\"&#x200B;\"/>", true),
                                                                                                  ("<see cref=\"T:&#x200B;\"/>", true),
                                                                                                  ("<c cref=\"@\"/>", true),
                                                                                                  ("<SEE cref=\"@\"/>", true),
                                                                                                  ("<x:see xmlns:x=\"urn:x\" cref=\"@\"/>", true),
                                                                                                  ("<see xmlns=\"urn:x\" cref=\"@\"/>", true)
                                                                                              ];

    #endregion // Fields

    #region Properties

    /// <summary>
    /// The arguments of a test of each content without text
    /// </summary>
    private static IEnumerable<object[]> ContentsWithoutText => _contentsWithoutText.Select(static content => new object[] { content });

    /// <summary>
    /// The arguments of a test of each content with text
    /// </summary>
    private static IEnumerable<object[]> ContentsWithText => _contentsWithText.Select(static content => new object[] { content });

    /// <summary>
    /// The arguments of a test of each content with the start of a verbatim identifier
    /// </summary>
    private static IEnumerable<object[]> ContentsWithVerbatimPrefix => _contentsWithVerbatimPrefix.Select(static entry => new object[]
                                                                                                                          {
                                                                                                                              entry.Content,
                                                                                                                              entry.IsReported
                                                                                                                          });

    /// <summary>
    /// The rules that ask an element for text, each with the line starts of a block comment: a star on every line, a star only inside
    /// the elements, and two stars on every line
    /// </summary>
    private static IEnumerable<object[]> BlockCommentLineStarts => new[]
                                                                   {
                                                                       "RH8030",
                                                                       "RH8031",
                                                                       "RH8104",
                                                                       "RH8106",
                                                                       "RH8111"
                                                                   }.SelectMany(static diagnosticId => new object[][]
                                                                                                       {
                                                                                                           [diagnosticId, " * ", " * "],
                                                                                                           [diagnosticId, "   ", " * "],
                                                                                                           [diagnosticId, " ** ", " ** "]
                                                                                                       });

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies the specification example of content without text
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [Requirement("SHARED-DOC-010")]
    public async Task VerifySpecificationExampleSummariesWithoutText(string diagnosticId)
    {
        const string source = """
                              /// {|RH8030:<summary><!-- later --></summary>|}
                              public class A
                              {
                              }

                              /// {|RH8030:<summary><para/></summary>|}
                              public class B
                              {
                              }

                              /// {|RH8030:<summary><c></c></summary>|}
                              public class C
                              {
                              }

                              /// {|RH8030:<summary><?pi ?></summary>|}
                              public class D
                              {
                              }

                              /// {|RH8030:<summary><see/></summary>|}
                              public class E
                              {
                              }

                              /// {|RH8030:<summary>&#x200B;</summary>|}
                              public class F
                              {
                              }

                              /// {|RH8030:<summary>&#x7F;</summary>|}
                              public class G
                              {
                              }

                              /// {|RH8030:<summary><![CDATA[ ]]></summary>|}
                              public class H
                              {
                              }

                              /// {|RH8030:<summary>
                              /// <para>
                              /// <c>&#xAD;</c>
                              /// </para>
                              /// </summary>|}
                              public class O
                              {
                              }

                              /// {|RH8030:<summary><see langword=""/></summary>|}
                              public class P
                              {
                              }

                              /// {|RH8030:<summary><see cref="A"> </see></summary>|}
                              public class Q
                              {
                              }

                              /// {|RH8030:<summary><SEE cref="A"/></summary>|}
                              public class R
                              {
                              }

                              /// {|RH8030:<summary><a href="https://example.com"> </a></summary>|}
                              public class Y
                              {
                              }

                              /// {|RH8030:<summary><a/></summary>|}
                              public class Z
                              {
                              }

                              /// {|RH8030:<summary><img src="a.png"/></summary>|}
                              public class AA
                              {
                              }

                              /// {|RH8030:<summary><Inheritdoc cref="A"/></summary>|}
                              public class AB
                              {
                              }

                              /// {|RH8030:<summary>&#xE0001;</summary>|}
                              public class AC
                              {
                              }

                              /// {|RH8030:<summary><see cref=""/></summary>|}
                              public class AF
                              {
                              }

                              /// {|RH8030:<summary><see cref="T:"/></summary>|}
                              public class AG
                              {
                              }

                              /// {|RH8030:<summary><see xmlns="urn:x"/></summary>|}
                              public class AH
                              {
                              }

                              /// {|RH8030:<summary><see xmlns=""/></summary>|}
                              public class AI
                              {
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the specification example of content with text
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [Requirement("SHARED-DOC-010")]
    public async Task VerifySpecificationExampleSummariesWithText(string diagnosticId)
    {
        const string source = """
                              /// <summary><![CDATA[Reads a < b]]></summary>
                              public class I
                              {
                              }

                              /// <summary><c>Text</c></summary>
                              public class J
                              {
                              }

                              /// <summary><see cref="J"/></summary>
                              public class K
                              {
                              }

                              /// <summary><see langword="null"/></summary>
                              public class L
                              {
                              }

                              /// <summary><inheritdoc cref="J"/></summary>
                              public class M
                              {
                              }

                              /// <summary>&#x3164;</summary>
                              public class N
                              {
                              }

                              /// <summary><para><see cref="J"></see></para></summary>
                              public class S
                              {
                              }

                              /// <summary><see cref="J">Text</see></summary>
                              public class T
                              {
                              }

                              /// <summary><seealso href="https://example.com"/></summary>
                              public class U
                              {
                              }

                              /// <summary><typeparamref name="TItem"/></summary>
                              /// <typeparam name="TItem">Item</typeparam>
                              public class V<TItem>
                              {
                              }

                              /// <summary><SEE>Text</SEE></summary>
                              public class W
                              {
                              }

                              /// <summary><a href="https://example.com"/></summary>
                              public class X
                              {
                              }

                              /// <summary><a href="https://example.com">Manual</a></summary>
                              public class AD
                              {
                              }

                              /// <summary>&#x1F600;</summary>
                              public class AE
                              {
                              }

                              /// <summary><see cref="Nope"/></summary>
                              public class AJ
                              {
                              }

                              /// <summary><see xmlns:x="urn:x"/></summary>
                              public class AK
                              {
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies the specification example: an include element counts as text when what the compiler writes in its place does
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [Requirement("SHARED-DOC-010")]
    [Requirement("SHARED-DOC-024")]
    public async Task VerifySpecificationExampleIncludeCountsByWhatItBringsIn(string diagnosticId)
    {
        const string source = """
                              /// <summary><include file='docs.xml' path='doc/words/*'/></summary>
                              public class A
                              {
                              }

                              /// {|RH8030:<summary><include file='docs.xml' path='doc/empty/*'/></summary>|}
                              public class B
                              {
                              }

                              /// {|RH8030:<summary><include file='missing.xml' path='doc/words/*'/></summary>|}
                              public class C
                              {
                              }

                              /// <summary><include file='missing.xml' path='doc/words/*'>Text</include></summary>
                              public class D
                              {
                              }

                              /// {|RH8030:<summary><Include file='docs.xml' path='doc/words/*'/></summary>|}
                              public class E
                              {
                              }

                              /// <summary><include file='docs.xml' path='doc/inner/*'/></summary>
                              public class F
                              {
                              }

                              /// {|RH8030:<summary><include file='docs.xml' path='doc/nothing/*'/></summary>|}
                              public class G
                              {
                              }

                              /// <summary><include file='docs.xml' path='doc/unresolved/*'/></summary>
                              public class H
                              {
                              }

                              /// <summary><include file='docs.xml' path='doc/prefix/*'/></summary>
                              public class I
                              {
                              }
                              """;

        const string documentation = """
                                     <doc>
                                         <words><c>From the file</c></words>
                                         <empty><para/></empty>
                                         <inner><Include file='docs.xml' path='doc/words/*'/></inner>
                                         <nothing><see cref=""/></nothing>
                                         <unresolved><see cref="Nope"/></unresolved>
                                         <prefix><see xmlns:x="urn:x"/></prefix>
                                     </doc>
                                     """;

        await VerifyRule(diagnosticId, source, documentation: documentation);
    }

    /// <summary>
    /// Verifies the specification example of descriptions of parameters, type parameters, and return values on markup with and
    /// without text
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8104")]
    [DataRow("RH8106")]
    [DataRow("RH8111")]
    [Requirement("SHARED-DOC-014")]
    public async Task VerifySpecificationExampleDescriptionsWithAndWithoutText(string diagnosticId)
    {
        const string source = """
                              /// <summary>
                              /// Container
                              /// </summary>
                              /// {|RH8111:<typeparam name="T"><para/></typeparam>|}
                              /// <typeparam name="U"><see cref="string"/></typeparam>
                              public class C<T, U>
                              {
                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// {|RH8104:<param name="a"><!-- later --></param>|}
                                  /// <param name="b"><![CDATA[a < b]]></param>
                                  /// {|RH8106:<returns>&#x200B;</returns>|}
                                  public int M(int a, int b) => 0;

                                  /// <summary>
                                  /// Runs
                                  /// </summary>
                                  /// <returns><see langword="true"/></returns>
                                  public bool N() => true;
                              }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies that a summary without text is reported, whatever stands in it
    /// </summary>
    /// <param name="content">Content of the element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(ContentsWithoutText))]
    [Requirement("SHARED-DOC-010")]
    public async Task VerifySummaryWithoutTextIsReported(string content)
    {
        await VerifyRule("RH8030", $"/// {Mark("RH8030", $"<summary>{content}</summary>", true)}\npublic class C\n{{\n}}");
    }

    /// <summary>
    /// Verifies that a summary with text is not reported, whatever the text stands in
    /// </summary>
    /// <param name="content">Content of the element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(ContentsWithText))]
    [Requirement("SHARED-DOC-010")]
    public async Task VerifySummaryWithTextIsNotReported(string content)
    {
        await VerifyRule("RH8030", $"/// {Mark("RH8030", $"<summary>{content}</summary>", false)}\npublic class C\n{{\n}}");
    }

    /// <summary>
    /// Verifies that every rule that asks an element for text judges each content alike
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [DataRow("RH8031")]
    [DataRow("RH8104")]
    [DataRow("RH8106")]
    [DataRow("RH8111")]
    [Requirement("SHARED-DOC-010")]
    [Requirement("SHARED-DOC-014")]
    public async Task VerifyEveryRuleJudgesTextAlike(string diagnosticId)
    {
        var declarations = _contentsWithoutText.Select(static (content, index) => CreateDeclarations(content, index, true))
                                               .Concat(_contentsWithText.Select(static (content, index) => CreateDeclarations(content,
                                                                                                                              index + 1000,
                                                                                                                              false)));

        await VerifyRule(diagnosticId, string.Concat(declarations));
    }

    /// <summary>
    /// Verifies that the text of an included summary is judged as that of a written one, also where the compiler writes another
    /// value of a cref attribute in its place
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [DataRow("RH8031")]
    [Requirement("SHARED-DOC-010")]
    [Requirement("RH8030-003")]
    [Requirement("RH8031-002")]
    public async Task VerifyIncludedSummaryIsJudgedAsWrittenOne(string diagnosticId)
    {
        var contents = _contentsWithoutText.Select(static content => (Content: content, IsReported: true))
                                           .Concat(_contentsWithText.Select(static content => (Content: content, IsReported: false)))
                                           .Select(static entry => entry with
                                                                         {
                                                                             Content = entry.Content.Replace("\n/// ", "\n", StringComparison.Ordinal)
                                                                         })
                                           .ToArray();
        var documentation = string.Concat(contents.Select(static (entry,
                                                                  index) => $"<content{index}><summary>{entry.Content}</summary></content{index}>\n"));

        await VerifyRule(diagnosticId,
                         string.Concat(contents.Select(static (entry, index) => CreateIncludingDeclarations(index, entry.IsReported))),
                         documentation: $"<doc>{documentation}</doc>");
    }

    /// <summary>
    /// Verifies that a cref value that is only the start of a verbatim identifier counts as text, because the compiler writes it into
    /// the documentation, in every element and only there where another value does
    /// </summary>
    /// <param name="content">Content of the element</param>
    /// <param name="isReported">Whether the content is without text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(ContentsWithVerbatimPrefix))]
    [Requirement("SHARED-DOC-010")]
    public async Task VerifyVerbatimPrefixWithoutIdentifierCountsAsText(string content, bool isReported)
    {
        await VerifyRuleInParseMode("RH8030", $"/// {Mark("RH8030", $"<summary>{content}</summary>", isReported)}\npublic class C;");
    }

    /// <summary>
    /// Verifies that every rule that asks an element for text judges a written start of a verbatim identifier alike
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [DataRow("RH8031")]
    [DataRow("RH8104")]
    [DataRow("RH8106")]
    [DataRow("RH8111")]
    [Requirement("SHARED-DOC-010")]
    [Requirement("SHARED-DOC-014")]
    public async Task VerifyEveryRuleJudgesVerbatimPrefixAlike(string diagnosticId)
    {
        await VerifyRuleInParseMode(diagnosticId,
                                    string.Concat(_contentsWithVerbatimPrefix.Select(static (entry, index) => CreateDeclarations(entry.Content,
                                                                                                                                 index,
                                                                                                                                 entry.IsReported))));
    }

    /// <summary>
    /// Verifies that every rule judges the start of a verbatim identifier that an include element inside the element brings in as a
    /// written one
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [DataRow("RH8031")]
    [DataRow("RH8104")]
    [DataRow("RH8106")]
    [DataRow("RH8111")]
    [Requirement("SHARED-DOC-010")]
    [Requirement("SHARED-DOC-014")]
    public async Task VerifyIncludedVerbatimPrefixIsJudgedAsWrittenOne(string diagnosticId)
    {
        await VerifyRuleInParseMode(diagnosticId,
                                    string.Concat(_contentsWithVerbatimPrefix.Select(static (entry,
                                                                                             index) => CreateDeclarations($"<include file='docs.xml' path='doc/content{index}/summary/*'/>",
                                                                                                                          index,
                                                                                                                          entry.IsReported))),
                                    CreateVerbatimPrefixDocumentation());
    }

    /// <summary>
    /// Verifies that a summary with the start of a verbatim identifier that an include element brings in as a whole is judged as a
    /// written one
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [DataRow("RH8031")]
    [Requirement("SHARED-DOC-010")]
    [Requirement("RH8030-003")]
    [Requirement("RH8031-002")]
    public async Task VerifyIncludedSummaryWithVerbatimPrefixIsJudgedAsWrittenOne(string diagnosticId)
    {
        await VerifyRuleInParseMode(diagnosticId,
                                    string.Concat(_contentsWithVerbatimPrefix.Select(static (entry, index) => CreateIncludingDeclarations(index,
                                                                                                                                          entry.IsReported))),
                                    CreateVerbatimPrefixDocumentation());
    }

    /// <summary>
    /// Verifies that the stars that start the lines of a block documentation comment are no text, also inside nested markup and a
    /// CDATA section, while another star is
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [Requirement("SHARED-DOC-010")]
    public async Task VerifyContentOfBlockDocumentationComments(string diagnosticId)
    {
        const string source = """
                              /**
                               * {|RH8030:<summary>
                               * <para>
                               *     <c>
                               *     </c>
                               * </para>
                               * </summary>|}
                               */
                              public class Nested { }

                              /**
                               ** {|RH8030:<summary><![CDATA[
                               ** ]]></summary>|}
                               */
                              public class Section { }

                              /**
                               * <summary>
                               * <para>
                               *     <c>Text</c>
                               * </para>
                               * </summary>
                               */
                              public class NestedText { }

                              /**
                               * <summary><para>
                               * * </para></summary>
                               */
                              public class NestedStar { }

                              /**
                               * <summary><![CDATA[
                               * Text ]]></summary>
                               */
                              public class SectionText { }
                              """;

        await VerifyRule(diagnosticId, source);
    }

    /// <summary>
    /// Verifies for every rule that asks an element for text that an include element in it counts by what the compiler writes in its
    /// place, by its own content where the compiler leaves it, and only in lower case
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [DataRow("RH8031")]
    [DataRow("RH8104")]
    [DataRow("RH8106")]
    [DataRow("RH8111")]
    [Requirement("SHARED-DOC-010")]
    [Requirement("SHARED-DOC-014")]
    [Requirement("SHARED-DOC-024")]
    public async Task VerifyIncludeInsideAnElementCountsByWhatItBringsIn(string diagnosticId)
    {
        string[] withText = [
                                "<include file='docs.xml' path='doc/words/*'/>",
                                "<include file='docs.xml' path='doc/words/*'></include>",
                                "<include file='docs.xml' path='doc/link/*'/>",
                                "<include file='docs.xml' path='doc/outer/*'/>",
                                "<para><include file='docs.xml' path='doc/words/*'/></para>",
                                "<include file='docs.xml' path='doc/empty/*'/><include file='docs.xml' path='doc/words/*'/>",
                                "<include file='missing.xml' path='doc/words/*'>Text</include>",
                                "<include file='docs.xml' path='doc/unknown/*'><see cref=\"string\"/></include>"
                            ];
        string[] withoutText = [
                                   "<include file='docs.xml' path='doc/empty/*'/>",
                                   "<include file='docs.xml' path='doc/empty/*'>Text</include>",
                                   "<include file='docs.xml' path='doc/casing/*'/>",
                                   "<include file='docs.xml' path='doc/hollow/*'/>",
                                   "<para><include file='docs.xml' path='doc/empty/*'/></para>",
                                   "<include file='missing.xml' path='doc/words/*'/>",
                                   "<include file='missing.xml' path='doc/words/*'><c></c></include>",
                                   "<include file='docs.xml' path='doc/unknown/*'/>",
                                   "<include file='docs.xml' path='doc['/>",
                                   "<include file='docs.xml'/>",
                                   "<include path='doc/words/*'/>",
                                   "<include/>",
                                   "<Include file='docs.xml' path='doc/words/*'/>",
                                   "<INCLUDE file='docs.xml' path='doc/words/*'></INCLUDE>"
                               ];

        const string documentation = """
                                     <doc>
                                         <words><c>From the file</c></words>
                                         <link><a href="https://example.com"/></link>
                                         <empty><para/></empty>
                                         <casing><SEE cref="string"/></casing>
                                         <outer><include file='docs.xml' path='doc/words/*'/></outer>
                                         <hollow><include file='docs.xml' path='doc/empty/*'/></hollow>
                                     </doc>
                                     """;

        var declarations = withoutText.Select(static (content, index) => CreateDeclarations(content, index, true))
                                      .Concat(withText.Select(static (content, index) => CreateDeclarations(content, index + 1000, false)));

        await VerifyRule(diagnosticId, string.Concat(declarations), documentation: documentation);
    }

    /// <summary>
    /// Verifies for every rule that asks an element for text that what an include element in another letter case brings in does not
    /// count next to an include element in lower case, whichever stands first and at any depth
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [DataRow("RH8031")]
    [DataRow("RH8104")]
    [DataRow("RH8106")]
    [DataRow("RH8111")]
    [Requirement("SHARED-DOC-010")]
    [Requirement("SHARED-DOC-014")]
    [Requirement("SHARED-DOC-024")]
    public async Task VerifyIncludeInOtherLetterCaseDoesNotCountNextToInclude(string diagnosticId)
    {
        string[] withoutText = [
                                   "<Include file='docs.xml' path='doc/words/*'/><include file='docs.xml' path='doc/empty/*'/>",
                                   "<include file='docs.xml' path='doc/empty/*'/><Include file='docs.xml' path='doc/words/*'/>",
                                   "<INCLUDE file='docs.xml' path='doc/words/*'></INCLUDE><include file='docs.xml' path='doc/empty/*'/>",
                                   "<para><Include file='docs.xml' path='doc/words/*'/></para><include file='docs.xml' path='doc/empty/*'/>"
                               ];
        string[] withText = [
                                "<Include file='docs.xml' path='doc/empty/*'/><include file='docs.xml' path='doc/words/*'/>",
                                "<Include file='docs.xml' path='doc/words/*'/><include file='docs.xml' path='doc/words/*'/>"
                            ];

        const string documentation = """
                                     <doc>
                                         <words><c>From the file</c></words>
                                         <empty><para/></empty>
                                     </doc>
                                     """;

        var declarations = withoutText.Select(static (content, index) => CreateDeclarations(content, index, true))
                                      .Concat(withText.Select(static (content, index) => CreateDeclarations(content, index + 1000, false)));

        await VerifyRule(diagnosticId, string.Concat(declarations), documentation: documentation);
    }

    /// <summary>
    /// Verifies for every rule that asks an element for text that the stars that start a line of a block documentation comment are
    /// no text next to an include element, also when only some lines start with one, while a star that is brought in is text
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <param name="lineStart">Start of the lines on which the elements start</param>
    /// <param name="innerLineStart">Start of the lines inside the elements</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(BlockCommentLineStarts))]
    [Requirement("SHARED-DOC-010")]
    [Requirement("SHARED-DOC-014")]
    public async Task VerifyLineStartOfBlockCommentIsNoTextNextToInclude(string diagnosticId, string lineStart, string innerLineStart)
    {
        (string Content, bool IsReported)[] contents = [
                                                           ($"<include file='docs.xml' path='doc/empty/*'/>\n{innerLineStart}", true),
                                                           ($"<para>\n{innerLineStart}</para><include file='docs.xml' path='doc/empty/*'/>", true),
                                                           ($"<see langword=\"\n{innerLineStart}\"/><include file='docs.xml' path='doc/empty/*'/>", true),
                                                           ($"<include file='docs.xml' path='doc/words/*'/>\n{innerLineStart}", false),
                                                           ($"<include file='docs.xml' path='doc/star/*'/>\n{innerLineStart}", false)
                                                       ];

        const string documentation = """
                                     <doc>
                                         <words><c>From the file</c></words>
                                         <empty><para/></empty>
                                         <star><c>*</c></star>
                                     </doc>
                                     """;

        await VerifyRule(diagnosticId,
                         string.Concat(contents.Select((entry, index) => CreateBlockCommentDeclarations(entry.Content,
                                                                                                        lineStart,
                                                                                                        index,
                                                                                                        entry.IsReported))),
                         documentation: documentation);
    }

    /// <summary>
    /// Verifies that an include element of a file that is not well-formed XML does not count as text
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030")]
    [DataRow("RH8104")]
    [DataRow("RH8106")]
    [Requirement("SHARED-DOC-010")]
    public async Task VerifyIncludeOfMalformedFileBringsNoTextIn(string diagnosticId)
    {
        const string source = """
                              /// {|RH8030:<summary><include file='docs.xml' path='doc/words/*'/></summary>|}
                              public class C
                              {
                                  /// <summary>Runs</summary>
                                  /// {|RH8104:<param name="a"><include file='docs.xml' path='doc/words/*'/></param>|}
                                  /// {|RH8106:<returns><include file='docs.xml' path='doc/words/*'/></returns>|}
                                  public int Run(int a) => a;
                              }
                              """;

        const string documentation = """
                                     <doc><words>a & b</words></doc>
                                     """;

        await VerifyRule(diagnosticId, source, documentation: documentation);
    }

    /// <summary>
    /// Verifies that an include element in malformed documentation is judged as if the XML outside the judged element were
    /// well-formed, in the first and in a later comment and on a part of a partial method
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule that is verified</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8104")]
    [DataRow("RH8106")]
    [DataRow("RH8111")]
    [Requirement("SHARED-DOC-010")]
    [Requirement("SHARED-DOC-014")]
    [Requirement("SHARED-DOC-025")]
    public async Task VerifyIncludeInsideAnElementNextToMalformedXmlIsJudged(string diagnosticId)
    {
        const string source = """
                              /// <summary>Service</summary>
                              public partial class Service
                              {
                                  /// <summary>a & b</summary>
                                  /// {|RH8111:<typeparam name="T"><include file='docs.xml' path='doc/empty/*'/></typeparam>|}
                                  /// <typeparam name="U"><include file='docs.xml' path='doc/words/*'/></typeparam>
                                  /// {|RH8104:<param name="a"><include file='docs.xml' path='doc/empty/*'/></param>|}
                                  /// <param name="b"><include file='docs.xml' path='doc/words/*'/></param>
                                  /// {|RH8106:<returns><include file='docs.xml' path='doc/empty/*'/></returns>|}
                                  public int Run<T, U>(int a, int b) => 0;

                                  /// <summary>a & b</summary>

                                  /// {|RH8104:<param name="a"><include file='missing.xml' path='doc/empty/*'/></param>|}
                                  /// <param name="b"><include file='missing.xml' path='doc/empty/*'>Text</include></param>
                                  /// <returns><include file='docs.xml' path='doc/words/*'/></returns>
                                  public int Stop(int a, int b) => 0;

                                  /// <remarks>a & b</remarks>
                                  /// {|RH8104:<param name="a"><include file='docs.xml' path='doc/empty/*'/></param>|}
                                  /// <returns><include file='docs.xml' path='doc/words/*'/></returns>
                                  public partial int Close(int a);

                                  /// <remarks>a & b</remarks>
                                  /// <param name="a"><include file='docs.xml' path='doc/words/*'/></param>
                                  /// {|RH8106:<returns><include file='docs.xml' path='doc/empty/*'/></returns>|}
                                  public partial int Close(int a) => 0;
                              }
                              """;

        const string documentation = """
                                     <doc>
                                         <words><c>From the file</c></words>
                                         <link><a href="https://example.com"/></link>
                                         <empty><para/></empty>
                                         <casing><SEE cref="string"/></casing>
                                         <outer><include file='docs.xml' path='doc/words/*'/></outer>
                                         <hollow><include file='docs.xml' path='doc/empty/*'/></hollow>
                                     </doc>
                                     """;

        await VerifyRule(diagnosticId, source, documentation: documentation);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Writes an element and marks it when a rule reports it
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule</param>
    /// <param name="element">Element</param>
    /// <param name="isReported">Whether the rule reports the element</param>
    /// <returns>The element, with its mark when it is reported</returns>
    private static string Mark(string diagnosticId, string element, bool isReported)
    {
        return isReported ? $"{{|{diagnosticId}:{element}|}}" : element;
    }

    /// <summary>
    /// Writes a type parameter, a parameter, a return value, and the summary of a class and of an extension declaration, each
    /// described by the same content
    /// </summary>
    /// <param name="content">Content of each element</param>
    /// <param name="index">Number that makes the names of the types unique</param>
    /// <param name="isReported">Whether the content is without text</param>
    /// <returns>The declarations</returns>
    private static string CreateDeclarations(string content, int index, bool isReported)
    {
        return $$"""
                 /// {{Mark("RH8030", $"<summary>{content}</summary>", isReported)}}
                 /// {{Mark("RH8111", $"<typeparam name=\"T\">{content}</typeparam>", isReported)}}
                 public class C{{index}}<T>
                 {
                 /// <summary>Runs</summary>
                 /// {{Mark("RH8104", $"<param name=\"a\">{content}</param>", isReported)}}
                 /// {{Mark("RH8106", $"<returns>{content}</returns>", isReported)}}
                 public int Run(int a) => a;
                 }

                 /// <summary>Extensions</summary>
                 public static class E{{index}}
                 {
                 /// {{Mark("RH8031", $"<summary>{content}</summary>", isReported)}}
                 extension(string value) { }
                 }

                 """;
    }

    /// <summary>
    /// Writes the declarations of <see cref="CreateDeclarations"/> with block documentation comments
    /// </summary>
    /// <param name="content">Content of each element</param>
    /// <param name="lineStart">Start of the lines on which the elements start</param>
    /// <param name="index">Number that makes the names of the types unique</param>
    /// <param name="isReported">Whether the content is without text</param>
    /// <returns>The declarations</returns>
    private static string CreateBlockCommentDeclarations(string content, string lineStart, int index, bool isReported)
    {
        return $$"""
                 /**
                 {{lineStart}}{{Mark("RH8030", $"<summary>{content}</summary>", isReported)}}
                 {{lineStart}}{{Mark("RH8111", $"<typeparam name=\"T\">{content}</typeparam>", isReported)}}
                  */
                 public class C{{index}}<T>
                 {
                 /**
                 {{lineStart}}<summary>Runs</summary>
                 {{lineStart}}{{Mark("RH8104", $"<param name=\"a\">{content}</param>", isReported)}}
                 {{lineStart}}{{Mark("RH8106", $"<returns>{content}</returns>", isReported)}}
                  */
                 public int Run(int a) => a;
                 }

                 /// <summary>Extensions</summary>
                 public static class E{{index}}
                 {
                 /**
                 {{lineStart}}{{Mark("RH8031", $"<summary>{content}</summary>", isReported)}}
                  */
                 extension(string value) { }
                 }

                 """;
    }

    /// <summary>
    /// Writes a class whose documentation is an include element, and an extension declaration with the same documentation
    /// </summary>
    /// <param name="index">Number of the content in the included file, which makes the names of the types unique</param>
    /// <param name="isReported">Whether the included summary is without text</param>
    /// <returns>The declarations</returns>
    private static string CreateIncludingDeclarations(int index, bool isReported)
    {
        var element = $"<include file='docs.xml' path='doc/content{index}/*'/>";

        return $$"""
                 /// {{Mark("RH8030", element, isReported)}}
                 public class C{{index}} { }

                 /// <summary>Extensions</summary>
                 public static class E{{index}}
                 {
                 /// {{Mark("RH8031", element, isReported)}}
                 extension(string value) { }
                 }

                 """;
    }

    /// <summary>
    /// Writes the included file with a summary for each content with the start of a verbatim identifier
    /// </summary>
    /// <returns>The content of the file</returns>
    private static string CreateVerbatimPrefixDocumentation()
    {
        return $"<doc>{string.Concat(_contentsWithVerbatimPrefix.Select(static (entry, index) => $"<content{index}><summary>{entry.Content}</summary></content{index}>\n"))}</doc>";
    }

    /// <summary>
    /// Verifies one rule as <see cref="DocumentationRulesTestsBase.VerifyRule"/> does, in the documentation mode
    /// <see cref="DocumentationMode.Parse"/>, in which the compiler reports no error in a cref value
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule</param>
    /// <param name="source">Source with the marked diagnostics</param>
    /// <param name="documentation">Content of the file <c>docs.xml</c>, or <see langword="null"/> without an included file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyRuleInParseMode(string diagnosticId, string source, string documentation = null)
    {
        await VerifyRule(diagnosticId,
                         source,
                         documentation,
                         configure: static test => test.SolutionTransforms.Add(ApplyDocumentationModeParseToTestProject));
    }

    #endregion // Methods
}
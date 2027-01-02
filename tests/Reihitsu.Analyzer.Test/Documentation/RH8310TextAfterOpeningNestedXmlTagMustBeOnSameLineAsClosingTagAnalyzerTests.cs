using System;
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
/// Test methods for <see cref="RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalyzer"/> and <see cref="RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalyzerTests : BatchCodeFixTestsBase<RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalyzer, RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagCodeFixProvider>
{
    #region Methods

    /// <summary>
    /// Gets the location of the first documentation element with the given name
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="name">Name of the element</param>
    /// <returns>The location of the whole element</returns>
    private static Location GetElementLocation(SyntaxNode root, string name)
    {
        return root.DescendantNodes(descendIntoTrivia: true)
                   .OfType<XmlElementSyntax>()
                   .First(element => string.Equals(element.StartTag.Name.ToString(), name, StringComparison.Ordinal))
                   .GetLocation();
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the specification example: nested elements of every kind whose content starts beside the start tag and that
    /// end on a later line are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8310-001")]
    public async Task SpecExampleNestedElementsWhoseContentStartsBesideTheStartTagAreReported()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>
                                  /// {|RH8310:<para>First
                                  /// second</para>|}
                                  /// {|RH8310:<para>Only
                                  /// </para>|}
                                  /// <list type="bullet">
                                  /// {|RH8310:<item>First
                                  /// second</item>|}
                                  /// </list>
                                  /// {|RH8310:<code>if (x)
                                  ///     M();</code>|}
                                  /// {|RH8310:<note>First
                                  /// second</note>|}
                                  /// See {|RH8310:<seealso cref="C">the
                                  /// type</seealso>|} for more.
                                  /// {|RH8310:<para><see cref="C"/>
                                  /// tail</para>|}
                                  /// </remarks>
                                  int A;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example: an element that no other element encloses is not reported, and an element nested
    /// in one of the same shape is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8310-001")]
    [Requirement("RH8310-004")]
    public async Task SpecExampleTopLevelElementsAreNotReported()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>Text
                                  /// {|RH8310:<para>First
                                  /// second</para>|}
                                  /// </remarks>
                                  /// <note>First
                                  /// second</note>
                                  int A;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example: an element that an inline element encloses is reported, and the inline element is
    /// not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8310-001")]
    [Requirement("RH8310-003")]
    public async Task SpecExampleElementInsideAnInlineElementIsReported()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>
                                  /// <i>Text {|RH8310:<para>First
                                  /// second</para>|}</i>
                                  /// </remarks>
                                  int A;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example: an element is reported although a bare ampersand makes the XML of the comment
    /// malformed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8310-001")]
    public async Task SpecExampleElementOfAMalformedCommentIsReported()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>
                                  /// {|RH8310:<para>First & second
                                  /// third</para>|}
                                  /// </remarks>
                                  int A;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that other malformed XML in an element that has an end tag of its own does not keep the element from being
    /// reported
    /// </summary>
    /// <param name="element">The nested element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<para>First < second\n    /// third</para>", DisplayName = "Less-than sign")]
    [DataRow("<para a=b>First\n    /// second</para>", DisplayName = "Attribute value without quotation marks")]
    [DataRow("<para a=\"1\" a=\"2\">First\n    /// second</para>", DisplayName = "Repeated attribute")]
    [Requirement("RH8310-001")]
    public async Task CompleteElementWithMalformedContentIsReported(string element)
    {
        var source = $"class C\n{{\n    /// <remarks>\n    /// {{|RH8310:{element}|}}\n    /// </remarks>\n    int A;\n}}";

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a stray end tag at the top level behind the elements does not keep a nested element from being reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8310-001")]
    public async Task ElementInFrontOfAStrayEndTagIsReported()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>
                                  /// {|RH8310:<para>First
                                  /// second</para>|}
                                  /// </remarks>
                                  /// </b>
                                  int A;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an element behind a stray end tag at the top level is not reported, because the parser reads no element
    /// there
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8310-001")]
    public async Task ElementBehindAStrayEndTagIsNotReported()
    {
        const string source = """
                              class C
                              {
                                  /// </b>
                                  /// <remarks>
                                  /// <para>First
                                  /// second</para>
                                  /// </remarks>
                                  int A;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that nothing is reported when the documentation mode is none
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8310-001")]
    [Requirement("SHARED-DOC-008")]
    public async Task NoElementIsReportedWhenDocumentationModeIsNone()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>
                                  /// <para>First
                                  /// second</para>
                                  /// </remarks>
                                  int A;
                              }
                              """;

        await Verify(source, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that an XML comment, a CDATA section, and a processing instruction beside the start tag are content, and that
    /// the fix keeps them
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8310-001")]
    [Requirement("RH8310-005")]
    public async Task NodesThatAreNoTextCountAsContent(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>
                                  /// {|RH8310:<para><!-- c -->
                                  /// text</para>|}
                                  /// {|RH8310:<para><!-- a
                                  /// b --></para>|}
                                  /// {|RH8310:<para><![CDATA[a
                                  /// b]]></para>|}
                                  /// {|RH8310:<para><?a b
                                  /// c?></para>|}
                                  /// </remarks>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <remarks>
                                       /// <para>
                                       /// <!-- c -->
                                       /// text
                                       /// </para>
                                       /// <para>
                                       /// <!-- a
                                       /// b -->
                                       /// </para>
                                       /// <para>
                                       /// <![CDATA[a
                                       /// b]]>
                                       /// </para>
                                       /// <para>
                                       /// <?a b
                                       /// c?>
                                       /// </para>
                                       /// </remarks>
                                       int A;
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies both sides of the white space behind the start tag: a no-break space is white space, so the element is not
    /// reported, and a zero-width space is content
    /// </summary>
    /// <param name="character">The character behind the start tag</param>
    /// <param name="isReported">Whether the element is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\u00A0", false, DisplayName = "No-break space")]
    [DataRow("\u200B", true, DisplayName = "Zero-width space")]
    [Requirement("RH8310-001")]
    [Requirement("RH8310-002")]
    public async Task InvisibleCharacterThatIsNoWhiteSpaceCountsAsContent(string character, bool isReported)
    {
        var element = $"<para>{character}\n    /// text</para>";
        var markedElement = isReported ? $"{{|RH8310:{element}|}}" : element;

        await Verify($"class C\n{{\n    /// <remarks>\n    /// {markedElement}\n    /// </remarks>\n    int A;\n}}");
    }

    /// <summary>
    /// Verifies the specification example: an element on one line, one with its content on lines of its own, and one with
    /// only white space are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8310-002")]
    public async Task SpecExampleElementsInOtherLayoutsAreNotReported()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>
                                  /// <para>One line</para>
                                  /// <para>
                                  /// First
                                  /// second
                                  /// </para>
                                  /// <para>
                                  /// </para>
                                  /// </remarks>
                                  int A;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example: an end tag behind the last content line and content beside the end of a start tag
    /// that spans lines are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8310-002")]
    public async Task SpecExampleEndTagBehindTheLastContentLineAndContentBehindAWrappedStartTagAreNotReported()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>
                                  /// <para>
                                  /// First
                                  /// second</para>
                                  /// <note
                                  /// type="tip">First
                                  /// second</note>
                                  /// </remarks>
                                  int A;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that the line on which the end tag starts decides, not the line on which it ends
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8310-002")]
    public async Task ElementWhoseEndTagStartsOnTheLineOfTheStartTagIsNotReported()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>
                                  /// <para>First</para
                                  /// >
                                  /// </remarks>
                                  int A;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example: inline elements are not reported, and an element whose name has another casing or
    /// that is in an XML namespace is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8310-003")]
    public async Task SpecExampleInlineElementsAreNotReported()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>
                                  /// Text <b>bold
                                  /// still bold</b> and <see cref="C">the
                                  /// type</see>.
                                  /// {|RH8310:<EM>First
                                  /// second</EM>|}
                                  /// {|RH8310:<b xmlns="urn:x">First
                                  /// second</b>|}
                                  /// </remarks>
                                  int A;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that no nested element of the complete list of inline elements is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8310-003")]
    public async Task NoNestedInlineElementIsReported()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>
                                  /// <a>First
                                  /// second</a>
                                  /// <b>First
                                  /// second</b>
                                  /// <c>First
                                  /// second</c>
                                  /// <em>First
                                  /// second</em>
                                  /// <i>First
                                  /// second</i>
                                  /// <paramref>First
                                  /// second</paramref>
                                  /// <see>First
                                  /// second</see>
                                  /// <strong>First
                                  /// second</strong>
                                  /// <tt>First
                                  /// second</tt>
                                  /// <typeparamref>First
                                  /// second</typeparamref>
                                  /// <u>First
                                  /// second</u>
                                  /// </remarks>
                                  int A;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example: elements inside a code element in any casing are not reported at any depth, and an
    /// element inside a code element in an XML namespace is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8310-003")]
    public async Task SpecExampleElementsInsideCodeAreNotReported()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>
                                  /// <code>
                                  /// <Text>First
                                  /// second</Text>
                                  /// <Grid><Text>First
                                  /// second</Text></Grid>
                                  /// </code>
                                  /// <Code>
                                  /// <Text>First
                                  /// second</Text>
                                  /// </Code>
                                  /// <code xmlns="urn:x">
                                  /// {|RH8310:<Text>First
                                  /// second</Text>|}
                                  /// </code>
                                  /// </remarks>
                                  int A;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that a code element at the top level keeps the elements it encloses at any depth, another code element
    /// included, from being reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8310-003")]
    public async Task ElementsInsideATopLevelCodeElementAreNotReported()
    {
        const string source = """
                              class C
                              {
                                  /// <code>
                                  /// <a1><b1>First
                                  /// second</b1></a1>
                                  /// <code>First
                                  /// second</code>
                                  /// </code>
                                  int A;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an element with a prefix is neither an inline element nor a code element, so it and an element inside it
    /// are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8310-003")]
    public async Task ElementsWithAPrefixAreReported()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks xmlns:x="urn:x">
                                  /// {|RH8310:<x:b>First
                                  /// second</x:b>|}
                                  /// <x:code>
                                  /// {|RH8310:<Text>First
                                  /// second</Text>|}
                                  /// </x:code>
                                  /// </remarks>
                                  int A;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example: elements of a delimited comment, of a comment with an element without an end tag
    /// of its own, and of comments that document nothing are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8310-003")]
    public async Task SpecExampleElementsOfCommentsLeftAsWrittenAreNotReported()
    {
        const string source = """
                              class C
                              {
                                  /** <remarks>
                                   * <para>First
                                   * second</para>
                                   * </remarks> */
                                  int A;

                                  /// <remarks>
                                  /// <para>First
                                  /// second</para>
                                  /// <note>Text
                                  /// </remarks>
                                  int B;

                                  void M(int a)
                                  {
                                      /// <remarks>
                                      /// <para>First
                                      /// second</para>
                                      /// </remarks>
                                      a++;
                                  }

                                  int D; /// <remarks>
                                         /// <para>First
                                         /// second</para>
                                         /// </remarks>
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an element whose end tag has another casing has no end tag of its own, so neither it nor a complete
    /// element of the comment is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8310-003")]
    public async Task ElementBesideAnElementClosedByAnotherNameIsNotReported()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>
                                  /// <para>First
                                  /// second</para>
                                  /// <Para>First
                                  /// second</para>
                                  /// </remarks>
                                  int A;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that no element is reported in a comment that an ordinary comment detaches, that stands between an attribute
    /// list and the member, in front of a parameter, or at the end of the file
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8310-003")]
    public async Task ElementsOfOtherCommentsThatDocumentNothingAreNotReported()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  /// <remarks>
                                  /// <para>First
                                  /// second</para>
                                  /// </remarks>
                                  // note
                                  /// <summary>
                                  /// Value
                                  /// </summary>
                                  int A;

                                  [Obsolete]
                                  /// <remarks>
                                  /// <para>First
                                  /// second</para>
                                  /// </remarks>
                                  void M(
                                      /// <remarks>
                                      /// <para>First
                                      /// second</para>
                                      /// </remarks>
                                      int a)
                                  {
                                  }
                              }

                              /// <remarks>
                              /// <para>First
                              /// second</para>
                              /// </remarks>
                              """;

        await VerifyInParsingDocumentationModes(source);
    }

    /// <summary>
    /// Verifies the specification example: an element of the reported shape is reported also when the element around it is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8310-004")]
    public async Task SpecExampleElementAndTheElementAroundItAreBothReported()
    {
        const string source = """
                              class C
                              {
                                  /// <list type="bullet">
                                  /// {|RH8310:<item>{|RH8310:<description>First
                                  /// second</description>|}</item>|}
                                  /// </list>
                                  int A;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example: only the inner element, or only the outer one, is reported when only that one has
    /// the shape
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8310-004")]
    public async Task SpecExampleOnlyTheElementOfTheReportedShapeIsReported()
    {
        const string source = """
                              class C
                              {
                                  /// <list type="bullet">
                                  /// <item>
                                  /// {|RH8310:<description>First
                                  /// second</description>|}
                                  /// </item>
                                  /// {|RH8310:<item><description>Text</description>
                                  /// </item>|}
                                  /// </list>
                                  int A;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example, and the same for a class and a struct: an element in the comment of a type with a
    /// primary constructor is reported once
    /// </summary>
    /// <param name="declaration">The documented type</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("public record R(int A);", DisplayName = "Record")]
    [DataRow("public class R(int a)\n{\n    public int A => a;\n}", DisplayName = "Class")]
    [DataRow("public struct R(int a)\n{\n    public int A => a;\n}", DisplayName = "Struct")]
    [Requirement("RH8310-004")]
    public async Task SpecExampleElementOfATypeWithAPrimaryConstructorIsReportedOnce(string declaration)
    {
        await Verify($"/// <remarks>\n/// {{|RH8310:<para>First\n/// second</para>|}}\n/// </remarks>\n{declaration}");
    }

    /// <summary>
    /// Verifies that an element is reported once in the second comment of a member, in the comment of an explicit constructor
    /// beside a primary one, of an enum member, and above a pragma directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8310-001")]
    [Requirement("RH8310-004")]
    public async Task ElementsOfEveryDocumentingCommentAreReportedOnce()
    {
        const string source = """
                              class C(int a)
                              {
                                  /// <summary>
                                  /// Value
                                  /// </summary>

                                  /// <remarks>
                                  /// {|RH8310:<para>First
                                  /// second</para>|}
                                  /// </remarks>
                                  int _a = a;

                                  /// <remarks>
                                  /// {|RH8310:<para>First
                                  /// second</para>|}
                                  /// </remarks>
                                  C()
                                      : this(1)
                                  {
                                  }

                                  /// <remarks>
                                  /// {|RH8310:<para>First
                                  /// second</para>|}
                                  /// </remarks>
                              #pragma warning disable CS0169
                                  int _b;
                              #pragma warning restore CS0169
                              }

                              enum E
                              {
                                  /// <remarks>
                                  /// {|RH8310:<para>First
                                  /// second</para>|}
                                  /// </remarks>
                                  A,
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example: an element with several content lines gets them on lines of their own, and one
    /// with one content line is put on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8310-005")]
    public async Task SpecExampleFixLaysOutNestedElements(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>
                                  /// {|RH8310:<para>First
                                  /// second</para>|}
                                  /// {|RH8310:<para>Only
                                  /// </para>|}
                                  /// {|RH8310:<code>if (x)
                                  ///     M();</code>|}
                                  /// See {|RH8310:<seealso cref="C">the
                                  /// type</seealso>|} for more.
                                  /// </remarks>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <remarks>
                                       /// <para>
                                       /// First
                                       /// second
                                       /// </para>
                                       /// <para>Only</para>
                                       /// <code>
                                       /// if (x)
                                       ///     M();
                                       /// </code>
                                       /// See <seealso cref="C">
                                       /// the
                                       /// type
                                       /// </seealso> for more.
                                       /// </remarks>
                                       int A;
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a nested summary spans three lines, and the lines of an indented element take its
    /// indentation
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8310-005")]
    public async Task SpecExampleFixLaysOutNestedSummaryAndIndentedElement(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>
                                  /// {|RH8310:<summary>Only
                                  /// </summary>|}
                                  /// <list type="bullet">
                                  ///     {|RH8310:<item>First
                                  ///     second</item>|}
                                  /// </list>
                                  /// </remarks>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <remarks>
                                       /// <summary>
                                       /// Only
                                       /// </summary>
                                       /// <list type="bullet">
                                       ///     <item>
                                       ///     First
                                       ///     second
                                       ///     </item>
                                       /// </list>
                                       /// </remarks>
                                       int A;
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: the fix of the outer of two reported elements, and Fix All in one iteration, lay
    /// out both
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8310-005")]
    [Requirement("SHARED-FIX-002")]
    public async Task SpecExampleFixOfTheOuterElementLaysOutTheInnerOne(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <list type="bullet">
                                  /// {|RH8310:<item>{|RH8310:<description>First
                                  /// second</description>|}</item>|}
                                  /// </list>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <list type="bullet">
                                       /// <item>
                                       /// <description>
                                       /// First
                                       /// second
                                       /// </description>
                                       /// </item>
                                       /// </list>
                                       int A;
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine, 1);
    }

    /// <summary>
    /// Verifies the specification example: the fix of the outer element, and Fix All, put an inner element with one content
    /// line on one line of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8310-005")]
    [Requirement("SHARED-FIX-002")]
    public async Task SpecExampleFixOfTheOuterElementKeepsTheInnerOneOnOneLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <list type="bullet">
                                  /// {|RH8310:<item>{|RH8310:<description>Only
                                  /// </description>|}</item>|}
                                  /// </list>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <list type="bullet">
                                       /// <item>
                                       /// <description>Only</description>
                                       /// </item>
                                       /// </list>
                                       int A;
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine, 1);
    }

    /// <summary>
    /// Verifies the specification example: the fix of the inner element alone leaves the outer one as written, and it is
    /// still reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8310-005")]
    public async Task SpecExampleFixOfTheInnerElementKeepsTheOuterOneAsWritten(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <list type="bullet">
                                  /// {|RH8310:<item>{|RH8310:<description>First
                                  /// second</description>|}</item>|}
                                  /// </list>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <list type="bullet">
                                       /// {|RH8310:<item><description>
                                       /// First
                                       /// second
                                       /// </description></item>|}
                                       /// </list>
                                       int A;
                                   }
                                   """;

        var result = await TryApplyCodeFixAtAsync(RemoveMarkup(ConvertEndOfLine(source, endOfLine)),
                                                  RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalyzer.DiagnosticId,
                                                  static root => GetElementLocation(root, "description"));

        Assert.AreEqual(RemoveMarkup(ConvertEndOfLine(fixedSource, endOfLine)), result);

        await Verify(ConvertEndOfLine(source, endOfLine));
        await Verify(ConvertEndOfLine(fixedSource, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: the fix of an inner element with one content line puts the outer one on one line,
    /// which is then not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8310-005")]
    public async Task SpecExampleFixOfTheInnerElementCanPutTheOuterOneOnOneLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <list type="bullet">
                                  /// {|RH8310:<item>{|RH8310:<description>Only
                                  /// </description>|}</item>|}
                                  /// </list>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <list type="bullet">
                                       /// <item><description>Only</description></item>
                                       /// </list>
                                       int A;
                                   }
                                   """;

        var result = await TryApplyCodeFixAtAsync(RemoveMarkup(ConvertEndOfLine(source, endOfLine)),
                                                  RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalyzer.DiagnosticId,
                                                  static root => GetElementLocation(root, "description"));

        Assert.AreEqual(RemoveMarkup(ConvertEndOfLine(fixedSource, endOfLine)), result);

        await Verify(ConvertEndOfLine(source, endOfLine));
        await Verify(ConvertEndOfLine(fixedSource, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: the element around the reported one, which has the same shape, and an element
    /// directly behind it stay where they are
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8310-005")]
    public async Task SpecExampleFixKeepsTheElementAroundAndTheElementBehindAsWritten(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>Text
                                  /// {|RH8310:<para>First
                                  /// second</para>|}{|RH8310:<para>Third
                                  /// fourth</para>|}<note>Note</note>
                                  /// </remarks>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <remarks>Text
                                       /// <para>
                                       /// First
                                       /// second
                                       /// </para><para>
                                       /// Third
                                       /// fourth
                                       /// </para><note>Note</note>
                                       /// </remarks>
                                       int A;
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that text in front of, between, and behind the reported elements stays on its lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8310-005")]
    [Requirement("SHARED-FIX-006")]
    public async Task FixKeepsTheTextAroundTheElementOnItsLines(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>
                                  /// lead {|RH8310:<para>First
                                  /// second</para>|} tail {|RH8310:<note>N
                                  /// </note>|} end
                                  /// </remarks>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <remarks>
                                       /// lead <para>
                                       /// First
                                       /// second
                                       /// </para> tail <note>N</note> end
                                       /// </remarks>
                                       int A;
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix lays out an element inside an inline element, a code element included, and keeps the inline
    /// element as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8310-005")]
    public async Task FixLaysOutElementsInsideInlineElements(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>
                                  /// <c>{|RH8310:<code>if (x)
                                  ///     M();</code>|}</c>
                                  /// </remarks>
                                  /// <b>Text {|RH8310:<para>First
                                  /// second</para>|}</b>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <remarks>
                                       /// <c><code>
                                       /// if (x)
                                       ///     M();
                                       /// </code></c>
                                       /// </remarks>
                                       /// <b>Text <para>
                                       /// First
                                       /// second
                                       /// </para></b>
                                       int A;
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a default namespace that an element inherits makes neither a code element nor an inline element of it:
    /// both and an element inside the former are reported and laid out
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8310-003")]
    [Requirement("RH8310-005")]
    public async Task FixLaysOutElementsInAnInheritedNamespace(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <remarks xmlns="urn:x">
                                  /// {|RH8310:<code>{|RH8310:<Text>First
                                  /// second</Text>|}</code>|}
                                  /// {|RH8310:<b>First
                                  /// second</b>|}
                                  /// </remarks>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <remarks xmlns="urn:x">
                                       /// <code>
                                       /// <Text>
                                       /// First
                                       /// second
                                       /// </Text>
                                       /// </code>
                                       /// <b>
                                       /// First
                                       /// second
                                       /// </b>
                                       /// </remarks>
                                       int A;
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine, 2);
    }

    /// <summary>
    /// Verifies that the fix keeps an end tag that spans lines on its lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8310-005")]
    public async Task FixKeepsAnEndTagThatSpansLines(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>
                                  /// {|RH8310:<para>First
                                  /// second</para
                                  /// >|}
                                  /// </remarks>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <remarks>
                                       /// <para>
                                       /// First
                                       /// second
                                       /// </para
                                       /// >
                                       /// </remarks>
                                       int A;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that an empty line behind the only content line is not kept, so the element is put on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8310-005")]
    public async Task FixRemovesAnEmptyLineBehindTheOnlyContentLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>
                                  /// {|RH8310:<para>Only
                                  ///
                                  /// </para>|}
                                  /// </remarks>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <remarks>
                                       /// <para>Only</para>
                                       /// </remarks>
                                       int A;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the added lines of an element behind a start tag that spans lines take the indentation of the line on
    /// which the element starts
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8310-005")]
    public async Task FixIndentsTheElementLikeTheLineItStartsOn(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>
                                  /// <note
                                  ///    type="x">{|RH8310:<para>First
                                  /// second</para>|}</note>
                                  /// </remarks>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <remarks>
                                       /// <note
                                       ///    type="x"><para>
                                       ///    First
                                       /// second
                                       ///    </para></note>
                                       /// </remarks>
                                       int A;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of an element lays out the elements nested in it that are not reported themselves: a summary on
    /// one line spans three lines afterwards
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8310-005")]
    public async Task FixExpandsASummaryThatIsNotReportedInsideTheReportedElement(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <list type="bullet">
                                  /// {|RH8310:<item><summary>Only</summary>
                                  /// </item>|}
                                  /// </list>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <list type="bullet">
                                       /// <item>
                                       /// <summary>
                                       /// Only
                                       /// </summary>
                                       /// </item>
                                       /// </list>
                                       int A;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of an element that encloses two reported elements directly behind each other, and Fix All in one
    /// iteration, start a new line between the two
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8310-005")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllSeparatesTheInnerElementsOfAReportedElement(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <list type="bullet">
                                  /// {|RH8310:<item>{|RH8310:<term>First
                                  /// second</term>|}{|RH8310:<description>Third
                                  /// fourth</description>|}</item>|}
                                  /// </list>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <list type="bullet">
                                       /// <item>
                                       /// <term>
                                       /// First
                                       /// second
                                       /// </term>
                                       /// <description>
                                       /// Third
                                       /// fourth
                                       /// </description>
                                       /// </item>
                                       /// </list>
                                       int A;
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine, 1);
    }

    /// <summary>
    /// Verifies that fixing a nested summary first and the element around it afterwards gives the layout that the fix of the
    /// outer element alone gives
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8310-005")]
    public async Task FixesFromTheInsideToTheOutsideGiveTheSameNestedSummary(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <list type="bullet">
                                  /// <item><summary>Only
                                  /// </summary></item>
                                  /// </list>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <list type="bullet">
                                       /// <item>
                                       /// <summary>
                                       /// Only
                                       /// </summary>
                                       /// </item>
                                       /// </list>
                                       int A;
                                   }
                                   """;
        const string diagnosticId = RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalyzer.DiagnosticId;

        var plainSource = ConvertEndOfLine(source, endOfLine);
        var expected = ConvertEndOfLine(fixedSource, endOfLine);

        Assert.AreEqual(expected, await ApplyCodeFixesAtInOrderAsync(plainSource, diagnosticId, static root => GetElementLocation(root, "item")));
        Assert.AreEqual(expected,
                        await ApplyCodeFixesAtInOrderAsync(plainSource,
                                                           diagnosticId,
                                                           static root => GetElementLocation(root, "summary"),
                                                           static root => GetElementLocation(root, "item")));
    }

    /// <summary>
    /// Verifies that the fix of the outermost reported element gives the text the formatter gives for the whole document,
    /// where everything around the element is laid out already
    /// </summary>
    /// <param name="element">The outermost reported element, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("{|RH8310:<item>First\n    /// second</item>|}", DisplayName = "Several content lines")]
    [DataRow("{|RH8310:<item>{|RH8310:<term>a\n    /// </term>|}{|RH8310:<description>c\n    /// </description>|}</item>|}", DisplayName = "Two inner elements with one content line")]
    [DataRow("{|RH8310:<item>x {|RH8310:<description>a\n    /// </description>|}\n    /// </item>|}", DisplayName = "Text in front of the inner element")]
    [DataRow("{|RH8310:<item>{|RH8310:<description>{|RH8310:<para>a\n    /// b</para>|}</description>|}</item>|}", DisplayName = "Three levels")]
    [Requirement("RH8310-005")]
    public async Task FixOfTheOutermostReportedElementGivesTheOutputOfTheFormatter(string element)
    {
        await VerifyCodeFixMatchesFormatter($"class C\n{{\n    /// <list type=\"bullet\">\n    /// {element}\n    /// </list>\n    int A;\n}}");
    }

    /// <summary>
    /// Verifies that the lines the element gains start with the separator of the formatter also when the line of its start
    /// tag has another one
    /// </summary>
    /// <param name="separator">The text between the slashes and the start tag</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("", DisplayName = "None")]
    [DataRow("\t", DisplayName = "Tab")]
    [Requirement("RH8310-005")]
    public async Task FixWritesTheSeparatorOfTheAddedLines(string separator)
    {
        var source = $"class C\n{{\n    /// <remarks>\n    ///{separator}{{|RH8310:<para>First\n    /// second</para>|}}\n    /// </remarks>\n    int A;\n}}";
        var fixedSource = $"class C\n{{\n    /// <remarks>\n    ///{separator}<para>\n    /// First\n    /// second\n    /// </para>\n    /// </remarks>\n    int A;\n}}";

        await VerifyExactCodeFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the fix is offered behind a byte order mark and does not write the mark in front of the added lines, in
    /// a file that ends behind the declaration
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8310-005")]
    [Requirement("RH8310-006")]
    public async Task FixDoesNotRepeatAByteOrderMark(string endOfLine)
    {
        await VerifyCodeFixWithEndOfLine("\uFEFF/// <remarks>{|RH8310:<para>First\n/// second</para>|}</remarks>\nclass C;",
                                         "\uFEFF/// <remarks><para>\n/// First\n/// second\n/// </para></remarks>\nclass C;",
                                         endOfLine);
    }

    /// <summary>
    /// Verifies that a tab in front of a line of the comment, which RH5601 reports, withholds the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-015")]
    public async Task ATabInFrontOfTheCommentWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              →/// <remarks>
                              →/// {|RH8310:<para>First
                              →/// second</para>|}
                              →/// </remarks>
                                  int A;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ExpandWhitespaceMarkers(ConvertEndOfLine(source, endOfLine)));
    }

    /// <summary>
    /// Verifies that the title of the fix differs from the title of the RH8307 fix, which can be offered at the same place
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task FixHasATitleOfItsOwn()
    {
        const string source = """
                              class C
                              {
                                  /// <remarks>
                                  /// <para>First
                                  /// second</para>
                                  /// </remarks>
                                  int A;
                              }
                              """;

        var actions = await GetCodeFixActionsAsync(source,
                                                   RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalyzer.DiagnosticId,
                                                   static root => GetElementLocation(root, "para"));

        Assert.HasCount(1, actions);
        Assert.AreEqual(CodeFixResources.RH8310Title, actions[0].Title);
        Assert.AreNotEqual(CodeFixResources.RH8307Title, actions[0].Title);
    }

    /// <summary>
    /// Verifies the specification example: an element of a comment that starts behind a token is reported, and no fix is
    /// offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8310-006")]
    public async Task SpecExampleNoFixIsOfferedForACommentBehindAToken(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int A; /// <remarks>
                                  /// {|RH8310:<para>First
                                  /// second</para>|}
                                  /// </remarks>
                                  int B;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: an element of a comment that starts behind an ordinary comment is reported, and no
    /// fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8310-006")]
    public async Task SpecExampleNoFixIsOfferedForACommentBehindAnOrdinaryComment(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /* c */ /// <remarks>
                                  /// {|RH8310:<para>First
                                  /// second</para>|}
                                  /// </remarks>
                                  int D;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that an element of a comment that starts behind a delimited documentation comment is reported, and that no
    /// fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8310-006")]
    public async Task NoFixIsOfferedForACommentBehindADelimitedDocumentationComment(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /** <summary>Value</summary> */ /// <remarks>
                                  /// {|RH8310:<para>First
                                  /// second</para>|}
                                  /// </remarks>
                                  int D;
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string source = """
                              class C
                              {
                                  /// <list type="bullet">
                                  /// {|#0:<item>{|#1:<term>First
                                  /// second</term>|}<description>Text</description></item>|}
                                  /// {|#2:<item>Third
                                  /// fourth</item>|}
                                  /// {|#3:<item>Only
                                  /// </item>|}
                                  /// </list>
                                  int A;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <list type="bullet">
                                       /// <item>
                                       /// <term>
                                       /// First
                                       /// second
                                       /// </term>
                                       /// <description>Text</description>
                                       /// </item>
                                       /// <item>
                                       /// Third
                                       /// fourth
                                       /// </item>
                                       /// <item>Only</item>
                                       /// </list>
                                       int A;
                                   }
                                   """;

        // The fix of the first element also lays out the element inside it, whose diagnostic is then gone
        return new FixAllScenario(source,
                                  fixedSource,
                                  Diagnostics(RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    #endregion // BatchCodeFixTestsBase
}
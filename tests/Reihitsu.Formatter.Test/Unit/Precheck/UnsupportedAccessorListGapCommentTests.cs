using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.Precheck;

/// <summary>
/// Tests for the unsupported shape of a comment, a directive, or disabled text between the token in front of the opening brace of
/// an accessor list that the line-break phase joins onto its declaration's line and that brace (FMT-UNSUP-025): every kind of
/// trivia on one line and on lines of its own, on both sides of the gap, documentation comments in every documentation mode,
/// properties and indexers of every kind of member, the lists and gaps that stay supported, the shapes that keep their own
/// reason, every entry point, node-level inputs that hold only the list or an accessor, and the closure of the formatter's output,
/// each under LF and CRLF line endings
/// </summary>
[TestClass]
public class UnsupportedAccessorListGapCommentTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// A property <c>P</c> that holds a line comment in front of the opening brace of its list of auto accessors, beside a method
    /// <c>N</c> that holds none
    /// </summary>
    private const string RefusedPropertyBesideFormattableMethod = """
                                                                  class C
                                                                  {
                                                                      public int P // c
                                                                      {
                                                                          get;
                                                                          set;
                                                                      }

                                                                      void N(){ }
                                                                  }
                                                                  """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example: a comment between the token in front of the opening brace of a list of auto accessors
    /// and the brace is refused, on one line and on lines of its own, with an initializer behind the list, and in front of an
    /// indexer's list; the input is returned unchanged, and the first comment, which starts in line 3, column 11, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    public void SpecExampleCommentInFrontOfTheOpeningBraceIsUnsupported()
    {
        const string input = """
                             abstract class C
                             {
                                 int Q /* q */ { get; set; }

                                 int R // r
                                 { get; set; }

                                 int S /* s */
                                 {
                                     get;
                                     set;
                                 }

                                 int T /* t */ { get;
                                     set; }

                                 int V /* v */ { get; set; } = 5;

                                 public abstract int this[int a] /* i */ { get; }
                             }
                             """;

        AssertUnsupportedFor(AccessorListGapCommentReason, input, "/* q */");
        AssertStartsAt(input, 2, 10);
    }

    /// <summary>
    /// Verifies each further place of the first specification example on its own: the input is refused, and the place's comment is
    /// reported
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    [DataRow("    int R // r\n    { get; set; }", "// r", DisplayName = "End-of-line comment, list on the next line")]
    [DataRow("    int S /* s */\n    {\n        get;\n        set;\n    }", "/* s */", DisplayName = "Block comment, list over several lines")]
    [DataRow("    int T /* t */ { get;\n        set; }", "/* t */", DisplayName = "Block comment, list wrapped inside")]
    [DataRow("    int V /* v */ { get; set; } = 5;", "/* v */", DisplayName = "Initializer behind the list")]
    [DataRow("    public abstract int this[int a] /* i */ { get; }", "/* i */", DisplayName = "Indexer")]
    public void EachPlaceOfTheSpecExampleIsUnsupported(string member, string reported)
    {
        AssertUnsupportedFor(AccessorListGapCommentReason, WrapInAbstractClass(member), reported);
    }

    /// <summary>
    /// Verifies the specification example: a conditional group in front of the opening brace is refused, and the <c>#if X</c>,
    /// which starts in line 4, column 1, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    public void SpecExampleConditionalGroupInFrontOfTheOpeningBraceIsUnsupported()
    {
        const string input = """
                             class C
                             {
                                 int P
                             #if X
                                     // x
                             #endif
                                 {
                                     get;
                                     set;
                                 }
                             }
                             """;

        AssertUnsupportedFor(AccessorListGapCommentReason, input, "#if X");
        AssertStartsAt(input, 3, 0);
    }

    /// <summary>
    /// Verifies the specification example: a comment in front of the opening brace of the list of an interface's property and
    /// indexer is refused, and the first comment, which starts in line 3, column 11, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    public void SpecExampleMembersOfAnInterfaceAreUnsupported()
    {
        const string input = """
                             interface I
                             {
                                 int P /* p */ { get; }

                                 int this[int a] // a
                                 {
                                     get;
                                 }
                             }
                             """;

        AssertUnsupportedFor(AccessorListGapCommentReason, input, "/* p */");
        AssertStartsAt(input, 2, 10);
        AssertUnsupportedFor(AccessorListGapCommentReason, "interface I\n{\n    int this[int a] // a\n    {\n        get;\n    }\n}", "// a");
    }

    /// <summary>
    /// Verifies the specification example of the other side: a comment above the declaration, behind the opening brace, behind the
    /// declaration's last token, in front of a list that holds a comment between its braces, of a list with accessor bodies, of a
    /// list with an attributed accessor, and of an event's accessor list does not refuse the input, which is formatted as shown
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    public void SpecExampleNeighboursAreFormatted()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 private int _r;

                                 private Action _h;

                                 // p
                                 int P
                                 {
                                     get; set;
                                 }

                                 int Q
                                 { // q
                                     get; set;
                                 }

                                 int R { get; set; } // r

                                 int X /* x */
                                 {
                                     get; // g
                                     set;
                                 }

                                 int B /* b */ { get { return _r; } set { _r = value; } }

                                 int G /* g */ { get { return _r; } }

                                 int W /* w */ { [Obsolete] get; set; }

                                 event Action E /* e */ { add { _h += value; } remove { _h -= value; } }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    private int _r;
                                    private Action _h;

                                    // p
                                    int P { get; set; }

                                    int Q
                                    { // q
                                        get;
                                        set;
                                    }

                                    int R { get; set; } // r

                                    int X /* x */
                                    {
                                        get; // g
                                        set;
                                    }

                                    int B /* b */
                                    {
                                        get => _r;
                                        set => _r = value;
                                    }

                                    int G /* g */
                                    {
                                        get => _r;
                                    }

                                    int W /* w */ { [Obsolete] get; set; }

                                    event Action E /* e */
                                    {
                                        add
                                        {
                                            _h += value;
                                        }
                                        remove
                                        {
                                            _h -= value;
                                        }
                                    }
                                }
                                """;

        AssertSupported(input);
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that every kind of trivia between a property's name and the opening brace of its list refuses the input: a block
    /// comment on one line, a block comment on a line of its own, a delimited documentation comment on one line and on a line of
    /// its own, an end-of-line comment, a comment on a line of its own, also above a blank line in front of the opening brace, a
    /// conditional group, a conditional group with disabled text, and a <c>#pragma</c>
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    [DataRow("    int P /* c */ { get; set; }", "/* c */", DisplayName = "Block comment on one line")]
    [DataRow("    int P\n    /* c */\n    { get; set; }", "/* c */", DisplayName = "Block comment on a line of its own")]
    [DataRow("    int P /** c */ { get; set; }", "/** c */", DisplayName = "Delimited documentation comment on one line")]
    [DataRow("    int P\n    /** c */\n    { get; set; }", "/** c */", DisplayName = "Delimited documentation comment on a line of its own")]
    [DataRow("    int P // c\n    {\n        get;\n        set;\n    }", "// c", DisplayName = "End-of-line comment")]
    [DataRow("    int P\n    // c\n    { get; set; }", "// c", DisplayName = "Comment on a line of its own")]
    [DataRow("    int P\n    // c\n\n    {\n        get;\n    }", "// c", DisplayName = "Comment on a line of its own above a blank line")]
    [DataRow("    int P\n#if X\n#endif\n    { get; set; }", "#if X", DisplayName = "Conditional group")]
    [DataRow("    int P\n#if false\n    // c\n#endif\n    { get; set; }", "#if false", DisplayName = "Conditional group with disabled text")]
    [DataRow("    int P\n#pragma warning disable CS0168\n    { get; set; }", "#pragma warning disable CS0168", DisplayName = "Pragma")]
    public void EveryTriviaInTheGapIsUnsupported(string member, string reported)
    {
        AssertUnsupportedFor(AccessorListGapCommentReason, WrapInClass(member), reported);
    }

    /// <summary>
    /// Verifies both sides of the gap: trivia in the trailing trivia of the name, in the leading trivia of the opening brace, and
    /// on both sides at once refuses the input, and the first comment in the gap is reported
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    [DataRow("    int P /* a */\n    { get; set; }", "/* a */", DisplayName = "Trailing trivia of the name")]
    [DataRow("    int P\n    /* b */ { get; set; }", "/* b */", DisplayName = "Leading trivia of the opening brace")]
    [DataRow("    int P /* a */\n    // b\n    { get; set; }", "/* a */", DisplayName = "Both sides")]
    [DataRow("    int this[int i] /* a */\n    // b\n    { get; set; }", "/* a */", DisplayName = "Both sides of an indexer's gap")]
    public void TriviaOnEitherSideOfTheGapIsUnsupported(string member, string reported)
    {
        AssertUnsupportedFor(AccessorListGapCommentReason, WrapInClass(member), reported);
    }

    /// <summary>
    /// Verifies that a documentation comment in the gap refuses the input in every documentation mode, in which it is a
    /// documentation comment or an ordinary comment: a delimited documentation comment, a single-line documentation comment on a
    /// line of its own in front of the opening brace, and a single-line documentation comment behind the name
    /// </summary>
    /// <param name="documentationMode">The documentation mode of the parse</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Diagnose)]
    public void DocumentationCommentInTheGapIsUnsupportedInEveryDocumentationMode(DocumentationMode documentationMode)
    {
        var parseOptions = CSharpParseOptions.Default.WithDocumentationMode(documentationMode);

        AssertUnsupportedFor(AccessorListGapCommentReason,
                             WrapInClass("    public int P /** d */ { get; set; }"),
                             "/** d */",
                             parseOptions: parseOptions);
        AssertUnsupportedFor(AccessorListGapCommentReason,
                             WrapInClass("    public int P\n    /// <summary>x</summary>\n    { get; set; }"),
                             "/// <summary>x</summary>",
                             parseOptions: parseOptions);
        AssertUnsupportedFor(AccessorListGapCommentReason, WrapInClass("    public int P /// x\n    { get; }"), "/// x", parseOptions: parseOptions);
    }

    /// <summary>
    /// Verifies that the gap is refused in front of the list of auto accessors of every kind of property outside an
    /// interface: an <c>init</c> accessor, a <c>required</c> property, a static property with an initializer, a get-only auto
    /// property, an abstract property, a partial property's declaring part, and a property of a struct and of a record
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    [DataRow("class C\n{\n    public int P /* c */ { get; init; }\n}", "/* c */", DisplayName = "Init accessor")]
    [DataRow("class C\n{\n    public required int P /* c */ { get; set; }\n}", "/* c */", DisplayName = "Required property")]
    [DataRow("class C\n{\n    static int P /* c */ { get; } = 1;\n}", "/* c */", DisplayName = "Static get-only property with an initializer")]
    [DataRow("class C\n{\n    int P /* c */ { get; }\n}", "/* c */", DisplayName = "Get-only auto property")]
    [DataRow("abstract class C\n{\n    public abstract int P /* c */ { get; set; }\n}", "/* c */", DisplayName = "Abstract property")]
    [DataRow("partial class C\n{\n    public partial int P /* c */ { get; set; }\n}\n\npartial class C\n{\n    private int _p;\n\n    public partial int P { get => _p; set => _p = value; }\n}", "/* c */", DisplayName = "Declaring part of a partial property")]
    [DataRow("struct S\n{\n    public int P /* c */ { get; set; }\n}", "/* c */", DisplayName = "Property of a struct")]
    [DataRow("record R\n{\n    public int P /* c */ { get; init; }\n}", "/* c */", DisplayName = "Property of a record")]
    public void GapOfEveryKindOfPropertyOfAClassAStructAndARecordIsUnsupported(string input, string reported)
    {
        AssertUnsupportedFor(AccessorListGapCommentReason, input, reported);
    }

    /// <summary>
    /// Verifies that the gap is refused in front of the list of auto accessors of every kind of property and indexer of an
    /// interface: a plain property, an explicit interface property and indexer reabstracted in an interface, and a static
    /// abstract property
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    [DataRow("interface I\n{\n    int P /* c */ { get; set; }\n}", "/* c */", DisplayName = "Property of an interface")]
    [DataRow("interface I\n{\n    int P { get; }\n}\n\ninterface J : I\n{\n    abstract int I.P /* c */ { get; }\n}", "/* c */", DisplayName = "Explicit interface property")]
    [DataRow("interface I\n{\n    int this[int a] { get; }\n}\n\ninterface J : I\n{\n    abstract int I.this[int a] /* c */ { get; }\n}", "/* c */", DisplayName = "Explicit interface indexer")]
    [DataRow("interface I\n{\n    static abstract int P /* c */ { get; }\n}", "/* c */", DisplayName = "Static abstract interface property")]
    public void GapOfEveryKindOfPropertyAndIndexerOfAnInterfaceIsUnsupported(string input, string reported)
    {
        AssertUnsupportedFor(AccessorListGapCommentReason, input, reported);
    }

    /// <summary>
    /// Verifies that the gap is checked wherever the declaration stands: a property of a type nested in a class, of a class in a
    /// namespace block, and of a class nested two levels deep
    /// </summary>
    /// <param name="input">The source text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    [DataRow("class C\n{\n    class D\n    {\n        int P /* c */ { get; set; }\n    }\n}", DisplayName = "Type nested in a class")]
    [DataRow("namespace N\n{\n    class C\n    {\n        int P /* c */ { get; set; }\n    }\n}", DisplayName = "Class in a namespace block")]
    [DataRow("class C\n{\n    class D\n    {\n        struct E\n        {\n            int P /* c */ { get; set; }\n        }\n    }\n}", DisplayName = "Type nested two levels deep")]
    public void GapIsCheckedWhereverTheDeclarationStands(string input)
    {
        AssertUnsupportedFor(AccessorListGapCommentReason, input, "/* c */");
    }

    /// <summary>
    /// Verifies the other side of the bodies: a comment in front of the list of a property or an indexer in which one accessor has a
    /// block body or an expression body does not refuse the input — both accessors with bodies, a get-only list with a body, a list
    /// with one auto accessor and one with a body, an indexer with a body, and the implementing part of a partial property
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    [DataRow("    int B /* b */ { get { return _r; } set { _r = value; } }", DisplayName = "Block bodies")]
    [DataRow("    int E /* e */ { get => _r; set => _r = value; }", DisplayName = "Expression bodies")]
    [DataRow("    int G /* g */ { get { return _r; } }", DisplayName = "Get-only with a block body")]
    [DataRow("    int G // g\n    {\n        get => _r;\n    }", DisplayName = "Get-only with an expression body behind an end-of-line comment")]
    [DataRow("    int M /* m */ { get; set => field = value; }", DisplayName = "One auto accessor and one with a body")]
    [DataRow("    int this[int a] /* i */ { get { return a; } }", DisplayName = "Indexer with a body")]
    public void GapInFrontOfAListWithABodyIsSupported(string member)
    {
        AssertSupported(WrapInClass(member));
    }

    /// <summary>
    /// Verifies the other side of the attribute: a comment in front of a list of auto accessors one of which carries an attribute
    /// does not refuse the input, and the list stays on its line or over the lines it is written on
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    public void GapInFrontOfAListWithAnAttributedAccessorIsSupported()
    {
        AssertSupported(WrapInClass("    int W /* w */ { [Obsolete] get; set; }"));
        AssertSupported(WrapInClass("    int W /* w */ { get; [Obsolete] set; }"));
        AssertSupported(WrapInClass("    int this[int a] // a\n    {\n        [Obsolete]\n        get;\n    }"));
    }

    /// <summary>
    /// Verifies the other side of the interior: a comment, a directive, or disabled text between the braces of a list of auto
    /// accessors takes the list out of the shape, whatever stands in front of its opening brace, and the input is formatted
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    [DataRow("    int X /* x */\n    {\n        get; // g\n        set;\n    }", DisplayName = "Comment behind an accessor")]
    [DataRow("    int X /* x */\n    {\n        // g\n        get;\n        set;\n    }", DisplayName = "Comment in front of the first accessor")]
    [DataRow("    int X // x\n    {\n        get;\n        set;\n        // s\n    }", DisplayName = "Comment in front of the closing brace")]
    [DataRow("    int X /* x */\n    {\n#if X\n        get;\n#endif\n        set;\n    }", DisplayName = "Conditional group between the braces")]
    public void GapInFrontOfAListWithSomethingBetweenItsBracesIsSupported(string member)
    {
        AssertSupported(WrapInClass(member));
    }

    /// <summary>
    /// Verifies the other side of the member kind: a comment in front of the opening brace of an event's accessor list does not
    /// refuse the input
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    [DataRow("    event Action E /* e */ { add { _h += value; } remove { _h -= value; } }", DisplayName = "Block comment")]
    [DataRow("    event Action E // e\n    {\n        add\n        {\n            _h += value;\n        }\n        remove\n        {\n            _h -= value;\n        }\n    }", DisplayName = "End-of-line comment")]
    public void GapInFrontOfAnEventsAccessorListIsSupported(string member)
    {
        AssertSupported(WrapInClass(member));
    }

    /// <summary>
    /// Verifies the other side of the gap: a comment above the declaration, behind the opening brace, and behind the declaration's
    /// last token does not refuse the input, and whitespace and line breaks alone in the gap do not either, the list joining the
    /// declaration's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    public void TriviaOutsideTheGapIsSupported()
    {
        AssertSupported(WrapInClass("    // c\n    int P { get; set; }"));
        AssertSupported(WrapInClass("    int P\n    { // c\n        get;\n        set;\n    }"));
        AssertSupported(WrapInClass("    int P { get; set; } // c"));
        AssertSupported(WrapInClass("    int V { get; set; } = 5; // c"));
        AssertRuleResult("class C\n{\n    int P\n    {\n        get;\n        set;\n    }\n}", "class C\n{\n    int P { get; set; }\n}");
        AssertRuleResult("class C\n{\n    int this[int a]\n\n    {\n        get;\n    }\n}", "class C\n{\n    int this[int a] { get; }\n}");
    }

    /// <summary>
    /// Verifies the region directive: in front of a list this requirement refuses, the region directive gives this requirement's
    /// reason and location, not those of a region directive inside a member; in front of a list it does not refuse, it gives the
    /// reason of a region directive inside a member
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    [Requirement("FMT-UNSUP-023")]
    public void RegionDirectiveInTheGapGivesTheReasonOfTheList()
    {
        const string autoList = """
                                class C
                                {
                                    int P
                                    #region r
                                    #endregion
                                    { get; set; }
                                }
                                """;
        const string bodiedList = """
                                  class C
                                  {
                                      private int _r;

                                      int G
                                      #region r
                                      #endregion
                                      { get { return _r; } }
                                  }
                                  """;

        AssertUnsupportedFor(AccessorListGapCommentReason, autoList, "#region r");
        AssertStartsAt(autoList, 3, 4);
        AssertUnsupportedFor(RegionInsideMemberReason, bodiedList, "#region r");
        AssertStartsAt(bodiedList, 5, 4);
    }

    /// <summary>
    /// Verifies the order: where another shape starts earlier in the text, its reason is given — a comment between the type and the
    /// name in front of a gap comment — and where the gap comment starts earlier, this requirement's reason is given, also in front
    /// of a comment behind the <c>=</c> of the initializer
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    public void FirstShapeInTheTextDecidesTheReason()
    {
        AssertUnsupportedFor(DeclarationTypeNameCommentReason, WrapInClass("    public int // a\n        P /* b */ { get; set; }"), "// a");
        AssertUnsupportedFor(AccessorListGapCommentReason, WrapInClass("    int V /* a */ { get; set; } = // b\n        5;"), "/* a */");
    }

    /// <summary>
    /// Verifies that a property inside disabled text is not checked: where <c>X</c> is not defined, the declaration is disabled
    /// text and the input is formatted, and where it is defined, the input is refused
    /// </summary>
    /// <param name="defineX">Whether <c>X</c> is defined</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    [DataRow(false, DisplayName = "X not defined")]
    [DataRow(true, DisplayName = "X defined")]
    public void GapInDisabledTextIsNotChecked(bool defineX)
    {
        var parseOptions = defineX ? CSharpParseOptions.Default.WithPreprocessorSymbols("X") : CSharpParseOptions.Default;
        var input = WrapInClass("#if X\n    int P /* c */ { get; set; }\n#endif");

        if (defineX)
        {
            AssertUnsupportedFor(AccessorListGapCommentReason, input, "/* c */", parseOptions: parseOptions);
        }
        else
        {
            AssertSupported(input, parseOptions);
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatDocumentAsync"/> returns a refused document unchanged and reports the
    /// comment in front of the opening brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    public async Task FormatDocumentAsyncRefusesTheShape()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(RefusedPropertyBesideFormattableMethod, endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, text);

                var result = await ReihitsuFormatter.FormatDocumentAsync(document, cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, (await result.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
                AssertReportsComment(result.Unsupported, text);
            }
        }
    }

    /// <summary>
    /// Verifies that the node-level entry points refuse a target or a context that holds the property with the comment in front of
    /// the opening brace of its list, and format the method beside it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    public async Task NodeLevelEntryPointsRefuseATargetThatHoldsTheShape()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(RefusedPropertyBesideFormattableMethod, endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, text);
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var type = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single();
                var property = root.DescendantNodes().OfType<PropertyDeclarationSyntax>().Single();
                var method = root.DescendantNodes().OfType<MethodDeclarationSyntax>().Single();

                var nodeResult = ReihitsuFormatter.FormatNode(property, cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(property.ToFullString(), nodeResult.Output.ToFullString());
                AssertReportsComment(nodeResult.Unsupported, text);

                var targetResult = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                     property,
                                                                                     cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, (await targetResult.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
                AssertReportsComment(targetResult.Unsupported, text);

                var contextResult = await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                                 method,
                                                                                                 type,
                                                                                                 cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, (await contextResult.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
                AssertReportsComment(contextResult.Unsupported, text);

                var besideResult = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                     method,
                                                                                     cancellationToken: TestContext.CancellationToken);

                Assert.IsNull(besideResult.Unsupported);
                Assert.AreNotEqual(text,
                                   (await besideResult.Output.GetTextAsync(TestContext.CancellationToken)).ToString(),
                                   "The method beside the shape must be formatted.");
            }
        }
    }

    /// <summary>
    /// Verifies that a node-level input holds the shape only when it holds the property or indexer declaration: the accessor list
    /// alone, whose opening brace holds the comment in its leading trivia, and one of its accessors alone do not hold the shape,
    /// while the property, the indexer, and the type that declares them do
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-003")]
    [Requirement("FMT-UNSUP-025")]
    public void NodeThatHoldsOnlyTheListOrAnAccessorDoesNotHoldTheShape()
    {
        const string input = "interface I\n{\n    int P\n    /* c1 */ { get; set; }\n\n    int this[int a] /* c2 */ { get; }\n}";

        foreach (var endOfLine in _lineEndings)
        {
            var root = CSharpSyntaxTree.ParseText(NormalizeLineEndings(input, endOfLine), cancellationToken: TestContext.CancellationToken)
                                       .GetRoot(TestContext.CancellationToken);
            var type = root.DescendantNodes().OfType<InterfaceDeclarationSyntax>().Single();
            var property = root.DescendantNodes().OfType<PropertyDeclarationSyntax>().Single();
            var indexer = root.DescendantNodes().OfType<IndexerDeclarationSyntax>().Single();

            foreach (var node in new SyntaxNode[]
                                 {
                                     property.AccessorList,
                                     property.AccessorList.Accessors[0],
                                     indexer.AccessorList,
                                     indexer.AccessorList.Accessors[0]
                                 })
            {
                Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(node), $"The node '{node.Kind()}' holds only the list or an accessor.");
                Assert.IsNull(ReihitsuFormatter.FormatNode(node, cancellationToken: TestContext.CancellationToken).Unsupported,
                              $"The node '{node.Kind()}' must be formatted.");
            }

            foreach (var node in new SyntaxNode[] { property, indexer, type })
            {
                Assert.AreEqual(AccessorListGapCommentReason,
                                ReihitsuFormatter.FindUnsupportedSyntax(node)?.Reason,
                                $"The node '{node.Kind()}' holds the declaration.");
            }
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FindUnsupportedSyntax(SyntaxNode)"/> answers for a node a code fix builds: a property and an
    /// indexer built with a comment in front of the opening brace of their list of auto accessors are refused, and the same nodes
    /// without the comment, and with a body, are not
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    public void FindUnsupportedSyntaxAnswersForABuiltNode()
    {
        var nodes = new SyntaxNode[]
                    {
                        SyntaxFactory.ParseMemberDeclaration("int P /* c */ { get; set; }"),
                        SyntaxFactory.ParseMemberDeclaration("int this[int a] /* c */ { get; }")
                    };

        foreach (var node in nodes)
        {
            var unsupported = ReihitsuFormatter.FindUnsupportedSyntax(node);

            Assert.IsNotNull(unsupported, $"The node '{node.Kind()}' must be refused.");
            Assert.AreEqual(AccessorListGapCommentReason, unsupported.Reason);
            AssertLocationIsShape(unsupported.Location, node.ToFullString(), "/* c */", 0, "LF");
        }

        Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(SyntaxFactory.ParseMemberDeclaration("int P { get; set; }")));
        Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(SyntaxFactory.ParseMemberDeclaration("int P /* c */ { get { return 1; } }")));
    }

    /// <summary>
    /// Verifies that the formatter never writes the shape: the join of a list onto the declaration's line keeps a comment behind
    /// the declaration's line, behind the opening brace, and above the declaration out of the gap, also behind a wrapped indexer
    /// declaration and in front of an initializer; the output, formatted again, is neither refused nor changed
    /// </summary>
    /// <param name="member">The member of <c>C</c></param>
    [TestMethod]
    [Requirement("FMT-UNSUP-005")]
    [Requirement("FMT-UNSUP-025")]
    [DataRow("    int P\n    {\n        get;\n        set;\n    } // c", DisplayName = "Comment behind the closing brace of a spread list")]
    [DataRow("    int P\n    { // c\n        get;\n        set;\n    }", DisplayName = "Comment behind the opening brace of a spread list")]
    [DataRow("    // c\n    int P\n    {\n        get;\n        set;\n    }", DisplayName = "Comment above a spread list")]
    [DataRow("    int V\n    {\n        get;\n        set;\n    } = 5; // c", DisplayName = "Comment behind the initializer of a spread list")]
    [DataRow("    int this[int a, // a\n             int b]\n    {\n        get;\n        set;\n    }", DisplayName = "Wrapped indexer declaration with a comment in its parameter list")]
    [DataRow("    int G /* g */ { get { return _r; } }", DisplayName = "Get-only list with a body behind a comment")]
    [DataRow("    int X /* x */ { get; /* g */ set; }", DisplayName = "Comment between the braces")]
    public void OutputOfTheFormatterIsNotUnsupported(string member)
    {
        AssertFormattedOutputIsNotRefused(WrapInClass(member));
    }

    /// <summary>
    /// Wraps members in a class <c>C</c> with the usings and fields its members use
    /// </summary>
    /// <param name="members">The members, indented by four spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInClass(string members)
    {
        return $"using System;\n\nclass C\n{{\n    private int _r;\n\n    private Action _h;\n\n{members}\n\n    public int Get() => _r;\n}}";
    }

    /// <summary>
    /// Wraps members in an abstract class <c>C</c>
    /// </summary>
    /// <param name="members">The members, indented by four spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInAbstractClass(string members)
    {
        return $"abstract class C\n{{\n{members}\n}}";
    }

    /// <summary>
    /// Asserts that the outcome reports this requirement's reason and the span of the line comment in the given text
    /// </summary>
    /// <param name="unsupported">The reported outcome</param>
    /// <param name="text">The text of the caller's syntax tree</param>
    private static void AssertReportsComment(UnsupportedSyntax unsupported, string text)
    {
        Assert.IsNotNull(unsupported, "The input must be reported as unsupported.");
        Assert.AreEqual(AccessorListGapCommentReason, unsupported.Reason);
        AssertLocationIsShape(unsupported.Location, text, "// c", 0, "the document's");
    }

    /// <summary>
    /// Creates a document with the given text in a new project of the workspace
    /// </summary>
    /// <param name="workspace">The workspace</param>
    /// <param name="text">The document's text</param>
    /// <returns>The document</returns>
    private static Document CreateDocument(AdhocWorkspace workspace, string text)
    {
        return workspace.AddProject("TestProject", LanguageNames.CSharp).AddDocument("Test.cs", SourceText.From(text));
    }

    /// <summary>
    /// Asserts that the formatter reports the shape of the input in the given line and column, under LF and CRLF line endings
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="line">The zero-based line</param>
    /// <param name="character">The zero-based column</param>
    private void AssertStartsAt(string input, int line, int character)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var tree = CSharpSyntaxTree.ParseText(NormalizeLineEndings(input, endOfLine), cancellationToken: TestContext.CancellationToken);

            Assert.AreEqual(new LinePosition(line, character),
                            ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken)
                                             .Unsupported
                                             .Location
                                             .GetLineSpan()
                                             .StartLinePosition);
        }
    }

    /// <summary>
    /// Formats the input, then formats its output again, under LF and CRLF line endings, and verifies that neither pass refuses its
    /// input and that the second pass changes nothing
    /// </summary>
    /// <param name="input">The source text</param>
    private void AssertFormattedOutputIsNotRefused(string input)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var endingName = DescribeLineEnding(endOfLine);
            var first = ReihitsuFormatter.FormatSyntaxTree(CSharpSyntaxTree.ParseText(NormalizeLineEndings(input, endOfLine),
                                                                                      cancellationToken: TestContext.CancellationToken),
                                                           cancellationToken: TestContext.CancellationToken);

            Assert.IsNull(first.Unsupported, $"The input must be formatted under {endingName} line endings: {first.Unsupported?.Reason}");

            var output = first.Output.ToString();
            var second = ReihitsuFormatter.FormatSyntaxTree(CSharpSyntaxTree.ParseText(output, cancellationToken: TestContext.CancellationToken),
                                                            cancellationToken: TestContext.CancellationToken);

            Assert.IsNull(second.Unsupported, $"The formatted output must not be refused under {endingName} line endings:{endOfLine}{output}");
            Assert.AreEqual(output, second.Output.ToString(), $"The formatted output must be stable under {endingName} line endings.");
        }
    }

    #endregion // Methods
}
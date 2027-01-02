using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Tests which empty comments <see cref="RH3201CommentsMustContainTextAnalyzer"/> takes as the paragraph break of a comment
/// block, for every kind of line that can stand next to the empty one, and what
/// <see cref="RH3201CommentsMustContainTextCodeFixProvider"/> leaves of the block
/// </summary>
[TestClass]
public class RH3201EmptyLineBetweenCommentsTests : BatchCodeFixTestsBase<RH3201CommentsMustContainTextAnalyzer, RH3201CommentsMustContainTextCodeFixProvider>
{
    #region Constants

    /// <summary>
    /// The text that stands for the empty comment in a source
    /// </summary>
    private const string EmptyCommentPlaceholder = "EMPTY";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Comment lines of every ordinary kind
    /// </summary>
    private static IEnumerable<TestDataRow<string>> OrdinaryCommentLines => new (string Lines, string DisplayName)[]
                                                                            {
                                                                                ("// text", "Slash comment"),
                                                                                ("//// text", "Four-slash comment"),
                                                                                ("/* text */", "Block comment"),
                                                                                ("/* text,\n   continued. */", "Block comment on two lines"),
                                                                                ("/* text,\n\n// continued. */", "Block comment whose last line starts with two slashes"),
                                                                                ("/* a */ // text", "Block comment and slash comment"),
                                                                                ("/* a */ /* text */", "Two block comments"),
                                                                                ("/* text,\n   continued. */ /* more,\n   continued. */", "Two block comments that share a line"),
                                                                                ("/* text,\n   continued. */ // more", "Block comment on two lines and slash comment"),
                                                                                ("/*** text ***/", "Comment that starts with three stars"),
                                                                                ("/***/", "Comment of one star"),
                                                                                ("/*** text,\n     continued. ***/", "Comment that starts with three stars on two lines")
                                                                            }.Select(static row => new TestDataRow<string>(row.Lines)
                                                                                                   {
                                                                                                       DisplayName = row.DisplayName
                                                                                                   });

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies an empty comment line between a comment line of any ordinary kind and a <c>//</c> line is not
    /// reported, whichever of the two is above
    /// </summary>
    /// <param name="neighbour">Comment lines next to the empty comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(OrdinaryCommentLines))]
    [Requirement("RH3201-002")]
    public async Task EmptyLineNextToAnOrdinaryCommentLineIsNotReported(string neighbour)
    {
        await VerifyEmptyLineIsNotReported(CreateMembers(neighbour, "// Other."));
        await VerifyEmptyLineIsNotReported(CreateMembers("// Other.", neighbour));
    }

    /// <summary>
    /// Verifies an empty comment line between two lines of the same ordinary kind of comment is not reported
    /// </summary>
    /// <param name="neighbour">Comment lines above and below the empty comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(OrdinaryCommentLines))]
    [Requirement("RH3201-002")]
    public async Task EmptyLineBetweenTwoOrdinaryCommentLinesOfOneKindIsNotReported(string neighbour)
    {
        await VerifyEmptyLineIsNotReported(CreateMembers(neighbour, neighbour));
    }

    /// <summary>
    /// Verifies an empty comment line next to a <c>///</c> or <c>/** */</c> comment that documents nothing, in front of a
    /// statement, is not reported, whether or not documentation comments are parsed. A neighbour without text at the edge of the block is
    /// </summary>
    /// <param name="neighbour">Comment lines next to the empty comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// text", DisplayName = "Triple-slash comment")]
    [DataRow("/// text\n/// more", DisplayName = "Two triple-slash lines")]
    [DataRow("{|RH3201:///|}", DisplayName = "Triple-slash comment without text at the edge of the block")]
    [DataRow("/** text */", DisplayName = "Delimited documentation comment")]
    [DataRow("/** text,\n    continued. */", DisplayName = "Delimited documentation comment on two lines")]
    [DataRow("/** a */ /* text */", DisplayName = "Delimited documentation comment and block comment")]
    [Requirement("RH3201-002")]
    public async Task EmptyLineNextToADocumentationCommentThatDocumentsNothingIsNotReported(string neighbour)
    {
        await VerifyEmptyLineIsNotReported(CreateStatements(neighbour, "// Other."));
        await VerifyEmptyLineIsNotReported(CreateStatements("// Other.", neighbour));
        await VerifyEmptyLineIsNotReported(CreateStatements(neighbour, neighbour));
    }

    /// <summary>
    /// Verifies an empty comment line below a <c>///</c> comment that a later <c>///</c> comment detaches from the declaration
    /// is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-002")]
    public async Task EmptyLineBelowADetachedDocumentationCommentIsNotReported()
    {
        await VerifyEmptyLineIsNotReported(CreateMembers("/// <summary>Old.</summary>", "// Note.\n/// <summary>New.</summary>"));
    }

    /// <summary>
    /// Verifies an empty comment line next to a <c>///</c> or <c>/** */</c> comment that a comment that starts with <c>/***</c>
    /// detaches from the declaration is not reported, whether or not documentation comments are parsed
    /// </summary>
    /// <param name="above">Lines above the empty comment</param>
    /// <param name="below">Lines below the empty comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("// First.", "/// <summary>Second.</summary>\n/*** Third. ***/\n/// <summary>Fourth.</summary>", DisplayName = "Detached triple-slash comment below")]
    [DataRow("// First.", "/** <summary>Second.</summary> */\n/*** Third. ***/\n/** <summary>Fourth.</summary> */", DisplayName = "Detached delimited comment below")]
    [DataRow("/// <summary>First.</summary>", "/*** Second. ***/\n/// <summary>Third.</summary>", DisplayName = "Detached triple-slash comment above")]
    [DataRow("/** <summary>First.</summary> */", "/*** Second. ***/\n/** <summary>Third.</summary> */", DisplayName = "Detached delimited comment above")]
    [Requirement("RH3201-002")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task EmptyLineNextToADocumentationCommentThatAThreeStarCommentDetachesIsNotReported(string above, string below)
    {
        await VerifyEmptyLineIsNotReported(CreateMembers(above, below));
    }

    /// <summary>
    /// Verifies an empty comment line is not reported above a comment on two lines whose last line holds a second comment, which
    /// alone shares its last line with code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-002")]
    public async Task EmptyLineAboveACommentWhoseLastLineHoldsASecondCommentInFrontOfCodeIsNotReported()
    {
        await VerifyEmptyLineIsNotReported(CreateMembers("// First.", "/* Second,\n   continued. */ /* More,\n   continued. */ int _a;"));
    }

    /// <summary>
    /// Verifies the empty comments of one line that holds nothing but empty comments are not reported between two
    /// comment lines
    /// </summary>
    /// <param name="emptyLines">Lines between the two comment lines</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("//", DisplayName = "Slash comment")]
    [DataRow("//   ", DisplayName = "Slash comment with whitespace")]
    [DataRow("/**/", DisplayName = "Block comment without whitespace")]
    [DataRow("/* */", DisplayName = "Block comment")]
    [DataRow("/* */ /* */", DisplayName = "Two block comments on one line")]
    [DataRow("/* */ //", DisplayName = "Block comment and slash comment on one line")]
    [DataRow("/* */ /**/ /* */ //", DisplayName = "Four empty comments on one line")]
    [Requirement("RH3201-002")]
    public async Task OneLineOfNothingButEmptyCommentsBetweenCommentLinesIsNotReported(string emptyLines)
    {
        await VerifyLinesBetweenCommentLinesAreNotReported(emptyLines);
    }

    /// <summary>
    /// Verifies the empty comments of several lines that hold nothing but empty comments are not reported between two
    /// comment lines
    /// </summary>
    /// <param name="emptyLines">Lines between the two comment lines</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("//\n//", DisplayName = "Two slash lines")]
    [DataRow("/* */\n//", DisplayName = "Block line above slash line")]
    [DataRow("//\n/* */", DisplayName = "Slash line above block line")]
    [DataRow("/* */\n/* */\n/* */", DisplayName = "Three block lines")]
    [Requirement("RH3201-002")]
    public async Task SeveralLinesOfNothingButEmptyCommentsBetweenCommentLinesAreNotReported(string emptyLines)
    {
        await VerifyLinesBetweenCommentLinesAreNotReported(emptyLines);
    }

    /// <summary>
    /// Verifies an empty comment line between two comment lines is not reported, wherever in a file the lines stand
    /// </summary>
    /// <param name="source">Source with a placeholder for the empty comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C\n{\n    void M(int a, int b)\n    {\n        M(1,\n          // First.\n          EMPTY\n          // Second.\n          2);\n    }\n}", DisplayName = "Argument list")]
    [DataRow("class C\n{\n    void M()\n    {\n        M();\n        // First.\n        EMPTY\n        // Second.\n    }\n}", DisplayName = "In front of a closing brace")]
    [DataRow("enum E\n{\n    A,\n    // First.\n    EMPTY\n    // Second.\n    B\n}", DisplayName = "Between enum members")]
    [DataRow("// First.\nEMPTY\n// Second.\nusing System;", DisplayName = "In front of the first using directive")]
    [DataRow("class C\n{\n}\n// First.\nEMPTY\n// Second.", DisplayName = "End of the file")]
    [DataRow("class C\n{\n    int _a;\n\n    /// First.\n    EMPTY\n    /// Second.\n}", DisplayName = "Documentation comments behind the last member")]
    [Requirement("RH3201-002")]
    public async Task EmptyLineBetweenCommentLinesIsNotReportedAnywhereInAFile(string source)
    {
        await VerifyEmptyLineIsNotReported(source);
    }

    /// <summary>
    /// Verifies an empty comment line is reported when a line next to it is blank or holds code
    /// </summary>
    /// <param name="above">Lines above the empty comment</param>
    /// <param name="below">Lines below the empty comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("int _a;", "// Second.", DisplayName = "Code above")]
    [DataRow("// First.", "int _a;", DisplayName = "Code below")]
    [DataRow("", "// Second.", DisplayName = "Blank line above")]
    [DataRow("// First.", "", DisplayName = "Blank line below")]
    [Requirement("RH3201-001")]
    public async Task EmptyLineNextToABlankLineOrCodeIsReported(string above, string below)
    {
        await VerifyEmptyLineIsReported(CreateMembers(above, below));
    }

    /// <summary>
    /// Verifies an empty comment line is reported when a line next to it holds a comment that shares its last line with
    /// code behind it
    /// </summary>
    /// <param name="above">Lines above the empty comment</param>
    /// <param name="below">Lines below the empty comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/* First. */ int _a;", "// Second.", DisplayName = "Comment in front of code above")]
    [DataRow("// First.", "/* Second. */ int _a;", DisplayName = "Comment in front of code below")]
    [DataRow("/* First,\n   continued. */ int _a;", "// Second.", DisplayName = "Comment that shares its last line with code above")]
    [DataRow("// First.", "/* Second,\n   continued. */ int _a;", DisplayName = "Comment that shares its last line with code below")]
    [DataRow("// First.", "/* Second. */ /* More,\n   continued. */ int _a;", DisplayName = "Second comment below shares its last line with code")]
    [DataRow("/* First,\n// continued. */ int _a;", "// Second.", DisplayName = "Last line with two slashes shared with code")]
    [Requirement("RH3201-001")]
    public async Task EmptyLineNextToACommentThatSharesItsLastLineWithCodeIsReported(string above, string below)
    {
        await VerifyEmptyLineIsReported(CreateMembers(above, below));
    }

    /// <summary>
    /// Verifies an empty comment line is reported when a line next to it holds a comment that follows code
    /// </summary>
    /// <param name="above">Lines above the empty comment</param>
    /// <param name="below">Lines below the empty comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("int _a; // First.", "// Second.", DisplayName = "Slash comment behind code above")]
    [DataRow("int _a; /* First. */", "// Second.", DisplayName = "Block comment behind code above")]
    [DataRow("int _a; /* First,\n   continued. */", "// Second.", DisplayName = "Comment on two lines that follows code")]
    [DataRow("int _a; /** First,\n    continued. */", "// Second.", DisplayName = "Delimited documentation comment on two lines that follows code")]
    [DataRow("int _a; /* First,\n   continued. */ /* More,\n   continued. */", "// Second.", DisplayName = "Second comment that follows code")]
    [DataRow("int _a; /* First,\n   continued. */ /* More,\n   continued. */ /* Last,\n   continued. */", "// Second.", DisplayName = "Third comment that follows code")]
    [DataRow("int _a; /* First,\n   continued. */ // More.", "// Second.", DisplayName = "Slash comment behind a comment that follows code")]
    [DataRow("int _a; /* First,\n// continued. */", "// Second.", DisplayName = "Last line with two slashes, comment follows code")]
    [Requirement("RH3201-001")]
    public async Task EmptyLineNextToACommentThatFollowsCodeIsReported(string above, string below)
    {
        await VerifyEmptyLineIsReported(CreateMembers(above, below));
    }

    /// <summary>
    /// Verifies an empty comment line above a comment that documents a declaration is reported, whether or not
    /// documentation comments are parsed
    /// </summary>
    /// <param name="above">Lines above the empty comment</param>
    /// <param name="below">Lines below the empty comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("// First.", "/// <summary>Second.</summary>", DisplayName = "Triple-slash comment below")]
    [DataRow("// First.", "/** <summary>Second.</summary> */", DisplayName = "Delimited comment below")]
    [DataRow("/// <summary>First.</summary>", "/// <summary>Second.</summary>", DisplayName = "Detached comment above, documenting comment below")]
    [DataRow("// First.", "/* More. */ /** <summary>Second.</summary> */", DisplayName = "Ordinary comment in front of the delimited comment below")]
    [DataRow("/*** First. ***/", "/// <summary>Second.</summary>", DisplayName = "Three-star comment above, triple-slash comment below")]
    [DataRow("// First.", "/// <summary>Second.</summary>\n/*** Third. ***/", DisplayName = "Triple-slash comment below, three-star comment behind it")]
    [Requirement("RH3201-001")]
    public async Task EmptyLineAboveACommentThatDocumentsADeclarationIsReported(string above, string below)
    {
        await VerifyEmptyLineIsReported(CreateMembers(above, below));
    }

    /// <summary>
    /// Verifies an empty comment line below a comment that documents a declaration is reported, whether or not
    /// documentation comments are parsed
    /// </summary>
    /// <param name="above">Lines above the empty comment</param>
    /// <param name="below">Lines below the empty comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// <summary>First.</summary>", "// Second.", DisplayName = "Triple-slash comment above, ordinary comment behind it")]
    [DataRow("/** <summary>First.</summary> */", "// Second.", DisplayName = "Delimited comment above, ordinary comment behind it")]
    [DataRow("/** <summary>First,\n// continued.</summary> */", "// Second.", DisplayName = "Last line with two slashes")]
    [DataRow("/** <summary>First.</summary> */ /* More. */", "// Second.", DisplayName = "Ordinary comment behind the delimited comment above")]
    [DataRow("/// <summary>First.</summary>", "// Second.\n/*** Third. ***/", DisplayName = "Triple-slash comment above, three-star comment further down")]
    [DataRow("/** <summary>First.</summary> */", "// Second.\n/*** Third. ***/", DisplayName = "Delimited comment above, three-star comment further down")]
    [DataRow("/// <summary>First.</summary>", "/*** Second. ***/", DisplayName = "Triple-slash comment above, three-star comment below")]
    [Requirement("RH3201-001")]
    public async Task EmptyLineBelowACommentThatDocumentsADeclarationIsReported(string above, string below)
    {
        await VerifyEmptyLineIsReported(CreateMembers(above, below));
    }

    /// <summary>
    /// Verifies an empty comment line next to a preprocessor directive is reported, also when the directive ends in a comment
    /// or encloses disabled text
    /// </summary>
    /// <param name="above">Lines above the empty comment</param>
    /// <param name="below">Lines below the empty comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("#pragma warning disable CS0169", "// Second.", DisplayName = "Pragma above")]
    [DataRow("// First.", "#pragma warning disable CS0169", DisplayName = "Pragma below")]
    [DataRow("#pragma warning disable CS0169 // First.", "// Second.", DisplayName = "Pragma with a comment above")]
    [DataRow("// First.", "#pragma warning disable CS0169 // Second.", DisplayName = "Pragma with a comment below")]
    [DataRow("#region First\n#endregion // First", "// Second.", DisplayName = "End of a region above")]
    [DataRow("// First.", "#region Second\n#endregion // Second", DisplayName = "Region below")]
    [DataRow("#if NEVER\n// First.\n#endif // NEVER", "// Second.", DisplayName = "End of a conditional group with disabled text above")]
    [DataRow("// First.", "#if NEVER\n// Second.\n#endif", DisplayName = "Conditional group with disabled text below")]
    [Requirement("RH3201-001")]
    public async Task EmptyLineNextToADirectiveIsReported(string above, string below)
    {
        await VerifyEmptyLineIsReported(CreateMembers(above, below));
    }

    /// <summary>
    /// Verifies the empty comment between two comment lines is not reported below a line with a directive behind other
    /// content, also behind an empty comment on two lines. A directive behind other code on its line is an error, and
    /// the compiler takes it, its line break included, as skipped text
    /// </summary>
    /// <param name="above">Lines above the comment block</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("M(); #endregion", DisplayName = "End of a region behind a statement")]
    [DataRow("{\n} #endregion", DisplayName = "End of a region behind a closing brace")]
    [DataRow("M(); #region a", DisplayName = "Region behind a statement")]
    [DataRow("M(); #if true", DisplayName = "If directive behind a statement")]
    [DataRow("M(); #pragma warning disable CS0169", DisplayName = "Pragma behind a statement")]
    [DataRow("/* a */ #region a", DisplayName = "Region behind a comment")]
    [DataRow("M(); #", DisplayName = "Number sign behind a statement")]
    [DataRow("M(); #region a\n", DisplayName = "Region behind a statement, blank line below")]
    [Requirement("RH3201-002")]
    public async Task EmptyLineOfACommentBlockBelowADirectiveBehindOtherContentIsNotReported(string above)
    {
        await VerifyEmptyLineOfACommentBlockIsNotReportedBelow(above);
    }

    /// <summary>
    /// Verifies the empty comment between two comment lines is not reported below a line that ends with a skipped token
    /// or a documentation comment, or that is a directive, also behind an empty comment on two lines
    /// </summary>
    /// <param name="above">Lines above the comment block</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("M(); )", DisplayName = "Skipped token behind a statement")]
    [DataRow("M(); /// Text.", DisplayName = "Triple-slash comment behind a statement")]
    [DataRow("#pragma warning disable CS0169", DisplayName = "Pragma at the start of its line")]
    [DataRow("#if NEVER\nM();\n#endif", DisplayName = "Conditional group with disabled text")]
    [Requirement("RH3201-002")]
    public async Task EmptyLineOfACommentBlockBelowALineOfAnotherKindIsNotReported(string above)
    {
        await VerifyEmptyLineOfACommentBlockIsNotReportedBelow(above);
    }

    /// <summary>
    /// Verifies an empty comment line is reported next to a line that holds skipped text, and below a comment that follows
    /// skipped text or code on its line
    /// </summary>
    /// <param name="above">Lines above the empty comment</param>
    /// <param name="below">Lines below the empty comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("M(); #region a", "// Second.", DisplayName = "Region behind a statement above")]
    [DataRow("/* a */ #region a", "// Second.", DisplayName = "Region behind a comment above")]
    [DataRow("// First.", "/* Second. */ #region a", DisplayName = "Region behind a comment below")]
    [DataRow("M(); #if true // First.", "// Second.", DisplayName = "Comment behind an if directive behind a statement")]
    [DataRow("M(); ) // First.", "// Second.", DisplayName = "Comment behind a skipped token")]
    [DataRow("M(); ) /* First,\n   continued. */", "// Second.", DisplayName = "Comment on two lines behind a skipped token")]
    [DataRow("M(); #region a\nM(); // First.", "// Second.", DisplayName = "Comment behind code below a region behind a statement")]
    [DataRow("M(); #region a\nM(); /* First,\n   continued. */", "// Second.", DisplayName = "Comment on two lines behind code below a region behind a statement")]
    [Requirement("RH3201-001")]
    public async Task EmptyLineNextToSkippedTextIsReported(string above, string below)
    {
        var source = CreateStatements(above, below);

        await VerifyDiagnostics(source.Replace(EmptyCommentPlaceholder, "{|RH3201://|}"), CompilerDiagnostics.None);
        await VerifyDiagnostics(source.Replace(EmptyCommentPlaceholder, "{|RH3201:/* */|}"), CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies an empty comment line below the last line of a string literal that starts with <c>//</c> is reported
    /// </summary>
    /// <param name="above">Lines above the empty comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("var x = @\"\n// text\";", DisplayName = "Verbatim string")]
    [DataRow("var x = $@\"\n// text\";", DisplayName = "Interpolated verbatim string")]
    [DataRow("var x = @\"\n// text\"; // First.", DisplayName = "Comment behind a verbatim string")]
    [Requirement("RH3201-001")]
    public async Task EmptyLineBelowAStringLineThatStartsWithSlashesIsReported(string above)
    {
        await VerifyEmptyLineIsReported(CreateStatements(above, "// Second."));
    }

    /// <summary>
    /// Verifies an empty comment line at the edge of a file or of a pair of braces is reported
    /// </summary>
    /// <param name="source">Source with a placeholder for the empty comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("EMPTY\n// Second.\nclass C\n{\n}", DisplayName = "First line of the file")]
    [DataRow("class C\n{\n}\n// First.\nEMPTY", DisplayName = "Last line of the file")]
    [DataRow("class C\n{\n}\n// First.\nEMPTY\n", DisplayName = "Last line of the file with a line break")]
    [DataRow("class C\n{\n    EMPTY\n    // Second.\n    int _a;\n}", DisplayName = "Behind an opening brace")]
    [DataRow("class C\n{\n    int _a;\n    // First.\n    EMPTY\n}", DisplayName = "In front of a closing brace")]
    [Requirement("RH3201-001")]
    public async Task EmptyLineAtAnEdgeIsReported(string source)
    {
        await VerifyEmptyLineIsReported(source);
    }

    /// <summary>
    /// Verifies an empty comment between two comment lines is reported when its line holds code or a directive
    /// </summary>
    /// <param name="lines">Lines between the two comment lines, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("int _a; {|RH3201://|}", DisplayName = "Slash comment behind code")]
    [DataRow("int _a; {|RH3201:/* */|}", DisplayName = "Block comment behind code")]
    [DataRow("{|RH3201:/* */|} int _a;", DisplayName = "Block comment in front of code")]
    [DataRow("#pragma warning disable CS0169 {|RH3201://|}", DisplayName = "Slash comment behind a pragma")]
    [DataRow("#if true {|RH3201://|}\n// Second.\n#endif", DisplayName = "Slash comment behind an if directive")]
    [DataRow("#if true\n// Second.\n#endif {|RH3201://|}", DisplayName = "Slash comment behind an endif directive")]
    [Requirement("RH3201-001")]
    public async Task EmptyCommentNextToCodeOrADirectiveIsReportedBetweenCommentLines(string lines)
    {
        await VerifyDiagnostics(CreateMembers("// First.", "// Second.").Replace(EmptyCommentPlaceholder, lines));
    }

    /// <summary>
    /// Verifies an empty comment between two comment lines is reported when its line holds a comment with text or a
    /// documentation comment
    /// </summary>
    /// <param name="lines">Lines between the two comment lines, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/* a */ {|RH3201://|}", DisplayName = "Slash comment behind a comment with text")]
    [DataRow("/* a */ {|RH3201:/* */|}", DisplayName = "Block comment behind a comment with text")]
    [DataRow("{|RH3201:/* */|} /* a */", DisplayName = "Block comment in front of a block comment with text")]
    [DataRow("{|RH3201:/* */|} // Text.", DisplayName = "Block comment in front of a slash comment with text")]
    [DataRow("/* a,\n   continued. */ {|RH3201://|}", DisplayName = "Slash comment behind the last line of a comment with text")]
    [DataRow("{|RH3201:/* */|} /* a,\n   continued. */", DisplayName = "Block comment in front of a comment with text on two lines")]
    [DataRow("{|RH3201:/* */|} /** */", DisplayName = "Block comment in front of an empty delimited documentation comment")]
    [DataRow("/** */ {|RH3201://|}", DisplayName = "Slash comment behind an empty delimited documentation comment")]
    [DataRow("{|RH3201:/* */|} /// Text.", DisplayName = "Block comment in front of a triple-slash comment")]
    [Requirement("RH3201-001")]
    public async Task EmptyCommentNextToAnotherCommentIsReportedBetweenCommentLines(string lines)
    {
        await VerifyDiagnostics(CreateMembers("// First.", "// Second.").Replace(EmptyCommentPlaceholder, lines));
    }

    /// <summary>
    /// Verifies an empty comment between two comment lines is reported when it spans several lines, or when an empty
    /// comment that spans several lines starts behind it on its line
    /// </summary>
    /// <param name="lines">Lines between the two comment lines, with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("{|RH3201:/*\n*/|}", DisplayName = "Empty comment on two lines")]
    [DataRow("{|RH3201:/* */|} {|RH3201:/*\n*/|}", DisplayName = "Block comment in front of an empty comment on two lines")]
    [Requirement("RH3201-001")]
    public async Task EmptyCommentOnSeveralLinesIsReportedBetweenCommentLines(string lines)
    {
        await VerifyDiagnostics(CreateMembers("// First.", "// Second.").Replace(EmptyCommentPlaceholder, lines));
    }

    /// <summary>
    /// Verifies that between two comment lines the empty comments behind the last empty comment that spans several
    /// lines are not reported, and that the single fixes and Fix All both leave them as the paragraph break, under LF
    /// and CRLF
    /// </summary>
    /// <param name="lines">Lines between the two comment lines, with markup</param>
    /// <param name="fixedLines">The lines once nothing is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("{|RH3201:/*\n*/|} /* */", "/* */", DisplayName = "Block comment")]
    [DataRow("{|RH3201:/*\n*/|} //", "//", DisplayName = "Slash comment")]
    [DataRow("{|RH3201:/*\n*/|} /* */ /* */", "/* */ /* */", DisplayName = "Two block comments")]
    [DataRow("{|RH3201:/*\n*/|} /* */ //", "/* */ //", DisplayName = "Block comment and slash comment")]
    [DataRow("{|RH3201:/*\n*/|}/**/", "/**/", DisplayName = "Block comment that touches the comment on two lines")]
    [DataRow("{|RH3201:/*\n\n*/|} /* */", "/* */", DisplayName = "Block comment behind an empty comment on three lines")]
    [DataRow("{|RH3201:/*\n*/|} {|RH3201:/*\n*/|} /* */", "/* */", DisplayName = "Block comment behind two comments on two lines")]
    [DataRow("{|RH3201:/* */|} {|RH3201:/*\n*/|} /* */", "/* */", DisplayName = "Block comments in front of and behind the comment on two lines")]
    [DataRow("{|RH3201:/*\n*/|} {|RH3201:/* */|} {|RH3201:/*\n*/|} /* */", "/* */", DisplayName = "Block comment between and behind two comments on two lines")]
    [Requirement("RH3201-002")]
    [Requirement("SHARED-FIX-002")]
    public async Task EmptyCommentsBehindAnEmptyCommentOnSeveralLinesAreLeftAsTheParagraphBreak(string lines, string fixedLines)
    {
        await VerifySingleFixesAndFixAll(CreateBlock($"// First.\n{lines}\n// Second."),
                                         CreateBlock($"// First.\n{fixedLines}\n// Second."));
    }

    /// <summary>
    /// Verifies that next to further lines of empty comments the empty comments behind the last empty comment that
    /// spans several lines are not reported, and that the single fixes and Fix All both leave them with the further
    /// empty lines as the paragraph break, under LF and CRLF
    /// </summary>
    /// <param name="lines">Lines between the two comment lines, with markup</param>
    /// <param name="fixedLines">The lines once nothing is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("{|RH3201:/*\n*/|} /* */\n//", "/* */\n//", DisplayName = "Empty line below")]
    [DataRow("//\n{|RH3201:/*\n*/|} /* */", "//\n/* */", DisplayName = "Empty line above")]
    [DataRow("{|RH3201:/*\n*/|} /* */\n{|RH3201:/*\n*/|} //", "/* */\n//", DisplayName = "Two comments on two lines, each on lines of its own")]
    [Requirement("RH3201-002")]
    [Requirement("SHARED-FIX-002")]
    public async Task EmptyCommentsBehindAnEmptyCommentOnSeveralLinesAreLeftNextToFurtherEmptyLines(string lines, string fixedLines)
    {
        await VerifySingleFixesAndFixAll(CreateBlock($"// First.\n{lines}\n// Second."),
                                         CreateBlock($"// First.\n{fixedLines}\n// Second."));
    }

    /// <summary>
    /// Verifies that behind an empty comment on two lines an empty comment is not reported next to each kind of comment line
    /// </summary>
    /// <param name="above">Lines above</param>
    /// <param name="below">Lines below</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/* First,\n   continued. */", "/* Second,\n   continued. */", DisplayName = "Comments on two lines")]
    [DataRow("/// First.", "/** Second. */", DisplayName = "Documentation comments that document nothing")]
    [DataRow("/* First. */\n//", "/* Second. */", DisplayName = "Empty comment above, block comment below")]
    [Requirement("RH3201-002")]
    public async Task EmptyCommentBehindAnEmptyCommentOnTwoLinesIsNotReportedNextToACommentLine(string above, string below)
    {
        await VerifyDiagnostics(CreateStatements(above, below).Replace(EmptyCommentPlaceholder, "{|RH3201:/*\n*/|} /* */"));
        await VerifyDiagnostics(CreateStatements(above, below).Replace(EmptyCommentPlaceholder, "{|RH3201:/*\n*/|} //"));
    }

    /// <summary>
    /// Verifies that the empty comments on the lines of an empty comment that spans several lines are all reported when
    /// these lines hold another comment, and that the single fixes and Fix All both remove them, under LF and CRLF
    /// </summary>
    /// <param name="block">Lines of the block, with markup</param>
    /// <param name="fixedBlock">The lines once nothing is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("// First.\n/* a */ {|RH3201:/*\n*/|} {|RH3201:/* */|}\n// Second.", "// First.\n/* a */\n// Second.", DisplayName = "Text in front")]
    [DataRow("// First.\n/* a */ {|RH3201:/*\n*/|} {|RH3201:/*\n*/|} {|RH3201:/* */|}\n// Second.", "// First.\n/* a */\n// Second.", DisplayName = "Text in front of two comments on two lines")]
    [DataRow("// First.\n/* a,\n   continued. */ {|RH3201:/*\n*/|} {|RH3201:/* */|}\n// Second.", "// First.\n/* a,\n   continued. */\n// Second.", DisplayName = "Text on two lines in front")]
    [DataRow("// First.\n{|RH3201:/*\n*/|} /* a */ {|RH3201:/* */|}\n// Second.", "// First.\n/* a */\n// Second.", DisplayName = "Text between")]
    [DataRow("// First.\n{|RH3201:/*\n*/|} /* a */ {|RH3201:/*\n*/|} {|RH3201:/* */|}\n// Second.", "// First.\n/* a */\n// Second.", DisplayName = "Text between two comments on two lines")]
    [DataRow("// First.\n{|RH3201:/*\n*/|} {|RH3201:/* */|} // Text.\n// Second.", "// First.\n// Text.\n// Second.", DisplayName = "Text behind")]
    [DataRow("// First.\n{|RH3201:/*\n*/|} {|RH3201:/* */|} /* a,\n   continued. */\n// Second.", "// First.\n/* a,\n   continued. */\n// Second.", DisplayName = "Text on two lines behind")]
    [DataRow("// First.\n{|RH3201:/*\n*/|} {|RH3201:/* */|} /** */\n// Second.", "// First.\n/** */\n// Second.", DisplayName = "Empty delimited documentation comment behind")]
    [Requirement("RH3201-001")]
    [Requirement("SHARED-FIX-002")]
    public async Task EmptyCommentsNextToAnotherCommentOnTheLinesOfAnEmptyCommentOnTwoLinesAreRemoved(string block, string fixedBlock)
    {
        await VerifySingleFixesAndFixAll(CreateBlock(block), CreateBlock(fixedBlock));
    }

    /// <summary>
    /// Verifies that the empty comments on the lines of an empty comment that spans several lines are all reported when
    /// these lines hold code, and that the single fixes and Fix All both remove them, under LF and CRLF
    /// </summary>
    /// <param name="block">Lines of the block, with markup</param>
    /// <param name="fixedBlock">The lines once nothing is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("// First.\nint _a; {|RH3201:/*\n*/|} {|RH3201://|}\n// Second.", "// First.\nint _a;\n// Second.", DisplayName = "Code in front")]
    [DataRow("// First.\nint _a; {|RH3201:/*\n*/|} {|RH3201:/*\n*/|} {|RH3201:/* */|}\n// Second.", "// First.\nint _a;\n// Second.", DisplayName = "Code in front of two comments on two lines")]
    [DataRow("// First.\n{|RH3201:/*\n*/|} {|RH3201:/* */|} int _a;\n// Second.", "// First.\nint _a;\n// Second.", DisplayName = "Code behind")]
    [Requirement("RH3201-001")]
    [Requirement("SHARED-FIX-002")]
    public async Task EmptyCommentsNextToCodeOnTheLinesOfAnEmptyCommentOnTwoLinesAreRemoved(string block, string fixedBlock)
    {
        await VerifySingleFixesAndFixAll(CreateBlock(block), CreateBlock(fixedBlock));
    }

    /// <summary>
    /// Verifies that the empty comments on the lines of an empty comment that spans several lines are all reported when
    /// none stands behind the last such comment, and that the single fixes and Fix All both remove them, under LF and
    /// CRLF
    /// </summary>
    /// <param name="block">Lines of the block, with markup</param>
    /// <param name="fixedBlock">The lines once nothing is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("// First.\n{|RH3201:/* */|} {|RH3201:/*\n*/|}\n// Second.", "// First.\n// Second.", DisplayName = "Block comment in front only")]
    [DataRow("// First.\n{|RH3201:/*\n*/|} {|RH3201:/* */|} {|RH3201:/*\n*/|}\n// Second.", "// First.\n// Second.", DisplayName = "Block comment between two comments on two lines")]
    [Requirement("RH3201-001")]
    [Requirement("SHARED-FIX-002")]
    public async Task EmptyCommentsOnlyInFrontOfTheLastEmptyCommentOnTwoLinesAreRemoved(string block, string fixedBlock)
    {
        await VerifySingleFixesAndFixAll(CreateBlock(block), CreateBlock(fixedBlock));
    }

    /// <summary>
    /// Verifies that the empty comments on the lines of an empty comment that spans several lines are all reported when
    /// a line next to them is blank, and that the single fixes and Fix All both remove them, under LF and CRLF
    /// </summary>
    /// <param name="block">Lines of the block, with markup</param>
    /// <param name="fixedBlock">The lines once nothing is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("// First.\n\n{|RH3201:/*\n*/|} {|RH3201:/* */|}\n// Second.", "// First.\n\n// Second.", DisplayName = "Blank line above")]
    [DataRow("// First.\n\n{|RH3201:/*\n*/|} {|RH3201:/*\n*/|} {|RH3201:/* */|}\n// Second.", "// First.\n\n// Second.", DisplayName = "Blank line above two comments on two lines")]
    [DataRow("// First.\n\n{|RH3201:/* */|} {|RH3201:/*\n*/|} {|RH3201:/* */|}\n// Second.", "// First.\n\n// Second.", DisplayName = "Blank line above, block comments in front and behind")]
    [DataRow("// First.\n{|RH3201:/*\n*/|} {|RH3201:/* */|}\n\n// Second.", "// First.\n\n// Second.", DisplayName = "Blank line below")]
    [Requirement("RH3201-001")]
    [Requirement("SHARED-FIX-002")]
    public async Task EmptyCommentsOnTheLinesOfAnEmptyCommentOnTwoLinesNextToABlankLineAreRemoved(string block, string fixedBlock)
    {
        await VerifySingleFixesAndFixAll(CreateBlock(block), CreateBlock(fixedBlock));
    }

    /// <summary>
    /// Verifies that the empty comments on the lines of an empty comment that spans several lines are all reported when
    /// a line next to them holds code, documentation, or a directive, and that the single fixes and Fix All both remove
    /// them, under LF and CRLF
    /// </summary>
    /// <param name="block">Lines of the block, with markup</param>
    /// <param name="fixedBlock">The lines once nothing is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("int _a;\n{|RH3201:/*\n*/|} {|RH3201:/* */|}\n// Second.", "int _a;\n// Second.", DisplayName = "Code above")]
    [DataRow("// First.\n{|RH3201:/*\n*/|} {|RH3201://|}\nint _a;", "// First.\nint _a;", DisplayName = "Code below")]
    [DataRow("int _a; // First.\n{|RH3201:/*\n*/|} {|RH3201:/* */|}\n// Second.", "int _a; // First.\n// Second.", DisplayName = "Comment behind code above")]
    [DataRow("// First.\n{|RH3201:/*\n*/|} {|RH3201:/* */|}\n/* Second. */ int _a;", "// First.\n/* Second. */ int _a;", DisplayName = "Comment in front of code below")]
    [DataRow("// First.\n{|RH3201:/*\n*/|} {|RH3201:/* */|}\n/// <summary>Second.</summary>", "// First.\n/// <summary>Second.</summary>", DisplayName = "Documentation of a declaration below")]
    [DataRow("#pragma warning disable CS0169\n{|RH3201:/*\n*/|} {|RH3201:/* */|}\n// Second.", "#pragma warning disable CS0169\n// Second.", DisplayName = "Pragma above")]
    [DataRow("// First.\n{|RH3201:/*\n*/|} {|RH3201:/* */|}\n#pragma warning disable CS0169", "// First.\n#pragma warning disable CS0169", DisplayName = "Pragma below")]
    [Requirement("RH3201-001")]
    [Requirement("SHARED-FIX-002")]
    public async Task EmptyCommentsOnTheLinesOfAnEmptyCommentOnTwoLinesNextToALineOfAnotherKindAreRemoved(string block, string fixedBlock)
    {
        await VerifySingleFixesAndFixAll(CreateBlock(block), CreateBlock(fixedBlock));
    }

    /// <summary>
    /// Verifies that an empty comment behind an empty comment on two lines is reported when no line stands above or below them
    /// </summary>
    /// <param name="source">Source with markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("{|RH3201:/*\n*/|} {|RH3201:/* */|}\n// Second.\nclass C\n{\n}", DisplayName = "First lines of the file")]
    [DataRow("class C\n{\n}\n// First.\n{|RH3201:/*\n*/|} {|RH3201:/* */|}", DisplayName = "Last lines of the file")]
    [DataRow("class C\n{\n}\n// First.\n{|RH3201:/*\n*/|} {|RH3201:/* */|}\n", DisplayName = "Last lines of the file with a line break")]
    [Requirement("RH3201-001")]
    public async Task EmptyCommentBehindAnEmptyCommentOnTwoLinesIsReportedAtAnEdgeOfTheFile(string source)
    {
        await VerifyDiagnostics(source);
    }

    /// <summary>
    /// Verifies that several blocks with empty comments behind empty comments that span several lines keep their paragraph
    /// breaks, one fix at a time and with one Fix All application, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-002")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixesOfSeveralBlocksLeaveTheEmptyCommentsBehindEmptyCommentsOnTwoLines()
    {
        const string testCode = """
                                class C
                                {
                                    // First.
                                    {|RH3201:/*
                                    */|} /* */
                                    // Second.
                                    int _a;

                                    // First.
                                    {|RH3201:/*
                                    */|} //
                                    // Second.
                                    int _b;

                                    // First.
                                    {|RH3201:/*
                                    */|} /* */ //
                                    // Second.
                                    int _c;

                                    // First.
                                    {|RH3201:/*
                                    */|} {|RH3201:/*
                                    */|} /* */
                                    // Second.
                                    int _d;

                                    // First.
                                    {|RH3201:/* */|} {|RH3201:/*
                                    */|} /* */
                                    // Second.
                                    int _e;
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     // First.
                                     /* */
                                     // Second.
                                     int _a;

                                     // First.
                                     //
                                     // Second.
                                     int _b;

                                     // First.
                                     /* */ //
                                     // Second.
                                     int _c;

                                     // First.
                                     /* */
                                     // Second.
                                     int _d;

                                     // First.
                                     /* */
                                     // Second.
                                     int _e;
                                 }
                                 """;

        await VerifySingleFixesAndFixAll(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix removes an empty <c>//</c> behind code, behind a comment, and behind a directive between two comment
    /// lines and keeps the rest of the line, one at a time and with Fix All, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-005")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixRemovesASlashCommentThatSharesItsLineBetweenCommentLines()
    {
        const string testCode = """
                                class C
                                {
                                    // First.
                                    int _a; {|RH3201://|}
                                    // Second.
                                    int _b;

                                    // Third.
                                    /* a */ {|RH3201://|}
                                    // Fourth.
                                    int _c;

                                    // Fifth.
                                #pragma warning disable CS0169 {|RH3201://|}
                                    // Sixth.
                                    int _d;
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     // First.
                                     int _a;
                                     // Second.
                                     int _b;

                                     // Third.
                                     /* a */
                                     // Fourth.
                                     int _c;

                                     // Fifth.
                                 #pragma warning disable CS0169
                                     // Sixth.
                                     int _d;
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, "\n");
        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies the fix removes the line of an empty comment below a comment whose last line starts with <c>//</c>, where that
    /// comment shares its last line with code, follows code, or documents a declaration, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-005")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixRemovesTheEmptyLineBelowACommentWhoseLastLineStartsWithSlashes()
    {
        const string testCode = """
                                class C
                                {
                                    /* First,
                                    // continued. */ int _a;
                                    {|RH3201://|}
                                    // Second.
                                    int _b;

                                    int _c; /* First,
                                    // continued. */
                                    {|RH3201://|}
                                    // Second.
                                    int _d;

                                    /** <summary>First,
                                    // continued.</summary> */
                                    {|RH3201://|}
                                    // Second.
                                    int _e;
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     /* First,
                                     // continued. */ int _a;
                                     // Second.
                                     int _b;

                                     int _c; /* First,
                                     // continued. */
                                     // Second.
                                     int _d;

                                     /** <summary>First,
                                     // continued.</summary> */
                                     // Second.
                                     int _e;
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, "\n");
        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies the fix removes the line of an empty comment below a string whose last line starts with <c>//</c>, under LF
    /// and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-005")]
    public async Task FixRemovesTheEmptyLineBelowAStringLineThatStartsWithSlashes()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        var x = @"
                                // text";
                                        {|RH3201://|}
                                        // Second.
                                        M();
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                         var x = @"
                                 // text";
                                         // Second.
                                         M();
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");
        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies that of several empty <c>/* */</c> lines at the edge of a comment block only those without a comment line on both
    /// sides are reported, and that a second application removes the line left over, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    [Requirement("RH3201-002")]
    [Requirement("RH3201-005")]
    public async Task SeveralEmptyBlockLinesAtTheEdgeOfACommentBlockAreRemovedInTwoApplications()
    {
        const string testCode = """
                                class C
                                {
                                    {|RH3201:/* */|}
                                    /* */
                                    {|RH3201:/* */|}
                                    int _a;

                                    // First.
                                    /* */
                                    {|RH3201:/* */|}
                                    int _b;
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     // First.
                                     int _b;
                                 }
                                 """;

        await VerifyFixUntilNothingIsReported(testCode, fixedCode, 5);
    }

    /// <summary>
    /// Verifies that of several empty <c>//</c> lines at the edge of a comment block only those without a comment line on both
    /// sides are reported, and that a second application removes the line left over, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    [Requirement("RH3201-002")]
    [Requirement("RH3201-005")]
    public async Task SeveralEmptySlashLinesAtTheEdgeOfACommentBlockAreRemovedInTwoApplications()
    {
        const string testCode = """
                                class C
                                {
                                    {|RH3201://|}
                                    //
                                    {|RH3201://|}
                                    int _a;

                                    // First.
                                    //
                                    {|RH3201://|}
                                    int _b;
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int _a;

                                     // First.
                                     int _b;
                                 }
                                 """;

        await VerifyFixUntilNothingIsReported(testCode, fixedCode, 5);
    }

    /// <summary>
    /// Verifies that next to an empty comment on two lines only that comment is reported, and that a second application removes
    /// the empty line that then stands behind the opening brace and keeps the one between two comment lines, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    [Requirement("RH3201-002")]
    public async Task EmptyLineNextToAnEmptyCommentOnTwoLinesIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    {|RH3201:/*
                                    */|}
                                    //
                                    // Second.
                                    int _a;

                                    // First.
                                    {|RH3201:/*
                                    */|}
                                    //
                                    // Second.
                                    int _b;
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     // Second.
                                     int _a;

                                     // First.
                                     //
                                     // Second.
                                     int _b;
                                 }
                                 """;

        await VerifyFixUntilNothingIsReported(testCode, fixedCode, 3);
    }

    /// <summary>
    /// Verifies that an empty <c>///</c> or <c>/** */</c> comment that documents nothing is a paragraph break between two comment lines of
    /// any kind
    /// </summary>
    /// <param name="emptyLine">The empty line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("///", DisplayName = "Triple-slash comment")]
    [DataRow("///  ", DisplayName = "Triple-slash comment with whitespace")]
    [DataRow("/** */", DisplayName = "Delimited documentation comment")]
    [DataRow("/** */ /* */", DisplayName = "Delimited documentation comment and block comment")]
    [DataRow("/** */ //", DisplayName = "Delimited documentation comment and slash comment")]
    [DataRow("/* */ ///", DisplayName = "Block comment and triple-slash comment")]
    [DataRow("///\n///", DisplayName = "Two triple-slash lines")]
    [DataRow("///\n//\n/** */", DisplayName = "Three empty lines of different kinds")]
    [Requirement("RH3201-002")]
    public async Task EmptyDocumentationCommentThatDocumentsNothingIsAParagraphBreak(string emptyLine)
    {
        foreach (var neighbour in new[] { "// text", "/// text", "/* text */", "/** text */" })
        {
            await VerifyDiagnostics(CreateStatements(neighbour, "/// Other.").Replace(EmptyCommentPlaceholder, emptyLine));
            await VerifyDiagnostics(CreateStatements("// Other.", neighbour).Replace(EmptyCommentPlaceholder, emptyLine));
        }
    }

    /// <summary>
    /// Verifies that the single fixes and Fix All leave an empty line of <c>///</c> and <c>/** */</c> comments as the paragraph break
    /// behind an empty comment that spans several lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    [Requirement("RH3201-002")]
    [Requirement("SHARED-FIX-002")]
    public async Task EmptyDocumentationCommentBehindOneOnSeveralLinesIsLeftAsTheParagraphBreak()
    {
        var testCode = CreateStatements("// First.", "// Second.").Replace(EmptyCommentPlaceholder, "{|RH3201:/**\n*/|} /** */");
        var fixedCode = CreateStatements("// First.", "// Second.").Replace(EmptyCommentPlaceholder, "/** */");

        await VerifySingleFixesAndFixAll(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty comment line behind a documentation comment is reported and removed when a comment that starts with
    /// <c>/***</c> stands further down, and an empty comment line between two remarks in the same class stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3201-001")]
    [Requirement("RH3201-002")]
    [Requirement("RH3201-005")]
    public async Task FixRemovesTheEmptyLineBehindADocumentationCommentAboveAThreeStarComment()
    {
        const string testCode = """
                                class C
                                {
                                    // First.
                                    //
                                    /*** Second. ***/
                                    int _a;

                                    /*** First. ***/
                                    //
                                    // Second.
                                    int _b;

                                    // First.
                                    {|RH3201://|}
                                    /** <summary>Second.</summary> */
                                    int _c;

                                    /// <summary>First.</summary>
                                    {|RH3201://|}
                                    // Second.
                                    /*** Third. ***/
                                    int _d;
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     // First.
                                     //
                                     /*** Second. ***/
                                     int _a;

                                     /*** First. ***/
                                     //
                                     // Second.
                                     int _b;

                                     // First.
                                     /** <summary>Second.</summary> */
                                     int _c;

                                     /// <summary>First.</summary>
                                     // Second.
                                     /*** Third. ***/
                                     int _d;
                                 }
                                 """;

        await VerifySingleFixesAndFixAll(testCode, fixedCode);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates a class with an empty comment between the given lines in front of a field
    /// </summary>
    /// <param name="above">Lines above the empty comment</param>
    /// <param name="below">Lines below the empty comment</param>
    /// <returns>The source with a placeholder for the empty comment</returns>
    private static string CreateMembers(string above, string below)
    {
        return $"class C\n{{\n{above}\n{EmptyCommentPlaceholder}\n{below}\nint _z;\n}}";
    }

    /// <summary>
    /// Creates a class with the given lines in front of a field
    /// </summary>
    /// <param name="block">Lines</param>
    /// <returns>The source</returns>
    private static string CreateBlock(string block)
    {
        return $"class C\n{{\n{block}\nint _z;\n}}";
    }

    /// <summary>
    /// Creates a method with an empty comment between the given lines in front of a statement
    /// </summary>
    /// <param name="above">Lines above the empty comment</param>
    /// <param name="below">Lines below the empty comment</param>
    /// <returns>The source with a placeholder for the empty comment</returns>
    private static string CreateStatements(string above, string below)
    {
        return $"class C\n{{\nvoid M()\n{{\n{above}\n{EmptyCommentPlaceholder}\n{below}\nM();\n}}\n}}";
    }

    /// <summary>
    /// Verifies neither an empty <c>//</c> nor an empty <c>/* */</c> in the place of the placeholder is reported
    /// </summary>
    /// <param name="source">Source with a placeholder for the empty comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyEmptyLineIsNotReported(string source)
    {
        await VerifyDiagnostics(source.Replace(EmptyCommentPlaceholder, "//"));
        await VerifyDiagnostics(source.Replace(EmptyCommentPlaceholder, "/* */"));
    }

    /// <summary>
    /// Verifies an empty <c>//</c> and an empty <c>/* */</c> in the place of the placeholder are reported, and nothing else
    /// </summary>
    /// <param name="source">Source with a placeholder for the empty comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyEmptyLineIsReported(string source)
    {
        await VerifyDiagnostics(source.Replace(EmptyCommentPlaceholder, "{|RH3201://|}"));
        await VerifyDiagnostics(source.Replace(EmptyCommentPlaceholder, "{|RH3201:/* */|}"));
    }

    /// <summary>
    /// Verifies exactly the diagnostics marked in the source are reported, under LF and CRLF, with documentation comments
    /// parsed and not parsed
    /// </summary>
    /// <param name="source">Source with markup</param>
    /// <param name="compilerDiagnostics">Compiler diagnostics that fail the test; none for a source that does not compile</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyDiagnostics(string source, CompilerDiagnostics compilerDiagnostics = CompilerDiagnostics.Errors)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var sourceWithEndOfLine = ConvertEndOfLine(source, endOfLine);

            await Verify(sourceWithEndOfLine,
                         test =>
                         {
                             test.CompilerDiagnostics = compilerDiagnostics;
                             test.SolutionTransforms.Add(ApplyDocumentationModeParseToTestProject);
                         });
            await Verify(sourceWithEndOfLine,
                         test =>
                         {
                             test.CompilerDiagnostics = compilerDiagnostics;
                             test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject);
                         });
        }
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source as <see cref="VerifyDiagnostics"/> does, and that the single fixes applied
    /// one after another and one Fix All application give the same result, under LF and CRLF
    /// </summary>
    /// <param name="testCode">Source with markup</param>
    /// <param name="fixedCode">Expected result, on which nothing is reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifySingleFixesAndFixAll(string testCode, string fixedCode)
    {
        await VerifyDiagnostics(testCode);

        var isSingleDiagnostic = testCode.IndexOf("{|", StringComparison.Ordinal) == testCode.LastIndexOf("{|", StringComparison.Ordinal);

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            if (isSingleDiagnostic)
            {
                await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
            }
            else
            {
                await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
            }
        }
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source and the result of applying the fix until nothing is reported, one
    /// diagnostic at a time and with two Fix All applications, under LF and CRLF
    /// </summary>
    /// <param name="testCode">Source with markup</param>
    /// <param name="fixedCode">Expected result, on which nothing is reported</param>
    /// <param name="fixCount">Number of single fixes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixUntilNothingIsReported(string testCode, string fixedCode, int fixCount)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine(testCode, endOfLine),
                         ConvertEndOfLine(fixedCode, endOfLine),
                         test =>
                         {
                             test.NumberOfIncrementalIterations = fixCount;
                             test.NumberOfFixAllIterations = 2;
                         });
        }
    }

    /// <summary>
    /// Verifies the lines between two comment lines are not reported, between slash comments and between block comments
    /// </summary>
    /// <param name="emptyLines">Lines between the two comment lines</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyLinesBetweenCommentLinesAreNotReported(string emptyLines)
    {
        await VerifyDiagnostics(CreateMembers("// First.", "// Second.").Replace(EmptyCommentPlaceholder, emptyLines));
        await VerifyDiagnostics(CreateMembers("/* First. */", "/* Second. */").Replace(EmptyCommentPlaceholder, emptyLines));
    }

    /// <summary>
    /// Verifies the empty comment between two comment lines is not reported below the given lines, also behind an empty
    /// comment on two lines
    /// </summary>
    /// <param name="above">Lines above the comment block</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyEmptyLineOfACommentBlockIsNotReportedBelow(string above)
    {
        foreach (var firstComment in new[] { "// First.", "/* First,\n   continued. */" })
        {
            var source = CreateStatements($"{above}\n{firstComment}", "// Second.");

            foreach (var lines in new[] { "//", "/* */", "{|RH3201:/*\n*/|} /* */", "{|RH3201:/*\n*/|} //" })
            {
                await VerifyDiagnostics(source.Replace(EmptyCommentPlaceholder, lines), CompilerDiagnostics.None);
            }
        }
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    // First.
                                    int _a; {|#0://|}
                                    // Second.
                                    /* */
                                    // Third.
                                    {|#1:/* */|} int _b;
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     // First.
                                     int _a;
                                     // Second.
                                     /* */
                                     // Third.
                                     int _b;
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3201CommentsMustContainTextAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
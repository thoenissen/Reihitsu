using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Cleanup;

/// <summary>
/// Tests for the cleanup of trailing whitespace and line breaks at the end of a file, and for the content cleanup must leave alone
/// </summary>
[TestClass]
public class WhitespaceCleanupTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the spec example: the spaces behind a statement and the spaces of a blank line are removed and the blank line
    /// stays as an empty line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-001")]
    public void TrailingSpacesAndWhitespaceOnlyLinesAreRemoved()
    {
        const string input = "class C\n{\n    void M()\n    {\n        int x = 1;   \n        \n        int y = 2;\n    }\n}";
        const string expected = "class C\n{\n    void M()\n    {\n        int x = 1;\n\n        int y = 2;\n    }\n}";

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: tabs inside comments, literals, and disabled text are kept, the whitespace at the end of a line
    /// inside a literal is kept, and the whitespace at the end of a line of disabled text is removed. The literal that spans lines
    /// stands in active code, so it does not keep the disabled text
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-004")]
    [Requirement("FMT-CLEAN-013")]
    [Requirement("FMT-TAB-003")]
    public void TabsInsideCommentsLiteralsAndDisabledTextAreKept()
    {
        const string input = "class C\n{\n    // a\tb\n    /* c\td */\n    string s = \"e\tf\";\n    string t = @\"g\th  \nline\";\n#if NEVER\n    disabled\ttext  \n#endif\n}";
        const string expected = "class C\n{\n    // a\tb\n    /* c\td */\n    string s = \"e\tf\";\n    string t = @\"g\th  \nline\";\n#if NEVER\n    disabled\ttext\n#endif\n}";

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: every line break and blank line after the last token of the file is removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-005")]
    public void LineBreaksAfterTheLastTokenAreRemoved()
    {
        const string input = "class C\n{\n    int x;\n}\n\n\n";
        const string expected = "class C\n{\n    int x;\n}";

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: a comment after the last token keeps its own line and only the line breaks after it are removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-006")]
    public void TrailingCommentAfterTheLastTokenKeepsItsOwnLine()
    {
        const string input = "class C\n{\n    int x;\n}\n\n// end\n\n";
        const string expected = "class C\n{\n    int x;\n}\n\n// end";

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: a directive after the last token keeps its own line, and its line break and the
    /// blank lines after it are removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-007")]
    public void TrailingDirectiveKeepsItsOwnLineAndLosesItsLineBreak()
    {
        const string input = "class C\n{\n    int x;\n}\n\n#pragma warning restore CS1591\n\n\n";
        const string expected = "class C\n{\n    int x;\n}\n\n#pragma warning restore CS1591";

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: an <c>#endif</c> behind disabled text at the end of the file loses its line break, and the
    /// line breaks in front of the group, the disabled text, and the <c>#endif</c> stay
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-007")]
    public void TrailingEndIfBehindDisabledTextLosesItsLineBreak()
    {
        const string input = "class C\n{\n    int x;\n}\n#if NEVER\nint ignored;\n#endif\n";
        const string expected = "class C\n{\n    int x;\n}\n#if NEVER\nint ignored;\n#endif";

        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}
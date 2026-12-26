using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Cleanup;

/// <summary>
/// Tests for the whitespace at the end of a line of disabled text, the code a build does not compile, and for the openings of a string
/// that can span lines, which keep the disabled text of the whole file as written. In every fixture, <c>·</c> marks a space and
/// <c>→</c> a tab, so the whitespace at the end of a line is visible in the test source
/// </summary>
[TestClass]
public class DisabledTextLineEndTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the spec example: every line of disabled text loses the whitespace at its end, a whitespace-only line becomes an empty
    /// line, and the indentation and the spaces inside a line stay
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-004")]
    [Requirement("FMT-CLEAN-013")]
    public void WhitespaceAtTheEndOfEveryLineOfDisabledTextIsRemoved()
    {
        const string input = """
                             class C
                             {
                                 int _a;
                             #if NEVER
                                 int   _b;···
                             ···
                                 string _s = "c";···
                             #endif
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int _a;
                                #if NEVER
                                    int   _b;

                                    string _s = "c";
                                #endif
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
    }

    /// <summary>
    /// Verifies that the disabled text of every branch loses the whitespace at the end of its lines, also between directives inside a
    /// branch, and that its indentation, its blank lines, and the whitespace in front of the directives inside it stay
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-013")]
    public void DisabledTextOfNestedBranchesKeepsEverythingButTheWhitespaceAtTheEndOfItsLines()
    {
        const string input = """
                             class C
                             {
                             #if NEVER
                             →  int   _a;→
                             ··
                               #region Names
                                     // one···

                               #if OTHER
                                 int _b;·→
                               #else
                                 /* two···
                                      three··· */
                                 int _c;··
                               #endif
                               #endregion // Names···
                             #elif ALSO_NEVER
                                 int _d;···
                             #else
                                 int _e;
                             #endif
                             }
                             """;
        const string expected = """
                                class C
                                {
                                #if NEVER
                                →  int   _a;

                                  #region Names
                                        // one

                                  #if OTHER
                                    int _b;
                                  #else
                                    /* two
                                         three··· */
                                    int _c;
                                  #endif
                                  #endregion // Names
                                #elif ALSO_NEVER
                                    int _d;
                                #else
                                    int _e;
                                #endif
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
    }

    /// <summary>
    /// Verifies that every character Unicode defines as white space is removed at the end of a line of disabled text,
    /// directly behind a word and behind a space
    /// </summary>
    /// <param name="whitespace">The code point of the whitespace character</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-013")]
    [DataRow(0x0009, DisplayName = "Tab")]
    [DataRow(0x000B, DisplayName = "Vertical tab")]
    [DataRow(0x000C, DisplayName = "Form feed")]
    [DataRow(0x00A0, DisplayName = "No-break space")]
    [DataRow(0x3000, DisplayName = "Ideographic space")]
    public void EveryWhitespaceCharacterAtTheEndOfALineOfDisabledTextIsRemoved(int whitespace)
    {
        const string front = "class C\n{\n#if NEVER\n    int _a;\n    disabled";
        const string behind = "\n    int _b;\n#endif\n}";

        AssertRuleResult($"{front}{(char)whitespace}{behind}", $"{front}{behind}");
        AssertRuleResult($"{front} {(char)whitespace}{behind}", $"{front}{behind}");
    }

    /// <summary>
    /// Verifies that a <c>U+FEFF</c> or a <c>U+001A</c> stays at the end of a line of disabled text, also alone on its line, while the
    /// whitespace behind it goes and the same character behind the same code outside the disabled text is removed
    /// </summary>
    /// <param name="character">The character written for the marker</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-001")]
    [Requirement("FMT-CLEAN-013")]
    [DataRow("\uFEFF", DisplayName = "U+FEFF")]
    [DataRow("\u001A", DisplayName = "U+001A")]
    public void InvisibleCharacterAtTheEndOfALineOfDisabledTextStays(string character)
    {
        const string input = "class C\n{\n#if NEVER\n    int _a;¤\n¤\n    int _b;¤   \n#endif\n    int _c;¤\n}";
        const string expected = "class C\n{\n#if NEVER\n    int _a;¤\n¤\n    int _b;¤\n#endif\n    int _c;\n}";

        AssertRuleResult(input.Replace("¤", character, StringComparison.Ordinal), expected.Replace("¤", character, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies the spec example: a verbatim string in one conditional group keeps the disabled text of every group as written, while a
    /// comment loses the whitespace at the end of its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-012")]
    [Requirement("FMT-PIPE-043")]
    public void VerbatimStringInOneGroupKeepsTheDisabledTextOfEveryGroup()
    {
        const string input = """
                             class C
                             {
                                 // one···
                             #if NEVER
                                 string _s = @"a···
                             b
                             c";
                                 int _b;···
                             #endif
                                 int _c;
                             #if OTHER
                                 int _d;···
                             #endif
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    // one
                                #if NEVER
                                    string _s = @"a···
                                b
                                c";
                                    int _b;···
                                #endif
                                    int _c;
                                #if OTHER
                                    int _d;···
                                #endif
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
    }

    /// <summary>
    /// Verifies the spec example: a verbatim string that ends on its line keeps the disabled text as well
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-043")]
    public void VerbatimStringOnOneLineKeepsTheDisabledText()
    {
        const string input = """
                             class C
                             {
                                 int _a;
                             #if NEVER
                                 string _s = @"C:\temp";···
                             #endif
                             }
                             """;

        AssertRuleResult(ShowWhitespace(input));
    }

    /// <summary>
    /// Verifies the spec example: a verbatim string in active code and a regular string in the disabled text do not keep the disabled
    /// text, and the active literal keeps its whitespace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-004")]
    [Requirement("FMT-CLEAN-013")]
    [Requirement("FMT-PIPE-043")]
    public void VerbatimStringInActiveCodeDoesNotKeepTheDisabledText()
    {
        const string input = """
                             class C
                             {
                                 string _s = @"a···
                             b";
                             #if NEVER
                                 string _t = "c";···
                             #endif
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    string _s = @"a···
                                b";
                                #if NEVER
                                    string _t = "c";
                                #endif
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
    }

    /// <summary>
    /// Verifies that each opening of a string that can span lines keeps the disabled text of the file as written, whichever branch holds
    /// it, also where the other build reads it as part of a comment
    /// </summary>
    /// <param name="disabledLine">A line of disabled text that holds the opening</param>
    [TestMethod]
    [Requirement("FMT-PIPE-043")]
    [DataRow("string _s = @\"a\";", DisplayName = "Verbatim string")]
    [DataRow("string _s = $@\"a\";", DisplayName = "Interpolated verbatim string")]
    [DataRow("string _s = @$\"a\";", DisplayName = "Verbatim interpolated string")]
    [DataRow("string _s = \"\"\"a\"\"\";", DisplayName = "Raw string")]
    [DataRow("string _s = $\"\"\"a\"\"\";", DisplayName = "Interpolated raw string")]
    [DataRow("// @\"", DisplayName = "Opening in a disabled comment")]
    public void EveryOpeningOfAStringThatCanSpanLinesKeepsTheDisabledText(string disabledLine)
    {
        AssertRuleResult(ShowWhitespace($"class C\n{{\n#if NEVER\n    {disabledLine}···\n#else\n    int _a;\n#endif\n#if OTHER\n    int _b;···\n··\n#endif\n}}"));
        AssertRuleResult(ShowWhitespace($"class C\n{{\n#if NEVER\n    int _a;···\n#elif OTHER\n    {disabledLine}···\n#endif\n}}"));
    }

    /// <summary>
    /// Verifies that disabled text loses the whitespace at the end of its lines where the characters of an opening stand only in an
    /// active comment, in a directive, or in active code, and where the disabled text holds only strings that end on their line
    /// </summary>
    /// <param name="front">The line in front of the conditional group</param>
    /// <param name="disabledLine">The line of disabled text</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-013")]
    [Requirement("FMT-PIPE-043")]
    [DataRow("    // @\"", "int _a;", DisplayName = "Line comment")]
    [DataRow("    /* \"\"\" */", "int _a;", DisplayName = "Block comment")]
    [DataRow("    /// <remarks>@$\"</remarks>\n    int _b;\n", "int _a;", DisplayName = "Documentation comment")]
    [DataRow("#pragma warning disable CS0169 // @\"", "int _a;", DisplayName = "Directive")]
    [DataRow("    string _s = \"\"\"a\"\"\";", "int _a;", DisplayName = "Raw string in active code")]
    [DataRow("    int _b;", "string _s = \"a\" + $\"b\" + \"\";", DisplayName = "Strings that end on their line")]
    public void OpeningOutsideDisabledTextDoesNotKeepIt(string front, string disabledLine)
    {
        const string template = "class C\n{\nFRONT\n#if NEVER\n    DISABLED···\n#endif\n}";
        var input = template.Replace("FRONT", front, StringComparison.Ordinal)
                            .Replace("DISABLED", disabledLine, StringComparison.Ordinal);

        AssertRuleResult(ShowWhitespace(input), input.Replace("···", string.Empty, StringComparison.Ordinal));
    }

    /// <summary>
    /// Writes every <c>·</c> of the text as a space and every <c>→</c> as a tab
    /// </summary>
    /// <param name="text">The text</param>
    /// <returns>The text with whitespace</returns>
    private static string ShowWhitespace(string text)
    {
        return text.Replace('·', ' ')
                   .Replace('→', '\t');
    }

    #endregion // Methods
}
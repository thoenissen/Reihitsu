using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.FullPipeline;

/// <summary>
/// Tests for the lines of directives in a branch the build does not compile, which stay as written in a file whose disabled text
/// holds the opening of a string that can span lines. In every fixture, <c>·</c> marks a space and <c>→</c> a tab
/// </summary>
[TestClass]
public class KeptDirectiveLineTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the spec example: the region lines that are text of a string in the build that compiles the branch stay as written,
    /// with a space and with a tab in the name of the region
    /// </summary>
    /// <param name="gap">The whitespace in the name of the region</param>
    [TestMethod]
    [DataRow(" ")]
    [DataRow("→")]
    [Requirement("FMT-PIPE-003")]
    [Requirement("FMT-PIPE-044")]
    [Requirement("FMT-TAB-002")]
    public void RegionLinesInsideAStringOfAnotherBuildStayAsWritten(string gap)
    {
        const string input = """
                             class C
                             {
                             #if NEVER
                                 string _s = @"
                             #region   Na⟨gap⟩me
                             x
                             #endregion
                             ";
                             #endif
                                 int _a;
                             }
                             """;

        AssertRuleResult(ShowWhitespace(input.Replace("⟨gap⟩", gap, StringComparison.Ordinal)));
    }

    /// <summary>
    /// Verifies the spec example: a <c>#pragma</c>, a <c>#nullable</c>, and a nested <c>#if</c> with its <c>#endif</c> keep their
    /// tabs and the whitespace at the end of their lines, and the <c>#endif</c> that closes the branch loses it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    [Requirement("FMT-PIPE-044")]
    [Requirement("FMT-TAB-002")]
    public void EveryOtherDirectiveLineInsideAStringOfAnotherBuildStaysAsWritten()
    {
        const string input = """
                             class C
                             {
                             #if NEVER
                                 string _s = @"
                             #pragma warning disable X···
                             #if→FOO
                             →#nullable enable
                             #endif
                             ";
                             #endif···
                                 int _a;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                #if NEVER
                                    string _s = @"
                                #pragma warning disable X···
                                #if→FOO
                                →#nullable enable
                                #endif
                                ";
                                #endif
                                    int _a;
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
    }

    /// <summary>
    /// Verifies the spec example: a verbatim string that ends on its line keeps the region of the uncompiled branch, and the region
    /// in compiled code is formatted
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-044")]
    [Requirement("FMT-REGION-006")]
    public void OpeningOnOneLineKeepsTheRegionOfTheUncompiledBranchOnly()
    {
        const string input = """
                             class C
                             {
                             #if NEVER
                                 #region   Fields
                                 string _s = @"C:\temp";
                                 #endregion
                             #endif

                                 #region   Methods

                                 void M()
                                 {
                                 }

                                 #endregion
                             }
                             """;
        const string expected = """
                                class C
                                {
                                #if NEVER
                                    #region   Fields
                                    string _s = @"C:\temp";
                                    #endregion
                                #endif

                                    #region Methods

                                    void M()
                                    {
                                    }

                                    #endregion // Methods
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
    }

    /// <summary>
    /// Verifies the other side of the spec example: a regular string is no opening, so the regions in uncompiled and in compiled
    /// code are formatted
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-044")]
    [Requirement("FMT-REGION-006")]
    public void RegularStringKeepsNoRegion()
    {
        const string input = """
                             class C
                             {
                             #if NEVER
                                 #region   Fields
                                 string _s = "C";
                                 #endregion
                             #endif

                                 #region   Methods

                                 void M()
                                 {
                                 }

                                 #endregion
                             }
                             """;
        const string expected = """
                                class C
                                {
                                #if NEVER
                                    #region Fields
                                    string _s = "C";
                                    #endregion // Fields
                                #endif

                                    #region Methods

                                    void M()
                                    {
                                    }

                                    #endregion // Methods
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
    }

    /// <summary>
    /// Verifies the spec example of the cleanup phase: the <c>#pragma</c> in the string keeps the whitespace at the end of its
    /// line, and the <c>#endif</c> that closes the branch loses it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    [Requirement("FMT-PIPE-044")]
    public void PragmaInsideAStringOfAnotherBuildKeepsTheWhitespaceAtTheEndOfItsLine()
    {
        const string input = """
                             class C
                             {
                             #if NEVER
                                 string _s = @"
                             #pragma warning disable X···
                             ";
                             #endif···
                                 int _x;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                #if NEVER
                                    string _s = @"
                                #pragma warning disable X···
                                ";
                                #endif
                                    int _x;
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
    }

    /// <summary>
    /// Verifies the spec example of the region phase: the <c>#endregion</c> of a region in uncompiled code gets no comment where
    /// the disabled text holds an <c>@"</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-044")]
    [Requirement("FMT-REGION-006")]
    public void RegionWithoutTextOnItsEndNextToAnOpeningStaysAsWritten()
    {
        const string input = """
                             class C
                             {
                             #if false
                                 #region test

                                 string _s = @"C:\temp";

                                 #endregion
                             #endif
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the lines of a region and of a conditional group in an uncompiled branch with an opening stay as written from their first
    /// character on: tabs in front of the <c>#</c>, behind it, between two words, and in the text, a space behind the <c>#</c>, and whitespace
    /// at the end
    /// </summary>
    /// <param name="directives">The directive lines, where <c>·</c> marks a space and <c>→</c> a tab</param>
    [TestMethod]
    [DataRow("→#region···\n  #endregion··")]
    [DataRow("→#→region→Na→me···\n→#→endregion→//→x→")]
    [DataRow("  # region  odd··\n#endregion//x··")]
    [DataRow("→#if→FOO··\n→#elif→BAR→\n  #else→\n→#endif→//→x··")]
    [Requirement("FMT-PIPE-044")]
    [Requirement("FMT-TAB-001")]
    [Requirement("FMT-TAB-002")]
    public void LinesOfAnInactiveRegionOrConditionalGroupStayAsWritten(string directives)
    {
        AssertInactiveDirectivesStayAsWritten(directives);
    }

    /// <summary>
    /// Verifies that the line of every directive that stands on its own in an uncompiled branch with an opening stays as written from its first
    /// character on: tabs in front of the <c>#</c>, between two words, and in the text, and whitespace at the end
    /// </summary>
    /// <param name="directives">The directive lines, where <c>·</c> marks a space and <c>→</c> a tab</param>
    [TestMethod]
    [DataRow("→#pragma→warning→disable→X→//→a··")]
    [DataRow("→#nullable→enable→")]
    [DataRow("→#define→FOO→")]
    [DataRow("→#undef→FOO→")]
    [DataRow("→#error→a→b→")]
    [DataRow("→#warning→a→b··")]
    [DataRow("→#line→200→\"a→b.cs\"··")]
    [Requirement("FMT-PIPE-044")]
    [Requirement("FMT-TAB-001")]
    [Requirement("FMT-TAB-002")]
    public void LineOfASingleInactiveDirectiveStaysAsWritten(string directives)
    {
        AssertInactiveDirectivesStayAsWritten(directives);
    }

    /// <summary>
    /// Verifies that every opening of a string that can span lines keeps the directive lines of the uncompiled branch
    /// </summary>
    /// <param name="literal">The string in the disabled text</param>
    [TestMethod]
    [DataRow("@\"a\"")]
    [DataRow("@$\"a\"")]
    [DataRow("$@\"a\"")]
    [DataRow("\"\"\"a\"\"\"")]
    [DataRow("$\"\"\"a\"\"\"")]
    [Requirement("FMT-PIPE-044")]
    public void EveryOpeningOfAStringThatCanSpanLinesKeepsTheDirectiveLines(string literal)
    {
        const string input = """
                             class C
                             {
                             #if NEVER
                                 string _s = ⟨string⟩;
                             #pragma warning disable X···
                                 #region→A···
                                 #endregion···
                             #endif
                                 int _a;
                             }
                             """;

        AssertRuleResult(ShowWhitespace(input.Replace("⟨string⟩", literal, StringComparison.Ordinal)));
    }

    /// <summary>
    /// Verifies the other side: a regular string, an interpolated string, and the opening of a comment that can span lines keep no
    /// directive line
    /// </summary>
    /// <param name="text">The disabled text in front of the directives</param>
    [TestMethod]
    [DataRow("string _s = \"a\";")]
    [DataRow("string _s = $\"a\";")]
    [DataRow("/* a */")]
    [Requirement("FMT-PIPE-044")]
    public void TextWithoutSuchAnOpeningKeepsNoDirectiveLine(string text)
    {
        const string input = """
                             class C
                             {
                             #if NEVER
                                 ⟨text⟩
                             #pragma warning disable X···
                                 #region   A···
                                 #endregion···
                             #endif
                                 int _a;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                #if NEVER
                                    ⟨text⟩
                                #pragma warning disable X
                                    #region A
                                    #endregion // A
                                #endif
                                    int _a;
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input.Replace("⟨text⟩", text, StringComparison.Ordinal)),
                         expected.Replace("⟨text⟩", text, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies that the opening keeps the directive lines wherever it stands: in front of them or behind them in their own branch,
    /// and in another conditional group in front of theirs or behind it
    /// </summary>
    /// <param name="place">The number of the place where the opening stands</param>
    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]
    [Requirement("FMT-PIPE-044")]
    public void OpeningAnywhereInTheDisabledTextKeepsTheDirectiveLines(int place)
    {
        const string input = """
                             class C
                             {
                             #if OTHER
                                 ⟨1⟩
                             #endif
                                 int _a;
                             #if NEVER
                                 ⟨2⟩
                             #pragma warning disable X···
                                 #region→A···
                                 #endregion···
                                 ⟨3⟩
                             #endif
                                 int _b;
                             #if OTHER
                                 ⟨4⟩
                             #endif
                             }
                             """;

        const string opening = "string _s = @\"C:\\temp\";";

        var text = Enumerable.Range(1, 4)
                             .Aggregate(input,
                                        (current, index) => current.Replace($"⟨{index}⟩",
                                                                            index == place ? opening : $"int _x{index};",
                                                                            StringComparison.Ordinal));

        AssertRuleResult(ShowWhitespace(text));
    }

    /// <summary>
    /// Verifies the other side: a verbatim string in compiled code, a comment in compiled code that holds the characters of an
    /// opening, and such characters on the line of an inactive directive are not disabled text, so the directive lines are
    /// formatted
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-044")]
    public void OpeningOutsideTheDisabledTextKeepsNoDirectiveLine()
    {
        const string input = """
                             class C
                             {
                                 string _s = @"a";
                                 string _t = @"b"; // @"c"
                             #if NEVER
                             #pragma warning disable X // @"d"···
                                 #region   @"e"···
                                 #endregion···
                             #endif
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    string _s = @"a";
                                    string _t = @"b"; // @"c"
                                #if NEVER
                                #pragma warning disable X // @"d"
                                    #region @"e"
                                    #endregion // @"e"
                                #endif
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
    }

    /// <summary>
    /// Verifies that the directives that open, divide, and close uncompiled branches are formatted in a file with an opening, those
    /// of a group nested in a compiled branch included, while the directives inside the uncompiled branches stay as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    [Requirement("FMT-INDENT-009")]
    [Requirement("FMT-PIPE-044")]
    [Requirement("FMT-TAB-002")]
    public void DirectivesOfTheBranchItselfAreFormattedNextToAnOpening()
    {
        const string input = """
                             class C
                             {
                               #if→NEVER···
                                 string _s = @"a";
                             #pragma→warning disable X···
                               #elif→OTHER···
                                 int _b;
                             #pragma→warning disable Y···
                               #else···
                               #if→DEEP···
                                 int _c;
                             #pragma→warning disable Z···
                               #endif···
                             #pragma→warning disable CS0169···
                                 int _d;
                               #endif···
                             }
                             """;
        const string expected = """
                                class C
                                {
                                #if    NEVER
                                    string _s = @"a";
                                #pragma→warning disable X···
                                #elif    OTHER
                                    int _b;
                                #pragma→warning disable Y···
                                #else
                                #if    DEEP
                                    int _c;
                                #pragma→warning disable Z···
                                #endif
                                #pragma    warning disable CS0169
                                    int _d;
                                #endif
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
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

    /// <summary>
    /// Asserts that the formatter leaves directives in an uncompiled branch with an opening as written
    /// </summary>
    /// <param name="directives">The directive lines, where <c>·</c> marks a space and <c>→</c> a tab</param>
    private static void AssertInactiveDirectivesStayAsWritten(string directives)
    {
        const string input = """
                             class C
                             {
                             #if NEVER
                                 string _s = @"
                             ⟨directives⟩
                             ";
                             #endif
                                 int _a;
                             }
                             """;

        AssertRuleResult(ShowWhitespace(input.Replace("⟨directives⟩", directives, StringComparison.Ordinal)));
    }

    #endregion // Methods
}
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Cleanup;

/// <summary>
/// Tests for the whitespace at the end of a preprocessor directive's line, wherever the compiler keeps it: behind the last token,
/// at the end of the message text, behind text the compiler skips, at the end of a <c>//</c> comment, or at the end of a token's
/// own text. In every fixture, <c>·</c> marks a space and <c>→</c> a tab, so the whitespace at the end of a line is visible in
/// the test source
/// </summary>
[TestClass]
public class DirectiveLineEndWhitespaceTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// Name under which the pipeline observer reports the cleanup phase
    /// </summary>
    private const string CleanupPhaseName = "CleanupPhase";

    /// <summary>
    /// The character <c>U+FEFF</c>, which the compiler reads as whitespace between two tokens, but as the last character of an
    /// identifier directly in front of it
    /// </summary>
    private const string ByteOrderMark = "\uFEFF";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The whitespace written behind a directive: spaces, a tab, and both
    /// </summary>
    private static readonly string[] _lineEndWhitespace = ["···", "→", "·→·"];

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Verifies the first spec example: spaces behind a condition, behind the message of a warning, and behind a pragma, and a tab
    /// behind an <c>#endif</c> are removed, and the spaces inside the message stay
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    public void WhitespaceBehindDirectivesAndTheirMessageIsRemoved()
    {
        const string input = """
                             #if DEBUG···
                             #warning Revisit   this···
                             #endif→

                             class C
                             {
                             #pragma warning disable CS0169···
                                 int _x;
                             #pragma warning restore CS0169
                             }
                             """;
        const string expected = """
                                #if DEBUG
                                #warning Revisit   this
                                #endif

                                class C
                                {
                                #pragma warning disable CS0169
                                    int _x;
                                #pragma warning restore CS0169
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
    }

    /// <summary>
    /// Verifies the second spec example: a <c>//</c> comment on a directive's line loses the whitespace at its end, as a comment
    /// behind code does
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    [Requirement("FMT-CLEAN-012")]
    public void WhitespaceAtTheEndOfACommentIsRemovedOnADirectiveLineAndBehindCode()
    {
        const string input = """
                             class C
                             {
                             #if DEBUG // why···
                                 int _x;
                             #endif // DEBUG···
                                 int _y; // note···
                             }
                             """;
        const string expected = """
                                class C
                                {
                                #if DEBUG // why
                                    int _x;
                                #endif // DEBUG
                                    int _y; // note
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
    }

    /// <summary>
    /// Verifies the third spec example: whitespace behind text the compiler skips and behind the directives of a branch the build
    /// does not compile is removed, and so is the whitespace at the end of the disabled text between them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    [Requirement("FMT-CLEAN-013")]
    public void WhitespaceBehindSkippedTextInactiveDirectivesAndDisabledTextIsRemoved()
    {
        const string input = """
                             class C
                             {
                             #pragma foo bar···
                             #if NEVER···
                             #error Not   supported···
                                 int _x;···
                             #else···
                                 int _y;
                             #endif
                             }
                             """;
        const string expected = """
                                class C
                                {
                                #pragma foo bar
                                #if NEVER
                                #error Not   supported
                                    int _x;
                                #else
                                    int _y;
                                #endif
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
    }

    /// <summary>
    /// Verifies the fourth spec example: whitespace that is part of the text of a directive's token is removed, behind
    /// <c>#:package x</c> and at the end of a string that is not closed, and so is the whitespace at the end of the message behind
    /// <c>#!</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    public void WhitespaceAtTheEndOfADirectivesTokenTextAndOfTheMessageBehindAShebangIsRemoved()
    {
        const string input = """
                             #if NEVER
                             #:package x···
                             #!abc···
                             #endif

                             class C
                             {
                             #pragma foo "a···
                                 int x;
                             }
                             """;
        const string expected = """
                                #if NEVER
                                #:package x
                                #!abc
                                #endif

                                class C
                                {
                                #pragma foo "a
                                    int x;
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
    }

    /// <summary>
    /// Verifies that the whitespace at the end of a regular string literal that is not closed is removed, whatever the literal holds and
    /// whichever pragma holds it, and that the whitespace inside the literal in front of the line's last character stays
    /// </summary>
    /// <param name="directive">The directive line, without whitespace at its end</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-004")]
    [Requirement("FMT-CLEAN-011")]
    [DataRow("#pragma foo \"a", DisplayName = "String")]
    [DataRow("#pragma foo \"", DisplayName = "String without content")]
    [DataRow("#pragma foo \"a\\", DisplayName = "String that ends in a backslash")]
    [DataRow("#pragma foo \"a  b", DisplayName = "String with spaces between two words")]
    [DataRow("#pragma foo \"a   // c", DisplayName = "String that holds slashes")]
    [DataRow("#pragma foo \"a  \"  \"b", DisplayName = "String behind a closed string")]
    [DataRow("#pragma warning disable \"a", DisplayName = "String behind a pragma warning")]
    [DataRow("#pragma checksum \"a", DisplayName = "String behind a pragma checksum")]
    public void WhitespaceAtTheEndOfAStringThatIsNotClosedIsRemoved(string directive)
    {
        AssertWhitespaceBehindAPragmaInAClassIsRemoved(directive);
    }

    /// <summary>
    /// Verifies that the whitespace at the end of a character literal and of a verbatim, interpolated, or raw string literal that is not closed
    /// is removed
    /// </summary>
    /// <param name="directive">The directive line, without whitespace at its end</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-004")]
    [Requirement("FMT-CLEAN-011")]
    [DataRow("#pragma foo 'a", DisplayName = "Character literal")]
    [DataRow("#pragma foo @\"a", DisplayName = "Verbatim string")]
    [DataRow("#pragma foo $\"a", DisplayName = "Interpolated string")]
    [DataRow("#pragma foo \"\"\"a", DisplayName = "Raw string")]
    public void WhitespaceAtTheEndOfAnotherLiteralThatIsNotClosedIsRemoved(string directive)
    {
        AssertWhitespaceBehindAPragmaInAClassIsRemoved(directive);
    }

    /// <summary>
    /// Verifies that the whitespace at the end of an active directive's line is removed for a <c>#define</c>, an <c>#undef</c>, a
    /// <c>#nullable</c>, and every form of a <c>#line</c>
    /// </summary>
    /// <param name="directive">The directive line, without whitespace at its end</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    [DataRow("#define X", DisplayName = "Define")]
    [DataRow("#undef Y", DisplayName = "Undef")]
    [DataRow("#nullable enable", DisplayName = "Nullable")]
    [DataRow("#line 5 \"a.cs\"", DisplayName = "Line with a file")]
    [DataRow("#line default", DisplayName = "Line default")]
    [DataRow("#line hidden", DisplayName = "Line hidden")]
    [DataRow("#line (1, 1) - (5, 60) 10 \"p.cs\"", DisplayName = "Line span")]
    public void WhitespaceAtTheEndOfAnActiveSymbolNullableOrLineDirectiveIsRemoved(string directive)
    {
        AssertWhitespaceBehindADirectiveInFrontOfAClassIsRemoved(directive);
    }

    /// <summary>
    /// Verifies that the whitespace at the end of an active <c>#pragma</c> is removed for every form of it, text the compiler skips included,
    /// and that the whitespace in front of the line's last character stays
    /// </summary>
    /// <param name="directive">The directive line, without whitespace at its end</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    [DataRow("#pragma warning disable CS0169", DisplayName = "Pragma warning with a code")]
    [DataRow("#pragma warning", DisplayName = "Pragma warning without an action")]
    [DataRow("#pragma", DisplayName = "Pragma without content")]
    [DataRow("#pragma checksum \"a.cs\" \"{406EA660-64CF-4C82-B6F0-42D48172A799}\" \"ab\"", DisplayName = "Pragma checksum")]
    [DataRow("#pragma foo bar", DisplayName = "Skipped text")]
    [DataRow("#pragma foo \"a\"", DisplayName = "Closed string in skipped text")]
    [DataRow("#pragma foo \"a  \"", DisplayName = "Closed string that ends in spaces")]
    public void WhitespaceAtTheEndOfAnActivePragmaIsRemoved(string directive)
    {
        AssertWhitespaceBehindADirectiveInFrontOfAClassIsRemoved(directive);
    }

    /// <summary>
    /// Verifies that the whitespace at the end of an active directive's line is removed where the line ends in a message or in a comment, and
    /// that the whitespace in front of the line's last character stays
    /// </summary>
    /// <param name="directive">The directive line, without whitespace at its end</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    [DataRow("#warning a  b", DisplayName = "Message")]
    [DataRow("#warning a // c", DisplayName = "Message that holds slashes")]
    [DataRow("#warning", DisplayName = "Warning without a message")]
    [DataRow("#pragma warning disable CS0169 /* c */", DisplayName = "Skipped block comment")]
    [DataRow("#nullable enable   // c", DisplayName = "Comment behind several spaces")]
    [DataRow("#nullable enable //", DisplayName = "Empty comment")]
    [DataRow("#nullable enable /// doc", DisplayName = "Comment with three slashes")]
    [DataRow("#pragma foo bar // c", DisplayName = "Comment behind skipped text")]
    public void WhitespaceAtTheEndOfAMessageOrACommentOfAnActiveDirectiveIsRemoved(string directive)
    {
        AssertWhitespaceBehindADirectiveInFrontOfAClassIsRemoved(directive);
    }

    /// <summary>
    /// Verifies that the whitespace at the end of a directive's line is removed in a branch the build does not compile, for the directives the
    /// compiler only reads there as well, together with the whitespace at the end of the disabled text behind it
    /// </summary>
    /// <param name="directive">The directive line, without whitespace at its end</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    [Requirement("FMT-CLEAN-013")]
    [DataRow("#define Q", DisplayName = "Define")]
    [DataRow("#undef Q", DisplayName = "Undef")]
    [DataRow("#error no", DisplayName = "Error with a message")]
    [DataRow("#error", DisplayName = "Error without a message")]
    [DataRow("#warning w", DisplayName = "Warning with a message")]
    [DataRow("#r \"a\"", DisplayName = "Reference")]
    [DataRow("#load \"a\"", DisplayName = "Load")]
    [DataRow("#!abc", DisplayName = "Shebang")]
    [DataRow("#:", DisplayName = "File-based program directive without content")]
    [DataRow("#:package x", DisplayName = "File-based program directive")]
    public void WhitespaceAtTheEndOfAnInactiveDirectiveIsRemoved(string directive)
    {
        AssertWhitespaceBehindAnInactiveDirectiveIsRemoved(directive);
    }

    /// <summary>
    /// Verifies that the whitespace at the end of a directive's line is removed in a branch the build does not compile where the line holds an
    /// unknown pragma, text the compiler skips, or a string that is not closed, together with the whitespace at the end of the disabled text
    /// behind it
    /// </summary>
    /// <param name="directive">The directive line, without whitespace at its end</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    [Requirement("FMT-CLEAN-013")]
    [DataRow("#pragma foo", DisplayName = "Unknown pragma")]
    [DataRow("#nullable enable x", DisplayName = "Nullable with skipped text")]
    [DataRow("#line zz", DisplayName = "Line with skipped text")]
    [DataRow("#:package  x \"a", DisplayName = "File-based program directive with a string that is not closed")]
    [DataRow("#pragma foo \"a", DisplayName = "String that is not closed")]
    [DataRow("#pragma foo // c", DisplayName = "Comment")]
    public void WhitespaceAtTheEndOfAnInactiveDirectiveWithTextItsKindDoesNotKnowIsRemoved(string directive)
    {
        AssertWhitespaceBehindAnInactiveDirectiveIsRemoved(directive);
    }

    /// <summary>
    /// Verifies that every directive of a conditional group loses the whitespace at the end of its line, also in a group nested in a
    /// branch the build does not compile, and so does the disabled text of every branch
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    [Requirement("FMT-CLEAN-013")]
    public void WhitespaceBehindEveryDirectiveOfNestedConditionalGroupsIsRemoved()
    {
        const string input = """
                             class C
                             {
                             #if NEVER···
                             #if A→
                                 int a;···
                             #elif B // b·→
                                 int b;→
                             #else·
                                 int c;·
                             #endif→
                             #elif ALSO_NEVER··
                                 int d;··
                             #else···
                                 int e;
                             #endif // NEVER···
                             }
                             """;
        const string expected = """
                                class C
                                {
                                #if NEVER
                                #if A
                                    int a;
                                #elif B // b
                                    int b;
                                #else
                                    int c;
                                #endif
                                #elif ALSO_NEVER
                                    int d;
                                #else
                                    int e;
                                #endif // NEVER
                                }
                                """;

        AssertRuleResult(ShowWhitespace(input), ShowWhitespace(expected));
    }

    /// <summary>
    /// Verifies that every character the compiler reads as whitespace between two tokens is removed at the end of a directive's
    /// line: behind the last token, at the end of a message, at the end of a comment, behind text the compiler skips, and at the end
    /// of a string that is not closed, with a space in front of the character and, where the line does not end in an identifier,
    /// also without one
    /// </summary>
    /// <param name="whitespace">The code point of the whitespace character</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    [DataRow(0x000B, DisplayName = "Vertical tab")]
    [DataRow(0x000C, DisplayName = "Form feed")]
    [DataRow(0x001A, DisplayName = "Substitute character")]
    [DataRow(0x00A0, DisplayName = "No-break space")]
    [DataRow(0x3000, DisplayName = "Ideographic space")]
    [DataRow(0xFEFF, DisplayName = "Byte order mark")]
    public void EveryWhitespaceCharacterAtTheEndOfADirectiveLineIsRemoved(int whitespace)
    {
        const string code = "\n\nclass C\n{\n    int x;\n}";

        string[] endingInAnIdentifier = ["#nullable enable", "#pragma foo bar", "#pragma warning disable CS0169", "#define FOO"];
        string[] endingInAnotherText = [
                                           "#warning a",
                                           "#nullable enable // c",
                                           "#pragma foo \"a",
                                           "#pragma foo \"a\"",
                                           "#pragma warning disable 0169"
                                       ];

        foreach (var directive in endingInAnIdentifier.Concat(endingInAnotherText))
        {
            AssertRuleResult($"{directive} {(char)whitespace}{code}", $"{directive}{code}");
        }

        foreach (var directive in endingInAnotherText)
        {
            AssertRuleResult($"{directive}{(char)whitespace}{code}", $"{directive}{code}");
        }
    }

    /// <summary>
    /// Verifies that a whitespace character the compiler does not read as part of an identifier is removed directly behind the
    /// identifier that ends a directive's line
    /// </summary>
    /// <param name="whitespace">The code point of the whitespace character</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    [DataRow(0x000B, DisplayName = "Vertical tab")]
    [DataRow(0x000C, DisplayName = "Form feed")]
    [DataRow(0x001A, DisplayName = "Substitute character")]
    [DataRow(0x00A0, DisplayName = "No-break space")]
    [DataRow(0x3000, DisplayName = "Ideographic space")]
    public void WhitespaceCharacterDirectlyBehindAnIdentifierIsRemoved(int whitespace)
    {
        const string code = "\n\nclass C\n{\n    int x;\n}";

        foreach (var directive in new[] { "#pragma warning disable CS0169", "#define FOO", "#nullable enable", "#pragma foo bar" })
        {
            AssertRuleResult($"{directive}{(char)whitespace}{code}", $"{directive}{code}");
        }
    }

    /// <summary>
    /// Verifies that a <c>U+FEFF</c> directly behind the identifier that ends a directive's line stays, because it is the last
    /// character of the identifier, and that the whitespace behind it is removed
    /// </summary>
    /// <param name="directive">The directive line up to the <c>U+FEFF</c></param>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    [DataRow("#pragma warning disable CS0169", DisplayName = "Pragma warning with a code")]
    [DataRow("#pragma warning disable", DisplayName = "Pragma warning without a code")]
    [DataRow("#define FOO", DisplayName = "Define")]
    [DataRow("#undef FOO", DisplayName = "Undef")]
    [DataRow("#pragma foo bar", DisplayName = "Skipped text")]
    [DataRow("#pragma foo \u00E9", DisplayName = "Identifier outside the ASCII range")]
    [DataRow("#pragma foo 'a", DisplayName = "Identifier behind a quotation mark")]
    [DataRow("#pragma foo /* a", DisplayName = "Identifier behind the start of a block comment")]
    [DataRow("#pragma foo \"a\"u8", DisplayName = "Suffix of a string")]
    public void ByteOrderMarkDirectlyBehindAnIdentifierStays(string directive)
    {
        const string code = "\n\nclass C\n{\n    int x;\n}";
        var expected = $"{directive}{ByteOrderMark}{code}";

        AssertRuleResult(expected);

        foreach (var whitespace in _lineEndWhitespace)
        {
            AssertRuleResult($"{directive}{ByteOrderMark}{ShowWhitespace(whitespace)}{code}", expected);
        }
    }

    /// <summary>
    /// Verifies that a <c>U+FEFF</c> directly behind an identifier stays at the end of a condition and of the directives in a branch
    /// the build does not compile, and that the whitespace behind it is removed
    /// </summary>
    /// <param name="directive">The directive in the branch, up to the <c>U+FEFF</c></param>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    [DataRow("#define FOO", DisplayName = "Define")]
    [DataRow("#pragma foo bar", DisplayName = "Skipped text")]
    public void ByteOrderMarkDirectlyBehindAnIdentifierStaysInConditionsAndInactiveDirectives(string directive)
    {
        const string front = $"class C\n{{\n#if NEVER{ByteOrderMark}";
        const string middle = $"\n    disabled\n#elif ALSO_NEVER{ByteOrderMark}";
        const string behind = "\n#endif\n    int x;\n}";
        var expected = $"{front}\n{directive}{ByteOrderMark}{middle}{behind}";

        AssertRuleResult(expected);

        foreach (var whitespace in _lineEndWhitespace.Select(ShowWhitespace))
        {
            AssertRuleResult($"{front}{whitespace}\n{directive}{ByteOrderMark}{whitespace}{middle}{whitespace}{behind}", expected);
        }
    }

    /// <summary>
    /// Verifies that a <c>U+FEFF</c> directly behind the identifier that ends the file stays, and that the whitespace behind it is
    /// removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    public void ByteOrderMarkDirectlyBehindAnIdentifierThatEndsTheFileStays()
    {
        const string expected = $"class C\n{{\n    int _x;\n}}\n\n#pragma warning restore CS0169{ByteOrderMark}";

        AssertRuleResult(expected);

        foreach (var whitespace in _lineEndWhitespace)
        {
            AssertRuleResult($"{expected}{ShowWhitespace(whitespace)}", expected);
        }
    }

    /// <summary>
    /// Verifies that the whitespace at the end of a directive's line that ends the file without a line break is removed and that no
    /// line break is added
    /// </summary>
    /// <param name="directive">The directive line that ends the file, without whitespace at its end</param>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    [DataRow("#pragma warning restore CS0169", DisplayName = "Token")]
    [DataRow("#warning a", DisplayName = "Message")]
    [DataRow("#pragma foo bar", DisplayName = "Skipped text")]
    [DataRow("#pragma warning restore CS0169 // c", DisplayName = "Comment")]
    [DataRow("#pragma foo \"a", DisplayName = "String that is not closed")]
    public void WhitespaceBehindADirectiveThatEndsTheFileWithoutALineBreakIsRemoved(string directive)
    {
        const string code = "class C\n{\n    int _x;\n}\n\n";

        foreach (var whitespace in _lineEndWhitespace)
        {
            AssertRuleResult($"{code}{directive}{ShowWhitespace(whitespace)}", $"{code}{directive}");
        }
    }

    /// <summary>
    /// Verifies that a directive that ends the file loses the whitespace at the end of its line and the blank lines behind it
    /// together with its line break
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-007")]
    [Requirement("FMT-CLEAN-011")]
    public void DirectiveThatEndsTheFileLosesItsWhitespaceAndItsLineBreak()
    {
        const string input = "class C\n{\n    int _x;\n}\n\n#pragma warning restore CS0169···\n··\n\n";
        const string expected = "class C\n{\n    int _x;\n}\n\n#pragma warning restore CS0169";

        AssertRuleResult(ShowWhitespace(input), expected);
    }

    /// <summary>
    /// Verifies that a file that holds nothing but directives loses the whitespace at the end of each line and the blank lines
    /// behind the last directive, and that every directive but the last one keeps its line break
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-007")]
    [Requirement("FMT-CLEAN-011")]
    public void FileOfDirectivesOnlyLosesTheWhitespaceBehindEachDirective()
    {
        const string input = "#pragma warning restore CS0169···\n#nullable enable // c→\n#warning a·\n\n\n";
        const string expected = "#pragma warning restore CS0169\n#nullable enable // c\n#warning a";

        AssertRuleResult(ShowWhitespace(input), expected);
    }

    /// <summary>
    /// Verifies that the blank lines behind the last directive of a file that holds nothing but directives are removed together
    /// with the directive's line break, and that the blank line between two directives stays
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-007")]
    public void BlankLinesBehindTheLastDirectiveOfAFileOfDirectivesOnlyAreRemoved()
    {
        const string input = "#nullable enable\n\n#pragma warning restore CS1591\n\n\n";
        const string expected = "#nullable enable\n\n#pragma warning restore CS1591";

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that lines that only look like directives keep the whitespace at their end inside a raw string literal and a
    /// verbatim string literal, and lose it inside a block comment, like every other line of the comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-004")]
    [Requirement("FMT-CLEAN-011")]
    [Requirement("FMT-CLEAN-012")]
    public void LinesThatOnlyLookLikeDirectivesFollowTheLiteralOrCommentThatHoldsThem()
    {
        const string input = "class C\n"
                             + "{\n"
                             + "    /* a\n"
                             + "#pragma warning disable CS0169···\n"
                             + "    b */\n"
                             + "    string _raw = \"\"\"\n"
                             + "                  #pragma foo bar···\n"
                             + "                  #warning a // b→\n"
                             + "                  \"\"\";\n"
                             + "    string _verbatim = @\"a\n"
                             + "#nullable enable···\n"
                             + "\";\n"
                             + "}";

        AssertRuleResult(ShowWhitespace(input),
                         ShowWhitespace(input.Replace("CS0169···", "CS0169", StringComparison.Ordinal)));
    }

    /// <summary>
    /// Verifies that the cleanup phase alone removes the whitespace at the end of a directive's line: the preparation phase turns a
    /// tab behind the last token into four spaces and keeps a tab at the end of a message and of a string that is not closed, every
    /// phase up to the cleanup phase keeps the whitespace, and the output of the cleanup phase holds none of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-011")]
    [Requirement("FMT-TAB-002")]
    [Requirement("FMT-TAB-003")]
    public void EveryPhaseInFrontOfTheCleanupPhaseKeepsTheWhitespace()
    {
        const string input = """
                             class C
                             {
                             #pragma warning disable CS0169→
                             #warning a→
                             #nullable enable // c···
                             #pragma foo bar···
                             #pragma foo "a→
                                 int _x;
                             }
                             """;
        string[] keptLines = [
                                 "#pragma warning disable CS0169····",
                                 "#warning a→",
                                 "#nullable enable // c···",
                                 "#pragma foo bar···",
                                 "#pragma foo \"a→"
                             ];
        string[] cleanedLines = ["#pragma warning disable CS0169", "#warning a", "#nullable enable // c", "#pragma foo bar", "#pragma foo \"a"];

        foreach (var endOfLine in _lineEndings)
        {
            var phases = ObservedPipeline.Run(NormalizeLineEndings(ShowWhitespace(input), endOfLine), endOfLine);

            Assert.AreEqual(CleanupPhaseName, phases[^1].Name, "The cleanup phase must be the last phase.");

            foreach (var phase in phases)
            {
                var expected = phase.Name == CleanupPhaseName ? cleanedLines : keptLines;
                var actual = phase.Output.ToFullString()
                                         .Split(endOfLine)
                                         .Where(line => line.StartsWith('#'))
                                         .Select(MarkWhitespace);

                Assert.AreEqual(string.Join('|', expected.Select(line => MarkWhitespace(ShowWhitespace(line)))),
                                string.Join('|', actual),
                                $"Unexpected directive lines in the output of {phase.Name} under {DescribeLineEnding(endOfLine)} line endings.");
            }
        }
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
    /// Writes every space of the text as <c>·</c> and every tab as <c>→</c>, for an assertion message
    /// </summary>
    /// <param name="text">The text</param>
    /// <returns>The text with visible whitespace</returns>
    private static string MarkWhitespace(string text)
    {
        return text.Replace(' ', '·')
                   .Replace('\t', '→');
    }

    /// <summary>
    /// Asserts that the formatter removes every kind of whitespace at the end of a directive's line inside a class
    /// </summary>
    /// <param name="directive">The directive line, without whitespace at its end</param>
    private static void AssertWhitespaceBehindAPragmaInAClassIsRemoved(string directive)
    {
        const string front = "class C\n{\n";
        const string behind = "\n    int x;\n}";

        foreach (var whitespace in _lineEndWhitespace)
        {
            AssertRuleResult($"{front}{directive}{ShowWhitespace(whitespace)}{behind}", $"{front}{directive}{behind}");
        }
    }

    /// <summary>
    /// Asserts that the formatter removes every kind of whitespace at the end of a directive's line in front of a class
    /// </summary>
    /// <param name="directive">The directive line, without whitespace at its end</param>
    private static void AssertWhitespaceBehindADirectiveInFrontOfAClassIsRemoved(string directive)
    {
        const string code = "\n\nclass C\n{\n    int x;\n}";

        foreach (var whitespace in _lineEndWhitespace)
        {
            AssertRuleResult($"{directive}{ShowWhitespace(whitespace)}{code}", $"{directive}{code}");
        }
    }

    /// <summary>
    /// Asserts that the formatter removes every kind of whitespace at the end of a directive's line in a branch the build does not compile, and
    /// at the end of the disabled text behind it
    /// </summary>
    /// <param name="directive">The directive line, without whitespace at its end</param>
    private static void AssertWhitespaceBehindAnInactiveDirectiveIsRemoved(string directive)
    {
        const string front = "class C\n{\n#if NEVER\n";
        const string behind = "\n    disabled   \n#endif\n    int x;\n}";
        const string cleanedBehind = "\n    disabled\n#endif\n    int x;\n}";

        foreach (var whitespace in _lineEndWhitespace)
        {
            AssertRuleResult($"{front}{directive}{ShowWhitespace(whitespace)}{behind}", $"{front}{directive}{cleanedBehind}");
        }
    }

    #endregion // Methods
}
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Formatter.Test.Helpers;

/// <summary>
/// Base class for formatter tests with string assertions
/// </summary>
public abstract class FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The reason the formatter gives for a comment inside a variable declaration (FMT-UNSUP-004)
    /// </summary>
    protected const string VariableDeclarationCommentReason = "a comment between a variable declaration's own tokens";

    /// <summary>
    /// The reason the formatter gives for a comment or directive between a conditional operator and its branch (FMT-UNSUP-008)
    /// </summary>
    protected const string ConditionalOperatorCommentReason = "a comment or directive between a conditional operator and its branch";

    /// <summary>
    /// The reason the formatter gives for a comment or directive between a list element and the comma behind it (FMT-UNSUP-009)
    /// </summary>
    protected const string ListSeparatorCommentReason = "a comment or directive between a list element and the comma behind it";

    /// <summary>
    /// The reason the formatter gives for a directive inside a field declaration with several declarators (FMT-UNSUP-010)
    /// </summary>
    protected const string FieldDeclarationDirectiveReason = "a directive inside a field declaration with several declarators";

    /// <summary>
    /// The reason the formatter gives for a comment or directive between a binary operator and its right operand (FMT-UNSUP-011)
    /// </summary>
    protected const string BinaryOperatorCommentReason = "a comment or directive between a binary operator and its right operand";

    /// <summary>
    /// The reason the formatter gives for a comment or directive between the arrow of an expression body and its expression
    /// (FMT-UNSUP-012)
    /// </summary>
    protected const string ExpressionBodyArrowCommentReason = "a comment or directive between the arrow of an expression body and its expression";

    /// <summary>
    /// The reason the formatter gives for a comment or directive between the arrow of an expression body and the code in front of it
    /// (FMT-UNSUP-013)
    /// </summary>
    protected const string ExpressionBodyArrowLeadingCommentReason = "a comment or directive between the arrow of an expression body and the code in front of it";

    /// <summary>
    /// The reason the formatter gives for a comment or directive in front of an argument list, an element access, or a
    /// null-forgiving operator, or between the <c>?</c> and the <c>[</c> of a conditional element access (FMT-UNSUP-014)
    /// </summary>
    protected const string AttachedPartCommentReason = "a comment or directive in front of an argument list, an element access, or a null-forgiving operator";

    /// <summary>
    /// The reason the formatter gives for a comment or directive between two tokens of a <c>?.</c>, <c>!.</c>, or <c>!?.</c>
    /// operator (FMT-UNSUP-015)
    /// </summary>
    protected const string LinkOperatorCommentReason = "a comment or directive inside a ?. or !. operator";

    /// <summary>
    /// The reason the formatter gives for a comment or directive between the <c>.</c> of a member access or a member binding and
    /// its member name (FMT-UNSUP-016)
    /// </summary>
    protected const string LinkDotNameCommentReason = "a comment or directive between a . and its member name";

    /// <summary>
    /// The reason the formatter gives for a comment or directive between <c>return</c>, <c>throw</c>, <c>await</c>, or <c>new</c> and what follows it (FMT-UNSUP-017)
    /// </summary>
    protected const string KeywordOperandCommentReason = "a comment or directive between return, throw, await, or new and what follows it";

    /// <summary>
    /// The reason the formatter gives for a comment or directive between the <c>is</c> of a pattern match and its pattern (FMT-UNSUP-017)
    /// </summary>
    protected const string IsPatternCommentReason = "a comment or directive between is and its pattern";

    /// <summary>
    /// The reason the formatter gives for a comment or directive between <c>and</c>, <c>or</c>, or <c>not</c> and its pattern (FMT-UNSUP-017)
    /// </summary>
    protected const string PatternCombinatorCommentReason = "a comment or directive between and, or, or not and its pattern";

    /// <summary>
    /// The reason the formatter gives for a comment or directive in front of the <c>when</c> of a switch arm (FMT-UNSUP-017)
    /// </summary>
    protected const string SwitchArmWhenCommentReason = "a comment or directive in front of the when of a switch arm";

    /// <summary>
    /// The reason the formatter gives for a comment or directive in front of the <c>=&gt;</c> of a switch arm (FMT-UNSUP-017)
    /// </summary>
    protected const string SwitchArmArrowCommentReason = "a comment or directive in front of the => of a switch arm";

    /// <summary>
    /// The reason the formatter gives for a comment or directive in front of the <c>:</c> of a base list (FMT-UNSUP-017)
    /// </summary>
    protected const string BaseListCommentReason = "a comment or directive in front of the : of a base list";

    /// <summary>
    /// The reason the formatter gives for a comment or directive behind a modifier (FMT-UNSUP-017)
    /// </summary>
    protected const string ModifierCommentReason = "a comment or directive behind a modifier";

    /// <summary>
    /// The reason the formatter gives for a comment or directive in front of the <c>when</c> of a catch clause (FMT-UNSUP-017)
    /// </summary>
    protected const string CatchFilterCommentReason = "a comment or directive in front of the when of a catch clause";

    /// <summary>
    /// The reason the formatter gives for a comment or directive behind a <c>;</c> of a <c>for</c> header (FMT-UNSUP-017)
    /// </summary>
    protected const string ForHeaderCommentReason = "a comment or directive behind a ; of a for header";

    /// <summary>
    /// The reason the formatter gives for a comment or directive behind the <c>in</c> of a <c>foreach</c> statement (FMT-UNSUP-017)
    /// </summary>
    protected const string ForEachExpressionCommentReason = "a comment or directive behind the in of a foreach statement";

    /// <summary>
    /// The reason the formatter gives for a comment or directive in front of the <c>in</c> of a <c>foreach</c> statement
    /// (FMT-UNSUP-017)
    /// </summary>
    protected const string ForEachInCommentReason = "a comment or directive in front of the in of a foreach statement";

    /// <summary>
    /// The reason the formatter gives for a comment or directive between <c>stackalloc</c> and what follows it (FMT-UNSUP-017)
    /// </summary>
    protected const string StackallocCommentReason = "a comment or directive between stackalloc and what follows it";

    /// <summary>
    /// The reason the formatter gives for a comment or directive next to a keyword of a query clause (FMT-UNSUP-017)
    /// </summary>
    protected const string QueryKeywordCommentReason = "a comment or directive next to a keyword of a query clause";

    /// <summary>
    /// The reason the formatter gives for a comment or directive between a relational pattern's operator and its value
    /// (FMT-UNSUP-017)
    /// </summary>
    protected const string RelationalPatternCommentReason = "a comment or directive between a relational pattern's operator and its value";

    /// <summary>
    /// The reason the formatter gives for a comment or directive between a prefix operator and its operand (FMT-UNSUP-017)
    /// </summary>
    protected const string PrefixOperatorCommentReason = "a comment or directive between a prefix operator and its operand";

    /// <summary>
    /// The reason the formatter gives for a comment or directive in front of a postfix <c>++</c> or <c>--</c> (FMT-UNSUP-017)
    /// </summary>
    protected const string PostfixOperatorCommentReason = "a comment or directive in front of a postfix ++ or --";

    /// <summary>
    /// The reason the formatter gives for a comment in front of the <c>;</c> of a statement (FMT-UNSUP-017)
    /// </summary>
    protected const string StatementSemicolonCommentReason = "a comment in front of the ; of a statement";

    /// <summary>
    /// The reason the formatter gives for a comment in front of the <c>;</c> of the expression body of a method, a constructor, a
    /// finalizer, an operator, or a conversion operator (FMT-UNSUP-017)
    /// </summary>
    protected const string ExpressionBodySemicolonCommentReason = "a comment in front of the ; of the expression body of a method, a constructor, a finalizer, or an operator";

    /// <summary>
    /// The reason the formatter gives for a comment in front of the <c>;</c> of a declaration or a directive (FMT-UNSUP-017)
    /// </summary>
    protected const string DeclarationSemicolonCommentReason = "a comment in front of the ; of a declaration or a directive";

    /// <summary>
    /// The reason the formatter gives for a comment or directive between the keywords of a <c>yield</c> or a <c>goto</c> statement
    /// (FMT-UNSUP-017)
    /// </summary>
    protected const string StatementHeadKeywordCommentReason = "a comment or directive between the keywords of yield return, yield break, goto case, or goto default";

    /// <summary>
    /// The reason the formatter gives for a comment or directive in front of the label or the value of a <c>goto</c> statement
    /// (FMT-UNSUP-017)
    /// </summary>
    protected const string GotoTargetCommentReason = "a comment or directive in front of the label or the value of a goto statement";

    /// <summary>
    /// The reason the formatter gives for a comment or directive between the keywords of a directive's head, or in front of the
    /// name of a using alias (FMT-UNSUP-017)
    /// </summary>
    protected const string DirectiveHeadKeywordCommentReason = "a comment or directive between the keywords of extern alias, global using, using static, or using unsafe, or in front of the name of a using alias";

    /// <summary>
    /// The reason the formatter gives for a comment or directive in front of the name of an extern alias or a using directive
    /// (FMT-UNSUP-017)
    /// </summary>
    protected const string DirectiveNameCommentReason = "a comment or directive in front of the name of an extern alias or a using directive";

    /// <summary>
    /// The reason the formatter gives for a comment or directive next to the <c>..</c> of a range (FMT-UNSUP-017)
    /// </summary>
    protected const string RangeOperatorCommentReason = "a comment or directive next to the .. of a range";

    /// <summary>
    /// The reason the formatter gives for a comment or directive behind the <c>..</c> of a spread element or a slice pattern
    /// (FMT-UNSUP-017)
    /// </summary>
    protected const string SpreadOrSliceCommentReason = "a comment or directive behind the .. of a spread element or a slice pattern";

    /// <summary>
    /// The reason the formatter gives for a comment or directive next to the <c>.</c> or <c>::</c> of a name (FMT-UNSUP-017)
    /// </summary>
    protected const string NameSeparatorCommentReason = "a comment or directive next to the . or :: of a name";

    /// <summary>
    /// The reason the formatter gives for a comment or directive in front of the <c>[</c> of an array rank specifier
    /// (FMT-UNSUP-017)
    /// </summary>
    protected const string ArrayRankSpecifierCommentReason = "a comment or directive in front of the [ of an array rank specifier";

    /// <summary>
    /// The reason the formatter gives for a comment or directive in front of the <c>?</c> of a nullable type (FMT-UNSUP-017)
    /// </summary>
    protected const string NullableTypeQuestionMarkCommentReason = "a comment or directive in front of the ? of a nullable type";

    /// <summary>
    /// The reason the formatter gives for a comment or directive in front of the <c>*</c> of a pointer type (FMT-UNSUP-017)
    /// </summary>
    protected const string PointerTypeAsteriskCommentReason = "a comment or directive in front of the * of a pointer type";

    /// <summary>
    /// The reason the formatter gives for a comment or directive in front of the <c>&lt;</c> of a type argument list (FMT-UNSUP-017)
    /// </summary>
    protected const string TypeArgumentListOpenBracketCommentReason = "a comment or directive in front of the < of a type argument list";

    /// <summary>
    /// The reason the formatter gives for a comment or directive between a cast and its operand (FMT-UNSUP-017)
    /// </summary>
    protected const string CastCommentReason = "a comment or directive between a cast and its operand";

    /// <summary>
    /// The reason the formatter gives for a comment or directive behind the <c>=&gt;</c> of a lambda (FMT-UNSUP-017)
    /// </summary>
    protected const string LambdaArrowCommentReason = "a comment or directive behind the => of a lambda";

    /// <summary>
    /// The reason the formatter gives for a comment or directive in front of the <c>=&gt;</c> of a lambda, behind the last token
    /// of its parameter list (FMT-UNSUP-017)
    /// </summary>
    protected const string LambdaParameterListCommentReason = "a comment or directive in front of the => of a lambda";

    /// <summary>
    /// The reason the formatter gives for a comment or directive in front of <c>with</c> (FMT-UNSUP-017)
    /// </summary>
    protected const string WithCommentReason = "a comment or directive in front of with";

    /// <summary>
    /// The reason the formatter gives for a comment or directive in front of or behind the <c>=</c> of an anonymous-object member (FMT-UNSUP-017)
    /// </summary>
    protected const string AnonymousMemberEqualsCommentReason = "a comment or directive in front of or behind the = of an anonymous-object member";

    /// <summary>
    /// The reason the formatter gives for a comment or directive in front of or behind the <c>=</c> of a <c>let</c> clause (FMT-UNSUP-017)
    /// </summary>
    protected const string LetClauseEqualsCommentReason = "a comment or directive in front of or behind the = of a let clause";

    /// <summary>
    /// The reason the formatter gives for a comment or directive between a declaration's type and its name (FMT-UNSUP-017)
    /// </summary>
    protected const string DeclarationTypeNameCommentReason = "a comment or directive between a declaration's type and its name";

    /// <summary>
    /// The reason the formatter gives for a comment or directive behind the <c>delegate</c>, <c>event</c>, <c>implicit</c>,
    /// <c>explicit</c>, <c>operator</c>, or <c>checked</c> keyword of a declaration's head (FMT-UNSUP-017)
    /// </summary>
    protected const string DeclarationHeadKeywordCommentReason = "a comment or directive behind delegate, event, implicit, explicit, operator, or checked in a declaration";

    /// <summary>
    /// The reason the formatter gives for a comment or directive between an indexer's <c>this</c> and the <c>[</c> of its parameter
    /// list (FMT-UNSUP-017)
    /// </summary>
    protected const string IndexerBracketCommentReason = "a comment or directive between this and the [ of an indexer";

    /// <summary>
    /// The reason the formatter gives for a comment or directive in front of the <c>(</c> of a parameter list (FMT-UNSUP-017)
    /// </summary>
    protected const string ParameterListOpenParenCommentReason = "a comment or directive in front of the ( of a parameter list";

    /// <summary>
    /// The reason the formatter gives for a comment or directive inside a list of omitted type arguments (FMT-UNSUP-018)
    /// </summary>
    protected const string OmittedTypeArgumentCommentReason = "a comment or directive inside a list of omitted type arguments";

    /// <summary>
    /// The reason the formatter gives for a comment or directive behind an assignment operator or the <c>=</c> of a declaration
    /// (FMT-UNSUP-020)
    /// </summary>
    protected const string AssignmentCommentReason = "a comment or directive behind an assignment operator or the = of a declaration";

    /// <summary>
    /// The reason the formatter gives for a comment or directive behind the <c>=&gt;</c> of a switch arm (FMT-UNSUP-021)
    /// </summary>
    protected const string SwitchArmExpressionCommentReason = "a comment or directive behind the => of a switch arm";

    /// <summary>
    /// The reason the formatter gives for a comment or directive behind the <c>=</c> of an attribute argument or a using alias
    /// (FMT-UNSUP-022)
    /// </summary>
    protected const string NameEqualsCommentReason = "a comment or directive behind the = of an attribute argument or a using alias";

    /// <summary>
    /// The reason the formatter gives for a region directive inside a member (FMT-UNSUP-023)
    /// </summary>
    protected const string RegionInsideMemberReason = "a region directive inside a member";

    /// <summary>
    /// The reason the formatter gives for a comment or directive inside a declaration's type (FMT-UNSUP-024)
    /// </summary>
    protected const string DeclarationTypeCommentReason = "a comment or directive inside a declaration's type";

    /// <summary>
    /// The reason the formatter gives for a comment or directive in front of the opening brace of an accessor list (FMT-UNSUP-025)
    /// </summary>
    protected const string AccessorListGapCommentReason = "a comment or directive in front of the { of an accessor list";

    /// <summary>
    /// The reason the formatter gives for code on the line on which a comment that spans several lines ends, behind the comment
    /// (FMT-UNSUP-026)
    /// </summary>
    protected const string CommentClosingLineCodeReason = "code behind the closing line of a comment that spans several lines";

    /// <summary>
    /// The reason the formatter gives for text the parser skips (FMT-UNSUP-027)
    /// </summary>
    protected const string SkippedTextReason = "text the parser skips";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The line endings every fixture is exercised against. Running both LF and CRLF makes
    /// line-ending–sensitive offset and width calculations a standard, always-on dimension of the
    /// suite rather than a one-off per bug
    /// </summary>
    protected static readonly string[] _lineEndings = ["\n", "\r\n"];

    #endregion // Fields

    #region Properties

    /// <summary>
    /// Test context for the current test. Declared once here, so every formatter test class uses this property
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Starts the phase-level stability check of the current test
    /// </summary>
    [TestInitialize]
    public void BeginPhaseStabilityCheck()
    {
        PhaseStabilityCheck.BeginTest();
    }

    /// <summary>
    /// Ends the phase-level stability check of the current test
    /// </summary>
    [TestCleanup]
    public void EndPhaseStabilityCheck()
    {
        PhaseStabilityCheck.EndTest();
    }

    /// <summary>
    /// Applies the formatter rule and verifies both first-pass and second-pass results under both
    /// LF and CRLF line endings, and that no phase of the pipeline, run alone, changes the final output
    /// </summary>
    /// <param name="input">The input source text</param>
    /// <param name="expected">The expected formatted output, or <see langword="null"/> when the input is already formatted</param>
    /// <param name="parseOptions">The parse options to use, or <see langword="null"/> for the defaults</param>
    /// <param name="maximumLineLength">The maximum line length the input is formatted with</param>
    protected static void AssertRuleResult(string input,
                                           string expected = null,
                                           CSharpParseOptions parseOptions = null,
                                           int maximumLineLength = FormatterPass.DefaultMaximumLineLength)
    {
        foreach (var endOfLine in _lineEndings)
        {
            AssertRuleResult(input, expected, endOfLine, parseOptions, maximumLineLength);
        }
    }

    /// <summary>
    /// Formats the input once and verifies, under both LF and CRLF line endings, that a second pass leaves the output
    /// of the first pass unchanged and that no phase of the pipeline, run alone, changes that output. Used where a
    /// requirement leaves the exact output open but the result must still be a fixed point of the formatter
    /// </summary>
    /// <param name="input">The input source text</param>
    /// <param name="parseOptions">The parse options to use, or <see langword="null"/> for the defaults</param>
    protected static void AssertSecondPassIsStable(string input, CSharpParseOptions parseOptions = null)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var endingName = DescribeLineEnding(endOfLine);
            var firstPass = FormatterPass.Format(NormalizeLineEndings(input, endOfLine), endOfLine, parseOptions);

            AssertUsesLineEnding(firstPass, endOfLine);

            var secondPass = FormatterPass.Format(firstPass, endOfLine, parseOptions);

            Assert.AreEqual(firstPass, secondPass, $"Formatter is not idempotent under {endingName} line endings.");

            PhaseStabilityCheck.Verify(secondPass, endOfLine, parseOptions);
        }
    }

    /// <summary>
    /// Formats the input once under LF and CRLF line endings and verifies only whether the line above each named line of
    /// the output is blank, then verifies that a second pass is stable as <see cref="AssertSecondPassIsStable"/> does.
    /// Used where a requirement decides the blank lines of a fixture but no requirement decides the columns of its lines
    /// </summary>
    /// <param name="input">The input source text</param>
    /// <param name="expectations">For each line, identified as the first output line whose text without leading whitespace starts with <c>LineStart</c>, whether the line above it is blank</param>
    protected static void AssertBlankLinesAbove(string input, params (string LineStart, bool IsBlankAbove)[] expectations)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var endingName = DescribeLineEnding(endOfLine);
            var output = FormatterPass.Format(NormalizeLineEndings(input, endOfLine), endOfLine, null);
            var lines = output.Split(endOfLine);

            foreach (var (lineStart, isBlankAbove) in expectations)
            {
                var index = Array.FindIndex(lines, line => line.TrimStart().StartsWith(lineStart, StringComparison.Ordinal));

                Assert.IsGreaterThan(0,
                                     index,
                                     $"The output under {endingName} line endings has no line starting with '{lineStart}' below its first line:{Environment.NewLine}{output}");
                Assert.AreEqual(isBlankAbove,
                                string.IsNullOrWhiteSpace(lines[index - 1]),
                                $"Unexpected blank line state above '{lineStart}' under {endingName} line endings:{Environment.NewLine}{output}");
            }
        }

        AssertSecondPassIsStable(input);
    }

    /// <summary>
    /// Formats the input once through the formatting pipeline exactly as every assertion of this base does: the input is
    /// normalized to the requested line ending and parsed with the given parse options, the formatter must not refuse it as
    /// unsupported, and every phase's tree has to parse back to itself (FMT-PIPE-021). Used where a test asserts only a property of the output rather than its exact text;
    /// a test that knows the exact output uses <see cref="AssertRuleResult(string, string, CSharpParseOptions, int)"/>, and one
    /// that needs only a fixed point uses <see cref="AssertSecondPassIsStable"/>
    /// </summary>
    /// <param name="input">The input source text</param>
    /// <param name="endOfLine">The end-of-line sequence to format with</param>
    /// <param name="parseOptions">The parse options to use, or <see langword="null"/> for the defaults</param>
    /// <returns>The formatted source text</returns>
    protected static string FormatWithPipeline(string input, string endOfLine, CSharpParseOptions parseOptions = null)
    {
        return FormatterPass.Format(NormalizeLineEndings(input, endOfLine), endOfLine, parseOptions);
    }

    /// <summary>
    /// Formats the input under LF and CRLF line endings and verifies that the output is a fixed point of the formatter and still
    /// holds a line break between the given texts: one line of the output ends with <paramref name="front"/>, and the next one
    /// starts with <paramref name="behind"/>
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="front">The text at the end of the line in front of the line break</param>
    /// <param name="behind">The text at the start of the line behind the line break</param>
    /// <param name="parseOptions">The parse options to use, or <see langword="null"/> for the defaults</param>
    protected static void AssertLineBreakIsKept(string input, string front, string behind, CSharpParseOptions parseOptions = null)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var output = FormatWithPipeline(input, endOfLine, parseOptions);
            var lines = output.Split(endOfLine);
            var index = Array.FindIndex(lines, line => line.TrimEnd().EndsWith(front, StringComparison.Ordinal));

            Assert.IsGreaterThanOrEqualTo(0,
                                          index,
                                          $"A line must end with '{front}' under {DescribeLineEnding(endOfLine)} line endings:{endOfLine}{output}");
            Assert.IsLessThan(lines.Length - 1, index);
            Assert.IsTrue(lines[index + 1].TrimStart().StartsWith(behind, StringComparison.Ordinal),
                          $"The line behind '{front}' must start with '{behind}' under {DescribeLineEnding(endOfLine)} line endings:{endOfLine}{output}");
        }

        AssertSecondPassIsStable(input, parseOptions);
    }

    /// <summary>
    /// Returns the span of the given occurrence of a shape's text in a source text
    /// </summary>
    /// <param name="text">The source text</param>
    /// <param name="shapeText">The text of the shape</param>
    /// <param name="occurrence">The zero-based occurrence</param>
    /// <returns>The span of the shape</returns>
    protected static TextSpan GetShapeSpan(string text, string shapeText, int occurrence = 0)
    {
        var index = -1;

        for (var current = 0; current <= occurrence; current++)
        {
            index = text.IndexOf(shapeText, index + 1, StringComparison.Ordinal);

            Assert.IsGreaterThanOrEqualTo(0, index, $"The text '{shapeText}' must occur in the input.");
        }

        return new TextSpan(index, shapeText.Length);
    }

    /// <summary>
    /// Asserts that a reported location is the span of the given occurrence of a shape's text: it starts where the shape starts,
    /// and its text is the shape's text, apart from a line break a single-line comment ends with
    /// </summary>
    /// <param name="location">The reported location</param>
    /// <param name="text">The source text</param>
    /// <param name="shapeText">The text of the shape</param>
    /// <param name="occurrence">The zero-based occurrence</param>
    /// <param name="endingName">The name of the line ending the text uses, for the message</param>
    protected static void AssertLocationIsShape(Location location, string text, string shapeText, int occurrence, string endingName)
    {
        var expected = GetShapeSpan(text, shapeText, occurrence);

        Assert.AreEqual(expected.Start,
                        location.SourceSpan.Start,
                        $"The location must start where the shape starts under {endingName} line endings.");
        Assert.AreEqual(shapeText,
                        text.Substring(location.SourceSpan.Start, location.SourceSpan.Length).TrimEnd('\r', '\n', '\u0085', '\u2028', '\u2029'),
                        $"The location must cover the shape under {endingName} line endings.");
    }

    /// <summary>
    /// Rewrites every line break in the given text to the requested end-of-line sequence
    /// </summary>
    /// <param name="text">The text to normalize</param>
    /// <param name="endOfLine">The target end-of-line sequence</param>
    /// <returns>The text using the requested line endings</returns>
    protected static string NormalizeLineEndings(string text, string endOfLine)
    {
        var lineFeedOnly = text.Replace("\r\n", "\n");

        return endOfLine == "\n" ? lineFeedOnly : lineFeedOnly.Replace("\n", endOfLine);
    }

    /// <summary>
    /// Verifies that the given text uses the requested end-of-line sequence for every line break
    /// </summary>
    /// <param name="text">The formatted text to inspect</param>
    /// <param name="endOfLine">The end-of-line sequence every line break must use</param>
    protected static void AssertUsesLineEnding(string text, string endOfLine)
    {
        if (endOfLine == "\n")
        {
            Assert.IsFalse(text.Contains('\r'), "Formatted output must not contain a carriage return when LF line endings are requested.");
        }
        else
        {
            var withoutCrlf = text.Replace("\r\n", string.Empty);

            Assert.IsFalse(withoutCrlf.Contains('\n') || withoutCrlf.Contains('\r'), "Formatted output must use CRLF for every line break.");
        }
    }

    /// <summary>
    /// Returns a short, human-readable name for the given end-of-line sequence
    /// </summary>
    /// <param name="endOfLine">The end-of-line sequence</param>
    /// <returns><c>LF</c> or <c>CRLF</c></returns>
    protected static string DescribeLineEnding(string endOfLine)
    {
        return endOfLine == "\n" ? "LF" : "CRLF";
    }

    /// <summary>
    /// Formats the input with <see cref="ReihitsuFormatter.FormatSyntaxTree"/> under LF and CRLF line endings and verifies that
    /// the formatter refuses it as unsupported: the output is the input unchanged, and the result names the reason of
    /// FMT-UNSUP-004 and the span of the shape, which is the given occurrence of <paramref name="shapeText"/> in the input
    /// </summary>
    /// <param name="input">The input source text</param>
    /// <param name="shapeText">The text of the unsupported shape the formatter has to report, such as the comment</param>
    /// <param name="occurrence">The zero-based occurrence of <paramref name="shapeText"/> in the input that is reported</param>
    /// <param name="parseOptions">The parse options to use, or <see langword="null"/> for the defaults</param>
    protected void AssertUnsupported(string input, string shapeText, int occurrence = 0, CSharpParseOptions parseOptions = null)
    {
        AssertUnsupportedFor(VariableDeclarationCommentReason, input, shapeText, occurrence, parseOptions);
    }

    /// <summary>
    /// Formats the input with <see cref="ReihitsuFormatter.FormatSyntaxTree"/> under LF and CRLF line endings and verifies that
    /// the formatter refuses it as unsupported: the output is the input unchanged, and the result names the given reason and the
    /// span of the shape, which is the given occurrence of <paramref name="shapeText"/> in the input
    /// </summary>
    /// <param name="reason">The reason the formatter has to give</param>
    /// <param name="input">The input source text</param>
    /// <param name="shapeText">The text of the unsupported shape the formatter has to report, such as the comment</param>
    /// <param name="occurrence">The zero-based occurrence of <paramref name="shapeText"/> in the input that is reported</param>
    /// <param name="parseOptions">The parse options to use, or <see langword="null"/> for the defaults</param>
    protected void AssertUnsupportedFor(string reason, string input, string shapeText, int occurrence = 0, CSharpParseOptions parseOptions = null)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var endingName = DescribeLineEnding(endOfLine);
            var text = NormalizeLineEndings(input, endOfLine);
            var tree = CSharpSyntaxTree.ParseText(text, parseOptions, cancellationToken: TestContext.CancellationToken);

            var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken);

            Assert.AreEqual(text,
                            result.Output.GetText(TestContext.CancellationToken).ToString(),
                            $"The formatter must return a refused input unchanged under {endingName} line endings.");
            Assert.IsNotNull(result.Unsupported, $"The formatter must report the input as unsupported under {endingName} line endings.");
            Assert.AreEqual(reason, result.Unsupported.Reason);
            Assert.AreSame(tree, result.Unsupported.Location.SourceTree, "The location must be in the caller's syntax tree.");
            AssertLocationIsShape(result.Unsupported.Location, text, NormalizeLineEndings(shapeText, endOfLine), occurrence, endingName);
        }
    }

    /// <summary>
    /// Formats the input with <see cref="ReihitsuFormatter.FormatSyntaxTree"/> under LF and CRLF line endings and verifies that
    /// the formatter does not refuse it as unsupported, and that its output is a fixed point of the formatter as
    /// <see cref="AssertSecondPassIsStable"/> verifies. A test that knows the exact output asserts it with
    /// <see cref="AssertRuleResult(string, string, CSharpParseOptions, int)"/> in addition
    /// </summary>
    /// <param name="input">The input source text</param>
    /// <param name="parseOptions">The parse options to use, or <see langword="null"/> for the defaults</param>
    protected void AssertSupported(string input, CSharpParseOptions parseOptions = null)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var tree = CSharpSyntaxTree.ParseText(NormalizeLineEndings(input, endOfLine),
                                                  parseOptions,
                                                  cancellationToken: TestContext.CancellationToken);

            var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken);

            Assert.IsNull(result.Unsupported,
                          $"The formatter must not refuse the input under {DescribeLineEnding(endOfLine)} line endings: {result.Unsupported?.Reason}");
        }

        AssertSecondPassIsStable(input, parseOptions);
    }

    /// <summary>
    /// Applies the formatter rule with the requested end-of-line sequence and parse options, and
    /// verifies that the output matches the expected text, uses the requested ending byte-for-byte,
    /// is idempotent, and that no phase of the pipeline, run alone, changes it
    /// </summary>
    /// <param name="input">The input source text</param>
    /// <param name="expected">The expected formatted output, or <see langword="null"/> when the input is already formatted</param>
    /// <param name="endOfLine">The end-of-line sequence to format with</param>
    /// <param name="parseOptions">The parse options to use, or <see langword="null"/> for the defaults</param>
    /// <param name="maximumLineLength">The maximum line length the input is formatted with</param>
    private static void AssertRuleResult(string input, string expected, string endOfLine, CSharpParseOptions parseOptions, int maximumLineLength)
    {
        var normalizedInput = NormalizeLineEndings(input, endOfLine);
        var endingName = DescribeLineEnding(endOfLine);

        if (string.IsNullOrEmpty(expected))
        {
            var actual = FormatterPass.Format(normalizedInput, endOfLine, parseOptions, maximumLineLength);

            Assert.AreEqual(normalizedInput, actual, $"Formatter changed already-formatted source under {endingName} line endings.");
            AssertUsesLineEnding(actual, endOfLine);

            PhaseStabilityCheck.Verify(actual, endOfLine, parseOptions, maximumLineLength);
        }
        else
        {
            var normalizedExpected = NormalizeLineEndings(expected, endOfLine);
            var actual = FormatterPass.Format(normalizedInput, endOfLine, parseOptions, maximumLineLength);

            Assert.AreEqual(normalizedExpected, actual, $"Formatter output mismatch under {endingName} line endings.");
            AssertUsesLineEnding(actual, endOfLine);

            var actualSecondPass = FormatterPass.Format(actual, endOfLine, parseOptions, maximumLineLength);

            Assert.AreEqual(normalizedExpected, actualSecondPass, $"Formatter is not idempotent under {endingName} line endings.");

            PhaseStabilityCheck.Verify(actualSecondPass, endOfLine, parseOptions, maximumLineLength);
        }
    }

    #endregion // Methods
}
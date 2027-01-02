using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;

namespace Reihitsu.Analyzer.Test.Shared;

/// <summary>
/// Test methods for the shared rule that a spacing rule does not report a side of its token on which the whitespace touches
/// a comment. Every test runs all spacing rules at once, except RH6025, which is about the comment itself, over each kind
/// of comment, with and without whitespace around the comment, for parsed and unparsed documentation comments, and with LF
/// and CRLF line endings
/// </summary>
[TestClass]
public class SpacingNextToCommentsTests
{
    #region Constants

    /// <summary>
    /// Marks the gap of a fixture in which the comment is written
    /// </summary>
    private const string GapMarker = "@";

    /// <summary>
    /// Marks the number of a copy in a declaration fixture, so each copy declares a type of its own
    /// </summary>
    private const string NumberMarker = "#";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The gaps with a comment that can stand on both sides of a token: it touches the tokens or is set off by spaces, tabs,
    /// or form feeds, and it is on one line or spans lines
    /// </summary>
    private static readonly string[] _delimitedCommentGaps = [
                                                                 "/* c */",
                                                                 " /* c */",
                                                                 "/* c */ ",
                                                                 " /* c */ ",
                                                                 "\t /* c */ \t",
                                                                 "\f/* c */\f",
                                                                 " \f/* c */\f ",
                                                                 "/** c */",
                                                                 " /** c */ ",
                                                                 " \f/** c */\f ",
                                                                 "/* x\n    y */",
                                                                 " /* x\n    y */ ",
                                                                 " /** x\n    y */ "
                                                             ];

    /// <summary>
    /// The gaps with a comment that only stand behind a token, because the comment ends its line
    /// </summary>
    private static readonly string[] _lineEndingCommentGaps = [
                                                                  "// c\n    ",
                                                                  " // c\n    ",
                                                                  "  // c\n    ",
                                                                  " \f// c\n    ",
                                                                  "/// c\n    ",
                                                                  " /// c\n    "
                                                              ];

    /// <summary>
    /// The gaps with a comment that only stand in front of a token, because the comment starts its line
    /// </summary>
    private static readonly string[] _lineStartingCommentGaps = ["\n    /* c */", "\n    /* c */ ", "\n    /** c */ ", " // c\n    /* c */ "];

    #endregion // Fields

    #region Tests

    /// <summary>
    /// Verifies that no spacing rule reports the whitespace, or the missing space, between a keyword or a comma and a comment
    /// behind it, and that the named rule reports the same gap when it is wrong and holds no comment
    /// </summary>
    /// <param name="diagnosticId">ID of the rule that checks the gap</param>
    /// <param name="code">Statement, or declaration when it holds <c>#</c>, with <c>@</c> in the checked gap</param>
    /// <param name="wrongGap">Whitespace the rule reports in the gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH6001", "if@(a > 0) { }", "")]
    [DataRow("RH6001", "return@(a);", "")]
    [DataRow("RH6001", "_ = a switch { 1 when@(b > 0) => 1, _ => 2 };", "")]
    [DataRow("RH6002", "Two(a,@b);", "")]
    [DataRow("RH6002", "Two(a,@b);", "  ")]
    [DataRow("RH6002", "_ = $\"{a,@5}\";", " ")]
    [DataRow("RH6005", "class C# { public static C# operator@-(C# a, C# b) => a; }", "")]
    [DataRow("RH6005", "class C# { public static explicit operator@(int, int)(C# a) => default; }", "")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyGapWithACommentBehindAKeywordOrCommaIsNotReported(string diagnosticId, string code, string wrongGap)
    {
        await AssertGapWithACommentBehindTheTokenIsNotReported(diagnosticId, code, wrongGap);
    }

    /// <summary>
    /// Verifies that no spacing rule reports the whitespace, or the missing space, between a colon and a comment behind it, and
    /// that the named rule reports the same gap when it is wrong and holds no comment
    /// </summary>
    /// <param name="diagnosticId">ID of the rule that checks the gap</param>
    /// <param name="code">Statement, or declaration when it holds <c>#</c>, with <c>@</c> in the checked gap</param>
    /// <param name="wrongGap">Whitespace the rule reports in the gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH6021", "class C# :@B;", "")]
    [DataRow("RH6021", "class C# : B { public C#() :@base(1) { } }", "")]
    [DataRow("RH6028", "class C#<T> where T :@class;", "")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyGapWithACommentBehindAColonIsNotReported(string diagnosticId, string code, string wrongGap)
    {
        await AssertGapWithACommentBehindTheTokenIsNotReported(diagnosticId, code, wrongGap);
    }

    /// <summary>
    /// Verifies that no spacing rule reports the whitespace, or the missing space, between an opening parenthesis,
    /// bracket, or brace, or the <c>new</c> of an array, and a comment behind it, and that the named rule reports the same gap
    /// when it is wrong and holds no comment
    /// </summary>
    /// <param name="diagnosticId">ID of the rule that checks the gap</param>
    /// <param name="code">Statement, or declaration when it holds <c>#</c>, with <c>@</c> in the checked gap</param>
    /// <param name="wrongGap">Whitespace the rule reports in the gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH6006", "Two(@a, b);", " ")]
    [DataRow("RH6007", "_ = v[@0];", " ")]
    [DataRow("RH6009", "class C# { int P {@get; set; } }", "")]
    [DataRow("RH6009", "_ = new int[] {@1 };", "")]
    [DataRow("RH6013", "[@System.Obsolete] class C#;", " ")]
    [DataRow("RH6022", "_ = new@[] { 1 };", " ")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyGapWithACommentBehindAnOpeningParenthesisOrBracketIsNotReported(string diagnosticId, string code, string wrongGap)
    {
        await AssertGapWithACommentBehindTheTokenIsNotReported(diagnosticId, code, wrongGap);
    }

    /// <summary>
    /// Verifies that no spacing rule reports the whitespace, or the missing space, between a member access, range, or
    /// unary operator and a comment behind it, and that the named rule reports the same gap when it is wrong and holds no
    /// comment
    /// </summary>
    /// <param name="diagnosticId">ID of the rule that checks the gap</param>
    /// <param name="code">Statement, or declaration when it holds <c>#</c>, with <c>@</c> in the checked gap</param>
    /// <param name="wrongGap">Whitespace the rule reports in the gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH6016", "_ = s.@Length;", " ")]
    [DataRow("RH6016", "_ = v?@[0];", " ")]
    [DataRow("RH6016", "_ = p->@X;", " ")]
    [DataRow("RH6016", "_ = global::@System.String.Empty;", " ")]
    [DataRow("RH6027", "_ = v[1..@2];", " ")]
    [DataRow("RH6018", "_ = -@a;", " ")]
    [DataRow("RH6019", "_ = +@a;", " ")]
    [DataRow("RH6020", "_ = *@q;", " ")]
    [DataRow("RH6020", "q = &@a;", " ")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyGapWithACommentBehindAMemberAccessRangeOrUnaryOperatorIsNotReported(string diagnosticId, string code, string wrongGap)
    {
        await AssertGapWithACommentBehindTheTokenIsNotReported(diagnosticId, code, wrongGap);
    }

    /// <summary>
    /// Verifies that no spacing rule reports the whitespace between a parenthesis or a square bracket and a comment in front of
    /// it, and that the named rule reports the same gap when it is wrong and holds no comment
    /// </summary>
    /// <param name="diagnosticId">ID of the rule that checks the gap</param>
    /// <param name="code">Statement, or declaration when it holds <c>#</c>, with <c>@</c> in the checked gap</param>
    /// <param name="wrongGap">Whitespace the rule reports in the gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH6008", "_ = v[0@];", " ")]
    [DataRow("RH6006", "Two@(a, b);", " ")]
    [DataRow("RH6006", "_ = typeof@(int);", " ")]
    [DataRow("RH6006", "class C# { void M@() { } }", " ")]
    [DataRow("RH6006", "[System.Obsolete@(\"c\")] class C#;", " ")]
    [DataRow("RH6006", "class C#<T> where T : new@() { }", " ")]
    [DataRow("RH6007", "_ = v@[0];", " ")]
    [DataRow("RH6007", "_ = new int@[1];", " ")]
    [DataRow("RH6007", "class C# { int this@[int i] => i; }", " ")]
    [DataRow("RH6014", "[System.Obsolete@] class C#;", " ")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyGapWithACommentInFrontOfAParenthesisOrSquareBracketIsNotReported(string diagnosticId, string code, string wrongGap)
    {
        await AssertGapWithACommentInFrontOfTheTokenIsNotReported(diagnosticId, code, wrongGap);
    }

    /// <summary>
    /// Verifies that no spacing rule reports the whitespace, or the missing space, between a brace or an angle bracket and a
    /// comment in front of it, and that the named rule reports the same gap when it is wrong and holds no comment
    /// </summary>
    /// <param name="diagnosticId">ID of the rule that checks the gap</param>
    /// <param name="code">Statement, or declaration when it holds <c>#</c>, with <c>@</c> in the checked gap</param>
    /// <param name="wrongGap">Whitespace the rule reports in the gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH6009", "class C# { int P@{ get; set; } }", "")]
    [DataRow("RH6009", "class C# { int M(object o) => o is C#@{ } ? 1 : 2; }", "")]
    [DataRow("RH6010", "class C# { int P { get; set;@} }", "")]
    [DataRow("RH6010", "_ = new int[] { 1@};", "")]
    [DataRow("RH6011", "_ = new List@<int>();", " ")]
    [DataRow("RH6011", "class C# { void M@<T>() { } }", " ")]
    [DataRow("RH6012", "_ = new List<int@>();", " ")]
    [DataRow("RH6012", "class C# { void M<T@>() { } }", " ")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyGapWithACommentInFrontOfABraceOrAngleBracketIsNotReported(string diagnosticId, string code, string wrongGap)
    {
        await AssertGapWithACommentInFrontOfTheTokenIsNotReported(diagnosticId, code, wrongGap);
    }

    /// <summary>
    /// Verifies that no spacing rule reports the whitespace, or the missing space, between a comma, a semicolon, or a colon and
    /// a comment in front of it, and that the named rule reports the same gap when it is wrong and holds no comment
    /// </summary>
    /// <param name="diagnosticId">ID of the rule that checks the gap</param>
    /// <param name="code">Statement, or declaration when it holds <c>#</c>, with <c>@</c> in the checked gap</param>
    /// <param name="wrongGap">Whitespace the rule reports in the gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH6002", "Two(a@, b);", " ")]
    [DataRow("RH6002", "_ = $\"{a@,5}\";", " ")]
    [DataRow("RH6003", "Two(a, b)@;", " ")]
    [DataRow("RH6021", "class C#@: B;", "")]
    [DataRow("RH6021", "class C# : B { public C#()@: base(1) { } }", "")]
    [DataRow("RH6028", "class C#<T> where T@: class;", "")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyGapWithACommentInFrontOfACommaSemicolonOrColonIsNotReported(string diagnosticId, string code, string wrongGap)
    {
        await AssertGapWithACommentInFrontOfTheTokenIsNotReported(diagnosticId, code, wrongGap);
    }

    /// <summary>
    /// Verifies that no spacing rule reports the whitespace between a member access, range, or increment operator, or the
    /// <c>?</c> of a nullable type, and a comment in front of it, and that the named rule reports the same gap when it is wrong
    /// and holds no comment
    /// </summary>
    /// <param name="diagnosticId">ID of the rule that checks the gap</param>
    /// <param name="code">Statement, or declaration when it holds <c>#</c>, with <c>@</c> in the checked gap</param>
    /// <param name="wrongGap">Whitespace the rule reports in the gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH6015", "class C# { int@? _f; }", " ")]
    [DataRow("RH6016", "_ = s@.Length;", " ")]
    [DataRow("RH6016", "_ = v@?[0];", " ")]
    [DataRow("RH6016", "_ = p@->X;", " ")]
    [DataRow("RH6016", "_ = global@::System.String.Empty;", " ")]
    [DataRow("RH6027", "_ = v[1@..2];", " ")]
    [DataRow("RH6017", "a@++;", " ")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyGapWithACommentInFrontOfAnOperatorOrNullableMarkIsNotReported(string diagnosticId, string code, string wrongGap)
    {
        await AssertGapWithACommentInFrontOfTheTokenIsNotReported(diagnosticId, code, wrongGap);
    }

    /// <summary>
    /// Verifies that no spacing rule reports the whitespace, or the missing space, between a <c>switch</c>, a <c>with</c>, or a
    /// <c>when</c> and a comment in front of it, and that RH6026 reports the same gap when it holds no comment and is not
    /// exactly one space
    /// </summary>
    /// <param name="code">Statement, or declaration when it holds <c>#</c>, with <c>@</c> in the checked gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("_ = a@switch { _ => 1 };")]
    [DataRow("_ = new S()@with { X = 1 };")]
    [DataRow("_ = a switch { (1)@when b > 0 => 1, _ => 2 };")]
    [DataRow("switch (a) { case (1)@when b > 0: break; }")]
    [DataRow("try { } catch (System.Exception)@when (b > 0) { }")]
    [Requirement("RH6026-002")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyGapWithACommentInFrontOfAKeywordIsNotReported(string code)
    {
        await AssertGapWithACommentInFrontOfTheTokenIsNotReported("RH6026", code, "  ");
    }

    /// <summary>
    /// Verifies that a comma, a colon, or an opening parenthesis, bracket, or brace with a comment behind it stays reported once
    /// when the side in front of it is wrong, whatever comment and whitespace stand behind it
    /// </summary>
    /// <param name="diagnosticId">ID of the rule that checks the token</param>
    /// <param name="code">Statement, or declaration when it holds <c>#</c>, with <c>@</c> behind the token and a wrong gap in front of it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH6002", "Two(a ,@b);")]
    [DataRow("RH6002", "_ = $\"{a ,@5}\";")]
    [DataRow("RH6006", "Two (@a, b);")]
    [DataRow("RH6007", "_ = v [@0];")]
    [DataRow("RH6009", "_ = new int[]{@1 };")]
    [DataRow("RH6021", "class C#:@B;")]
    [DataRow("RH6021", "class C# : B { public C#():@base(1) { } }")]
    [DataRow("RH6028", "class C#<T> where T:@class;")]
    [Requirement("SHARED-SPACING-002")]
    public async Task VerifySideInFrontOfPunctuationIsReportedWhenACommentIsBehindIt(string diagnosticId, string code)
    {
        await AssertReportedIds(code, [.. _delimitedCommentGaps, .. _lineEndingCommentGaps], [diagnosticId]);
    }

    /// <summary>
    /// Verifies that a member access or range operator with a comment behind it stays reported once when the side in front of it
    /// is wrong, whatever comment and whitespace stand behind it
    /// </summary>
    /// <param name="diagnosticId">ID of the rule that checks the token</param>
    /// <param name="code">Statement, or declaration when it holds <c>#</c>, with <c>@</c> behind the token and a wrong gap in front of it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH6016", "_ = s .@Length;")]
    [DataRow("RH6016", "_ = v ?@[0];")]
    [DataRow("RH6016", "_ = s ?@.Length;")]
    [DataRow("RH6016", "_ = p ->@X;")]
    [DataRow("RH6016", "_ = global ::@System.String.Empty;")]
    [DataRow("RH6027", "_ = v[1 ..@2];")]
    [Requirement("SHARED-SPACING-002")]
    public async Task VerifySideInFrontOfAMemberAccessOrRangeOperatorIsReportedWhenACommentIsBehindIt(string diagnosticId, string code)
    {
        await AssertReportedIds(code, [.. _delimitedCommentGaps, .. _lineEndingCommentGaps], [diagnosticId]);
    }

    /// <summary>
    /// Verifies that a comma, a colon, or an opening parenthesis, bracket, or brace with a comment in front of it stays reported
    /// once when the side behind it is wrong, whatever comment and whitespace stand in front of it
    /// </summary>
    /// <param name="diagnosticId">ID of the rule that checks the token</param>
    /// <param name="code">Statement, or declaration when it holds <c>#</c>, with <c>@</c> in front of the token and a wrong gap behind it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH6002", "Two(a@,b);")]
    [DataRow("RH6002", "Two(a@,  b);")]
    [DataRow("RH6002", "_ = $\"{a@, 5}\";")]
    [DataRow("RH6006", "Two@( a, b);")]
    [DataRow("RH6007", "_ = v@[ 0];")]
    [DataRow("RH6009", "_ = new int[]@{1 };")]
    [DataRow("RH6021", "class C#@:B;")]
    [DataRow("RH6021", "class C# : B { public C#()@:base(1) { } }")]
    [DataRow("RH6028", "class C#<T> where T@:class;")]
    [Requirement("SHARED-SPACING-002")]
    public async Task VerifySideBehindPunctuationIsReportedWhenACommentIsInFrontOfIt(string diagnosticId, string code)
    {
        await AssertReportedIds(code, [.. _delimitedCommentGaps, .. _lineStartingCommentGaps], [diagnosticId]);
    }

    /// <summary>
    /// Verifies that a member access or range operator with a comment in front of it stays reported once when the side behind it
    /// is wrong, whatever comment and whitespace stand in front of it
    /// </summary>
    /// <param name="diagnosticId">ID of the rule that checks the token</param>
    /// <param name="code">Statement, or declaration when it holds <c>#</c>, with <c>@</c> in front of the token and a wrong gap behind it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH6016", "_ = s@. Length;")]
    [DataRow("RH6016", "_ = v@? [0];")]
    [DataRow("RH6016", "_ = s?@. Length;")]
    [DataRow("RH6016", "_ = p@-> X;")]
    [DataRow("RH6016", "_ = global@:: System.String.Empty;")]
    [DataRow("RH6027", "_ = v[1@.. 2];")]
    [Requirement("SHARED-SPACING-002")]
    public async Task VerifySideBehindAMemberAccessOrRangeOperatorIsReportedWhenACommentIsInFrontOfIt(string diagnosticId, string code)
    {
        await AssertReportedIds(code, [.. _delimitedCommentGaps, .. _lineStartingCommentGaps], [diagnosticId]);
    }

    /// <summary>
    /// Verifies that the spacing rules that check the whitespace up to the end of the line behind their token report trailing whitespace when a
    /// comment starts the next line, because the whitespace ends at the line break
    /// </summary>
    /// <param name="diagnosticId">ID of the rule that checks the gap</param>
    /// <param name="code">Statement, or declaration when it holds <c>#</c>, with <c>@</c> in the checked gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH6006", "Two(@a, b);")]
    [DataRow("RH6007", "_ = v[@0];")]
    [DataRow("RH6013", "[@System.Obsolete] class C#;")]
    [DataRow("RH6018", "_ = -@a;")]
    [DataRow("RH6019", "_ = +@a;")]
    [DataRow("RH6020", "_ = *@q;")]
    [DataRow("RH6022", "_ = new@[] { 1 };")]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyTrailingWhitespaceIsReportedWhenACommentStartsTheNextLine(string diagnosticId, string code)
    {
        await AssertReportedIds(code, [" \n    /* c */ ", " \n    /** c */ ", " \n    // c\n    "], [diagnosticId]);
    }

    /// <summary>
    /// Verifies the requirement's example, in which no spacing rule reports a side that touches a comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-SPACING-001")]
    public async Task VerifyTheRequirementExampleIsNotReported()
    {
        const string source = """
                              class B
                              {
                              }

                              class C :/* c */ B
                              {
                                  int P/* c */{ get; set;/* c */}

                                  public static C operator/* c */-(C a, C b) => a;

                                  void M(int[] arr, string s, int a)
                                  {
                                      if/* c */(a > 0)
                                      {
                                      }

                                      M( /* c */ arr, s, a);
                                      M( // c
                                          arr, s, a);
                                      M(/* c */ arr /* c */, s, /* c */ a);
                                      M(arr /* c */ , s,/* c */a);
                                      M(arr, s, arr[0 /** c */ ]) /* c */ ;
                                      _ = s /* c */ . /* c */ Length;
                                      a /* c */ ++;
                                  }
                              }
                              """;

        foreach (var documentationMode in new[] { DocumentationMode.Diagnose, DocumentationMode.None })
        {
            var reports = await GetReportsAsync(source, documentationMode);

            Assert.IsEmpty(reports, $"Documentation mode {documentationMode}:{Environment.NewLine}{string.Join(Environment.NewLine, reports)}");
        }
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Asserts that each gap, written into the code, is reported with exactly the expected IDs, for parsed and unparsed
    /// documentation comments and with LF and CRLF line endings
    /// </summary>
    /// <param name="code">Statement, or declaration when it holds <c>#</c>, with <c>@</c> in the checked gap</param>
    /// <param name="gaps">Gaps to write into the code, one copy of the code for each</param>
    /// <param name="expectedIds">IDs of the diagnostics each copy is reported with</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task AssertReportedIds(string code, string[] gaps, string[] expectedIds)
    {
        var failures = new List<string>();

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var copies = gaps.Select((gap, index) => code.Replace(GapMarker, gap).Replace(NumberMarker, index.ToString()).Replace("\n", endOfLine))
                             .ToArray();
            var (source, spans) = CreateSource(copies, code.Contains(NumberMarker), endOfLine);

            foreach (var documentationMode in new[] { DocumentationMode.Diagnose, DocumentationMode.None })
            {
                var reports = await GetReportsAsync(source, documentationMode);

                for (var index = 0; index < copies.Length; index++)
                {
                    var (start, end) = spans[index];

                    var ids = reports.Where(report => report.Location.SourceSpan.Start >= start && report.Location.SourceSpan.Start < end)
                                     .Select(report => report.Id)
                                     .ToArray();

                    if (ids.SequenceEqual(expectedIds) == false)
                    {
                        failures.Add($"{SymbolDisplay.FormatLiteral(copies[index], true)}, documentation mode {documentationMode}: reported [{string.Join(", ", ids)}]");
                    }
                }

                Assert.IsTrue(reports.TrueForAll(report => spans.Exists(span => report.Location.SourceSpan.Start >= span.Start
                                                                                && report.Location.SourceSpan.Start < span.End)),
                              "A diagnostic is reported outside the copies.");
            }
        }

        Assert.IsEmpty(failures,
                       $"Expected [{string.Join(", ", expectedIds)}] for each copy:{Environment.NewLine}{string.Join(Environment.NewLine, failures)}");
    }

    /// <summary>
    /// Writes the copies into a source that declares the names they use
    /// </summary>
    /// <param name="copies">Statements or declarations</param>
    /// <param name="areDeclarations">Whether the copies are declarations of types</param>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>The source and the span of each copy in it</returns>
    private static (string Source, List<(int Start, int End)> Spans) CreateSource(string[] copies, bool areDeclarations, string endOfLine)
    {
        var source = "using System.Collections.Generic;"
                     + "\nstruct S { public int X; }"
                     + "\nclass B { public B() { } public B(int a) { } }"
                     + "\n";

        if (areDeclarations == false)
        {
            source += "unsafe class T"
                      + "\n{"
                      + "\n    void Two(int a, int b) { }"
                      + "\n    int M(string s, int[] v, int a, int b, S* p, int* q)"
                      + "\n    {"
                      + "\n";
        }

        source = source.Replace("\n", endOfLine);

        var spans = new List<(int Start, int End)>();

        foreach (var copy in copies)
        {
            spans.Add((source.Length, source.Length + copy.Length));
            source += copy + endOfLine;
        }

        if (areDeclarations == false)
        {
            source += $"    return 0;{endOfLine}    }}{endOfLine}}}{endOfLine}";
        }

        return (source, spans);
    }

    /// <summary>
    /// Compiles the source and returns the diagnostics of the spacing rules <see cref="CreateSpacingAnalyzers"/> creates
    /// </summary>
    /// <param name="source">Source text</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>The diagnostics, ordered by their position</returns>
    private static async Task<List<Diagnostic>> GetReportsAsync(string source, DocumentationMode documentationMode)
    {
        var tree = CSharpSyntaxTree.ParseText(source,
                                              new CSharpParseOptions(LanguageVersion.Latest, documentationMode),
                                              cancellationToken: CancellationToken.None);
        var compilation = CSharpCompilation.Create("Test",
                                                   [tree],
                                                   HostMetadataReferences.Create(),
                                                   new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true));

        Assert.IsEmpty(compilation.GetDiagnostics(CancellationToken.None).Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error),
                       $"The fixture must compile:{Environment.NewLine}{source}");

        var diagnostics = await compilation.WithAnalyzers(CreateSpacingAnalyzers())
                                           .GetAnalyzerDiagnosticsAsync(CancellationToken.None);

        Assert.IsTrue(diagnostics.All(diagnostic => diagnostic.Id.StartsWith("RH60", StringComparison.Ordinal)), "An analyzer failed.");

        return [.. diagnostics.OrderBy(diagnostic => diagnostic.Location.SourceSpan.Start)];
    }

    /// <summary>
    /// Creates every spacing analyzer, taken from the namespace of the spacing rules so a new rule is covered without a change
    /// here, apart from RH6025, which is about the comment itself and does not follow the shared rule
    /// </summary>
    /// <returns>The analyzers</returns>
    private static ImmutableArray<DiagnosticAnalyzer> CreateSpacingAnalyzers()
    {
        var anchor = typeof(RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzer);

        return [
                   .. anchor.Assembly
                            .GetTypes()
                            .Where(type => type.Namespace == anchor.Namespace
                                           && type != typeof(RH6025CommentsMustNotTouchCodeAnalyzer)
                                           && type.IsAbstract == false
                                           && typeof(DiagnosticAnalyzer).IsAssignableFrom(type))
                            .Select(type => (DiagnosticAnalyzer)Activator.CreateInstance(type))
               ];
    }

    /// <summary>
    /// Asserts that no spacing rule reports a gap that holds a comment behind the token, and that the named rule
    /// reports the same gap when it is wrong and holds no comment
    /// </summary>
    /// <param name="diagnosticId">ID of the rule that checks the gap</param>
    /// <param name="code">Statement, or declaration when it holds <c>#</c>, with <c>@</c> in the checked gap</param>
    /// <param name="wrongGap">Whitespace the rule reports in the gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task AssertGapWithACommentBehindTheTokenIsNotReported(string diagnosticId, string code, string wrongGap)
    {
        await AssertReportedIds(code, [.. _delimitedCommentGaps, .. _lineEndingCommentGaps], []);
        await AssertReportedIds(code, [wrongGap], [diagnosticId]);
    }

    /// <summary>
    /// Asserts that no spacing rule reports a gap that holds a comment in front of the token, and that the named rule
    /// reports the same gap when it is wrong and holds no comment
    /// </summary>
    /// <param name="diagnosticId">ID of the rule that checks the gap</param>
    /// <param name="code">Statement, or declaration when it holds <c>#</c>, with <c>@</c> in the checked gap</param>
    /// <param name="wrongGap">Whitespace the rule reports in the gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task AssertGapWithACommentInFrontOfTheTokenIsNotReported(string diagnosticId, string code, string wrongGap)
    {
        await AssertReportedIds(code, [.. _delimitedCommentGaps, .. _lineStartingCommentGaps], []);
        await AssertReportedIds(code, [wrongGap], [diagnosticId]);
    }

    #endregion // Methods
}
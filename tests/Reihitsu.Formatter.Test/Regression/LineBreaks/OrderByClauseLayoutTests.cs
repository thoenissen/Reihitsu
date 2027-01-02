using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the layout of an <c>orderby</c> clause (FMT-BREAK-075, FMT-INDENT-041): its orderings stand on one
/// line, or on one line each under the first when an ordering spans several lines or when a comment, a directive, or disabled
/// text keeps a line break behind a comma
/// </summary>
[TestClass]
public class OrderByClauseLayoutTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// A line break in front of a token written in the column of the <c>orderby</c>
    /// </summary>
    private const string InputBreak = "\n                ";

    /// <summary>
    /// A line break in front of a token in the column of the first ordering
    /// </summary>
    private const string AlignedBreak = "\n                        ";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example: a line break behind a comma, in front of one, and on both sides is joined, blank lines
    /// included, and a comment on the line of both orderings changes nothing
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-075")]
    public void SpecExampleOrderingsThatFitOnOneLineEachAreJoined()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs)
                                 {
                                     var a = from y in xs
                                             orderby y,
                                             -y
                                             select y;
                                     var b = from y in xs
                                             orderby y
                                             , -y descending,

                                             y + 2
                                             select y;
                                     var c = from y in xs
                                             orderby y
                                             ,
                                             -
                                             y
                                             select y;
                                     var d = from y in xs
                                             orderby y, /* c */ -y
                                             select y;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        var a = from y in xs
                                                orderby y, -y
                                                select y;
                                        var b = from y in xs
                                                orderby y, -y descending, y + 2
                                                select y;
                                        var c = from y in xs
                                                orderby y, -y
                                                select y;
                                        var d = from y in xs
                                                orderby y, /* c */ -y
                                                select y;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: an ordering that spans several lines puts every ordering on a line of its own, also in
    /// a clause written on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-075")]
    [Requirement("FMT-INDENT-041")]
    public void SpecExampleAnOrderingOverSeveralLinesWrapsTheClause()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs)
                                 {
                                     var a = from y in xs
                                             orderby y
                                                     + 1,
                                             -y, y + 2
                                             select y;
                                     var b = from y in xs
                                             orderby y,
                                             y
                                             + 1
                                             select y;
                                     var c = from y in xs
                                             orderby xs.Count(z => { return z > y; }), -y
                                             select y;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        var a = from y in xs
                                                orderby y
                                                        + 1,
                                                        -y,
                                                        y + 2
                                                select y;
                                        var b = from y in xs
                                                orderby y,
                                                        y
                                                        + 1
                                                select y;
                                        var c = from y in xs
                                                orderby xs.Count(z =>
                                                                 {
                                                                     return z > y;
                                                                 }),
                                                        -y
                                                select y;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a comment or a directive that keeps a line break behind a comma puts every ordering on a
    /// line of its own, in a build that does not define <c>DEBUG</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-075")]
    [Requirement("FMT-INDENT-041")]
    public void SpecExampleACommentOrADirectiveThatKeepsALineBreakWrapsTheClause()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs)
                                 {
                                     var a = from y in xs
                                             orderby y, // c
                                             -y, /* d */ y + 2
                                             select y;
                                     var b = from y in xs
                                             orderby y,
                             #if DEBUG
                                             y + 2,
                             #endif
                                             -y, y + 3
                                             select y;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        var a = from y in xs
                                                orderby y, // c
                                                        -y, /* d */
                                                        y + 2
                                                select y;
                                        var b = from y in xs
                                                orderby y,
                                #if DEBUG
                                                y + 2,
                                #endif
                                                        -y,
                                                        y + 3
                                                select y;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a documentation comment behind a comma on one line stays there and does not wrap the clause
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-075")]
    public void ADocumentationCommentBehindACommaDoesNotWrapTheClause()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs)
                                 {
                                     var q = from y in xs
                                             orderby y, /** c */ -y, y + 2
                                             select y;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the specification example: orderings with several calls are joined like any other where the line is within the
    /// maximum line length
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-075")]
    public void SpecExampleOrderingsWithSeveralCallsAreJoined()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs)
                                 {
                                     var q = from y in xs
                                             orderby y ascending,
                                             xs.Where(z => z > y).OrderBy(z => z).Count(),
                                             xs.Where(z => z < y).Select(z => z - y).Count() descending
                                             select y;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        var q = from y in xs
                                                orderby y ascending, xs.Where(z => z > y).OrderBy(z => z).Count(), xs.Where(z => z < y).Select(z => z - y).Count() descending
                                                select y;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a query inside an argument has its orderings joined, and its clauses give the
    /// argument list one argument per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-075")]
    [Requirement("FMT-BREAK-104")]
    public void SpecExampleTheOrderingsOfAQueryInsideAnArgumentAreJoined()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs)
                                 {
                                     N(1, from y in xs orderby y,
                                          -y select y);
                                 }

                                 void N(int a, object b)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        N(1,
                                          from y in xs
                                          orderby y, -y
                                          select y);
                                    }

                                    void N(int a, object b)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of the column: the later orderings, the comments in front of them, and a line inside an
    /// ordering follow the first ordering
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-041")]
    public void SpecExampleLaterOrderingsAlignUnderTheFirst()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs)
                                 {
                                     var a = from y in xs
                                             orderby y, // c
                                             -y,
                                             /* d */ y + 2,
                                             ( // e
                                             y + 3)
                                             select y;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        var a = from y in xs
                                                orderby y, // c
                                                        -y,
                                                        /* d */ y + 2,
                                                        ( // e
                                                            y + 3)
                                                select y;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a clause becomes one line when its line breaks stand next to the commas, on either side and across a blank line, and no
    /// gap behind a comma holds a line break together with a comment
    /// </summary>
    /// <param name="orderings">The orderings of the clause as written</param>
    /// <param name="expected">The orderings as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-075")]
    [Requirement("FMT-BREAK-063")]
    [DataRow($"y, -y,{InputBreak}y + 2", "y, -y, y + 2", DisplayName = "Behind the last comma of three orderings")]
    [DataRow($"y,{InputBreak}-y, y + 2", "y, -y, y + 2", DisplayName = "Behind the first comma of three orderings")]
    [DataRow($"y\n{InputBreak}, -y", "y, -y", DisplayName = "In front of a comma across a blank line")]
    [DataRow($"y\n{InputBreak},\n{InputBreak}-y", "y, -y", DisplayName = "On both sides of a comma across blank lines")]
    [DataRow($"y{InputBreak}, /* c */ -y", "y, /* c */ -y", DisplayName = "In front of a comma, block comment on the line of the ordering behind it")]
    [DataRow($"y descending,{InputBreak}-y ascending", "y descending, -y ascending", DisplayName = "Between two directions")]
    public void ClauseWithALineBreakNextToACommaIsJoined(string orderings, string expected)
    {
        AssertRuleResult(WrapInQuery(orderings), WrapInQuery(expected));
    }

    /// <summary>
    /// Verifies that a clause becomes one line when every ordering fits on one line once the joins of the phase inside it are made
    /// </summary>
    /// <param name="orderings">The orderings of the clause as written</param>
    /// <param name="expected">The orderings as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-075")]
    [Requirement("FMT-BREAK-063")]
    [DataRow($"-{InputBreak}y,{InputBreak}y + 2", "-y, y + 2", DisplayName = "Joined line break behind a prefix operator inside an ordering")]
    [DataRow($"y is{InputBreak}1,{InputBreak}y", "y is 1, y", DisplayName = "Joined line break behind is inside an ordering")]
    [DataRow($"(int{InputBreak}?)y,{InputBreak}y", "(int?)y, y", DisplayName = "Joined line break inside the type of a cast")]
    [DataRow($"N(s{InputBreak}.Length),{InputBreak}y", "N(s.Length), y", DisplayName = "Joined line break inside an argument of an ordering")]
    [DataRow($"$\"{{from z in xs orderby z,{InputBreak}-z select z}}\",{InputBreak}y", "$\"{from z in xs orderby z, -z select z}\", y", DisplayName = "Joined line break inside the orderby clause of a query in an interpolated string")]
    public void ClauseWithAJoinedLineBreakInsideAnOrderingIsJoined(string orderings, string expected)
    {
        AssertRuleResult(WrapInQuery(orderings), WrapInQuery(expected));
    }

    /// <summary>
    /// Verifies the clauses that are left unchanged: a comment without a line break in its gap wraps nothing, and a single ordering
    /// over several lines has no later ordering
    /// </summary>
    /// <param name="orderings">The orderings of the clause</param>
    [TestMethod]
    [Requirement("FMT-BREAK-075")]
    [DataRow("y /* c */, -y", DisplayName = "Block comment in front of a comma")]
    [DataRow($"y{AlignedBreak}+ 1", DisplayName = "Single ordering over several lines")]
    [DataRow("y, -y, y + 2", DisplayName = "Three orderings on one line")]
    public void ClauseWithNothingToJoinOrWrapIsUnchanged(string orderings)
    {
        AssertRuleResult(WrapInQuery(orderings));
    }

    /// <summary>
    /// Verifies that an ordering whose operator or chain the author wrapped wraps the clause, wherever it stands in the list
    /// </summary>
    /// <param name="orderings">The orderings of the clause as written</param>
    /// <param name="expected">The orderings as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-075")]
    [Requirement("FMT-INDENT-041")]
    [DataRow($"y{InputBreak}+ 1, -y, y + 2", $"y{AlignedBreak}+ 1,{AlignedBreak}-y,{AlignedBreak}y + 2", DisplayName = "Binary operator wrap in the first ordering")]
    [DataRow($"y, -y{InputBreak}+ 1, y + 2", $"y,{AlignedBreak}-y{AlignedBreak}+ 1,{AlignedBreak}y + 2", DisplayName = "Binary operator wrap in the middle ordering")]
    [DataRow($"y, -y, y{InputBreak}+ 2", $"y,{AlignedBreak}-y,{AlignedBreak}y{AlignedBreak}+ 2", DisplayName = "Binary operator wrap in the last ordering")]
    [DataRow($"xs.Where(z => z > y){InputBreak}.Select(z => z){InputBreak}.Count(), -y", $"xs.Where(z => z > y){AlignedBreak}  .Select(z => z){AlignedBreak}  .Count(),{AlignedBreak}-y", DisplayName = "Wrapped chain")]
    [DataRow($"y{InputBreak}+ 1{InputBreak}descending{InputBreak}, -y", $"y{AlignedBreak}+ 1 descending,{AlignedBreak}-y", DisplayName = "Direction behind an ordering over several lines")]
    public void OrderingWithAWrappedExpressionWrapsTheClause(string orderings, string expected)
    {
        AssertRuleResult(WrapInQuery(orderings), WrapInQuery(expected));
    }

    /// <summary>
    /// Verifies that an ordering with a string or a comment over several lines, or with a line break a comment keeps, wraps the clause. A line
    /// a comment keeps inside the first ordering continues the line that starts with the <c>orderby</c>, because the ordering starts on that
    /// line
    /// </summary>
    /// <param name="orderings">The orderings of the clause as written</param>
    /// <param name="expected">The orderings as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-075")]
    [Requirement("FMT-INDENT-034")]
    [Requirement("FMT-INDENT-041")]
    [DataRow("N(@\"a\n b\"), y, -y", $"N(@\"a\n b\"),{AlignedBreak}y,{AlignedBreak}-y", DisplayName = "Multi-line verbatim string in the first ordering")]
    [DataRow("y, N(@\"a\n b\")", $"y,{AlignedBreak}N(@\"a\n b\")", DisplayName = "Multi-line verbatim string in the last ordering")]
    [DataRow($"y, \"\"\"{InputBreak}   a{InputBreak}   \"\"\".Length", $"y,{AlignedBreak}\"\"\"{AlignedBreak}a{AlignedBreak}\"\"\".Length", DisplayName = "Multi-line raw string in the last ordering")]
    [DataRow($"\"\"\"{InputBreak}   a{InputBreak}   \"\"\".Length, y", $"\"\"\"{AlignedBreak}a{AlignedBreak}\"\"\".Length,{AlignedBreak}y", DisplayName = "Multi-line raw string in the first ordering")]
    [DataRow($"(y /* a\n                 b */{InputBreak}+ 1), -y", $"(y /* a\n                 b */{AlignedBreak} + 1),{AlignedBreak}-y", DisplayName = "Multi-line comment between two tokens of an ordering")]
    [DataRow($"( // c{InputBreak}y), -y", $"( // c{InputBreak}    y),{AlignedBreak}-y", DisplayName = "Line kept behind a line comment inside an ordering")]
    public void OrderingWithAMultiLineTokenOrACommentWrapsTheClause(string orderings, string expected)
    {
        AssertRuleResult(WrapInQuery(orderings), WrapInQuery(expected));
    }

    /// <summary>
    /// Verifies that an ordering that the phase itself lays out over several lines wraps the clause
    /// </summary>
    /// <param name="orderings">The orderings of the clause as written</param>
    /// <param name="expected">The orderings as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-075")]
    [Requirement("FMT-INDENT-041")]
    [DataRow("y, xs.Count(z => { return z > y; }), -y", $"y,{AlignedBreak}xs.Count(z =>{AlignedBreak}         {{{AlignedBreak}             return z > y;{AlignedBreak}         }}),{AlignedBreak}-y", DisplayName = "Block of a lambda in the middle ordering")]
    [DataRow("new C { A = y }.A, -y", $"new C{AlignedBreak}{{{AlignedBreak}    A = y{AlignedBreak}}}.A,{AlignedBreak}-y", DisplayName = "Object initializer")]
    [DataRow("y switch { 1 => 2, _ => 3 }, -y", $"y switch{AlignedBreak}{{{AlignedBreak}    1 => 2,{AlignedBreak}    _ => 3{AlignedBreak}}},{AlignedBreak}-y", DisplayName = "Switch expression")]
    [DataRow("y > 1 ? y > 2 ? 1 : 2 : 3, -y", $"y > 1{AlignedBreak}    ? y > 2{AlignedBreak}        ? 1{AlignedBreak}        : 2{AlignedBreak}    : 3,{AlignedBreak}-y", DisplayName = "Nested conditional expression")]
    [DataRow("y, xs.Count(delegate(int z) { return z > y; }), -y", $"y,{AlignedBreak}xs.Count(delegate(int z){AlignedBreak}         {{{AlignedBreak}             return z > y;{AlignedBreak}         }}),{AlignedBreak}-y", DisplayName = "Block of an anonymous method")]
    [DataRow("(r with { A = y }).A, -y", $"(r with{AlignedBreak}   {{{AlignedBreak}       A = y{AlignedBreak}   }}).A,{AlignedBreak}-y", DisplayName = "With expression")]
    public void OrderingThatThePhaseBreaksWrapsTheClause(string orderings, string expected)
    {
        AssertRuleResult(WrapInQuery(orderings), WrapInQuery(expected));
    }

    /// <summary>
    /// Verifies that an ordering with a nested query, whose clauses the phase puts on lines of their own, wraps the clause, while the nested
    /// query's own clause is joined or stays wrapped by its own orderings
    /// </summary>
    /// <param name="orderings">The orderings of the clause as written</param>
    /// <param name="expected">The orderings as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-075")]
    [Requirement("FMT-INDENT-041")]
    [DataRow($"(from z in xs{InputBreak}orderby z,{InputBreak}-z{InputBreak}select z).First(), y", $"(from z in xs{AlignedBreak} orderby z, -z{AlignedBreak} select z).First(),{AlignedBreak}y", DisplayName = "Nested query over several lines whose own clause is joined")]
    [DataRow($"(from z in xs orderby z, // c{InputBreak}-z select z).First(), y", $"(from z in xs{AlignedBreak} orderby z, // c{AlignedBreak}         -z{AlignedBreak} select z).First(),{AlignedBreak}y", DisplayName = "Nested query whose own clause a comment wraps")]
    [DataRow($"(from z in xs orderby z,{InputBreak}-z select z).First(),{InputBreak}y", $"(from z in xs{AlignedBreak} orderby z, -z{AlignedBreak} select z).First(),{AlignedBreak}y", DisplayName = "Nested query on one line once its own clause is joined")]
    public void OrderingWithANestedQueryWrapsTheClause(string orderings, string expected)
    {
        AssertRuleResult(WrapInQuery(orderings), WrapInQuery(expected));
    }

    /// <summary>
    /// Verifies the gaps behind a comma of a wrapped clause: a comment or a directive that keeps a line break wraps the clause, a
    /// comment behind a comma stays there, and a gap that has a line break keeps it with its blank lines
    /// </summary>
    /// <param name="orderings">The orderings of the clause as written</param>
    /// <param name="expected">The orderings as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-075")]
    [Requirement("FMT-INDENT-041")]
    [DataRow($"y{InputBreak}, // c{InputBreak}-y", $"y, // c{AlignedBreak}-y", DisplayName = "Line comment behind a comma on a later line")]
    [DataRow($"y,{InputBreak}// c{InputBreak}-y", $"y,\n{AlignedBreak}// c{AlignedBreak}-y", DisplayName = "Comment line in front of an ordering")]
    [DataRow($"y, /* c */{InputBreak}-y, y + 2", $"y, /* c */{AlignedBreak}-y,{AlignedBreak}y + 2", DisplayName = "Block comment that ends the line of a comma")]
    [DataRow($"y,{InputBreak}/* c */ -y, y + 2", $"y,{AlignedBreak}/* c */ -y,{AlignedBreak}y + 2", DisplayName = "Block comment that starts the line of an ordering")]
    [DataRow($"y, -y, // c{InputBreak}y + 2", $"y,{AlignedBreak}-y, // c{AlignedBreak}y + 2", DisplayName = "Line comment behind the last comma")]
    [DataRow($"y{InputBreak}+ 1, /* c */ -y", $"y{AlignedBreak}+ 1, /* c */{AlignedBreak}-y", DisplayName = "Block comment on one line in a clause wrapped for another reason")]
    [DataRow($"y{InputBreak}+ 1, /* a\n                       b */{InputBreak}-y", $"y{AlignedBreak}+ 1, /* a\n                       b */{AlignedBreak}-y", DisplayName = "Multi-line comment in a clause wrapped for another reason")]
    [DataRow($"y{InputBreak}+ 1,\n{InputBreak}-y", $"y{AlignedBreak}+ 1,\n{AlignedBreak}-y", DisplayName = "Blank line behind a comma of a wrapped clause")]
    [DataRow($"y,\n#pragma warning disable CS0168{InputBreak}-y,\n#pragma warning restore CS0168{InputBreak}y + 2", $"y,\n#pragma warning disable CS0168{AlignedBreak}-y,\n#pragma warning restore CS0168{AlignedBreak}y + 2", DisplayName = "Pragma directives")]
    public void GapsBehindTheCommasOfAWrappedClause(string orderings, string expected)
    {
        AssertRuleResult(WrapInQuery(orderings), WrapInQuery(expected));
    }

    /// <summary>
    /// Verifies the specification example in a build that defines <c>DEBUG</c>: the ordering inside the conditional group is one like
    /// the others and starts in their column
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-075")]
    [Requirement("FMT-INDENT-041")]
    public void OrderingInsideAnActiveConditionalGroupAlignsLikeTheOthers()
    {
        // Arrange
        const string input = $"y,\n#if DEBUG{InputBreak}y + 2,\n#endif{InputBreak}-y, y + 3";
        const string expected = $"y,\n#if DEBUG{AlignedBreak}y + 2,\n#endif{AlignedBreak}-y,{AlignedBreak}y + 3";

        // Act & Assert
        AssertRuleResult(WrapInQuery(input), WrapInQuery(expected), CSharpParseOptions.Default.WithPreprocessorSymbols("DEBUG"));
    }

    /// <summary>
    /// Verifies that a documentation comment behind a comma stays there in every documentation mode, as an ordinary comment does: a
    /// delimited comment does not wrap the clause, and a single-line comment keeps the line break behind it
    /// </summary>
    /// <param name="orderings">The orderings of the clause as written</param>
    /// <param name="expected">The orderings as laid out</param>
    /// <param name="documentationMode">The documentation mode of the parse</param>
    [TestMethod]
    [Requirement("FMT-BREAK-075")]
    [Requirement("FMT-DOC-003")]
    [Requirement("FMT-DOC-014")]
    [DataRow("y, /** c */ -y", "y, /** c */ -y", DocumentationMode.Diagnose, DisplayName = "Delimited comment, parsed and diagnosed")]
    [DataRow("y, /** c */ -y", "y, /** c */ -y", DocumentationMode.None, DisplayName = "Delimited comment, not parsed")]
    [DataRow($"y, /// c{InputBreak}-y", $"y, /// c{AlignedBreak}-y", DocumentationMode.Parse, DisplayName = "Single-line comment, parsed")]
    [DataRow($"y, /// c{InputBreak}-y", $"y, /// c{AlignedBreak}-y", DocumentationMode.None, DisplayName = "Single-line comment, not parsed")]
    public void DocumentationCommentBehindACommaStaysThereInEveryDocumentationMode(string orderings,
                                                                                   string expected,
                                                                                   DocumentationMode documentationMode)
    {
        AssertRuleResult(WrapInQuery(orderings), WrapInQuery(expected), CSharpParseOptions.Default.WithDocumentationMode(documentationMode));
    }

    /// <summary>
    /// Verifies that no comment and no directive can stand in front of a comma on a later line: the formatter refuses the input
    /// </summary>
    /// <param name="orderings">The orderings of the clause</param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-BREAK-075")]
    [Requirement("FMT-UNSUP-009")]
    [DataRow($"y // c{InputBreak}, -y", "// c", DisplayName = "Line comment")]
    [DataRow("y /* a\n   b */, -y", "/* a\n   b */", DisplayName = "Multi-line comment")]
    [DataRow($"y\n#if X\n#endif{InputBreak}, -y", "#if X", DisplayName = "Conditional group")]
    public void CommentOrDirectiveInFrontOfACommaOnALaterLineIsUnsupported(string orderings, string reported)
    {
        AssertUnsupportedFor(ListSeparatorCommentReason, WrapInQuery(orderings), reported);
    }

    /// <summary>
    /// Verifies that a clause is joined inside a construct that is laid out around a query over several lines
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-075")]
    [Requirement("FMT-BREAK-104")]
    [DataRow("        var r = b ? (from y in xs orderby y,\n            -y select y).Count() : 2;", "        var r = b\n                    ? (from y in xs\n                       orderby y, -y\n                       select y).Count()\n                    : 2;", DisplayName = "Conditional expression")]
    [DataRow("        int[] r = [(from y in xs orderby y,\n            -y select y).Count(), 2];", "        int[] r = [\n                      (from y in xs\n                       orderby y, -y\n                       select y).Count(),\n                      2\n                  ];", DisplayName = "Collection expression")]
    [DataRow("        int[] r = { (from y in xs orderby y,\n            -y select y).Count(), 2 };", "        int[] r = {\n                      (from y in xs\n                       orderby y, -y\n                       select y).Count(), 2\n                  };", DisplayName = "Array initializer")]
    [DataRow("        var r = b switch { true => (from y in xs orderby y,\n            -y select y).Count(), _ => 2 };", "        var r = b switch\n                {\n                    true => (from y in xs\n                             orderby y, -y\n                             select y).Count(),\n                    _ => 2\n                };", DisplayName = "Switch arm")]
    [DataRow("        var r = new C { A = (from y in xs orderby y,\n            -y select y).Count() };", "        var r = new C\n                {\n                    A = (from y in xs\n                         orderby y, -y\n                         select y).Count()\n                };", DisplayName = "Object initializer")]
    public void ClauseIsJoinedInsideAConstructThatIsLaidOutAroundTheQuery(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies that a clause is joined in a chain, an index, a lambda body, a statement header, an interpolation hole, and behind a query
    /// continuation, where the code around the query keeps its lines
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-075")]
    [Requirement("FMT-BREAK-104")]
    [DataRow("        var r = (from y in xs orderby y,\n            -y select y).Where(z => z > 1).ToList();", "        var r = (from y in xs\n                 orderby y, -y\n                 select y).Where(z => z > 1).ToList();", DisplayName = "Chain")]
    [DataRow("        var r = xs[(from y in xs orderby y,\n            -y select y).Count()];", "        var r = xs[(from y in xs\n                    orderby y, -y\n                    select y).Count()];", DisplayName = "Index")]
    [DataRow("        System.Func<int[], object> r = v => from y in v orderby y,\n            -y select y;", "        System.Func<int[], object> r = v => from y in v\n                                            orderby y, -y\n                                            select y;", DisplayName = "Lambda body")]
    [DataRow("        if ((from y in xs orderby y,\n            -y select y).Any())\n        {\n        }", "        if ((from y in xs\n             orderby y, -y\n             select y).Any())\n        {\n        }", DisplayName = "Statement header")]
    [DataRow("        var r = $\"{from y in xs orderby y,\n            -y select y}\";", "        var r = $\"{from y in xs orderby y, -y select y}\";", DisplayName = "Interpolation hole")]
    [DataRow("        var r = from y in xs\n                select y into z\n                orderby z,\n                -z\n                select z;", "        var r = from y in xs\n                select y into z\n                orderby z, -z\n                select z;", DisplayName = "Clause behind a query continuation")]
    public void ClauseIsJoinedWhereverElseTheQueryStands(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies the column of the later orderings of a clause inside a list element, and of one that stands behind other clauses on one
    /// line in the hole of every kind of interpolated string
    /// </summary>
    /// <param name="statement">The statement as written</param>
    /// <param name="expected">The statement as laid out</param>
    [TestMethod]
    [Requirement("FMT-INDENT-041")]
    [DataRow("        N(1, from y in xs orderby y\n            + 1,\n            -y select y);", "        N(1,\n          from y in xs\n          orderby y\n                  + 1,\n                  -y\n          select y);", DisplayName = "Argument")]
    [DataRow("        var r = $\"{from y in xs orderby y\n            + 1,\n            -y select y}\";", "        var r = $\"{from y in xs orderby y\n                                        + 1,\n                                        -y select y}\";", DisplayName = "Hole of an interpolated string")]
    [DataRow("        var r = $@\"{from y in xs orderby y\n            + 1,\n            -y select y}\";", "        var r = $@\"{from y in xs orderby y\n                                         + 1,\n                                         -y select y}\";", DisplayName = "Hole of a verbatim interpolated string")]
    [DataRow("        var r = $@\"a\nb {from y in xs orderby y\n            + 1,\n            -y select y}\";", "        var r = $@\"a\nb {from y in xs orderby y\n                        + 1,\n                        -y select y}\";", DisplayName = "Hole on a later line of a verbatim interpolated string")]
    [DataRow("        var r = $\"\"\"\n                {from y in xs orderby y\n                + 1,\n                -y select y}\n                \"\"\";", "        var r = $\"\"\"\n                 {from y in xs orderby y\n                                       + 1,\n                                       -y select y}\n                 \"\"\";", DisplayName = "Hole of a raw interpolated string")]
    public void LaterOrderingsAlignUnderTheFirstWhereverTheQueryStands(string statement, string expected)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(expected));
    }

    /// <summary>
    /// Verifies that a clause in a hole that cannot hold a line break stays on one line before C# 11, although an ordering holds a
    /// block that wraps the clause elsewhere, or a documentation comment stands behind a comma
    /// </summary>
    /// <param name="orderings">The orderings of the clause</param>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    [DataRow("xs.Count(z => { return z > y; }), -y", DisplayName = "Block of a lambda")]
    [DataRow("y, /** c */ -y", DisplayName = "Documentation comment")]
    public void ClauseInAHoleThatCannotHoldALineBreakIsUnchanged(string orderings)
    {
        AssertRuleResult(WrapInMethod($"        var r = $\"{{(from y in xs orderby {orderings} select y).Count()}}\";"),
                         parseOptions: CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp10));
    }

    /// <summary>
    /// Wraps the orderings of a clause in a query whose <c>orderby</c> starts a line in column 16
    /// </summary>
    /// <param name="orderings">The orderings, the first of which starts in column 24</param>
    /// <returns>The source text</returns>
    private static string WrapInQuery(string orderings)
    {
        return WrapInMethod($"        var q = from y in xs\n                orderby {orderings}\n                select y;");
    }

    /// <summary>
    /// Wraps statements in a method of a class, with the members and parameters the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return $"using System.Linq;\n\nclass C\n{{\n    int A {{ get; set; }}\n\n    void M(int[] xs, bool b, string s)\n    {{\n{statements}\n    }}\n\n    int N(params object[] values)\n    {{\n        return 0;\n    }}\n}}";
    }

    #endregion // Methods
}
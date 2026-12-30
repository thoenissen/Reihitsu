using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for an <c>orderby</c> clause, an argument list, and an index list with an element that holds a local
/// function with an attribute list inside an interpolation: where the interpolation cannot hold a line break (FMT-BREAK-044),
/// the element stays on one line and its list is laid out as one of one-line elements; elsewhere the element spans several lines
/// </summary>
[TestClass]
public class InterpolatedAttributeListLayoutTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The call with an attributed local function in the block of a lambda
    /// </summary>
    private const string Call = "xs.Count(z => { [Obsolete] bool F() { return true; } return F(); })";

    /// <summary>
    /// The call with an attributed local function in the block of an anonymous method
    /// </summary>
    private const string AnonymousMethodCall = "xs.Count(delegate(int z) { [Obsolete] bool F() { return true; } return F(); })";

    /// <summary>
    /// An element that holds the call in an interpolation of a non-verbatim string
    /// </summary>
    private const string Element = $"$\"{{{Call}}}\".Length";

    /// <summary>
    /// An element that holds the call in an interpolation of a verbatim string
    /// </summary>
    private const string VerbatimElement = $"$@\"{{{Call}}}\".Length";

    /// <summary>
    /// An element that holds the call as one of two arguments in an interpolation of a non-verbatim string
    /// </summary>
    private const string ListElement = $"$\"{{N({Call}, 1)}}\".Length";

    /// <summary>
    /// A line break in front of a continuation, in a column no layout gives it
    /// </summary>
    private const string InputBreak = "\n            ";

    /// <summary>
    /// A line break in front of a clause, in the column of the first token of its query
    /// </summary>
    private const string ClauseBreak = "\n                ";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies that an <c>orderby</c> clause written on one line stays on one line before C# 11
    /// </summary>
    /// <param name="element">The first ordering of the clause</param>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    [Requirement("FMT-BREAK-075")]
    [DataRow(Element, DisplayName = "Lambda")]
    [DataRow($"$\"{{{AnonymousMethodCall}}}\".Length", DisplayName = "Anonymous method")]
    [DataRow($"$\"{{{VerbatimElement}}}\".Length", DisplayName = "Verbatim string nested in a non-verbatim interpolation")]
    [DataRow($"$@\"{{{Element}}}\".Length", DisplayName = "Non-verbatim string nested in a verbatim interpolation")]
    [DataRow(ListElement, DisplayName = "Argument list with several arguments in the interpolation")]
    public void OneLineOrderByClauseStaysOnOneLineInCSharp10(string element)
    {
        AssertRuleResult(Build($"from y in xs{ClauseBreak}orderby {element}, -y{ClauseBreak}select y"), parseOptions: At(LanguageVersion.CSharp10));
    }

    /// <summary>
    /// Verifies that the line breaks next to a comma of an <c>orderby</c> clause are joined before C# 11
    /// </summary>
    /// <param name="orderings">The orderings as written</param>
    /// <param name="expected">The orderings as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    [Requirement("FMT-BREAK-075")]
    [DataRow($"{Element},{InputBreak}-y", $"{Element}, -y", DisplayName = "Behind the comma")]
    [DataRow($"{Element}{InputBreak}, -y", $"{Element}, -y", DisplayName = "In front of the comma")]
    [DataRow($"y,{InputBreak}{Element},{InputBreak}-y", $"y, {Element}, -y", DisplayName = "Middle ordering")]
    public void WrappedOrderByClauseIsJoinedInCSharp10(string orderings, string expected)
    {
        AssertRuleResult(Build($"from y in xs orderby {orderings} select y"),
                         Build($"from y in xs{ClauseBreak}orderby {expected}{ClauseBreak}select y"),
                         At(LanguageVersion.CSharp10));
    }

    /// <summary>
    /// Verifies that an argument list written on one line stays on one line before C# 11, also around another such list
    /// </summary>
    /// <param name="arguments">The arguments of the outer call</param>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    [Requirement("FMT-BREAK-012")]
    [Requirement("FMT-BREAK-013")]
    [DataRow($"{Element}, 1", DisplayName = "First argument")]
    [DataRow($"1, {Element}", DisplayName = "Last argument")]
    [DataRow($"N({Element}, 1), 2", DisplayName = "Nested list")]
    [DataRow($"{ListElement}, 1", DisplayName = "Argument list with several arguments in the interpolation")]
    public void OneLineArgumentListStaysOnOneLineInCSharp10(string arguments)
    {
        AssertRuleResult(Build($"N({arguments})"), parseOptions: At(LanguageVersion.CSharp10));
    }

    /// <summary>
    /// Verifies that a wrapped index list is joined before C# 11
    /// </summary>
    /// <param name="indices">The indices as written</param>
    /// <param name="expected">The indices as laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    [Requirement("FMT-BREAK-014")]
    [DataRow($"{Element},{InputBreak}1", $"{Element}, 1", DisplayName = "First index")]
    [DataRow($"1,{InputBreak}{Element}", $"1, {Element}", DisplayName = "Last index")]
    [DataRow($"{ListElement},{InputBreak}1", $"{ListElement}, 1", DisplayName = "Argument list with several arguments in the interpolation")]
    public void WrappedIndexListIsJoinedInCSharp10(string indices, string expected)
    {
        AssertRuleResult(Build($"this[{indices}]"), Build($"this[{expected}]"), At(LanguageVersion.CSharp10));
    }

    /// <summary>
    /// Verifies that a removable line break behind a lambda's attribute list outside the interpolation still does not count when
    /// the same element holds an attributed local function inside the interpolation. Formatted without a maximum line length,
    /// since the joined line of the clause is longer than the default one
    /// </summary>
    /// <param name="expression">The expression with <c>|</c> for each line break that is joined</param>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    [Requirement("FMT-BREAK-062")]
    [DataRow($"from y in xs{ClauseBreak}orderby {Element} + P([Obsolete]|(int a) => a), -y{ClauseBreak}select y", DisplayName = "Clause")]
    [DataRow($"N({Element} + P([Obsolete]|(int a) => a), 1)", DisplayName = "Argument list")]
    [DataRow($"this[{Element} + P([Obsolete]|(int a) => a),|1]", DisplayName = "Index list")]
    public void RemovedAttributeLineBreakOutsideTheInterpolationDoesNotCountInCSharp10(string expression)
    {
        AssertRuleResult(Build(expression.Replace("|", InputBreak)), Build(expression.Replace("|", " ")), At(LanguageVersion.CSharp10), int.MaxValue);
    }

    /// <summary>
    /// Verifies that an attributed local function outside the interpolation still makes the element span several lines before
    /// C# 11, while the one inside the interpolation keeps its line
    /// </summary>
    /// <param name="head">The expression up to the element</param>
    /// <param name="separator">The comma behind the element, with the line break as written</param>
    /// <param name="tail">The expression behind the comma</param>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    [Requirement("FMT-BREAK-027")]
    [DataRow($"from y in xs{ClauseBreak}orderby ", ", ", $"-y{ClauseBreak}select y", DisplayName = "Clause")]
    [DataRow("N(", ", ", "1)", DisplayName = "Argument list")]
    [DataRow("this[", $",{InputBreak}", "1]", DisplayName = "Index list")]
    public void LocalFunctionOutsideTheInterpolationWrapsTheListInCSharp10(string head, string separator, string tail)
    {
        AssertRuleResult(Build($"{head}{Call} + {Element}{separator}{tail}"),
                         Build($"{head}{LayOutCall(head, string.Empty)} + {Element}{BreakUnderElement(head)}{tail}"),
                         At(LanguageVersion.CSharp10));
    }

    /// <summary>
    /// Verifies the holding side: from C# 11 on, and in a verbatim string before, the line breaks are written into the
    /// interpolation, so the element spans several lines
    /// </summary>
    /// <param name="head">The expression up to the element</param>
    /// <param name="separator">The comma behind the element, with the line break as written</param>
    /// <param name="tail">The expression behind the comma</param>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    [Requirement("FMT-BREAK-027")]
    [DataRow($"from y in xs{ClauseBreak}orderby ", ", ", $"-y{ClauseBreak}select y", DisplayName = "Clause")]
    [DataRow("N(", ", ", "1)", DisplayName = "Argument list")]
    [DataRow("this[", $",{InputBreak}", "1]", DisplayName = "Index list")]
    public void ElementWhoseInterpolationHoldsLineBreaksWrapsTheList(string head, string separator, string tail)
    {
        var behindComma = $"{BreakUnderElement(head)}{tail}";

        AssertRuleResult(Build($"{head}{Element}{separator}{tail}"),
                         Build($"{head}$\"{{{LayOutCall(head, "$\"{")}}}\".Length{behindComma}"),
                         At(LanguageVersion.CSharp11));
        AssertRuleResult(Build($"{head}{VerbatimElement}{separator}{tail}"),
                         Build($"{head}$@\"{{{LayOutCall(head, "$@\"{")}}}\".Length{behindComma}"),
                         At(LanguageVersion.CSharp10));
    }

    /// <summary>
    /// Creates parse options for the given language version
    /// </summary>
    /// <param name="languageVersion">The language version</param>
    /// <returns>The parse options</returns>
    private static CSharpParseOptions At(LanguageVersion languageVersion)
    {
        return CSharpParseOptions.Default.WithLanguageVersion(languageVersion);
    }

    /// <summary>
    /// Gets the column of the token behind a part of the assigned expression
    /// </summary>
    /// <param name="head">The part of the expression</param>
    /// <returns>The zero-based column</returns>
    private static int GetColumnBehind(string head)
    {
        var line = $"        var r = {head}";

        return line.Length - (line.LastIndexOf('\n') + 1);
    }

    /// <summary>
    /// Gets the comma behind the element and the line break that puts the next element under it
    /// </summary>
    /// <param name="head">The expression up to the element</param>
    /// <returns>The comma, the line break, and the indentation</returns>
    private static string BreakUnderElement(string head)
    {
        return $",\n{new string(' ', GetColumnBehind(head))}";
    }

    /// <summary>
    /// Gets <see cref="Call"/> laid out over several lines, its block under the lambda's parameter
    /// </summary>
    /// <param name="head">The expression up to the element</param>
    /// <param name="stringStart">The part of the element in front of the call</param>
    /// <returns>The call</returns>
    private static string LayOutCall(string head, string stringStart)
    {
        var indentation = new string(' ', GetColumnBehind($"{head}{stringStart}xs.Count("));

        return $$"""
                 xs.Count(z =>
                 {{indentation}}{
                 {{indentation}}    [Obsolete]
                 {{indentation}}    bool F()
                 {{indentation}}    {
                 {{indentation}}        return true;
                 {{indentation}}    }

                 {{indentation}}    return F();
                 {{indentation}}})
                 """;
    }

    /// <summary>
    /// Builds a formatted class with a method that assigns the expression to a variable
    /// </summary>
    /// <param name="expression">The expression, which starts in column 16</param>
    /// <returns>The source text</returns>
    private static string Build(string expression)
    {
        return $$"""
                 using System;
                 using System.Linq;

                 class C
                 {
                     int this[int a, int b] => a + b;

                     void M(int[] xs)
                     {
                         var r = {{expression}};
                     }

                     int N(int a, int b)
                     {
                         return a + b;
                     }

                     int P(Func<int, int> f)
                     {
                         return f(1);
                     }
                 }
                 """;
    }

    #endregion // Methods
}
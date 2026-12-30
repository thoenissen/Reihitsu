using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests for the wrap of an <c>orderby</c> clause over the maximum line length: it breaks between its orderings first,
/// and a clause that fits is joined (FMT-BREAK-088)
/// </summary>
[TestClass]
public class WrapByWidthOrderByTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The maximum line length of the short fixtures
    /// </summary>
    private const int MaximumLineLength = 40;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example: the orderings of a clause that is too long break first, a chain inside one only
    /// when its line is still too long, and a clause that fits is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-088")]
    public void SpecExampleOrderingsOverTheMaximumBreakFirst()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;
                             using System.Linq;

                             class C
                             {
                                 void M(List<string> names, List<string> others, string separator)
                                 {
                                     var ordered = from name in names
                                                   orderby name.Length, others.Count(x => x == name), name.Trim()
                                                   select name;
                                     var ranked = from name in names
                                                  orderby others.Where(x => x == name).Distinct().Count(), name.Length
                                                  select name;
                                     var joined = from name in names
                                                  orderby name.Insert(0, separator).Trim().Replace(separator, "--"), name
                                                  select name;
                                     var sorted = from name in names
                                                  orderby name.Length,
                                                          name.Trim()
                                                  select name;
                                     var single = from name in names
                                                  orderby others.Where(x => x == name).Distinct().Concat(names).Count()
                                                  select name;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    void M(List<string> names, List<string> others, string separator)
                                    {
                                        var ordered = from name in names
                                                      orderby name.Length,
                                                              others.Count(x => x == name),
                                                              name.Trim()
                                                      select name;
                                        var ranked = from name in names
                                                     orderby others.Where(x => x == name).Distinct().Count(),
                                                             name.Length
                                                     select name;
                                        var joined = from name in names
                                                     orderby name.Insert(0, separator)
                                                                 .Trim()
                                                                 .Replace(separator, "--"),
                                                             name
                                                     select name;
                                        var sorted = from name in names
                                                     orderby name.Length, name.Trim()
                                                     select name;
                                        var single = from name in names
                                                     orderby others.Where(x => x == name)
                                                                   .Distinct()
                                                                   .Concat(names)
                                                                   .Count()
                                                     select name;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: a clause that is too long where it is written stays on one line when a break in
    /// front of it moves it to columns in which it fits
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-088")]
    [Requirement("FMT-PIPE-042")]
    public void SpecExampleAClauseThatFitsBehindALaterBreakIsJoined()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;
                             using System.Linq;

                             class C
                             {
                                 void M(dynamic registry, List<string> names, string section, int revision)
                                 {
                                     registry.FindModule(section, revision).Names = from name in names.Distinct()
                                                                                    orderby name.Length, name.Trim()
                                                                                    select name;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    void M(dynamic registry, List<string> names, string section, int revision)
                                    {
                                        registry.FindModule(section,
                                                            revision).Names = from name in names.Distinct()
                                                                              orderby name.Length, name.Trim()
                                                                              select name;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies both sides of the limit and the layout of a clause over it
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-088")]
    [DataRow("var q = from x in xs\n                orderby x.Abcdef, x.Gijk\n                select x;", "var q = from x in xs\n                orderby x.Abcdef, x.Gijk\n                select x;", DisplayName = "40 characters")]
    [DataRow("var q = from x in xs\n                orderby x.Abcdef, x.Gijkl\n                select x;", "var q = from x in xs\n                orderby x.Abcdef,\n                        x.Gijkl\n                select x;", DisplayName = "41 characters")]
    [DataRow("var q = from x in xs\n                orderby x.Abcdef, x.B, x.Gijkl\n                select x;", "var q = from x in xs\n                orderby x.Abcdef,\n                        x.B,\n                        x.Gijkl\n                select x;", DisplayName = "Three orderings")]
    [DataRow("var q = from x in xs\n                orderby x.Abcd descending, x.E\n                select x;", "var q = from x in xs\n                orderby x.Abcd descending,\n                        x.E\n                select x;", DisplayName = "Direction in front of a comma")]
    [DataRow("var q = from x in xs\n                orderby x.Abcd, /* c */ x.Efg\n                select x;", "var q = from x in xs\n                orderby x.Abcd, /* c */\n                        x.Efg\n                select x;", DisplayName = "Comment behind a comma")]
    [DataRow("var q = from x in xs\n                orderby x.A, Get(x, firsts, secnd)\n                select x;", "var q = from x in xs\n                orderby x.A,\n                        Get(x,\n                            firsts,\n                            secnd)\n                select x;", DisplayName = "List inside an ordering that is still too long")]
    [DataRow("var q = from x in xs\n                orderby Get(x, first, second)\n                select x;", "var q = from x in xs\n                orderby Get(x,\n                            first,\n                            second)\n                select x;", DisplayName = "One ordering")]
    [DataRow("Call(ab, from x in xs orderby x.Abcdefgh, x.Gijklm select x);", "Call(ab,\n             from x in xs\n             orderby x.Abcdefgh,\n                     x.Gijklm\n             select x);", DisplayName = "Clause inside a list")]
    public void ClauseBreaksFromOneCharacterOverTheMaximum(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that the clause is measured on the line its joined orderings give, whoever wrote the line breaks between them
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-088")]
    [Requirement("FMT-BREAK-075")]
    [DataRow("var q = from x in xs\n                orderby x.Abcdef,\n                        x.Gijkl\n                select x;", "var q = from x in xs\n                orderby x.Abcdef,\n                        x.Gijkl\n                select x;", DisplayName = "One ordering per line, over the maximum")]
    [DataRow("var q = from x in xs\n                orderby x.Abcdef,\n                        x.Gijk\n                select x;", "var q = from x in xs\n                orderby x.Abcdef, x.Gijk\n                select x;", DisplayName = "One ordering per line, within the maximum")]
    [DataRow("var q = from x in xs\n                orderby x.Abc,\n                        x.Defg, x.Hijkl\n                select x;", "var q = from x in xs\n                orderby x.Abc,\n                        x.Defg,\n                        x.Hijkl\n                select x;", DisplayName = "Some orderings on lines of their own, over the maximum")]
    public void LineBreaksTheAuthorWroteDoNotCount(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies the exception of the phase-stability requirement: of all phases run alone on the output, only the line-break
    /// phase changes it, and it only joins the clause that is wrapped because of its length
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-027")]
    public void OnlyTheLineBreakPhaseRunAloneJoinsAWrappedClause()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var output = NormalizeLineEndings(InMethod("var q = from x in xs\n                orderby x.Abcdef,\n                        x.Gijkl\n                select x;"),
                                              endOfLine);

            var change = PhaseStabilityCheck.FindChangingPhases(output, endOfLine, null).Single();

            Assert.AreEqual("LineBreakPhase", change.Phase);
            Assert.IsTrue(PhaseStabilityCheck.IsAccepted(change, null, MaximumLineLength),
                          $"The join of a clause over the maximum must be accepted: {change.Difference}");
            Assert.IsFalse(PhaseStabilityCheck.IsAccepted(change, null, MaximumLineLength + 1),
                           "The join of a clause within the maximum must stay a failure.");
        }
    }

    /// <summary>
    /// Puts a statement into a method
    /// </summary>
    /// <param name="statement">The statement, its later lines indented as in the document</param>
    /// <returns>The document</returns>
    private static string InMethod(string statement)
    {
        return $"class C\n{{\n    void M()\n    {{\n        {statement}\n    }}\n}}";
    }

    #endregion // Methods
}
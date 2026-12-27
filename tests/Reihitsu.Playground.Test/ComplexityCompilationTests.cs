using System;
using System.IO;
using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Playground.Test;

/// <summary>
/// Contains tests for the compilation the page counts in, and for the agreement of its totals with RH2009
/// </summary>
[TestClass]
public class ComplexityCompilationTests
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: an operator and a call count where the code or the .NET types declare what they bind
    /// to, and an operator on an unknown type does not count
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-022")]
    [Requirement("PLAY-024")]
    public void SpecExampleTypesOfTheCodeAndOfDotNetAreKnown()
    {
        using (var page = ComplexityPage.Show(ComplexitySamples.Types))
        {
            Assert.AreEqual("Simple: total 1, +1 &, Framework: total 1, +1 &, Package: total 0, Own: total 1, +1 recursion, OwnFramework: total 1, +1 recursion",
                            string.Join(", ", page.GetNoteTexts()));
            Assert.AreEqual(ComplexityPage.UnknownTypesLine, page.Line);
        }
    }

    /// <summary>
    /// Verifies the specification example: the implicit usings of a .NET console project stand in for missing directives
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-022")]
    public void SpecExampleImplicitUsingsCountAsPresent()
    {
        using (var page = ComplexityPage.Show(ComplexitySamples.ImplicitUsings))
        {
            Assert.AreSequenceEqual(new[] { "Framework: total 1", "+1 &" }, page.GetNoteTexts());
            Assert.AreEqual(string.Empty, page.Line);
        }
    }

    /// <summary>
    /// Verifies the specification example: a name that an implicit using makes ambiguous is unknown
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-022")]
    [Requirement("PLAY-024")]
    public void SpecExampleAmbiguousNameIsUnknown()
    {
        using (var page = ComplexityPage.Show(ComplexitySamples.Ambiguous))
        {
            Assert.AreSequenceEqual(new[] { "Tick: total 0" }, page.GetNoteTexts());
            Assert.AreEqual(ComplexityPage.UnknownTypesLine, page.Line);
        }
    }

    /// <summary>
    /// Verifies each implicit using: a type of its namespace is known without a directive
    /// </summary>
    /// <param name="type">A type of the namespace</param>
    /// <param name="member">A member of the type that gives a <c>bool</c></param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [DataRow("Uri", "IsFile", DisplayName = "System")]
    [DataRow("HashSet<int>", "Add(1)", DisplayName = "System.Collections.Generic")]
    [DataRow("FileInfo", "Exists", DisplayName = "System.IO")]
    [DataRow("int[]", "Any()", DisplayName = "System.Linq")]
    [DataRow("HttpResponseMessage", "IsSuccessStatusCode", DisplayName = "System.Net.Http")]
    [DataRow("CancellationToken", "IsCancellationRequested", DisplayName = "System.Threading")]
    [DataRow("Task", "IsCompleted", DisplayName = "System.Threading.Tasks")]
    public void EveryImplicitUsingCountsAsPresent(string type, string member)
    {
        using (var page = ComplexityPage.Show($"class C{{bool M({type} item, bool strict){{return item.{member} & strict;}}}}"))
        {
            Assert.AreSequenceEqual(new[] { "M: total 1", "+1 &" }, page.GetNoteTexts());
            Assert.AreEqual(string.Empty, page.Line);
        }
    }

    /// <summary>
    /// Verifies that no other namespace counts as imported, and that its types are known with their directive: the page brings
    /// along the whole base class library
    /// </summary>
    /// <param name="name">The namespace</param>
    /// <param name="type">A type of the namespace</param>
    /// <param name="member">A <c>bool</c> member of the type</param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [Requirement("PLAY-024")]
    [DataRow("System.Text.RegularExpressions", "Regex", "RightToLeft")]
    [DataRow("System.Xml.Linq", "XElement", "IsEmpty")]
    [DataRow("System.Data", "DataTable", "HasErrors")]
    [DataRow("System.Collections.Immutable", "ImmutableArray<int>", "IsDefault")]
    public void OtherNamespacesNeedTheirDirective(string name, string type, string member)
    {
        var source = $"class C{{bool M({type} item, bool strict){{return item.{member} & strict;}}}}";

        using (var page = ComplexityPage.Show(source))
        {
            Assert.AreSequenceEqual(new[] { "M: total 0" }, page.GetNoteTexts());
            Assert.AreEqual(ComplexityPage.UnknownTypesLine, page.Line);

            page.Format($"using {name};\n\n{source}");

            Assert.AreSequenceEqual(new[] { "M: total 1", "+1 &" }, page.GetNoteTexts());
            Assert.AreEqual(string.Empty, page.Line);
        }
    }

    /// <summary>
    /// Verifies that code with top-level statements is counted: its local function is judged, its statements are not
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-022")]
    public void LocalFunctionOfTopLevelStatementsIsCounted()
    {
        const string source = "Console.WriteLine(Factorial(3) > 1 ? 1 : 0);\n\nint Factorial(int n)\n{\n    return n > 1 ? n * Factorial(n - 1) : 1;\n}";

        Assert.AreSequenceEqual(new[] { "Factorial: total 2", "+1 ?:, +1 recursion" }, ComplexityPage.ShowNoteTexts(source));
    }

    /// <summary>
    /// Verifies that the page's totals are the numbers RH2009 computes for the output's code, member by member, whether RH2009
    /// reports the member or not; under LF and CRLF line endings
    /// </summary>
    /// <param name="source">Code whose judged members all have a block body</param>
    [TestMethod]
    [Requirement("PLAY-019")]
    [Requirement("PLAY-022")]
    [DataRow(ComplexitySamples.Structures, DisplayName = "structures")]
    [DataRow(ComplexitySamples.Wrapped, DisplayName = "wrapped")]
    [DataRow(ComplexitySamples.Limit, DisplayName = "limit")]
    [DataRow(ComplexitySamples.Flat, DisplayName = "flat")]
    [DataRow(ComplexitySamples.Lambdas, DisplayName = "lambdas")]
    [DataRow(ComplexitySamples.MarkedButJudged, DisplayName = "marked code")]
    [DataRow(ComplexitySamples.Types, DisplayName = "types")]
    [DataRow(ComplexitySamples.Ambiguous, DisplayName = "ambiguous name")]
    [DataRow(ComplexitySamples.PartialType, DisplayName = "partial type")]
    public void TotalsAreTheNumbersOfRH2009(string source)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            AssertTotalsAreTheNumbersOfRH2009(source.Replace("\n", endOfLine, StringComparison.Ordinal));
        }
    }

    /// <summary>
    /// Verifies the agreement with RH2009 on larger code: files of this test project, whose other types are unknown to the page
    /// </summary>
    /// <param name="name">The file's name</param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [DataRow("PlaygroundWidths.cs")]
    [DataRow("PlaygroundBrowserDocument.cs")]
    public void TotalsOfLargerCodeAreTheNumbersOfRH2009(string name)
    {
        var directory = Path.Combine(PlaygroundStyles.FindPlaygroundDirectory(), "..", "..", "tests", "Reihitsu.Playground.Test");

        AssertTotalsAreTheNumbersOfRH2009(File.ReadAllText(Path.Combine(directory, name)));
    }

    /// <summary>
    /// Verifies that the page calls exactly those members reported that RH2009 reports at its default limit
    /// </summary>
    /// <param name="source">The code</param>
    [TestMethod]
    [Requirement("PLAY-020")]
    [DataRow(ComplexitySamples.Limit, DisplayName = "above and at the limit")]
    [DataRow(ComplexitySamples.Flat, DisplayName = "nothing nested")]
    [DataRow(ComplexitySamples.Lambdas, DisplayName = "only lambdas nest")]
    public void MembersAboveTheLimitAreThoseRH2009Reports(string source)
    {
        using (var page = ComplexityPage.Show(source))
        {
            var rows = page.GetRows();
            var actual = page.GetTotals().Where(total => rows[total.Line - 1].Contains("above the limit of 15", StringComparison.Ordinal)).ToList();

            Assert.IsNotEmpty(rows);
            Assert.AreSequenceEqual(ComplexityReference.GetReports(page.Output), actual);
        }
    }

    /// <summary>
    /// Shows a source and asserts that the line and the total of each member are those RH2009 computes for the output
    /// </summary>
    /// <param name="source">Code whose judged members all have a block body</param>
    private static void AssertTotalsAreTheNumbersOfRH2009(string source)
    {
        using (var page = ComplexityPage.Show(source))
        {
            var expected = ComplexityReference.GetComplexities(page.Output);
            var actual = page.GetTotals();

            Assert.IsNotEmpty(expected);
            Assert.AreSequenceEqual(expected, actual, $"Expected: {string.Join(" ", expected)}\nActual: {string.Join(" ", actual)}");
        }
    }

    #endregion // Methods
}
using System;
using System.IO;
using System.Linq;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Playground.Test;

/// <summary>
/// Contains tests for what the page knows about the code it counts, and for the agreement of its totals with RH2009
/// </summary>
[TestClass]
public class ComplexityCompilationTests
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: the notes are there for code whose types and <c>using</c> directives are missing, and no
    /// line speaks of them; under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">The line ending of the input</param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public void SpecExampleUnknownTypesChangeNothing(string endOfLine)
    {
        using (var page = ComplexityPage.Show(ComplexitySamples.Unknown.Replace("\n", endOfLine, StringComparison.Ordinal)))
        {
            Assert.AreEqual(ComplexitySamples.UnknownNotes, page.GetNotes());
            Assert.AreEqual(string.Empty, page.Line);
        }
    }

    /// <summary>
    /// Verifies that the notes stay the same when the code holds the types and directives it lacked
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-022")]
    public void DeclaredTypesChangeNothing()
    {
        const string directives = "using System.Collections.Generic;\nusing System.Linq;\n\n";
        const string order = "\n\nabstract class Order\n{\n    public bool IsPaid { get; set; }\n\n    public abstract int Find(int id);\n}";

        Assert.AreEqual(ComplexitySamples.UnknownNotes, ComplexityPage.ShowNotes(directives + ComplexitySamples.Unknown + order));
    }

    /// <summary>
    /// Verifies the specification example: a symbol the code does not define leaves its <c>#if</c> out and its <c>#else</c> in, and
    /// one that the code defines counts
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-022")]
    public void SpecExampleOnlySymbolsOfTheCodeAreDefined()
    {
        Assert.AreSequenceEqual(new[] { "M: total 1", "+1 while", "N: total 1", "+1 if" }, ComplexityPage.ShowNoteTexts(ComplexitySamples.Symbols));
    }

    /// <summary>
    /// Verifies the specification example: a <c>partial</c> member marked only on its part without a body shows its notes when the
    /// parts write the .NET type of a parameter in two ways; under LF and CRLF line endings
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-022")]
    public void SpecExamplePartialMembersMarkedOnThePartWithoutABody()
    {
        Assert.AreEqual(ComplexitySamples.PartialMembersNotes, ComplexityPage.ShowNotes(ComplexitySamples.PartialMembers));
        Assert.AreEqual(ComplexitySamples.PartialMembersNotes,
                        ComplexityPage.ShowNotes(ComplexitySamples.PartialMembers.Replace("\n", "\r\n", StringComparison.Ordinal)));
    }

    /// <summary>
    /// Verifies one side of the match between the parts of a member marked on its part without a body: two ways to write the
    /// .NET type of a parameter show the notes
    /// </summary>
    /// <param name="definition">The part without a body</param>
    /// <param name="implementation">The part with the body</param>
    /// <param name="expected">The notes; empty for none</param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [DataRow("int M(System.Collections.Generic.List<int> v);", "int M(List<int> v) { return 1; }", "M: total 0", DisplayName = "type argument")]
    [DataRow("int M(global::System.DateTime v);", "int M(DateTime v) { return 1; }", "M: total 0", DisplayName = "struct behind global::")]
    [DataRow("int M(ref DateTime v);", "int M(ref System.DateTime v) { return 1; }", "M: total 0", DisplayName = "ref parameter")]
    [DataRow("int M(int a, System.TimeSpan b);", "int M(int a, TimeSpan b) { return 1; }", "M: total 0", DisplayName = "second parameter")]
    [DataRow("int M(int? v);", "int M(Nullable<int> v) { return 1; }", "M: total 0", DisplayName = "nullable value type")]
    [DataRow("int M((int, int) v);", "int M(ValueTuple<int, int> v) { return 1; }", "M: total 0", DisplayName = "tuple")]
    [DataRow("C(System.TimeSpan v);", "C(TimeSpan v) { }", "C: total 0", DisplayName = "constructor")]
    [DataRow("int this[System.TimeSpan v] { get; }", "int this[TimeSpan v] => 1;", "this: total 0", DisplayName = "indexer with an arrow")]
    [DataRow("int this[System.TimeSpan v] { get; }", "int this[TimeSpan v] { get { return 1; } }", "get: total 0", DisplayName = "indexer with an accessor")]
    public void PartsOfAMemberMatchWhenTheyWriteTheTypeOfAParameterInTwoWays(string definition, string implementation, string expected)
    {
        AssertNotesOfPartialMember(definition, implementation, expected);
    }

    /// <summary>
    /// Verifies the other side of the match between the parts of a member marked on its part without a body: no difference,
    /// and every difference other than two ways to write the .NET type of a parameter, shows none
    /// </summary>
    /// <param name="definition">The part without a body</param>
    /// <param name="implementation">The part with the body</param>
    /// <param name="expected">The notes; empty for none</param>
    [TestMethod]
    [Requirement("PLAY-022")]
    [DataRow("int M(System.DateTime v);", "int M(System.DateTime v) { return 1; }", "", DisplayName = "same type")]
    [DataRow("int M(System.DateTime v);", "int M(D v) { return 1; }", "", DisplayName = "alias of the code")]
    [DataRow("int M();", "int M() { return 1; }", "", DisplayName = "no parameter")]
    [DataRow("System.DateTime M(int v);", "DateTime M(int v) { return default; }", "", DisplayName = "return type")]
    [DataRow("System.DateTime P { get; }", "DateTime P => default;", "", DisplayName = "type of a property")]
    public void PartsOfAMemberWithoutTwoWaysToWriteTheTypeOfAParameterShowNoNotes(string definition, string implementation, string expected)
    {
        AssertNotesOfPartialMember(definition, implementation, expected);
    }

    /// <summary>
    /// Verifies that a mark on the part with the body leaves no notes, also where the parts write the type of a parameter in two
    /// ways
    /// </summary>
    /// <param name="definition">The part without a body</param>
    /// <param name="implementation">The part with the body</param>
    [TestMethod]
    [Requirement("PLAY-021")]
    [Requirement("PLAY-022")]
    [DataRow("int M(System.TimeSpan v);", "int M(TimeSpan v) { return 1; }", DisplayName = "method")]
    [DataRow("C(System.TimeSpan v);", "C(TimeSpan v) { }", DisplayName = "constructor")]
    [DataRow("int this[System.TimeSpan v] { get; }", "int this[TimeSpan v] => 1;", DisplayName = "indexer with an arrow")]
    [DataRow("int this[System.TimeSpan v] { get; }", "int this[TimeSpan v] { get { return 1; } }", DisplayName = "indexer with an accessor")]
    public void MarkOnThePartWithTheBodyLeavesNoNotes(string definition, string implementation)
    {
        var source = CreatePartialSource($"public partial {definition}", $"[GeneratedCode(\"t\", \"1\")] public partial {implementation}");

        using (var page = ComplexityPage.Show(source))
        {
            Assert.IsEmpty(page.GetNoteTexts());
            Assert.AreEqual(ComplexityPage.NoMemberLine, page.Line);
        }
    }

    /// <summary>
    /// Verifies that the page knows every type that has a C# keyword: the parts of a member match when one writes the keyword and
    /// the other the name of the type
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-022")]
    public void TypesWithAKeywordAreKnown()
    {
        var types = new[]
                    {
                        ("bool", "Boolean"),
                        ("byte", "Byte"),
                        ("sbyte", "SByte"),
                        ("char", "Char"),
                        ("decimal", "Decimal"),
                        ("double", "Double"),
                        ("float", "Single"),
                        ("int", "Int32"),
                        ("uint", "UInt32"),
                        ("nint", "IntPtr"),
                        ("nuint", "UIntPtr"),
                        ("long", "Int64"),
                        ("ulong", "UInt64"),
                        ("short", "Int16"),
                        ("ushort", "UInt16"),
                        ("object", "Object"),
                        ("string", "String")
                    };
        var definitions = types.Select(type => $"[GeneratedCode(\"t\", \"1\")] public partial int With_{type.Item1}(System.{type.Item2} v);");
        var implementations = types.Select(type => $"public partial int With_{type.Item1}({type.Item1} v) {{ return 1; }}");

        using (var page = ComplexityPage.Show(CreatePartialSource(string.Join(" ", definitions), string.Join(" ", implementations))))
        {
            Assert.AreEqual(string.Empty, string.Join(", ", page.GetNoteTexts()));
            Assert.AreEqual(ComplexityPage.NoMemberLine, page.Line);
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
    [DataRow(ComplexitySamples.Unknown, DisplayName = "unknown types")]
    [DataRow(ComplexitySamples.Symbols, DisplayName = "preprocessor symbols")]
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
    /// Asserts the notes of a member marked on its part without a body
    /// </summary>
    /// <param name="definition">The part without a body</param>
    /// <param name="implementation">The part with the body</param>
    /// <param name="expected">The notes; empty for none</param>
    private static void AssertNotesOfPartialMember(string definition, string implementation, string expected)
    {
        var source = CreatePartialSource($"[GeneratedCode(\"t\", \"1\")] public partial {definition}", $"public partial {implementation}");

        using (var page = ComplexityPage.Show(source))
        {
            Assert.AreEqual(expected, string.Join(", ", page.GetNoteTexts()));
            Assert.AreEqual(expected.Length > 0 ? string.Empty : ComplexityPage.NoMemberLine, page.Line);
        }
    }

    /// <summary>
    /// Creates a code whose class has two parts and that the formatter leaves unchanged
    /// </summary>
    /// <param name="first">The members of the first part</param>
    /// <param name="second">The members of the second part</param>
    /// <returns>The code</returns>
    private static string CreatePartialSource(string first, string second)
    {
        return $"using System; using System.CodeDom.Compiler; using System.Collections.Generic; using D = System.DateTime; partial class C {{ int /* c */ _c; {first} }} partial class C {{ {second} }}";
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
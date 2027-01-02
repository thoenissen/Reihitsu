using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit;

/// <summary>
/// Tests that the layout-only mode of the node-level entry point keeps the lines of inactive directives inside a part where the
/// disabled text of the document holds the opening of a string that can span lines, also where a phase would change the code around
/// those lines, such as their blank lines or a comment next to them. In every fixture, <c>·</c> marks a space and <c>→</c> a tab
/// </summary>
[TestClass]
public class ReihitsuFormatterLayoutOnlyModeKeptDirectiveLineTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The class <c>C</c>, whose only part is the class <c>D</c>, which moves two columns to the right. The gap in <c>D</c> stands
    /// between two members
    /// </summary>
    private const string Source = """
                                  class C {
                                    class D
                                    {
                                        int  _a;
                                  ⟨gap⟩
                                        void M()
                                        {
                                        }
                                    }
                                  }
                                  """;

    /// <summary>
    /// The class <c>C</c> laid out around the class <c>D</c>, which keeps its code
    /// </summary>
    private const string ExpectedSource = """
                                          class C
                                          {
                                              class D
                                              {
                                                  int  _a;
                                          ⟨gap⟩
                                                  void M()
                                                  {
                                                  }
                                              }
                                          }
                                          """;

    /// <summary>
    /// An uncompiled branch with directive lines inside a string that spans lines
    /// </summary>
    private const string Kept = """
                                #if NEVER
                                    string s = @"
                                  →#region··na→me···
                                  #pragma→warning disable X···
                                 #endregion···
                                ";
                                #endif
                                """;

    /// <summary>
    /// An uncompiled branch with directive lines next to a regular string
    /// </summary>
    private const string Ordinary = """
                                    #if NEVER
                                        string s = "a";
                                      #region··name···
                                      #pragma warning disable X···
                                     #endregion···
                                    #endif
                                    """;

    /// <summary>
    /// The uncompiled branch of <see cref="Ordinary"/> in a part that moves two columns to the right
    /// </summary>
    private const string FormattedOrdinary = """
                                             #if NEVER
                                                 string s = "a";
                                                 #region··name···
                                               #pragma warning disable X
                                                #endregion···
                                             #endif
                                             """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies that the directive lines inside the part stay as written, with their column and the whitespace at their end, whatever a
    /// phase would change next to them, and that the rest of the gap stays as written
    /// </summary>
    /// <param name="gap">The gap between the two members, with <c>⟨lines⟩</c> for the uncompiled branch</param>
    /// <param name="expectedGap">The gap in the output</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [DataRow("⟨lines⟩", "⟨lines⟩", DisplayName = "Missing blank line")]
    [DataRow("\n\n⟨lines⟩\n\n", "\n\n⟨lines⟩\n\n", DisplayName = "Too many blank lines")]
    [DataRow("\n⟨lines⟩\n", "\n⟨lines⟩\n", DisplayName = "One blank line")]
    [DataRow("\n······#region R\n⟨lines⟩\n······#endregion // R", "\n········#region R\n⟨lines⟩\n········#endregion // R", DisplayName = "Active region without blank lines")]
    [DataRow("\n⟨lines⟩\n\n······/// <summary>x</summary>", "\n⟨lines⟩\n\n········/// <summary>x</summary>", DisplayName = "Documentation comment on one line")]
    [DataRow("\n⟨lines⟩\n\n······//x", "\n⟨lines⟩\n\n········//x", DisplayName = "Comment without a space")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-PIPE-044")]
    public async Task DirectiveLinesInsideAPartStayAsWrittenNextToAnOpeningOfAString(string gap, string expectedGap)
    {
        await AssertFormatsAroundMembers(Source.Replace("⟨gap⟩", gap).Replace("⟨lines⟩", Kept),
                                         ExpectedSource.Replace("⟨gap⟩", expectedGap).Replace("⟨lines⟩", Kept));
    }

    /// <summary>
    /// Verifies the other side: next to a regular string, the region lines move with the part and the other directive line loses the
    /// whitespace at its end, while the blank lines and the comments next to them stay as written
    /// </summary>
    /// <param name="gap">The gap between the two members, with <c>⟨lines⟩</c> for the uncompiled branch</param>
    /// <param name="expectedGap">The gap in the output</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [DataRow("⟨lines⟩", "⟨lines⟩", DisplayName = "Missing blank line")]
    [DataRow("\n\n⟨lines⟩\n\n", "\n\n⟨lines⟩\n\n", DisplayName = "Too many blank lines")]
    [DataRow("\n⟨lines⟩\n", "\n⟨lines⟩\n", DisplayName = "One blank line")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-PIPE-044")]
    public async Task DirectiveLinesInsideAPartAreLaidOutNextToARegularString(string gap, string expectedGap)
    {
        await AssertFormatsAroundMembers(Source.Replace("⟨gap⟩", gap).Replace("⟨lines⟩", Ordinary),
                                         ExpectedSource.Replace("⟨gap⟩", expectedGap).Replace("⟨lines⟩", FormattedOrdinary));
    }

    /// <summary>
    /// Verifies that the lines of a conditional group nested in the uncompiled branch stay as written inside the part, with their
    /// column, their tabs, and the whitespace at their end, whichever directive of the group has whitespace a phase would remove
    /// </summary>
    /// <param name="group">The lines of the nested group</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [DataRow("··#if FOO\n··#elif→BAR···\n··#endif", DisplayName = "#elif")]
    [DataRow("··#if FOO\n··#else···\n··#endif", DisplayName = "#else")]
    [DataRow("··#if FOO\n··#endif···", DisplayName = "#endif")]
    [DataRow("··#if FOO···\n··#elif BAR···\n··#else···\n··#endif···", DisplayName = "Every directive of the group")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-PIPE-044")]
    public async Task NestedConditionalGroupInsideAPartStaysAsWrittenNextToAnOpeningOfAString(string group)
    {
        var gap = $"#if NEVER\n    string s = @\"\n{group}\n\";\n#endif";

        await AssertFormatsAroundMembers(Source.Replace("⟨gap⟩", gap),
                                         ExpectedSource.Replace("⟨gap⟩", gap));
    }

    /// <summary>
    /// Verifies the other side: next to a regular string, every line of a conditional group nested in the uncompiled branch loses the
    /// whitespace at its end inside the part and keeps its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-PIPE-044")]
    public async Task NestedConditionalGroupInsideAPartLosesWhitespaceAtTheEndOfItsLinesNextToARegularString()
    {
        const string gap = """
                           #if NEVER
                               string s = "a";
                             #if FOO···
                             #elif BAR···
                             #else···
                             #endif···
                           #endif
                           """;

        await AssertFormatsAroundMembers(Source.Replace("⟨gap⟩", gap),
                                         ExpectedSource.Replace("⟨gap⟩", gap.Replace("···", string.Empty)));
    }

    /// <summary>
    /// Verifies that the opening of a string in front of the target keeps the directive lines inside the part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-PIPE-044")]
    public async Task DirectiveLinesInsideAPartStayAsWrittenBehindAnOpeningOfAStringInFrontOfTheTarget()
    {
        const string front = "#if NEVER\nclass A\n{\n    string _s = @\"C:\\temp\";\n}\n#endif\n\n";

        await AssertFormatsAroundMembers(front + Source.Replace("⟨gap⟩", $"\n\n{Ordinary}\n\n"),
                                         front + ExpectedSource.Replace("⟨gap⟩", $"\n\n{Ordinary}\n\n"));
    }

    /// <summary>
    /// Verifies that a region line which keeps its column does not count as a line that would start left of the target's line: the part
    /// moves six columns to the left and keeps its code, the blank lines and the spaces included, although the region lines stand
    /// left of column six
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-PIPE-044")]
    public async Task PartKeepsItsCodeWhenItsKeptRegionLinesStandLeftOfTheDistanceItMoves()
    {
        const string source = """
                              class C {
                                        class D
                                        {
                                            int  _a;


                              ⟨lines⟩


                                            int _b;
                                        }
                              }
                              """;
        const string expected = """
                                class C
                                {
                                    class D
                                    {
                                        int  _a;


                                ⟨lines⟩


                                        int _b;
                                    }
                                }
                                """;

        await AssertFormatsAroundMembers(source.Replace("⟨lines⟩", Kept), expected.Replace("⟨lines⟩", Kept));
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
    /// Formats the class <c>C</c> in the layout-only mode, with its members as parts, under LF and CRLF, and asserts the document's text
    /// after one pass, and that a second pass leaves it unchanged
    /// </summary>
    /// <param name="inputWithMarkers">Input with whitespace markers</param>
    /// <param name="expectedWithMarkers">Expected output with whitespace markers</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertFormatsAroundMembers(string inputWithMarkers, string expectedWithMarkers)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var expected = NormalizeLineEndings(ShowWhitespace(expectedWithMarkers), endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var document = workspace.AddProject("TestProject", LanguageNames.CSharp)
                                        .AddDocument("Test.cs", SourceText.From(NormalizeLineEndings(ShowWhitespace(inputWithMarkers), endOfLine)));

                for (var pass = 1; pass <= 2; pass++)
                {
                    var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                    var target = root.DescendantNodes()
                                     .OfType<ClassDeclarationSyntax>()
                                     .Single(type => type.Identifier.Text == "C");
                    var parts = target.Members.Select(member => member.Span).ToList();
                    var result = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                   target,
                                                                                   parts,
                                                                                   cancellationToken: TestContext.CancellationToken);

                    Assert.IsNull(result.Unsupported, "The formatter must not refuse the target.");

                    document = result.Output;

                    var actual = (await document.GetTextAsync(TestContext.CancellationToken)).ToString();

                    Assert.AreEqual(expected, actual, $"Mismatch in pass {pass} under {DescribeLineEnding(endOfLine)} line endings.");
                }
            }
        }
    }

    #endregion // Methods
}
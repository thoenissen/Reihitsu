using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzer"/> and <see cref="RH5309PatternCombinatorsShouldBeFormattedCorrectlyCodeFixProvider"/> on what the rule reports
/// </summary>
[TestClass]
public class RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzerTests : BatchCodeFixTestsBase<RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzer, RH5309PatternCombinatorsShouldBeFormattedCorrectlyCodeFixProvider>
{
    #region Methods

    /// <summary>
    /// Wraps the given statements in a method body
    /// </summary>
    /// <param name="statements">The statements, indented for the method body</param>
    /// <returns>The source text</returns>
    private static string InMethod(string statements)
    {
        return $"class P\n{{\n    public int A {{ get; set; }}\n\n    public int B {{ get; set; }}\n\n    public P Q {{ get; set; }}\n}}\n\nclass C\n{{\n    void M(object o, P p, int x, int y, string s)\n    {{\n{statements}\n    }}\n\n    bool N(bool a, int b)\n    {{\n        return a;\n    }}\n}}";
    }

    /// <summary>
    /// Verifies the reports of the given statement, under LF and CRLF
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyReportsOfAStatement(string statement)
    {
        await Verify(ConvertEndOfLine(InMethod(statement), "\n"));
        await Verify(ConvertEndOfLine(InMethod(statement), "\r\n"));
    }

    /// <summary>
    /// Verifies the reports of the given statement, and that no fix is offered for any of them, under LF and CRLF
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyNoFixOfAStatement(string statement)
    {
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(InMethod(statement), "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(InMethod(statement), "\r\n"));
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the specification example: a combinator that ends its line is reported wherever the pattern stands, and a chain on one line is not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-001")]
    [Requirement("RH5309-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleCombinatorAtTheEndOfALineIsReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x, string s)
                                    {
                                        var a = x is 1 {|RH5309:or|}
                                            2 {|RH5309:or|}
                                            3;
                                        var b = s is { Length: 1 {|RH5309:or|}
                                                             2 };
                                        var c = x is 1 or 2 or 3;

                                        switch (x)
                                        {
                                            case > 1 {|RH5309:and|}
                                                < 5:
                                                break;
                                        }

                                        return x switch
                                               {
                                                   1 {|RH5309:or|}
                                                   2 => 3,
                                                   _ => 0
                                               };
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a combinator that starts its line outside its column is reported, and one in its column is not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-002")]
    [Requirement("RH5309-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleCombinatorOutsideItsColumnIsReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        var a = x is 1
                                            {|RH5309:or|} 2
                                            {|RH5309:or|} 3;
                                        var b = x is 1
                                                  or > 2
                                                     {|RH5309:and|} < 5;
                                        var c = x is 1
                                                  or > 2
                                                  and < 5;
                                        var d = x is not (1
                                                          or 2);

                                        return x switch
                                               {
                                                   1
                                                   or > 2
                                                      and < 5 => 3,
                                                   6
                                                     {|RH5309:or|} 7 => 4,
                                                   _ => 0
                                               };
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a comment that starts the line in the combinator's column keeps the line in place
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-002")]
    [Requirement("SHARED-COMMENT-011")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleCombinatorBehindACommentInItsColumnIsNotReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x, int y)
                                    {
                                        var a = x is 1
                                                  /* note */ or 2;
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: in a <c>for</c> header and in a tuple, only a combinator outside its column is reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-002")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleCombinatorOutsideItsColumnIsReportedInAForHeaderAndInATuple(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(object o, int x)
                                    {
                                        for (var i = 0; x is 1
                                                          or 2; i++)
                                        {
                                        }

                                        var a = (x is 1
                                                   or 2, 1);
                                        var b = (x is 1
                                            {|RH5309:or|} 2, 1);
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a combinator without its right pattern on its line is reported, also behind a comment, and one followed by a <c>not</c> is not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-003")]
    [Requirement("RH5309-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleCombinatorWithoutItsRightPatternIsReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x, int y)
                                    {
                                        var a = x is 1
                                                  {|RH5309:or|}
                                                  2;
                                        var b = x is 1
                                                  /* note */ {|RH5309:or|}
                                                  2;
                                        var c = x is 1
                                                  or not
                                                  2;
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a combinator above the brace or the parenthesis of a pattern that spans several lines is not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleCombinatorAboveAPatternThatStartsItsOwnLineIsNotReported(string endOfLine)
    {
        const string testCode = """
                                class P
                                {
                                    public int A { get; set; }

                                    public int B { get; set; }
                                }

                                class C
                                {
                                    void M(object o, int x)
                                    {
                                        var a = o is P
                                                  and
                                                  {
                                                      A: 1,
                                                      B: 2
                                                  };
                                        var b = x is 1
                                                  or
                                                  (
                                                      2
                                                      or 3
                                                  );
                                        var c = (o is P
                                                   and
                                                   {
                                                       A: 1,
                                                       B: 2
                                                   }, 1);

                                        for (var i = 0; o is P
                                                          and
                                                          {
                                                              A: 1,
                                                              B: 2
                                                          }; i++)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a combinator above a pattern on one line, above a list or positional pattern, and above any pattern of a <c>case</c> label is reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleCombinatorAboveAPatternThatJoinsItIsReported(string endOfLine)
    {
        const string testCode = """
                                class P
                                {
                                    public int A { get; set; }

                                    public int B { get; set; }
                                }

                                class C
                                {
                                    void M(object o, int x)
                                    {
                                        var a = o is P
                                                  {|RH5309:and|}
                                                  { A: 1 };
                                        var b = (o is P
                                                   {|RH5309:and|}
                                                   { A: 1 }, 1);
                                        var c = o is (1, 1)
                                                  {|RH5309:or|}
                                                  (
                                                      2,
                                                      3
                                                  );

                                        switch (o)
                                        {
                                            case P
                                                 {|RH5309:and|}
                                                 {
                                                     A: 1,
                                                     B: 2
                                                 }:
                                                break;
                                        }
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a combinator in the middle of a line is reported when its chain is wrapped at another combinator
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-004")]
    [Requirement("RH5309-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleCombinatorInTheMiddleOfALineIsReportedInAChainWrappedAtAnotherOne(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x, int y)
                                    {
                                        var a = x is 1 {|RH5309:or|} 2
                                                  or 3;
                                        var b = x is 1
                                                  or > 2 {|RH5309:and|} < 5;
                                        var c = y is 1 or 2
                                                && x is 1
                                                     or 3;
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a combinator in the middle of a line is reported next to a pattern that spans several lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-004")]
    [Requirement("RH5309-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleCombinatorNextToAPatternThatSpansSeveralLinesIsReported(string endOfLine)
    {
        const string testCode = """
                                class P
                                {
                                    public int A { get; set; }

                                    public int B { get; set; }
                                }

                                class C
                                {
                                    void M(P o, object p, int x, string s)
                                    {
                                        var a = o is P
                                                  {
                                                      A: 1,
                                                      B: 2
                                                  } {|RH5309:or|} null;
                                        var b = o is not
                                                  {
                                                      A: 1,
                                                      B: 2
                                                  } {|RH5309:or|} null;
                                        var c = x is 1 {|RH5309:or|} (
                                                              2
                                                              or 3
                                                          );
                                        var d = p is (1, 1) {|RH5309:or|} (
                                                                 2,
                                                                 3
                                                             );
                                        var e = s is null {|RH5309:or|} [
                                                                 'a',
                                                                 'b'
                                                             ];

                                        switch (o)
                                        {
                                            case P {|RH5309:and|} {
                                                     A: 1,
                                                     B: 2
                                                 }:
                                                break;
                                        }
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a combinator is not reported in a chain on one line, in a <c>for</c> header or a tuple next to a pattern that spans several lines, or next to a string that spans several lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-004")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleCombinatorOfAChainThatIsNotWrappedIsNotReported(string endOfLine)
    {
        const string testCode = """"
                                class P
                                {
                                    public int A { get; set; }

                                    public int B { get; set; }
                                }

                                class C
                                {
                                    void M(object o, string s)
                                    {
                                        var a = o is P { A: 1, B: 2 } or null;
                                        var b = (o is P and {
                                                                A: 1,
                                                                B: 2
                                                            }, 1);

                                        for (var i = 0; o is P and {
                                                                       A: 1,
                                                                       B: 2
                                                                   }; i++)
                                        {
                                        }

                                        var c = s is """
                                                     a
                                                     """ or "b";
                                    }
                                }
                                """";

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a combinator in the middle of a line is reported in front of a comment that spans several lines only when its right pattern does not stand behind the end of that comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-001")]
    [Requirement("RH5309-007")]
    [Requirement("SHARED-COMMENT-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleCombinatorInFrontOfACommentThatSpansLinesIsJudgedByThePlaceOfItsRightPattern(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x, int y)
                                    {
                                        var a = x is 1 or /* one
                                                             two */ 2;
                                        var b = x is 1 {|RH5309:or|} /* one
                                                             two */
                                                  2;
                                        var c = x is 1 {|RH5309:or|}
                                                  /* one
                                                     two */ 2;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a combinator behind the end of a comment that spans several lines is judged as one on the line the comment starts on
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-001")]
    [Requirement("RH5309-002")]
    [Requirement("RH5309-007")]
    [Requirement("SHARED-COMMENT-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleCombinatorBehindTheEndOfACommentIsJudgedByThePlaceTheCommentStartsAt(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x, int y)
                                    {
                                        var a = x is 1
                                                  /* one
                                           two */ {|RH5309:or|} 2;
                                        var b = x is 1 /* one
                                                          two */ or 2;
                                        var c = x is 1 /* one
                                                          two */ {|RH5309:or|}
                                                  2;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a combinator that starts its line is reported in front of a comment that spans several lines only when its right pattern does not stand behind the end of that comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-003")]
    [Requirement("RH5309-007")]
    [Requirement("SHARED-COMMENT-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleCombinatorThatStartsItsLineInFrontOfACommentThatSpansLinesIsJudgedByThePlaceOfItsRightPattern(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x, int y)
                                    {
                                        var a = x is 1
                                                  or /* one
                                                        two */ 2;
                                        var b = x is 1
                                                  {|RH5309:or|} /* one
                                                        two */
                                                  2;
                                        var c = x is 1
                                                  {|RH5309:or|}
                                                  /* one
                                                     two */ 2;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a line break inside a comment next to a combinator does not wrap the chain, and one next to another combinator does
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-004")]
    [Requirement("RH5309-007")]
    [Requirement("SHARED-COMMENT-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleLineBreakInsideACommentDoesNotWrapTheChain(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x, int y)
                                    {
                                        var a = x is 1 /* one
                                                          two */ {|RH5309:or|} 2
                                                  or 3;
                                        var b = x is 1 /* one
                                                          two */ or 2 or 3;
                                        var c = x is 1 {|RH5309:or|} /* one
                                                             two */ 2
                                                  or 3;
                                        var d = x is 1 or /* one
                                                             two */ 2 or 3;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a combinator further along the chain is not reported next to a property pattern on one line, or in a tuple
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-004")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleFurtherCombinatorOfAChainThatIsNotWrappedIsNotReported(string endOfLine)
    {
        const string testCode = """
                                class P
                                {
                                    public int A { get; set; }

                                    public int B { get; set; }
                                }

                                class Q
                                {
                                }

                                class C
                                {
                                    void M(object o)
                                    {
                                        var a = o is P { A: 1, B: 2 } or null or Q;
                                        var b = (o is P {
                                                            A: 1,
                                                            B: 2
                                                        } or null or Q, 1);
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a combinator that starts its line in its column, followed by its right pattern, is not reported
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-002")]
    [DataRow("        var a = x is 1\n                  or 2\n                  or 3\n                  or 4;", DisplayName = "Every combinator of a chain")]
    [DataRow("        var a = x is > 1\n                  and < 5\n                  or 7;", DisplayName = "Conjunction inside a disjunction behind is")]
    [DataRow("        var a = o is P\n                  and {\n                          A: 1\n                      };", DisplayName = "Brace that spans lines on its line")]
    [DataRow("        var a = o is P\n                  and not\n                  {\n                      A: 1\n                  };", DisplayName = "Combinator followed by a single not")]
    [DataRow("        var a = s is ['a', .. \"b\"\n                              or \"c\"];", DisplayName = "Slice pattern")]
    [DataRow("        var a = x is\n                1\n                  or 2;", DisplayName = "Break behind is")]
    public async Task CombinatorInTheRightPlaceIsNotReported(string statement)
    {
        await VerifyReportsOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a combinator that starts its line outside its column is reported, whichever pattern its column comes from
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-002")]
    [DataRow("        var a = x is 1\n                 {|RH5309:or|} 2;", DisplayName = "One column to the left")]
    [DataRow("        var a = x is 1\n                   {|RH5309:or|} 2;", DisplayName = "One column to the right")]
    [DataRow("        var a = x is 1\n                     {|RH5309:or|} 2;", DisplayName = "Under the pattern instead of the is")]
    [DataRow("        var a = x is 1\n                  or 2\n                    {|RH5309:or|} 3\n                  or 4;", DisplayName = "Middle combinator only")]
    [DataRow("        var a = x switch\n                {\n                    1\n                      {|RH5309:or|} 2\n                    or 3 => 1,\n                    _ => 0\n                };", DisplayName = "First combinator of an arm")]
    [DataRow("        var a = x switch\n                {\n                    1\n                    or > 2\n                    {|RH5309:and|} < 5 => 1,\n                    _ => 0\n                };", DisplayName = "Conjunction of an arm under the first pattern")]
    [DataRow("        var a = x is not (1\n                  {|RH5309:or|} 2);", DisplayName = "Chain in parentheses under the is")]
    [DataRow("        var a = o is P\n                    {|RH5309:and|}\n                    {\n                        A: 1\n                    };", DisplayName = "Above a brace that starts its own line")]
    [DataRow("        var a = x is 1\n                     {|RH5309:or|} 2\n                && y is 1\n                     or 2;", DisplayName = "First of two chains in a condition")]
    public async Task CombinatorOutsideItsColumnIsReported(string statement)
    {
        await VerifyReportsOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a comment that starts the line is judged in the place of the combinator behind it
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-002")]
    [Requirement("SHARED-COMMENT-011")]
    [DataRow("        var a = x is 1\n                  /** note */ or 2;", DisplayName = "Documentation comment in the column")]
    [DataRow("        var a = x is 1\n          /* a */ {|RH5309:or|} 2;", DisplayName = "Block comment outside the column, combinator in it")]
    [DataRow("        var a = x is 1\n             // note\n                  or 2;", DisplayName = "Line comment on the line above")]
    [DataRow("        var a = x is 1\n                  or /* note */ 2;", DisplayName = "Comment behind the combinator in its column")]
    public async Task CommentThatStartsTheLineIsJudgedInThePlaceOfTheCombinator(string statement)
    {
        await VerifyReportsOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a combinator behind the closing line of a comment that spans several lines does not start its line, so it is reported in every column
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-002")]
    [Requirement("SHARED-COMMENT-012")]
    [DataRow("        var a = x is 1\n                  /* one\n                     two */ {|RH5309:or|} 2;", DisplayName = "Combinator outside its column")]
    [DataRow("        var a = x is 1\n                  /* one\n           two */ {|RH5309:or|} 2;", DisplayName = "Combinator in its column")]
    public async Task CombinatorBehindTheClosingLineOfACommentIsReported(string statement)
    {
        await VerifyNoFixOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a combinator below a directive or disabled text is judged by its own column
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-002")]
    [DataRow("        var a = x is 1\n#pragma warning disable CS0168\n                  or 2;", DisplayName = "Pragma, in the column")]
    [DataRow("        var a = x is 1\n#if UNDEFINED\n                  or 3\n#endif\n                  or 2;", DisplayName = "Disabled text, in the column")]
    [DataRow("        var a = x is 1\n#pragma warning disable CS0168\n                    {|RH5309:or|} 2;", DisplayName = "Pragma, outside the column")]
    public async Task DirectiveInFrontOfTheCombinatorDoesNotMatter(string statement)
    {
        await VerifyReportsOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a combinator is not reported above a delimiter the formatter starts on a line of its own
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-003")]
    [DataRow("        var a = o is P\n                  and\n                  {\n                  };", DisplayName = "Empty braces that span lines")]
    [DataRow("        var a = o is P\n                  and\n\n                  {\n                      A: 1\n                  };", DisplayName = "Blank line above the brace")]
    [DataRow("        switch (x)\n        {\n            case (\n                     1\n                     or\n                     (\n                         2\n                         or 3\n                     )\n                 ):\n                break;\n        }", DisplayName = "Parenthesis inside a parenthesized pattern of a case label")]
    [DataRow("        switch (o)\n        {\n            case P { Q: null\n                        or\n                        {\n                            A: 1\n                        } }:\n                break;\n        }", DisplayName = "Subpattern of a pattern of a case label")]
    [DataRow("        switch (x)\n        {\n            case 1 when o is P\n                          and\n                          {\n                              A: 1\n                          }:\n                break;\n        }", DisplayName = "When clause of a case label")]
    [DataRow("        var a = s is ['a', .. null\n                              or\n                              {\n                                  Length: 1\n                              }];", DisplayName = "Right operand in a slice")]
    public async Task CombinatorAboveAPatternThatStartsItsOwnLineIsNotReported(string statement)
    {
        await VerifyReportsOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a combinator without its right pattern on its line is reported above every pattern the formatter joins with it
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-003")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|}\n                  2;", DisplayName = "Constant pattern")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|}\n\n                  2;", DisplayName = "Blank line")]
    [DataRow("        var a = o is null\n                  {|RH5309:or|}\n                  P\n                  {\n                      A: 1\n                  };", DisplayName = "Property pattern with a type")]
    [DataRow("        var a = o is P\n                  {|RH5309:and|}\n                  not\n                  {\n                      A: 1\n                  };", DisplayName = "Not in front of a brace")]
    [DataRow("        var a = s is null\n                  {|RH5309:or|}\n                  [\n                      'a',\n                      'b'\n                  ];", DisplayName = "List pattern that spans lines")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|}\n                  (2 or 3);", DisplayName = "Parenthesized pattern on one line")]
    [DataRow("        switch (x)\n        {\n            case 1\n                 {|RH5309:or|}\n                 (\n                     2\n                     or 3\n                 ):\n                break;\n        }", DisplayName = "Parenthesis that spans lines in a case label")]
    [DataRow("        switch (p)\n        {\n            case not null\n                 {|RH5309:and|}\n                 {\n                     A: 1\n                 }:\n                break;\n        }", DisplayName = "Behind a not in a case label")]
    public async Task CombinatorAboveAPatternThatJoinsItIsReported(string statement)
    {
        await VerifyReportsOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text between a combinator and a brace that starts its own line keeps the combinator reported, without a fix
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-003")]
    [Requirement("RH5309-007")]
    [DataRow("        var a = o is P\n                  {|RH5309:and|} // note\n                  {\n                      A: 1\n                  };", DisplayName = "Comment behind the combinator")]
    [DataRow("        var a = o is P\n                  {|RH5309:and|}\n                  /* note */\n                  {\n                      A: 1\n                  };", DisplayName = "Comment on its own line")]
    [DataRow("        var a = o is P\n                  {|RH5309:and|} /* one\n            two */\n                  {\n                      A: 1\n                  };", DisplayName = "Brace below a comment that spans lines")]
    [DataRow("        var a = o is P\n                  {|RH5309:and|}\n#pragma warning disable CS0168\n                  {\n                      A: 1\n                  };", DisplayName = "Directive")]
    [DataRow("        var a = o is P\n                  {|RH5309:and|}\n#if UNDEFINED\n                  null and\n#endif\n                  {\n                      A: 1\n                  };", DisplayName = "Disabled text")]
    public async Task CommentOrDirectiveAboveAPatternThatStartsItsOwnLineKeepsTheReport(string statement)
    {
        await VerifyNoFixOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a combinator in the middle of a line is reported in every chain that is wrapped
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-004")]
    [DataRow("        var a = x is 1 {|RH5309:or|} 2\n                  or 3\n                  or 4;", DisplayName = "First of three combinators")]
    [DataRow("        var a = x is 1\n                  or 2\n                  or 3 {|RH5309:or|} 4;", DisplayName = "Last of three combinators")]
    [DataRow("        var a = x is > 1 {|RH5309:and|} < 5\n                  or 7;", DisplayName = "Conjunction next to a wrapped disjunction")]
    [DataRow("        var a = o is string {|RH5309:or|} P\n                  and\n                  {\n                      A: 1\n                  };", DisplayName = "Next to a combinator above a brace")]
    [DataRow("        var a = o is P\n                  {\n                  } {|RH5309:or|} null;", DisplayName = "Empty braces that span lines")]
    [DataRow("        var a = o is P\n                  {\n                      A: 1\n                  } {|RH5309:or|} null {|RH5309:or|} string;", DisplayName = "Further combinator behind a pattern that spans lines")]
    [DataRow("        var a = p is null {|RH5309:or|} not\n                             {\n                                 A: 1\n                             };", DisplayName = "Not in front of the right pattern")]
    [DataRow("        var a = o is null {|RH5309:or|} System.Collections.DictionaryEntry(\n                                                                  1,\n                                                                  2\n                                                              );", DisplayName = "Type and positional pattern that spans lines")]
    [DataRow("        var a = x is 1 or 2 && y is 1 {|RH5309:or|} 2\n                                 or 3;", DisplayName = "Two chains on one line")]
    public async Task CombinatorInTheMiddleOfALineIsReportedInAWrappedChain(string statement)
    {
        await VerifyReportsOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a combinator in the middle of a line is not reported next to a pattern over several lines that does not wrap its chain
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-004")]
    [DataRow("        var a = p is not not\n                  {\n                      A: 1\n                  } or null;", DisplayName = "Behind a double not")]
    [DataRow("        var a = x is 1\n                     + 2 or 7;", DisplayName = "Constant expression")]
    [DataRow("        var a = x is > 1\n                       + 2 or 0;", DisplayName = "Relational pattern")]
    [DataRow("        var a = s is @\"a\n        b\" or \"c\";", DisplayName = "Verbatim string")]
    public async Task CombinatorInTheMiddleOfALineIsNotReportedNextToAnotherPatternThatSpansLines(string statement)
    {
        await VerifyReportsOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a pattern that spans several lines is no reason to report a combinator in a <c>for</c> header or a tuple
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-004")]
    [DataRow("        var a = (s is null or [\n                                  'a',\n                                  'b'\n                              ], 1);", DisplayName = "List pattern in a tuple")]
    [DataRow("        var a = (x is 1 or (\n                               2\n                               or 3\n                           ), 1);", DisplayName = "Parenthesized pattern in a tuple")]
    [DataRow("        var a = (o is null or not (\n                                      1,\n                                      2\n                                  ), 1);", DisplayName = "Positional pattern behind a not in a tuple")]
    [DataRow("        for (var a = o is P {\n                                A: 1\n                            } or null; a; a = false)\n        {\n        }", DisplayName = "Initializer of a header")]
    [DataRow("        for (var a = true; a; a = o is P {\n                                             A: 1\n                                         } or null)\n        {\n        }", DisplayName = "Incrementor of a header")]
    [DataRow("        var a = (N(o is P {\n                              A: 1\n                          } or null, 1), 1);", DisplayName = "Call in a tuple")]
    public async Task CombinatorNextToAPatternThatSpansLinesIsNotReportedInAJoinedChain(string statement)
    {
        await VerifyReportsOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a line break next to a combinator wraps the chain in a <c>for</c> header or a tuple, so a combinator in the middle of a line is reported
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-004")]
    [DataRow("        var a = (x is 1 {|RH5309:or|} 2\n                   or 3, 1);", DisplayName = "Tuple")]
    [DataRow("        for (var i = 0; x is 1\n                          or 2 {|RH5309:or|} 3; i++)\n        {\n        }", DisplayName = "Header")]
    public async Task CombinatorOfAJoinedChainWithALineBreakNextToAnotherOneIsReported(string statement)
    {
        await VerifyReportsOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a pattern that spans several lines wraps its chain where braces stand between the chain and the <c>for</c> header or the tuple
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-004")]
    [DataRow("        (System.Func<bool>, int) a = (() =>\n                                      {\n                                          return o is P\n                                                   {\n                                                       A: 1\n                                                   } {|RH5309:or|} null;\n                                      },\n                                      1);", DisplayName = "Block of a lambda in a tuple")]
    [DataRow("        var a = (y switch\n                 {\n                     _ => o is P\n                            {\n                                A: 1\n                            } {|RH5309:or|} null\n                 },\n                 1);", DisplayName = "Arm of a switch expression in a tuple")]
    [DataRow("        for (var a = new System.Diagnostics.ProcessStartInfo\n                     {\n                         CreateNoWindow = o is P\n                                            {\n                                                A: 1\n                                            } {|RH5309:or|} null\n                     };\n             a != null;\n             a = null)\n        {\n        }", DisplayName = "Object initializer in a header")]
    [DataRow("        var a = (new\n                 {\n                     F = o is P\n                           {\n                               A: 1\n                           } {|RH5309:or|} null\n                 },\n                 1);", DisplayName = "Member of an anonymous object in a tuple")]
    [DataRow("        for (var i = 0; i < 1; i++)\n            y = o is P\n                  {\n                      A: 1\n                  } {|RH5309:or|} null ? 1 : 2;", DisplayName = "Statement of a for loop")]
    public async Task CombinatorBehindBracesInAJoinedConstructIsReported(string statement)
    {
        await VerifyReportsOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a combinator whose left and right pattern are separated from it only by comments that span several lines stands in the middle of a line, and is not reported in a chain that is not wrapped
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-004")]
    [Requirement("SHARED-COMMENT-012")]
    [DataRow("        var a = x is 1 /** one\n            two */ or 2;", DisplayName = "Documentation comment in front of the combinator")]
    [DataRow("        var a = x is 1 or /** one\n            two */ 2;", DisplayName = "Documentation comment behind the combinator")]
    [DataRow("        var a = x is 1 /* one\n            two */ or /* three\n            four */ 2;", DisplayName = "Comments on both sides")]
    [DataRow("        var a = x is 1 /* one\n            two */ /* three\n            four */ or 2;", DisplayName = "Two comments in front of the combinator")]
    [DataRow("        var a = x is 1 or /* one */ /* two\n            three */ 2;", DisplayName = "Comment on one line in front of the one that spans lines")]
    [DataRow("        var a = x is 1 or 2 /* one\n            two */ or 3 or 4;", DisplayName = "In front of the middle combinator")]
    [DataRow("        var a = x is 1 or 2 or 3 or /* one\n            two */ 4;", DisplayName = "Behind the last combinator")]
    [DataRow("        var a = (x is 1 /* one\n            two */ or 2, 1);", DisplayName = "In front of the combinator in a tuple")]
    [DataRow("        var a = (x is 1 or /* one\n            two */ 2, 1);", DisplayName = "Behind the combinator in a tuple")]
    [DataRow("        switch (x)\n        {\n            case 1 /* one\n                two */ or 2:\n                break;\n            case 3 or /* one\n                two */ 4:\n                break;\n        }", DisplayName = "Case labels")]
    public async Task CombinatorNextToACommentThatSpansLinesIsNotReportedInAChainThatIsNotWrapped(string statement)
    {
        await VerifyReportsOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a combinator that starts its line in its column is not reported next to a comment that spans several lines, when its right pattern follows on its line or behind the end of that comment
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-002")]
    [Requirement("RH5309-003")]
    [Requirement("SHARED-COMMENT-012")]
    [DataRow("        var a = x is 1\n                  or /** one\n            two */ 2;", DisplayName = "Documentation comment")]
    [DataRow("        var a = x is 1\n                  /* one */ or /* two\n            three */ 2;", DisplayName = "Comment in the column in front of the combinator")]
    [DataRow("        var a = x is 1\n                  or 2\n                  or /* one\n            two */ 3\n                  or 4;", DisplayName = "Middle combinator")]
    [DataRow("        var a = (x is 1\n                   or /* one\n            two */ 2, 1);", DisplayName = "Tuple")]
    [DataRow("        var a = o is P\n                  and /* one\n            two */ {\n                              A: 1\n                          };", DisplayName = "In front of a brace that spans lines")]
    [DataRow("        var a = x is 1 /* one\n            two */\n                  or 2;", DisplayName = "Combinator on a line of its own below the comment")]
    public async Task CombinatorInItsColumnNextToACommentThatSpansLinesIsNotReported(string statement)
    {
        await VerifyReportsOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a combinator that starts its line outside its column is reported when its right pattern stands behind the end of a comment that spans several lines, without a fix
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-002")]
    [Requirement("SHARED-COMMENT-012")]
    [DataRow("        var a = x is 1\n                    {|RH5309:or|} /* one\n            two */ 2;", DisplayName = "Block comment")]
    [DataRow("        var a = x is 1\n                    {|RH5309:or|} /** one\n            two */ 2;", DisplayName = "Documentation comment")]
    public async Task CombinatorOutsideItsColumnInFrontOfACommentThatSpansLinesIsReported(string statement)
    {
        await VerifyNoFixOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a combinator in the middle of a line next to a comment that spans several lines is reported in a wrapped chain, without a fix
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-004")]
    [Requirement("SHARED-COMMENT-012")]
    [DataRow("        var a = x is 1\n                  or 2 /* one\n            two */ {|RH5309:or|} 3;", DisplayName = "In front of the last combinator, wrapped at the first one")]
    [DataRow("        var a = x is 1\n                  or 2 {|RH5309:or|} /* one\n            two */ 3;", DisplayName = "Behind the last combinator, wrapped at the first one")]
    [DataRow("        var a = o is P {|RH5309:and|} /* one\n            two */ {\n                       A: 1\n                   };", DisplayName = "In front of a brace that spans lines")]
    [DataRow("        var a = o is P\n                  {\n                      A: 1\n                  } /* one\n            two */ {|RH5309:or|} null;", DisplayName = "Behind a brace that spans lines")]
    [DataRow("        var a = (x is 1 /* one\n            two */ {|RH5309:or|} 2\n                   or 3, 1);", DisplayName = "Tuple")]
    public async Task CombinatorNextToACommentThatSpansLinesIsReportedInAWrappedChain(string statement)
    {
        await VerifyNoFixOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a combinator whose right pattern is missing while the chain stands on one line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-001")]
    public async Task CombinatorWithoutARightPatternOnOneLineIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int x)
                                    {
                                        return (x is 1 or 2 or );
                                    }
                                }
                                """;

        await Verify(testCode, static test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        var a = x is 1 {|#0:or|}
                                            2 {|#1:or|}
                                            3;
                                        var b = x is 1 {|#2:or|} 2
                                                  or 3;
                                        var c = x is 1
                                            {|#3:or|} 2;

                                        switch (x)
                                        {
                                            case > 1 {|#4:and|}
                                                < 5:
                                                break;
                                        }

                                        return x switch
                                               {
                                                   1 {|#5:or|}
                                                   2 => 3,
                                                   _ => 0
                                               };
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M(int x)
                                     {
                                         var a = x is 1
                                                   or 2
                                                   or 3;
                                         var b = x is 1
                                                   or 2
                                                   or 3;
                                         var c = x is 1
                                                   or 2;

                                         switch (x)
                                         {
                                             case > 1
                                                  and < 5:
                                                 break;
                                         }

                                         return x switch
                                                {
                                                    1
                                                    or 2 => 3,
                                                    _ => 0
                                                };
                                     }
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 6));
    }

    #endregion // BatchCodeFixTestsBase
}
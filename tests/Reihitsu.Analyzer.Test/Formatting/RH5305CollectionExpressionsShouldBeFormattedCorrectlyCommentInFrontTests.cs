using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for a comment or a directive in front of the opening bracket of a collection expression that <see cref="RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzer"/> reports, and for the fix it withholds
/// </summary>
[TestClass]
public class RH5305CollectionExpressionsShouldBeFormattedCorrectlyCommentInFrontTests : BatchCodeFixTestsBase<RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzer, RH5305CollectionExpressionsShouldBeFormattedCorrectlyCodeFixProvider>
{
    #region Constants

    /// <summary>
    /// A comment on the line of the token in front of the list, which starts on the next line
    /// </summary>
    private const string SameLineComment = " // c\n            ";

    /// <summary>
    /// A comment on a line of its own between the token in front of the list and the list
    /// </summary>
    private const string OwnLineComment = "\n            // c\n            ";

    /// <summary>
    /// The reported list
    /// </summary>
    private const string WrappedList = "{|RH5305:[1,\n             2]|}";

    /// <summary>
    /// The list as the fix lays it out
    /// </summary>
    private const string FixedList = "[\n                1,\n                2\n            ]";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Creates the source of a class with the given member
    /// </summary>
    /// <param name="member">The member, in which <c>§</c> marks the place of the list</param>
    /// <param name="gap">The text between the token in front of the list and the list</param>
    /// <param name="list">The list</param>
    /// <returns>The source</returns>
    private static string CreateSource(string member, string gap, string list)
    {
        const string source = """
                              using System;
                              using System.Collections.Generic;

                              class C
                              {
                                  §

                                  static int N(int[] v, int[] w = null)
                                  {
                                      return 0;
                                  }

                                  static int N(int v, int[] w)
                                  {
                                      return 0;
                                  }
                              }

                              class D(int[] v = null)
                              {
                                  public int[] V;
                              }

                              class A(int[] v = null) : Attribute
                              {
                                  public int[] V;
                              }
                              """;

        return source.Replace("§", member.Replace("§", gap + list))
                     .Replace("\r\n", "\n");
    }

    /// <summary>
    /// Verifies that a comment between the opening bracket and the token in front of it, at a place where another rule forbids it,
    /// does not keep the collection expression from being reported but withholds its fix, on the line of the token in front as on a
    /// line of its own
    /// </summary>
    /// <param name="member">The member that holds the list, whose place is marked</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyNoFixIsOfferedBehindAComment(string member)
    {
        foreach (var gap in new[] { SameLineComment, OwnLineComment })
        {
            await VerifyNoCodeFixIsOffered(CreateSource(member, gap, WrappedList));
            await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(CreateSource(member, gap, WrappedList)));
        }
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies that a comment between the opening bracket and the operator in front of it, at a place where another rule forbids
    /// it, does not keep the collection expression from being reported but withholds its fix, on the line of the token in front as
    /// on a line of its own
    /// </summary>
    /// <param name="member">The member that holds the list, whose place is marked</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("void M(int[] x) { int[] a = x ??§; }")]
    [DataRow("void M() { int[] a =§; }")]
    [DataRow("int[] _f =§;")]
    [DataRow("int[] P { get; } =§;")]
    [DataRow("void M(int[] x) { x =§; }")]
    [DataRow("object M() => new D { V =§ };")]
    [DataRow("int[] M() =>§;")]
    [DataRow("int[] P =>§;")]
    [DataRow("void M(bool b, int[] x) { int[] a = b ?§ : x; }")]
    [DataRow("void M(bool b, int[] x) { int[] a = b ? x :§; }")]
    [Requirement("SHARED-FIX-019")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    public async Task NoFixIsOfferedBehindACommentAnotherRuleForbidsBehindAnOperator(string member)
    {
        await VerifyNoFixIsOfferedBehindAComment(member);
    }

    /// <summary>
    /// Verifies that a comment between the opening bracket and the token of an argument list or a cast in front of it, at a place
    /// where another rule forbids it, does not keep the collection expression from being reported but withholds its fix, on the line
    /// of the token in front as on a line of its own
    /// </summary>
    /// <param name="member">The member that holds the list, whose place is marked</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("void M() { N(§); }")]
    [DataRow("void M() { N(1,§); }")]
    [DataRow("void M() { N([1],§); }")]
    [DataRow("void M() { N(v:§); }")]
    [DataRow("[A(§)] void M() { }")]
    [DataRow("[A(V =§)] void M() { }")]
    [DataRow("void M() { foreach (var i in (int[])§) { } }")]
    [DataRow("class E() : D(§);")]
    [Requirement("SHARED-FIX-019")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    public async Task NoFixIsOfferedBehindACommentAnotherRuleForbidsInAnArgumentListOrBehindACast(string member)
    {
        await VerifyNoFixIsOfferedBehindAComment(member);
    }

    /// <summary>
    /// Verifies that a comment between the opening bracket and the token in front of it that no rule reports for its place
    /// leaves the fix offered, on the line of the token in front as on a line of its own, and that the fix changes nothing
    /// but the collection expression
    /// </summary>
    /// <param name="member">The member that holds the list, whose place is marked</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("int[] M() { return§; }")]
    [DataRow("IEnumerable<int[]> M() { yield return§; }")]
    [DataRow("void M() { var a = (int[])§; }")]
    [DataRow("void M() { int[] a = (§); }")]
    [DataRow("void M() { Func<int[]> f = () =>§; }")]
    [DataRow("int[] M(int x) { return x switch { 1 =>§, _ => null }; }")]
    [Requirement("SHARED-FIX-019")]
    [Requirement("RH5305-004")]
    [Requirement("SHARED-FIX-006")]
    public async Task FixIsOfferedBehindACommentNoRuleForbidsAtItsPlace(string member)
    {
        foreach (var gap in new[] { SameLineComment, OwnLineComment })
        {
            await VerifyCodeFixWithEndOfLine(CreateSource(member, gap, WrappedList), CreateSource(member, gap, FixedList), "\n");
            await VerifyCodeFixWithEndOfLine(CreateSource(member, gap, WrappedList), CreateSource(member, gap, FixedList), "\r\n");
        }
    }

    /// <summary>
    /// Verifies that every kind of comment withholds the fix at a place where another rule forbids it and leaves the fix
    /// offered at another place
    /// </summary>
    /// <param name="comment">The comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("// c")]
    [DataRow("/* c */")]
    [DataRow("/// c")]
    [DataRow("/** c */")]
    [Requirement("SHARED-FIX-019")]
    public async Task EveryKindOfCommentInFrontOfTheBracketIsJudgedAlike(string comment)
    {
        foreach (var gap in new[] { SameLineComment.Replace("// c", comment), OwnLineComment.Replace("// c", comment) })
        {
            await VerifyNoCodeFixIsOffered(CreateSource("void M() { int[] a =§; }", gap, WrappedList));
            await VerifyCodeFixWithEndOfLine(CreateSource("int[] M() { return§; }", gap, WrappedList),
                                             CreateSource("int[] M() { return§; }", gap, FixedList),
                                             "\n");
        }
    }

    /// <summary>
    /// Verifies that a misplaced comment withholds the fix also when a directive stands with it in the gap in front of the
    /// bracket, and that a directive or disabled text alone leaves the report and the fix
    /// </summary>
    /// <param name="directive">The directive</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("#pragma warning disable CS0168\n")]
    [DataRow("#if NEVER\n9\n#endif\n")]
    [Requirement("SHARED-FIX-019")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    public async Task DirectiveInFrontOfTheBracketDoesNotDecideAboutTheFix(string directive)
    {
        var gap = $"\n{directive}            ";
        var gapWithComment = $" // c\n{directive}            ";

        await VerifyCodeFixWithEndOfLine(CreateSource("void M() { int[] a =§; }", gap, WrappedList),
                                         CreateSource("void M() { int[] a =§; }", gap, FixedList),
                                         "\n");
        await VerifyCodeFixWithEndOfLine(CreateSource("void M() { int[] a =§; }", gap, WrappedList),
                                         CreateSource("void M() { int[] a =§; }", gap, FixedList),
                                         "\r\n");
        await VerifyNoCodeFixIsOffered(CreateSource("void M() { int[] a =§; }", gapWithComment, WrappedList));
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(CreateSource("void M() { int[] a =§; }", gapWithComment, WrappedList)));
    }

    /// <summary>
    /// Verifies that a misplaced comment withholds the fix also where the rule that reports it is turned off, and where it
    /// stands between two other comments
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-019")]
    public async Task NoFixIsOfferedWhereTheRuleOfTheCommentIsTurnedOff()
    {
        await VerifyNoCodeFixIsOffered($"#pragma warning disable RH5042\n{CreateSource("void M() { int[] a =§; }", OwnLineComment, WrappedList)}");
        await VerifyNoCodeFixIsOffered(CreateSource("void M() { int[] a =§; }",
                                                    $"{SameLineComment}/* d */\n            // e\n            ",
                                                    WrappedList));
    }

    /// <summary>
    /// Verifies that a collection expression without a comment in front of it is reported and fixed in every place, an
    /// interpolation included
    /// </summary>
    /// <param name="member">The member that holds the list, whose place is marked</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("void M() { var a = $\"{ N(§) }\"; }")]
    [DataRow("void M() { var a = $@\"{ N(§) }\"; }")]
    [DataRow("int[] M() { return§; }")]
    [DataRow("void M() { N(§, [2]); }")]
    [Requirement("RH5305-002")]
    [Requirement("RH5305-004")]
    public async Task ElementsOutOfColumnAreFixedInEveryParent(string member)
    {
        const string gap = "\n            ";
        var list = $"{{|RH5305:{FixedList.Replace("\n                1", "\n              1")}|}}";

        await VerifyCodeFixWithEndOfLine(CreateSource(member, gap, list), CreateSource(member, gap, FixedList), "\n");
        await VerifyCodeFixWithEndOfLine(CreateSource(member, gap, list), CreateSource(member, gap, FixedList), "\r\n");
    }

    /// <summary>
    /// Verifies that a comment behind the previous element of a surrounding list and one above the element that is a
    /// reported collection expression leave the fix offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-019")]
    [Requirement("RH5305-004")]
    public async Task FixIsOfferedBehindACommentInASurroundingList(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      int[][] a = [
                                                      [0], // first row
                                                      {|RH5305:[1,
                                                       2]|},

                                                      // last row
                                                      {|RH5305:[3,
                                                       4]|}
                                                  ];
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           int[][] a = [
                                                           [0], // first row
                                                           [
                                                               1,
                                                               2
                                                           ],

                                                           // last row
                                                           [
                                                               3,
                                                               4
                                                           ]
                                                       ];
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind the comma of a tuple leaves the fix offered, and that the fix joins the line breaks of
    /// the collection expression, as the formatter joins them in a tuple
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-019")]
    [Requirement("RH5305-004")]
    [Requirement("FMT-BREAK-100")]
    public async Task FixIsOfferedBehindACommentInATuple(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      (int, int[]) t = (1, // c
                                                        {|RH5305:[1,
                                                         2]|});
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           (int, int[]) t = (1, // c
                                                             [1, 2]);
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All corrects every list in one application but those behind a misplaced comment, also where a
    /// withheld one stands in or around a corrected one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-019")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllLeavesOnlyTheListsWhoseOwnFixIsWithheld(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      int[] a =
                                          // withheld
                                          {|RH5305:[1,
                                           2]|};
                                      int[] b = {|RH5305:[3,
                                                 4]|};
                                      int[][] c = {|RH5305:[N(
                                                       // inside a corrected one
                                                       {|RH5305:[5,
                                                        6]|}),
                                                   [7]]|};
                                      int[][] d =
                                          // around a corrected one
                                          {|RH5305:[{|RH5305:[8,
                                            9]|},
                                           [10]]|};
                                  }

                                  static int[] N(int[] x)
                                  {
                                      return x;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           int[] a =
                                               // withheld
                                               {|RH5305:[1,
                                                2]|};
                                           int[] b = [
                                                         3,
                                                         4
                                                     ];
                                           int[][] c = [
                                                           N(
                                                               // inside a corrected one
                                                               {|RH5305:[5,
                                                                6]|}),
                                                           [7]
                                                       ];
                                           int[][] d =
                                               // around a corrected one
                                               {|RH5305:[[
                                                    8,
                                                    9
                                                ],
                                                [10]]|};
                                       }

                                       static int[] N(int[] x)
                                       {
                                           return x;
                                       }
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test =>
                     {
                         // The diagnostics whose fix is withheld stay and are marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      int[] a = {|#0:[1,
                                                 2]|};
                                      int[] b = {|#1:[3,
                                                 4]|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           int[] a = [
                                                         1,
                                                         2
                                                     ];
                                           int[] b = [
                                                         3,
                                                         4
                                                     ];
                                       }
                                   }
                                   """;

        return new FixAllScenario(source,
                                  fixedSource,
                                  Diagnostics(RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
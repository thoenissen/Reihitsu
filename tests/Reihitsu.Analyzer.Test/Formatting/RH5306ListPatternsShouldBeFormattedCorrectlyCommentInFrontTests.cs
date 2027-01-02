using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for a comment or a directive in front of the opening bracket of a list pattern that <see cref="RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzer"/> reports, and for the fix it withholds
/// </summary>
[TestClass]
public class RH5306ListPatternsShouldBeFormattedCorrectlyCommentInFrontTests : BatchCodeFixTestsBase<RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzer, RH5306ListPatternsShouldBeFormattedCorrectlyCodeFixProvider>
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
    private const string WrappedList = "{|RH5306:[1,\n             2]|}";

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

                                  static void N(bool v)
                                  {
                                  }
                              }

                              class D
                              {
                                  public int[] V;
                              }
                              """;

        return source.Replace("§", member.Replace("§", gap + list))
                     .Replace("\r\n", "\n");
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies that a comment between the opening bracket and the token in front of it, at a place where another rule
    /// forbids it, does not keep the list pattern from being reported but withholds its fix, on the line of the token in
    /// front as on a line of its own
    /// </summary>
    /// <param name="member">The member that holds the list, whose place is marked</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("bool M(int[] v) { return v is§; }")]
    [DataRow("bool M(int[] v) => v is§;")]
    [DataRow("void M(int[] v) { N(v is§); }")]
    [DataRow("void M(int[] v) { N(v is not§); }")]
    [DataRow("void M(int[] v) { if (v is not§) { } }")]
    [DataRow("void M(int[] v) { while (v is null or§) { } }")]
    [Requirement("SHARED-FIX-019")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    public async Task NoFixIsOfferedBehindACommentAnotherRuleForbids(string member)
    {
        foreach (var gap in new[] { SameLineComment, OwnLineComment })
        {
            await VerifyNoCodeFixIsOffered(CreateSource(member, gap, WrappedList));
            await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(CreateSource(member, gap, WrappedList)));
        }
    }

    /// <summary>
    /// Verifies that a comment between the opening bracket and the token in front of it that no rule reports for its place
    /// leaves the fix offered, on the line of the token in front as on a line of its own, and that the fix changes nothing
    /// but the list pattern
    /// </summary>
    /// <param name="member">The member that holds the list, whose place is marked</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("bool M(int[] v) { return v is not§; }")]
    [DataRow("bool M(int[] v) { return v is { } and§; }")]
    [DataRow("bool M(int[] v) { return v is null or§; }")]
    [DataRow("void M(int[] v) { switch (v) { case§: break; } }")]
    [DataRow("bool M(int[] v) { return v switch {§ => true, _ => false }; }")]
    [DataRow("bool M(int[] v) { return v switch { [] => false,§ => true, _ => false }; }")]
    [DataRow("bool M(D d) { return d is { V:§ }; }")]
    [DataRow("bool M(int[] v) { return v is (§); }")]
    [DataRow("bool M(int[] v) { return v is null or not§; }")]
    [Requirement("SHARED-FIX-019")]
    [Requirement("RH5306-004")]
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
            await VerifyNoCodeFixIsOffered(CreateSource("bool M(int[] v) { return v is§; }", gap, WrappedList));
            await VerifyCodeFixWithEndOfLine(CreateSource("bool M(int[] v) { return v switch {§ => true, _ => false }; }", gap, WrappedList),
                                             CreateSource("bool M(int[] v) { return v switch {§ => true, _ => false }; }", gap, FixedList),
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
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    public async Task DirectiveInFrontOfTheBracketDoesNotDecideAboutTheFix(string directive)
    {
        var gap = $"\n{directive}            ";
        var gapWithComment = $" // c\n{directive}            ";

        await VerifyCodeFixWithEndOfLine(CreateSource("bool M(int[] v) { return v is§; }", gap, WrappedList),
                                         CreateSource("bool M(int[] v) { return v is§; }", gap, FixedList),
                                         "\n");
        await VerifyCodeFixWithEndOfLine(CreateSource("bool M(int[] v) { return v is§; }", gap, WrappedList),
                                         CreateSource("bool M(int[] v) { return v is§; }", gap, FixedList),
                                         "\r\n");
        await VerifyNoCodeFixIsOffered(CreateSource("bool M(int[] v) { return v is§; }", gapWithComment, WrappedList));
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(CreateSource("bool M(int[] v) { return v is§; }",
                                                                                      gapWithComment,
                                                                                      WrappedList)));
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
        await VerifyNoCodeFixIsOffered("#pragma warning disable RH5049\n"
                                       + CreateSource("bool M(int[] v) { return v is§; }", OwnLineComment, WrappedList));
        await VerifyNoCodeFixIsOffered(CreateSource("bool M(int[] v) { return v is§; }",
                                                    $"{SameLineComment}/* d */\n            // e\n            ",
                                                    WrappedList));
    }

    /// <summary>
    /// Verifies that a list pattern without a comment in front of it is reported and fixed in every place, an interpolation
    /// included
    /// </summary>
    /// <param name="member">The member that holds the list, whose place is marked</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("string M(int[] v) { return $\"{ v is§ }\"; }")]
    [DataRow("string M(int[] v) { return $@\"{ v is§ }\"; }")]
    [DataRow("bool M(int[] v) { return v is§; }")]
    [DataRow("void M(int[] v) { switch (v) { case§ when v != null: break; } }")]
    [DataRow("bool M(int[] v) { return v is { } and§; }")]
    [Requirement("RH5306-002")]
    [Requirement("RH5306-004")]
    public async Task ElementsOutOfColumnAreFixedInEveryParent(string member)
    {
        const string gap = "\n            ";
        var list = $"{{|RH5306:{FixedList.Replace("\n                1", "\n              1")}|}}";

        await VerifyCodeFixWithEndOfLine(CreateSource(member, gap, list), CreateSource(member, gap, FixedList), "\n");
        await VerifyCodeFixWithEndOfLine(CreateSource(member, gap, list), CreateSource(member, gap, FixedList), "\r\n");
    }

    /// <summary>
    /// Verifies that a comment behind the previous element of a surrounding list and one above the element that is a
    /// reported list pattern leave the fix offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-019")]
    [Requirement("RH5306-004")]
    public async Task FixIsOfferedBehindACommentInASurroundingList(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[][] v)
                                  {
                                      return v is [
                                                      [0], // first row
                                                      {|RH5306:[1,
                                                       2]|},

                                                      // last row
                                                      {|RH5306:[3,
                                                       4]|}
                                                  ];
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       bool M(int[][] v)
                                       {
                                           return v is [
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
    /// Verifies that Fix All corrects every list in one application but those behind a misplaced comment, also where a
    /// withheld one stands around a corrected one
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
                                  void M(int[] v, int[][] w, D[] x)
                                  {
                                      var a = v is // withheld
                                              {|RH5306:[1,
                                               2]|};
                                      var b = v is {|RH5306:[3,
                                                    4]|};
                                      var c = x is {|RH5306:[{ P: var p } and { Q: true },
                                                    { V: {|RH5306:[5,
                                                          6]|} }]|};
                                      var d = w is
                                              // around a corrected one
                                              {|RH5306:[{|RH5306:[8,
                                                9]|},
                                               [10]]|};
                                  }
                              }

                              class D
                              {
                                  public int[] V;

                                  public int[] P;

                                  public bool Q;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int[] v, int[][] w, D[] x)
                                       {
                                           var a = v is // withheld
                                                   {|RH5306:[1,
                                                    2]|};
                                           var b = v is [
                                                            3,
                                                            4
                                                        ];
                                           var c = x is [
                                                            { P: var p } and { Q: true },
                                                            { V: [
                                                                     5,
                                                                     6
                                                                 ] }
                                                        ];
                                           var d = w is
                                                   // around a corrected one
                                                   {|RH5306:[[
                                                        8,
                                                        9
                                                    ],
                                                    [10]]|};
                                       }
                                   }

                                   class D
                                   {
                                       public int[] V;

                                       public int[] P;

                                       public bool Q;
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

    /// <summary>
    /// Verifies that a reported list pattern that is an inner pattern of a reported list pattern is laid out with the outer
    /// one, and that Fix All corrects both in one application
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5306-004")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllCorrectsAReportedListPatternInsideAReportedListPatternInOneApplication(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  bool M(int[][] v)
                                  {
                                      return v is {|RH5306:[{|RH5306:[1,
                                          2]|},
                                          [3]]|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       bool M(int[][] v)
                                       {
                                           return v is [
                                                           [
                                                               1,
                                                               2
                                                           ],
                                                           [3]
                                                       ];
                                       }
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine), ConvertEndOfLine(fixedSource, endOfLine), static test => test.NumberOfFixAllIterations = 1);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string source = """
                              class C
                              {
                                  void M(int[] v)
                                  {
                                      var a = v is {|#0:[1,
                                                    2]|};
                                      var b = v is {|#1:[3,
                                                    4]|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int[] v)
                                       {
                                           var a = v is [
                                                            1,
                                                            2
                                                        ];
                                           var b = v is [
                                                            3,
                                                            4
                                                        ];
                                       }
                                   }
                                   """;

        return new FixAllScenario(source,
                                  fixedSource,
                                  Diagnostics(RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
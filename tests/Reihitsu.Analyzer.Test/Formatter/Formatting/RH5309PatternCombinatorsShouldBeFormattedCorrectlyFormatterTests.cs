using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

using FormatterPass = Reihitsu.Formatter.Test.Helpers.FormatterPass;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzer"/>
/// </summary>
[TestClass]
public class RH5309PatternCombinatorsShouldBeFormattedCorrectlyFormatterTests : FormatterTestsBase<RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter clears every reported combinator of a chain
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-001")]
    [Requirement("RH5309-002")]
    [Requirement("RH5309-004")]
    [Requirement("FMT-BREAK-017")]
    [Requirement("FMT-INDENT-019")]
    public async Task VerifyFormatterLaysOutTheChain()
    {
        const string source = """
                              class C
                              {
                                  int M(int x)
                                  {
                                      var a = x is 1 {|RH5309:or|}
                                          2 {|RH5309:or|}
                                          3;
                                      var b = x is 1 {|RH5309:or|} 2
                                                or 3;
                                      var c = x is 1
                                          {|RH5309:or|} 2;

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
        const string fixedSource = """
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

        await VerifyFormatter(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the formatter clears a combinator without its right pattern on its line and leaves one above a brace that starts its own line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-003")]
    [Requirement("FMT-BREAK-017")]
    [Requirement("FMT-BREAK-022")]
    public async Task VerifyFormatterJoinsLoneCombinatorsWithTheirRightPatterns()
    {
        const string source = """
                              class P
                              {
                                  public int A { get; set; }

                                  public int B { get; set; }
                              }

                              class C
                              {
                                  void M(object o, int x)
                                  {
                                      var a = x is 1
                                                {|RH5309:or|}
                                                2;
                                      var b = x is 1
                                                /* note */ {|RH5309:or|}
                                                2;
                                      var c = o is P {|RH5309:and|}
                                                {
                                                    A: 1,
                                                    B: 2
                                                };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class P
                                   {
                                       public int A { get; set; }

                                       public int B { get; set; }
                                   }

                                   class C
                                   {
                                       void M(object o, int x)
                                       {
                                           var a = x is 1
                                                     or 2;
                                           var b = x is 1
                                                     /* note */ or 2;
                                           var c = o is P
                                                     and
                                                     {
                                                         A: 1,
                                                         B: 2
                                                     };
                                       }
                                   }
                                   """;

        await VerifyFormatter(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the formatter clears a combinator in the middle of a line next to a pattern that spans several lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-004")]
    [Requirement("FMT-BREAK-017")]
    [Requirement("FMT-BREAK-022")]
    public async Task VerifyFormatterFormatsTheCodeInsideThePatterns()
    {
        const string source = """
                              class P
                              {
                                  public int A { get; set; }

                                  public int B { get; set; }
                              }

                              class C
                              {
                                  void M(object o, int x)
                                  {
                                      var a = x is >  1 {|RH5309:or|}
                                          2;
                                      var b = o is P {|RH5309:and|} { A: 1,
                                                           B: 2 };
                                      var c = N(1,2) is 1 {|RH5309:or|}
                                          2;
                                      var d = o is P
                                                {
                                                    A: 1,
                                                    B: 2
                                                } {|RH5309:or|} null;
                                      var e = x is 1 {|RH5309:or|} (2
                                                         or 3);

                                      switch (o)
                                      {
                                          case P {|RH5309:and|} {
                                                   A: 1,
                                                   B: 2
                                               } {|RH5309:or|}
                                               null:
                                              break;
                                      }
                                  }

                                  int N(int a, int b)
                                  {
                                      return a + b;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class P
                                   {
                                       public int A { get; set; }

                                       public int B { get; set; }
                                   }

                                   class C
                                   {
                                       void M(object o, int x)
                                       {
                                           var a = x is > 1
                                                     or 2;
                                           var b = o is P
                                                     and
                                                     {
                                                         A: 1,
                                                         B: 2
                                                     };
                                           var c = N(1, 2) is 1
                                                           or 2;
                                           var d = o is P
                                                     {
                                                         A: 1,
                                                         B: 2
                                                     }
                                                     or null;
                                           var e = x is 1
                                                     or
                                                     (
                                                         2
                                                         or 3
                                                     );

                                           switch (o)
                                           {
                                               case P
                                                    and {
                                                        A: 1,
                                                        B: 2
                                                    }
                                                    or null:
                                                   break;
                                           }
                                       }

                                       int N(int a, int b)
                                       {
                                           return a + b;
                                       }
                                   }
                                   """;

        await VerifyFormatter(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the formatter clears a combinator in a <c>for</c> header and in a tuple by writing the chain on one line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-001")]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-100")]
    public async Task VerifyFormatterWritesTheChainOnOneLineInAForHeaderAndInATuple()
    {
        const string source = """
                              class C
                              {
                                  void M(int x, int y)
                                  {
                                      for (var i = 0; x is 1 {|RH5309:or|}
                                                           2; i++)
                                      {
                                      }

                                      var a = (x is 1 {|RH5309:or|}
                                                   2, 1);
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int x, int y)
                                       {
                                           for (var i = 0; x is 1 or 2; i++)
                                           {
                                           }

                                           var a = (x is 1 or 2, 1);
                                       }
                                   }
                                   """;

        await VerifyFormatter(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a combinator the formatter leaves alone above a brace or a parenthesis is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-003")]
    [Requirement("SHARED-DIAG-010")]
    public async Task CombinatorsAboveADelimiterTheFormatterStartsOnItsOwnLineAreNotReported()
    {
        const string source = """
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
                                  }
                              }
                              """;

        await VerifyFormatter(source);
    }

    /// <summary>
    /// Verifies that the layout the formatter gives a <c>for</c> header that is too long for one line, and a tuple whose pattern holds a comment, is not reported, and that the formatter keeps it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-002")]
    [Requirement("RH5309-003")]
    [Requirement("SHARED-DIAG-010")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task CombinatorsOfAConstructTheFormatterKeepsOnSeveralLinesAreNotReported(string endOfLine)
    {
        const string testCode = """
                                class P
                                {
                                    public int A { get; set; }

                                    public int B { get; set; }
                                }

                                class C
                                {
                                    void M(object someObjectWithAVeryLongName, int someValueWithALongName)
                                    {
                                        for (var index = 0;
                                             someObjectWithAVeryLongName is P
                                                                         and
                                                                         {
                                                                             A: 1000000001 or 1000000002 or 1000000003 or 1000000004 or 1000000005 or 1000000006,
                                                                             B: 1000000002 or 1000000003 or 1000000004
                                                                         };
                                             index++)
                                        {
                                        }

                                        for (var index = 0;
                                             someValueWithALongName is 1000000001
                                                                    or 1000000002
                                                                    or 1000000003
                                                                    or 1000000004
                                                                    or 1000000005
                                                                    or 1000000006
                                                                    or 1000000007
                                                                    or 1000000008
                                                                    or 1000000009
                                                                    or 1000000010;
                                             index++)
                                        {
                                        }

                                        var a = (someObjectWithAVeryLongName is P
                                                                             and
                                                                             {
                                                                                 // note
                                                                                 A: 1,
                                                                                 B: 2
                                                                             },
                                                 1);
                                    }
                                }
                                """;

        var source = testCode.Replace("\r\n", "\n").Replace("\n", endOfLine);

        await Verify(source);

        Assert.AreEqual(source, FormatterPass.Format(source, endOfLine, null), "The formatter must keep the code as written.");
    }

    /// <summary>
    /// Verifies that a combinator the formatter leaves in the middle of a line, next to a pattern over several lines that does not wrap its chain, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-004")]
    [Requirement("SHARED-DIAG-010")]
    public async Task CombinatorsInTheMiddleOfALineThatTheFormatterKeepsAreNotReported()
    {
        const string source = """"
                              class C
                              {
                                  void M(string s)
                                  {
                                      var a = s is """
                                                   a
                                                   """ or "b";
                                      var b = s is null or "b";
                                  }
                              }
                              """";

        await VerifyFormatter(source);
    }

    #endregion // Tests
}
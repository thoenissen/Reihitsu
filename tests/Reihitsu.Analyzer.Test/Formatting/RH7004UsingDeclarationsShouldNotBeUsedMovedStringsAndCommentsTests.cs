using System;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider"/> on moved statements that hold a string
/// literal or a delimited comment that spans lines: a line inside a raw string literal moves as the line of the literal's
/// opening quotes moves, and a later line of any other string or of a comment keeps its column
/// </summary>
[TestClass]
public class RH7004UsingDeclarationsShouldNotBeUsedMovedStringsAndCommentsTests : BatchCodeFixTestsBase<RH7004UsingDeclarationsShouldNotBeUsedAnalyzer, RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying the specification example: every line of an interpolated raw string literal moves the four columns with
    /// the statements
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-008")]
    public async Task InterpolatedRawStringMovesWithTheStatements(string endOfLine)
    {
        const string source = """"
                              using System.IO;

                              class C
                              {
                                  string M(int x)
                                  {
                                      {|RH7004:using|} var s = new MemoryStream();
                                      var t = $"""
                                               a {x}
                                               """;

                                      return t;
                                  }
                              }
                              """";

        const string fixedSource = """"
                                   using System.IO;

                                   class C
                                   {
                                       string M(int x)
                                       {
                                           using (var s = new MemoryStream())
                                           {
                                               var t = $"""
                                                        a {x}
                                                        """;

                                               return t;
                                           }
                                       }
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying the specification example: an empty content line of a raw string literal that moves stays empty
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-008")]
    public async Task EmptyContentLineOfAMovingRawStringStaysEmpty(string endOfLine)
    {
        const string source = """"
                              using System.IO;

                              class C
                              {
                                  string M()
                                  {
                                      {|RH7004:using|} var s = new MemoryStream();
                                      var t = """
                                              a

                                              b
                                              """;

                                      return t;
                                  }
                              }
                              """";

        const string fixedSource = """"
                                   using System.IO;

                                   class C
                                   {
                                       string M()
                                       {
                                           using (var s = new MemoryStream())
                                           {
                                               var t = """
                                                       a

                                                       b
                                                       """;

                                               return t;
                                           }
                                       }
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying the specification example: a raw string literal in a hole of a verbatim interpolated string opens on a
    /// line that moves, so every line of the raw string literal moves with it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-008")]
    public async Task RawStringInAHoleOfAVerbatimInterpolatedStringMovesWithItsOpeningLine(string endOfLine)
    {
        const string source = """"
                              using System.IO;

                              class C
                              {
                                  string M()
                                  {
                                      {|RH7004:using|} var s = new MemoryStream();
                                      var t = $@"a{"""
                                                   x
                                                   """}b";

                                      return t;
                                  }
                              }
                              """";

        const string fixedSource = """"
                                   using System.IO;

                                   class C
                                   {
                                       string M()
                                       {
                                           using (var s = new MemoryStream())
                                           {
                                               var t = $@"a{"""
                                                            x
                                                            """}b";

                                               return t;
                                           }
                                       }
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying that a raw string literal in a hole that starts a later line of a verbatim interpolated string opens on a
    /// line that keeps its column, so every line of the raw string literal keeps its column too
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-008")]
    public async Task RawStringInAHoleOnALaterLineOfAVerbatimInterpolatedStringKeepsItsLines(string endOfLine)
    {
        const string source = """"
                              using System.IO;

                              class C
                              {
                                  string M()
                                  {
                                      {|RH7004:using|} var s = new MemoryStream();
                                      var t = $@"a
                              {"""
                               x
                               """}b";

                                      return t;
                                  }
                              }
                              """";

        const string fixedSource = """"
                                   using System.IO;

                                   class C
                                   {
                                       string M()
                                       {
                                           using (var s = new MemoryStream())
                                           {
                                               var t = $@"a
                                   {"""
                                    x
                                    """}b";

                                               return t;
                                           }
                                       }
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying the specification example: a raw string literal opened behind the end of a comment that spans lines
    /// stands on the comment's later line, which keeps its column, so every line of the raw string literal keeps its
    /// column too
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-008")]
    public async Task RawStringOpenedBehindTheEndOfACommentKeepsItsLines(string endOfLine)
    {
        const string source = """"
                              using System.IO;

                              class C
                              {
                                  void M()
                                  {
                                      {|RH7004:using|} var s = new MemoryStream();
                                      /* one
                                         two */ var t = """
                                                        x
                                                        """;
                                      s.Flush();
                                  }
                              }
                              """";

        const string fixedSource = """"
                                   using System.IO;

                                   class C
                                   {
                                       void M()
                                       {
                                           using (var s = new MemoryStream())
                                           {
                                               /* one
                                              two */ var t = """
                                                             x
                                                             """;
                                               s.Flush();
                                           }
                                       }
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying that a raw string literal opened on the later line of a verbatim string keeps every line as written,
    /// while the line the verbatim string starts on moves
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-008")]
    public async Task RawStringOpenedOnTheLaterLineOfAVerbatimStringKeepsItsLines(string endOfLine)
    {
        const string source = """"
                              using System.IO;

                              class C
                              {
                                  void Run(string a, string b)
                                  {
                                  }

                                  void M()
                                  {
                                      {|RH7004:using|} var s = new MemoryStream();
                                      Run(@"a
                              ", """
                                 x
                                 """);
                                  }
                              }
                              """";

        const string fixedSource = """"
                                   using System.IO;

                                   class C
                                   {
                                       void Run(string a, string b)
                                       {
                                       }

                                       void M()
                                       {
                                           using (var s = new MemoryStream())
                                           {
                                               Run(@"a
                                   ", """
                                      x
                                      """);
                                           }
                                       }
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying the specification example: a later line of a comment that holds code behind the comment's end keeps its
    /// column with that code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-008")]
    public async Task LaterLineOfACommentKeepsItsColumnWithTheCodeBehindTheCommentsEnd(string endOfLine)
    {
        const string source = """
                              using System.IO;

                              class C
                              {
                                  void M()
                                  {
                                      {|RH7004:using|} var s = new MemoryStream();
                                      /* one
                                         two */ s.Flush();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.IO;

                                   class C
                                   {
                                       void M()
                                       {
                                           using (var s = new MemoryStream())
                                           {
                                               /* one
                                              two */ s.Flush();
                                           }
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a raw string literal indented with tabs moves four columns with its opening quotes
    /// and keeps its value, and the later line of a verbatim string keeps its column and its tab, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-007")]
    [Requirement("SHARED-FIX-007")]
    [Requirement("SHARED-FIX-015")]
    public async Task SpecExampleTabsInFrontOfTheLinesOfAStringKeepTheFix(string endOfLine)
    {
        const string source = """"
                              using System.IO;

                              class C
                              {
                                  string M()
                                  {
                                      {|RH7004:using|} var s = new MemoryStream();
                                      var t = """
                              →→a
                              →→""";
                                      var u = @"b
                              →c";

                                      return t + u;
                                  }
                              }
                              """";
        const string fixedSource = """"
                                   using System.IO;

                                   class C
                                   {
                                       string M()
                                       {
                                           using (var s = new MemoryStream())
                                           {
                                               var t = """
                                       →→a
                                       →→""";
                                               var u = @"b
                                   →c";

                                               return t + u;
                                           }
                                       }
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifying that a tab in front of the lines of a raw string literal opened behind the end of a comment that spans
    /// lines does not withhold the fix, because those lines keep their column with the line of the opening quotes
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    [Requirement("SHARED-FIX-015")]
    public async Task TabInFrontOfTheLinesOfARawStringThatKeepsItsLinesKeepsTheFix(string endOfLine)
    {
        var source = ExpandWhitespaceMarkers(""""
                                             using System.IO;

                                             class C
                                             {
                                                 void M()
                                                 {
                                                     {|RH7004:using|} var s = new MemoryStream();
                                                     /* one
                                                        two */ var t = """
                                             →→→x
                                             →→→""";
                                                     s.Flush();
                                                 }
                                             }
                                             """");

        var fixedSource = ExpandWhitespaceMarkers(""""
                                                  using System.IO;

                                                  class C
                                                  {
                                                      void M()
                                                      {
                                                          using (var s = new MemoryStream())
                                                          {
                                                              /* one
                                                             two */ var t = """
                                                  →→→x
                                                  →→→""";
                                                              s.Flush();
                                                          }
                                                      }
                                                  }
                                                  """");

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying that a tab in front of the later line of a verbatim string does not withhold the fix, and the line keeps
    /// its tab and its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    [Requirement("SHARED-FIX-015")]
    public async Task TabInFrontOfTheLaterLineOfAVerbatimStringKeepsTheFix(string endOfLine)
    {
        var source = ExpandWhitespaceMarkers("""
                                             using System.IO;

                                             class C
                                             {
                                                 string M()
                                                 {
                                                     {|RH7004:using|} var s = new MemoryStream();
                                                     var t = @"a
                                             →b";
                                                     return t;
                                                 }
                                             }
                                             """);

        var fixedSource = ExpandWhitespaceMarkers("""
                                                  using System.IO;

                                                  class C
                                                  {
                                                      string M()
                                                      {
                                                          using (var s = new MemoryStream())
                                                          {
                                                              var t = @"a
                                                  →b";
                                                              return t;
                                                          }
                                                      }
                                                  }
                                                  """);

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying that a tab in front of the later line of a comment that spans lines does not withhold the fix, and the
    /// line keeps its tab and its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    [Requirement("SHARED-FIX-015")]
    public async Task TabInFrontOfTheLaterLineOfACommentKeepsTheFix(string endOfLine)
    {
        var source = ExpandWhitespaceMarkers("""
                                             using System.IO;

                                             class C
                                             {
                                                 void M()
                                                 {
                                                     {|RH7004:using|} var s = new MemoryStream();
                                                     /* one
                                             →two */
                                                     s.Flush();
                                                 }
                                             }
                                             """);

        var fixedSource = ExpandWhitespaceMarkers("""
                                                  using System.IO;

                                                  class C
                                                  {
                                                      void M()
                                                      {
                                                          using (var s = new MemoryStream())
                                                          {
                                                              /* one
                                                  →two */
                                                              s.Flush();
                                                          }
                                                      }
                                                  }
                                                  """);

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying that every line of a UTF-8 raw string literal moves the four columns with the statements
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-008")]
    public async Task Utf8RawStringMovesWithTheStatements(string endOfLine)
    {
        const string source = """"
                              using System.IO;

                              class C
                              {
                                  int M()
                                  {
                                      {|RH7004:using|} var s = new MemoryStream();
                                      var t = """
                                              a
                                              """u8;

                                      return t.Length;
                                  }
                              }
                              """";

        const string fixedSource = """"
                                   using System.IO;

                                   class C
                                   {
                                       int M()
                                       {
                                           using (var s = new MemoryStream())
                                           {
                                               var t = """
                                                       a
                                                       """u8;

                                               return t.Length;
                                           }
                                       }
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying that the later line of a verbatim UTF-8 string keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-008")]
    public async Task LaterLineOfAVerbatimUtf8StringKeepsItsColumn(string endOfLine)
    {
        const string source = """
                              using System.IO;

                              class C
                              {
                                  int M()
                                  {
                                      {|RH7004:using|} var s = new MemoryStream();
                                      var t = @"a
                                b"u8;

                                      return t.Length;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.IO;

                                   class C
                                   {
                                       int M()
                                       {
                                           using (var s = new MemoryStream())
                                           {
                                               var t = @"a
                                     b"u8;

                                               return t.Length;
                                           }
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying that the lines of a hole that spans lines in an interpolated raw string literal move with the literal
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-008")]
    public async Task HoleThatSpansLinesInAMovingRawStringMovesWithIt(string endOfLine)
    {
        const string source = """"
                              using System.IO;

                              class C
                              {
                                  string M(int x)
                                  {
                                      {|RH7004:using|} var s = new MemoryStream();
                                      var t = $"""
                                               a {x
                                                   + 1}
                                               """;

                                      return t;
                                  }
                              }
                              """";

        const string fixedSource = """"
                                   using System.IO;

                                   class C
                                   {
                                       string M(int x)
                                       {
                                           using (var s = new MemoryStream())
                                           {
                                               var t = $"""
                                                        a {x
                                                            + 1}
                                                        """;

                                               return t;
                                           }
                                       }
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying that a comment line in column 0 that starts in a hole of a raw string literal follows the literal and
    /// moves with it, unlike a comment line in column 0 outside a raw string literal
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    [Requirement("RH7004-008")]
    public async Task ColumnZeroCommentLineInAHoleOfAMovingRawStringMovesWithIt(string endOfLine)
    {
        const string source = """"
                              using System.IO;

                              class C
                              {
                                  string M(int x)
                                  {
                                      {|RH7004:using|} var s = new MemoryStream();
                                      var t = $"""
                                               a {x
                              // c
                                               }
                                               """;

                                      return t;
                                  }
                              }
                              """";

        const string fixedSource = """"
                                   using System.IO;

                                   class C
                                   {
                                       string M(int x)
                                       {
                                           using (var s = new MemoryStream())
                                           {
                                               var t = $"""
                                                        a {x
                                       // c
                                                        }
                                                        """;

                                               return t;
                                           }
                                       }
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying that a line that holds only whitespace in a hole of a raw string literal that moves is a blank line of
    /// the code in the hole and is written empty
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task WhitespaceOnlyLineInAHoleOfAMovingRawStringIsWrittenEmpty(string endOfLine)
    {
        var source = ExpandWhitespaceMarkers(""""
                                             using System.IO;

                                             class C
                                             {
                                                 string M(int x)
                                                 {
                                                     {|RH7004:using|} var s = new MemoryStream();
                                                     var t = $"""
                                                              a {x
                                             ····
                                                              }
                                                              """;

                                                     return t;
                                                 }
                                             }
                                             """");

        const string fixedSource = """"
                                   using System.IO;

                                   class C
                                   {
                                       string M(int x)
                                       {
                                           using (var s = new MemoryStream())
                                           {
                                               var t = $"""
                                                        a {x

                                                        }
                                                        """;

                                               return t;
                                           }
                                       }
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying that a line that holds only whitespace in a hole of a raw string literal that keeps its lines stays as
    /// written, whitespace included
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-007")]
    public async Task WhitespaceOnlyLineInAHoleOfARawStringThatKeepsItsLinesStaysAsWritten(string endOfLine)
    {
        var source = ExpandWhitespaceMarkers(""""
                                             using System.IO;

                                             class C
                                             {
                                                 string M(int x)
                                                 {
                                                     {|RH7004:using|} var s = new MemoryStream();
                                                     /* one
                                                        two */ var t = $"""
                                                                        a {x
                                             ····
                                                                        }
                                                                        """;

                                                     return t;
                                                 }
                                             }
                                             """");

        var fixedSource = ExpandWhitespaceMarkers(""""
                                                  using System.IO;

                                                  class C
                                                  {
                                                      string M(int x)
                                                      {
                                                          using (var s = new MemoryStream())
                                                          {
                                                              /* one
                                                             two */ var t = $"""
                                                                             a {x
                                                  ····
                                                                             }
                                                                             """;

                                                              return t;
                                                          }
                                                      }
                                                  }
                                                  """");

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying that a raw string literal nested in a hole of another raw string literal moves with it, every line by
    /// the same four columns
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-008")]
    public async Task RawStringNestedInAHoleOfAMovingRawStringMovesWithIt(string endOfLine)
    {
        const string source = """"
                              using System.IO;

                              class C
                              {
                                  string M()
                                  {
                                      {|RH7004:using|} var s = new MemoryStream();
                                      var t = $"""
                                               a {"""
                                                  b
                                                  """}
                                               """;

                                      return t;
                                  }
                              }
                              """";

        const string fixedSource = """"
                                   using System.IO;

                                   class C
                                   {
                                       string M()
                                       {
                                           using (var s = new MemoryStream())
                                           {
                                               var t = $"""
                                                        a {"""
                                                           b
                                                           """}
                                                        """;

                                               return t;
                                           }
                                       }
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying that the later line of a verbatim string nested in a hole of a raw string literal that moves keeps its
    /// column, while the lines of the raw string literal move
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-008")]
    public async Task LaterLineOfAVerbatimStringInAHoleOfAMovingRawStringKeepsItsColumn(string endOfLine)
    {
        const string source = """"
                              using System.IO;

                              class C
                              {
                                  string M()
                                  {
                                      {|RH7004:using|} var s = new MemoryStream();
                                      var t = $"""
                                               a {@"b
                              c"}
                                               """;

                                      return t;
                                  }
                              }
                              """";

        const string fixedSource = """"
                                   using System.IO;

                                   class C
                                   {
                                       string M()
                                       {
                                           using (var s = new MemoryStream())
                                           {
                                               var t = $"""
                                                        a {@"b
                                   c"}
                                                        """;

                                               return t;
                                           }
                                       }
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying that the later line of a comment that spans lines in a hole of a raw string literal that moves keeps its
    /// column, while the lines of the raw string literal move
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-008")]
    public async Task LaterLineOfACommentInAHoleOfAMovingRawStringKeepsItsColumn(string endOfLine)
    {
        const string source = """"
                              using System.IO;

                              class C
                              {
                                  string M(int x)
                                  {
                                      {|RH7004:using|} var s = new MemoryStream();
                                      var t = $"""
                                               a {x /* one
                                         two */}
                                               """;

                                      return t;
                                  }
                              }
                              """";

        const string fixedSource = """"
                                   using System.IO;

                                   class C
                                   {
                                       string M(int x)
                                       {
                                           using (var s = new MemoryStream())
                                           {
                                               var t = $"""
                                                        a {x /* one
                                              two */}
                                                        """;

                                               return t;
                                           }
                                       }
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying that the later line of a delimited documentation comment that spans lines among the moved statements keeps
    /// its column, whether the comment is parsed as structured trivia or not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DocumentationMode.Parse)]
    [DataRow("\r\n", DocumentationMode.Parse)]
    [DataRow("\n", DocumentationMode.None)]
    [DataRow("\r\n", DocumentationMode.None)]
    [Requirement("RH7004-008")]
    public async Task LaterLineOfADelimitedDocumentationCommentKeepsItsColumn(string endOfLine, DocumentationMode documentationMode)
    {
        const string source = """
                              using System.IO;

                              class C
                              {
                                  void M()
                                  {
                                      {|RH7004:using|} var s = new MemoryStream();
                                      /** one
                                         two */
                                      s.Flush();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.IO;

                                   class C
                                   {
                                       void M()
                                       {
                                           using (var s = new MemoryStream())
                                           {
                                               /** one
                                              two */
                                               s.Flush();
                                           }
                                       }
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test => test.SolutionTransforms.Add((solution,
                                                          projectId) => solution.GetProject(projectId)?.ParseOptions is CSharpParseOptions parseOptions
                                                                            ? solution.WithProjectParseOptions(projectId,
                                                                                                               parseOptions.WithDocumentationMode(documentationMode))
                                                                            : solution));
    }

    /// <summary>
    /// Verifying that both lines of a comment that starts in column 0 and spans lines keep their column: the first line is
    /// a comment line in column 0, and the second a later line of the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-008")]
    public async Task CommentThatStartsInColumnZeroAndSpansLinesKeepsBothLines(string endOfLine)
    {
        const string source = """
                              using System.IO;

                              class C
                              {
                                  void M()
                                  {
                                      {|RH7004:using|} var s = new MemoryStream();
                              /* one
                                 two */
                                      s.Flush();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.IO;

                                   class C
                                   {
                                       void M()
                                       {
                                           using (var s = new MemoryStream())
                                           {
                                   /* one
                                      two */
                                               s.Flush();
                                           }
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying that a comment opened behind code moves with the line it starts on, and its later line keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-008")]
    public async Task CommentOpenedBehindCodeKeepsItsLaterLine(string endOfLine)
    {
        const string source = """
                              using System.IO;

                              class C
                              {
                                  void M()
                                  {
                                      {|RH7004:using|} var s = new MemoryStream();
                                      s.Flush(); /* one
                                         two */
                                      s.Close();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.IO;

                                   class C
                                   {
                                       void M()
                                       {
                                           using (var s = new MemoryStream())
                                           {
                                               s.Flush(); /* one
                                              two */
                                               s.Close();
                                           }
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying that a later line of a verbatim string that holds only whitespace keeps its whitespace, which is part of
    /// the string's value, and is not written empty as a blank line outside a string is
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-008")]
    public async Task WhitespaceOnlyLaterLineOfAVerbatimStringKeepsItsWhitespace(string endOfLine)
    {
        var source = ExpandWhitespaceMarkers("""
                                             using System.IO;

                                             class C
                                             {
                                                 string M()
                                                 {
                                                     {|RH7004:using|} var s = new MemoryStream();
                                                     var t = @"a
                                             ····
                                             b";
                                                     return t;
                                                 }
                                             }
                                             """);

        var fixedSource = ExpandWhitespaceMarkers("""
                                                  using System.IO;

                                                  class C
                                                  {
                                                      string M()
                                                      {
                                                          using (var s = new MemoryStream())
                                                          {
                                                              var t = @"a
                                                  ····
                                                  b";
                                                              return t;
                                                          }
                                                      }
                                                  }
                                                  """);

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying that a later line of a comment that holds only whitespace keeps its whitespace and is not written empty
    /// as a blank line outside a comment is
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-008")]
    public async Task WhitespaceOnlyLaterLineOfACommentKeepsItsWhitespace(string endOfLine)
    {
        var source = ExpandWhitespaceMarkers("""
                                             using System.IO;

                                             class C
                                             {
                                                 void M()
                                                 {
                                                     {|RH7004:using|} var s = new MemoryStream();
                                                     /* one
                                             ····
                                                        two */
                                                     s.Flush();
                                                 }
                                             }
                                             """);

        var fixedSource = ExpandWhitespaceMarkers("""
                                                  using System.IO;

                                                  class C
                                                  {
                                                      void M()
                                                      {
                                                          using (var s = new MemoryStream())
                                                          {
                                                              /* one
                                                  ····
                                                             two */
                                                              s.Flush();
                                                          }
                                                      }
                                                  }
                                                  """);

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying that a content line of a raw string literal that holds only whitespace, with a tab behind the whitespace
    /// of the closing quotes, moves with the literal and keeps the literal's value
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-008")]
    [Requirement("SHARED-FIX-015")]
    public async Task WhitespaceOnlyContentLineOfAMovingRawStringWithATabMovesWithIt(string endOfLine)
    {
        var source = ExpandWhitespaceMarkers(""""
                                             using System.IO;

                                             class C
                                             {
                                                 string M()
                                                 {
                                                     {|RH7004:using|} var s = new MemoryStream();
                                                     var t = """
                                                             a
                                             ··················→
                                                             """;

                                                     return t;
                                                 }
                                             }
                                             """");

        var fixedSource = ExpandWhitespaceMarkers(""""
                                                  using System.IO;

                                                  class C
                                                  {
                                                      string M()
                                                      {
                                                          using (var s = new MemoryStream())
                                                          {
                                                              var t = """
                                                                      a
                                                  ······················→
                                                                      """;

                                                              return t;
                                                          }
                                                      }
                                                  }
                                                  """");

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying that strings and comments that span lines inside a nested block and a lambda among the moved statements
    /// follow the same rule: the lines of the raw string literal move, and the later line of the verbatim string keeps its
    /// column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-008")]
    public async Task StringsInANestedBlockAndALambdaAmongTheMovedStatementsFollowTheSameRule(string endOfLine)
    {
        const string source = """"
                              using System;
                              using System.IO;

                              class C
                              {
                                  void M(bool b)
                                  {
                                      {|RH7004:using|} var s = new MemoryStream();
                                      if (b)
                                      {
                                          var t = @"a
                              b";
                                          Func<string> f = () => """
                                                                 c
                                                                 """;
                                      }
                                  }
                              }
                              """";

        const string fixedSource = """"
                                   using System;
                                   using System.IO;

                                   class C
                                   {
                                       void M(bool b)
                                       {
                                           using (var s = new MemoryStream())
                                           {
                                               if (b)
                                               {
                                                   var t = @"a
                                   b";
                                                   Func<string> f = () => """
                                                                          c
                                                                          """;
                                               }
                                           }
                                       }
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying that a verbatim string whose later line starts with <c>#</c>, outside any conditional group, keeps the fix,
    /// and the later line keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-008")]
    public async Task VerbatimStringWithALaterLineStartingWithHashKeepsTheFix(string endOfLine)
    {
        const string source = """
                              using System.IO;

                              class C
                              {
                                  string M()
                                  {
                                      {|RH7004:using|} var s = new MemoryStream();
                                      var t = @"a
                              #b";
                                      return t;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.IO;

                                   class C
                                   {
                                       string M()
                                       {
                                           using (var s = new MemoryStream())
                                           {
                                               var t = @"a
                                   #b";
                                               return t;
                                           }
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying that no code fix is offered where the moved statements hold a comment that spans lines, starts inside a
    /// conditional group, and holds a line another build reads as a directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-012")]
    public async Task NoCodeFixWhenTheMovedStatementsHoldAHidingCarrier()
    {
        const string source = """
                              using System.IO;

                              class C
                              {
                                  void M()
                                  {
                                      {|RH7004:using|} var s = new MemoryStream();
                              #if A
                                      /*
                              #else
                                      var t = @"
                                      */
                                      s.Flush(); //";
                              #endif
                                      s.Flush();
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source, DocumentationMode.Parse, "A");
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(source), DocumentationMode.Parse, "A");
    }

    /// <summary>
    /// Verifying that no code fix is offered where a verbatim string among the moved statements holds an LF line break in
    /// a document whose line breaks are otherwise CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-008")]
    public async Task NoCodeFixWhenAStringAmongTheMovedStatementsHoldsALineBreakOtherThanTheDocumentsLineEnding()
    {
        var source = NormalizeToCarriageReturnLineFeed("""
                                                       using System.IO;

                                                       class C
                                                       {
                                                           string M()
                                                           {
                                                               {|RH7004:using|} var s = new MemoryStream();
                                                               var t = @"a{LF}
                                                       b";
                                                               return t;
                                                           }
                                                       }
                                                       """).Replace("{LF}\r\n", "\n");

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifying that one Fix All application wraps two using declarations in a row whose statements hold a raw string
    /// literal, a verbatim string, and a comment that span lines: the raw string literal moves both levels, eight
    /// columns, and the later lines of the verbatim string and of the comment keep their columns
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("RH7004-008")]
    public async Task FixAllWrapsTwoUsingDeclarationsWhoseStatementsHoldStringsAndCommentsThatSpanLines(string endOfLine)
    {
        var scenario = GetFixAllScenario();
        var source = scenario.Source
                             .Replace("{|#0:", "{|RH7004:")
                             .Replace("{|#1:", "{|RH7004:");

        await VerifyFixAllInOneIterationWithEndOfLine(source, scenario.FixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying the specification example of a using declaration in the block of a lambda in a hole of an interpolated
    /// string, with statements behind it: every moved line starts inside the hole, so no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-007")]
    public async Task SpecExampleUsingDeclarationInAnInterpolationWithStatementsBehindItOffersNoFix()
    {
        const string source = """
                              using System;
                              using System.IO;

                              class C
                              {
                                  static string Run(Func<string> f) => f();

                                  string M()
                                  {
                                      return $"x{Run(() =>
                                      {
                                          {|RH7004:using|} var s = new MemoryStream();
                                          s.Flush();
                                          return "y";
                                      })}z";
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(source));
    }

    /// <summary>
    /// Verifying that no code fix is offered for a using declaration with statements behind it in the block of a lambda in
    /// a hole of a verbatim interpolated string written with <c>$@"</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-007")]
    public async Task UsingDeclarationInAnInterpolationOfADollarAtStringWithStatementsBehindItOffersNoFix()
    {
        const string source = """
                              using System;
                              using System.IO;

                              class C
                              {
                                  static string Run(Func<string> f) => f();

                                  string M()
                                  {
                                      return $@"x{Run(() =>
                                      {
                                          {|RH7004:using|} var s = new MemoryStream();
                                          s.Flush();
                                          return "y";
                                      })}z";
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(source));
    }

    /// <summary>
    /// Verifying that no code fix is offered for a using declaration with statements behind it in the block of a lambda in
    /// a hole of a verbatim interpolated string written with <c>@$"</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-007")]
    public async Task UsingDeclarationInAnInterpolationOfAnAtDollarStringWithStatementsBehindItOffersNoFix()
    {
        const string source = """
                              using System;
                              using System.IO;

                              class C
                              {
                                  static string Run(Func<string> f) => f();

                                  string M()
                                  {
                                      return @$"x{Run(() =>
                                      {
                                          {|RH7004:using|} var s = new MemoryStream();
                                          s.Flush();
                                          return "y";
                                      })}z";
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(source));
    }

    /// <summary>
    /// Verifying that no code fix is offered for a using declaration with statements behind it in the block of a lambda in
    /// a hole of an interpolated raw string literal whose opening quotes stand on a line of their own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-007")]
    public async Task UsingDeclarationInAnInterpolationOfARawStringWithStatementsBehindItOffersNoFix()
    {
        const string source = """"
                              using System;
                              using System.IO;

                              class C
                              {
                                  static string Run(Func<string> f) => f();

                                  string M()
                                  {
                                      return $"""
                                          x{Run(() =>
                                          {
                                              {|RH7004:using|} var s = new MemoryStream();
                                              s.Flush();
                                              return "y";
                                          })}z
                                          """;
                                  }
                              }
                              """";

        await VerifyNoCodeFixIsOffered(source);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(source));
    }

    /// <summary>
    /// Verifying that no code fix is offered for a using declaration with statements behind it in the block of a lambda in
    /// a hole of an interpolated raw string literal whose opening quotes stand on the later line of a verbatim string,
    /// a line that keeps its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-007")]
    public async Task UsingDeclarationInAnInterpolationOfARawStringOpenedOnAKeptLineWithStatementsBehindItOffersNoFix()
    {
        const string source = """"
                              using System;
                              using System.IO;

                              class C
                              {
                                  static string Run(Func<string> f) => f();

                                  string M()
                                  {
                                      string q = @"a
                              ", r = $"""
                                  {Run(() =>
                                  {
                                      {|RH7004:using|} var s = new MemoryStream();
                                      s.Flush();
                                      return "y";
                                  })}
                                  """;
                                      return q + r;
                                  }
                              }
                              """";

        await VerifyNoCodeFixIsOffered(source);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(source));
    }

    /// <summary>
    /// Verifying that no code fix is offered for a using declaration with statements behind it in a nested block of a
    /// lambda in a hole of an interpolated string: the interpolation holds the declaration at a deeper level
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7004-007")]
    public async Task UsingDeclarationInANestedBlockInAnInterpolationWithStatementsBehindItOffersNoFix()
    {
        const string source = """
                              using System;
                              using System.IO;

                              class C
                              {
                                  static string Run(Func<string> f) => f();

                                  string M(bool b)
                                  {
                                      return $"x{Run(() =>
                                      {
                                          if (b)
                                          {
                                              {|RH7004:using|} var s = new MemoryStream();
                                              s.Flush();
                                          }

                                          return "y";
                                      })}z";
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(source));
    }

    /// <summary>
    /// Verifying the specification example of a using declaration that is the last statement of a block in a hole of an
    /// interpolated string: nothing moves, so the fix is offered and writes the empty block
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-007")]
    public async Task SpecExampleUsingDeclarationInAnInterpolationThatMovesNothingIsFixed(string endOfLine)
    {
        const string source = """
                              using System;
                              using System.IO;

                              class C
                              {
                                  static string Run(Action f)
                                  {
                                      f();

                                      return "";
                                  }

                                  string M()
                                  {
                                      return $"x{Run(() =>
                                      {
                                          {|RH7004:using|} var s = new MemoryStream();
                                      })}z";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System;
                                   using System.IO;

                                   class C
                                   {
                                       static string Run(Action f)
                                       {
                                           f();

                                           return "";
                                       }

                                       string M()
                                       {
                                           return $"x{Run(() =>
                                           {
                                               using (var s = new MemoryStream())
                                               {
                                               }
                                           })}z";
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying the specification example of an interpolated raw string literal whose first content line holds only
    /// whitespace, more than the closing quotes' indentation: the line moves the four columns with the literal, as every
    /// other content line does, so the literal keeps its value
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-008")]
    [Requirement("SHARED-FIX-007")]
    public async Task SpecExampleWhitespaceOnlyFirstContentLineOfAnInterpolatedRawStringMovesWithIt(string endOfLine)
    {
        var source = ExpandWhitespaceMarkers(""""
                                             using System.IO;

                                             class C
                                             {
                                                 string M()
                                                 {
                                                     {|RH7004:using|} var s = new MemoryStream();
                                                     var t = $"""
                                             ······················
                                                              {s.Length}
                                             ····················
                                                              """;

                                                     return t;
                                                 }
                                             }
                                             """");

        var fixedSource = ExpandWhitespaceMarkers(""""
                                                  using System.IO;

                                                  class C
                                                  {
                                                      string M()
                                                      {
                                                          using (var s = new MemoryStream())
                                                          {
                                                              var t = $"""
                                                  ··························
                                                                       {s.Length}
                                                  ························
                                                                       """;

                                                              return t;
                                                          }
                                                      }
                                                  }
                                                  """");

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying that the first content line of an interpolated raw string literal that holds less whitespace than the
    /// closing quotes' indentation moves the four columns with the literal and keeps its whitespace
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7004-008")]
    [Requirement("SHARED-FIX-007")]
    public async Task ShortWhitespaceOnlyFirstContentLineOfAnInterpolatedRawStringMovesWithIt(string endOfLine)
    {
        var source = ExpandWhitespaceMarkers(""""
                                             using System.IO;

                                             class C
                                             {
                                                 string M()
                                                 {
                                                     {|RH7004:using|} var s = new MemoryStream();
                                                     var t = $"""
                                             ··········
                                                              {s.Length}
                                                              """;

                                                     return t;
                                                 }
                                             }
                                             """");

        var fixedSource = ExpandWhitespaceMarkers(""""
                                                  using System.IO;

                                                  class C
                                                  {
                                                      string M()
                                                      {
                                                          using (var s = new MemoryStream())
                                                          {
                                                              var t = $"""
                                                  ··············
                                                                       {s.Length}
                                                                       """;

                                                              return t;
                                                          }
                                                      }
                                                  }
                                                  """");

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifying that a <c>///</c> or <c>/** */</c> comment behind a using declaration that is the last statement of a block in a hole
    /// of an interpolated string that spans lines, where RH5104 does not report the comment, withholds the fix, under LF and CRLF
    /// </summary>
    /// <param name="comment">Comment under test</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/// r")]
    [DataRow("/** r */")]
    [Requirement("RH7004-007")]
    public async Task DocumentationCommentBehindALastUsingDeclarationInAnInterpolationWithholdsTheFix(string comment)
    {
        const string testCode = """"
                                using System;
                                using System.IO;

                                class C
                                {
                                    static string Run(Action f) => "";

                                    string M() => $"""
                                        {Run(() =>
                                        {
                                            {|RH7004:using|} var s = new MemoryStream(); COMMENT
                                        })}
                                        """;
                                }
                                """";

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testCode.Replace("COMMENT", comment, StringComparison.Ordinal));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """"
                                using System.IO;

                                internal class RH7004
                                {
                                    public string Execute()
                                    {
                                        {|#0:using|} var first = new MemoryStream();
                                        {|#1:using|} var second = new MemoryStream();
                                        var a = """
                                                x
                                                """;
                                        var b = @"y
                                z";
                                        /* one
                                           two */
                                        return a + b;
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 using System.IO;

                                 internal class RH7004
                                 {
                                     public string Execute()
                                     {
                                         using (var first = new MemoryStream())
                                         {
                                             using (var second = new MemoryStream())
                                             {
                                                 var a = """
                                                         x
                                                         """;
                                                 var b = @"y
                                 z";
                                                 /* one
                                            two */
                                                 return a + b;
                                             }
                                         }
                                     }
                                 }
                                 """";

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH7004UsingDeclarationsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 2),
                                  Configure: config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}
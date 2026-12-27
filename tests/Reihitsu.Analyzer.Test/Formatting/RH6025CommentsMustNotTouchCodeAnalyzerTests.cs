using System;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH6025CommentsMustNotTouchCodeAnalyzer"/> and <see
/// cref="RH6025CommentsMustNotTouchCodeCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH6025CommentsMustNotTouchCodeAnalyzerTests : BatchCodeFixTestsBase<RH6025CommentsMustNotTouchCodeAnalyzer, RH6025CommentsMustNotTouchCodeCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example of the reported comments, and that the fix puts the missing spaces there
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6025-001")]
    [Requirement("RH6025-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleCommentThatTouchesCodeIsReported(string endOfLine)
    {
        const string source = """
                              class B
                              {
                              }

                              class G :{|RH6025:/* c */|} B
                              {
                                  int M(int a, int b)
                                  {
                                      int x = 1;{|RH6025:// c|}
                                      x = a{|RH6025:/* c */|}+ b;
                                      M({|RH6025:/* c */|}1, 2);
                                      M(a{|RH6025:/* c */|}, b);
                                      M(a,{|RH6025:/* c */|}b);
                                      M(a, b){|RH6025:/* c */|};

                                      return x;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class B
                                   {
                                   }

                                   class G : /* c */ B
                                   {
                                       int M(int a, int b)
                                       {
                                           int x = 1; // c
                                           x = a /* c */ + b;
                                           M(/* c */ 1, 2);
                                           M(a /* c */, b);
                                           M(a, /* c */ b);
                                           M(a, b) /* c */;

                                           return x;
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a comment that is set off on each side, whatever the width, or that may touch its
    /// neighbour, is not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6025-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleCommentThatIsSetOffIsNotReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _a;

                                  /** documents */int _b;

                                  void M(int a, string s)
                                  {
                                      int x = 1; // c
                                      int y = 2;    // wide
                                      // own line
                                      M(/* c */ 1, s);
                                      M( /* c */ 1, s);
                                      M(a /* c */, s);
                                      M(a /* c */ , s);
                                      M(a, /* c */ s);
                                      M(a /* one *//* two */, s);

                              #region R// r
                              #endregion// r
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: one diagnostic per comment, whether it lacks a space on one side or on both
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6025-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleEveryCommentIsReportedOnce(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      a = a{|RH6025:/* c */|}+{|RH6025:/* d */|}b;
                                      a = a{|RH6025:/* c */|}{|RH6025:/* d */|}+ b;
                                      M(a, b);{|RH6025:/* open
                                      close */|}M(b, a);
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a, int b)
                                       {
                                           a = a /* c */ + /* d */ b;
                                           a = a /* c *//* d */ + b;
                                           M(a, b); /* open
                                           close */ M(b, a);
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: the fix inserts the missing spaces and changes no other whitespace, also in a file
    /// the formatter refuses
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6025-004")]
    [Requirement("SHARED-FIX-006")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleFixInsertsOnlyTheMissingSpaces(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int M(int a, int b)
                                  {
                                      int x ={|RH6025:/* c */|}1;{|RH6025:// d|}
                                      x = a{|RH6025:/* c */|}+  b;
                                      M(a{|RH6025:/* c */|}{|RH6025:/* d */|}+ 1, b);
                                      M(  a{|RH6025:/* c */|}, b){|RH6025:/* d */|};

                                      return x;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(int a, int b)
                                       {
                                           int x = /* c */ 1; // d
                                           x = a /* c */ +  b;
                                           M(a /* c *//* d */ + 1, b);
                                           M(  a /* c */, b) /* d */;

                                           return x;
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, which lays out no code, is offered in a file with a syntax error in another member, for which
    /// the formatter returns its input unchanged
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6025-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixIsOfferedInAFileWithASyntaxErrorElsewhere(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int _a = 1;/* c */

                                  void N(
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int _a = 1; /* c */

                                       void N(
                                   }
                                   """;

        Assert.AreEqual(ConvertEndOfLine(fixedSource, endOfLine), await ApplyCodeFixAsync(ConvertEndOfLine(source, endOfLine)));
    }

    /// <summary>
    /// Verifies that a tab in the code withholds the fix, and that a space in its place keeps it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6025-004")]
    [Requirement("SHARED-FIX-015")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ATabInTheCodeWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int M(int a, int b)
                                  {
                                      return a→{|RH6025:/* c */|}+ b;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(int a, int b)
                                       {
                                           return a /* c */ + b;
                                       }
                                   }
                                   """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine));
        await VerifyCodeFixWithEndOfLine(source.Replace('→', ' '), fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a tab in the text of the comment keeps the fix, which leaves the tab as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6025-004")]
    [Requirement("SHARED-FIX-015")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ATabInTheCommentKeepsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int M(int a, int b)
                                  {
                                      return a{|RH6025:/* c→d */|} + b;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(int a, int b)
                                       {
                                           return a /* c→d */ + b;
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies that the diagnostic is reported without a fix in a document whose text another build compiles as code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-012")]
    public async Task NoFixIsOfferedInADocumentWithAHidingCarrier()
    {
        const string source = """
                              class C
                              {
                                  int M(int a, int b)
                                  {
                                      var c = a{|RH6025:/* c */|} + b;
                              #if !X
                                      /*
                              #else
                                      var s = @"
                                      */
                                      c = 1; //";
                              #endif
                                      return c;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\r\n"));
    }

    /// <summary>
    /// Verifies that the fix of the second of two comments with identical text between identical tokens changes the second
    /// gap and not the first
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6025-004")]
    [Requirement("RH6025-003")]
    public async Task FixOfOneOfTwoIdenticalCommentsChangesOnlyThatOne()
    {
        const string source = """
                              class C
                              {
                                  int M(int a, int b)
                                  {
                                      a = a/* c */+ b;
                                      a = a/* c */+ b;

                                      return a;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(int a, int b)
                                       {
                                           a = a/* c */+ b;
                                           a = a /* c */ + b;

                                           return a;
                                       }
                                   }
                                   """;

        var actual = await TryApplyCodeFixAtAsync(source,
                                                  RH6025CommentsMustNotTouchCodeAnalyzer.DiagnosticId,
                                                  static root => Location.Create(root.SyntaxTree,
                                                                                 new TextSpan(root.ToFullString()
                                                                                                  .LastIndexOf("/* c */", StringComparison.Ordinal),
                                                                                              7)));

        Assert.AreEqual(fixedSource, actual);
    }

    /// <summary>
    /// Verifies that the fix of a comment at the first token of a deeply left-nested operator chain inserts its space without
    /// exhausting the stack
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6025-004")]
    public async Task FixAtTheFirstTokenOfALongOperatorChainChangesOnlyItsGap()
    {
        var chain = string.Concat(Enumerable.Repeat(" + a", 2000));

        Assert.AreEqual($"class C\n{{\n    int M(int a)\n    {{\n        return /* c */ a{chain};\n    }}\n}}",
                        await ApplyCodeFixAsync($"class C\n{{\n    int M(int a)\n    {{\n        return /* c */a{chain};\n    }}\n}}"));
    }

    /// <summary>
    /// Verifies the specification example: the fix is offered for a comment that touches the code in front of it, also with
    /// another comment on its line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task ACommentThatTouchesCodeIsNotWithheldForItself(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++;{|RH6025:// touches|}
                                      a++; /* c */ a--;{|RH6025:// touches|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a)
                                       {
                                           a++; // touches
                                           a++; /* c */ a--; // touches
                                       }
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string source = """
                              class C
                              {
                                  int M(int a, int b)
                                  {
                                      a = a{|#0:/* c */|}+{|#1:/* d */|}b;{|#2:// e|}
                                      a = a{|#3:/* one */|}{|#4:/* two */|}+ b;

                                      return a;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(int a, int b)
                                       {
                                           a = a /* c */ + /* d */ b; // e
                                           a = a /* one *//* two */ + b;

                                           return a;
                                       }
                                   }
                                   """;

        // Verifies that comments around one token and two comments in one gap are fixed in one Fix All iteration
        return new FixAllScenario(source,
                                  fixedSource,
                                  Diagnostics(RH6025CommentsMustNotTouchCodeAnalyzer.DiagnosticId, MessageFormat, 5),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for the kinds and positions of comments that <see cref="RH6025CommentsMustNotTouchCodeAnalyzer"/> reports and
/// <see cref="RH6025CommentsMustNotTouchCodeCodeFixProvider"/> spaces: <c>///</c> and <c>/** */</c> comments with and
/// without a declaration they document, comments of asterisks, comments of directives, and comments at the edges of the
/// file
/// </summary>
[TestClass]
public class RH6025CommentsMustNotTouchCodeCommentKindTests : BatchCodeFixTestsBase<RH6025CommentsMustNotTouchCodeAnalyzer, RH6025CommentsMustNotTouchCodeCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that a <c>///</c> or <c>/** */</c> comment that documents a declaration is not reported, also where it
    /// touches code in front of it, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-001")]
    [Requirement("RH6025-002")]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    public async Task CommentThatDocumentsADeclarationIsNotReported(DocumentationMode documentationMode)
    {
        const string source = """
                              using System;

                              /** documents */class C
                              {
                                  int _a;/// documents
                                  int _b;/** documents */int _c;

                                  /** documents */[Obsolete] int _d;

                                  /** first */
                                  /** second */public void M()
                                  {
                                  }
                              }

                              /** documents */enum E
                              {
                                  First,/// documents
                                  Second,/** documents */Third
                              }

                              /** documents */delegate void D();
                              """;

        await VerifyDiagnostics(source, documentationMode);
    }

    /// <summary>
    /// Verifies that a <c>///</c> or <c>/** */</c> comment that documents nothing is reported like any other comment: behind
    /// an attribute list or a modifier, in front of a namespace, an accessor, a parameter, a local function, or a statement,
    /// detached by a later documentation comment, and behind the last member, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-001")]
    [Requirement("RH6025-001")]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    public async Task DocumentationStyleCommentThatDocumentsNothingIsReported(DocumentationMode documentationMode)
    {
        const string source = """
                              using System;

                              {|RH6025:/** c */|}namespace N
                              {
                                  class C
                                  {
                                      [Obsolete]{|RH6025:/** c */|}int _a;
                                      public{|RH6025:/** c */|}int _b;{|RH6025:/// detached|}
                                      // note
                                      /// <summary>C</summary>
                                      int _c;{|RH6025:/** detached */|}
                              #pragma warning disable CS0169
                                      /** documents */int _d;

                                      int P { {|RH6025:/** c */|}get; }

                                      void M({|RH6025:/** c */|}int a)
                                      {
                                          {|RH6025:/** c */|}void L()
                                          {
                                          }

                                          {|RH6025:/** c */|}L();
                                          a = a{|RH6025:/** c */|}+{|RH6025:/** c */|}a;{|RH6025:/// tail|}
                                      }{|RH6025:/** last */|}
                                  }
                              }
                              """;

        await VerifyDiagnostics(source, documentationMode);
    }

    /// <summary>
    /// Verifies that each <c>///</c> line of a run that documents nothing is a comment of its own, so only the line that
    /// stands behind code is reported, without the line break behind it, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-001")]
    [Requirement("RH6025-003")]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    public async Task OnlyTheFirstLineOfARunOfTripleSlashLinesIsReported(DocumentationMode documentationMode)
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      M();{|RH6025:/// first|}
                                      /// second
                                      M();{|RH6025:/** open
                                          close */|}
                                  }
                              }
                              """;

        await VerifyDiagnostics(source, documentationMode);
    }

    /// <summary>
    /// Verifies that an empty comment, comments of asterisks, and comments that start with four slashes or three stars are
    /// ordinary comments wherever they stand, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-001")]
    [Requirement("RH6025-001")]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    public async Task EveryKindOfOrdinaryCommentIsReported(DocumentationMode documentationMode)
    {
        const string source = """
                              class C
                              {
                                  {|RH6025:/***/|}int _a;{|RH6025:/**/|}
                                  {|RH6025:/**/|}int _b;{|RH6025://|}
                                  {|RH6025:/****/|}int _c;{|RH6025://// four|}
                                  {|RH6025:/*** three ***/|}int _d;{|RH6025:/* x */|}{|RH6025:/*** y ***/|}int _e;
                              }
                              """;

        await VerifyDiagnostics(source, documentationMode);
    }

    /// <summary>
    /// Verifies that a comment of a directive, comment-looking text in disabled code and in literals, and a comment next to a
    /// directive are not reported, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-001")]
    [Requirement("RH6025-002")]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    public async Task CommentOfADirectiveOrInsideDisabledTextIsNotReported(DocumentationMode documentationMode)
    {
        const string source = """"
                              class C
                              {
                              #region R// r
                              #if true// c
                                  int _a; // near
                              #endif// c
                                  // above
                              #if false
                                  int _b;/* c */int _c;// d
                              #endif
                                  // below
                              #pragma warning disable CS0169// c
                              #endregion// r

                                  string M(int a)
                                  {
                                      return "x;// c" + @"/* c */x" + $"{a}/* c */{a}" + """a/* c */b""" + '/' + "*";
                                  }
                              }
                              """";

        await VerifyDiagnostics(source, documentationMode);
    }

    /// <summary>
    /// Verifies that a tab, a form feed, a vertical tab, and a no-break space separate a comment from code as a space does,
    /// in every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-001")]
    [Requirement("RH6025-002")]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    public async Task EveryKindOfWhitespaceSeparatesTheComment(DocumentationMode documentationMode)
    {
        foreach (var whitespace in new[] { "\t", "\f", "\v", "\u00A0", "  \t" })
        {
            await VerifyDiagnostics($"class C\n{{\n    int _a ={whitespace}/* c */{whitespace}1;{whitespace}// d\n}}", documentationMode);
        }
    }

    /// <summary>
    /// Verifies that the start and the end of the file do not touch a comment, with and without a line break at the end, in
    /// every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-001")]
    [Requirement("RH6025-001")]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    public async Task CommentAtTheEdgeOfTheFileTouchesOnlyCode(DocumentationMode documentationMode)
    {
        await VerifyDiagnostics("{|RH6025:/* c */|}namespace N;\n\nclass C\n{\n}{|RH6025:/* d */|}", documentationMode);
        await VerifyDiagnostics("/* c */\nclass C\n{\n}{|RH6025:// d|}", documentationMode);
        await VerifyDiagnostics("/* c */ class C\n{\n}{|RH6025:// d|}\n", documentationMode);
        await VerifyDiagnostics("/* only */", documentationMode);
    }

    /// <summary>
    /// Verifies that the fix puts the spaces around <c>/** */</c> comments and in front of a <c>///</c> comment that document
    /// nothing, and leaves the comment that documents a declaration as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6025-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task DocumentationStyleCommentsAreSpaced(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /** documents */int _a;

                                  void M(int a)
                                  {
                                      a = a{|RH6025:/** c */|}+{|RH6025:/** d */|}a;
                                      {|RH6025:/** e */|}a = 1;{|RH6025:/// first|}
                                      /// second
                                      M({|RH6025:/** f */|}a);{|RH6025:/** g
                                          h */|}M(a);
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /** documents */int _a;

                                       void M(int a)
                                       {
                                           a = a /** c */ + /** d */ a;
                                           /** e */ a = 1; /// first
                                           /// second
                                           M(/** f */ a); /** g
                                               h */ M(a);
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix inserts no space at the start and the end of the file, and one next to a line break only on the
    /// side of the code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6025-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CommentsAtTheEdgesOfTheFileAreSpaced(string endOfLine)
    {
        const string source = """
                              {|RH6025:/* a */|}class C{|RH6025:// b|}
                              {{|RH6025:// c|}
                                  int _a{|RH6025:/* d */|}
                                      = 1;
                              }{|RH6025:// e|}
                              """;
        const string fixedSource = """
                                   /* a */ class C // b
                                   { // c
                                       int _a /* d */
                                           = 1;
                                   } // e
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment on two lines behind a label is reported in front of the empty statement and gets its space there
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-002")]
    [Requirement("RH6025-001")]
    [Requirement("RH6025-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task MultiLineCommentInFrontOfTheEmptyStatementOfALabelIsReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      goto K;
                                      K: {|RH6025:/* a
                                            b */|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           goto K;
                                           K: /* a
                                                 b */ ;
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies the diagnostics of a source in a documentation mode under LF and CRLF
    /// </summary>
    /// <param name="source">The source with its marked diagnostics</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyDiagnostics(string source, DocumentationMode documentationMode)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine(source, endOfLine),
                         test => test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                          projectId,
                                                                                                                          documentationMode)));
        }
    }

    #endregion // Methods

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
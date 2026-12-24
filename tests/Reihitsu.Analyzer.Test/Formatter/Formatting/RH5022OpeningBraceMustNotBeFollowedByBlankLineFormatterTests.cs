using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalyzer"/>
/// </summary>
[TestClass]
public class RH5022OpeningBraceMustNotBeFollowedByBlankLineFormatterTests : FormatterTestsBase<RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter removes blank lines after opening braces
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string input = """
                             internal class Example
                             {
                                 void Method()
                                 {
                             {|#0:
                             |}        int value = 0;
                                 }
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     void Method()
                                     {
                                         int value = 0;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an empty region directly after an opening brace stays untouched and clean under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BLANK-007")]
    public async Task VerifyFormatterKeepsEmptyRegionDirectlyAfterOpeningBrace()
    {
        const string source = """
                              internal class Example
                              {
                                  #region A

                                  #endregion // A
                              }
                              """;

        await VerifyFormatter(source);
    }

    /// <summary>
    /// Verifies that the formatter removes the blank line below an ordinary comment that follows a documentation comment behind the
    /// opening brace of a block, an accessor list, and an initializer, where the comments stay behind the brace, and of a type and an
    /// enum, where the documentation comment documents the member below it and starts a new line
    /// </summary>
    /// <param name="comment">Text behind the opening brace</param>
    /// <param name="documentation">The opening brace of the type or the enum and the text behind it as laid out</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/** a */ // b", "{\n    /** a */ // b")]
    [DataRow("/** a */ /* b */", "{\n    /** a */ /* b */")]
    [DataRow("/** a\n     b */ // c", "{\n    /** a\n     b */ // c")]
    [DataRow("/** a */ /* b\n     c */", "{\n    /** a */ /* b\n     c */")]
    [DataRow("/* a */ /** b */ // c", "{ /* a */\n    /** b */ // c")]
    [Requirement("FMT-BLANK-007")]
    [Requirement("FMT-BLANK-012")]
    [Requirement("FMT-DOC-001")]
    [Requirement("FMT-DOC-002")]
    [Requirement("FMT-DOC-003")]
    [Requirement("FMT-DOC-014")]
    [Requirement("SHARED-BLANK-010")]
    public async Task VerifyFormatterRemovesBlankLineBelowOrdinaryCommentThatFollowsDocumentationComment(string comment, string documentation)
    {
        var input = $$"""
                      class C
                      { {{comment}}
                      {|RH5022:
                      |}    private int[] _a = new[]
                                             { {{comment}}
                      {|RH5022:
                      |}                           1,
                                                 2
                                             };

                          int P
                          { {{comment}}
                      {|RH5022:
                      |}        get;
                              set;
                          }

                          void M(int a)
                          { {{comment}}
                      {|RH5022:
                      |}        a++;
                          }
                      }

                      enum E
                      { {{comment}}
                      {|RH5022:
                      |}    A,
                          B
                      }
                      """;
        var fixedData = $$"""
                          class C
                          {{documentation}}
                              private int[] _a = new[]
                                                 { {{comment}}
                                                     1,
                                                     2
                                                 };

                              int P
                              { {{comment}}
                                  get;
                                  set;
                              }

                              void M(int a)
                              { {{comment}}
                                  a++;
                              }
                          }

                          enum E
                          {{documentation}}
                              A,
                              B
                          }
                          """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter removes the blank line between a comment behind the opening brace and a region directive, and
    /// keeps the one below a comment on a line of its own, which the analyzer does not report
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BLANK-007")]
    [Requirement("SHARED-BLANK-005")]
    [Requirement("SHARED-BLANK-010")]
    public async Task VerifyFormatterRemovesBlankLineBetweenCommentBehindBraceAndRegionDirective()
    {
        const string input = """
                             class C
                             { // note
                             {|RH5022:
                             |}    #region A

                                 int _a;

                                 #endregion // A

                                 void M(int a)
                                 { /* a
                                      b */
                             {|RH5022:
                             |}        a++;
                                 }

                                 void N(int a)
                                 { // note
                                     // own line

                                     a++;
                                 }
                             }
                             """;
        const string fixedData = """
                                 class C
                                 { // note
                                     #region A

                                     int _a;

                                     #endregion // A

                                     void M(int a)
                                     { /* a
                                          b */
                                         a++;
                                     }

                                     void N(int a)
                                     { // note
                                         // own line

                                         a++;
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter keeps the blank line that a directive below the brace's line needs, although the analyzer
    /// reports it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BLANK-007")]
    [Requirement("SHARED-BLANK-011")]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyFormatterKeepsReportedBlankLineThatDirectiveNeeds()
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  { /** a */ /* b */ /// c
                              {|RH5022:
                              |}#if NEVER
                                      a--;
                              #endif
                                  }

                                  void N(int a)
                                  {
                                      a++;

                                      /* b */ /// c

                              #if NEVER
                                      a--;
                              #endif
                                  }
                              }
                              """;

        await VerifyFormatterKeepsReportedShape(source);
    }

    /// <summary>
    /// Verifies that the rule reports nothing in the result where sorting puts a <c>///</c> comment directly below the one behind the
    /// opening brace of a namespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-BLANK-007")]
    public async Task FormatterOutputWithSortedCommentsBelowANamespaceBraceIsNotReported()
    {
        const string source = """
                              namespace N
                              { /// t
                                  using Microsoft.Win32;
                                  /// v
                                  using System.Text;

                                  class C
                                  {
                                      int x;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   namespace N
                                   { /// t
                                       /// v
                                       using System.Text;

                                       using Microsoft.Win32;

                                       class C
                                       {
                                           int x;
                                       }
                                   }
                                   """;

        await VerifyFormatter(source, fixedSource);
    }

    #endregion // Tests
}
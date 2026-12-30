using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzer"/>
/// </summary>
[TestClass]
public class RH5204IndentationMustUseFourSpacesPerScopeLevelFormatterTests : FormatterTestsBase<RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter normalizes indentation to four spaces per level
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string input = """
                             internal class Example
                             {
                               internal bool Value { get; }
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     internal bool Value { get; }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzer.DiagnosticId, 3, 3, 3, 11, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter indents a misindented delimited documentation comment on its own line below an opening brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-005")]
    public async Task VerifyFormatterFixesDelimitedDocumentationCommentOnOwnLine()
    {
        const string input = """
                             internal class Example
                             {
                             /** Doc */
                                 internal bool Value { get; }
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     /** Doc */
                                     internal bool Value { get; }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzer.DiagnosticId, 3, 1, 3, 11, MessageFormat));
    }

    /// <summary>
    /// Verifies that a delimited documentation comment behind an opening brace is analyzer-clean, because it does not decide
    /// its line's indentation, and that the formatter moves it onto a line of its own in the column of the member it
    /// documents
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-DOC-001")]
    public async Task VerifyDelimitedDocumentationBehindOpeningBraceMovesOntoALineOfItsOwn()
    {
        const string source = """
                              internal class Example
                              { /** Doc */
                                  internal bool Value { get; }
                              }
                              """;
        const string fixedSource = """
                                   internal class Example
                                   {
                                       /** Doc */
                                       internal bool Value { get; }
                                   }
                                   """;

        await VerifyFormatter(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a switch label followed by a delimited documentation comment on the same line is analyzer-clean and
    /// formatter-stable
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyCaseLabelWithDelimitedDocumentationBehindItIsStable()
    {
        const string source = """
                              internal class Example
                              {
                                  internal int Method(int value)
                                  {
                                      switch (value)
                                      {
                                          case 1: /** Doc */
                                              return 2;
                                      }

                                      return 0;
                                  }
                              }
                              """;

        await VerifyFormatter(source);
    }

    /// <summary>
    /// Verifies that the formatter leaves region directives inside a branch the compiler excluded exactly where the
    /// author wrote them. Together with the analyzer's matching carve-out this pins the parity that was missing while
    /// the analyzer re-indented what the formatter declined to touch
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterLeavesRegionDirectivesInsideInactiveBranchUntouched()
    {
        const string source = """
                              internal class Example
                              {
                              #if false
                              #region Disabled
                              #endregion // Disabled
                              #endif

                                  internal bool Value => true;
                              }
                              """;

        await VerifyFormatter(source);
    }

    /// <summary>
    /// Verifies that the formatter moves a closing brace that starts its line behind a documentation comment written behind
    /// code to the column of its type, which clears the diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLANK-008")]
    public async Task VerifyFormatterFixesClosingBraceBehindStrayDocumentationComment()
    {
        const string input = """
                             internal class C
                             {
                                 internal int A; /// <summary>end</summary>
                                       }
                             """;
        const string fixedData = """
                                 internal class C
                                 {
                                     internal int A; /// <summary>end</summary>
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              ExpectedDiagnostic(RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzer.DiagnosticId, 4, 11, 4, 12, MessageFormat));
    }

    /// <summary>
    /// Verifies that anonymous method blocks aligned under their anchor in a field, an object initializer, a conditional branch, a switch-expression arm, a collection expression, behind <c>+=</c>, in a chain, and nested are not reported and stay as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-INDENT-031")]
    public async Task VerifyAnonymousMethodBlocksAlignedUnderTheirAnchorAreNotReportedAndStayAsWritten()
    {
        const string source = """
                              using System;
                              using System.Collections.Generic;
                              using System.Linq;

                              class D
                              {
                                  public Func<int> F { get; set; }
                              }

                              class C
                              {
                                  private Func<int> _f = delegate
                                                         {
                                                             return 1;
                                                         };

                                  event EventHandler E;

                                  int M(Func<int> f, int k = 0)
                                  {
                                      var d1 = new D
                                               {
                                                   F = delegate
                                                       {
                                                           return 1;
                                                       }
                                               };
                                      Func<int> c1 = k > 0
                                                         ? delegate
                                                           {
                                                               return 1;
                                                           }
                                                         : null;
                                      var a = k switch
                                              {
                                                  0 => M(delegate
                                                         {
                                                             return 1;
                                                         }),
                                                  _ => 2,
                                              };
                                      Func<int>[] arr = [
                                                            delegate
                                                            {
                                                                return 1;
                                                            },
                                                            null
                                                        ];
                                      E += delegate
                                           {
                                               Console.WriteLine();
                                           };

                                      var q = new List<int>().Select(delegate(int b)
                                                                     {
                                                                         return b;
                                                                     }).Where(delegate(int b)
                                                                              {
                                                                                  return b > 0;
                                                                              });

                                      return M(delegate
                                               {
                                                   return M(delegate
                                                            {
                                                                return 2;
                                                            });
                                               });
                                  }
                              }
                              """;

        await VerifyFormatter(source);
    }

    /// <summary>
    /// Verifies that comments in the column of the closing brace of an interpolation of a regular, a verbatim, or a single-line raw interpolated string, also one nested in a hole of a multi-line raw string literal, are not reported and stay as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-INDENT-006")]
    public async Task VerifyCommentsInTheBraceColumnOfInterpolationsAreNotReportedAndStayAsWritten()
    {
        const string source = """"
                              class C
                              {
                                  string M(int a, int b)
                                  {
                                      var t = $"{
                                          // e
                                          a

                                          // f
                                          }";
                                      var u = $"{a
                                                 + b

                                          // f
                                          }";
                                      var v = $@"{
                                          a

                                          // f
                                          }";
                                      var s = $"""{
                                          a

                                          // f
                                          }""";
                                      var n = $"""
                                               {$"{
                                                   a

                                                   // f
                                                   }"}
                                               """;

                                      return t + u + v + s + n;
                                  }
                              }
                              """";

        await VerifyFormatter(source);
    }

    /// <summary>
    /// Verifies that the layout the formatter writes for embedded statements that a directive keeps unbraced is stable and not
    /// reported: the embedded statement one level deeper than its owner, also behind a label, the <c>while</c> of a <c>do</c> in the
    /// column of its <c>do</c>, a nested <c>using</c> indented with its block, an empty statement as a body, and nested loops
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterKeepsEmbeddedStatementsOnTheirOwnLinesUnreported()
    {
        const string input = """
                             using System.IO;

                             internal class Example
                             {
                                 internal void Method(bool a)
                                 {
                                     W: while (a)
                             #pragma warning disable CS0618
                                         a = false;
                             #pragma warning restore CS0618
                                     D: do
                             #pragma warning disable CS0618
                                         a = false;
                             #pragma warning restore CS0618
                                     while (a);

                                     using (var m = new MemoryStream())
                             #pragma warning disable CS0618
                                         using (var n = new MemoryStream())
                             #pragma warning restore CS0618
                                         {
                                         }

                                     while (a)
                             #pragma warning disable CS0618
                                         ;
                             #pragma warning restore CS0618

                                     while (a)
                             #pragma warning disable CS0618
                                         while (a)
                             #pragma warning disable CS0618
                                             a = false;
                             #pragma warning restore CS0618

                                     do
                             #pragma warning disable CS0618
                                         a = false; /* d */
                             #pragma warning restore CS0618
                                     while (a);

                                     goto W;
                                 }
                             }
                             """;

        await VerifyFormatter(input);
    }

    /// <summary>
    /// Verifies that the layout the formatter writes for the bodies it braces is stable and not reported: the braces in the column
    /// of the owner, or of the label in front of it, and the body one level deeper
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-001")]
    public async Task VerifyFormatterBracesEmbeddedStatementsAndLeavesThemUnreported()
    {
        const string input = """
                             using System.IO;

                             internal class Example
                             {
                                 internal void Method(bool a)
                                 {
                                     W: while (a) a = false;
                                     D: do a = false; while (a);
                                     using (var m = new MemoryStream()) using (var n = new MemoryStream()) { }
                                     while (a) ;
                                     do a = false; /* d */ while (a);
                                     goto W;
                                 }
                             }
                             """;
        const string expected = """
                                using System.IO;

                                internal class Example
                                {
                                    internal void Method(bool a)
                                    {
                                        W: while (a)
                                        {
                                            a = false;
                                        }

                                        D: do
                                        {
                                            a = false;
                                        }
                                        while (a);

                                        using (var m = new MemoryStream())
                                        {
                                            using (var n = new MemoryStream())
                                            {
                                            }
                                        }

                                        while (a)
                                        {
                                            ;
                                        }

                                        do
                                        {
                                            a = false; /* d */
                                        }
                                        while (a);

                                        goto W;
                                    }
                                }
                                """;

        await VerifyFormatter(input, expected);
    }

    /// <summary>
    /// Verifies that the formatter moves every line the analyzer reports for a type, a member, an accessor, or a statement that starts with an attribute list, a type, or an identifier to the column the analyzer expects
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-002")]
    public async Task VerifyFormatterFixesMembersAndStatementsThatStartWithATypeAnIdentifierOrAnAttributeList()
    {
        const string testCode = """
                                using System;

                                  {|RH5204:[|}Obsolete]
                                    {|RH5204:[|}Serializable]
                                      {|RH5204:internal|} class Example
                                {
                                      {|RH5204:int|} _a;

                                  {|RH5204:// Property|}
                                      {|RH5204:[|}Obsolete]
                                  {|RH5204:int|} P
                                    {
                                          {|RH5204:[|}Obsolete]
                                      {|RH5204:get|} => _a;
                                    }

                                      {|RH5204:Example|}()
                                    {
                                          {|RH5204:// Call|}
                                      {|RH5204:M|}(1);
                                          {|RH5204:(|}_a, _) = (1, 2);
                                    }

                                  {|RH5204:void|} M(int x)
                                    {
                                      {|RH5204:_a|} = x;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 [Obsolete]
                                 [Serializable]
                                 internal class Example
                                 {
                                     int _a;

                                     // Property
                                     [Obsolete]
                                     int P
                                     {
                                         [Obsolete]
                                         get => _a;
                                     }

                                     Example()
                                     {
                                         // Call
                                         M(1);
                                         (_a, _) = (1, 2);
                                     }

                                     void M(int x)
                                     {
                                         _a = x;
                                     }
                                 }
                                 """;

        await VerifyFormatter(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the formatter moves a misindented <c>using</c> directive, an attribute list of the file, the <c>while</c> of a <c>do</c> statement, and a comment at the end of the file to the column the analyzer expects
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-002")]
    public async Task VerifyFormatterFixesDirectivesFileAttributeListsAndTheLastComment()
    {
        const string testCode = """
                                using System;
                                  {|RH5204:using|} System.Text;

                                  {|RH5204:// For the assembly|}
                                    {|RH5204:[|}assembly: CLSCompliant(false)]
                                  {|RH5204:[|}module: CLSCompliant(false)]

                                namespace N
                                {
                                  {|RH5204:using|} System.IO;

                                    internal class Example
                                    {
                                        internal void Method(bool a)
                                        {
                                            do
                                            {
                                                a = false;
                                            }
                                              {|RH5204:while|} (a);
                                        }
                                    }
                                }

                                  {|RH5204:// End of file|}
                                """;
        const string fixedCode = """
                                 using System;
                                 using System.Text;

                                 // For the assembly
                                 [assembly: CLSCompliant(false)]
                                 [module: CLSCompliant(false)]

                                 namespace N
                                 {
                                     using System.IO;

                                     internal class Example
                                     {
                                         internal void Method(bool a)
                                         {
                                             do
                                             {
                                                 a = false;
                                             }
                                             while (a);
                                         }
                                     }
                                 }

                                 // End of file
                                 """;

        await VerifyFormatter(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the formatter moves a misindented line that holds a string literal, or the start of a verbatim one, to the column the analyzer expects, and keeps the text of the literal
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5204-001")]
    [Requirement("RH5204-004")]
    public async Task VerifyFormatterFixesLinesThatHoldALiteral()
    {
        const string testCode = """
                                internal class Example
                                {
                                      {|RH5204:private|} string _a = "a";

                                  {|RH5204:[|}System.Obsolete("b")]
                                    internal void Method(string s)
                                    {
                                          {|RH5204:Method|}("c");
                                      {|RH5204:Method|}(@"d
                                  e");
                                    }
                                }
                                """;
        const string fixedCode = """
                                 internal class Example
                                 {
                                     private string _a = "a";

                                     [System.Obsolete("b")]
                                     internal void Method(string s)
                                     {
                                         Method("c");
                                         Method(@"d
                                   e");
                                     }
                                 }
                                 """;

        await VerifyFormatter(testCode, fixedCode);
    }

    #endregion // Tests
}
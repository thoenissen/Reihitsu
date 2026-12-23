using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5411FinalCollectionInitializerItemsMustNotHaveTrailingCommasAnalyzer"/> and <see cref="RH5411FinalCollectionInitializerItemsMustNotHaveTrailingCommasCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5411FinalCollectionInitializerItemsMustNotHaveTrailingCommasAnalyzerTests : BatchCodeFixTestsBase<RH5411FinalCollectionInitializerItemsMustNotHaveTrailingCommasAnalyzer, RH5411FinalCollectionInitializerItemsMustNotHaveTrailingCommasCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that a trailing comma on the final collection initializer item is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TRAIL-001")]
    [Requirement("SHARED-TRAIL-003")]
    [Requirement("RH5411-001")]
    public async Task VerifyTrailingCommaOnCollectionInitializerIsDetectedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Example
                                {
                                    private static readonly List<int> Values = new()
                                                                          {
                                                                              1,
                                                                              2{|#0:,|}
                                                                          };
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 internal class Example
                                 {
                                     private static readonly List<int> Values = new()
                                                                           {
                                                                               1,
                                                                               2
                                                                           };
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5411FinalCollectionInitializerItemsMustNotHaveTrailingCommasAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that collection initializer assignments inside object initializers are detected and fixed surgically
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TRAIL-003")]
    [Requirement("RH5411-001")]
    public async Task VerifyTrailingCommaOnCollectionInitializerAssignmentIsRemovedSurgically()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Example
                                {
                                    public List<int> Values { get; } = [];

                                    private static Example Create()
                                    {
                                        return new Example { Values = { 1,  2{|#0:,|} } };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 internal class Example
                                 {
                                     public List<int> Values { get; } = [];

                                     private static Example Create()
                                     {
                                         return new Example { Values = { 1,  2 } };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5411FinalCollectionInitializerItemsMustNotHaveTrailingCommasAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a same-line comment after the final collection initializer item is preserved by the code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TRAIL-003")]
    public async Task VerifyTrailingCommaWithSameLineCommentIsDetectedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Example
                                {
                                    private static readonly List<int> Values = new()
                                                                          {
                                                                              1,
                                                                              2{|#0:,|} // Final value
                                                                          };
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 internal class Example
                                 {
                                     private static readonly List<int> Values = new()
                                                                           {
                                                                               1,
                                                                               2 // Final value
                                                                           };
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5411FinalCollectionInitializerItemsMustNotHaveTrailingCommasAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that collection initializers without a trailing comma on the final item are not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TRAIL-001")]
    public async Task VerifyCollectionInitializerWithoutTrailingCommaIsNotFlagged()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Example
                                {
                                    private static readonly List<int> Values = new()
                                                                          {
                                                                              1,
                                                                              2
                                                                          };
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that empty collection initializers are not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TRAIL-001")]
    public async Task VerifyEmptyCollectionInitializerIsNotFlagged()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Example
                                {
                                    private static readonly List<int> Values = new()
                                                                          {
                                                                          };
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the trailing comma is reported without a code fix when a conditional-compilation block carrying a
    /// further element follows the final active item
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TRAIL-002")]
    [Requirement("SHARED-DIAG-008")]
    public async Task VerifyCollectionWithConditionalBlockAfterFinalItemIsReportedWithoutFix()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        var values = new List<int>
                                        {
                                            1{|RH5411:,|}
                                #if SYMBOL
                                            2,
                                #endif
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that, where the symbol is defined, the comma of the final item inside the conditional block, in front of
    /// its <c>#endif</c>, is reported and removed by the code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TRAIL-004")]
    [Requirement("SHARED-DIAG-008")]
    public async Task VerifyCommaOfFinalItemInsideConditionalBlockIsFixedWhereTheSymbolIsDefined()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        var values = new List<int>
                                        {
                                            1,
                                #if SYMBOL
                                            2{|RH5411:,|}
                                #endif
                                        };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 internal class Example
                                 {
                                     private static void Method()
                                     {
                                         var values = new List<int>
                                         {
                                             1,
                                 #if SYMBOL
                                             2
                                 #endif
                                         };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     test => test.SolutionTransforms.Add((solution,
                                                          projectId) => solution.GetProject(projectId)?.ParseOptions is CSharpParseOptions parseOptions
                                                                            ? solution.WithProjectParseOptions(projectId,
                                                                                                               parseOptions.WithPreprocessorSymbols("SYMBOL"))
                                                                            : solution));
    }

    /// <summary>
    /// Verifies that the comma written inside the branch, in front of the item that needs it, is not reported in a
    /// build with or without the symbol
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TRAIL-002")]
    [Requirement("SHARED-DIAG-008")]
    public async Task VerifyCollectionWithCommaInsideTheConditionalBlockIsNotReportedInEitherBuild()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        var values = new List<int>
                                        {
                                            1
                                #if SYMBOL
                                            , 2
                                #endif
                                        };
                                    }
                                }
                                """;

        await Verify(testData);
        await VerifyWithPreprocessorSymbols(testData, "SYMBOL");
    }

    /// <summary>
    /// Verifies the change's example of a collection initializer: the comma in front of the <c>#endif</c> behind an active
    /// <c>#else</c> branch is reported and removed by the code fix, which leaves the excluded branch as written, under LF
    /// and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TRAIL-004")]
    public async Task VerifyCommaAtTheEndOfAnActiveElseBranchIsReportedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class C
                                {
                                    private List<int> _numbers = new List<int>
                                                                 {
                                                                     1,
                                #if X
                                                                     2,
                                #else
                                                                     3{|RH5411:,|}
                                #endif
                                                                 };
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     private List<int> _numbers = new List<int>
                                                                  {
                                                                      1,
                                 #if X
                                                                      2,
                                 #else
                                                                      3
                                 #endif
                                                                  };
                                 }
                                 """;

        await Verify(testData, fixedData);
        await Verify(NormalizeToCarriageReturnLineFeed(testData), NormalizeToCarriageReturnLineFeed(fixedData));
    }

    /// <summary>
    /// Verifies that Fix All removes the trailing comma in front of the closing brace and leaves the comma in front of a
    /// conditional block reported and in place
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TRAIL-002")]
    [Requirement("SHARED-DIAG-008")]
    public async Task VerifyFixAllKeepsOnlyTheCommaInFrontOfAConditionalBlock()
    {
        const string testData = """
                                using System.Collections.Generic;

                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        var a = new List<int>
                                        {
                                            1{|RH5411:,|}
                                #if SYMBOL
                                            2,
                                #endif
                                        };
                                        var b = new List<int>
                                        {
                                            1,
                                            2{|RH5411:,|}
                                        };
                                        var c = new List<int>
                                        {
                                            3{|RH5411:,|}
                                        };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 internal class Example
                                 {
                                     private static void Method()
                                     {
                                         var a = new List<int>
                                         {
                                             1{|RH5411:,|}
                                 #if SYMBOL
                                             2,
                                 #endif
                                         };
                                         var b = new List<int>
                                         {
                                             1,
                                             2
                                         };
                                         var c = new List<int>
                                         {
                                             3
                                         };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies that a trailing comma on an array initializer is not flagged, since that shape belongs to RH5410
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5411-002")]
    public async Task VerifyTrailingCommaOnArrayInitializerIsNotFlagged()
    {
        const string testData = """
                                internal class Example
                                {
                                    private static void Method()
                                    {
                                        var values = new[]
                                        {
                                            1,
                                            2,
                                        };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a trailing comma on an object initializer is not flagged, since no trailing-comma rule covers that kind
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5411-002")]
    public async Task VerifyTrailingCommaOnObjectInitializerIsNotFlagged()
    {
        const string testData = """
                                internal class Example
                                {
                                    private int First { get; set; }

                                    private int Second { get; set; }

                                    private static void Method()
                                    {
                                        var value = new Example
                                        {
                                            First = 1,
                                            Second = 2,
                                        };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example of collection initializers: the initializer of an object creation, of a
    /// target-typed object creation, of a dictionary whose elements are braced argument lists, and a collection
    /// initializer nested in an object initializer are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TRAIL-001")]
    [Requirement("SHARED-TRAIL-003")]
    [Requirement("RH5411-001")]
    public async Task VerifySpecificationExampleOfCollectionInitializersIsReportedAndFixed()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class D
                                {
                                    public List<int> L { get; } = new List<int>();
                                }

                                class C
                                {
                                    List<int> _a = new List<int> { 1, 2{|#0:,|} };
                                    List<int> _b = new() { 1{|#1:,|} };
                                    Dictionary<int, int> _c = new Dictionary<int, int> { { 1, 2 }, { 3, 4 }{|#2:,|} };
                                    D _d = new D { L = { 1, 2{|#3:,|} } };
                                }
                                """;
        const string fixedData = """
                                 using System.Collections.Generic;

                                 class D
                                 {
                                     public List<int> L { get; } = new List<int>();
                                 }

                                 class C
                                 {
                                     List<int> _a = new List<int> { 1, 2 };
                                     List<int> _b = new() { 1 };
                                     Dictionary<int, int> _c = new Dictionary<int, int> { { 1, 2 }, { 3, 4 } };
                                     D _d = new D { L = { 1, 2 } };
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5411FinalCollectionInitializerItemsMustNotHaveTrailingCommasAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies the specification example of other initializers: an array initializer, an object initializer, an
    /// object initializer that assigns an indexer, and a collection expression are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5411-002")]
    public async Task VerifySpecificationExampleOfOtherInitializersIsNotReported()
    {
        const string testData = """
                                using System.Collections.Generic;

                                class D
                                {
                                    public int P { get; set; }
                                }

                                class C
                                {
                                    int[] _a = { 1, 2, };
                                    D _b = new D { P = 1, };
                                    Dictionary<int, int> _c = new Dictionary<int, int> { [1] = 2, };
                                    List<int> _d = [1, 2,];
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the closing brace that takes the place of the comma starts behind one space where the line of the
    /// opening brace begins inside a comment, behind a tab, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-TRAIL-003")]
    [Requirement("SHARED-FIX-016")]
    public async Task TheBraceCopiesATabInsideACommentAsASpace(string endOfLine)
    {
        const string source = """
                              using System.Collections.Generic;

                              class C
                              {
                                  /* a
                              →*/ List<int> _x = new List<int> {
                                      1
                                      {|RH5411:,|} };
                              }
                              """;
        const string fixedSource = """
                                   using System.Collections.Generic;

                                   class C
                                   {
                                       /* a
                                   →*/ List<int> _x = new List<int> {
                                           1
                                    };
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                internal class Example
                                {
                                    private static readonly List<int> First = new() { 1, 2{|#0:,|} };
                                    private static readonly List<int> Second = new() { 3, 4{|#1:,|} };
                                }
                                """;

        const string fixedCode = """
                                 using System.Collections.Generic;

                                 internal class Example
                                 {
                                     private static readonly List<int> First = new() { 1, 2 };
                                     private static readonly List<int> Second = new() { 3, 4 };
                                 }
                                 """;

        // The rule reports at most one trailing comma per collection initializer (its final item), so a shared
        // owner between two occurrences is unreachable; two independent, adjacent field initializers exercise the
        // batch fixer applying two genuinely separate, surgical comma removals
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5411FinalCollectionInitializerItemsMustNotHaveTrailingCommasAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
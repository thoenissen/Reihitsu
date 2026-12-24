using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH7207UsingDirectivesShouldBeOrganizedIntoGroupsCodeFixProvider"/> on a <c>///</c> comment behind a directive that sorting brings next to the
/// comment or the directive below it
/// </summary>
[TestClass]
public class RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAdjacentCommentTests : BatchCodeFixTestsBase<RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer, RH7207UsingDirectivesShouldBeOrganizedIntoGroupsCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that the fix separates a <c>///</c> comment that leads a directive from the one behind the directive in front with a
    /// blank line, which is not reported
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-USING-008")]
    [Requirement("FMT-PIPE-021")]
    [Requirement("RH7207-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixSeparatesTheCommentThatLeadsADirectiveFromTheOneBehindTheDirectiveInFront(string endOfLine)
    {
        const string testData = """
                                using {|RH7207:System.Linq|}; /// linq
                                using System.IO;
                                /// text
                                using System.Text;

                                namespace N;

                                class C
                                {
                                    int x;
                                }
                                """;
        const string fixedData = """
                                 using System.IO;
                                 using System.Linq; /// linq

                                 /// text
                                 using System.Text;

                                 namespace N;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the same behind an extern alias directive
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-USING-008")]
    [Requirement("FMT-PIPE-021")]
    [Requirement("RH7207-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixSeparatesTheCommentThatLeadsTheFirstDirectiveFromTheOneBehindAnExternAlias(string endOfLine)
    {
        const string testData = """
                                extern alias A; /// a
                                using {|RH7207:System.Linq|};
                                /// io
                                using System.IO;

                                class C
                                {
                                    int x;
                                }
                                """;
        const string fixedData = """
                                 extern alias A; /// a

                                 /// io
                                 using System.IO;
                                 using System.Linq;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(testData.Replace("\n", endOfLine),
                     fixedData.Replace("\n", endOfLine),
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies the same in front of a namespace
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-007")]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-PIPE-021")]
    [Requirement("RH7207-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixSeparatesTheCommentThatLeadsANamespaceFromTheOneBehindTheNewLastDirective(string endOfLine)
    {
        const string testData = """
                                using {|RH7207:System.Linq|}; /// linq
                                using System.IO;
                                /// n
                                namespace N;

                                class C
                                {
                                    int x;
                                }
                                """;
        const string fixedData = """
                                 using System.IO;
                                 using System.Linq; /// linq

                                 /// n
                                 namespace N;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix moves the lines of one <c>///</c> comment together and writes no blank line between them
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-USING-006")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixKeepsTheLinesOfOneCommentBehindADirectiveTogether(string endOfLine)
    {
        const string testData = """
                                using {|RH7207:System.Linq|}; /// linq
                                /// text
                                using System.Text;
                                using System.IO;

                                namespace N;

                                class C
                                {
                                    int x;
                                }
                                """;
        const string fixedData = """
                                 using System.IO;
                                 using System.Linq; /// linq
                                 /// text
                                 using System.Text;

                                 namespace N;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix writes no blank line above an ordinary comment that leads a directive
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixWritesNoBlankLineBetweenADocumentationCommentAndAnOrdinaryCommentThatLeadsADirective(string endOfLine)
    {
        const string testData = """
                                using {|RH7207:System.Linq|}; /// linq
                                using System.IO;
                                // text
                                using System.Text;

                                namespace N;

                                class C
                                {
                                    int x;
                                }
                                """;
        const string fixedData = """
                                 using System.IO;
                                 using System.Linq; /// linq
                                 // text
                                 using System.Text;

                                 namespace N;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix writes no blank line above an ordinary comment that leads a namespace
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-007")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixWritesNoBlankLineBetweenADocumentationCommentAndAnOrdinaryCommentThatLeadsANamespace(string endOfLine)
    {
        const string testData = """
                                using {|RH7207:System.Linq|}; /// linq
                                using System.IO;
                                // n
                                namespace N;

                                class C
                                {
                                    int x;
                                }
                                """;
        const string fixedData = """
                                 using System.IO;
                                 using System.Linq; /// linq
                                 // n
                                 namespace N;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix leaves no space behind a directive that shared its line with the one whose comment gets a line of its own
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-USING-008")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixLeavesNoSpaceBehindADirectiveThatSharedItsLine(string endOfLine)
    {
        const string testData = """
                                using {|RH7207:B|}; using C; /** c */
                                using A;

                                class C
                                {
                                    int x;
                                }
                                """;
        const string fixedData = """
                                 using A;

                                 using B;

                                 /** c */
                                 using C;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(testData.Replace("\n", endOfLine),
                     fixedData.Replace("\n", endOfLine),
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the fix writes no blank line below the opening brace of a namespace, for a comment written in the column of the directives
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-BLANK-007")]
    [Requirement("RH7207-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixWritesNoBlankLineBelowANamespaceBrace(string endOfLine)
    {
        const string testData = """
                                namespace N
                                { /// t
                                    using {|RH7207:Microsoft.Win32|};
                                    /// v
                                    using System.Text;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;
        const string fixedData = """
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

        await Verify(testData.Replace("\n", endOfLine),
                     fixedData.Replace("\n", endOfLine),
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the fix writes no blank line below the opening brace of a namespace, for a comment written left of the directives
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-BLANK-007")]
    [Requirement("RH7207-004")]
    [Requirement("FMT-USING-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixWritesNoBlankLineBelowANamespaceBraceForACommentWrittenLeftOfItsPlace(string endOfLine)
    {
        const string testData = """
                                namespace N
                                { /// t
                                    using {|RH7207:Microsoft.Win32|};
                                /// v
                                    using System.Text;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;
        const string fixedData = """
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

        await Verify(testData.Replace("\n", endOfLine),
                     fixedData.Replace("\n", endOfLine),
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the fix writes no blank line below the opening brace of a namespace, for a comment written right of the directives
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-BLANK-007")]
    [Requirement("RH7207-004")]
    [Requirement("FMT-USING-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixWritesNoBlankLineBelowANamespaceBraceForACommentWrittenRightOfItsPlace(string endOfLine)
    {
        const string testData = """
                                namespace N
                                { /// t
                                    using {|RH7207:Microsoft.Win32|};
                                          /// v
                                    using System.Text;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;
        const string fixedData = """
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

        await Verify(testData.Replace("\n", endOfLine),
                     fixedData.Replace("\n", endOfLine),
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the fix writes no blank line where a header and the comment that leads the new first directive become one comment, where a comment stood behind the directive between them
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("RH7207-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixPlacesHeaderAndLeadBetweenWhichACommentTrailedADirectiveDirectlyBelowEachOther(string endOfLine)
    {
        const string testData = """
                                /// h
                                using {|RH7207:Microsoft.Win32|}; /** t */ // u
                                /// v
                                using System;

                                class C
                                {
                                    int x;
                                }
                                """;
        const string fixedData = """
                                 /// h
                                 /// v
                                 using System;

                                 /** t */
                                 using Microsoft.Win32; // u

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(testData.Replace("\n", endOfLine),
                     fixedData.Replace("\n", endOfLine),
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the fix writes no blank line where an XML element that spans a header and the comment that leads the new first directive belongs to one comment, where a comment stood
    /// behind the directive between them
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("RH7207-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixPlacesHeaderAndLeadWithACommonElementBetweenWhichACommentTrailedADirectiveDirectlyBelowEachOther(string endOfLine)
    {
        const string testData = """
                                /// <summary>h
                                using {|RH7207:Microsoft.Win32|}; /** t */
                                /// v</summary>
                                using System;

                                namespace N;

                                class C
                                {
                                    int x;
                                }
                                """;
        const string fixedData = """
                                 /// <summary>h
                                 /// v</summary>
                                 using System;

                                 using Microsoft.Win32; /** t */

                                 namespace N;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(testData.Replace("\n", endOfLine),
                     fixedData.Replace("\n", endOfLine),
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the fix writes no blank line where a header and the comment that leads the new first directive become one comment
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("RH7207-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixPlacesHeaderAndLeadDirectlyBelowEachOther(string endOfLine)
    {
        const string testData = """
                                /// h
                                using {|RH7207:Microsoft.Win32|};
                                /// v
                                using System;

                                class C
                                {
                                    int x;
                                }
                                """;
        const string fixedData = """
                                 /// h
                                 /// v
                                 using System;

                                 using Microsoft.Win32;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(testData.Replace("\n", endOfLine),
                     fixedData.Replace("\n", endOfLine),
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the fix writes no blank line between a header behind a delimited documentation comment and the comment that leads the new first directive, which stay two comments
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("RH7207-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixPlacesHeaderBehindADelimitedCommentAndLeadDirectlyBelowEachOther(string endOfLine)
    {
        const string testData = """
                                /** a */ /// b
                                using {|RH7207:Microsoft.Win32|};
                                /// v
                                using System;

                                class C
                                {
                                    int x;
                                }
                                """;
        const string fixedData = """
                                 /** a */ /// b
                                 /// v
                                 using System;

                                 using Microsoft.Win32;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(testData.Replace("\n", endOfLine),
                     fixedData.Replace("\n", endOfLine),
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the fix puts a comment that moves below a lead behind a delimited comment in the column of its directive
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-USING-010")]
    [Requirement("RH7207-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixPutsACommentBelowALeadBehindADelimitedCommentInTheColumnOfItsDirective(string endOfLine)
    {
        const string testData = """
                                namespace N
                                {
                                    using {|RH7207:System|};
                                    /* l */ /// m
                                    using Zeta; /// t
                                    using Beta;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;
        const string fixedData = """
                                 namespace N
                                 {
                                     using System;

                                     using Beta;

                                     /* l */ /// m
                                     /// t
                                     using Zeta;

                                     class C
                                     {
                                         int x;
                                     }
                                 }
                                 """;

        await Verify(testData.Replace("\n", endOfLine),
                     fixedData.Replace("\n", endOfLine),
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the fix writes no blank line where an XML element that spans a header and the comment that leads the new first directive belongs to one comment
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("RH7207-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixPlacesHeaderAndLeadWithACommonElementDirectlyBelowEachOther(string endOfLine)
    {
        const string testData = """
                                /// <summary>h
                                using {|RH7207:Microsoft.Win32|};
                                /// v</summary>
                                using System;

                                class C
                                {
                                    int x;
                                }
                                """;
        const string fixedData = """
                                 /// <summary>h
                                 /// v</summary>
                                 using System;

                                 using Microsoft.Win32;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(testData.Replace("\n", endOfLine),
                     fixedData.Replace("\n", endOfLine),
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the fix separates the comment behind the new last directive from the one that leads an attribute list
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-007")]
    [Requirement("FMT-USING-010")]
    [Requirement("RH7207-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixSeparatesTheCommentThatLeadsAnAttributeListFromTheOneBehindTheNewLastDirective(string endOfLine)
    {
        const string testData = """
                                using {|RH7207:System.Linq|}; /// linq
                                using System.IO;
                                /// a
                                [assembly: System.CLSCompliant(false)]

                                class C
                                {
                                    int x;
                                }
                                """;
        const string fixedData = """
                                 using System.IO;
                                 using System.Linq; /// linq

                                 /// a
                                 [assembly: System.CLSCompliant(false)]

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(testData.Replace("\n", endOfLine),
                     fixedData.Replace("\n", endOfLine),
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the fix writes no blank line above a delimited comment that leads a directive
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixWritesNoBlankLineAboveADelimitedCommentThatLeadsADirective(string endOfLine)
    {
        const string testData = """
                                using {|RH7207:System.Linq|}; /// linq
                                using System.IO;
                                /* text */
                                using System.Text;

                                namespace N;

                                class C
                                {
                                    int x;
                                }
                                """;
        const string fixedData = """
                                 using System.IO;
                                 using System.Linq; /// linq
                                 /* text */
                                 using System.Text;

                                 namespace N;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(testData.Replace("\n", endOfLine),
                     fixedData.Replace("\n", endOfLine),
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the fix writes no blank line above a delimited comment that leads a namespace
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-007")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixWritesNoBlankLineAboveADelimitedCommentThatLeadsANamespace(string endOfLine)
    {
        const string testData = """
                                using {|RH7207:System.Linq|}; /// linq
                                using System.IO;
                                /* text */
                                namespace N;

                                class C
                                {
                                    int x;
                                }
                                """;
        const string fixedData = """
                                 using System.IO;
                                 using System.Linq; /// linq
                                 /* text */
                                 namespace N;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(testData.Replace("\n", endOfLine),
                     fixedData.Replace("\n", endOfLine),
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the fix writes no blank line above a delimited documentation comment that leads a directive
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixWritesNoBlankLineAboveADelimitedDocumentationCommentThatLeadsADirective(string endOfLine)
    {
        const string testData = """
                                using {|RH7207:System.Linq|}; /// linq
                                using System.IO;
                                /** text */
                                using System.Text;

                                namespace N;

                                class C
                                {
                                    int x;
                                }
                                """;
        const string fixedData = """
                                 using System.IO;
                                 using System.Linq; /// linq
                                 /** text */
                                 using System.Text;

                                 namespace N;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(testData.Replace("\n", endOfLine),
                     fixedData.Replace("\n", endOfLine),
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the fix writes no blank line above a delimited documentation comment that leads a namespace
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-USING-007")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixWritesNoBlankLineAboveADelimitedDocumentationCommentThatLeadsANamespace(string endOfLine)
    {
        const string testData = """
                                using {|RH7207:System.Linq|}; /// linq
                                using System.IO;
                                /** text */
                                namespace N;

                                class C
                                {
                                    int x;
                                }
                                """;
        const string fixedData = """
                                 using System.IO;
                                 using System.Linq; /// linq
                                 /** text */
                                 namespace N;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await Verify(testData.Replace("\n", endOfLine),
                     fixedData.Replace("\n", endOfLine),
                     test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                namespace N1
                                {
                                    using {|#0:System.Linq|}; /// linq
                                    using System.IO;
                                    /// text
                                    using System.Text;

                                    class C
                                    {
                                    }
                                }

                                namespace N2
                                {
                                    using {|#1:System.Linq|}; /// linq
                                    using System.IO;
                                    /// text
                                    using System.Text;

                                    class C
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 namespace N1
                                 {
                                     using System.IO;
                                     using System.Linq; /// linq

                                     /// text
                                     using System.Text;

                                     class C
                                     {
                                     }
                                 }

                                 namespace N2
                                 {
                                     using System.IO;
                                     using System.Linq; /// linq

                                     /// text
                                     using System.Text;

                                     class C
                                     {
                                     }
                                 }
                                 """;

        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
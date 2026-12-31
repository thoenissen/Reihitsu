using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer"/> and <see cref="RH7207UsingDirectivesShouldBeOrganizedIntoGroupsCodeFixProvider"/>
/// on a using block next to a preprocessor directive that the parser keeps together with text it skips
/// </summary>
[TestClass]
public class RH7207UsingDirectivesShouldBeOrganizedIntoGroupsSkippedTextTests : BatchCodeFixTestsBase<RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer, RH7207UsingDirectivesShouldBeOrganizedIntoGroupsCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that a block with a directive that the parser keeps with skipped text behind one of its directives is reported, without a code fix
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task BlockWithADirectiveNextToSkippedTextIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testCode = """
                                using {|RH7207:System.Linq|};
                                #pragma foo
                                )
                                using System;

                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode.Replace("\r\n", "\n").Replace("\n", endOfLine));
    }

    /// <summary>
    /// Verifies that a block with the directive and the skipped text behind its last directive is reported, without a code fix
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task BlockWithSkippedTextBehindItsLastDirectiveIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testCode = """
                                using {|RH7207:System.Text|};
                                using System;
                                #pragma foo
                                )
                                class C
                                {
                                    int x;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode.Replace("\r\n", "\n").Replace("\n", endOfLine));
    }

    /// <summary>
    /// Verifies that such a block in canonical order is not reported for the missing blank line in front of a new group
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("SHARED-USING-009")]
    public async Task BlockWithADirectiveNextToSkippedTextIsNotReportedForAMissingBlankLine()
    {
        const string testCode = """
                                using System;
                                #pragma foo
                                )
                                using Microsoft.Win32;

                                class C
                                {
                                    int x;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that such a block in canonical order is not reported for a blank line inside a group
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("SHARED-USING-009")]
    public async Task BlockWithADirectiveNextToSkippedTextIsNotReportedForABlankLineInsideAGroup()
    {
        const string testCode = """
                                using System;

                                #pragma foo
                                )
                                using System.IO;

                                class C
                                {
                                    int x;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that such a block in canonical order is not reported with a using directive on the line of the skipped text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("SHARED-USING-009")]
    public async Task BlockWithAUsingDirectiveOnTheLineOfTheSkippedTextIsNotReported()
    {
        const string testCode = """
                                using System;
                                #pragma foo
                                ) using System.Text;

                                class C
                                {
                                    int x;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the spec example of the other side: the same directive behind the block, without skipped text, belongs to the next declaration, so
    /// the block is reported and fixed
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleBlockAboveTheSameDirectiveWithoutSkippedTextIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                using {|RH7207:System.Text|};
                                using System;
                                #pragma foo
                                class C;
                                """;
        const string fixedCode = """
                                 using System;
                                 using System.Text;
                                 #pragma foo
                                 class C;
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the other side: a block with the directive and the skipped text in front of its first directive is reported and fixed
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task BlockBehindSkippedTextIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                namespace N;
                                #pragma foo
                                )
                                using {|RH7207:System|};
                                using Microsoft.Win32;

                                class C
                                {
                                    int x;
                                }
                                """;
        const string fixedCode = """
                                 namespace N;
                                 #pragma foo
                                 )
                                 using System;

                                 using Microsoft.Win32;

                                 class C
                                 {
                                     int x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                namespace N1
                                {
                                #pragma foo
                                )
                                    using {|#0:System.Linq|};
                                    using System.IO;

                                    class C;
                                }

                                namespace N2
                                {
                                    using {|#1:System.Linq|};
                                    using System.IO;

                                    class C;
                                }
                                """;
        const string fixedData = """
                                 namespace N1
                                 {
                                 #pragma foo
                                 )
                                     using System.IO;
                                     using System.Linq;

                                     class C;
                                 }

                                 namespace N2
                                 {
                                     using System.IO;
                                     using System.Linq;

                                     class C;
                                 }
                                 """;

        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
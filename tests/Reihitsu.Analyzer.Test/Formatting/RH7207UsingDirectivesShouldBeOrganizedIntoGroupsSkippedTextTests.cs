using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer"/> and <see cref="RH7207UsingDirectivesShouldBeOrganizedIntoGroupsCodeFixProvider"/>
/// on a using block with text the parser skips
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
    /// Verifies the other side: a block is reported and fixed where the directive and the skipped text belong to the token in front of the block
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

    /// <summary>
    /// Verifies the spec examples: the text decides without a directive next to it, also where the compiler reports an error about it and where a
    /// warning about a malformed reference takes the place of that error; the block is reported, without a code fix
    /// </summary>
    /// <param name="gap">Text between the two using directives</param>
    /// <param name="documentationMode">Documentation mode of the source</param>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("{|CS1022:)|}", DocumentationMode.Parse, "\n")]
    [DataRow("{|CS1022:)|}", DocumentationMode.Parse, "\r\n")]
    [DataRow("/// <see cref=\"A B\"/>\n)", DocumentationMode.Diagnose, "\n")]
    [DataRow("/// <see cref=\"A B\"/>\n)", DocumentationMode.Diagnose, "\r\n")]
    public async Task SpecExampleBlockWithSkippedTextWithoutADirectiveIsReportedWithoutCodeFix(string gap,
                                                                                               DocumentationMode documentationMode,
                                                                                               string endOfLine)
    {
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine($"using {{|RH7207:System.Text|}};\n{gap}\nusing System;\n\nclass C;", endOfLine),
                                       documentationMode);
    }

    /// <summary>
    /// Verifies that a block in canonical order with such text, behind one of its directives or in front of the first one, is not reported for its
    /// blank lines, in the documentation mode of a project that generates a documentation file
    /// </summary>
    /// <param name="source">Source text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("SHARED-USING-009")]
    [DataRow("using System;\n\n{|CS1022:)|}\nusing System.Text;\n\nclass C;", DisplayName = "Blank line inside a group")]
    [DataRow("using System;\n/// <see cref=\"A B\"/>\n) using System.Text;\n\nclass C;", DisplayName = "Directive on the line of the text")]
    [DataRow("/// <see cref=\"A B\"/>\n\n)\nusing System;\nusing Microsoft.Win32;\n\nclass C;", DisplayName = "Text in front of the first directive, missing blank line")]
    [DataRow("#pragma foo\n)\nusing System;\n\nusing System.Text;\n\nclass C;", DisplayName = "Text in front of the first directive, blank line inside a group")]
    public async Task BlockInOrderWithSkippedTextIsNotReported(string source)
    {
        await Verify(source);
    }

    /// <summary>
    /// Verifies the spec examples: text in front of the first using directive of the file stands in the trivia of a token of the block like any other,
    /// so the block is reported, without a code fix, whether or not the compiler reports an error about the text
    /// </summary>
    /// <param name="front">Text in front of the first using directive</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("#pragma foo\n)\n", DisplayName = "Below a directive")]
    [DataRow("// Header\n\n{|CS1022:)|}\n", DisplayName = "Below a header and a blank line, with an error")]
    [DataRow("/// <see cref=\"A B\"/>\n\n)\n", DisplayName = "Below a malformed reference and a blank line")]
    [DataRow("/** <see cref=\"A B\"/> */\n\n)\n", DisplayName = "Below a malformed reference in a delimited documentation comment and a blank line")]
    [DataRow("/// <see cref=\"A B\"/>\n)\n", DisplayName = "Directly below a malformed reference")]
    [DataRow("/// <see cref=\"A B\"/>\n\n) ", DisplayName = "On the line of the using directive")]
    public async Task SpecExampleBlockWithSkippedTextInFrontOfItsFirstDirectiveIsReportedWithoutCodeFix(string front)
    {
        var testCode = $"{front}using {{|RH7207:System.Text|}};\nusing System;\n\nclass C;";

        await VerifyNoCodeFixIsOffered(testCode, DocumentationMode.Diagnose);
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, "\r\n"), DocumentationMode.Diagnose);
    }

    /// <summary>
    /// Verifies the other side: what the parser cannot read in a documentation comment in the block or in front of it is part of the comment, so the
    /// block is reported and fixed, for its order and for its blank lines
    /// </summary>
    /// <param name="source">Source text</param>
    /// <param name="fixedSource">Expected source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7207-001")]
    [Requirement("RH7207-004")]
    [Requirement("SHARED-USING-009")]
    [DataRow("using {|RH7207:System.Text|};\n/// <see cref=\"A B\"/>\nusing System;\n\nclass C;", "/// <see cref=\"A B\"/>\nusing System;\nusing System.Text;\n\nclass C;", DisplayName = "Order")]
    [DataRow("using {|RH7207:System|};\n/// <see cref=\"A B\"/>\nusing Microsoft.Win32;\n\nclass C;", "using System;\n\n/// <see cref=\"A B\"/>\nusing Microsoft.Win32;\n\nclass C;", DisplayName = "Blank line")]
    [DataRow("/// <see cref=\"A B\"/>\n\nusing {|RH7207:System.Text|};\nusing System;\n\nclass C;", "/// <see cref=\"A B\"/>\n\nusing System;\nusing System.Text;\n\nclass C;", DisplayName = "In front of the block, above a blank line")]
    [DataRow("/// <see cref=\"A B\"/>\nusing {|RH7207:System.Text|};\nusing System;\n\nclass C;", "/// <see cref=\"A B\"/>\nusing System;\nusing System.Text;\n\nclass C;", DisplayName = "Directly in front of the block")]
    public async Task BlockWithAMalformedReferenceInADocumentationCommentIsReportedAndFixed(string source, string fixedSource)
    {
        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\n");
        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\r\n");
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
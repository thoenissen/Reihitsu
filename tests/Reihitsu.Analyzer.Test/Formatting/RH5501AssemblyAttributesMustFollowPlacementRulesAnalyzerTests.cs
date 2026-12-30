using System;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5501AssemblyAttributesMustFollowPlacementRulesAnalyzer"/> and <see cref="RH5501AssemblyAttributesMustFollowPlacementRulesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5501AssemblyAttributesMustFollowPlacementRulesAnalyzerTests : BatchCodeFixTestsBase<RH5501AssemblyAttributesMustFollowPlacementRulesAnalyzer, RH5501AssemblyAttributesMustFollowPlacementRulesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the example of SHARED-ATTR-027: no own attribute list of a lambda is reported, whatever its target, whether it
    /// shares its line with the lambda or starts a line of its own, and however many attributes it holds
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-027")]
    public async Task VerifyNoDiagnosticForTheOwnAttributeListsOfALambda()
    {
        await Verify(LambdaOwnAttributeListSources.EveryTarget);
    }

    /// <summary>
    /// Verifies that policy violations are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5501-001")]
    [Requirement("RH5501-002")]
    [Requirement("RH5501-003")]
    public async Task VerifyDiagnosticAndCodeFixForPolicyViolation()
    {
        const string testData = """
                                {|#0:[assembly: First]|} internal class Example { }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 [assembly: First]
                                 internal class Example { }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5501AssemblyAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix does not insert a blank line when the declaration that follows has a non-empty body
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5501-003")]
    [Requirement("SHARED-ATTR-008")]
    public async Task VerifyCodeFixDoesNotInsertBlankLineWhenDeclarationHasBody()
    {
        const string testData = """
                                {|#0:[assembly: First]|} internal class Example
                                {
                                    private void Run()
                                    {
                                    }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 [assembly: First]
                                 internal class Example
                                 {
                                     private void Run()
                                     {
                                     }
                                 }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5501AssemblyAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix does not insert a blank line when only the second of two attribute lists violates
    /// the policy
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5501-001")]
    [Requirement("SHARED-ATTR-004")]
    [Requirement("SHARED-ATTR-008")]
    public async Task VerifyCodeFixDoesNotInsertBlankLineWhenSecondAttributeListViolates()
    {
        const string testData = """
                                [assembly: First]
                                {|#0:[assembly: Second]|} internal class Example { }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 [assembly: First]
                                 [assembly: Second]
                                 internal class Example { }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5501AssemblyAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that Fix All converges to a single line break per attribute list when both lists on the same line
    /// violate the policy
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-004")]
    [Requirement("SHARED-ATTR-007")]
    [Requirement("SHARED-ATTR-008")]
    public async Task VerifyFixAllDoesNotInsertBlankLineForTwoViolatingAttributeListsOnOneLine()
    {
        const string testData = """
                                {|#0:[assembly: First]|} {|#1:[assembly: Second]|} internal class Example { }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                 [assembly: First]
                                 [assembly: Second]
                                 internal class Example { }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5501AssemblyAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that the code fix uses the attribute list's canonical (top-level) indentation on the moved
    /// declaration, regardless of whatever indentation the attribute list itself already happens to sit at
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5501-003")]
    [Requirement("SHARED-ATTR-008")]
    public async Task VerifyCodeFixUsesCanonicalIndentationRegardlessOfTheAttributeListsOwnDepth()
    {
        const string testData = """
                                    {|#0:[assembly: First]|} internal class Example { }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;
        const string fixedData = """
                                     [assembly: First]
                                 internal class Example { }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5501AssemblyAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix does not insert a blank line when the attribute list itself spans multiple lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-004")]
    [Requirement("SHARED-ATTR-007")]
    [Requirement("SHARED-ATTR-008")]
    public async Task VerifyCodeFixDoesNotInsertBlankLineForMultiLineAttributeList()
    {
        const string testData = """
                                {|#0:[assembly: First(
                                    "x")]|} internal class Example { }
                                sealed class FirstAttribute : System.Attribute
                                {
                                    public FirstAttribute(string value)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 [assembly: First(
                                     "x")]
                                 internal class Example { }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                     public FirstAttribute(string value)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5501AssemblyAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that compliant code is not flagged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5501-001")]
    public async Task VerifyNoDiagnosticForCompliantCode()
    {
        const string testData = """
                                [assembly: First]
                                internal class Example { }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the code fix is offered for a list whose line comment keeps its <c>]</c> on the next line, moves the token
    /// behind the list onto the next line, and leaves the comment between the same two tokens, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5501-003")]
    [Requirement("SHARED-ATTR-029")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyCodeFixKeepsACommentBetweenTheListsBrackets(string endOfLine)
    {
        const string testCode = """
                                {|RH5501:[assembly: A // c
                                ]|} class C
                                {
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 [assembly: A // c
                                 ]
                                 class C
                                 {
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that an explicit assembly specifier on an accessor of a single-line property is not reported, because the formatter keeps the list inline
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5501-001")]
    [Requirement("SHARED-ATTR-006")]
    public async Task VerifyNoDiagnosticForAssemblySpecifierOnSingleLinePropertyAccessor()
    {
        const string testData = """
                                internal class Example
                                {
                                    public int Value { [assembly: First] get; set; }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an assembly specifier on a parameter is not checked, because a list of a parameter resolves to the parameter target
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5501-001")]
    [Requirement("SHARED-ATTR-003")]
    public async Task VerifyNoDiagnosticForAssemblySpecifierOnParameter()
    {
        const string testData = """
                                internal class Example
                                {
                                    internal void M([assembly: First] int value) { }
                                }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a list on the line of a using directive is reported although a line break follows it, and that the fix starts it on
    /// its own line, without a blank line
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5501-001")]
    [Requirement("RH5501-003")]
    [Requirement("SHARED-ATTR-031")]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task ListBehindUsingDirectiveIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                using System; {|RH5501:[assembly: CLSCompliant(true)]|}
                                class C
                                {
                                }
                                """;
        const string fixedCode = """
                                 using System;
                                 [assembly: CLSCompliant(true)]
                                 class C
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a list with a using directive in front of it and code behind it on its line gets one diagnostic, and that one
    /// application of the fix breaks the line on both sides
    /// </summary>
    /// <param name="code">Code behind the list</param>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5501-003")]
    [Requirement("SHARED-ATTR-007")]
    [Requirement("SHARED-ATTR-008")]
    [Requirement("SHARED-ATTR-031")]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("class C\n{\n}", "\n", DisplayName = "Class, LF")]
    [DataRow("class C\n{\n}", "\r\n", DisplayName = "Class, CRLF")]
    [DataRow("[Obsolete] class C\n{\n}", "\n", DisplayName = "Attribute list of the class")]
    [DataRow("namespace N;\n\nclass C;", "\n", DisplayName = "File-scoped namespace")]
    public async Task ListBetweenUsingDirectiveAndCodeGetsBothLineBreaksInOneApplication(string code, string endOfLine)
    {
        var testCode = $$"""
                         using System; {|RH5501:[assembly: CLSCompliant(true)]|} {{code}}
                         """;
        var fixedCode = $$"""
                          using System;
                          [assembly: CLSCompliant(true)]
                          {{code}}
                          """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a list that touches the semicolon of the using directive and the code behind it is reported and fixed on both sides
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [Requirement("SHARED-ATTR-032")]
    public async Task ListWithoutSpaceBehindUsingDirectiveIsReportedAndFixed()
    {
        const string testCode = """
                                using System;{|RH5501:[assembly: CLSCompliant(true)]|}class C
                                {
                                }
                                """;
        const string fixedCode = """
                                 using System;
                                 [assembly: CLSCompliant(true)]
                                 class C
                                 {
                                 }
                                 """;

        await VerifyExactCodeFix(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a list that ends the file is reported and fixed, and that the fix writes nothing behind it
    /// </summary>
    /// <param name="ending">Text behind the list</param>
    /// <param name="endOfLine">Line break the fix writes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n", "\n", DisplayName = "Final LF")]
    [DataRow("\r\n", "\r\n", DisplayName = "Final CRLF")]
    public async Task ListThatEndsTheFileIsReportedAndFixed(string ending, string endOfLine)
    {
        var testCode = $"using System; {{|RH5501:[assembly: CLSCompliant(true)]|}}{ending}";
        var fixedCode = $"using System;{endOfLine}[assembly: CLSCompliant(true)]{ending}";

        await VerifyExactCodeFix(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a list that ends a file without any line break is reported and fixed, and that the fix writes nothing behind it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [Requirement("SHARED-ATTR-032")]
    public async Task ListThatEndsTheFileWithoutALineBreakIsReportedAndFixed()
    {
        const string testCode = """
                                using System; {|RH5501:[assembly: CLSCompliant(true)]|}
                                """;

        var fixedCode = $"using System;{Environment.NewLine}[assembly: CLSCompliant(true)]";

        await VerifyExactCodeFix(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the later lines of a list that spans lines stay as written when the fix moves its first line
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task LaterLinesOfAListBehindUsingDirectiveStayAsWritten(string endOfLine)
    {
        const string testCode = """
                                using System; {|RH5501:[assembly: CLSCompliant(
                                    true)]|}
                                class C
                                {
                                }
                                """;
        const string fixedCode = """
                                 using System;
                                 [assembly: CLSCompliant(
                                     true)]
                                 class C
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a list that spans lines and has code behind its closing bracket gets one diagnostic and both line breaks
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-007")]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task ListOverSeveralLinesWithCodeBehindItGetsBothLineBreaks(string endOfLine)
    {
        const string testCode = """
                                using System; {|RH5501:[assembly: CLSCompliant(
                                    true)]|} class C
                                {
                                }
                                """;
        const string fixedCode = """
                                 using System;
                                 [assembly: CLSCompliant(
                                     true)]
                                 class C
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment on the line of the closing bracket, on a line the fix leaves as it is, neither hides the diagnostic for the
    /// directive in front of the list nor withholds the fix, which leaves the gap behind the list as written
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-005")]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task CommentBehindTheLastLineOfAListStaysWithTheCodeBehindIt(string endOfLine)
    {
        const string testCode = """
                                using System; {|RH5501:[assembly: CLSCompliant(
                                    true)]|} /* c */ class C
                                {
                                }
                                """;
        const string fixedCode = """
                                 using System;
                                 [assembly: CLSCompliant(
                                     true)] /* c */ class C
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment inside the list on a line of its own does not withhold the fix and stays where it is
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-029")]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task CommentOnALaterLineInsideAListBehindUsingDirectiveStaysWhereItIs(string endOfLine)
    {
        const string testCode = """
                                using System; {|RH5501:[assembly: CLSCompliant(
                                    // c
                                    true)]|}
                                class C
                                {
                                }
                                """;
        const string fixedCode = """
                                 using System;
                                 [assembly: CLSCompliant(
                                     // c
                                     true)]
                                 class C
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that trivia behind the list, on a line the fix leaves as it is, neither hides the diagnostic nor withholds the fix, and
    /// stays as written
    /// </summary>
    /// <param name="trivia">Trivia between the line of the list and the declaration</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-005")]
    [Requirement("SHARED-ATTR-031")]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("// c\n")]
    [DataRow("/// <summary>C</summary>\n")]
    [DataRow("/** <summary>C</summary> */\n")]
    [DataRow("#pragma warning disable CS0169\n")]
    [DataRow("#if NEVER\nclass D;\n#endif\n")]
    public async Task TriviaBelowAListBehindUsingDirectiveStaysAsWritten(string trivia)
    {
        var testCode = $"using System; {{|RH5501:[assembly: CLSCompliant(true)]|}}\n{trivia}class C;\n";
        var fixedCode = $"using System;\n[assembly: CLSCompliant(true)]\n{trivia}class C;\n";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");
        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies that a documentation comment on the list's line that documents the declaration behind the list, which RH5104 does not report,
    /// neither hides the diagnostic nor withholds the fix, and stays with the declaration
    /// </summary>
    /// <param name="comment">Documentation comment behind the list</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-005")]
    [Requirement("SHARED-ATTR-032")]
    [Requirement("SHARED-FIX-017")]
    [DataRow("/** <summary>C</summary> */ ")]
    [DataRow("/// <summary>C</summary>\n")]
    public async Task CommentThatDocumentsTheDeclarationBehindTheListDoesNotWithholdTheFix(string comment)
    {
        var testCode = $"using System; {{|RH5501:[assembly: CLSCompliant(true)]|}} {comment}class C;\n";
        var fixedCode = $"using System;\n[assembly: CLSCompliant(true)] {comment}class C;\n";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");
        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies that a comment on a line the fix would change does not hide the diagnostic for the directive in front of the list, but
    /// withholds the fix
    /// </summary>
    /// <param name="testCode">Source with markup for the diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-005")]
    [Requirement("SHARED-ATTR-031")]
    [Requirement("SHARED-ATTR-032")]
    [Requirement("SHARED-FIX-017")]
    [DataRow("using System; /* c */ {|RH5501:[assembly: CLSCompliant(true)]|}\nclass C;\n", DisplayName = "In front of the list")]
    [DataRow("using System; /** c */ {|RH5501:[assembly: CLSCompliant(true)]|}\nclass C;\n", DisplayName = "Documentation comment in front of the list")]
    [DataRow("using System; /* c */ {|RH5501:[assembly: CLSCompliant(true)]|} class C;\n", DisplayName = "In front of the list, with code behind the list")]
    [DataRow("using System; {|RH5501:[assembly: CLSCompliant(true)]|} // c\nclass C;\n", DisplayName = "Line comment behind the list")]
    [DataRow("using System; {|RH5501:[assembly: CLSCompliant(true)]|} /* c */ class C;\n", DisplayName = "Between the list and the code behind it")]
    [DataRow("using System; {|RH5501:[assembly: CLSCompliant(true)]|} // c", DisplayName = "Behind a list that ends the file")]
    [DataRow("using System; {|RH5501:[assembly: CLSCompliant(/* c */ true)]|}\nclass C;\n", DisplayName = "Inside the list")]
    [DataRow("using System; {|RH5501:[assembly: CLSCompliant( // c\n    true)]|} class C;\n", DisplayName = "On the first line of a list over two lines")]
    [DataRow("using System; /* c */ {|RH5501:[assembly: CLSCompliant(\n    true)]|} class C;\n", DisplayName = "In front of a list over two lines")]
    [DataRow("using System; {|RH5501:[assembly: CLSCompliant(\n    true /* c */)]|} class C;\n", DisplayName = "On the last line of a list with code behind it")]
    public async Task CommentOnALineTheFixWouldChangeWithholdsIt(string testCode)
    {
        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies that text the parser skipped between the directive and the list does not hide the diagnostic, but withholds the fix, which
    /// would delete that text
    /// </summary>
    /// <param name="skippedText">Text between the directive and the list</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [Requirement("SHARED-ATTR-032")]
    [DataRow(")", DisplayName = "Closing parenthesis")]
    [DataRow("}", DisplayName = "Closing brace")]
    public async Task SkippedTextInFrontOfTheListWithholdsTheFix(string skippedText)
    {
        var testCode = $"using System; {skippedText} {{|RH5501:[assembly: CLSCompliant(true)]|}}\nclass C;\n";

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine), test => test.CompilerDiagnostics = CompilerDiagnostics.None);
        }
    }

    /// <summary>
    /// Verifies that text the parser skipped between the list and the code behind it on its line does not hide the diagnostic, but withholds
    /// the fix, which would delete that text, also where the fix would break the line in front of the list as well
    /// </summary>
    /// <param name="testCode">Source with markup for the diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-008")]
    [Requirement("SHARED-FIX-003")]
    [DataRow("{|RH5501:[assembly: System.CLSCompliant(true)]|} ) class C;\n", DisplayName = "List at the start of its line")]
    [DataRow("using System; {|RH5501:[assembly: CLSCompliant(true)]|} ) class C;\n", DisplayName = "List behind a directive")]
    public async Task SkippedTextBehindTheListWithholdsTheFix(string testCode)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine), test => test.CompilerDiagnostics = CompilerDiagnostics.None);
        }
    }

    /// <summary>
    /// Verifies that text the parser skipped outside the gap in front of the list does not withhold the fix and stays as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    public async Task SkippedTextBelowTheListDoesNotWithholdTheFix()
    {
        await VerifyCodeFixWithoutCompilerDiagnostics("using System; {|RH5501:[assembly: CLSCompliant(true)]|}\n) class C;\n",
                                                      "using System;\n[assembly: CLSCompliant(true)]\n) class C;\n");
    }

    /// <summary>
    /// Verifies that a list on a later line than the semicolon of the directive in front of it is not reported, whatever the gap holds
    /// and whether or not documentation comments are parsed
    /// </summary>
    /// <param name="gap">Text between the semicolon and the list</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n")]
    [DataRow(" // c\n")]
    [DataRow(" /// c\n")]
    [DataRow(" /* a\nb */ ")]
    [DataRow(" /** a\nb */ ")]
    [DataRow("\n#pragma warning disable CS8019\n")]
    [DataRow("\n#if NEVER\n[assembly: Obsolete]\n#endif\n")]
    public async Task NoDiagnosticWhenALineBreakSeparatesTheListFromTheDirectiveInFront(string gap)
    {
        await VerifyInEveryDocumentationMode($"using System;{gap}[assembly: CLSCompliant(true)]\nclass C;\n");
    }

    /// <summary>
    /// Verifies that the fix of a list that shares its line only with the code behind it leaves the comment on the line of the directive in
    /// front as written
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-008")]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixLeavesTheGapInFrontOfAListOnALaterLineAsWritten(string endOfLine)
    {
        const string testCode = """
                                using System; // c
                                {|RH5501:[assembly: CLSCompliant(true)]|} class C
                                {
                                }
                                """;
        const string fixedCode = """
                                 using System; // c
                                 [assembly: CLSCompliant(true)]
                                 class C
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a list behind an indented directive starts in the first column
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task ListBehindIndentedUsingDirectiveStartsInTheFirstColumn(string endOfLine)
    {
        const string testCode = """
                                using System.IO;
                                    using System; {|RH5501:[assembly: CLSCompliant(true)]|}
                                class C
                                {
                                }
                                """;
        const string fixedCode = """
                                 using System.IO;
                                     using System;
                                 [assembly: CLSCompliant(true)]
                                 class C
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a list behind any kind of using directive is reported and fixed
    /// </summary>
    /// <param name="directive">Directive in front of the list</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("global using System;")]
    [DataRow("using static System.Math;")]
    [DataRow("using IO = System.IO;")]
    public async Task ListBehindEveryKindOfUsingDirectiveIsReportedAndFixed(string directive)
    {
        var testCode = $$"""
                         {{directive}} {|RH5501:[assembly: System.CLSCompliant(true)]|}
                         class C;
                         """;
        var fixedCode = $$"""
                          {{directive}}
                          [assembly: System.CLSCompliant(true)]
                          class C;
                          """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");
    }

    /// <summary>
    /// Verifies that a list behind an extern alias directive is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [Requirement("SHARED-ATTR-032")]
    public async Task ListBehindExternAliasDirectiveIsReportedAndFixed()
    {
        const string testCode = """
                                extern alias X; {|RH5501:[assembly: System.CLSCompliant(true)]|}
                                class C
                                {
                                }
                                """;
        const string fixedCode = """
                                 extern alias X;
                                 [assembly: System.CLSCompliant(true)]
                                 class C
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithoutCompilerDiagnostics(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that three lists on the line of a directive get one diagnostic each, and that the single fixes and one Fix All iteration
    /// both start every list and the class on a line of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-007")]
    [Requirement("SHARED-ATTR-008")]
    [Requirement("SHARED-ATTR-031")]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task ThreeListsBehindUsingDirectiveAreSplitInOneFixAllIteration(string endOfLine)
    {
        const string testCode = """
                                using System; {|RH5501:[assembly: A]|} {|RH5501:[assembly: B]|} {|RH5501:[assembly: C]|} class D;

                                sealed class A : Attribute;

                                sealed class B : Attribute;

                                sealed class C : Attribute;
                                """;
        const string fixedCode = """
                                 using System;
                                 [assembly: A]
                                 [assembly: B]
                                 [assembly: C]
                                 class D;

                                 sealed class A : Attribute;

                                 sealed class B : Attribute;

                                 sealed class C : Attribute;
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that only the assembly list is reported in front of a module list, and that its fix leaves the gap behind the module list to
    /// RH5503
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task AssemblyListInFrontOfAModuleListIsFixedOnBothOfItsSides(string endOfLine)
    {
        const string testCode = """
                                using System; {|RH5501:[assembly: CLSCompliant(true)]|} [module: CLSCompliant(true)] class C
                                {
                                }
                                """;
        const string fixedCode = """
                                 using System;
                                 [assembly: CLSCompliant(true)]
                                 [module: CLSCompliant(true)] class C
                                 {
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment between two lists hides the gap between them for the list in front
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-005")]
    [Requirement("SHARED-ATTR-031")]
    public async Task NoDiagnosticForAListInFrontOfACommentAndAnotherList()
    {
        const string testCode = """
                                [assembly: System.CLSCompliant(true)] /* c */ [module: System.CLSCompliant(true)]
                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that an assembly list inside a namespace, which belongs to the declaration behind it and not to the file, is not compared with
    /// the directive in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    public async Task NoDiagnosticForAListInsideANamespaceBehindUsingDirective()
    {
        const string testCode = """
                                namespace N
                                {
                                    using System; [assembly: CLSCompliant(true)]
                                    class C
                                    {
                                    }
                                }
                                """;

        await Verify(testCode, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies the single diagnostic marked in the source and the exact result of its code fix, under LF and CRLF, without comparing
    /// compiler diagnostics, because no reference provides the extern alias of the source
    /// </summary>
    /// <param name="source">The source text with markup for the expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text, without markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyCodeFixWithoutCompilerDiagnostics(string source, string fixedSource)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var sourceWithEndOfLine = ConvertEndOfLine(source, endOfLine);
            var fixedSourceWithEndOfLine = ConvertEndOfLine(fixedSource, endOfLine);

            await Verify(sourceWithEndOfLine, fixedSourceWithEndOfLine, test => test.CompilerDiagnostics = CompilerDiagnostics.None);

            Assert.AreEqual(fixedSourceWithEndOfLine, await ApplyCodeFixAsync(RemoveMarkup(sourceWithEndOfLine)));
        }
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                {|#0:[assembly: First]|} {|#1:[assembly: Second]|} internal class Example { }
                                sealed class FirstAttribute : System.Attribute
                                {
                                }
                                sealed class SecondAttribute : System.Attribute
                                {
                                }
                                """;

        const string fixedCode = """
                                 [assembly: First]
                                 [assembly: Second]
                                 internal class Example { }
                                 sealed class FirstAttribute : System.Attribute
                                 {
                                 }
                                 sealed class SecondAttribute : System.Attribute
                                 {
                                 }
                                 """;

        // Two assembly attribute lists share one line: the first fix rewrites the gap up to the second list's
        // opening bracket, and the second fix rewrites the gap up to the class keyword, so their fix spans abut
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5501AssemblyAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
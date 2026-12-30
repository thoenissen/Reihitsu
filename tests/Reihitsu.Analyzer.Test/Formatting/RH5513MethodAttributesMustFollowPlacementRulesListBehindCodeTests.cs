using System;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Verifiers;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests of <see cref="RH5513MethodAttributesMustFollowPlacementRulesAnalyzer"/> and its code fix for an attribute list that shares its line with the
/// code in front of it
/// </summary>
[TestClass]
public class RH5513MethodAttributesMustFollowPlacementRulesListBehindCodeTests : BatchCodeFixTestsBase<RH5513MethodAttributesMustFollowPlacementRulesAnalyzer, RH5513MethodAttributesMustFollowPlacementRulesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the example of a list behind a statement, a <c>case</c> label, and a <c>goto</c> label, with a <c>default</c> label and a list
    /// behind two <c>goto</c> labels next to it: only the lists behind the <c>goto</c> labels are not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleListBehindAStatementOrASwitchLabelIsReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int i)
                                    {
                                        i++; {|RH5513:[A]|}
                                        void K()
                                        {
                                        }

                                        switch (i)
                                        {
                                            case 1: {|RH5513:[A]|}
                                                void L()
                                                {
                                                }

                                                break;

                                            default: {|RH5513:[A]|}
                                                void O()
                                                {
                                                }

                                                break;
                                        }

                                        goto x;
                                        x: [A]
                                        void N()
                                        {
                                        }

                                        goto z;
                                        y: z: [A]
                                        void P()
                                        {
                                        }
                                    }
                                }

                                sealed class A : System.Attribute;
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the example of a list behind a using directive in front of a top-level local function
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleListBehindADirectiveInFrontOfATopLevelLocalFunctionIsReported(string endOfLine)
    {
        const string testCode = """
                                using System; {|RH5513:[A]|}
                                void L()
                                {
                                }

                                L();

                                sealed class A : System.Attribute;
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies the example of a list behind an empty statement in a block and in a switch section, behind a loop whose body is an empty
    /// statement, and behind a label whose statement is one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleListBehindAnEmptyStatementIsReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int i)
                                    {
                                        ; {|RH5513:[A]|}
                                        void K()
                                        {
                                        }

                                        i++; ; {|RH5513:[A]|}
                                        void L()
                                        {
                                        }

                                        while (i > 9) ; {|RH5513:[A]|}
                                        void N()
                                        {
                                        }

                                        goto y;
                                        y: ; {|RH5513:[A]|}
                                        void P()
                                        {
                                        }

                                        switch (i)
                                        {
                                            case 1: ; {|RH5513:[A]|}
                                                void O()
                                                {
                                                }

                                                break;
                                        }
                                    }
                                }

                                sealed class A : System.Attribute;
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the example of a list behind the opening brace of a block and of an extension block, and of a list behind the end of an extension
    /// block
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleListBehindAnOpeningBraceIsReported(string endOfLine)
    {
        const string testCode = """
                                class D
                                {
                                    void M()
                                    { {|RH5513:[A]|}
                                        void L()
                                        {
                                        }
                                    }
                                }

                                static class S
                                {
                                    extension(int i) { {|RH5513:[A]|}
                                        public int N() => i;
                                    } {|RH5513:[A]|}
                                    static void O()
                                    {
                                    }
                                }

                                sealed class A : System.Attribute;
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the example of a comment between a field and the list of the method behind it: the list is reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleCommentInTheGapDoesNotHideTheDiagnostic(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _b; /* c */ {|RH5513:[A]|}
                                    void M()
                                    {
                                    }
                                }

                                sealed class A : System.Attribute;
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies two lists of two rules behind a field: the method list, which stands behind the <c>return:</c> list and ends its line, is not
    /// reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ALaterListOfTheRuleIsNotReportedForTheCodeInFrontOfTheFirstList(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a; [return: A] [B]
                                    int M() => 0;
                                }

                                sealed class A : System.Attribute;

                                sealed class B : System.Attribute;
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that the list of a local function behind the opening brace of a lambda's block is reported in a field, an argument, a collection
    /// expression, and a switch arm
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ListInTheBlockOfALambdaIsReportedWhereverTheLambdaStands(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    Action _a = () =>
                                    { {|RH5513:[A]|}
                                        void L()
                                        {
                                        }
                                    };

                                    Action[] _b = [() =>
                                    { {|RH5513:[A]|}
                                        void L()
                                        {
                                        }
                                    }];

                                    void M(Action a)
                                    {
                                        M(() =>
                                        { {|RH5513:[A]|}
                                            void L()
                                            {
                                            }
                                        });
                                    }

                                    Action N(int i) => i switch
                                    {
                                        1 => () =>
                                        { {|RH5513:[A]|}
                                            void L()
                                            {
                                            }
                                        },
                                        _ => null
                                    };
                                }

                                sealed class A : System.Attribute;
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a list that shares its line only with the opening brace in front of it is reported inside an interpolation of
    /// a non-verbatim interpolated string from C# 11
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-024")]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ListBehindTheBraceInANonVerbatimInterpolationFromCSharp11IsReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    static int F(System.Func<int> f) => f();

                                    string M() => $"{F(() =>
                                    { {|RH5513:[A]|}
                                        int L() => 1;

                                        return L();
                                    })}";
                                }

                                sealed class A : System.Attribute
                                {
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     static test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies that a list that shares its line only with the opening brace in front of it is reported inside an interpolation of
    /// a verbatim interpolated string before C# 11
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-024")]
    [Requirement("SHARED-ATTR-031")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ListBehindTheBraceInAVerbatimInterpolationBeforeCSharp11IsReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    static int F(System.Func<int> f) => f();

                                    string M() => $@"{F(() =>
                                    { {|RH5513:[A]|}
                                        int L() => 1;

                                        return L();
                                    })}";
                                }

                                sealed class A : System.Attribute
                                {
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     static test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies that no list is reported for the opening brace in front of it inside an interpolation of a non-verbatim interpolated string before
    /// C# 11, also where the comment behind the list keeps the gap behind it from counting
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-024")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task ListBehindTheBraceInANonVerbatimInterpolationBeforeCSharp11IsNotReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    static int F(System.Func<int> f) => f();

                                    string M() => $"{F(() => { [A] /* c */ int L() => 1; return L(); })}";
                                }

                                sealed class A : System.Attribute
                                {
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     static test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies the example of the fix behind a statement and behind a <c>case</c> label, applied to both diagnostics
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleFixBreaksTheLineBehindAStatementAndACaseLabel(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int i)
                                    {
                                        i++; {|RH5513:[A]|}
                                        void K()
                                        {
                                        }

                                        switch (i)
                                        {
                                            case 1: {|RH5513:[A]|}
                                                void L()
                                                {
                                                }

                                                break;
                                        }
                                    }
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int i)
                                     {
                                         i++;
                                         [A]
                                         void K()
                                         {
                                         }

                                         switch (i)
                                         {
                                             case 1:
                                                 [A]
                                                 void L()
                                                 {
                                                 }

                                                 break;
                                         }
                                     }
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the example of the fix behind an empty statement: it starts no other line of the statements around the list
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleFixBreaksTheLineBehindAnEmptyStatement(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int i)
                                    {
                                        ; {|RH5513:[A]|}
                                        void K()
                                        {
                                        }

                                        i++; ; {|RH5513:[A]|} void L()
                                        {
                                        }
                                    }
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int i)
                                     {
                                         ;
                                         [A]
                                         void K()
                                         {
                                         }

                                         i++; ;
                                         [A]
                                         void L()
                                         {
                                         }
                                     }
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix starts the list of a top-level local function behind a using directive in the first column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixBreaksTheLineBehindADirectiveInFrontOfATopLevelLocalFunction(string endOfLine)
    {
        const string testCode = """
                                using System; {|RH5513:[A]|} void L()
                                {
                                }

                                L();

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 using System;
                                 [A]
                                 void L()
                                 {
                                 }

                                 L();

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyConfiguredCodeFix(testCode, fixedCode, endOfLine, static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies that the fix behind the opening brace of a lambda's block and of an extension block indents the list by the depth of the
    /// declaration
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    [Requirement("SHARED-ATTR-008")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixBreaksTheLineBehindTheBraceOfALambdaBlockAndOfAnExtensionBlock(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    System.Action _a = () =>
                                    { {|RH5513:[A]|}
                                        void L()
                                        {
                                        }
                                    };

                                    void M(System.Action a)
                                    {
                                        M(() =>
                                        { {|RH5513:[A]|} void L()
                                            {
                                            }
                                        });
                                    }
                                }

                                static class S
                                {
                                    extension(int i) { {|RH5513:[A]|}
                                        public int N() => i;
                                    }
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     System.Action _a = () =>
                                     {
                                         [A]
                                         void L()
                                         {
                                         }
                                     };

                                     void M(System.Action a)
                                     {
                                         M(() =>
                                         {
                                             [A]
                                             void L()
                                             {
                                             }
                                         });
                                     }
                                 }

                                 static class S
                                 {
                                     extension(int i) {
                                         [A]
                                         public int N() => i;
                                     }
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the later lines of a list behind a statement stay as written, with the local function on the next line and on the line of the
    /// closing bracket
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task LaterLinesOfAListOverSeveralLinesStayAsWritten(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int i)
                                    {
                                        i++; {|RH5513:[A(
                                            1)]|}
                                        void K()
                                        {
                                        }

                                        i++; {|RH5513:[A(
                                            2)]|} void L()
                                        {
                                        }
                                    }
                                }

                                sealed class A(int x) : System.Attribute
                                {
                                    public int X => x;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int i)
                                     {
                                         i++;
                                         [A(
                                             1)]
                                         void K()
                                         {
                                         }

                                         i++;
                                         [A(
                                             2)]
                                         void L()
                                         {
                                         }
                                     }
                                 }

                                 sealed class A(int x) : System.Attribute
                                 {
                                     public int X => x;
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the example of a later list: behind another member, its fix also starts the first list on its own line, and behind an opening
    /// brace, it leaves the gap in front of the first list as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleFixOfALaterListBreaksTheLineInFrontOfTheFirstOneOnlyBehindAMember(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a; [return: A] {|RH5513:[B]|} int M() => 0;
                                }

                                class D { [return: A] {|RH5513:[B]|} int M() => 0; }

                                sealed class A : System.Attribute;

                                sealed class B : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a;
                                     [return: A] [B]
                                     int M() => 0;
                                 }

                                 class D { [return: A] [B]
                                     int M() => 0; }

                                 sealed class A : System.Attribute;

                                 sealed class B : System.Attribute;
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a later list on a line of its own also starts the first list, which stands behind another member, on its own line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixOfALaterListOnItsOwnLineBreaksTheLineInFrontOfTheFirstOne(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a; [return: A]
                                    {|RH5513:[B]|} int M() => 0;
                                }

                                sealed class A : System.Attribute;

                                sealed class B : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a;
                                     [return: A]
                                     [B]
                                     int M() => 0;
                                 }

                                 sealed class A : System.Attribute;

                                 sealed class B : System.Attribute;
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a documentation comment in front of the first list starts the new line when the fix of a later list writes it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    [Requirement("SHARED-FIX-007")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixOfALaterListMovesTheDocumentationCommentWithTheFirstOne(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a; /** c */ [return: A] {|RH5513:[B]|} int M() => 0;
                                }

                                sealed class A : System.Attribute;

                                sealed class B : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a;
                                     /** c */ [return: A] [B]
                                     int M() => 0;
                                 }

                                 sealed class A : System.Attribute;

                                 sealed class B : System.Attribute;
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the example of a later list on the line below the first list: a comment on the line of the first list, which its fix would split,
    /// withholds the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    [Requirement("SHARED-FIX-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleCommentOnTheLineOfTheFirstListWithholdsTheFixOfALaterOne(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a; /* c */ [return: A]
                                    {|RH5513:[B]|} int M() => 0;

                                    int _b; [return: A] // d
                                    {|RH5513:[B]|} int N() => 0;
                                }

                                sealed class A : System.Attribute;

                                sealed class B : System.Attribute;
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the example of text the parser skipped in front of the first list: it withholds the fix of a later list on the same line and on
    /// the line below, and that of the first list itself
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleSkippedTextInFrontOfTheFirstListWithholdsTheFix(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _a; ) [return: A] {|RH5513:[B]|} int M() => 0;

                                    int _b; ) [return: A]
                                    {|RH5513:[B]|} int N() => 0;

                                    int _c; ) {|RH5513:[B]|} int O() => 0;

                                    int _d; ) {|RH5513:[B]|}
                                    int P() => 0;
                                }

                                sealed class A : System.Attribute;

                                sealed class B : System.Attribute;
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine), static test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies the other side: skipped text behind an opening brace, a gap that the fix of a later list leaves as written, does not withhold
    /// that fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SkippedTextInAGapTheFixLeavesAsWrittenDoesNotWithholdIt(string endOfLine)
    {
        const string testCode = """
                                class D { ) [return: A] {|RH5513:[B]|} int M() => 0; }

                                sealed class A : System.Attribute;

                                sealed class B : System.Attribute;
                                """;
        const string fixedCode = """
                                 class D { ) [return: A] [B]
                                     int M() => 0; }

                                 sealed class A : System.Attribute;

                                 sealed class B : System.Attribute;
                                 """;

        await VerifyConfiguredCodeFix(testCode, fixedCode, endOfLine, static test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies the example of a list that shares its line only with the member in front of it: the fix also separates the member behind the
    /// declaration
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-026")]
    [Requirement("SHARED-ATTR-032")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleFixSeparatesTheMemberBehindTheDeclaration(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _x; {|RH5513:[A]|}
                                    int M() { return 1; } int _y;
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _x;
                                     [A]
                                     int M() { return 1; }
                                     int _y;
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment between a statement and the list of a local function, which documents nothing there, keeps the list reported and
    /// withholds the fix, in every documentation mode
    /// </summary>
    /// <param name="comment">The comment in the gap</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-031")]
    [Requirement("SHARED-ATTR-032")]
    [Requirement("SHARED-FIX-017")]
    [DataRow("/* c */")]
    [DataRow("/** c */")]
    public async Task CommentInFrontOfALocalFunctionWithholdsTheFix(string comment)
    {
        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode($"class C\n{{\n    void M(int i)\n    {{\n        i++; {comment} {{|RH5513:[A]|}}\n        void K()\n        {{\n        }}\n    }}\n}}\n\nsealed class A : System.Attribute;");
    }

    /// <summary>
    /// Verifies the example of a list inside an initializer behind an opening brace, without and with its local function on the line, and behind a
    /// statement: it is reported, and no fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-033")]
    [Requirement("RH5513-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleNoFixInAnInitializerForAListBehindCode(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    System.Action[] _a =
                                    {
                                        () =>
                                        { {|RH5513:[A]|}
                                            void L()
                                            {
                                            }
                                        },
                                        () =>
                                        { {|RH5513:[A]|} void L()
                                            {
                                            }
                                        },
                                        () =>
                                        {
                                            int i = 0; {|RH5513:[A]|}
                                            void L()
                                            {
                                            }
                                        }
                                    };
                                }

                                sealed class A : System.Attribute;
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the example of two lists of one declaration, of a second list on a line of its own, and of a list behind a <c>goto</c> label inside
    /// an initializer: every list is reported, and no fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-033")]
    [Requirement("RH5513-005")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleNoFixInAnInitializerForAnyListOfADeclarationBehindCode(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    System.Action[] _a =
                                    {
                                        () =>
                                        { {|RH5513:[A]|} {|RH5513:[B]|} void L()
                                            {
                                            }
                                        },
                                        () =>
                                        { {|RH5513:[A]|}
                                          {|RH5513:[B]|} void L()
                                            {
                                            }
                                        },
                                        () =>
                                        {
                                            goto x;
                                            x: {|RH5513:[A]|} void L()
                                            {
                                            }
                                        }
                                    };
                                }

                                sealed class A : System.Attribute;

                                sealed class B : System.Attribute;
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered for a list behind an opening brace inside an object initializer, a <c>with</c> initializer, and an anonymous
    /// object
    /// </summary>
    /// <param name="head">The code in front of the initializer's brace</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-033")]
    [DataRow("new D")]
    [DataRow("new D() with")]
    [DataRow("new")]
    public async Task NoFixInEveryKindOfInitializerForAListBehindCode(string head)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine($"class C\n{{\n    object _a = {head}\n    {{\n        X = (System.Action)(() =>\n        {{ {{|RH5513:[A]|}}\n            void L()\n            {{\n            }}\n        }})\n    }};\n}}\n\nsealed record D\n{{\n    public System.Action X {{ get; init; }}\n}}\n\nsealed class A : System.Attribute;",
                                                            endOfLine));
        }
    }

    /// <summary>
    /// Verifies the other side: inside an initializer, the fix of both lists of a declaration that starts its line is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ATTR-009")]
    [Requirement("SHARED-ATTR-033")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixIsOfferedInAnInitializerForADeclarationThatStartsItsLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    System.Action[] _a =
                                    {
                                        () =>
                                        {
                                            {|RH5513:[A]|} {|RH5513:[B]|} void L()
                                            {
                                            }
                                        }
                                    };
                                }

                                sealed class A : System.Attribute;

                                sealed class B : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     System.Action[] _a =
                                     {
                                         () =>
                                         {
                                             [A]
                                             [B]
                                             void L()
                                             {
                                             }
                                         }
                                     };
                                 }

                                 sealed class A : System.Attribute;

                                 sealed class B : System.Attribute;
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies the single diagnostic marked in the source and the exact result of its code fix with the given test configuration
    /// </summary>
    /// <param name="source">Source with markup for the diagnostic</param>
    /// <param name="fixedSource">Expected source</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="onConfigure">Configuration of the verifier test</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyConfiguredCodeFix(string source,
                                                      string fixedSource,
                                                      string endOfLine,
                                                      Action<CSharpCodeFixVerifierTest<RH5513MethodAttributesMustFollowPlacementRulesAnalyzer, RH5513MethodAttributesMustFollowPlacementRulesCodeFixProvider>> onConfigure)
    {
        var testCode = ConvertEndOfLine(source, endOfLine);
        var fixedCode = ConvertEndOfLine(fixedSource, endOfLine);

        await Verify(testCode, fixedCode, onConfigure);

        Assert.AreEqual(fixedCode, await ApplyCodeFixAsync(RemoveMarkup(testCode)).ConfigureAwait(false));
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    int _a; {|#0:[A]|}
                                    void M()
                                    {
                                        M(); {|#1:[A]|} void L()
                                        {
                                        }
                                    }
                                }

                                sealed class A : System.Attribute;
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _a;
                                     [A]
                                     void M()
                                     {
                                         M();
                                         [A]
                                         void L()
                                         {
                                         }
                                     }
                                 }

                                 sealed class A : System.Attribute;
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5513MethodAttributesMustFollowPlacementRulesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}
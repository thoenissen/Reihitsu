using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests which statements <see cref="RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineAnalyzer"/> reports,
/// and the Fix All of <see cref="RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineAnalyzerTests : BatchCodeFixTestsBase<RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineAnalyzer, RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that the first statement of a section is reported, on the whole statement, when it starts on the line
    /// on which the last label ends, a block and a statement behind a comment included, and that one below the label or
    /// behind a comment that spans lines is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5123-001")]
    [Requirement("RH5123-003")]
    public async Task FirstStatementOnTheLineOfItsLabelIsReported()
    {
        const string testData = """
                                class C
                                {
                                    int M(object o, bool b)
                                    {
                                        switch (o)
                                        {
                                            case 1: {|RH5123:b = false;|} break;
                                            case 2: case 3: {|RH5123:if (b)
                                                {
                                                    b = false;
                                                }|}
                                                break;
                                            case 4: {|RH5123:{ return 4; }|}
                                            case 5: {|RH5123:{
                                                return 5;
                                            }|}
                                            case int i when i
                                                            > 9: {|RH5123:return i;|}
                                            case 6: /* c */ {|RH5123:break;|}
                                            case 7: /* d
                                                e */ break;
                                            default:
                                                return 0;
                                        }

                                        return 1;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an empty statement is not reported, that the statement behind one or several of them on the line
    /// of the label is, and that a statement behind an empty one below the label is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5123-002")]
    public async Task EmptyStatementIsNotReportedAndTheStatementBehindItIs()
    {
        const string testData = """
                                class C
                                {
                                    void M(int x, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1: ; {|RH5123:break;|}
                                            case 2: ; ; {|RH5123:break;|}
                                            case 3: ;
                                                break;
                                            case 4: {|RH5123:while (b) ;|}
                                                break;
                                            case 5:
                                                ; break;
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the kind of the first statement does not matter: a loop, a <c>switch</c>, a labeled statement, a
    /// local function, a declaration that spans lines, a jump, and a block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5123-001")]
    [Requirement("RH5123-003")]
    public async Task FirstStatementOfEveryKindIsReported()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1: {|RH5123:for (;;) { }|}
                                            case 2: {|RH5123:switch (y) { default: {|RH5123:return 2;|} }|}
                                            case 3: {|RH5123:L: x++;|}
                                                goto L;
                                            case 4: {|RH5123:[Obsolete] void K() { }|}
                                                K();
                                                return 4;
                                            case 5: {|RH5123:int J() { return 5; }|} return J();
                                            case 6: {|RH5123:var s = @"a
                                          b";|}
                                                return s.Length;
                                            case 7: {|RH5123:goto case 6;|}
                                            case 8: {|RH5123:throw null;|}
                                            case 9: {|RH5123:{ x++; y++; return 9; }|}
                                            case 10: {|RH5123:while (b) ;|} break;
                                        }

                                        return 0;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the second and the third statement on the line of the label are not reported, and that the line of
    /// the last of several labels decides
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5123-001")]
    [Requirement("RH5123-003")]
    public async Task OnlyTheFirstOfSeveralStatementsIsReported()
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1: {|RH5123:x++;|} y++; break;
                                            case 2:
                                            case 3:
                                            case 4: {|RH5123:x++;|} y++; break;
                                            case 5: case 6: case 7:
                                                x++; y++; break;
                                        }

                                        return 0;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a statement that starts its line below a comment or a directive behind the label is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5123-001")]
    public async Task StatementBelowACommentOrADirectiveIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1: // x
                                                break;
                                            case 2:
                                                // y
                                                break;
                                            case 3:
                                #pragma warning disable CS0168
                                                break;
                                #pragma warning restore CS0168
                                            case 4:
                                #if !X
                                                break;
                                #else
                                                return 4;
                                #endif
                                        }

                                        return 0;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a section in disabled text is not reported, while those around it are
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5123-001")]
    public async Task SectionInDisabledTextIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1: {|RH5123:return 1;|}
                                #if X
                                            case 7: return 7;
                                #endif
                                            case 2: {|RH5123:return 2;|}
                                        }

                                        return 0;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the first statements of a <c>switch</c> nested in a section are reported like those of the outer
    /// one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5123-001")]
    public async Task EveryNestedSwitchIsChecked()
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                switch (y)
                                                {
                                                    case 3: {|RH5123:switch (x + y) { case 4: {|RH5123:return 4;|} }|}
                                                        return 3;
                                                }

                                                return 1;
                                            case 2: {|RH5123:return 2;|}
                                        }

                                        return 0;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a statement in an interpolation of a non-verbatim string is not reported in C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5123-007")]
    public async Task NonVerbatimInterpolationIsNotReportedBeforeCSharp11()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M(int x) => $"a {F(() => { switch (x) { case 1: return 1; } return 0; })} b";
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies that a statement in an interpolation of a verbatim string that stands in an interpolation of a
    /// non-verbatim string is not reported in C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5123-007")]
    public async Task VerbatimInsideNonVerbatimInterpolationIsNotReportedBeforeCSharp11()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string V(int x) => $"{$@"{F(() => { switch (x) { case 1: return 1; } return 0; })}"}";
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies that a statement in an interpolation of a non-verbatim string is reported in C# 11
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5123-007")]
    public async Task NonVerbatimInterpolationIsReportedInCSharp11()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M(int x) => $"a {F(() => { switch (x) { case 1: {|RH5123:return 1;|} } return 0; })} b";
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies that a statement in an interpolation of a verbatim string is reported in C# 10 and in C# 11
    /// </summary>
    /// <param name="languageVersion">Language version of the code</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(LanguageVersion.CSharp10)]
    [DataRow(LanguageVersion.CSharp11)]
    [Requirement("RH5123-007")]
    public async Task VerbatimInterpolationIsReportedInEveryLanguageVersion(LanguageVersion languageVersion)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M(int x) => $@"a {F(() => { switch (x) { case 1: {|RH5123:return 1;|} } return 0; })} b";
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(languageVersion)));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1: {|#0:return 1;|}
                                            case 2: {|#1:x++;|}
                                                break;
                                            case 3:
                                                break;
                                            default: {|#2:return 4;|}
                                        }

                                        return 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int x, int y, bool b)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 return 1;
                                             case 2:
                                                 x++;
                                                 break;
                                             case 3:
                                                 break;
                                             default:
                                                 return 4;
                                         }

                                         return 0;
                                     }
                                 }
                                 """;

        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}